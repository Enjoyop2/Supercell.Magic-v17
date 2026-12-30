using Supercell.Magic.Titan.Debug;

namespace Supercell.Magic.Logic.Command
{
	/// <summary>Limits how many commands run per second. Times are microseconds, and 60 sub ticks count as a second.</summary>
	public class LogicCommandRateLimiter
	{
		// The time that a command costs.
		private long m_value0;
		// The time that may be saved up, for commands that come at once.
		private long m_value8;
		// The time that is used up.
		private long m_value16;

		public LogicCommandRateLimiter(int commandsPerSecond, int commandsAtOnce)
		{
			SetRate(commandsPerSecond, commandsAtOnce);
		}

		/// <summary>v17.360.13 LogicCommandRateLimiter::setRate (0x10086E938)</summary>
		public void SetRate(int commandsPerSecond, int commandsAtOnce)
		{
			m_value0 = 1000000 / commandsPerSecond;
			m_value8 = m_value0 * commandsAtOnce;
		}

		/// <summary>Returns false when there are too many commands. v17.360.13 LogicCommandRateLimiter::consumeToken (0x10086E974).</summary>
		public bool ConsumeToken(int subTick, int count)
		{
			long now = 1000000L * (subTick + 1) / 60;
			long used = now - m_value8;

			if (used <= m_value16)
			{
				used = m_value16;
			}

			used += m_value0 * count;

			if (used > now)
			{
				Debugger.Warning("Rate limit exceeded");
				return false;
			}

			m_value16 = used;
			return true;
		}
	}
}