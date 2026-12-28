namespace Supercell.Magic.Servers.Core.Database.Document
{
    using System;
    using System.Collections.Generic;
    using Supercell.Magic.Logic.Avatar;
    using Supercell.Magic.Logic.Command;
    using Supercell.Magic.Logic.Command.Server;
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.Helper;
    using Supercell.Magic.Logic.Home;
    using Supercell.Magic.Logic.Message.Avatar.Stream;
    using Supercell.Magic.Logic.Util;
    using Supercell.Magic.Servers.Core.Network.Message.Request;
    using Supercell.Magic.Servers.Core.Network.Message.Account;
    using Supercell.Magic.Servers.Core.Util;

    using Supercell.Magic.Titan.DataStream;
    using Supercell.Magic.Titan.Json;
    using Supercell.Magic.Titan.Math;
    using Supercell.Magic.Titan.Util;

    public class GameDocument : ServerDocument
    {
        public static bool IsPurchase(LogicServerCommand command) =>
            command is LogicDeliverOfferPurchaseCommand or LogicUpdatePurchaseCountCommand ||
            command is LogicDiamondsAddedCommand gems && !gems.GetFreeDiamonds();

        public static bool IsAdminCommand(LogicServerCommand command) =>
            command is LogicDiamondsAddedCommand gems && gems.GetFreeDiamonds() &&
                gems.GetTransactionId()?.StartsWith("admin:", StringComparison.Ordinal) == true ||
            command is LogicChangeAvatarNameCommand or LogicResetAvatarNameChangeStateCommand
                or LogicAddAvatarBanInfoCommand or LogicRevokeAvatarBanInfoCommand;

        private const string JSON_ATTRIBUTE_AVATAR = "avatar";
        // Builder Base army counts that only the server simulation keeps; the native avatar has no field for them.
        private const string JSON_ATTRIBUTE_VILLAGE2_UNITS = "units2";
        private const string JSON_ATTRIBUTE_VILLAGE2_NEW_UNITS = "units_new2";
        private const string JSON_ATTRIBUTE_HOME = "home";
        private const string JSON_ATTRIBUTE_SAVE_TIME = "saveTime";
        private const string JSON_ATTRIBUTE_LAST_PLAYER_SAVE_TIME = "lastPlayerSaveTime";
        private const string JSON_ATTRIBUTE_MAINTENANCE_TIME = "maintenanceTime";
        private const string JSON_ATTRIBUTE_RECENTLY_MATCHED_ENEMIES = "recentlyEnemies";
        private const string JSON_ATTRIBUTE_ALLIANCE_BOOKMARKS_LIST = "allianceBookmarks";
        private const string JSON_ATTRIBUTE_AVATAR_STREAM_LIST = "avatarStreams";
        private const string JSON_ATTRIBUTE_LEGENDS_MATCHMAKING_INFO = "legendsMatchmakingInfo";
        
        private const string JSON_ATTRIBUTE_RECEIVED_WAR_REWARDS = "receivedWarRewards";
        private const string JSON_ATTRIBUTE_PENDING_WAR_REWARDS = "pendingWarRewards";

        // War may retry after Game commits, even after Home has consumed the command.
        protected readonly HashSet<long> m_receivedWarRewards = new HashSet<long>();

        public long LastBuilderBaseAttackId { get; set; }
        protected readonly Dictionary<LogicServerCommand, AllianceUnitDonateResponseMessage> m_deliveries = new();
        public LogicArrayList<LogicDataSlot> DonationRefunds { get; } = new();
        public int RefundedFreeDiamonds { get; set; }
        public List<(BuilderBaseBattleReportStreamEntry Entry, int Elixir)> PendingBuilderBaseReports { get; } = new();

        // Save the donor's debit and its receipt together. Game redelivers unacknowledged
        // receipts after a restart. A reservation token can add at most one troop.
        public List<WarDonationRequestMessage> WarPayments { get; } = new();
        public HashSet<long> RefundedWarDonations { get; } = new();

        public LogicClientAvatar LogicClientAvatar { get; set; }
        public LogicClientHome LogicClientHome { get; set; }
        public LegendsMatchmakingInfo LegendsMatchmakingInfo { get; set; }
        public LogicArrayList<LogicServerCommand> ServerCommands { get; set; }
        public LogicArrayList<RecentlyEnemy> RecentlyMatchedEnemies { get; set; }
        public LogicArrayList<LogicLong> AllianceBookmarksList { get; set; }
        public LogicArrayList<LogicLong> AvatarStreamList { get; set; }
        
        public long CapitalEarned { get; set; }
        public long CapitalSpent { get; set; }
        public long LeagueMedalsReceived { get; set; }
        public long CapitalMedals { get; set; }
        public int SaveTime { get; set; }
        // Offline defenses may advance the village without the owner logging in.
        public int LastPlayerSaveTime { get; set; } = -1;
        public int MaintenanceTime { get; set; }

        public GameDocument()
        {
            this.LogicClientHome = new LogicClientHome();
            this.LogicClientAvatar = LogicClientAvatar.GetDefaultAvatar();
            this.ServerCommands = new LogicArrayList<LogicServerCommand>();
            this.RecentlyMatchedEnemies = new LogicArrayList<RecentlyEnemy>();
            this.AllianceBookmarksList = new LogicArrayList<LogicLong>();
            this.AvatarStreamList = new LogicArrayList<LogicLong>();
            this.SaveTime = -1;
            this.MaintenanceTime = -1;
        }

        public GameDocument(LogicLong id) : base(id)
        {
            this.LogicClientHome = new LogicClientHome();
            this.LogicClientAvatar = LogicClientAvatar.GetDefaultAvatar();
            this.ServerCommands = new LogicArrayList<LogicServerCommand>();
            this.RecentlyMatchedEnemies = new LogicArrayList<RecentlyEnemy>();
            this.AllianceBookmarksList = new LogicArrayList<LogicLong>();
            this.AvatarStreamList = new LogicArrayList<LogicLong>();
            this.SaveTime = -1;
            this.MaintenanceTime = -1;
            this.SetLogicId(id);
        }

        /// <summary>Takes over the avatar that another service returned, together with what the client format cannot carry.</summary>
        public void UpdateAvatar(LogicClientAvatar avatar)
        {
            avatar.SetFacebookId(this.LogicClientAvatar.GetFacebookId());
            avatar.SetRandomSkinsModeEnabled(this.LogicClientAvatar.IsRandomSkinsModeEnabled());
            avatar.GetUnitsVillage2().AddAll(this.LogicClientAvatar.GetUnitsVillage2());
            avatar.GetUnitsNewVillage2().AddAll(this.LogicClientAvatar.GetUnitsNewVillage2());

            this.LogicClientAvatar = avatar;
        }

        private void SetLogicId(LogicLong id)
        {
            this.LogicClientAvatar.SetId(id);
            this.LogicClientAvatar.SetCurrentHomeId(id);
            this.LogicClientHome.SetHomeId(id);
        }

        public int GetRemainingShieldTimeSeconds()
        {
            return LogicMath.Max(this.LogicClientHome.GetShieldDurationSeconds() + this.SaveTime - TimeUtil.GetTimestamp(), 0);
        }

        public int GetRemainingGuardTimeSeconds()
        {
            return LogicMath.Max(this.LogicClientHome.GetShieldDurationSeconds() + this.LogicClientHome.GetGuardDurationSeconds() + this.SaveTime - TimeUtil.GetTimestamp(), 0);
        }

        protected override void Encode(ByteStream stream)
        {
            this.LogicClientAvatar.Encode(stream);
            this.LogicClientHome.Encode(stream);

            stream.WriteVInt(this.ServerCommands.Size());

            for (int i = 0; i < this.ServerCommands.Size(); i++)
            {
                LogicCommandManager.EncodeCommand(stream, this.ServerCommands[i]);
            }

            stream.WriteVInt(this.RecentlyMatchedEnemies.Size());

            for (int i = 0; i < this.RecentlyMatchedEnemies.Size(); i++)
            {
                stream.WriteLong(this.RecentlyMatchedEnemies[i].AvatarId);
                stream.WriteVInt(this.RecentlyMatchedEnemies[i].Timestamp);
            }

            stream.WriteVInt(this.AllianceBookmarksList.Size());

            for (int i = 0; i < this.AllianceBookmarksList.Size(); i++)
            {
                stream.WriteLong(this.AllianceBookmarksList[i]);
            }

            stream.WriteVInt(this.AvatarStreamList.Size());

            for (int i = 0; i < this.AvatarStreamList.Size(); i++)
            {
                stream.WriteLong(this.AvatarStreamList[i]);
            }

            stream.WriteVInt(this.SaveTime);
            stream.WriteVInt(this.MaintenanceTime);
            if (this.LegendsMatchmakingInfo != null)
            {
                // A nonzero presence byte distinguishes the extension from frame padding.
                stream.WriteByte(1);
                this.LegendsMatchmakingInfo.Encode(stream);
            }
        }

        protected override void Decode(ByteStream stream)
        {
            this.LogicClientAvatar.Decode(stream);
            this.LogicClientHome.Decode(stream);
            this.ServerCommands.Clear();
            this.RecentlyMatchedEnemies.Clear();
            this.AllianceBookmarksList.Clear();
            this.AvatarStreamList.Clear();

            for (int i = stream.ReadVInt(); i > 0; i--)
            {
                this.ServerCommands.Add((LogicServerCommand)LogicCommandManager.DecodeCommand(stream));
            }

            for (int i = stream.ReadVInt(); i > 0; i--)
            {
                this.RecentlyMatchedEnemies.Add(new RecentlyEnemy(stream.ReadLong(), stream.ReadVInt()));
            }

            for (int i = stream.ReadVInt(); i > 0; i--)
            {
                this.AllianceBookmarksList.Add(stream.ReadLong());
            }

            for (int i = stream.ReadVInt(); i > 0; i--)
            {
                this.AvatarStreamList.Add(stream.ReadLong());
            }

            this.SaveTime = stream.ReadVInt();
            this.MaintenanceTime = stream.ReadVInt();
            this.LegendsMatchmakingInfo = null;
            if (!stream.IsAtEnd() && stream.ReadByte() == 1)
            {
                this.LegendsMatchmakingInfo = new LegendsMatchmakingInfo();
                this.LegendsMatchmakingInfo.Decode(stream);
            }
        }

        protected override void Save(LogicJSONObject jsonObject)
        {
            jsonObject.Put(GameDocument.JSON_ATTRIBUTE_AVATAR, this.LogicClientAvatar.CreateJson());
            jsonObject.Put(GameDocument.JSON_ATTRIBUTE_VILLAGE2_UNITS, LogicDataSlot.WriteToJSON(this.LogicClientAvatar.GetUnitsVillage2(), false));
            jsonObject.Put(GameDocument.JSON_ATTRIBUTE_VILLAGE2_NEW_UNITS, LogicDataSlot.WriteToJSON(this.LogicClientAvatar.GetUnitsNewVillage2(), false));

            jsonObject.Put(GameDocument.JSON_ATTRIBUTE_HOME, this.LogicClientHome.Save());
            if (this.CapitalEarned > 0) jsonObject.Put("capitalEarned", new LogicJSONNumber(this.CapitalEarned));
            if (this.CapitalSpent > 0) jsonObject.Put("capitalSpent", new LogicJSONNumber(this.CapitalSpent));
            if (this.LeagueMedalsReceived > 0) jsonObject.Put("leagueMedalsReceived", new LogicJSONNumber(this.LeagueMedalsReceived));
            if (this.CapitalMedals > 0) jsonObject.Put("capitalMedals", new LogicJSONNumber(this.CapitalMedals));
            jsonObject.Put(GameDocument.JSON_ATTRIBUTE_SAVE_TIME, new LogicJSONNumber(this.SaveTime));
            if (this.LastPlayerSaveTime >= 0)
                jsonObject.Put(JSON_ATTRIBUTE_LAST_PLAYER_SAVE_TIME, new LogicJSONNumber(this.LastPlayerSaveTime));
            jsonObject.Put(GameDocument.JSON_ATTRIBUTE_MAINTENANCE_TIME, new LogicJSONNumber(this.MaintenanceTime));

            // Keep both the pending Stream deliveries and native commands until the
            // corresponding Stream response or Home callback has been saved.
            if (this.LastBuilderBaseAttackId != 0)
                jsonObject.Put("lastBuilderBaseAttackId", new LogicJSONNumber(this.LastBuilderBaseAttackId));

            if (this.m_deliveries.Count > 0)
            {
                var deliveries = new LogicJSONArray(this.m_deliveries.Count);
                foreach (var (command, receipt) in this.m_deliveries)
                {
                    var item = new LogicJSONObject();
                    item.Put("id", new LogicJSONNumber(command.GetId()));
                    item.Put("clan", new LogicJSONNumber((long)receipt.AccountId));
                    item.Put("stream", new LogicJSONNumber((long)receipt.StreamId));
                    item.Put("member", new LogicJSONNumber((long)receipt.MemberId));
                    item.Put("name", new LogicJSONString(receipt.MemberName ?? string.Empty));
                    item.Put("unit", new LogicJSONNumber(receipt.Data.GetGlobalID()));
                    item.Put("level", new LogicJSONNumber(receipt.UpgradeLevel));
                    item.Put("debit", new LogicJSONNumber(receipt.DebitId));
                    item.Put("amount", new LogicJSONNumber(receipt.DebitAmount));
                    item.Put("free", new LogicJSONNumber(receipt.FreeDiamonds));
                    deliveries.Add(item);
                }
                jsonObject.Put("castleDeliveries", deliveries);
            }

            if (this.DonationRefunds.Size() > 0)
            {
                jsonObject.Put("donationRefunds", LogicDataSlot.WriteToJSON(this.DonationRefunds, false));
                jsonObject.Put("refundedFreeDiamonds", new LogicJSONNumber(this.RefundedFreeDiamonds));
            }

            if (this.PendingBuilderBaseReports.Count > 0)
            {
                var reports = new LogicJSONArray(this.PendingBuilderBaseReports.Count);
                foreach (var (entry, elixir) in this.PendingBuilderBaseReports)
                {
                    var bytes = new ByteStream(256);
                    bytes.WriteVInt((int)entry.GetStreamEntryType());
                    bytes.WriteVInt(elixir);
                    entry.Encode(bytes);
                    reports.Add(new LogicJSONString(Convert.ToBase64String(bytes.GetByteArray(), 0, bytes.GetLength())));
                }
                jsonObject.Put("pendingBuilderBaseReports", reports);
            }

            // An online player can disconnect between a rejected publication and the echo of 2984.
            LogicJSONArray noticeRefunds = null;
            for (int i = 0; i < this.ServerCommands.Size(); i++)
            {
                if (this.ServerCommands[i] is LogicPublishAllianceNoticeFailedCommand refund && refund.GetGoldCount() > 0)
                {
                    var item = new LogicJSONObject();
                    item.Put("id", new LogicJSONNumber(refund.GetId()));
                    item.Put("error", new LogicJSONNumber(refund.GetErrorCode()));
                    item.Put("gold", new LogicJSONNumber(refund.GetGoldCount()));
                    noticeRefunds ??= new LogicJSONArray();
                    noticeRefunds.Add(item);
                }
            }
            if (noticeRefunds != null)
                jsonObject.Put("noticeRefunds", noticeRefunds);

            LogicJSONArray commands = null;
            for (int i = 0; i < this.ServerCommands.Size(); i++)
            {
                if (this.ServerCommands[i] is LogicBuilderBaseDefenseLootAwardedCommand or LogicBuilderBaseScoreChangedCommand)
                {
                    var bytes = new ByteStream(32);
                    LogicCommandManager.EncodeCommand(bytes, this.ServerCommands[i]);
                    commands ??= new LogicJSONArray();
                    commands.Add(new LogicJSONString(Convert.ToBase64String(bytes.GetByteArray(), 0, bytes.GetLength())));
                }
            }
            if (commands != null)
                jsonObject.Put("pendingBuilderBaseCommands", commands);

            var purchases = new LogicJSONArray();
            for (int i = 0; i < this.ServerCommands.Size(); i++)
            {
                if (IsPurchase(this.ServerCommands[i]) || IsAdminCommand(this.ServerCommands[i]))
                {
                    var bytes = new ByteStream(128);
                    LogicCommandManager.EncodeCommand(bytes, this.ServerCommands[i]);
                    purchases.Add(new LogicJSONString(Convert.ToBase64String(bytes.GetByteArray(), 0, bytes.GetLength())));
                }
            }
            if (purchases.Size() > 0)
                jsonObject.Put("pendingPurchases", purchases);

            var legendCommands = new LogicJSONArray(this.ServerCommands.Size());
            for (int i = 0; i < this.ServerCommands.Size(); i++)
            {
                if (this.ServerCommands[i] is LogicSetMatchmakingTypeCommand or LogicBuyLegendShieldCommand
                    or LogicBreakLegendShieldCommand or LogicSetLegendMatchmakingTimestampsCommand or LogicChangeDefenderScoreCommand)
                {
                    var bytes = new ByteStream(32);
                    LogicCommandManager.EncodeCommand(bytes, this.ServerCommands[i]);
                    legendCommands.Add(new LogicJSONString(Convert.ToBase64String(bytes.GetByteArray(), 0, bytes.GetLength())));
                }
            }
            if (legendCommands.Size() > 0)
                jsonObject.Put("pendingLegendCommands", legendCommands);

            if (this.WarPayments.Count > 0)
            {
                var payments = new LogicJSONArray(this.WarPayments.Count);
                foreach (var payment in this.WarPayments)
                {
                    var bytes = new ByteStream(WarDonationRequestMessage.RECEIPT_SIZE);
                    payment.EncodeReceipt(bytes);
                    payments.Add(new LogicJSONString(Convert.ToBase64String(bytes.GetByteArray(), 0, bytes.GetLength())));
                }
                jsonObject.Put("warPayments", payments);
            }

            if (this.RefundedWarDonations.Count > 0)
            {
                var refunded = new LogicJSONArray(this.RefundedWarDonations.Count);
                foreach (long token in this.RefundedWarDonations)
                    refunded.Add(new LogicJSONNumber(token));
                jsonObject.Put("refundedWarDonations", refunded);
            }

            if (this.m_receivedWarRewards.Count != 0)
            {
                LogicJSONArray received = new LogicJSONArray(this.m_receivedWarRewards.Count);
                foreach (long warId in this.m_receivedWarRewards)
                    received.Add(new LogicJSONNumber(warId));
                jsonObject.Put(JSON_ATTRIBUTE_RECEIVED_WAR_REWARDS, received);

                LogicJSONArray pending = new LogicJSONArray(this.ServerCommands.Size());
                for (int i = 0; i < this.ServerCommands.Size(); i++)
                {
                    if (this.ServerCommands[i] is LogicWarLootAwardedCommand reward)
                    {
                        ByteStream stream = new ByteStream(64);
                        reward.Encode(stream);
                        pending.Add(new LogicJSONString(Convert.ToBase64String(stream.GetByteArray(), 0, stream.GetLength())));
                    }
                }
                jsonObject.Put(JSON_ATTRIBUTE_PENDING_WAR_REWARDS, pending);
            }

            if (this.LegendsMatchmakingInfo != null)
            {
                LogicJSONObject matchmaking = new LogicJSONObject();
                LogicJSONHelper.SetInt(matchmaking, "tournamentId", this.LegendsMatchmakingInfo.TournamentId);
                LogicJSONHelper.SetInt(matchmaking, "currentTournamentDay", this.LegendsMatchmakingInfo.CurrentTournamentDay);
                LogicJSONHelper.SetInt(matchmaking, "secondsToNextMatchmaking", this.LegendsMatchmakingInfo.SecondsToNextMatchmaking);
                LogicJSONHelper.SetInt(matchmaking, "secondsToNextMinorMatchmaking", this.LegendsMatchmakingInfo.SecondsToNextMinorMatchmaking);
                LogicJSONHelper.SetInt(matchmaking, "totalCycleLength", this.LegendsMatchmakingInfo.TotalCycleLength);
                LogicJSONHelper.SetInt(matchmaking, "totalMatches", this.LegendsMatchmakingInfo.TotalMatches);
                LogicJSONHelper.SetInt(matchmaking, "currentDayAttacksCompleted", this.LegendsMatchmakingInfo.CurrentDayAttacksCompleted);
                jsonObject.Put(GameDocument.JSON_ATTRIBUTE_LEGENDS_MATCHMAKING_INFO, matchmaking);
            }

            LogicJSONArray recentlyMatchedEnemyArray = new LogicJSONArray(this.RecentlyMatchedEnemies.Size());

            for (int i = 0; i < this.RecentlyMatchedEnemies.Size(); i++)
            {
                RecentlyEnemy entry = this.RecentlyMatchedEnemies[i];
                LogicJSONArray value = new LogicJSONArray(3);

                value.Add(new LogicJSONNumber(entry.AvatarId.GetHigherInt()));
                value.Add(new LogicJSONNumber(entry.AvatarId.GetLowerInt()));
                value.Add(new LogicJSONNumber(entry.Timestamp));

                recentlyMatchedEnemyArray.Add(value);
            }

            jsonObject.Put(GameDocument.JSON_ATTRIBUTE_RECENTLY_MATCHED_ENEMIES, recentlyMatchedEnemyArray);

            LogicJSONArray allianceBookmarksArray = new LogicJSONArray(this.AllianceBookmarksList.Size());

            for (int i = 0; i < this.AllianceBookmarksList.Size(); i++)
            {
                LogicLong id = this.AllianceBookmarksList[i];
                LogicJSONArray ids = new LogicJSONArray(2);

                ids.Add(new LogicJSONNumber(id.GetHigherInt()));
                ids.Add(new LogicJSONNumber(id.GetLowerInt()));

                allianceBookmarksArray.Add(ids);
            }

            jsonObject.Put(GameDocument.JSON_ATTRIBUTE_ALLIANCE_BOOKMARKS_LIST, allianceBookmarksArray);

            LogicJSONArray avatarStreamsArray = new LogicJSONArray(this.AvatarStreamList.Size());

            for (int i = 0; i < this.AvatarStreamList.Size(); i++)
            {
                LogicLong id = this.AvatarStreamList[i];
                LogicJSONArray ids = new LogicJSONArray(2);

                ids.Add(new LogicJSONNumber(id.GetHigherInt()));
                ids.Add(new LogicJSONNumber(id.GetLowerInt()));

                avatarStreamsArray.Add(ids);
            }

            jsonObject.Put(GameDocument.JSON_ATTRIBUTE_AVATAR_STREAM_LIST, avatarStreamsArray);
        }

        protected override void Load(LogicJSONObject jsonObject)
        {
            LogicJSONObject avatar = jsonObject.GetJSONObject(GameDocument.JSON_ATTRIBUTE_AVATAR) ?? LegacyAvatarDocument.ToNativeJson(jsonObject);
            GameDocument.AddNewVariables(avatar);
            this.LogicClientAvatar.ParseJson(avatar);
            LogicDataSlot.ReadFromJSON(jsonObject.GetJSONArray(GameDocument.JSON_ATTRIBUTE_VILLAGE2_UNITS), this.LogicClientAvatar.GetUnitsVillage2());
            LogicDataSlot.ReadFromJSON(jsonObject.GetJSONArray(GameDocument.JSON_ATTRIBUTE_VILLAGE2_NEW_UNITS), this.LogicClientAvatar.GetUnitsNewVillage2());
            this.LogicClientHome.Load(jsonObject.GetJSONObject(GameDocument.JSON_ATTRIBUTE_HOME));

            this.CapitalEarned = jsonObject.GetJSONNumber("capitalEarned")?.GetLongValue() ?? 0;
            this.CapitalSpent = jsonObject.GetJSONNumber("capitalSpent")?.GetLongValue() ?? 0;
            this.LeagueMedalsReceived = jsonObject.GetJSONNumber("leagueMedalsReceived")?.GetLongValue() ?? 0;
            this.CapitalMedals = jsonObject.GetJSONNumber("capitalMedals")?.GetLongValue() ?? 0;
            this.SaveTime = jsonObject.GetJSONNumber(GameDocument.JSON_ATTRIBUTE_SAVE_TIME).GetIntValue();
            this.LastPlayerSaveTime = jsonObject.GetJSONNumber(JSON_ATTRIBUTE_LAST_PLAYER_SAVE_TIME)?.GetIntValue() ?? -1;
            this.MaintenanceTime = jsonObject.GetJSONNumber(GameDocument.JSON_ATTRIBUTE_MAINTENANCE_TIME).GetIntValue();

            this.LastBuilderBaseAttackId = jsonObject.GetJSONNumber("lastBuilderBaseAttackId")?.GetLongValue() ?? 0;
            if (jsonObject.GetJSONArray("castleDeliveries") is LogicJSONArray deliveries)
            {
                for (int i = 0; i < deliveries.Size(); i++)
                {
                    var item = deliveries.GetJSONObject(i);
                    var receipt = new AllianceUnitDonateResponseMessage
                    {
                        AccountId = item.GetJSONNumber("clan").GetLongValue(),
                        StreamId = item.GetJSONNumber("stream").GetLongValue(),
                        MemberId = item.GetJSONNumber("member").GetLongValue(),
                        MemberName = item.GetJSONString("name").GetStringValue(),
                        Data = (LogicCombatItemData)LogicDataTables.GetDataById(item.GetJSONNumber("unit").GetIntValue()),
                        UpgradeLevel = item.GetJSONNumber("level").GetIntValue(),
                        DebitId = item.GetJSONNumber("debit").GetIntValue(),
                        DebitAmount = item.GetJSONNumber("amount").GetIntValue(),
                        FreeDiamonds = item.GetJSONNumber("free").GetIntValue(),
                        Success = true
                    };
                    var incoming = new LogicAllianceUnitReceivedCommand();
                    incoming.SetId(item.GetJSONNumber("id").GetIntValue());
                    incoming.SetData(receipt.MemberName, receipt.Data, receipt.UpgradeLevel);
                    this.m_deliveries.Add(incoming, receipt);
                    this.ServerCommands.Add(incoming);
                }
            }
            LogicDataSlot.ReadFromJSON(jsonObject.GetJSONArray("donationRefunds"), this.DonationRefunds);
            this.RefundedFreeDiamonds = jsonObject.GetJSONNumber("refundedFreeDiamonds")?.GetIntValue() ?? 0;
            this.PendingBuilderBaseReports.Clear();
            if (jsonObject.GetJSONArray("pendingBuilderBaseReports") is LogicJSONArray reports)
            {
                for (int i = 0; i < reports.Size(); i++)
                {
                    byte[] bytes = Convert.FromBase64String(reports.GetJSONString(i).GetStringValue());
                    var stream = new ByteStream(bytes, bytes.Length);
                    var entry = new BuilderBaseBattleReportStreamEntry((AvatarStreamEntryType)stream.ReadVInt());
                    int elixir = stream.ReadVInt();
                    entry.Decode(stream);
                    this.PendingBuilderBaseReports.Add((entry, elixir));
                }
            }

            if (jsonObject.GetJSONArray("noticeRefunds") is LogicJSONArray noticeRefunds)
            {
                for (int i = 0; i < noticeRefunds.Size(); i++)
                {
                    var item = noticeRefunds.GetJSONObject(i);
                    var refund = new LogicPublishAllianceNoticeFailedCommand();
                    refund.SetId(item.GetJSONNumber("id").GetIntValue());
                    refund.SetErrorCode(item.GetJSONNumber("error").GetIntValue());
                    refund.SetGoldCount(item.GetJSONNumber("gold").GetIntValue());
                    this.ServerCommands.Add(refund);
                }
            }

            if (jsonObject.GetJSONArray("pendingBuilderBaseCommands") is LogicJSONArray commands)
            {
                for (int i = 0; i < commands.Size(); i++)
                {
                    byte[] bytes = Convert.FromBase64String(commands.GetJSONString(i).GetStringValue());
                    this.ServerCommands.Add((LogicServerCommand)LogicCommandManager.DecodeCommand(new ByteStream(bytes, bytes.Length)));
                }
            }

            this.WarPayments.Clear();
            if (jsonObject.GetJSONArray("warPayments") is LogicJSONArray payments)
            {
                for (int i = 0; i < payments.Size(); i++)
                {
                    var payment = new WarDonationRequestMessage();
                    byte[] bytes = Convert.FromBase64String(payments.GetJSONString(i).GetStringValue());
                    if (bytes.Length >= WarDonationRequestMessage.RECEIPT_SIZE)
                        payment.DecodeReceipt(new ByteStream(bytes, bytes.Length));
                    else
                        payment.Decode(new ByteStream(bytes, bytes.Length));
                    this.WarPayments.Add(payment);
                }
            }

            this.RefundedWarDonations.Clear();
            var refunded = jsonObject.GetJSONArray("refundedWarDonations");
            if (refunded != null)
                for (int i = 0; i < refunded.Size(); i++)
                    this.RefundedWarDonations.Add(refunded.GetJSONNumber(i).GetLongValue());

            LogicJSONArray received = jsonObject.GetJSONArray(JSON_ATTRIBUTE_RECEIVED_WAR_REWARDS);
            if (received != null)
            {
                for (int i = 0; i < received.Size(); i++)
                    this.m_receivedWarRewards.Add(received.GetJSONNumber(i).GetLongValue());
            }

            LogicJSONArray pending = jsonObject.GetJSONArray(JSON_ATTRIBUTE_PENDING_WAR_REWARDS);
            if (pending != null)
            {
                for (int i = 0; i < pending.Size(); i++)
                {
                    byte[] bytes = Convert.FromBase64String(pending.GetJSONString(i).GetStringValue());
                    LogicWarLootAwardedCommand reward = new LogicWarLootAwardedCommand();
                    reward.Decode(new ByteStream(bytes, bytes.Length));
                    this.ServerCommands.Add(reward);
                }
            }

            if (jsonObject.GetJSONArray("pendingPurchases") is LogicJSONArray purchases)
            {
                for (int i = 0; i < purchases.Size(); i++)
                {
                    byte[] bytes = Convert.FromBase64String(purchases.GetJSONString(i).GetStringValue());
                    this.ServerCommands.Add((LogicServerCommand)LogicCommandManager.DecodeCommand(new ByteStream(bytes, bytes.Length)));
                }
            }

            if (jsonObject.GetJSONArray("pendingLegendCommands") is LogicJSONArray legendCommands)
            {
                for (int i = 0; i < legendCommands.Size(); i++)
                {
                    byte[] bytes = Convert.FromBase64String(legendCommands.GetJSONString(i).GetStringValue());
                    this.ServerCommands.Add((LogicServerCommand)LogicCommandManager.DecodeCommand(new ByteStream(bytes, bytes.Length)));
                }
            }

            LogicJSONObject matchmaking = jsonObject.GetJSONObject(GameDocument.JSON_ATTRIBUTE_LEGENDS_MATCHMAKING_INFO);
            this.LegendsMatchmakingInfo = matchmaking == null ? null : new LegendsMatchmakingInfo
            {
                TournamentId = LogicJSONHelper.GetInt(matchmaking, "tournamentId", 0),
                CurrentTournamentDay = LogicJSONHelper.GetInt(matchmaking, "currentTournamentDay", 0),
                SecondsToNextMatchmaking = LogicJSONHelper.GetInt(matchmaking, "secondsToNextMatchmaking", 0),
                SecondsToNextMinorMatchmaking = LogicJSONHelper.GetInt(matchmaking, "secondsToNextMinorMatchmaking", 0),
                TotalCycleLength = LogicJSONHelper.GetInt(matchmaking, "totalCycleLength", 0),
                TotalMatches = LogicJSONHelper.GetInt(matchmaking, "totalMatches", 0),
                CurrentDayAttacksCompleted = LogicJSONHelper.GetInt(matchmaking, "currentDayAttacksCompleted", 0)
            };

            LogicJSONArray recentlyMatchedEnemyArray = jsonObject.GetJSONArray(GameDocument.JSON_ATTRIBUTE_RECENTLY_MATCHED_ENEMIES);

            if (recentlyMatchedEnemyArray != null)
            {
                for (int i = 0; i < recentlyMatchedEnemyArray.Size(); i++)
                {
                    LogicJSONArray value = recentlyMatchedEnemyArray.GetJSONArray(i);

                    this.RecentlyMatchedEnemies.Add(new RecentlyEnemy(new LogicLong(value.GetJSONNumber(0).GetIntValue(), value.GetJSONNumber(1).GetIntValue()), value.GetJSONNumber(2).GetIntValue()));
                }
            }

            LogicJSONArray allianceBookmarksArray = jsonObject.GetJSONArray(GameDocument.JSON_ATTRIBUTE_ALLIANCE_BOOKMARKS_LIST);

            if (allianceBookmarksArray != null)
            {
                this.AllianceBookmarksList.EnsureCapacity(allianceBookmarksArray.Size());

                for (int i = 0; i < allianceBookmarksArray.Size(); i++)
                {
                    LogicJSONArray value = allianceBookmarksArray.GetJSONArray(i);
                    this.AllianceBookmarksList.Add(new LogicLong(value.GetJSONNumber(0).GetIntValue(), value.GetJSONNumber(1).GetIntValue()));
                }
            }

            LogicJSONArray avatarStreamArray = jsonObject.GetJSONArray(GameDocument.JSON_ATTRIBUTE_AVATAR_STREAM_LIST);

            if (avatarStreamArray != null)
            {
                this.AvatarStreamList.EnsureCapacity(avatarStreamArray.Size());

                for (int i = 0; i < avatarStreamArray.Size(); i++)
                {
                    LogicJSONArray value = avatarStreamArray.GetJSONArray(i);
                    this.AvatarStreamList.Add(new LogicLong(value.GetJSONNumber(0).GetIntValue(), value.GetJSONNumber(1).GetIntValue()));
                }
            }

            this.SetLogicId(this.Id);
        }

        /// <summary>A game update can append rows to variables.csv. The avatar keeps exactly the variables of its document, so older ones need the new rows.</summary>
        private static void AddNewVariables(LogicJSONObject avatar)
        {
            LogicDataTable table = LogicDataTables.GetTable(LogicDataType.VARIABLE);
            LogicJSONArray variables = avatar.GetJSONArray("m_pVariables");

            if (variables == null)
            {
                variables = new LogicJSONArray(table.GetItemCount());
                avatar.Put("m_pVariables", variables);
            }

            for (int i = variables.Size(); i < table.GetItemCount(); i++)
            {
                variables.Add(new LogicJSONNumber(((LogicVariableData) table.GetItemAt(i)).GetDefaultValue()));
            }
        }

        public struct RecentlyEnemy
        {
            public readonly LogicLong AvatarId;
            public readonly int Timestamp;

            public RecentlyEnemy(LogicLong id, int timestamp)
            {
                this.AvatarId = id;
                this.Timestamp = timestamp;
            }
        }
    }
}
