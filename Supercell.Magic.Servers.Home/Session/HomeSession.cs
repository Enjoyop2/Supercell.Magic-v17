namespace Supercell.Magic.Servers.Home.Session
{
    using System;
    using System.Threading.Tasks;
    using Supercell.Magic.Servers.Core;
    using Supercell.Magic.Servers.Core.Network.Message.Session;
    using Supercell.Magic.Servers.Core.Session;

    using Supercell.Magic.Servers.Home.Logic.Mode;
    using Supercell.Magic.Servers.Home.Session.Message;

    public class HomeSession : ServerSession
    {
        private Task m_settlement = Task.CompletedTask;

        public LogicMessageManager LogicMessageManager { get; }
        public GameMode GameMode { get; private set; }

        /// <summary>The player left the battle and gets the village next.</summary>
        public bool LeavesBattle { get; set; }

        /// <summary>Game opens the village next.</summary>
        public bool OpensVillage { get; set; }

        public HomeSession(StartServerSessionMessage message) : base(message)
        {
            this.LogicMessageManager = new LogicMessageManager(this);
        }

        public override void Destruct()
        {
            this.DestructGameMode();
            base.Destruct();
        }

        public void SetGameMode(GameMode gameMode)
        {
            this.DestructGameMode();
            this.GameMode = gameMode;
            this.LeavesBattle = false;
            this.OpensVillage = false;
        }

        public void SearchEnemy(GameMatchmakingMessage.GameMatchmakingType type)
        {
            // The cancel can come before its search.
            if (this.OpensVillage)
                return;

            this.SendMessage(new GameMatchmakingMessage
            {
                MatchmakingType = type
            }, 9);
        }

        /// <returns>Completes when the result of the last battle was sent.</returns>
        public Task DestructGameMode()
        {
            if (this.GameMode != null)
            {
                this.m_settlement = HomeSession.Settle(this.GameMode);
                this.GameMode = null;
            }
            return this.m_settlement;
        }

        private static async Task Settle(GameMode gameMode)
        {
            try
            {
                await gameMode.Destruct();
            }
            catch (Exception exception)
            {
                Logging.Error("HomeSession.settle: " + exception);
            }
        }
    }
}