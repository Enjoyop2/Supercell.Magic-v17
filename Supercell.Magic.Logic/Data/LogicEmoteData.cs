namespace Supercell.Magic.Logic.Data
{
    using Supercell.Magic.Titan.CSV;

    public sealed class LogicEmoteData : LogicData
    {
        private LogicResourceData m_costResource;
        private LogicEffectData m_soundEffect;

        public LogicEmoteData(CSVRow row, LogicDataTable table) : base(row, table)
        {
        }

        public override void CreateReferences()
        {
            base.CreateReferences();
            this.m_costResource = (LogicResourceData) LogicDataTables.GetTable(LogicDataType.RESOURCE).GetDataByName(this.GetValue("CostResource", 0), this);
            this.m_soundEffect = (LogicEffectData) LogicDataTables.GetTable(LogicDataType.EFFECT).GetDataByName(this.GetValue("SoundEffect", 0), this);
        }

        public int GetSetID() => this.GetIntegerValue("SetID", 0);
        public string GetSetTID() => this.GetValue("SetTID", 0);
        public int GetRarity() => this.GetIntegerValue("Rarity", 0);
        public string GetSWF() => this.GetValue("SWF", 0);
        public string GetExportName() => this.GetValue("ExportName", 0);
        public string GetIconSWF() => this.GetValue("IconSWF", 0);
        public bool GetIsBonusEmote() => this.GetBooleanValue("IsBonusEmote", 0);
        public string GetUnlockDeeplink() => this.GetValue("UnlockDeeplink", 0);
        public string GetUnlockTID() => this.GetValue("UnlockTID", 0);
        public int GetSortOrder() => this.GetIntegerValue("SortOrder", 0);
        public bool GetDisabled() => this.GetBooleanValue("Disabled", 0);
        public bool GetDefaultSet() => this.GetBooleanValue("DefaultSet", 0);
        public int GetCost() => this.GetIntegerValue("Cost", 0);
        public LogicResourceData GetCostResource() => this.m_costResource;
        // League rewards and emotes with their own price are never in an offer.
        public bool IsExcludedFromOffers()
        {
            return this.GetCost() >= 1 && this.m_costResource != null || this.GetRarity() == 3;
        }

        public int GetMinLeagueTier() => this.GetIntegerValue("MinLeagueTier", 0);
        public LogicEffectData GetSoundEffect() => this.m_soundEffect;
    }
}
