namespace Supercell.Magic.Servers.Home.Session.Message
{
    using Supercell.Magic.Logic.Avatar;
    using Supercell.Magic.Logic.Command;
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.Message.Alliance;
    using Supercell.Magic.Logic.Message.Avatar.Stream;
    using Supercell.Magic.Logic.Message.Battle;
    using Supercell.Magic.Logic.Message.Home;

    using Supercell.Magic.Servers.Core.Network;
    using Supercell.Magic.Servers.Core.Network.Message.Request;
    using Supercell.Magic.Servers.Core.Network.Message.Request.Stream;
    using Supercell.Magic.Servers.Core.Network.Message.Session;
    using Supercell.Magic.Servers.Core.Network.Request;
    using Supercell.Magic.Servers.Home.Logic.Mode;
    using Supercell.Magic.Servers.Home.Session;
    using Supercell.Magic.Titan.Math;
    using Supercell.Magic.Titan.Message;

    public class LogicMessageManager
    {
        private const int JOIN_REFUSED_NO_DUEL_SCORE = 7; // MessageManager::receiveMessage (0x10064B360) of the client. The enum of the message ends before it.

        private readonly HomeSession m_session;

        public LogicMessageManager(HomeSession session)
        {
            this.m_session = session;
        }

        public void ReceiveMessage(PiranhaMessage message)
        {
            switch (message.GetMessageType())
            {
                case GoHomeMessage.MESSAGE_TYPE:
                    this.OnGoHomeMessageReceived((GoHomeMessage) message);
                    break;
                case BattleEndClientTurnMessage.MESSAGE_TYPE: // the turns of an attack on another player
                case EndClientTurnMessage.MESSAGE_TYPE:
                    this.OnEndClientTurnMessageReceived((BaseEndClientTurnMessage) message);
                    break;
                case VisitHomeMessage.MESSAGE_TYPE:
                    this.OnVisitHomeMessageReceived((VisitHomeMessage) message);
                    break;
                case AttackNpcChallengeEventMessage.MESSAGE_TYPE:
                    var attack = (AttackNpcChallengeEventMessage) message;
                    this.m_session.GameMode?.AttackNpcChallenge(attack.GetValue144(), attack.GetValue148(), false);
                    break;
                case AttackNpcDuelChallengeEventMessage.MESSAGE_TYPE:
                    this.m_session.GameMode?.AttackNpcChallenge(((AttackNpcDuelChallengeEventMessage) message).GetValue144(), 0, true);
                    break;
                case AttackNpcMessage.MESSAGE_TYPE:
                    this.OnAttackNpcMessageReceived((AttackNpcMessage) message);
                    break;
                case AttackMatchedHomeMessage.MESSAGE_TYPE:
                    this.OnAttackMatchedHomeMessageReceived((AttackMatchedHomeMessage) message);
                    break;
                case AttackHomeMessage.MESSAGE_TYPE:
                    this.OnAttackHomeMessageReceived((AttackHomeMessage) message);
                    break;
                case CreateAllianceMessage.MESSAGE_TYPE:
                    this.OnCreateAllianceMessageReceived((CreateAllianceMessage) message);
                    break;
                case JoinAllianceMessage.MESSAGE_TYPE:
                    this.OnJoinAllianceMessageReceived((JoinAllianceMessage) message);
                    break;
                case RequestJoinAllianceMessage.MESSAGE_TYPE:
                    this.OnRequestJoinAllianceMessageReceived((RequestJoinAllianceMessage) message);
                    break;
                case JoinAllianceUsingInvitationMessage.MESSAGE_TYPE:
                    this.OnJoinAllianceUsingInvitationMessageReceived((JoinAllianceUsingInvitationMessage) message);
                    break;
            }
        }

        private void OnGoHomeMessageReceived(GoHomeMessage message)
        {
            // Settle the battle before Game rebuilds the returning village.
            if (this.m_session.GameMode?.IsBuilderBaseAttack() == true || this.m_session.GameMode?.HasPendingNpcStars() == true ||
                this.m_session.GameMode?.GetLogicGameMode().GetLevel().GetMatchType() is 4 or 13)
                this.m_session.DestructGameMode();

            this.m_session.SendMessage(new ChangeGameStateMessage
            {
                StateType = GameStateType.HOME,
                LayoutId = message.GetEditLayout(),
                MapId = message.GetMode()
            }, 9);
        }

