namespace Supercell.Magic.Logic.Data
{
    using Supercell.Magic.Titan.CSV;

    public class LogicBoosterData : LogicData
    {
        private int m_maxItems;
        private int m_diamondValue;

        private bool m_enabled;
        private bool m_troop;
        private bool m_building;
        private bool m_spell;
        private bool m_hero;
        private bool m_superTroop;
        private bool m_finishUpgrade;
        private bool m_startAndFinishUpgrade;
        private bool m_maxLevelArmy;
        private bool m_boostResource;
        private bool m_boostProduction;
        private bool m_boostBuilders;
        private bool m_boostClocktower;
        private bool m_boostLaboratory;
        private bool m_boostPetShop;
        private bool m_chargeBBStarBonus;
        private LogicResourceData m_fillStorageResource;

        public LogicBoosterData(CSVRow row, LogicDataTable table) : base(row, table)
        {
            // LogicBoosterData.
        }

        public override void CreateReferences()
        {
            base.CreateReferences();

            this.m_enabled = this.GetBooleanValue("Enabled", 0);
            this.m_maxItems = this.GetIntegerValue("MaxItems", 0);
            this.m_diamondValue = this.GetIntegerValue("DiamondValue", 0);
            this.m_troop = this.GetBooleanValue("Troop", 0);
            this.m_building = this.GetBooleanValue("Building", 0);
            this.m_spell = this.GetBooleanValue("Spell", 0);
            this.m_hero = this.GetBooleanValue("Hero", 0);
            this.m_superTroop = this.GetBooleanValue("SuperTroop", 0);
            this.m_finishUpgrade = !this.GetBooleanValue("StartUpgrade", 0) && this.GetBooleanValue("FinishUpgrade", 0);
            this.m_startAndFinishUpgrade = this.GetBooleanValue("StartUpgrade", 0) && this.GetBooleanValue("FinishUpgrade", 0);
            this.m_maxLevelArmy = this.GetBooleanValue("Power Potion", 0) || this.GetBooleanValue("MaxLevelArmy", 0);
            this.m_boostResource = this.GetBooleanValue("Resource Potion", 0) || this.GetBooleanValue("BoostResource", 0);
            this.m_boostProduction = this.GetBooleanValue("Training Potion", 0) || this.GetBooleanValue("BoostProduction", 0);
            this.m_boostBuilders = this.GetBooleanValue("Builder Potion", 0) || this.GetBooleanValue("BoostBuilders", 0);
            this.m_boostClocktower = this.GetBooleanValue("Clock Tower Potion", 0) || this.GetBooleanValue("BoostClocktower", 0);
            this.m_boostLaboratory = this.GetBooleanValue("BoostLaboratory", 0);
            this.m_boostPetShop = this.GetBooleanValue("BoostPetShop", 0);
            this.m_chargeBBStarBonus = this.GetBooleanValue("ChargeBBStarBonus", 0);
            this.m_fillStorageResource = LogicDataTables.GetResourceByName(this.GetValue("FillStorageResource", 0), this);
        }

        public bool IsEnabled()
        {
            return this.m_enabled;
        }

        public int GetMaxItems()
        {
            return this.m_maxItems;
        }

        public int GetDiamondValue()
        {
            return this.m_diamondValue;
        }

        public bool IsTroop()
        {
            return this.m_troop;
        }

        public bool IsBuilding()
        {
            return this.m_building;
        }

        public bool IsSpell()
        {
            return this.m_spell;
        }

        public bool IsHero()
        {
            return this.m_hero;
        }

        public bool IsSuperTroop()
        {
            return this.m_superTroop;
        }

        public bool IsFinishUpgrade()
        {
            return this.m_finishUpgrade;
        }

        public bool IsStartAndFinishUpgrade()
        {
            return this.m_startAndFinishUpgrade;
        }

        public bool IsChargeBBStarBonus()
        {
            return this.m_chargeBBStarBonus;
        }

        public LogicResourceData GetFillStorageResource()
        {
            return this.m_fillStorageResource;
        }

        public int GetDuration()
        {
            LogicGlobals globals = LogicDataTables.GetGlobals();

            if (this.m_maxLevelArmy)
                return globals.GetMaxArmyBoosterSecs();
            if (this.m_boostResource)
                return globals.GetResourceProductionBoostSecs();
            if (this.m_boostProduction)
                return globals.GetBarracksBoostSecs();
            if (this.m_boostBuilders)
                return globals.GetBuildersBoosterSecs();
            if (this.m_boostClocktower)
                return globals.GetClockTowerBoosterSecs();
            if (this.m_hero && this == LogicDataTables.GetHeroPotionBoosterData())
                return globals.GetHeroPotionBoosterSecs();
            if (this.m_boostLaboratory)
                return globals.GetLaboratoryBoosterSecs();
            if (this.m_boostPetShop)
                return globals.GetPetShopBoosterSecs();

            return 0;
        }
    }
}
