namespace Supercell.Magic.Logic.Time
{
	public class LogicTime
	{
		private int
			i_tick,
			i_fullTick;

		public void IncreaseTick()
		{
			++i_tick;

			if ((i_tick & 3) == 0)
			{
				++i_fullTick;
			}
		}

		public bool IsFullTick() =>
			((i_tick + 1) & 3) == 0;

		public int GetTick() =>
			i_tick;

		public int GetFullTick() =>
			i_fullTick;

		public int GetTotalMS() =>
			i_fullTick << 6;

		/// <summary>One tick is 16 ms.</summary>
		public static int GetSecondsInTicks(int time) =>
			(int)(1000L * time / 16);

		public static int GetMSInTicks(int time) =>
			time / 16;

		public static int GetTicksInSeconds(int tick) =>
			(int)(16L * tick / 1000);

		/// <summary>Seconds left on a timer: a started second counts as a whole one.</summary>
		public static int GetRemainingTicksInSeconds(long remainingTicks) =>
			remainingTicks < 1 ? 0 : (int)((16 * remainingTicks + 999) / 1000);

		/// <summary>A cooldown counts full ticks of 64 ms.</summary>
		public static int GetCooldownSecondsInTicks(int time) =>
			(int)(1000L * time / 64);

		public static int GetCooldownTicksInSeconds(int time) =>
			(int)(64L * time / 1000);
	}
}