        private void OnEndClientTurnMessageReceived(BaseEndClientTurnMessage message)
        {
            GameMode gameMode = this.m_session.GameMode;

            if (gameMode != null)
                gameMode.OnClientTurnReceived(message.GetSubTick(), message.GetChecksum(), message.GetCommands());
        }

        private void OnVisitHomeMessageReceived(VisitHomeMessage message)
        {
            this.m_session.SendMessage(new ChangeGameStateMessage
            {
                StateType = GameStateType.VISIT,
                HomeId = message.RemoveHomeId(),
                VisitType = message.GetVisitType()
            }, 9);
        }

        private void OnAttackNpcMessageReceived(AttackNpcMessage message)
        {
            LogicNpcData data = message.GetNpcData();
            GameMode gameMode = this.m_session.GameMode;

            if (gameMode == null)
                return;
            // The Capital trainer is launched from the tutorial, outside the goblin map.
            if (data == null || data.GetName() != "CAPITAL_TUTORIAL" && (!data.IsUnlockedInMap(gameMode.GetPlayerAvatar()) || !data.IsSinglePlayer()))
                return;

            this.m_session.SendMessage(new ChangeGameStateMessage
            {
                StateType = GameStateType.NPC_ATTACK,
                NpcData = data
            }, 9);
        }

        private void OnAttackMatchedHomeMessageReceived(AttackMatchedHomeMessage message)
        {
            this.m_session.SendMessage(new GameMatchmakingMessage
            {
                MatchmakingType = GameMatchmakingMessage.GameMatchmakingType.DEFAULT
            }, 9);
        }

        private void OnAttackHomeMessageReceived(AttackHomeMessage message)
        {
            // The client sends source 2 with the home and the original defense entry.
            if (message.GetAttackSource() == 2 && this.m_session.GameMode?.GetLogicGameMode().GetState() == 1)
            {
                this.m_session.SendMessage(new ChangeGameStateMessage
                {
                    StateType = GameStateType.MATCHED_ATTACK,
                    HomeId = message.RemoveHomeId(),
                    RevengeId = message.GetAvatarStreamEntryId()
                }, 9);
                return;
            }

            AttackHomeFailedMessage attackHomeFailedMessage = new AttackHomeFailedMessage();
            attackHomeFailedMessage.SetReason(AttackHomeFailedMessage.Reason.GENERIC);
            this.m_session.SendPiranhaMessage(attackHomeFailedMessage, 1);
        }

        private void OnCreateAllianceMessageReceived(CreateAllianceMessage message)
        {
            if (!this.CanJoinAlliance())
            {
               AllianceCreateFailedMessage allianceCreateFailedMessage = new AllianceCreateFailedMessage();
               allianceCreateFailedMessage.SetReason(AllianceCreateFailedMessage.Reason.GENERIC);
               this.m_session.SendPiranhaMessage(allianceCreateFailedMessage, 1);
               return;
            }
            
            LogicClientAvatar playerAvatar = this.m_session.GameMode.GetPlayerAvatar();

            if (playerAvatar.GetResourceCount(LogicDataTables.GetGlobals().GetAllianceCreateResourceData()) < LogicDataTables.GetGlobals().GetAllianceCreateCost())
            {
                AllianceCreateFailedMessage allianceCreateFailedMessage = new AllianceCreateFailedMessage();
                allianceCreateFailedMessage.SetReason(AllianceCreateFailedMessage.Reason.GENERIC);
                this.m_session.SendPiranhaMessage(allianceCreateFailedMessage, 1);
                return;
            }

            ServerSocket allianceServer = ServerManager.GetNextSocket(11);

            if (allianceServer != null)
            {
                ServerRequestManager.Create(new CreateAllianceRequestMessage
                {
                    AllianceName = message.GetAllianceName(),
                    AllianceDescription = message.GetAllianceDescription(),
                    AllianceType = (AllianceType) message.GetAllianceType(),
                    AllianceBadgeId = message.GetAllianceBadgeInfo(),
                    RequiredScore = message.GetRequiredScore(),
                    RequiredDuelScore = message.GetRequiredDuelScore(),
                    RequiredTownHallLevel = message.GetRequiredTownHallLevel(),
                    WarFrequency = message.GetWarFrequency(),
                    PublicWarLog = message.GetPublishWarLog(),
                    ArrangedWarEnabled = message.GetAllowArrangedWarRequests(),
                    FamilyFriendly = message.GetFamilyFriendly(),
                    OriginData = message.GetRegion(),
                    ChatLocale = message.GetChatLocale(),
                    TagList = message.GetTagList()
                }, allianceServer).OnComplete = this.OnCreateAlliance;
            }
            else
            {
                AllianceCreateFailedMessage allianceCreateFailedMessage = new AllianceCreateFailedMessage();
                allianceCreateFailedMessage.SetReason(AllianceCreateFailedMessage.Reason.GENERIC);
                this.m_session.SendPiranhaMessage(allianceCreateFailedMessage, 1);
            }
        }

