using Supercell.Magic.Titan.CSV;

namespace Supercell.Magic.Logic.Data
{
	public class LogicShieldData : LogicData
	{
		private int
			i_diamondsCost,
			i_cooldownSecs,
			i_scoreLimit,
			i_timeHours,
			i_guardTimeHours;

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

		public int GetDiamondsCost() =>
			i_diamondsCost;

		public int GetCooldownSecs() =>
			i_cooldownSecs;

		public int GetScoreLimit() =>
			i_scoreLimit;

		public int GetTimeHours() =>
			i_timeHours;

		public int GetGuardTimeHours() =>
			i_guardTimeHours;
	}
}