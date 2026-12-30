using Supercell.Magic.Titan.Math;
using Supercell.Magic.Titan.Util;

namespace Supercell.Magic.Logic.Util
{
	public class LogicStatusEffectTimer
	{
		private readonly LogicArrayList<int> m_strengths;
		private readonly LogicArrayList<int> m_durations;
		private readonly LogicArrayList<int> m_delays;

		public LogicStatusEffectTimer()
		{
			m_strengths = new LogicArrayList<int>();
			m_durations = new LogicArrayList<int>();
			m_delays = new LogicArrayList<int>();
		}

		public void Tick()
		{
			for (int i = 0; i < m_strengths.Size();)
			{
				if (m_durations[i] < 1)
				{
					m_delays.Remove(i);
					m_durations.Remove(i);
					m_strengths.Remove(i);
				}
				else
				{
					m_delays[i] = LogicMath.Max(m_delays[i], 1) - 1;
					m_durations[i] -= 1;

					i += 1;
				}
			}
		}

		public void Add(int strength, int duration, int delay)
		{
			for (int i = 0; i < m_strengths.Size(); i++)
			{
				if (m_strengths[i] == strength)
				{
					m_delays[i] = LogicMath.Min(m_delays[i], delay);
					m_durations[i] = LogicMath.Max(m_durations[i], delay + duration);

					return;
				}
			}

			m_strengths.Add(strength);
			m_delays.Add(delay);
			m_durations.Add(delay + duration);
		}

		public void Clear()
		{
			m_strengths.Clear();
			m_durations.Clear();
			m_delays.Clear();
		}

		public int GetStrength()
		{
			int strength = 0;

			for (int i = 0; i < m_strengths.Size(); i++)
			{
				if (m_delays[i] <= 0)
				{
					strength = LogicMath.Max(m_strengths[i], strength);
				}
			}

			return strength;
		}

		public int GetTotalDuration()
		{
			int duration = 0;

			for (int i = 0; i < m_durations.Size(); i++)
			{
				duration = LogicMath.Max(m_durations[i], duration);
			}

			return duration;
		}
	}
}