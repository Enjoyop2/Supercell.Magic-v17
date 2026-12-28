namespace Supercell.Magic.Servers.Home.Logic.Mode.Listener
{
    using Supercell.Magic.Logic.Home.Change;

    public class HomeChangeListener : LogicHomeChangeListener
    {
        private readonly GameMode m_gameMode;

        public int ShieldSeconds { get; private set; }
        public int GuardSeconds { get; private set; }

        public override void ShieldActivated(int shield, int guard)
        {
            this.ShieldSeconds = shield;
            this.GuardSeconds = guard;
        }

        public override void GuardActivated(int guard)
        {
            this.GuardSeconds = guard;

            // LoadHomeState reads both timers back from the home after loadingFinished grants the guard.
            var mode = this.m_gameMode.GetLogicGameMode();
            if (mode.GetState() == 1)
            {
                var home = mode.GetLevel().GetHome();
                home.SetGuardDurationSeconds(guard);
                home.SetPersonalBreakSeconds(mode.GetPersonalBreakRemainingSeconds());
            }
        }

        public HomeChangeListener(GameMode gameMode)
        {
            this.m_gameMode = gameMode;
        }
    }
}