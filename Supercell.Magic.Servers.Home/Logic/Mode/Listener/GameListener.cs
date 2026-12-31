namespace Supercell.Magic.Servers.Home.Logic.Mode.Listener
{
    using System.Collections.Generic;
    using Supercell.Magic.Logic.Avatar;
    using Supercell.Magic.Logic.Helper;
    using Supercell.Magic.Logic.Command.Server;
    using Supercell.Magic.Servers.Core.Network;
    using Supercell.Magic.Servers.Core.Network.Message;
    using Supercell.Magic.Servers.Core.Network.Message.Request;
    using Supercell.Magic.Servers.Core.Network.Request;
    using Supercell.Magic.Logic.Manager;
    using Supercell.Magic.Logic.Command;
    using Supercell.Magic.Servers.Core.Network.Message.Account;
    using Supercell.Magic.Titan.Math;
    using Supercell.Magic.Logic.Message.Avatar.Stream;
    using Supercell.Magic.Logic.Mode;
    using Supercell.Magic.Logic.Offer;
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Servers.Core.Helper;
    using Supercell.Magic.Servers.Core.Network.Message.Session;
    using Supercell.Magic.Titan.Json;
    using Supercell.Magic.Titan.Util;

    public class GameListener : LogicGameListener
    {
        private readonly GameMode m_gameMode;
        private readonly List<PublishAllianceNoticeRequestMessage> m_noticePayments = new();

        /// <summary>The star bonuses of the player that this home can still pay out.</summary>
        internal List<StarBonusDeliveryEntry> StarBonusDeliveries { get; } = new();
        internal List<long> ExecutedDeliveries { get; } = new();

        internal bool HasNoticePayment => this.m_noticePayments.Count != 0;

        public GameListener(GameMode gameMode)
        {
            this.m_gameMode = gameMode;
        }

        public override LogicDeliveryEntry CanDeliver(LogicDeliveryEntry entry)
        {
            // The client only names the delivery. The rewards come from the battle.
            return entry is StarBonusDeliveryEntry ? this.StarBonusDeliveries.Find(stored => stored.GetId() == entry.GetId()) : null;
        }

        public override void Delivered(LogicDeliveryEntry entry, LogicDeliveryResult result)
        {
            this.StarBonusDeliveries.Remove((StarBonusDeliveryEntry)entry);
            this.ExecutedDeliveries.Add(entry.GetId());
        }

        internal bool ReengagementBattleRequested { get; private set; }

        public override void BeginReengagementBattleVersusOwnVillage()
        {
            this.ReengagementBattleRequested = true;
        }

        public override void PublishAllianceNotice(int cost)
        {
            var player = this.m_gameMode.GetPlayerAvatar();
            this.m_noticePayments.Add(new PublishAllianceNoticeRequestMessage
            {
                AllianceId = player.GetAllianceId().Clone(),
                MemberId = player.GetId().Clone(),
                Cost = cost
            });
        }

        internal void SendNoticePayments()
        {
            // Send the debit before a rejection can trigger a refund.
            foreach (var request in this.m_noticePayments)
            {
                ServerRequestManager.Create(request, ServerManager.GetDocumentSocket(11, request.AllianceId), onComplete: args =>
                {
                    var response = args.ResponseMessage as PublishAllianceNoticeResponseMessage;
                    if (response?.Success != true)
                        SendNoticeFailure(request.MemberId, response?.ErrorCode ?? 1, request.Cost);
                });
            }
            this.m_noticePayments.Clear();
        }

        public override void PublishAllianceNoticeFailed()
        {
            var player = this.m_gameMode.GetPlayerAvatar();
            if (player != null && player.GetAllianceRole() is not (LogicAvatarAllianceRole.LEADER or LogicAvatarAllianceRole.CO_LEADER))
                SendNoticeFailure(player.GetId(), 2, 0);
        }

        private static void SendNoticeFailure(LogicLong memberId, int error, int cost)
        {
            var command = new LogicPublishAllianceNoticeFailedCommand();
            command.SetErrorCode(error);
            command.SetGoldCount(cost);
            ServerMessageManager.SendMessage(new GameAllowServerCommandMessage { AccountId = memberId, ServerCommand = command }, 9);
        }

        public override void StartAllianceGamesTaskReservation(LogicLong allianceId, int taskId)
        {
            var games = this.m_gameMode.GetLogicGameMode().GetLevel().GetAllianceGamesManager();
            if (games.GetParticipationStatus() == LogicAllianceGamesManager.STATUS_PARTICIPATING &&
                games.Save().GetJSONNumber("cooldown").GetIntValue() <= this.m_gameMode.GetLogicGameMode().GetCurrentTime())
                this.m_gameMode.GetAvatarChangeListener().SendGamesAction(LogicCommandType.ALLIANCE_GAMES_START_TASK_RESERVATION,
                    allianceId, games.GetLastParticipatedGamesId(), taskId);
        }

        public override void DiscardAllianceGamesTask(LogicTask task)
        {
            var games = this.m_gameMode.GetLogicGameMode().GetLevel().GetAllianceGamesManager();
            this.m_gameMode.GetAvatarChangeListener().SendGamesAction(LogicCommandType.ALLIANCE_GAMES_DISCARD_TASK,
                games.GetJoinedAllianceId(), games.GetLastParticipatedGamesId(), task.GetInstanceId());
        }

        public override void CompleteAllianceGamesTask(LogicTask task, int gamesId)
        {
            var games = this.m_gameMode.GetLogicGameMode().GetLevel().GetAllianceGamesManager();
            this.m_gameMode.GetAvatarChangeListener().SendGamesAction(LogicCommandType.ALLIANCE_GAMES_COMPLETE_TASK,
                games.GetJoinedAllianceId(), gamesId, task.GetInstanceId());
        }

        public override void FinishCompletingAllianceGamesTask(LogicTask task)
        {
            var games = this.m_gameMode.GetLogicGameMode().GetLevel().GetAllianceGamesManager();
            this.m_gameMode.GetAvatarChangeListener().SendGamesAction(LogicCommandType.ALLIANCE_GAMES_TASK_COMPLETED,
                games.GetJoinedAllianceId(), games.GetLastParticipatedGamesId(), task.GetInstanceId());
        }

        public override void FinaliseAllianceGamesScore(LogicLong allianceId, int gamesId)
        {
            this.m_gameMode.GetAvatarChangeListener().SendGamesAction(LogicCommandType.ALLIANCE_GAMES_FINALISE_ALLIANCE_SCORE, allianceId, gamesId, 0);
        }

        public override void StartSendWarLeagueBonuses(LogicLong warLeagueId, LogicArrayList<LogicLong> playerIds)
        {
            if (warLeagueId != null)
                this.m_gameMode.GetAvatarChangeListener().SendWarAction(new AllianceWarActionMessage
                {
                    Action = LogicCommandType.SEND_WAR_LEAGUE_BONUSES, EntryId = warLeagueId,
                    Included = AvatarChangeListener.WarIds(playerIds)
                });
        }

        public override void WarNotesChanged(LogicLong id, string notes)
        {
            this.m_gameMode.GetAvatarChangeListener().SendWarAction(new AllianceWarActionMessage
            {
                Action = LogicCommandType.SET_WAR_NOTES, TargetId = id, Text = notes
            });
        }

        public override void WarTargetCalled(LogicLong id, bool cancelReservation)
        {
            this.m_gameMode.GetAvatarChangeListener().SendWarAction(new AllianceWarActionMessage
            {
                Action = LogicCommandType.WAR_CALL_FOR_TARGET, TargetId = id, Selected = cancelReservation
            });
        }

        public override void ReadyForNextStageAttack()
        {
            this.m_gameMode.OfferBuilderBaseAttackStage();
        }

        private (int Uid, string Product, string Claim)? m_scidOffer;

        public override void StartScidOfferPurchase(int offerUid, string value16, string value32)
        {
            this.m_scidOffer = (offerUid, value16, BillingOffer.TransactionId(value32));
        }

        internal BillingOffer GetBillingOffer()
        {
            var level = this.m_gameMode.GetLogicGameMode().GetLevel();
            var offers = level.GetOfferManager().GetOffers();
            for (int i = 0; i < offers.Size(); i++)
            {
                var offer = offers[i];
                if (offer.GetState() is not (1 or 2))
                    continue;

                var package = offer.GetConfiguration().GetBillingPackage();
                var bundle = offer.GetDeliverableBundle();
                if (package == null || bundle == null || !offer.CheckAvailable(false) || !bundle.CanBeDeliver(level, true))
                    continue;

                var claim = this.m_scidOffer;
                if (claim.HasValue && claim.Value.Uid != offer.GetUid())
                    continue;
                if (claim.HasValue)
                {
                    string product = claim.Value.Product;
                    string suffix = $":chronos:{-offer.GetUid()}-{offer.GetConfiguration().GetImpressionId()}";
                    if (!offer.IsChronosOffer() || string.IsNullOrWhiteSpace(product) || claim.Value.Claim == null ||
                        !(product.EndsWith(suffix, System.StringComparison.Ordinal) ||
                          product.Contains(suffix + ":", System.StringComparison.Ordinal)))
                        continue;
                }

                int seconds = offer.GetSecondsLeft();
                return new BillingOffer
                {
                    Uid = offer.GetUid(), State = offer.GetState(),
                    Scid = claim.HasValue || package.IsSCIDStore() && offer.ContainsPass(),
                    ClaimProduct = claim?.Product, ClaimId = claim?.Claim,
                    Expires = seconds == int.MaxValue ? int.MaxValue : level.GetGameMode().GetCurrentTime() + seconds,
                    Package = package, Bundle = bundle
                };
            }
            this.m_scidOffer = null;
            return null;
        }

        private readonly List<AllianceTradeMessage> m_trades = new();

        public override void InitiateCollectionItemTrade(LogicCollectionItemData source, LogicCollectionItemData target) =>
            this.Trade(null, source, 1, target, 1, 0);

        public override void TradeCollectionItem(long id, LogicCollectionItemData source, LogicCollectionItemData target, int cost) =>
            this.Trade(id, source, 1, target, 1, cost);

        public override void InitiateCraftingResourceTrade(LogicResourceData source, int count, LogicResourceData target, int requested) =>
            this.Trade(null, source, count, target, requested, 0);

        public override void TradeCraftingResources(long id, LogicResourceData source, int count, LogicResourceData target, int requested, int diamonds) =>
            this.Trade(id, source, count, target, requested, diamonds);

        private void Trade(long? id, LogicData source, int count, LogicData target, int requested, int diamonds)
        {
            var player = this.m_gameMode.GetPlayerAvatar();
            var level = this.m_gameMode.GetLogicGameMode().GetLevel();
            this.m_trades.Add(new AllianceTradeMessage
            {
                AccountId = player.GetAllianceId()?.Clone() ?? 0L, MemberId = player.GetId().Clone(), OfferId = id,
                Source = source.GetGlobalID(), Count = count, Target = target.GetGlobalID(), Requested = requested,
                Diamonds = diamonds, EventId = source is LogicCollectionItemData
                    ? level.GetCollectionItemManager().GetSeason() : level.GetCraftingManager()?.GetEventId() ?? 0
            });
        }

        internal void SendTrades()
        {
            foreach (var action in this.m_trades)
                ServerMessageManager.SendMessage(action, 11);
            this.m_trades.Clear();
        }

        public override void SignUpForLeagueGroup() => this.LeagueSignup = true;

        public override void LayoutShareCodeRequested(int villageType, int layoutId, bool draft, LogicData districtData)
        {
            var level = this.m_gameMode.GetLogicGameMode().GetLevel();
            var response = Core.Database.SharedLayouts.Publish(level, villageType, layoutId, draft);
            response.Encode();
            this.m_gameMode.GetSession().SendPiranhaMessage(response, 1);
        }

        internal bool LeagueSignup { get; private set; }
        internal bool LegendSignup { get; private set; }
        internal bool LegendLayoutChanged { get; private set; }
        internal int LegendShield { get; private set; }

        public override void SignUpLegendaryMatchmaking()
        {
            this.LegendSignup = true;
        }

        public override void UpdatedLegendaryDefenceSetup()
        {
            this.LegendLayoutChanged = true;
        }

        public override void BuyLegendShieldStarted(LogicShieldData data)
        {
            this.LegendShield = data.GetGlobalID();
        }

        public override void ShieldBroken()
        {
            this.LegendShield = -1;
        }

        internal void ClearLegendActions()
        {
            this.LeagueSignup = false;
            this.LegendSignup = false;
            this.LegendLayoutChanged = false;
            this.LegendShield = 0;
        }

        internal GameMatchmakingMessage.GameMatchmakingType MatchmakingType { get; set; }

        public override void MatchmakingCommandExecuted()
        {
            this.m_gameMode.GetSession().SearchEnemy(this.MatchmakingType);
            this.m_gameMode.SetShouldDestruct();
        }

        public override LogicJSONObject ParseCompressedHomeJSON(byte[] compressed, int length)
        {
            ZLibHelper.DecompressInMySQLFormat(compressed, out byte[] homeJSON);
            return LogicJSONParser.ParseObject(LogicStringUtil.CreateString(homeJSON, 0, homeJSON.Length));
        }

        public override void NameChanged(string name)
        {
            this.m_gameMode.GetAvatarChangeListener().NameChanged(name, this.m_gameMode.GetPlayerAvatar().GetNameChangeState());
        }
    }
}