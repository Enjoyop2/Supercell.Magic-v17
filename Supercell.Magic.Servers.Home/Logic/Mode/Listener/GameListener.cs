namespace Supercell.Magic.Servers.Home.Logic.Mode.Listener
{
    using System.Collections.Generic;
    using Supercell.Magic.Logic.Avatar;
    using Supercell.Magic.Logic.Command.Server;
    using Supercell.Magic.Servers.Core.Network;
    using Supercell.Magic.Servers.Core.Network.Message;
    using Supercell.Magic.Servers.Core.Network.Message.Request;
    using Supercell.Magic.Servers.Core.Network.Request;
    using Supercell.Magic.Logic.Manager;
    using Supercell.Magic.Logic.Command;
    using Supercell.Magic.Servers.Core.Network.Message.Account;
    using Supercell.Magic.Titan.Math;
    using Supercell.Magic.Logic.Mode;
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Servers.Core.Helper;
    using Supercell.Magic.Servers.Core.Network.Message.Session;
    using Supercell.Magic.Titan.Json;
    using Supercell.Magic.Titan.Util;

    public class GameListener : LogicGameListener
    {
        private readonly GameMode m_gameMode;
        private readonly List<PublishAllianceNoticeRequestMessage> m_noticePayments = new();

        internal bool HasNoticePayment => this.m_noticePayments.Count != 0;

        public GameListener(GameMode gameMode)
        {
            this.m_gameMode = gameMode;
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
            // Send the debited avatar to Game before a fast rejection can queue a refund there.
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
            // 5993 rejects a non-officer locally before debiting gold. Never credit that attempt.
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
                games.GetJoinedAllianceId(), games.GetLastParticipatedGamesId(), task.InstanceId);
        }

        public override void CompleteAllianceGamesTask(LogicTask task, int gamesId)
        {
            var games = this.m_gameMode.GetLogicGameMode().GetLevel().GetAllianceGamesManager();
            this.m_gameMode.GetAvatarChangeListener().SendGamesAction(LogicCommandType.ALLIANCE_GAMES_COMPLETE_TASK,
                games.GetJoinedAllianceId(), gamesId, task.InstanceId);
        }

        public override void FinishCompletingAllianceGamesTask(LogicTask task)
        {
            var games = this.m_gameMode.GetLogicGameMode().GetLevel().GetAllianceGamesManager();
            this.m_gameMode.GetAvatarChangeListener().SendGamesAction(LogicCommandType.ALLIANCE_GAMES_TASK_COMPLETED,
                games.GetJoinedAllianceId(), games.GetLastParticipatedGamesId(), task.InstanceId);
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

        public override void Slot1272(LogicLong id, string notes)
        {
            this.m_gameMode.GetAvatarChangeListener().SendWarAction(new AllianceWarActionMessage
            {
                Action = LogicCommandType.SET_WAR_NOTES, TargetId = id, Text = notes
            });
        }

        public override void Slot1280(LogicLong id, bool value)
        {
            this.m_gameMode.GetAvatarChangeListener().SendWarAction(new AllianceWarActionMessage
            {
                Action = LogicCommandType.WAR_CALL_FOR_TARGET, TargetId = id, Selected = value
            });
        }

        public override void ReadyForNextStageAttack()
        {
            this.m_gameMode.OfferBuilderBaseAttackStage();
        }

        private (int Uid, string Product, string Claim)? m_scidOffer;

        public override void StartScidOfferPurchase(int offerUid, string value16, string value32)
        {
            // claimScidItemResult submits a Chronos item here and does not also send 10271.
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

        public override void Slot464()
        {
            this.LegendShield = -1;
        }

        internal void ClearLegendActions()
        {
            this.LegendSignup = false;
            this.LegendLayoutChanged = false;
            this.LegendShield = 0;
        }

        public override void MatchmakingCommandExecuted()
        {
            this.m_gameMode.GetSession().SendMessage(new GameMatchmakingMessage
            {
                MatchmakingType = GameMatchmakingMessage.GameMatchmakingType.DEFAULT
            }, 9);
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