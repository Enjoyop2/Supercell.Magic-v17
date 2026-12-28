namespace Supercell.Magic.Logic.Util
{
    using Supercell.Magic.Titan.Math;
    using Supercell.Magic.Titan.Util;

    public class LogicStatusEffectTimer
    {
        private readonly LogicArrayList<int> m_strengths;
        private readonly LogicArrayList<int> m_durations;
        private readonly LogicArrayList<int> m_delays;

        public LogicStatusEffectTimer()
        {
            this.m_strengths = new LogicArrayList<int>();
            this.m_durations = new LogicArrayList<int>();
            this.m_delays = new LogicArrayList<int>();
        }

        public void Tick()
        {
            for (int i = 0; i < this.m_strengths.Size();)
            {
                if (this.m_durations[i] < 1)
                {
                    this.m_delays.Remove(i);
                    this.m_durations.Remove(i);
                    this.m_strengths.Remove(i);
                }
                else
                {
                    this.m_delays[i] = LogicMath.Max(this.m_delays[i], 1) - 1;
                    this.m_durations[i] -= 1;

                    i += 1;
                }
            }
        }

        public void Add(int strength, int duration, int delay)
        {
            for (int i = 0; i < this.m_strengths.Size(); i++)
            {
                if (this.m_strengths[i] == strength)
                {
                    this.m_delays[i] = LogicMath.Min(this.m_delays[i], delay);
                    this.m_durations[i] = LogicMath.Max(this.m_durations[i], delay + duration);

                    return;
                }
            }

            this.m_strengths.Add(strength);
            this.m_delays.Add(delay);
            this.m_durations.Add(delay + duration);
        }

        public void Clear()
        {
            this.m_strengths.Clear();
            this.m_durations.Clear();
            this.m_delays.Clear();
        }

        public int GetStrength()
        {
            int strength = 0;

            for (int i = 0; i < this.m_strengths.Size(); i++)
            {
                if (this.m_delays[i] <= 0)
                {
                    strength = LogicMath.Max(this.m_strengths[i], strength);
                }
            }

            return strength;
        }

        public int GetTotalDuration()
        {
            int duration = 0;

            for (int i = 0; i < this.m_durations.Size(); i++)
            {
                duration = LogicMath.Max(this.m_durations[i], duration);
            }

            return duration;
        }
    }
}
