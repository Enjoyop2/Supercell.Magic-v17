namespace Supercell.Magic.Servers.Game.Logic
{
    using System.Collections.Generic;
    using System.Linq;
    using Supercell.Magic.Logic.Avatar;
    using Supercell.Magic.Logic.Command;
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.Command.Server;
    using Supercell.Magic.Logic.Message.Avatar.Stream;
    using Supercell.Magic.Logic.Mode;
    using Supercell.Magic.Logic.Util;
    using Supercell.Magic.Servers.Core;
    using Supercell.Magic.Servers.Core.Database;
    using Supercell.Magic.Servers.Core.Database.Document;
    using Supercell.Magic.Servers.Core.Network;
    using Supercell.Magic.Servers.Core.Network.Message;
    using Supercell.Magic.Servers.Core.Network.Message.Account;
    using Supercell.Magic.Servers.Core.Network.Message.Request.Stream;
    using Supercell.Magic.Servers.Core.Network.Message.Session;
    using Supercell.Magic.Servers.Core.Network.Request;
    using Supercell.Magic.Servers.Core.Util;

    using Supercell.Magic.Servers.Game.Session;
    using Supercell.Magic.Titan.DataStream;
    using Supercell.Magic.Titan.Math;

    public class GameAvatar : GameDocument
    {
        public GameSession CurrentSession { get; set; }
        private GameHomeLock m_currentHomeLock;
        public GameHomeLock CurrentHomeLock
        {
            get => this.m_currentHomeLock?.Expired == true ? null : this.m_currentHomeLock;
            set => this.m_currentHomeLock = value;
        }

        private readonly HashSet<LogicServerCommand> m_appliedCommands = new();
        private HashSet<LogicServerCommand> m_battleSnapshot;
        internal LegendAttackResults LegendAttacks { get; private set; }
        internal long? LastSessionId { get; private set; }

        public bool PendingAllianceJoinResponse { get; set; }

        public GameAvatar() : base() { }
        public GameAvatar(LogicLong id) : base(id) { }

        public GameHomeState CreateHomeState(int layoutId = 0, int mapId = 0)
        {
            // A fresh Home already has the latest calendar.
            for (int i = this.ServerCommands.Size() - 1; i >= 0; i--)
                if (this.ServerCommands[i] is LogicUpdateCalendarEventsCommand)
                    this.ServerCommands.Remove(i);

            if (this.CurrentSession != null)
            {
                this.ApplyDonationRefunds();
                Core.War.LeagueMedals.Refresh(this);
                Core.Capital.CapitalBalance.Refresh(this);
                if (this.LogicClientAvatar.IsInAlliance())
                    Core.Capital.CapitalStore.Read(this.LogicClientAvatar.GetAllianceId()).ApplyArmy(this.LogicClientAvatar);
                SeasonResults.Refresh(true);
                this.DetachAppliedCommands();
                this.m_appliedCommands.Clear();
                this.m_battleSnapshot = null;
                this.LastSessionId = this.CurrentSession.Id;
                RankedLeague.Refresh(this, TimeUtil.GetTimestamp());
            }
            if (this.LogicClientAvatar.GetMatchmakingType() == 1)
                LegendLeague.Open(this, TimeUtil.GetTimestamp());

            this.LogicClientHome.SetLegendShieldDurationSeconds(LogicMath.Max(0, this.LegendShieldEndTime - TimeUtil.GetTimestamp()));

            return new GameHomeState
            {
                Home = this.LogicClientHome,
                PlayerAvatar = this.LogicClientAvatar,
                LegendsMatchmakingInfo = this.LegendsMatchmakingInfo,
                SaveTime = this.SaveTime,
                LastPlayerSaveTime = this.LastPlayerSaveTime,
                MaintenanceTime = this.MaintenanceTime,
                ServerCommands = this.ServerCommands,
                StarBonusDeliveries = new List<StarBonusDeliveryEntry>(this.StarBonusDeliveries),
                LayoutId = layoutId,
                MapId = mapId
            };
        }

        internal bool UpdateDeliveries(GameStateCallbackMessage turn)
        {
            bool changed = this.StarBonusDeliveries.RemoveAll(entry => turn.ExecutedDeliveries.Contains(entry.GetId())) > 0;
            // An open home does not know this battle: its next turn also takes the counted stars back.
            bool isLate = this.CurrentSession?.Id == turn.SessionId && this.CurrentSession.GameState is GameHomeState;

            if (turn.StarBonusDelivery == null || isLate || this.StarBonusDeliveries.Exists(entry => entry.GetId() == turn.StarBonusDelivery.GetId()))
                return changed;

            this.StarBonusDeliveries.Add(turn.StarBonusDelivery);
            return true;
        }

        internal void ReceiveDonation(LogicAllianceUnitReceivedCommand delivery, AllianceUnitDonateResponseMessage receipt)
        {
            this.m_deliveries.Add(delivery, receipt);
            this.AddServerCommand(delivery);
            if (this.m_deliveries.ContainsKey(delivery))
                GameAvatarManager.Save(this);
        }

        internal bool DonationFits(LogicServerCommand command)
        {
            if (!this.m_deliveries.TryGetValue(command, out var receipt))
                return true;
            return this.LogicClientAvatar.GetAllianceCastleFreeCapacity(receipt.Data.GetProductionQueueType()) >= receipt.Data.GetHousingSpace();
        }

        internal void FinishDelivery(LogicServerCommand command, bool rejected)
        {
            if (!this.m_deliveries.Remove(command, out var receipt))
                return;

            ServerMessageManager.SendMessage(new AllianceUnitDonateResponseMessage
            {
                AccountId = receipt.AccountId, StreamId = receipt.StreamId, MemberId = receipt.MemberId,
                Data = receipt.Data, DeliveryComplete = true, Success = !rejected
            }, 11);
            if (rejected)
                ReturnPayment(receipt);
        }

        private static void ReturnPayment(AllianceUnitDonateResponseMessage receipt)
        {
            receipt.AccountId = receipt.MemberId;
            if (ServerManager.GetDocumentSocket(ServerCore.Type, receipt.MemberId) != ServerCore.Socket)
                ServerMessageManager.SendMessage(receipt, 9);
            else if (GameAvatarManager.TryGet(receipt.MemberId, out var donor))
                donor.RefundDonation(receipt);
        }

        internal void RefundDonation(AllianceUnitDonateResponseMessage response)
        {
            if (!response.Success || response.DebitAmount <= 0 || !this.Id.Equals(response.MemberId))
                return;

            var data = LogicDataTables.GetDataById(response.DebitId);
            if (data is not (LogicResourceData or LogicCombatItemData))
                return;
            LogicDataSlot.AddCount(this.DonationRefunds, data, response.DebitAmount);
            this.RefundedFreeDiamonds += response.FreeDiamonds;
            GameAvatarManager.Save(this);
        }

        private void ApplyDonationRefunds()
        {
            if (this.DonationRefunds.Size() == 0)
                return;
            var avatar = this.LogicClientAvatar;
            for (int i = 0; i < this.DonationRefunds.Size(); i++)
            {
                var refund = this.DonationRefunds[i];
                if (refund.GetData() == LogicDataTables.GetDiamondsData())
                    avatar.SetDiamonds(avatar.GetDiamonds() + refund.GetCount());
                else if (refund.GetData() is LogicResourceData resource)
                    avatar.SetResourceCount(resource, avatar.GetResourceCount(resource) + refund.GetCount());
                else if (refund.GetData() is LogicCombatItemData unit)
                    avatar.SetUnitCount(unit, avatar.GetUnitCount(unit) + refund.GetCount());
            }
            avatar.SetFreeDiamonds(avatar.GetFreeDiamonds() + this.RefundedFreeDiamonds);
            this.DonationRefunds.Clear();
            this.RefundedFreeDiamonds = 0;
            GameAvatarManager.Save(this);
        }

        public bool HasServerCommandOfType(LogicCommandType type)
        {
            for (int i = 0; i < this.ServerCommands.Size(); i++)
            {
                if (this.ServerCommands[i].GetCommandType() == type)
                    return true;
            }

            return false;
        }

        public void AddRecentlyMatchedEnemy(LogicLong id)
        {
            if (this.RecentlyMatchedEnemies.Size() > 50)
                this.RecentlyMatchedEnemies.Remove(0);
            this.RecentlyMatchedEnemies.Add(new RecentlyEnemy(id, TimeUtil.GetTimestamp()));
        }

        public bool HasRecentlyMatchedWithEnemy(LogicLong id)
        {
            int timestamp = TimeUtil.GetTimestamp();

            for (int i = 0; i < this.RecentlyMatchedEnemies.Size(); i++)
            {
                RecentlyEnemy enemy = this.RecentlyMatchedEnemies[i];

                if (LogicLong.Equals(enemy.AvatarId, id) && timestamp - enemy.Timestamp <= 60 * 15)
                    return true;
            }

            return false;
        }

        internal void QueueServerCommand(LogicServerCommand serverCommand)
        {
            int id = -1;

            for (int i = 0; i < this.ServerCommands.Size(); i++)
            {
                if (this.ServerCommands[i].GetId() > id)
                {
                    id = this.ServerCommands[i].GetId();
                }
            }

            serverCommand.SetId(id + 1);
            this.ServerCommands.Add(serverCommand);
        }

        internal void BeginSimulation(GameState state)
        {
            this.m_battleSnapshot = this.m_appliedCommands.Count == 0 ? null : new HashSet<LogicServerCommand>(this.m_appliedCommands);
            if (state is GameMatchedAttackState { CapitalContext: null } attack && (attack.Ranked || state.PlayerAvatar.GetMatchmakingType() == 1))
                this.LegendAttacks ??= new LegendAttackResults();
            this.LegendAttacks?.Begin(state);
        }

        internal bool ReceiveLegendTurn(GameStateCallbackMessage turn, bool wasLegend, out long? completed)
        {
            completed = null;
            bool retired = this.LastSessionId != turn.SessionId;
            if (turn.LegendReplayId.HasValue || (wasLegend && retired && turn.HomeJSON == null))
                this.LegendAttacks ??= new LegendAttackResults();
            if (this.LegendAttacks == null)
                return wasLegend && retired;
            return this.LegendAttacks.Receive(this, turn, retired, out completed);
        }

        internal void TrackSeasonResult(SeasonAward award)
        {
            foreach (var command in award.Commands())
            {
                this.m_appliedCommands.Add(command);
                if (this.CurrentSession.GameState is GameHomeState)
                    this.AddServerCommand(command);
                else
                    this.QueueServerCommand(command);
            }
        }

        internal IEnumerable<LogicServerCommand> UnappliedCommands()
        {
            for (int i = 0; i < this.ServerCommands.Size(); i++)
                if (!this.m_appliedCommands.Contains(this.ServerCommands[i]))
                    yield return this.ServerCommands[i];
        }

        internal void DetachAppliedCommands()
        {
            for (int i = this.ServerCommands.Size() - 1; i >= 0; i--)
                if (this.m_appliedCommands.Contains(this.ServerCommands[i]))
                    this.ServerCommands.Remove(i);
        }

        internal void TrackOfflineDefense(LogicChangeDefenderScoreCommand command)
        {
            this.m_appliedCommands.Add(command);
        }

        internal void ReconcileAppliedCommands(GameStateCallbackMessage turn)
        {
            if (this.m_appliedCommands.Count == 0)
                return;

            // Only an explicit acknowledgement confirms execution.
            for (int i = 0; i < (turn.ExecutedServerCommands?.Size() ?? 0); i++)
            {
                var acknowledged = turn.ExecutedServerCommands[i];
                this.m_appliedCommands.RemoveWhere(c => c.GetId() == acknowledged.GetId() &&
                                                       c.GetCommandType() == acknowledged.GetCommandType());
            }
            if (this.m_appliedCommands.Count == 0)
                return;
            var avatar = this.LogicClientAvatar;
            var previous = avatar.GetLevel();
            try
            {
                var level = new LogicGameMode().GetLevel();
                level.SetVisitorAvatar(avatar);
                foreach (var command in this.m_appliedCommands)
                {
                    if (turn.HomeJSON == null && this.m_battleSnapshot?.Contains(command) == true)
                        continue;
                    command.Execute(level);
                }
            }
            finally
            {
                avatar.SetLevel(previous);
            }
        }

        public void UpdateFromHome(LogicClientAvatar avatar)
        {
            var previous = this.LogicClientAvatar;
            if (this.HasServerCommandOfType(LogicCommandType.BUILDER_BASE_SCORE_CHANGED))
                avatar.SetBuilderBaseTrophies(previous.GetBuilderBaseTrophies());

            var missions = LogicDataTables.GetTable(LogicDataType.CAPITAL_MISSION);
            for (int i = 0; i < missions.GetItemCount(); i++)
            {
                var mission = (LogicCapitalMissionData)missions.GetItemAt(i);
                if (previous.IsMissionCompleted(mission))
                {
                    avatar.SetMissionCompleted(mission, true);
                    if (mission.GetLinkedMissionData() is LogicData linked && previous.IsMissionCompleted(linked))
                        avatar.SetMissionCompleted(linked, true);
                }
            }
            if (!this.m_appliedCommands.Any(c => c is LogicAvatarTournamentResultCommand or LogicDiamondsAddedCommand))
                SeasonResults.RestoreMissing(this.Id, previous, avatar);
            if (previous.IsInAlliance() && LogicLong.Equals(previous.GetAllianceId(), avatar.GetAllianceId()))
            {
                int high = previous.GetVariableByName("CapitalRaidSeenIdHigh");
                int low = previous.GetVariableByName("CapitalRaidSeenIdLow");
                if (high != 0 || low != 0)
                    avatar.MarkCapitalRaidAsSeen(new LogicLong(high, low));
                // Stream can change the clan level during combat.
                avatar.SetAllianceExpLevel(previous.GetAllianceExpLevel());
            }
            else
            {
                for (int i = this.ServerCommands.Size() - 1; i >= 0; i--)
                    if (this.ServerCommands[i] is LogicAllianceExpEarnedCommand)
                        this.ServerCommands.Remove(i);
            }
            this.UpdateAvatar(avatar);
        }

        public bool ApplyWarPromotion(long allianceId, LogicAllianceExpEarnedCommand promotion, DocumentDatabase players, bool allowDecrease = false)
        {
            var avatar = this.LogicClientAvatar;
            if (!avatar.IsInAlliance() || (long)avatar.GetAllianceId() != allianceId || this.HasServerCommandOfType(LogicCommandType.LEAVE_ALLIANCE))
                return true;

            int previous = avatar.GetAllianceExpLevel();
            var previousLevel = avatar.GetLevel();
            var level = new LogicGameMode().GetLevel();
            try
            {
                level.SetVisitorAvatar(avatar);
                promotion.Execute(level);
            }
            finally
            {
                avatar.SetLevel(previousLevel);
            }

            if (avatar.GetAllianceExpLevel() == previous || !allowDecrease && avatar.GetAllianceExpLevel() < previous)
            {
                avatar.SetAllianceExpLevel(previous);
                return true;
            }

            bool saved = false;
            try
            {
                saved = players.InsertOrUpdate(this.Id, ServerDocument.Save(this)).GetAwaiter().GetResult().Success;
                if (!saved)
                    return false;
            }
            finally
            {
                if (!saved)
                    avatar.SetAllianceExpLevel(previous);
            }

            if (this.CurrentSession?.GameState is GameHomeState)
                this.AddServerCommand(promotion);
            return true;
        }

        internal bool QueueWarReward(long warId, LogicWarLootAwardedCommand reward, DocumentDatabase players)
        {
            if (!this.m_receivedWarRewards.Add(warId))
                return true;

            // Persist the receipt and command together before sending.
            this.QueueServerCommand(reward);
            bool saved = false;
            try
            {
                saved = players.InsertOrUpdate(this.Id, ServerDocument.Save(this)).GetAwaiter().GetResult().Success;
            }
            finally
            {
                if (!saved)
                {
                    this.ServerCommands.Remove(this.ServerCommands.Size() - 1);
                    this.m_receivedWarRewards.Remove(warId);
                }
            }

            if (saved && this.CurrentSession?.GameState is GameHomeState)
                this.CurrentSession.SendMessage(new HomeServerCommandAllowedMessage { ServerCommand = reward }, 10);

            return saved;
        }

        public void AddServerCommand(LogicServerCommand serverCommand)
        {
            this.QueueServerCommand(serverCommand);

            if (this.CurrentSession != null && this.CurrentSession.GameState != null)
            {
                if (serverCommand is LogicPublishAllianceNoticeFailedCommand refund && refund.GetGoldCount() > 0)
                    GameAvatarManager.Save(this);
                this.CurrentSession.SendMessage(new HomeServerCommandAllowedMessage
                {
                    ServerCommand = serverCommand
                }, 10);
            }
            else
            {
                GameAvatarManager.ExecuteServerCommandsInOfflineMode(this);
                GameAvatarManager.Save(this);
            }
        }

        public void AddAllianceBookmark(LogicLong allianceId)
        {
            int index = this.AllianceBookmarksList.IndexOf(allianceId);

            if (index == -1)
            {
                this.AllianceBookmarksList.Add(allianceId);
            }
        }

        public void RemoveAllianceBookmark(LogicLong allianceId)
        {
            int index = this.AllianceBookmarksList.IndexOf(allianceId);

            if (index != -1)
            {
                this.AllianceBookmarksList.Remove(index);
            }
        }

        private void AddAvatarStreamEntry(AvatarStreamEntry entry)
        {
            if (this.AvatarStreamList.Size() > 50)
                this.RemoveAvatarStreamEntry(this.AvatarStreamList[0]);
            this.AvatarStreamList.Add(entry.GetId());

            if (entry is BattleReportStreamEntry)
            {
                var saved = ServerGame.GameDatabase.InsertOrUpdate(this.Id, ServerDocument.Save(this)).GetAwaiter().GetResult();
                if (!saved.Success)
                {
                    Logging.Error($"GameAvatar.addAvatarStreamEntry: failed to save battle report {entry.GetId()} for {this.Id}: {saved.Message}");
                    return;
                }
            }
            else if (this.CurrentSession == null)
                GameAvatarManager.Save(this);

            this.PublishAvatarStreamEntry(entry);
        }

        internal void PublishAvatarStreamEntry(AvatarStreamEntry entry)
        {
            if (this.CurrentSession != null)
            {
                AvatarStreamEntryMessage avatarStreamEntryMessage = new AvatarStreamEntryMessage();
                avatarStreamEntryMessage.SetStreamEntry(entry);
                this.CurrentSession.SendPiranhaMessage(avatarStreamEntryMessage, 1);

                if (entry.IsNew())
                {
                    ServerMessageManager.SendMessage(new AvatarStreamSeenMessage
                    {
                        AccountId = entry.GetId()
                    }, 11);
                }
            }
        }

        public void RemoveAvatarStreamEntry(LogicLong streamId)
        {
            int index = this.AvatarStreamList.IndexOf(streamId);

            if (index != -1)
            {
                this.AvatarStreamList.Remove(index);

                ServerMessageManager.SendMessage(new RemoveAvatarStreamMessage
                {
                    AccountId = streamId
                }, ServerManager.GetDocumentSocket(11, this.Id));

                if (this.CurrentSession != null)
                {
                    AvatarStreamEntryRemovedMessage avatarStreamEntryRemovedMessage = new AvatarStreamEntryRemovedMessage();
                    avatarStreamEntryRemovedMessage.SetStreamEntryId(streamId);
                    this.CurrentSession.SendPiranhaMessage(avatarStreamEntryRemovedMessage, 1);
                }
                else
                {
                    GameAvatarManager.Save(this);
                }
            }
        }

        public bool ReceiveLegendDefense(LegendDayStore store, long replay, int score, bool won)
        {
            var stream = new ByteStream(16);
            stream.WriteVInt(-1);
            stream.WriteVInt(-1);
            stream.WriteInt(score);
            stream.WriteBoolean(won);
            stream.WriteBoolean(false);
            stream.ResetOffset();
            var command = new LogicChangeDefenderScoreCommand();
            command.Decode(stream);

            if (this.CurrentSession == null)
            {
                var copy = ServerDocument.Load<GameDocument>(ServerDocument.Save(this));
                var level = new LogicGameMode().GetLevel();
                level.SetVisitorAvatar(copy.LogicClientAvatar);
                if (command.Execute(level) != 0 || !store.CommitDefense(copy, replay, score, won))
                    return false;
                copy.LogicClientAvatar.SetLevel(null);
                this.LogicClientAvatar = copy.LogicClientAvatar;
                if (this.LastSessionId.HasValue)
                    this.TrackOfflineDefense(command);
                return true;
            }

            this.QueueServerCommand(command);
            bool saved = false;
            try
            {
                saved = store.CommitDefense(this, replay, score, won);
            }
            finally
            {
                if (!saved)
                    this.ServerCommands.Remove(this.ServerCommands.Size() - 1);
            }

            if (saved && this.CurrentSession.GameState is GameHomeState)
                this.CurrentSession.SendMessage(new HomeServerCommandAllowedMessage { ServerCommand = command }, 10);
            return saved;
        }

        public void OnAvatarStreamCreated(ServerRequestArgs args)
        {
            if (args.ErrorCode == ServerRequestError.Success && args.ResponseMessage.Success)
                this.AddAvatarStreamEntry(((CreateAvatarStreamResponseMessage) args.ResponseMessage).Entry);
            else
                Logging.Warning("GameAvatar.onAvatarStreamCreated: The stream server " + args.ResponseMessage.Sender + " could not create a stream.");
        }
    }
}
