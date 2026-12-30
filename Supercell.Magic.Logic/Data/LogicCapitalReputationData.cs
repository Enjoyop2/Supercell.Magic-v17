using Supercell.Magic.Titan.CSV;
using Supercell.Magic.Titan.Math;

namespace Supercell.Magic.Logic.Data
{
	public class LogicCapitalReputationData : LogicData
	{
		private int m_reputation;
		private int m_maxEstateLevel;
		private int m_rewardCurrency;

		public LogicCapitalReputationData(CSVRow row, LogicDataTable table) : base(row, table)
		{
			// LogicCapitalReputationData.
		}

		/// <summary>v17.360.13 LogicCapitalReputationData::createReferences (0x1009EBC20).</summary>
		public override void CreateReferences()
		{
			base.CreateReferences();

			m_reputation = GetIntegerValue("Reputation", 0);
			m_maxEstateLevel = GetIntegerValue("MaxEstateLevel", 0);
			m_rewardCurrency = GetIntegerValue("RewardCurrency", 0);

			if (GetInstanceID() >= 1)
			{
				int maxEstateLevel = LogicMath.Max(m_maxEstateLevel - 1, LogicDataTables.GetCapitalReputationLevel(GetInstanceID()).m_maxEstateLevel);
				m_maxEstateLevel = LogicMath.Max(LogicMath.Min(maxEstateLevel, LogicDataTables.GetGlobals().GetCapitalResourceCaps().Length - 1), 0);
			}
		}

		public static int GetMaxReputationLevel()
		{
			return LogicDataTables.GetTable(LogicDataType.CAPITAL_REPUTATION).GetItemCount();
		}

		public int GetReputation()
		{
			return m_reputation;
		}

		public int GetMaxEstateLevel()
		{
			return m_maxEstateLevel;
		}

		public int GetRewardCurrency()
		{
			return m_rewardCurrency;
		}
	}
}