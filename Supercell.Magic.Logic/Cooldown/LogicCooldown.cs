using Supercell.Magic.Logic.Time;
using Supercell.Magic.Titan.Debug;
using Supercell.Magic.Titan.Json;
using Supercell.Magic.Titan.Math;

namespace Supercell.Magic.Logic.Cooldown
{
	public class LogicCooldown
	{
		private int i_targetGlobalId;
		private int i_cooldownTime;

		public LogicCooldown()
		{
			// LogicCooldown.
		}

		public LogicCooldown(int targetGlobalId, int cooldownSecs)
		{
			i_targetGlobalId = targetGlobalId;
			i_cooldownTime = LogicTime.GetCooldownSecondsInTicks(cooldownSecs);
		}

		public void Tick()
		{
			if (i_cooldownTime > 0)
			{
				--i_cooldownTime;
			}
		}

		public void FastForwardTime(int secs)
		{
			i_cooldownTime = LogicMath.Max(i_cooldownTime - LogicTime.GetCooldownSecondsInTicks(secs), 0);
		}

		public void Load(LogicJSONObject jsonObject)
		{
			LogicJSONNumber cooldownNumber = jsonObject.GetJSONNumber("cooldown");
			LogicJSONNumber targetNumber = jsonObject.GetJSONNumber("target");

			if (cooldownNumber == null)
			{
				Debugger.Error("LogicCooldown::load - Cooldown was not found!");
				return;
			}

			if (targetNumber == null)
			{
				Debugger.Error("LogicCooldown::load - Target was not found!");
				return;
			}

			i_cooldownTime = cooldownNumber.GetIntValue();
			i_targetGlobalId = targetNumber.GetIntValue();
		}

		public void Save(LogicJSONObject jsonObject)
		{
			jsonObject.Put("cooldown", new LogicJSONNumber(i_cooldownTime));
			jsonObject.Put("target", new LogicJSONNumber(i_targetGlobalId));
		}

		public int GetCooldownSeconds()
		{
			return LogicTime.GetCooldownTicksInSeconds(i_cooldownTime);
		}

		public int GetTargetGlobalId()
		{
			return i_targetGlobalId;
		}

		public void ExtendTime(int secs)
		{
			i_cooldownTime += LogicTime.GetCooldownSecondsInTicks(secs);
		}
	}
}