        private void OnCreateAlliance(ServerRequestArgs args)
        {
            if (args.ErrorCode == ServerRequestError.Success)
            {
                CreateAllianceResponseMessage createAllianceResponseMessage = (CreateAllianceResponseMessage) args.ResponseMessage;

                if (createAllianceResponseMessage.Success)
                {
                    // The clan exists now, so its creator joins it also when the village is gone.
                    ServerRequestManager.Create(new GameJoinAllianceRequestMessage
                    {
                        AccountId = this.m_session.AccountId,
                        AllianceId = createAllianceResponseMessage.AllianceId,
                        Created = true
                    }, ServerManager.GetDocumentSocket(9, this.m_session.AccountId)).OnComplete = this.OnGameAllianceJoin;
                }
                else
                {
                    AllianceCreateFailedMessage allianceCreateFailedMessage = new AllianceCreateFailedMessage();

                    switch (createAllianceResponseMessage.ErrorReason)
                    {
                        case CreateAllianceResponseMessage.Reason.GENERIC:
                            allianceCreateFailedMessage.SetReason(AllianceCreateFailedMessage.Reason.GENERIC);
                            break;
                        case CreateAllianceResponseMessage.Reason.INVALID_DESCRIPTION:
                            allianceCreateFailedMessage.SetReason(AllianceCreateFailedMessage.Reason.INVALID_DESCRIPTION);
                            break;
                        case CreateAllianceResponseMessage.Reason.INVALID_NAME:
                            allianceCreateFailedMessage.SetReason(AllianceCreateFailedMessage.Reason.INVALID_NAME);
                            break;
                        case CreateAllianceResponseMessage.Reason.NAME_TOO_LONG:
                            allianceCreateFailedMessage.SetReason(AllianceCreateFailedMessage.Reason.NAME_TOO_LONG);
                            break;
                        case CreateAllianceResponseMessage.Reason.NAME_TOO_SHORT:
                            allianceCreateFailedMessage.SetReason(AllianceCreateFailedMessage.Reason.NAME_TOO_SHORT);
                            break;
                    }

                    this.m_session.SendPiranhaMessage(allianceCreateFailedMessage, 1);
                }
            }
            else
            {
                AllianceCreateFailedMessage allianceCreateFailedMessage = new AllianceCreateFailedMessage();
                allianceCreateFailedMessage.SetReason(AllianceCreateFailedMessage.Reason.GENERIC);
                this.m_session.SendPiranhaMessage(allianceCreateFailedMessage, 1);
            }
        }

        private void OnJoinAllianceMessageReceived(JoinAllianceMessage message)
        {
            if (!this.CanJoinAlliance())
            {
                this.SendAllianceJoinFailed(this.GetJoinRefusal());
                return;
            }

            LogicLong avatarId = this.m_session.GameMode.GetPlayerAvatar().GetId();
            ServerRequestManager.Create(new GameJoinAllianceRequestMessage
            {
                AccountId = avatarId,
                AllianceId = message.RemoveAllianceId(),
                NoticeId = message.GetNoticeId()
            }, ServerManager.GetDocumentSocket(9, avatarId)).OnComplete = this.OnGameAllianceJoin;
        }

