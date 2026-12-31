namespace Supercell.Magic.Servers.Game.Network.Message
{
    using System;

    using Supercell.Magic.Logic.Avatar;
    using Supercell.Magic.Logic.Command;
    using Supercell.Magic.Logic.Command.Battle;
    using Supercell.Magic.Logic.Command.Server;
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.Home;
    using Supercell.Magic.Logic.Manager;
    using Supercell.Magic.Logic.Message;
    using Supercell.Magic.Logic.Message.Alliance;
    using Supercell.Magic.Logic.Message.Avatar;
    using Supercell.Magic.Logic.Message.Avatar.Stream;
    using Supercell.Magic.Logic.Message.Home;
    using Supercell.Magic.Servers.Core;
    using Supercell.Magic.Servers.Core.Database;
    using Supercell.Magic.Servers.Core.Database.Document;
    using Supercell.Magic.Servers.Core.Network;
    using Supercell.Magic.Servers.Core.Network.Message;
    using Supercell.Magic.Servers.Core.Network.Message.Account;
    using Supercell.Magic.Servers.Core.Network.Message.Core;
    using Supercell.Magic.Servers.Core.Network.Message.Request;
    using Supercell.Magic.Servers.Core.Network.Message.Request.Stream;
    using Supercell.Magic.Servers.Core.Network.Message.Session;
    using Supercell.Magic.Servers.Core.Network.Message.Session.Change;
    using Supercell.Magic.Servers.Core.Network.Request;
    using Supercell.Magic.Servers.Core.Util;
    using Supercell.Magic.Servers.Game.Logic;
    using Supercell.Magic.Servers.Game.Logic.Live;
    using Supercell.Magic.Servers.Game.Session;

    using Supercell.Magic.Titan.Math;
    using Supercell.Magic.Titan.Message;


    public class GameMessageManager : ServerMessageManager
    {
        public override Action Tick => Update;

        private static void Update()
        {
            WarDonationDelivery.Tick();
            GameAvatarManager.BuilderBase?.Tick();
            SeasonResults.Refresh();
            LegendMatchmaking.Tick();
            DeliverTradePayments();
        }

        private static int s_nextPaymentCheck;

        private static void DeliverTradePayments()
        {
            int now = TimeUtil.GetTimestamp();
            if (now < s_nextPaymentCheck)
                return;
            s_nextPaymentCheck = now + 1;
            try
            {
                foreach (var (receipt, payment) in TradePayments.Pending())
                {
                    if (ServerManager.GetDocumentSocket(9, payment.AccountId) != ServerCore.Socket ||
                        !GameAvatarManager.TryGet(payment.AccountId, out var player))
                        continue;

                    player.QueueServerCommand(payment.ServerCommand);
                    bool saved = false;
                    try
                    {
                        saved = TradePayments.Commit(receipt, player);
                    }
                    finally
                    {
                        if (!saved)
                            player.ServerCommands.Remove(player.ServerCommands.Size() - 1);
                    }
                    if (saved && player.CurrentSession?.GameState is GameHomeState)
                        player.CurrentSession.SendMessage(new HomeServerCommandAllowedMessage { ServerCommand = payment.ServerCommand }, 10);
                }
            }
            catch (Exception error)
            {
                Logging.Warning("Game will retry pending trade payments. " + error.Message);
            }
        }

        public override void OnReceiveAccountMessage(ServerAccountMessage message)
        {
            switch (message.GetMessageType())
            {
                case ServerMessageType.ALLIANCE_UNIT_DONATE_RESPONSE:
                    if (GameAvatarManager.TryGet(message.AccountId, out var donor))
                        donor.RefundDonation((AllianceUnitDonateResponseMessage)message);
                    break;
                case ServerMessageType.FRIEND_CHANGED:
                    FriendService.Notify((FriendChangedMessage)message);
                    break;
                case ServerMessageType.BUILDER_BASE_RESULT:
                    if (message.SenderType == 10)
                        GameAvatarManager.BuilderBase.Receive((BuilderBaseResultMessage)message);
                    break;
                case ServerMessageType.REVENGE_DEFENSE:
                    RevengeBattle.Finish((RevengeDefenseMessage)message);
                    break;
                case ServerMessageType.GAME_STATE_CALLBACK:
                    GameMessageManager.OnHomeStateCallbackMessageReceived((GameStateCallbackMessage)message);
                    break;
                case ServerMessageType.GAME_ALLOW_SERVER_COMMAND:
                    GameMessageManager.OnGameAllowServerCommandMessageReceived((GameAllowServerCommandMessage) message);
                    break;
                case ServerMessageType.ALLIANCE_LEAVED:
                    GameMessageManager.OnAllianceLeavedMessageReceived((AllianceLeavedMessage) message);
                    break;
                case ServerMessageType.CREATE_AVATAR_STREAM:
                    GameMessageManager.OnNewAvatarStreamMessageReceived((CreateAvatarStreamMessage) message);
                    break;

                case ServerMessageType.INITIALIZE_LIVE_REPLAY:
                case ServerMessageType.END_LIVE_REPLAY:
                case ServerMessageType.CLIENT_UPDATE_LIVE_REPLAY:
                case ServerMessageType.SERVER_UPDATE_LIVE_REPLAY:
                case ServerMessageType.LIVE_REPLAY_REMOVE_SPECTATOR:
                    LiveReplayManager.ReceiveMessage(message);
                    break;
            }
        }

        public static bool AcceptWarReward(GameAvatar document, GameAllowServerCommandMessage message, DocumentDatabase players)
        {
            return message.WarId > 0 && LogicLong.Equals(message.AccountId, document.Id) &&
                   message.ServerCommand is LogicWarLootAwardedCommand reward && document.QueueWarReward(message.WarId, reward, players);
        }

        private static void OnGameAllowServerCommandMessageReceived(GameAllowServerCommandMessage message)
        {
            if (message.ServerCommand is LogicApplyCraftingTradeResultCommand or LogicApplyCollectionItemTradeResultCommand)
            {
                s_nextPaymentCheck = 0;
                DeliverTradePayments();
                return;
            }
            if (message.FromAdmin)
            {
                ServerRequestManager.Acknowledge(message, AdminActions.Deliver(message));
                return;
            }
            if (GameAvatarManager.TryGet(message.AccountId, out GameAvatar document))
            {
                if (message.ServerCommand is LogicWarLootAwardedCommand)
                {
                    if (AcceptWarReward(document, message, ServerGame.GameDatabase))
                        ServerMessageManager.SendMessage(new WarRewardAckMessage { AccountId = message.AccountId, WarId = message.WarId }, ServerManager.GetWarSocket());
                }
                else if (message.ServerCommand is LogicAllianceUnitReceivedCommand delivery && message.Donation != null)
                    document.ReceiveDonation(delivery, message.Donation);
                else if (message.ServerCommand is LogicAllianceExpEarnedCommand promotion)
                    document.ApplyWarPromotion(message.AllianceId, promotion, ServerGame.GameDatabase);
                else
                    document.AddServerCommand(message.ServerCommand);
            }
        }

        private static void OnAllianceLeavedMessageReceived(AllianceLeavedMessage message)
        {
            if (GameAvatarManager.TryGet(message.AccountId, out GameAvatar document))
            {
                if (document.LogicClientAvatar.IsInAlliance() && document.LogicClientAvatar.GetAllianceId().Equals(message.AllianceId))
                {
                    LogicLeaveAllianceCommand logicLeaveAllianceCommand = new LogicLeaveAllianceCommand();
                    logicLeaveAllianceCommand.SetAllianceData(message.AllianceId);
                    document.AddServerCommand(logicLeaveAllianceCommand);
                }
            }
        }

        private static void OnNewAvatarStreamMessageReceived(CreateAvatarStreamMessage message)
        {
            if (GameAvatarManager.TryGet(message.AccountId, out GameAvatar document))
            {
                ServerRequestManager.Create(new CreateAvatarStreamRequestMessage
                {
                    OwnerId = document.Id,
                    Entry = message.Entry
                }, ServerManager.GetDocumentSocket(11, document.Id)).OnComplete = document.OnAvatarStreamCreated;
            }
        }
        
        public override void OnReceiveRequestMessage(ServerRequestMessage message)
        {
            switch (message.GetMessageType())
            {
                case ServerMessageType.ADMIN_REQUEST when message.SenderType == 0 && ((AdminRequestMessage)message).Operation != AdminOperation.MemberLevel ||
                    message.SenderType == 11 && ((AdminRequestMessage)message).Operation == AdminOperation.MemberLevel:
                    ServerRequestManager.SendResponse(AdminActions.Handle((AdminRequestMessage)message), message);
                    break;
                case ServerMessageType.WAR_PROMOTION_REQUEST:
                    var request = (WarPromotionRequestMessage)message;
                    if (request.SenderType != 11)
                        return;
                    bool applied = request.Level > 0 && request.Level <= LogicDataTables.GetAllianceLevelCount()
                        && GameAvatarManager.TryGet(request.AvatarId, out GameAvatar member)
                        && member.ApplyWarPromotion(request.AllianceId, new LogicAllianceExpEarnedCommand(request.Level), ServerGame.GameDatabase);
                    ServerRequestManager.SendResponse(new WarPromotionResponseMessage { Success = applied }, request);
                    break;
                case ServerMessageType.AVATAR_REQUEST:
                    GameMessageManager.OnAvatarRequestMessageReceived((AvatarRequestMessage) message);
                    break;
                case ServerMessageType.GAME_AVATAR_REQUEST:
                    GameMessageManager.OnGameAvatarRequestMessageReceived((GameAvatarRequestMessage) message);
                    break;
                case ServerMessageType.GAME_JOIN_ALLIANCE_REQUEST:
                    GameMessageManager.OnGameJoinAllianceRequestMessageReceived((GameJoinAllianceRequestMessage) message);
                    break;
                case ServerMessageType.GAME_CREATE_ALLIANCE_INVITATION_REQUEST:
                    GameMessageManager.OnGameCreateAllianceInvitationRequestMessageReceived((GameCreateAllianceInvitationRequestMessage) message);
                    break;

                case ServerMessageType.LIVE_REPLAY_ADD_SPECTATOR_REQUEST:
                    LiveReplayManager.ReceiveMessage(message);
                    break;
            }
        }

        private static void OnAvatarRequestMessageReceived(AvatarRequestMessage message)
        {
            if (GameAvatarManager.TryGet(message.AccountId, out GameAvatar document))
            {
                ServerRequestManager.SendResponse(new AvatarResponseMessage
                {
                    Activity = FriendService.Activity(document),
                    LiveReplayId = FriendService.LiveReplay(document),
                    LogicClientAvatar = document.LogicClientAvatar,
                    Success = true
                }, message);
            }
            else
            {
                ServerRequestManager.SendResponse(new AvatarResponseMessage(), message);
            }
        }

        private static void OnGameAvatarRequestMessageReceived(GameAvatarRequestMessage message)
        {
            if (GameAvatarManager.TryGet(message.AccountId, out GameAvatar document))
            {
                ServerRequestManager.SendResponse(new GameAvatarResponseMessage
                {
                    Document = document,
                    Success = true
                }, message);
            }
            else
            {
                ServerRequestManager.SendResponse(new GameAvatarResponseMessage(), message);
            }
        }

        private static void OnGameJoinAllianceRequestMessageReceived(GameJoinAllianceRequestMessage message)
        {
            if (GameAvatarManager.TryGet(message.AccountId, out GameAvatar document))
            {
                if (document.LogicClientAvatar.IsInAlliance() || document.HasServerCommandOfType(LogicCommandType.JOIN_ALLIANCE))
                {
                    ServerRequestManager.SendResponse(new GameJoinAllianceResponseMessage
                    {
                        ErrorReason = GameJoinAllianceResponseMessage.Reason.ALREADY_IN_ALLIANCE
                    }, message);
                    return;
                }

                if (!document.LogicClientAvatar.HasAllianceCastle())
                {
                    ServerRequestManager.SendResponse(new GameJoinAllianceResponseMessage
                    {
                        ErrorReason = GameJoinAllianceResponseMessage.Reason.NO_CASTLE
                    }, message);
                    return;
                }

                if (document.PendingAllianceJoinResponse || message.AvatarStreamId != null && document.AvatarStreamList.IndexOf(message.AvatarStreamId) == -1)
                {
                    ServerRequestManager.SendResponse(new GameJoinAllianceResponseMessage
                    {
                        ErrorReason = GameJoinAllianceResponseMessage.Reason.GENERIC
                    }, message);
                    return;
                }

                document.PendingAllianceJoinResponse = true;

                ServerRequestManager.Create(new AllianceJoinRequestMessage
                {
                    AllianceId = message.AllianceId,
                    Avatar = document.LogicClientAvatar,
                    Created = message.Created,
                    Invited = message.Invited,
                    NoticeId = message.NoticeId
                }, ServerManager.GetDocumentSocket(11, message.AllianceId), 15).OnComplete = args =>
                {
                    document.PendingAllianceJoinResponse = false;

                    if (args.ErrorCode == ServerRequestError.Success)
                    {
                        AllianceJoinResponseMessage allianceJoinResponseMessage = (AllianceJoinResponseMessage) args.ResponseMessage;

                        if (allianceJoinResponseMessage.Success)
                        {
                            if (message.AvatarStreamId != null)
                            {
                                document.RemoveAvatarStreamEntry(message.AvatarStreamId);
                            }

                            LogicJoinAllianceCommand logicJoinAllianceCommand = new LogicJoinAllianceCommand();
                            logicJoinAllianceCommand.SetAllianceData(allianceJoinResponseMessage.AllianceId, allianceJoinResponseMessage.AllianceName, allianceJoinResponseMessage.AllianceBadgeId, allianceJoinResponseMessage.AllianceLevel, allianceJoinResponseMessage.Created);
                            if (allianceJoinResponseMessage.GamesTask is { } pick)
                            {
                                logicJoinAllianceCommand.SetAllianceGamesTask(pick.GetTask());
                                logicJoinAllianceCommand.SetAllianceGamesTaskProgress(pick.GetProgress());
                                logicJoinAllianceCommand.SetAllianceGamesTaskExpirationTime(pick.GetExpirationTime());
                            }
                            document.AddServerCommand(logicJoinAllianceCommand);
                            ServerRequestManager.SendResponse(new GameJoinAllianceResponseMessage
                            {
                                Success = true
                            }, message);
                        }
                        else
                        {
                            GameJoinAllianceResponseMessage gameJoinAllianceResponseMessage = new GameJoinAllianceResponseMessage();

                            switch (allianceJoinResponseMessage.ErrorReason)
                            {
                                case AllianceJoinResponseMessage.Reason.GENERIC:
                                    gameJoinAllianceResponseMessage.ErrorReason = GameJoinAllianceResponseMessage.Reason.GENERIC;
                                    break;
                                case AllianceJoinResponseMessage.Reason.FULL:
                                    gameJoinAllianceResponseMessage.ErrorReason = GameJoinAllianceResponseMessage.Reason.FULL;
                                    break;
                                case AllianceJoinResponseMessage.Reason.CLOSED:
                                    gameJoinAllianceResponseMessage.ErrorReason = GameJoinAllianceResponseMessage.Reason.CLOSED;
                                    break;
                                case AllianceJoinResponseMessage.Reason.SCORE:
                                    gameJoinAllianceResponseMessage.ErrorReason = GameJoinAllianceResponseMessage.Reason.SCORE;
                                    break;
                                case AllianceJoinResponseMessage.Reason.BANNED:
                                    gameJoinAllianceResponseMessage.ErrorReason = GameJoinAllianceResponseMessage.Reason.BANNED;
                                    break;
                                case AllianceJoinResponseMessage.Reason.NOTICE_EXPIRED:
                                    gameJoinAllianceResponseMessage.ErrorReason = GameJoinAllianceResponseMessage.Reason.NOTICE_EXPIRED;
                                    break;
                                case AllianceJoinResponseMessage.Reason.NO_DUEL_SCORE:
                                    gameJoinAllianceResponseMessage.ErrorReason = GameJoinAllianceResponseMessage.Reason.NO_DUEL_SCORE;
                                    break;
                            }

                            ServerRequestManager.SendResponse(gameJoinAllianceResponseMessage, message);
                        }
                    }
                    else
                    {
                        ServerRequestManager.SendResponse(new GameJoinAllianceResponseMessage
                        {
                            ErrorReason = GameJoinAllianceResponseMessage.Reason.GENERIC
                        }, message);
                    }
                };
            }
            else
            {
                ServerRequestManager.SendResponse(new GameJoinAllianceResponseMessage
                {
                    ErrorReason = GameJoinAllianceResponseMessage.Reason.GENERIC
                }, message);
            }
        }

        private static void OnGameCreateAllianceInvitationRequestMessageReceived(GameCreateAllianceInvitationRequestMessage message)
        {
            if (GameAvatarManager.TryGet(message.AccountId, out GameAvatar avatar))
            {
                if (avatar.LogicClientAvatar.IsInAlliance() || avatar.HasServerCommandOfType(LogicCommandType.JOIN_ALLIANCE) || avatar.PendingAllianceJoinResponse)
                {
                    ServerRequestManager.SendResponse(new GameCreateAllianceInvitationResponseMessage
                    {
                        ErrorReason = GameCreateAllianceInvitationResponseMessage.Reason.ALREADY_IN_ALLIANCE
                    }, message);
                    return;
                }

                if (!avatar.LogicClientAvatar.HasAllianceCastle())
                {
                    ServerRequestManager.SendResponse(new GameCreateAllianceInvitationResponseMessage
                    {
                        ErrorReason = GameCreateAllianceInvitationResponseMessage.Reason.NO_CASTLE
                    }, message);
                    return;
                }

                ServerRequestManager.Create(new LoadAvatarStreamOfTypeRequestMessage
                {
                    StreamIds = avatar.AvatarStreamList,
                    SenderAvatarId = message.Entry.GetSenderAvatarId(),
                    Type = AvatarStreamEntryType.ALLIANCE_INVITATION
                }, ServerManager.GetDocumentSocket(11, avatar.Id), 5).OnComplete = args =>
                {
                    if (args.ErrorCode == ServerRequestError.Success && args.ResponseMessage.Success)
                    {
                        LoadAvatarStreamOfTypeResponseMessage loadAvatarStreamOfTypeResponseMessage = (LoadAvatarStreamOfTypeResponseMessage) args.ResponseMessage;

                        for (int i = 0; i < loadAvatarStreamOfTypeResponseMessage.StreamList.Size(); i++)
                        {
                            AllianceInvitationAvatarStreamEntry allianceInvitationAvatarStreamEntry = (AllianceInvitationAvatarStreamEntry) loadAvatarStreamOfTypeResponseMessage.StreamList[i];

                            if (allianceInvitationAvatarStreamEntry.GetAllianceId().Equals(message.Entry.GetAllianceId()))
                            {
                                ServerRequestManager.SendResponse(new GameCreateAllianceInvitationResponseMessage
                                {
                                    ErrorReason = GameCreateAllianceInvitationResponseMessage.Reason.ALREADY_HAS_AN_INVITE
                                }, message);
                                return;
                            }
                        }

                        if (loadAvatarStreamOfTypeResponseMessage.StreamList.Size() >= 10)
                        {
                            ServerRequestManager.SendResponse(new GameCreateAllianceInvitationResponseMessage
                            {
                                ErrorReason = GameCreateAllianceInvitationResponseMessage.Reason.HAS_TOO_MANY_INVITES
                            }, message);
                            return;
                        }

                        ServerMessageManager.SendMessage(new CreateAvatarStreamMessage
                        {
                            AccountId = message.AccountId,
                            Entry = message.Entry
                        }, 9);

                        ServerRequestManager.SendResponse(new GameCreateAllianceInvitationResponseMessage
                        {
                            Success = true
                        }, message);
                    }
                    else
                    {
                        ServerRequestManager.SendResponse(new GameCreateAllianceInvitationResponseMessage
                        {
                            ErrorReason = GameCreateAllianceInvitationResponseMessage.Reason.GENERIC
                        }, message);
                    }
                };
            }
            else
            {
                ServerRequestManager.SendResponse(new GameCreateAllianceInvitationResponseMessage
                {
                    ErrorReason = GameCreateAllianceInvitationResponseMessage.Reason.GENERIC
                }, message);
            }
        }
        
        public override void OnReceiveSessionMessage(ServerSessionMessage message)
        {
            switch (message.GetMessageType())
            {
                case ServerMessageType.START_SERVER_SESSION:
                    GameSessionManager.OnStartServerSessionMessageReceived((StartServerSessionMessage) message);
                    break;
                case ServerMessageType.STOP_SERVER_SESSION:
                    GameSessionManager.OnStopServerSessionMessageReceived((StopServerSessionMessage) message);
                    break;
                case ServerMessageType.UPDATE_SOCKET_SERVER_SESSION:
                    GameMessageManager.OnUpdateSocketServerSessionMessageReceived((UpdateSocketServerSessionMessage) message);
                    break;
                case ServerMessageType.FORWARD_LOGIC_MESSAGE:
                    GameMessageManager.OnForwardLogicMessageReceived((ForwardLogicMessage) message);
                    break;
                case ServerMessageType.FORWARD_LOGIC_REQUEST_MESSAGE:
                    GameMessageManager.OnForwardLogicMessageRequestMessageReceived((ForwardLogicRequestMessage) message);
                    break;

                case ServerMessageType.CHANGE_GAME_STATE:
                    GameMessageManager.OnChangeGameStateMessageReceived((ChangeGameStateMessage) message);
                    break;
                case ServerMessageType.GAME_MATCHMAKING:
                    GameMessageManager.OnGameMatchmakingMessageReceived((GameMatchmakingMessage) message);
                    break;
                case ServerMessageType.GAME_MATCHMAKING_RESULT:
                    GameMatchmakingManager.OnGameMatchmakingResultMessageReceived((GameMatchmakingResultMessage) message);
                    break;
                case ServerMessageType.GAME_START_FAKE_ATTACK:
                    GameMessageManager.OnGameStartFakeAttackMessageReceived((GameStartFakeAttackMessage) message);
                    break;
                case ServerMessageType.GAME_FRIENDLY_SCOUT:
                    GameMessageManager.OnGameFriendlyScoutMessageReceived((GameFriendlyScoutMessage) message);
                    break;
                case ServerMessageType.PREPARE_WAR_BATTLE:
                    WarBattleSession.Prepare((PrepareWarBattleMessage) message);
                    break;
                case ServerMessageType.GAME_SPECTATE_LIVE_REPLAY:
                    GameMessageManager.OnGameSpectateLiveReplayMessageReceived((GameSpectateLiveReplayMessage) message);
                    break;
            }
        }

        private static void OnUpdateSocketServerSessionMessageReceived(UpdateSocketServerSessionMessage message)
        {
            if (GameSessionManager.TryGet(message.SessionId, out GameSession session))
            {
                session.UpdateSocketServerSessionMessageReceived(message);
            }
        }

        private static void OnHomeStateCallbackMessageReceived(GameStateCallbackMessage message)
        {
            if (GameAvatarManager.TryGet(message.AccountId, out GameAvatar gameDocument))
            {
                // Both snapshots can share a session ID.
                if (message.SenderType == 10 && message.LastBuilderBaseAttackId != gameDocument.LastBuilderBaseAttackId)
                    return;

                if (message.ReengagementVictory || gameDocument.CurrentSession?.GameState is GameReengagementAttackState)
                {
                    var session = gameDocument.CurrentSession;
                    if (!message.ReengagementVictory || message.SenderType != 10 || session?.Id != message.SessionId ||
                        session.GetSocket(10)?.ServerId != message.SenderId || session.GameState is not GameReengagementAttackState)
                        return;
                    var avatar = gameDocument.LogicClientAvatar;
                    int progress = avatar.GetVariableByName("ReengagementProgress");
                    if ((progress & LogicReengagementManager.PART_FIRST_ATTACK) != 0)
                    {
                        avatar.SetVariableByName("ReengagementProgress", progress & ~LogicReengagementManager.PART_FIRST_ATTACK);
                        GameAvatarManager.Save(gameDocument);
                    }
                    return;
                }

                bool consumedDonation = false;
                bool consumedNoticeRefund = false;
                bool consumedPurchase = false;
                bool consumedSavedCommand = false;
                bool consumedLeagueCommand = false;
                bool wasLegend = gameDocument.LogicClientAvatar.GetMatchmakingType() == 1;
                if (gameDocument.ReceiveLegendTurn(message, wasLegend, out long? completed))
                    return;
                gameDocument.UpdateFromHome(message.LogicClientAvatar);
                gameDocument.LegendAttacks?.IncludeLateResults(gameDocument.LogicClientAvatar);
                gameDocument.ReconcileAppliedCommands(message);
                bool updatedDeliveries = gameDocument.UpdateDeliveries(message);
                if (completed.HasValue && !new LegendDayStore().CommitAttack(gameDocument, completed.Value))
                    return;

                if (message.HomeJSON != null)
                {
                    for (int i = 0; i < message.ExecutedServerCommands.Size(); i++)
                    {
                        LogicServerCommand serverCommand = message.ExecutedServerCommands[i];

                        for (int j = 0; j < gameDocument.ServerCommands.Size(); j++)
                        {
                            if (gameDocument.ServerCommands[j].GetId() == serverCommand.GetId() &&
                                gameDocument.ServerCommands[j].GetCommandType() == serverCommand.GetCommandType())
                            {
                                var queued = gameDocument.ServerCommands[j];
                                consumedLeagueCommand |= queued is LogicUpdateLeagueGroupTimestampCommand or LogicUpdateLeagueGroupCommand or LogicUpdateLeagueSeasonResultCommand;
                                consumedPurchase |= GameAvatar.IsAdminCommand(queued);
                                if (GameAvatar.IsPurchase(queued))
                                {
                                    if (!Billing.Matches(queued, serverCommand))
                                        continue;
                                    consumedPurchase = true;
                                }
                                consumedNoticeRefund |= queued is LogicPublishAllianceNoticeFailedCommand;
                                consumedSavedCommand |= serverCommand is LogicApplyCraftingTradeResultCommand or LogicApplyCollectionItemTradeResultCommand
                                    or LogicBuilderBaseDefenseLootAwardedCommand or LogicBuilderBaseScoreChangedCommand;
                                if (queued is LogicAllianceUnitReceivedCommand)
                                {
                                    gameDocument.FinishDelivery(queued, message.RejectedDonations.Contains(queued.GetId()));
                                    consumedDonation = true;
                                }
                                gameDocument.ServerCommands.Remove(j);
                                break;
                            }
                        }
                    }

                    gameDocument.LogicClientHome.GetCompressibleHomeJSON().Set(message.HomeJSON);
                    gameDocument.LogicClientHome.SetShieldDurationSeconds(message.RemainingShieldTime);
                    gameDocument.LogicClientHome.SetGuardDurationSeconds(message.RemainingGuardTime);
                    gameDocument.LogicClientHome.SetPersonalBreakSeconds(message.NextPersonalBreakTime);
                    gameDocument.SaveTime = message.SaveTime;
                    gameDocument.LastPlayerSaveTime = -1;
                    // Stage all receipts before persisting the debit.
                    if (message.SenderType == 10 && message.WarPayments.Count > 0)
                        WarDonationDelivery.Receive(gameDocument, message);
                    if (message.SenderType == 10)
                    {
                        for (int i = 0; i < message.AvatarChanges.Size(); i++)
                        {
                            if (message.AvatarChanges[i] is not ClanEventContributionChange)
                                continue;
                            ClanEventStore.Save(gameDocument, message.AvatarChanges);
                            break;
                        }
                    }
                    if (gameDocument.CurrentSession?.Id == message.SessionId && gameDocument.CurrentSession.GameState is GameHomeState)
                        Billing.Select(gameDocument.CurrentSession, message.BillingOffer);
                    if (message.SenderType == 10 && gameDocument.CurrentSession?.Id == message.SessionId &&
                        gameDocument.CurrentSession.GameState is GameHomeState)
                        RankedLeague.Refresh(gameDocument, TimeUtil.GetTimestamp(), message, consumedLeagueCommand);
                    if (gameDocument.CurrentSession?.Id == message.SessionId &&
                        (message.LegendSignup || message.LegendLayoutChanged || wasLegend || message.LogicClientAvatar.GetMatchmakingType() == 1))
                        LegendLeague.Saved(gameDocument, message, wasLegend);
                }

                if (gameDocument.LogicClientAvatar.IsInAlliance() && message.AvatarChanges.Size() != 0)
                {
                    ServerMessageManager.SendMessage(new AllianceAvatarChangesMessage
                    {
                        AccountId = gameDocument.LogicClientAvatar.GetAllianceId(),
                        MemberId = gameDocument.LogicClientAvatar.GetId(),
                        AvatarChanges = message.AvatarChanges
                    }, 11);
                }

                GameSession currentSession = gameDocument.CurrentSession;

                if (currentSession != null)
                {
                    DateTime utc = DateTime.UtcNow;

                    if (completed.HasValue)
                        currentSession.LastDbSave = utc;
                    else if (message.NoticePayment || consumedNoticeRefund || consumedDonation || consumedPurchase || consumedSavedCommand || updatedDeliveries ||
                        utc.Subtract(currentSession.LastDbSave).TotalSeconds > 2 ||
                        (message.HomeJSON == null && gameDocument.LogicClientAvatar.GetMatchmakingType() == 1))
                    {
                        GameAvatarManager.Save(gameDocument);
                        currentSession.LastDbSave = utc;
                    }

                    if (message.SessionId != currentSession.Id)
                    {
                        currentSession.SendPiranhaMessage(new OutOfSyncMessage(), 1);
                        currentSession.SendMessage(new StopSessionMessage {Reason = 1}, 1);
                        return;
                    }

                    if (message.AvatarChanges.Size() != 0)
                    {
                        for (int i = 0; i < message.AvatarChanges.Size(); i++)
                        {
                            if (message.AvatarChanges[i].GetAvatarChangeType() == AvatarChangeType.ALLIANCE_JOINED)
                                currentSession.BindAllianceServer();
                        }
                    }
                }
                else if (!completed.HasValue)
                {
                    GameAvatarManager.Save(gameDocument);
                }
            }
        }

        private static void OnForwardLogicMessageReceived(ForwardLogicMessage message)
        {
            if (GameSessionManager.TryGet(message.SessionId, out GameSession session))
            {
                PiranhaMessage logicMessage = LogicMagicMessageFactory.Instance.CreateMessageByType(message.MessageType);

                if (logicMessage == null)
                    throw new Exception("logicMessage should not be NULL!");

                logicMessage.GetByteStream().SetByteArray(message.MessageBytes, message.MessageLength);
                logicMessage.SetMessageVersion(message.MessageVersion);
                logicMessage.Decode();

                if (!logicMessage.IsServerToClientMessage())
                {
                    session.LogicMessageManager.ReceiveMessage(logicMessage);
                }
            }
        }

        private static void OnForwardLogicMessageRequestMessageReceived(ForwardLogicRequestMessage message)
        {
            PiranhaMessage logicMessage = LogicMagicMessageFactory.Instance.CreateMessageByType(message.MessageType);

            if (logicMessage == null)
                throw new Exception("logicMessage should not be NULL!");

            logicMessage.GetByteStream().SetByteArray(message.MessageBytes, message.MessageLength);
            logicMessage.SetMessageVersion(message.MessageVersion);
            logicMessage.Decode();

            if (message.SenderType == ServerCore.CAPITAL)
            {
                CapitalBattleSession.Prepare(message, logicMessage);
                return;
            }

            if (!logicMessage.IsServerToClientMessage())
            {
                switch (logicMessage.GetMessageType())
                {
                    case AskForAvatarProfileMessage.MESSAGE_TYPE:
                        {
                            AskForAvatarProfileMessage askForAvatarProfileMessage = (AskForAvatarProfileMessage)logicMessage;
                            LogicLong avatarId = askForAvatarProfileMessage.RemoveAvatarId();

                            if (GameAvatarManager.TryGet(avatarId, out GameAvatar document))
                            {
                                AvatarProfileMessage avatarProfileMessage = new AvatarProfileMessage();
                                AvatarProfileFullEntry avatarProfileFullEntry = new AvatarProfileFullEntry();

                                avatarProfileFullEntry.SetLogicClientAvatar(document.LogicClientAvatar);
                                avatarProfileFullEntry.SetCompressedHomeJSON(document.LogicClientHome.GetCompressibleHomeJSON().GetCompressed());
                                avatarProfileFullEntry.SetValue32(true);

                                avatarProfileMessage.SetAvatarProfileFullEntry(avatarProfileFullEntry);

                                ServerMessageManager.SendMessage(GameMessageManager.CreateForwardLogicMessage(avatarProfileMessage, message.SessionId), ServerManager.GetProxySocket(message.SessionId));
                            }
                            else
                            {
                                Logging.Warning("GameMessageManager.onForwardLogicRequestMessageReceived: avatar profile not found for " + avatarId);
                            }

                            break;
                        }
                }
            }
        }

        internal static ForwardLogicMessage CreateForwardLogicMessage(PiranhaMessage piranhaMessage, long sessionId)
        {
            if (piranhaMessage.GetEncodingLength() == 0)
                piranhaMessage.Encode();

            return new ForwardLogicMessage
            {
                SessionId = sessionId,
                MessageType = piranhaMessage.GetMessageType(),
                MessageVersion = (short)piranhaMessage.GetMessageVersion(),
                MessageLength = piranhaMessage.GetEncodingLength(),
                MessageBytes = piranhaMessage.GetMessageBytes()
            };
        }

        private static void OnChangeGameStateMessageReceived(ChangeGameStateMessage message)
        {
            if (GameSessionManager.TryGet(message.SessionId, out GameSession session))
            {
                GameAvatar document = session.GameAvatar;
                
                switch (message.StateType)
                {
                    case GameStateType.HOME:
                        session.DestructGameState();
                        session.LoadGameState(document.CreateHomeState(message.LayoutId, message.MapId));
                        break;
                    case GameStateType.REENGAGEMENT_ATTACK:
                    {
                        if (message.SenderType != 10 || session.GetSocket(10)?.ServerId != message.SenderId ||
                            session.GameState is not GameHomeState)
                            return;

                        var avatar = document.LogicClientAvatar;
                        int progress = avatar.GetVariableByName("ReengagementProgress");
                        if ((progress & (LogicReengagementManager.PART_INTRO | LogicReengagementManager.PART_FIRST_ATTACK)) !=
                            LogicReengagementManager.PART_FIRST_ATTACK)
                            return;

                        session.DestructGameState();
                        session.LoadGameState(new GameReengagementAttackState
                        {
                            PlayerAvatar = avatar,
                            HomeOwnerAvatar = avatar,
                            Home = document.LogicClientHome,
                            SaveTime = document.SaveTime
                        });
                        break;
                    }
                    case GameStateType.MATCHED_ATTACK:
                        RevengeBattle.Start(session, message);
                        break;
                    case GameStateType.NPC_ATTACK:
                    case GameStateType.NPC_DUEL:
                    {
                        LogicClientHome npcHome;
                        LogicNpcAvatar npcAvatar = message.EventNpc;
                        if (npcAvatar != null)
                        {
                            if (session.GameState is not GameHomeState || message.ChallengeHomeJSON == null)
                                return;

                            npcHome = new LogicClientHome();
                            npcHome.GetCompressibleHomeJSON().Set(message.ChallengeHomeJSON);
                        }
                        else
                        {
                            int npcIndex = message.NpcData?.GetInstanceID() ?? -1;
                            if (!GameResourceManager.TryGetNpcHome(npcIndex, out npcHome))
                            {
                                Logging.Warning("GameMessageManager.onLoadGameStateMessageReceived: missing NPC home for " + message.NpcData?.GetName());
                                return;
                            }

                            npcAvatar = LogicNpcAvatar.GetNpcAvatar(message.NpcData);
                        }

                        GameState attack = message.StateType == GameStateType.NPC_DUEL
                            ? new GameNpcDuelState { NpcAvatar = npcAvatar }
                            : new GameNpcAttackState { NpcAvatar = npcAvatar };
                        attack.PlayerAvatar = document.LogicClientAvatar;
                        attack.Home = npcHome;
                        session.DestructGameState();
                        session.LoadGameState(attack);
                        break;
                    }
                    case GameStateType.VISIT:
                        ServerRequestManager.Create(new GameAvatarRequestMessage
                        {
                            AccountId = message.HomeId
                        }, ServerManager.GetDocumentSocket(9, message.HomeId), 5).OnComplete = args =>
                        {
                            if (!session.IsDestructed())
                            {
                                if (args.ErrorCode == ServerRequestError.Success && args.ResponseMessage.Success)
                                {
                                    GameAvatarResponseMessage gameAvatarResponseMessage = (GameAvatarResponseMessage) args.ResponseMessage;

                                    session.DestructGameState();
                                    session.LoadGameState(new GameVisitState
                                    {
                                        Home = gameAvatarResponseMessage.Document.LogicClientHome,
                                        HomeOwnerAvatar = gameAvatarResponseMessage.Document.LogicClientAvatar,
                                        SaveTime = gameAvatarResponseMessage.Document.SaveTime,
                                        VisitType = message.VisitType,

                                        PlayerAvatar = session.GameAvatar.LogicClientAvatar
                                    });
                                }
                                else
                                {
                                    Logging.Warning("GameMessageManager.onChangeGameStateMessageReceived: visit target home not found for " + message.HomeId);
                                }
                            }
                        };

                        break;
                    case GameStateType.BUILDER_BASE_ATTACK:
                        GameAvatarManager.BuilderBase.StartChallenge(session, message);
                        break;
                    case GameStateType.CHALLENGE_ATTACK:
                        LogicLong liveReplayId = message.ChallengeLiveReplayId;
                        if (!LiveReplayManager.TryCreateChallenge(session, liveReplayId, message.ChallengeAllianceId, message.ChallengeStreamId))
                            return;
                        session.DestructGameState();

                        LogicClientHome logicClientHome = new LogicClientHome();

                        logicClientHome.SetHomeId(message.ChallengeHomeId);
                        logicClientHome.GetCompressibleHomeJSON().Set(message.ChallengeHomeJSON);

                        session.LoadGameState(new GameChallengeAttackState
                        {
                            Home = logicClientHome,
                            PlayerAvatar = document.LogicClientAvatar,
                            SaveTime = -1,
                            LiveReplayId = liveReplayId,
                            AllianceId = message.ChallengeAllianceId,
                            StreamId = message.ChallengeStreamId,
                            BattleModifier = message.ChallengeModifier,
                            MapId = message.ChallengeMapId
                        });
                        
                        ServerMessageManager.SendMessage(new AllianceChallengeLiveReplayIdMessage
                        {
                            AccountId = message.ChallengeStreamId,
                            LiveReplayId = liveReplayId
                        }, 11);

                        break;
                }
            }
            else if (message.StateType is GameStateType.CHALLENGE_ATTACK or GameStateType.BUILDER_BASE_ATTACK)
            {
                ServerMessageManager.SendMessage(new AllianceChallengeReportMessage
                {
                    AccountId = message.ChallengeAllianceId,
                    StreamId = message.ChallengeStreamId,
                    LiveReplayId = message.ChallengeLiveReplayId
                }, 11);
            }
        }

        private static void OnGameMatchmakingMessageReceived(GameMatchmakingMessage message)
        {
            if (GameSessionManager.TryGet(message.SessionId, out GameSession session))
            {
                if (message.MatchmakingType == GameMatchmakingMessage.GameMatchmakingType.DUEL)
                {
                    GameAvatarManager.BuilderBase.Enqueue(session);
                    return;
                }

                session.DestructGameState();

                if (session.FakeAttackState != null)
                {
                    session.LoadGameState(session.FakeAttackState);
                    session.FakeAttackState = null;

                    return;
                }

                switch (message.MatchmakingType)
                {
                    case GameMatchmakingMessage.GameMatchmakingType.RANKED:
                        LegendMatchmaking.Enter(session, ranked: true);
                        break;
                    case GameMatchmakingMessage.GameMatchmakingType.LEGEND:
                        LegendMatchmaking.Enter(session);
                        break;
                    case GameMatchmakingMessage.GameMatchmakingType.DEFAULT:
                        GameMatchmakingManager.Enqueue(session);
                        break;
                }
            }
        }

        private static void OnGameStartFakeAttackMessageReceived(GameStartFakeAttackMessage message)
        {
            if (GameSessionManager.TryGet(message.SessionId, out GameSession session))
            {
                if (message.AccountId != null)
                {
                    ServerRequestManager.Create(new GameAvatarRequestMessage
                    {
                        AccountId = message.AccountId
                    }, ServerManager.GetDocumentSocket(9, message.AccountId)).OnComplete = args =>
                    {
                        if (session.IsDestructed())
                            return;

                        if (args.ErrorCode == ServerRequestError.Success && args.ResponseMessage.Success)
                        {
                            GameState currentGameState = session.GameState;

                            if (currentGameState != null && currentGameState.GetGameStateType() == GameStateType.HOME)
                            {
                                GameAvatarResponseMessage gameAvatarResponseMessage = (GameAvatarResponseMessage) args.ResponseMessage;
                                GameDocument document = gameAvatarResponseMessage.Document;
                                AvailableServerCommandMessage availableServerCommandMessage = new AvailableServerCommandMessage();
                                availableServerCommandMessage.SetServerCommand(new LogicMatchmakingCommand());
                                session.SendPiranhaMessage(availableServerCommandMessage, 1);
                                session.FakeAttackState = new GameFakeAttackState
                                {
                                    Home = document.LogicClientHome,
                                    HomeOwnerAvatar = document.LogicClientAvatar,
                                    PlayerAvatar = session.GameAvatar.LogicClientAvatar,
                                    SaveTime = document.SaveTime,
                                    MaintenanceTime = document.MaintenanceTime
                                };
                            }
                        }
                        else
                        {
                            AttackHomeFailedMessage attackHomeFailedMessage = new AttackHomeFailedMessage();
                            attackHomeFailedMessage.SetReason(AttackHomeFailedMessage.Reason.GENERIC);
                            session.SendPiranhaMessage(attackHomeFailedMessage, 1);
                        }
                    };
                }
                else
                {
                    GameState currentGameState = session.GameState;

                    if (currentGameState != null && currentGameState.GetGameStateType() == GameStateType.HOME)
                    {
                        AvailableServerCommandMessage availableServerCommandMessage = new AvailableServerCommandMessage();
                        availableServerCommandMessage.SetServerCommand(new LogicMatchmakingCommand());
                        session.SendPiranhaMessage(availableServerCommandMessage, 1);
                        session.FakeAttackState = new GameFakeAttackState
                        {
                            Home = GameBaseGenerator.GenerateBase((LogicGameObjectData) message.ArgData),
                            HomeOwnerAvatar = GameBaseGenerator.HomeOwnerAvatar,
                            PlayerAvatar = session.GameAvatar.LogicClientAvatar,
                            SaveTime = TimeUtil.GetTimestamp(),
                            MaintenanceTime = -1
                        };
                    }
                }
            }
        }

        private static void OnGameFriendlyScoutMessageReceived(GameFriendlyScoutMessage message)
        {
            if (GameSessionManager.TryGet(message.SessionId, out GameSession session))
            {
                session.DestructGameState();

                FriendlyScoutHomeDataMessage friendlyScoutHomeDataMessage = new FriendlyScoutHomeDataMessage();
                LogicClientHome logicClientHome = new LogicClientHome();

                logicClientHome.SetHomeId(message.AccountId);
                logicClientHome.GetCompressibleHomeJSON().Set(message.HomeJSON);
                logicClientHome.GetGlobalsJSON().Set(ResourceManager.SERVER_SAVE_FILE_GLOBAL);
                logicClientHome.GetEventsJSON().Set(ResourceManager.SERVER_SAVE_FILE_CALENDAR);
    
                friendlyScoutHomeDataMessage.SetAccountId(message.AccountId);
                friendlyScoutHomeDataMessage.SetVisitedAvatarId(message.AccountId);
                friendlyScoutHomeDataMessage.SetCurrentTimestamp(TimeUtil.GetTimestamp());
                friendlyScoutHomeDataMessage.SetLogicClientHome(logicClientHome);
                friendlyScoutHomeDataMessage.SetVisitorAvatar(session.GameAvatar.LogicClientAvatar);
                friendlyScoutHomeDataMessage.SetVisitType(message.MapId);
                friendlyScoutHomeDataMessage.SetStreamEntryId(message.StreamId);
                friendlyScoutHomeDataMessage.SetBattleModifierData(message.BattleModifier);
                
                session.SendPiranhaMessage(friendlyScoutHomeDataMessage, 1);
            }
        }

        internal static void OnGameSpectateLiveReplayMessageReceived(GameSpectateLiveReplayMessage message, PrepareWarBattleMessage warWatch = null, int? capitalWatch = null)
        {
            if (GameSessionManager.TryGet(message.SessionId, out GameSession session))
            {
                ServerRequestManager.Create(new LiveReplayAddSpectatorRequestMessage
                {
                    LiveReplayId = message.LiveReplayId,
                    SlotId = message.IsEnemy ? 1 : 0,
                    SessionId = session.Id
                }, ServerManager.GetDocumentSocket(9, message.LiveReplayId), onComplete: args =>
                {
                    bool cancelled = session.IsDestructed() || capitalWatch.HasValue && capitalWatch != session.CapitalWatch || warWatch != null && session.PendingWarWatch != warWatch;
                    if (!cancelled && warWatch != null)
                        session.PendingWarWatch = null;
                    if (args.ErrorCode == ServerRequestError.Success && args.ResponseMessage.Success)
                    {
                        if (cancelled)
                        {
                            ServerMessageManager.SendMessage(new LiveReplayRemoveSpectatorMessage
                            {
                                AccountId = message.LiveReplayId,
                                SessionId = session.Id,
                                SlotId = message.IsEnemy ? 1 : 0
                            }, 9);
                        }
                        else
                        {
                            session.DestructGameState();
                            session.SpectateLiveReplayId = message.LiveReplayId;
                            session.SpectateLiveReplaySlotId = message.IsEnemy ? 1 : 0;
                        }
                    }
                    else if (!cancelled)
                    {
                        LiveReplayFailedMessage liveReplayFailedMessage = new LiveReplayFailedMessage();

                        if (args.ErrorCode == ServerRequestError.Success)
                        {
                            LiveReplayAddSpectatorResponseMessage responseMessage = (LiveReplayAddSpectatorResponseMessage)args.ResponseMessage;

                            switch (responseMessage.ErrorCode)
                            {
                                case LiveReplayAddSpectatorResponseMessage.Reason.NOT_EXISTS:
                                    liveReplayFailedMessage.SetReason(LiveReplayFailedMessage.Reason.NO_DATA_FOUND);
                                    break;
                                case LiveReplayAddSpectatorResponseMessage.Reason.FULL:
                                    liveReplayFailedMessage.SetReason(LiveReplayFailedMessage.Reason.NO_FREE_SLOTS);
                                    break;
                            }
                        }
                        else
                        {
                            liveReplayFailedMessage.SetReason(LiveReplayFailedMessage.Reason.GENERIC);
                        }

                        session.SendPiranhaMessage(liveReplayFailedMessage, 1);
                    }
                });
            }
        }

        public override void OnReceiveCoreMessage(ServerCoreMessage message)
        {
            switch (message.GetMessageType())
            {
                case ServerMessageType.SERVER_PERFORMANCE:
                    ServerMessageManager.SendMessage(new ServerPerformanceDataMessage
                    {
                        SessionCount = GameSessionManager.Count
                    }, message.Sender);
                    break;
            }
        }
    }
}
