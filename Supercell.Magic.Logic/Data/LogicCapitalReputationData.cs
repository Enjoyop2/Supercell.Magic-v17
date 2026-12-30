using Supercell.Magic.Titan.CSV;
using Supercell.Magic.Titan.Math;

namespace Supercell.Magic.Logic.Data
{
	public class LogicCapitalReputationData : LogicData
	{
		private int i_reputation;
		private int i_maxEstateLevel;
		private int i_rewardCurrency;

		public LogicCapitalReputationData(CSVRow row, LogicDataTable table) : base(row, table)
		{
			// LogicCapitalReputationData.
		}

		/// <summary>v17.360.13 LogicCapitalReputationData::createReferences (0x1009EBC20).</summary>
		public override void CreateReferences()
		{
			base.CreateReferences();

			i_reputation = GetIntegerValue("Reputation", 0);
			i_maxEstateLevel = GetIntegerValue("MaxEstateLevel", 0);
			i_rewardCurrency = GetIntegerValue("RewardCurrency", 0);

			if (GetInstanceID() >= 1)
			{
				int maxEstateLevel = LogicMath.Max(i_maxEstateLevel - 1, LogicDataTables.GetCapitalReputationLevel(GetInstanceID()).i_maxEstateLevel);
				i_maxEstateLevel = LogicMath.Max(LogicMath.Min(maxEstateLevel, LogicDataTables.GetGlobals().GetCapitalResourceCaps().Length - 1), 0);
			}
		}

		public static int GetMaxReputationLevel()
		{
			return LogicDataTables.GetTable(LogicDataType.CAPITAL_REPUTATION).GetItemCount();
		}

		public int GetReputation()
		{
			return i_reputation;
		}

		public int GetMaxEstateLevel()
		{
			return i_maxEstateLevel;
		}

		public int GetRewardCurrency()
		{
			return i_rewardCurrency;
		}
	}
}