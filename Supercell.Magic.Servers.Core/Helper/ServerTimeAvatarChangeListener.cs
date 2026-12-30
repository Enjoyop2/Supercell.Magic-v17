using Supercell.Magic.Logic.Avatar.Change;
using Supercell.Magic.Logic.Mode;

namespace Supercell.Magic.Servers.Core.Helper
{
	/// <summary>
	///     Tells the timers the current time, so that they store when they end and count the time spent online. The listener that
	///     an avatar has by default knows no time (-1).
	/// </summary>
	public class ServerTimeAvatarChangeListener : LogicAvatarChangeListener
	{
		private readonly LogicGameMode m_logicGameMode;

		public ServerTimeAvatarChangeListener(LogicGameMode logicGameMode)
		{
			m_logicGameMode = logicGameMode;
		}

		public override int GetCurrentTimestamp()
		{
			return m_logicGameMode.GetCurrentTime();
		}
	}
}