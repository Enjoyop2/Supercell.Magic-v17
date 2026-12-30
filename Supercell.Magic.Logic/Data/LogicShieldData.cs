using Supercell.Magic.Titan.CSV;

namespace Supercell.Magic.Logic.Data
{
	public class LogicShieldData : LogicData
	{
		private int i_diamondsCost;
		private int i_cooldownSecs;
		private int i_scoreLimit;

		private int i_timeHours;
		private int i_guardTimeHours;

		public LogicShieldData(CSVRow row, LogicDataTable table) : base(row, table)
		{
			// LogicShieldData.
		}

		public override void CreateReferences()
		{
			base.CreateReferences();

			i_diamondsCost = GetIntegerValue("Diamonds", 0);
			i_cooldownSecs = GetIntegerValue("CooldownS", 0);
			i_scoreLimit = GetIntegerValue("LockedAboveScore", 0);
			i_timeHours = GetIntegerValue("TimeH", 0);
			i_guardTimeHours = GetIntegerValue("GuardTimeH", 0);
		}

		public int GetDiamondsCost()
		{
			return i_diamondsCost;
		}

		public int GetCooldownSecs()
		{
			return i_cooldownSecs;
		}

		public int GetScoreLimit()
		{
			return i_scoreLimit;
		}

		public int GetTimeHours()
		{
			return i_timeHours;
		}

		public int GetGuardTimeHours()
		{
			return i_guardTimeHours;
		}
	}
}