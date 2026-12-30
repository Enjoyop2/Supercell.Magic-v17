using Supercell.Magic.Titan.Math;

namespace Supercell.Magic.Logic.Avatar
{
	/// <summary>A timer that lives in avatar variables: the sub tick and the timestamp at which it ends and, when it can be paused, the ticks left.</summary>
	public class LogicVariableTimer
	{
		private readonly LogicClientAvatar m_avatar;

		private readonly int m_endSubTickVariable;
		private readonly int m_endTimestampVariable;
		private readonly int m_pausedTicksVariable;

		/// <param name="pausedTicksVariable">-1 for a timer that cannot be paused.</param>
		public LogicVariableTimer(LogicClientAvatar avatar, int endSubTickVariable, int endTimestampVariable, int pausedTicksVariable)
		{
			m_avatar = avatar;
			m_endSubTickVariable = endSubTickVariable;
			m_endTimestampVariable = endTimestampVariable;
			m_pausedTicksVariable = pausedTicksVariable;
		}

		public bool IsPaused()
		{
			return m_avatar.GetVariableById(m_pausedTicksVariable) > 0;
		}

		public int GetSecondsRemaining()
		{
			int remainingTicks = m_avatar.GetVariableById(m_endSubTickVariable) - GetTick();

			return IsPaused() || remainingTicks < 1 ? 0 : (int)((16L * remainingTicks + 999) / 1000);
		}

		public int GetPausedSecondsRemaining()
		{
			return (int)((16L * m_avatar.GetVariableById(m_pausedTicksVariable) + 999) / 1000);
		}

		/// <summary>Adds the seconds to those that are left.</summary>
		public void Start(int secs, int passedSecs)
		{
			Resume();

			int remainingSecs = GetSecondsRemaining() + secs - passedSecs;

			if (remainingSecs < 1)
			{
				m_avatar.SetVariableById(m_endSubTickVariable, GetTick());
			}
			else
			{
				SetEnd(LogicVariableTimer.GetTicks(remainingSecs), remainingSecs);
			}
		}

		public int Tick()
		{
			int remainingSecs = GetSecondsRemaining();

			if (remainingSecs == 0)
			{
				m_avatar.SetVariableById(m_endSubTickVariable, 0);
			}

			return remainingSecs;
		}

		public bool Pause()
		{
			int remainingSecs = GetSecondsRemaining();

			if (m_pausedTicksVariable < 0 || remainingSecs == 0)
			{
				return false;
			}

			m_avatar.SetVariableById(m_pausedTicksVariable, LogicVariableTimer.GetTicks(remainingSecs));
			return true;
		}

		public bool Resume()
		{
			int pausedTicks = m_avatar.GetVariableById(m_pausedTicksVariable);

			if (pausedTicks < 1)
			{
				return false;
			}

			m_avatar.SetVariableById(m_pausedTicksVariable, 0);
			SetEnd(pausedTicks, (int)(16L * pausedTicks / 1000));
			return true;
		}

		/// <param name="timestamp">The current time; the timer then ends at its stored timestamp. -1 when unknown.</param>
		public int FastForward(int secs, int timestamp)
		{
			int remainingSecs = GetSecondsRemaining() - secs;
			int endSubTick = 0;

			if (remainingSecs > 0)
			{
				int endTimestamp = m_avatar.GetVariableById(m_endTimestampVariable);

				endSubTick = timestamp < 1 || endTimestamp < 1
					? m_avatar.GetVariableById(m_endSubTickVariable) - LogicVariableTimer.GetTicks(secs)
					: GetTick() + LogicVariableTimer.GetTicks(endTimestamp - timestamp - secs);
			}

			m_avatar.SetVariableById(m_endSubTickVariable, endSubTick);
			return remainingSecs;
		}

		private static int GetTicks(int secs)
		{
			return (int)(1000L * secs / 16);
		}

		private int GetTick()
		{
			return m_avatar.GetLevel().GetLogicTime().GetTick();
		}

		private void SetEnd(int ticks, int secs)
		{
			int timestamp = m_avatar.GetLevel().GetHomeOwnerAvatarChangeListener().GetCurrentTimestamp();

			m_avatar.SetVariableById(m_endSubTickVariable, GetTick() + ticks);

			if (timestamp != -1)
			{
				m_avatar.SetVariableById(m_endTimestampVariable, timestamp + secs);
			}
		}
	}
}