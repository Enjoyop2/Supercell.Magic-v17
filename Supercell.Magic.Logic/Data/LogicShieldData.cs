using Supercell.Magic.Titan.CSV;

namespace Supercell.Magic.Logic.Data
{
	public class LogicShieldData : LogicData
	{
		private int m_diamondsCost;
		private int m_cooldownSecs;
		private int m_scoreLimit;

		private int m_timeHours;
		private int m_guardTimeHours;

		public LogicShieldData(CSVRow row, LogicDataTable table) : base(row, table)
		{
			// LogicShieldData.
		}

		public override void CreateReferences()
		{
			base.CreateReferences();

			m_diamondsCost = GetIntegerValue("Diamonds", 0);
			m_cooldownSecs = GetIntegerValue("CooldownS", 0);
			m_scoreLimit = GetIntegerValue("LockedAboveScore", 0);
			m_timeHours = GetIntegerValue("TimeH", 0);
			m_guardTimeHours = GetIntegerValue("GuardTimeH", 0);
		}

		public int GetDiamondsCost()
		{
			return m_diamondsCost;
		}

		public int GetCooldownSecs()
		{
			return m_cooldownSecs;
		}

		public int GetScoreLimit()
		{
			return m_scoreLimit;
		}

		public int GetTimeHours()
		{
			return m_timeHours;
		}

		public int GetGuardTimeHours()
		{
			return m_guardTimeHours;
		}
	}
}