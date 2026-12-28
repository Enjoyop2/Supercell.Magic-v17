namespace Supercell.Magic.Logic.Data
{
    using Supercell.Magic.Titan.CSV;
    using Supercell.Magic.Titan.Math;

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

            this.m_reputation = this.GetIntegerValue("Reputation", 0);
            this.m_maxEstateLevel = this.GetIntegerValue("MaxEstateLevel", 0);
            this.m_rewardCurrency = this.GetIntegerValue("RewardCurrency", 0);

            if (this.GetInstanceID() >= 1)
            {
                int maxEstateLevel = LogicMath.Max(this.m_maxEstateLevel - 1, LogicDataTables.GetCapitalReputationLevel(this.GetInstanceID()).m_maxEstateLevel);
                this.m_maxEstateLevel = LogicMath.Max(LogicMath.Min(maxEstateLevel, LogicDataTables.GetGlobals().GetCapitalResourceCaps().Length - 1), 0);
            }
        }

        public static int GetMaxReputationLevel()
        {
            return LogicDataTables.GetTable(LogicDataType.CAPITAL_REPUTATION).GetItemCount();
        }

        public int GetReputation()
        {
            return this.m_reputation;
        }

        public int GetMaxEstateLevel()
        {
            return this.m_maxEstateLevel;
        }

        public int GetRewardCurrency()
        {
            return this.m_rewardCurrency;
        }
    }
}