        private void OnGameAllianceJoin(ServerRequestArgs args)
        {
            if (args.ErrorCode == ServerRequestError.Aborted)
            {
                AllianceJoinFailedMessage allianceJoinFailedMessage = new AllianceJoinFailedMessage();
                allianceJoinFailedMessage.SetReason(AllianceJoinFailedMessage.Reason.GENERIC);
                this.m_session.SendPiranhaMessage(allianceJoinFailedMessage, 1);
            }
            else if (!args.ResponseMessage.Success)
            {
                GameJoinAllianceResponseMessage gameJoinAllianceResponseMessage = (GameJoinAllianceResponseMessage)args.ResponseMessage;
                AllianceJoinFailedMessage allianceJoinFailedMessage = new AllianceJoinFailedMessage();

                switch (gameJoinAllianceResponseMessage.ErrorReason)
                {
                    case GameJoinAllianceResponseMessage.Reason.NO_CASTLE:
                    case GameJoinAllianceResponseMessage.Reason.GENERIC:
                        allianceJoinFailedMessage.SetReason(AllianceJoinFailedMessage.Reason.GENERIC);
                        break;
                    case GameJoinAllianceResponseMessage.Reason.ALREADY_IN_ALLIANCE:
                        allianceJoinFailedMessage.SetReason(AllianceJoinFailedMessage.Reason.ALREADY_IN_ALLIANCE);
                        break;
                    case GameJoinAllianceResponseMessage.Reason.FULL:
                        allianceJoinFailedMessage.SetReason(AllianceJoinFailedMessage.Reason.FULL);
                        break;
                    case GameJoinAllianceResponseMessage.Reason.CLOSED:
                        allianceJoinFailedMessage.SetReason(AllianceJoinFailedMessage.Reason.CLOSED);
                        break;
                    case GameJoinAllianceResponseMessage.Reason.SCORE:
                        allianceJoinFailedMessage.SetReason(AllianceJoinFailedMessage.Reason.SCORE);
                        break;
                    case GameJoinAllianceResponseMessage.Reason.BANNED:
                        allianceJoinFailedMessage.SetReason(AllianceJoinFailedMessage.Reason.BANNED);
                        break;
                    case GameJoinAllianceResponseMessage.Reason.NOTICE_EXPIRED:
                        allianceJoinFailedMessage.SetReason(AllianceJoinFailedMessage.Reason.NOTICE_EXPIRED);
                        break;
                    case GameJoinAllianceResponseMessage.Reason.NO_DUEL_SCORE:
                        allianceJoinFailedMessage.SetReason((AllianceJoinFailedMessage.Reason) LogicMessageManager.JOIN_REFUSED_NO_DUEL_SCORE);
                        break;
                }

                this.m_session.SendPiranhaMessage(allianceJoinFailedMessage, 1);
            }
        }
        
        private void OnRequestJoinAllianceMessageReceived(RequestJoinAllianceMessage message)
        {
            if (this.CanJoinAlliance())
            {
                LogicLong allianceId = message.RemoveAllianceId();
                ServerRequestManager.Create(new RequestAllianceJoinRequestMessage
                {
                    Avatar = this.m_session.GameMode.GetPlayerAvatar(),
                    AllianceId = allianceId,
                    Message = message.GetMessage()
                }, ServerManager.GetDocumentSocket(11, allianceId)).OnComplete = this.OnRequestAlliance;
            }
            else
            {
                AllianceJoinRequestFailedMessage allianceJoinRequestFailedMessage = new AllianceJoinRequestFailedMessage();
                allianceJoinRequestFailedMessage.SetReason(AllianceJoinRequestFailedMessage.Reason.GENERIC);
                this.m_session.SendPiranhaMessage(allianceJoinRequestFailedMessage, 1);
            }
        }

        private void OnJoinAllianceUsingInvitationMessageReceived(JoinAllianceUsingInvitationMessage message)
        {
            if (this.CanJoinAlliance())
            {
                ServerRequestManager.Create(new LoadAvatarStreamRequestMessage
                {
                    Id = message.GetAvatarStreamEntryId()
                }, ServerManager.GetDocumentSocket(11, this.m_session.AccountId), 5).OnComplete = args =>
                {
                    if (this.m_session.IsDestructed())
                        return;

                    if (args.ErrorCode == ServerRequestError.Success &&
                        args.ResponseMessage is LoadAvatarStreamResponseMessage
                        {
                            Success: true,
                            Entry: AllianceInvitationAvatarStreamEntry invitation
                        })
                    {
                        ServerRequestManager.Create(new GameJoinAllianceRequestMessage
                        {
                            AccountId = this.m_session.AccountId,
                            AllianceId = invitation.GetAllianceId(),
                            AvatarStreamId = invitation.GetId(),
                            Invited = true
                        }, ServerManager.GetDocumentSocket(9, this.m_session.AccountId)).OnComplete = this.OnGameAllianceJoin;
                    }
                    else
                    {
                        this.SendAllianceJoinFailed(AllianceJoinFailedMessage.Reason.GENERIC);
                    }
                };
            }
            else
            {
                this.SendAllianceJoinFailed(this.GetJoinRefusal());
            }
        }

