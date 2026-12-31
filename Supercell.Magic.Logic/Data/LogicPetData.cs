namespace Supercell.Magic.Logic.Data
{
    using System;
    using Supercell.Magic.Titan.CSV;
    using Supercell.Magic.Titan.Debug;

    public sealed class LogicPetData : LogicCharacterData
    {
        public const int HERO_DEATH_ABILITY_TYPE_BOOST_SELF = 0;
        public const int HERO_DEATH_ABILITY_TYPE_RESURRECT_HERO = 1;
        public const int HERO_DEATH_ABILITY_TYPE_SWITCH_HERO = 2;

        private int m_leashLength;
        private int m_heroDeathAbilityType;
        private int[] m_heroDeathAbilityLevel;
        private LogicSpellData m_heroDeathAbilitySpellData;
        private bool m_carriesMaster;
        private bool m_recallWithMaster;
        private string m_armyTrainingPictureSWF;
        private string m_armyTrainingPicture;

        public LogicPetData(CSVRow row, LogicDataTable table) : base(row, table)
        {
            // LogicPetData.
        }

        public override void CreateReferences()
        {
            base.CreateReferences();

            this.m_leashLength = (this.GetIntegerValue("LeashLength", 0) << 9) / 100;
            this.m_carriesMaster = this.GetBooleanValue("CarriesMaster", 0);
            this.m_recallWithMaster = this.GetBooleanValue("RecallWithMaster", 0);
            this.m_heroDeathAbilityLevel = new int[this.GetUpgradeLevelCount()];

            for (int i = 0; i < this.m_heroDeathAbilityLevel.Length; i++)
            {
                this.m_heroDeathAbilityLevel[i] = this.GetClampedIntegerValue("HeroDeathAbilityLevel", i);
            }

            string heroDeathAbilityType = this.GetValue("HeroDeathAbilityType", 0);

            if (string.Equals(heroDeathAbilityType, "BoostSelf", StringComparison.InvariantCultureIgnoreCase))
            {
                this.m_heroDeathAbilityType = LogicPetData.HERO_DEATH_ABILITY_TYPE_BOOST_SELF;
            }
            else if (string.Equals(heroDeathAbilityType, "ResurrectHero", StringComparison.InvariantCultureIgnoreCase))
            {
                this.m_heroDeathAbilityType = LogicPetData.HERO_DEATH_ABILITY_TYPE_RESURRECT_HERO;
            }
            else
            {
                this.m_heroDeathAbilityType = string.Equals(heroDeathAbilityType, "SwitchHero", StringComparison.InvariantCultureIgnoreCase)
                    ? LogicPetData.HERO_DEATH_ABILITY_TYPE_SWITCH_HERO
                    : -1;
            }

            if (this.m_heroDeathAbilityType == LogicPetData.HERO_DEATH_ABILITY_TYPE_BOOST_SELF ||
                this.m_heroDeathAbilityType == LogicPetData.HERO_DEATH_ABILITY_TYPE_RESURRECT_HERO)
            {
                string heroDeathAbilitySpell = this.GetValue("HeroDeathAbilitySpell", 0);
                Debugger.DoAssert(heroDeathAbilitySpell.Length > 0, "Hero death ability requires spell attribute");

                this.m_heroDeathAbilitySpellData = LogicDataTables.GetSpellByName(heroDeathAbilitySpell, this);
                Debugger.DoAssert(this.m_heroDeathAbilitySpellData != null, string.Format("{0} is not valid spell", heroDeathAbilitySpell));
            }

            this.m_armyTrainingPictureSWF = this.GetValue("ArmyTrainingPictureSWF", 0);
            this.m_armyTrainingPicture = this.GetValue("ArmyTrainingPicture", 0);
            this.ParseStatBars();
        }

        // LaboratoryLevel refers to the Pet Shop.
        public override int GetMaxUpgradeLevelForTownHallLevel(int townHallLevel)
        {
            LogicBuildingData petShop = LogicDataTables.GetPetShopData();

            if (petShop != null)
            {
                int maxLevel = petShop.GetMaxUpgradeLevelForTownHallLevel(townHallLevel);

                for (int i = this.GetUpgradeLevelCount() - 1; i >= 0; i--)
                {
                    if (this.GetRequiredLaboratoryLevel(i) <= maxLevel)
                    {
                        return i;
                    }
                }
            }

            return -1;
        }

        public int GetLeashLength()
        {
            return this.m_leashLength;
        }

        public int GetHeroDeathAbilityType()
        {
            return this.m_heroDeathAbilityType;
        }

        public int GetHeroDeathAbilityLevel(int upgLevel)
        {
            return this.m_heroDeathAbilityLevel[upgLevel];
        }

        public LogicSpellData GetHeroDeathAbilitySpell()
        {
            return this.m_heroDeathAbilitySpellData;
        }

        public bool GetCarriesMaster()
        {
            return this.m_carriesMaster;
        }

        public bool GetRecallWithMaster()
        {
            return this.m_recallWithMaster;
        }

        public override int GetCombatItemType()
        {
            return LogicCombatItemData.COMBAT_ITEM_TYPE_PET;
        }

        public int GetSpawnDelay() => GetIntegerValue("SpawnDelay", 0);
    }
}
