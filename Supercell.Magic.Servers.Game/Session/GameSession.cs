namespace Supercell.Magic.Servers.Game.Session
{
    using System;

    using Supercell.Magic.Logic.Command;
    using Supercell.Magic.Logic.Command.Server;
    using Supercell.Magic.Logic.Message.Avatar;

    using Supercell.Magic.Servers.Core;
    using Supercell.Magic.Servers.Core.Network;
    using Supercell.Magic.Servers.Core.Network.Message;
    using Supercell.Magic.Servers.Core.Network.Message.Account;
    using Supercell.Magic.Servers.Core.Network.Message.Request;
    using Supercell.Magic.Servers.Core.Network.Message.Session;
    using Supercell.Magic.Servers.Core.Network.Request;
    using Supercell.Magic.Servers.Core.Session;

    using Supercell.Magic.Servers.Game.Logic;
    using Supercell.Magic.Servers.Game.Session.Message;

    public class GameSession : ServerSession
    {
        public LogicMessageManager LogicMessageManager { get; }
        public GameAvatar GameAvatar { get; }
        public GameState GameState { get; private set; }

        public DateTime LastDbSave { get; set; }

        // State Vars
        public bool InMatchmaking { get; set; }
        public bool InDuelMatchmaking { get; set; }
        public long SpectateLiveReplayId { get; set; } = -1;
        public int SpectateLiveReplaySlotId { get; set; }
        internal BillingOffer PendingOffer { get; set; }
        internal int CapitalWatch { get; set; }
        internal PrepareWarBattleMessage PendingWarWatch { get; set; }
        
        private GameState m_pendingBattle;

        public GameFakeAttackState FakeAttackState { get; set; }
        
        public GameSession(StartServerSessionMessage message) : base(message)
        {
            this.LogicMessageManager = new LogicMessageManager(this);
            this.GameAvatar = GameAvatarManager.TryGet(this.AccountId, out GameAvatar document) ? document : GameAvatarManager.Create(this.AccountId);

            if (this.GameAvatar.CurrentSession != null)
                GameSessionManager.Remove(this.GameAvatar.CurrentSession.Id);
            this.GameAvatar.CurrentSession = this;

            GameMatchmakingManager.Dequeue(this.GameAvatar);
            ServerRequestManager.Create(new BindServerSocketRequestMessage
            {
                SessionId = this.Id,
                ServerType = 10,
                ServerId = -1
            }, this.m_sockets[1], 10).OnComplete = this.OnHomeServerBound;
        }

        private void OnHomeServerBound(ServerRequestArgs args)
        {
            if (this.IsDestructed())
                return;

            if (args.ErrorCode == ServerRequestError.Success && args.ResponseMessage.Success)
            {
                // This answer can arrive before the UpdateSocketServerSessionMessage of the Proxy, and the village needs the socket now.
                BindServerSocketResponseMessage home = (BindServerSocketResponseMessage) args.ResponseMessage;
                this.m_sockets[home.ServerType] = ServerManager.GetSocket(home.ServerType, home.ServerId);

                if (this.GameAvatar.LogicClientAvatar.IsInAlliance())
                    this.BindAllianceServer();
                this.SendBookmarksListMessageToClient();
                this.SendAvatarStreamMessageToClient();
                FriendService.SendList(this);

                this.LoadGameState(this.GameAvatar.CreateHomeState());
                FriendService.PresenceChanged(this.GameAvatar);
            }
            else
            {
                Logging.Error("GameSession.onHomeServerBound: unable to bind a home server to the session.");
                this.SendMessage(new StopSessionMessage(), 1);
            }
        }

        public override void Destruct()
        {
            GameAvatarManager.ExecuteServerCommandsInOfflineMode(this.GameAvatar);
            GameAvatarManager.Save(this.GameAvatar);
            GameMatchmakingManager.Enqueue(this.GameAvatar);

            this.GameAvatar.CurrentSession = null;
            FriendService.PresenceChanged(this.GameAvatar);

            this.DestructGameState();
            base.Destruct();
        }

        public void BindAllianceServer()
        {
            ServerSocket socket = ServerManager.GetDocumentSocket(11, this.GameAvatar.LogicClientAvatar.GetAllianceId());

            if (socket != null)
            {
                ServerRequestManager.Create(new BindServerSocketRequestMessage
                {
                    ServerType = socket.ServerType,
                    ServerId = socket.ServerId,
                    SessionId = this.Id
                }, this.m_sockets[1]);
            }
        }

        private void SendBookmarksListMessageToClient()
        {
            BookmarksListMessage bookmarksListMessage = new BookmarksListMessage();
            bookmarksListMessage.SetAllianceIds(this.GameAvatar.AllianceBookmarksList);
            this.SendPiranhaMessage(bookmarksListMessage, 1);
        }

        private void SendAvatarStreamMessageToClient()
        {
            ServerMessageManager.SendMessage(new SendAvatarStreamsToClientMessage
            {
                StreamIds = this.GameAvatar.AvatarStreamList,
                SessionId = this.Id
            }, ServerManager.GetDocumentSocket(11, this.GameAvatar.Id));
        }

        public void DestructGameState()
        {
            this.CapitalWatch++;
            this.PendingWarWatch = null;
            if (this.GameState != null)
            {
                // Home unlocks a revenge only after returning the simulated defender.
                if (this.GameState is GameMatchedAttackState attackState && attackState.GameDefenderLocked)
                {
                    var defender = GameAvatarManager.Get(attackState.HomeOwnerAvatar.GetId());
                    if (attackState.RevengeId == null)
                        defender.CurrentHomeLock = null;
                    else if (attackState.LiveReplayId.Equals(defender.CurrentHomeLock?.RevengeReplayId))
                        defender.CurrentHomeLock.AwaitSettlement();
                }

                if (this.GameState.GetSimulationServiceNodeType() == SimulationServiceNodeType.BATTLE)
                {
                    if (this.m_pendingBattle == this.GameState)
                    {
                        this.m_pendingBattle = null;
                        if (this.GameState is GameChallengeAttackState challenge)
                        {
                            // Battle has not received this state and cannot report its cancellation.
                            ServerMessageManager.SendMessage(new EndLiveReplayMessage { AccountId = challenge.LiveReplayId }, 9);
                            ServerMessageManager.SendMessage(new AllianceChallengeReportMessage
                            {
                                AccountId = challenge.AllianceId,
                                StreamId = challenge.StreamId,
                                LiveReplayId = challenge.LiveReplayId
                            }, 11);
                        }
                    }
                    if (this.m_sockets[27] != null)
                    {
                        this.SendMessage(new StopSpecifiedServerSessionMessage
                        {
                            ServerType = 27,
                            ServerId = this.m_sockets[27].ServerId
                        }, 1);
                    }
                }
                else
                {
                    this.SendMessage(new GameStateNullDataMessage(), 10);
                }

                bool wasLive = FriendService.LiveReplay(this.GameAvatar) != null;
                this.PendingOffer = null;
                this.GameState = null;
                if (wasLive)
                    FriendService.PresenceChanged(this.GameAvatar);
                GameAvatarManager.BuilderBase?.Settle(this.AccountId);
            }

            if (this.InMatchmaking)
                GameMatchmakingManager.Dequeue(this);
            if (this.InDuelMatchmaking)
                GameAvatarManager.BuilderBase.Dequeue(this);

            if (this.SpectateLiveReplayId != -1)
            {
                ServerMessageManager.SendMessage(new LiveReplayRemoveSpectatorMessage
                {
                    AccountId = this.SpectateLiveReplayId,
                    SlotId = this.SpectateLiveReplaySlotId,
                    SessionId = this.Id
                }, 9);

                this.SpectateLiveReplayId = -1;
                this.SpectateLiveReplaySlotId = 0;
            }
        }

        internal static byte[] Calendar(Supercell.Magic.Logic.Avatar.LogicClientAvatar player) =>
            ReengagementCalendar.Current(ClanEventCalendar.Current(player.CanPlayCapital() && ServerManager.GetCapitalSocket() != null
                ? Core.Capital.RaidCalendar.Current() : ResourceManager.SERVER_SAVE_FILE_CALENDAR, Core.Util.TimeUtil.GetTimestamp()));

        public void LoadGameState(GameState state)
        {
            if (this.GameState != null)
                throw new Exception("GameSession.loadGameState: current game state should be NULL");

            state.Home.GetGlobalsJSON().Set(ResourceManager.SERVER_SAVE_FILE_GLOBAL);
            state.Home.GetEventsJSON().Set(Calendar(state.PlayerAvatar));

            if (Billing.Sandbox && state is GameHomeState && !this.GameAvatar.HasServerCommandOfType(LogicCommandType.INITIALIZE_OFFER_STATES))
                this.GameAvatar.QueueServerCommand(new LogicInitializeOfferStatesCommand());

            this.GameAvatar.BeginSimulation(state);
            this.GameState = state;
            if (FriendService.LiveReplay(this.GameAvatar) != null)
                FriendService.PresenceChanged(this.GameAvatar);

            if (state.GetSimulationServiceNodeType() == SimulationServiceNodeType.BATTLE)
            {
                this.m_pendingBattle = state;
                ServerRequestManager.Create(new BindServerSocketRequestMessage
                {
                    SessionId = this.Id,
                    ServerType = 27,
                    ServerId = -1
                }, this.m_sockets[1], 10, onComplete: args =>
                {
                    if (this.m_pendingBattle != state || this.IsDestructed())
                        return;
                    if (args.ErrorCode == ServerRequestError.Success && args.ResponseMessage.Success)
                    {
                        this.m_pendingBattle = null;
                        BindServerSocketResponseMessage responseMessage = (BindServerSocketResponseMessage)args.ResponseMessage;

                        this.m_sockets[responseMessage.ServerType] = ServerManager.GetSocket(responseMessage.ServerType, responseMessage.ServerId);
                        this.SendMessage(new GameStateDataMessage
                        {
                            State = state
                        }, responseMessage.ServerType);
                    }
                    else
                    {
                        Logging.Error("GameSession.loadGameState: unable to bind a battle server to the session.");
                        this.SendMessage(new StopSessionMessage(), 1);
                    }
                });
            }
            else
            {
                state.LastBuilderBaseAttackId = this.GameAvatar.LastBuilderBaseAttackId;
                this.SendMessage(new GameStateDataMessage
                {
                    State = state
                }, 10);
            }
        }
    }
}
