using Supercell.Magic.Logic.Data;
using Supercell.Magic.Logic.Level;
using Supercell.Magic.Titan.Json;
using Supercell.Magic.Titan.Math;

namespace Supercell.Magic.Logic.Time
{
	public class LogicTimer
	{
		private int i_remainingTime;
		private int i_endTimestamp;
		private int i_fastForward;

		public LogicTimer()
		{
			i_endTimestamp = -1;
		}

		public void Destruct()
		{
			i_remainingTime = 0;
			i_endTimestamp = -1;
			i_fastForward = 0;
		}

		public int GetRemainingSeconds(LogicTime time)
		{
			return LogicTime.GetRemainingTicksInSeconds((long)i_remainingTime - time.GetTick() - i_fastForward);
		}

		public int GetRemainingMS(LogicTime time)
		{
			return 16 * (i_remainingTime - time.GetTick() - i_fastForward);
		}

		public void StartTimer(int totalSecs, LogicTime time, bool setEndTimestamp, int currentTimestamp)
		{
			i_remainingTime = LogicTime.GetSecondsInTicks(totalSecs) + time.GetTick();
			i_fastForward = 0;

			if (currentTimestamp != -1 && setEndTimestamp)
			{
				i_endTimestamp = currentTimestamp + totalSecs;
			}
		}

		public void FastForward(int totalSecs)
		{
			i_remainingTime -= LogicTime.GetSecondsInTicks(totalSecs);
		}

		public void FastForwardSubticks(int tick)
		{
			if (tick > 0)
			{
				i_remainingTime -= tick;
			}
		}

		public void AdjustEndSubtick(LogicLevel level)
		{
			if (i_endTimestamp != -1)
			{
				int currentTime = LogicDataTables.GetGlobals().AdjustEndSubtickUseCurrentTime()
					? level.GetGameMode().GetCurrentTime()
					: level.GetGameMode().GetStartTime();

				if (currentTime != -1)
				{
					int remainingSecs = i_endTimestamp - currentTime;
					int clamp = LogicDataTables.GetGlobals().GetClampLongTimeStampsToDays();

					if (clamp * 86400 > 0)
					{
						if (remainingSecs > 86400 * clamp)
						{
							remainingSecs = 86400 * clamp;
						}
						else if (remainingSecs < -86400 * clamp)
						{
							remainingSecs = -86400 * clamp;
						}
					}

					i_remainingTime = level.GetLogicTime().GetTick() + LogicTime.GetSecondsInTicks(remainingSecs);
				}
			}
		}

		public int GetEndTimestamp()
		{
			return i_endTimestamp;
		}

		public void SetEndTimestamp(int endTimestamp)
		{
			if (endTimestamp != -1)
			{
				i_endTimestamp = endTimestamp;
			}
		}

		public int GetFastForward()
		{
			return i_fastForward;
		}

		/// <summary>Skips time that a boost gives on top of the real time. A sub tick is 16 ms.</summary>
		public void AddSpecialFastForwardedSeconds(int secs)
		{
			i_fastForward += (int)(1000L * secs / 16);
		}

		public void SetFastForward(int value)
		{
			i_fastForward = value;
		}

		public static void SetLogicTimer(LogicJSONObject jsonObject, LogicTimer timer, LogicLevel level, string key)
		{
			if (timer != null)
			{
				int remainingSeconds = timer.GetRemainingSeconds(level.GetLogicTime());

				if (remainingSeconds > 0)
				{
					jsonObject.Put(key, new LogicJSONNumber(remainingSeconds));
				}
			}
		}

		public static LogicTimer GetLogicTimer(LogicJSONObject jsonObject, LogicTime time, string key, int maxTime)
		{
			LogicJSONNumber number = (LogicJSONNumber)jsonObject.Get(key);

			if (number != null)
			{
				LogicTimer timer = new LogicTimer();

				int remainingSeconds = LogicMath.Min(number.GetIntValue(), maxTime);
				int tick = time.GetTick();

				timer.i_remainingTime = tick + LogicTime.GetSecondsInTicks(remainingSeconds);

				return timer;
			}

			return null;
		}
	}
}