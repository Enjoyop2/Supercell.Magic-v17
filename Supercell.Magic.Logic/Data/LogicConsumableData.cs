namespace Supercell.Magic.Logic.Data
{
    using Supercell.Magic.Titan.CSV;

    public class LogicConsumableData : LogicData
    {
        private int m_villageType;
        private int m_durationSeconds;
        private int m_boostMultiplier;
        private int m_battleUsages;
        private int m_instantUsages;

        private bool m_boostUpgradeSpeed;
        private bool m_boostResearchSpeed;
        private bool m_boostTroopLevel;
        private bool m_boostSpellLevel;
        private bool m_boostHeroLevel;
        private bool m_boostPetLevel;
        private bool m_boostEquipmentLevel;
        private bool m_instantTraining;
        private bool m_refillClanCastle;

        public LogicConsumableData(CSVRow row, LogicDataTable table) : base(row, table)
        {
            // LogicConsumableData.
        }

        public override void CreateReferences()
        {
            base.CreateReferences();

            this.m_villageType = this.GetIntegerValue("VillageType", 0);
            this.m_durationSeconds = this.GetIntegerValue("DurationSeconds", 0);
            this.m_boostMultiplier = this.GetIntegerValue("BoostMultiplier", 0);
            this.m_battleUsages = this.GetIntegerValue("BattleUsages", 0);
            this.m_instantUsages = this.GetIntegerValue("InstantUsages", 0);

            this.m_boostUpgradeSpeed = this.GetBooleanValue("BoostUpgradeSpeed", 0);
            this.m_boostResearchSpeed = this.GetBooleanValue("BoostResearchSpeed", 0);
            this.m_boostTroopLevel = this.GetBooleanValue("BoostTroopLevel", 0);
            this.m_boostSpellLevel = this.GetBooleanValue("BoostSpellLevel", 0);
            this.m_boostHeroLevel = this.GetBooleanValue("BoostHeroLevel", 0);
            this.m_boostPetLevel = this.GetBooleanValue("BoostPetLevel", 0);
            this.m_boostEquipmentLevel = this.GetBooleanValue("BoostEquipmentLevel", 0);
            this.m_instantTraining = this.GetBooleanValue("InstantTraining", 0);
            this.m_refillClanCastle = this.GetBooleanValue("RefillCC", 0);
        }

        public int GetVillageType()
        {
            return this.m_villageType;
        }

        public int GetDurationSeconds()
        {
            return this.m_durationSeconds;
        }

        public int GetBoostMultiplier()
        {
            return this.m_boostMultiplier;
        }

        public int GetBattleUsages()
        {
            return this.m_battleUsages;
        }

        public int GetInstantUsages()
        {
            return this.m_instantUsages;
        }

        public bool IsBoostUpgradeSpeed()
        {
            return this.m_boostUpgradeSpeed;
        }

        public bool IsBoostResearchSpeed()
        {
            return this.m_boostResearchSpeed;
        }

        public bool IsBoostTroopLevel()
        {
            return this.m_boostTroopLevel;
        }

        public bool IsBoostSpellLevel()
        {
            return this.m_boostSpellLevel;
        }

        public bool IsBoostHeroLevel()
        {
            return this.m_boostHeroLevel;
        }

        public bool IsBoostPetLevel()
        {
            return this.m_boostPetLevel;
        }

        public bool IsBoostEquipmentLevel()
        {
            return this.m_boostEquipmentLevel;
        }

        public bool IsInstantTraining()
        {
            return this.m_instantTraining;
        }

        public bool IsRefillClanCastle()
        {
            return this.m_refillClanCastle;
        }

        public string GetUseTID() => GetValue("UseTID", 0);
        public bool IsTicket() => GetBooleanValue("IsTicket", 0);
        public int GetBoostLootPercentage() => GetIntegerValue("BoostLootPercentage", 0);
        public int GetDefenseUsages() => GetIntegerValue("DefenseUsages", 0);
        public int GetBoostDefenseLootPercentage() => GetIntegerValue("BoostDefenseLootPercentage", 0);
        public int GetAutoFillCCBattles() => GetIntegerValue("AutoFillCCBattles", 0);
        public int GetActivationExpirySeconds() => GetIntegerValue("ActivationExpirySeconds", 0);
        public int GetExtraStarBonuses() => GetIntegerValue("ExtraStarBonuses", 0);
        public bool GetUniqueInStorage() => GetBooleanValue("UniqueInStorage", 0);
    }
}