        private void OnRequestAlliance(ServerRequestArgs args)
        {
            if (this.m_session.IsDestructed())
                return;
            
            if (args.ErrorCode == ServerRequestError.Success)
            {
                RequestAllianceJoinResponseMessage responseMessage = (RequestAllianceJoinResponseMessage) args.ResponseMessage;

                if (responseMessage.Success)
                {
                    this.m_session.SendPiranhaMessage(new AllianceJoinRequestOkMessage(), 1);
                }
                else
                {
                    AllianceJoinRequestFailedMessage allianceJoinRequestFailedMessage = new AllianceJoinRequestFailedMessage();

                    switch (responseMessage.ErrorReason)
                    {
                        case RequestAllianceJoinResponseMessage.Reason.GENERIC:
                            allianceJoinRequestFailedMessage.SetReason(AllianceJoinRequestFailedMessage.Reason.GENERIC);
                            break;
                        case RequestAllianceJoinResponseMessage.Reason.CLOSED:
                            allianceJoinRequestFailedMessage.SetReason(AllianceJoinRequestFailedMessage.Reason.CLOSED);
                            break;
                        case RequestAllianceJoinResponseMessage.Reason.ALREADY_SENT:
                            allianceJoinRequestFailedMessage.SetReason(AllianceJoinRequestFailedMessage.Reason.ALREADY_SENT);
                            break;
                        case RequestAllianceJoinResponseMessage.Reason.NO_SCORE:
                            allianceJoinRequestFailedMessage.SetReason(AllianceJoinRequestFailedMessage.Reason.NO_SCORE);
                            break;
                        case RequestAllianceJoinResponseMessage.Reason.BANNED:
                            allianceJoinRequestFailedMessage.SetReason(AllianceJoinRequestFailedMessage.Reason.BANNED);
                            break;
                        case RequestAllianceJoinResponseMessage.Reason.TOO_MANY_PENDING_REQUESTS:
                            allianceJoinRequestFailedMessage.SetReason(AllianceJoinRequestFailedMessage.Reason.TOO_MANY_PENDING_REQUESTS);
                            break;
                        case RequestAllianceJoinResponseMessage.Reason.NO_DUEL_SCORE:
                            allianceJoinRequestFailedMessage.SetReason(AllianceJoinRequestFailedMessage.Reason.NO_DUEL_SCORE);
                            break;
                        case RequestAllianceJoinResponseMessage.Reason.NO_TOWN_HALL_LEVEL:
                            allianceJoinRequestFailedMessage.SetReason(AllianceJoinRequestFailedMessage.Reason.NO_TOWN_HALL_LEVEL);
                            break;
                    }

                    this.m_session.SendPiranhaMessage(allianceJoinRequestFailedMessage, 1);
                }
            }
            else
            {
                AllianceJoinRequestFailedMessage allianceJoinRequestFailedMessage = new AllianceJoinRequestFailedMessage();
                allianceJoinRequestFailedMessage.SetReason(AllianceJoinRequestFailedMessage.Reason.GENERIC);
                this.m_session.SendPiranhaMessage(allianceJoinRequestFailedMessage, 1);
            }
        }

        private void SendAllianceJoinFailed(AllianceJoinFailedMessage.Reason reason)
        {
            AllianceJoinFailedMessage allianceJoinFailedMessage = new AllianceJoinFailedMessage();
            allianceJoinFailedMessage.SetReason(reason);
            this.m_session.SendPiranhaMessage(allianceJoinFailedMessage, 1);
        }

        private bool CanJoinAlliance()
        {
            return this.m_session.GameMode != null && !this.IsInAllianceOrJoins() && this.m_session.GameMode.GetPlayerAvatar().HasAllianceCastle();
        }

        /// <summary>Why the player cannot join a clan. The client has no text of its own for a missing castle or village.</summary>
        private AllianceJoinFailedMessage.Reason GetJoinRefusal()
        {
            return this.m_session.GameMode != null && this.IsInAllianceOrJoins() ? AllianceJoinFailedMessage.Reason.ALREADY_IN_ALLIANCE : AllianceJoinFailedMessage.Reason.GENERIC;
        }

        private bool IsInAllianceOrJoins()
        {
            return this.m_session.GameMode.GetPlayerAvatar().IsInAlliance() || this.m_session.GameMode.GetAwaitingExecutionOfCommandType(LogicCommandType.JOIN_ALLIANCE);
        }
    }
}
