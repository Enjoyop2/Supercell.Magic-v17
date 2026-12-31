namespace Supercell.Magic.Logic.Data
{
    using Supercell.Magic.Titan.CSV;

    public sealed class LogicBuildingVariantData : LogicData
    {
        private LogicBuildingData m_building;
        private LogicSpecialAbilityData[] m_specialAbilities;
        private LogicCharacterData m_requiredCharacter;
        private LogicEffectData m_swapEffect;

        public LogicBuildingVariantData(CSVRow row, LogicDataTable table) : base(row, table)
        {
        }

        public override void CreateReferences()
        {
            base.CreateReferences();
            this.m_building = (LogicBuildingData) LogicDataTables.GetTable(LogicDataType.BUILDING).GetDataByName(this.GetValue("Building", 0), this);
            this.m_specialAbilities = new LogicSpecialAbilityData[this.GetArraySize("SpecialAbilities")];
            for (int i = 0; i < this.m_specialAbilities.Length; i++)
                this.m_specialAbilities[i] = (LogicSpecialAbilityData) LogicDataTables.GetTable(LogicDataType.SPECIAL_ABILITY).GetDataByName(this.GetValue("SpecialAbilities", i), this);
            this.m_requiredCharacter = (LogicCharacterData) LogicDataTables.GetTable(LogicDataType.CHARACTER).GetDataByName(this.GetValue("RequiredCharacter", 0), this);
            this.m_swapEffect = (LogicEffectData) LogicDataTables.GetTable(LogicDataType.EFFECT).GetDataByName(this.GetValue("SwapEffect", 0), this);
        }

        public LogicBuildingData GetBuilding() => this.m_building;
        public int GetMinBuildingLevel() => this.GetIntegerValue("MinBuildingLevel", 0);
        public int GetMaxBuildingLevel() => this.GetIntegerValue("MaxBuildingLevel", 0);
        public string GetIconSWF() => this.GetValue("IconSWF", 0);
        public LogicSpecialAbilityData GetSpecialAbility(int index) => this.m_specialAbilities[index];
        public int GetSpecialAbilitiesLevel(int index) => this.GetClampedIntegerValue("SpecialAbilitiesLevel", index) - 1;
        public int GetSortOrder() => this.GetIntegerValue("SortOrder", 0);
        public LogicCharacterData GetRequiredCharacter() => this.m_requiredCharacter;
        public int GetRequiredCharacterLevel() => this.GetIntegerValue("RequiredCharacterLevel", 0);
        public LogicEffectData GetSwapEffect() => this.m_swapEffect;
        public bool GetAmbientTroops() => this.GetBooleanValue("AmbientTroops", 0);
    }
}
