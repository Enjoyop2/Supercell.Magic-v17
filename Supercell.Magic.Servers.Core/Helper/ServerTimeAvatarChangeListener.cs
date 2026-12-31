namespace Supercell.Magic.Servers.Core.Helper
{
    using Supercell.Magic.Logic.Avatar.Change;
    using Supercell.Magic.Logic.Mode;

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
