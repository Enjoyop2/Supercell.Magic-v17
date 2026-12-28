namespace Supercell.Magic.Servers.Core.Helper
{
    using Supercell.Magic.Logic.Avatar.Change;
    using Supercell.Magic.Logic.Mode;

    /// <summary>
    ///     Tells the timers the current time, so that they store when they end and count the time spent online. The listener that
    ///     an avatar has by default knows no time (-1).
    /// </summary>
    public class ServerTimeAvatarChangeListener : LogicAvatarChangeListener
    {
        private readonly LogicGameMode m_logicGameMode;

        public ServerTimeAvatarChangeListener(LogicGameMode logicGameMode)
        {
            this.m_logicGameMode = logicGameMode;
        }

        public override int GetCurrentTimestamp()
        {
            return this.m_logicGameMode.GetCurrentTime();
        }
    }
}
