namespace Supercell.Magic.Logic.Data
{
    using Supercell.Magic.Titan.CSV;
    using Supercell.Magic.Titan.Math;
    using Supercell.Magic.Titan.Util;

    /// <summary>v17.360.13 LogicSeasonalDefenseArchetypeData (seasonal_defense_archetypes): one defense of the platform.</summary>
    public class LogicSeasonalDefenseArchetypeData : LogicData
    {
        private LogicSpecialAbilityData m_specialAbility;

        private readonly LogicArrayList<LogicSeasonalDefenseModuleData> m_modules;
        private readonly LogicArrayList<int> m_totalModuleLevelThresholds;

        public LogicSeasonalDefenseArchetypeData(CSVRow row, LogicDataTable table) : base(row, table)
        {
            this.m_modules = new LogicArrayList<LogicSeasonalDefenseModuleData>();
            this.m_totalModuleLevelThresholds = new LogicArrayList<int>();
        }

        public override void CreateReferences()
        {
            base.CreateReferences();

            this.m_specialAbility = LogicDataTables.GetSpecialAbilityByName(this.GetValue("SpecialAbility", 0), this);

            foreach (string module in this.GetValue("Modules", 0).Split(';'))
            {
                this.m_modules.Add(LogicDataTables.GetSeasonalDefenseModuleDataByName(module, this));
            }

            foreach (string threshold in this.GetValue("TotalModuleLevelThresholds", 0).Split(';'))
            {
                this.m_totalModuleLevelThresholds.Add(LogicStringUtil.ConvertToInt(threshold));
            }
        }

        public LogicSpecialAbilityData GetSpecialAbility()
        {
            return this.m_specialAbility;
        }

        public LogicArrayList<LogicSeasonalDefenseModuleData> GetModules()
        {
            return this.m_modules;
        }

        /// <summary>The levels that all modules together need for each level of the archetype.</summary>
        public LogicArrayList<int> GetTotalModuleLevelThresholds()
        {
            return this.m_totalModuleLevelThresholds;
        }
    }
}
