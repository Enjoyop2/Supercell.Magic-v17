namespace Supercell.Magic.Logic.Data
{
    using Supercell.Magic.Titan.CSV;
    using Supercell.Magic.Titan.Debug;

    public class LogicCalendarEventFunctionData : LogicData
    {
        public const int FUNCTION_TYPE_TROOP_TRAINING_BOOST = 0;
        public const int FUNCTION_TYPE_SPELL_BREWING_BOOST = 1;
        public const int FUNCTION_TYPE_BUILDING_BOOST = 2;
        public const int FUNCTION_TYPE_TROOP_DISCOUNT = 3;
        public const int FUNCTION_TYPE_SPELL_DISCOUNT = 4;
        public const int FUNCTION_TYPE_CLAN_XP_MULTIPLIER = 5;
        public const int FUNCTION_TYPE_OFFER_BUNDLE = 6;
        public const int FUNCTION_TYPE_STAR_BONUS_MULTIPLIER = 7;
        public const int FUNCTION_TYPE_ENABLE_TROOP = 8;
        public const int FUNCTION_TYPE_ENABLE_SPELL = 9;
        public const int FUNCTION_TYPE_ENABLE_TRAP = 10;
        public const int FUNCTION_TYPE_USE_TROOP = 11;
        public const int FUNCTION_TYPE_TARGETING_TOWN_HALL_LEVEL = 12;
        public const int FUNCTION_TYPE_TARGETING_PURCHASED_DIAMONDS = 13;
        public const int FUNCTION_TYPE_ENABLE_BILLING_PACKAGE = 14;
        public const int FUNCTION_TYPE_CHANGE_WORKER_LOOK = 15;
        public const int FUNCTION_TYPE_GIVE_FREE_TROOPS = 16;
        public const int FUNCTION_TYPE_GIVE_FREE_SPELLS = 17;
        public const int FUNCTION_TYPE_GIVE_FREE_HERO_HEALTH = 18;
        public const int FUNCTION_TYPE_BUILDING_SIGN = 19;
        public const int FUNCTION_TYPE_BUILDING_DESTROYED_SPAWN_UNIT = 20;
        public const int FUNCTION_TYPE_USE_SPELL = 21;
        public const int FUNCTION_TYPE_CLAN_WAR_LOOT_MULTIPLIER = 22;
        public const int FUNCTION_TYPE_USE_TROOP_GIVE_BOOSTER = 23;
        public const int FUNCTION_TYPE_USE_SPELL_GIVE_BOOSTER = 24;
        public const int FUNCTION_TYPE_TROOP_TRAINING_TIME = 25;
        public const int FUNCTION_TYPE_SPELL_BREWING_TIME = 26;
        public const int FUNCTION_TYPE_TROOP_TRAINING_TIME_ALL = 27;
        public const int FUNCTION_TYPE_SPELL_BREWING_TIME_ALL = 28;
        public const int FUNCTION_TYPE_HERO_HEAL_TIME = 29;
        public const int FUNCTION_TYPE_BUILDER_BASE_STAR_BONUS_MULTIPLIER = 30;
        public const int FUNCTION_TYPE_BUILDING_COST = 31;
        public const int FUNCTION_TYPE_CLAN_WAR_LOOT_MULTIPLIER_ORE = 32;
        public const int FUNCTION_TYPE_GIVE_FREE_SUPER_LICENCE = 33;
        public const int FUNCTION_TYPE_BUILDING_UPGRADE_TIME_DISCOUNT = 34;
        public const int FUNCTION_TYPE_LAB_RESEARCH_TIME_DISCOUNT = 35;
        public const int FUNCTION_TYPE_BONUS_MULTIPLAYER_TROOPS = 36;
        public const int FUNCTION_TYPE_BONUS_MULTIPLAYER_SPELLS = 37;
        public const int FUNCTION_TYPE_ENABLE_HERO = 38;
        public const int FUNCTION_TYPE_ENABLE_DECO = 39;
        public const int FUNCTION_TYPE_EXPENDABLE_TROOPS = 40;
        public const int FUNCTION_TYPE_EXPENDABLE_SPELLS = 41;

        public const int PARAMETER_TYPE_BOOLEAN = 0;
        public const int PARAMETER_TYPE_INT = 1;
        public const int PARAMETER_TYPE_STRING = 2;
        public const int PARAMETER_TYPE_TROOP = 3;
        public const int PARAMETER_TYPE_SPELL = 4;
        public const int PARAMETER_TYPE_BUILDING = 5;
        public const int PARAMETER_TYPE_TRAP = 6;
        public const int PARAMETER_TYPE_BUNDLE = 7;
        public const int PARAMETER_TYPE_BILLING_PACKAGE = 8;
        public const int PARAMETER_TYPE_ANIMATION = 9;
        public const int PARAMETER_TYPE_HERO = 10;
        public const int PARAMETER_TYPE_BOOSTER = 11;
        public const int PARAMETER_TYPE_RESOURCE = 12;
        public const int PARAMETER_TYPE_SUPER_LICENCE = 13;
        public const int PARAMETER_TYPE_DECO = 14;

        private bool m_targetingSupported;

        private int[] m_parameterType;
        private string[] m_parameterName;
        private string[] m_description;

        private int[] m_minValue;
        private int[] m_maxValue;
        private bool[] m_optional;

        private int m_category;
        private int m_functionType;

        public LogicCalendarEventFunctionData(CSVRow row, LogicDataTable table) : base(row, table)
        {
            // LogicCalendarEventFunctionData.
        }

        public override void CreateReferences()
        {
            base.CreateReferences();

            int size = this.GetArraySize("ParameterType");

            this.m_parameterType = new int[size];
            this.m_parameterName = new string[size];
            this.m_description = new string[size];
            this.m_minValue = new int[size];
            this.m_maxValue = new int[size];
            this.m_optional = new bool[size];

            for (int i = 0; i < size; i++)
            {
                this.m_parameterType[i] = this.GetParameterTypeByName(this.GetValue("ParameterType", i));
                this.m_parameterName[i] = this.GetValue("ParameterName", i);
                this.m_description[i] = this.GetValue("Description", i);
                this.m_optional[i] = this.GetBooleanValue("Optional", i);
                this.m_minValue[i] = this.GetValue("MinValue", i).Length > 0 ? this.GetIntegerValue("MinValue", i) : int.MinValue;
                this.m_maxValue[i] = this.GetValue("MaxValue", i).Length > 0 ? this.GetIntegerValue("MaxValue", i) : int.MaxValue;
            }

            this.m_category = this.GetCategoryByName(this.GetValue("Category", 0));
            this.m_functionType = this.GetFunctionByName(this.GetName());

            this.m_targetingSupported = this.GetBooleanValue("TargetingSupported", 0);

            for (int i = 0; i < size; i++)
            {
                Debugger.DoAssert(!string.IsNullOrEmpty(this.m_parameterName[i]), "Parameter index " + i + " name missing!");
            }
        }

        public int GetCategoryByName(string name)
        {
            switch (name)
            {
                case "Modifier":
                    return 1;
                case "Targeting":
                    return 2;
                default:
                    return -1;
            }
        }

        public int GetFunctionByName(string name)
        {
            switch (name)
            {
                case "TroopTrainingBoost":
                    return LogicCalendarEventFunctionData.FUNCTION_TYPE_TROOP_TRAINING_BOOST;
                case "SpellBrewingBoost":
                    return LogicCalendarEventFunctionData.FUNCTION_TYPE_SPELL_BREWING_BOOST;
                case "BuildingBoost":
                    return LogicCalendarEventFunctionData.FUNCTION_TYPE_BUILDING_BOOST;
                case "TroopDiscount":
                    return LogicCalendarEventFunctionData.FUNCTION_TYPE_TROOP_DISCOUNT;
                case "SpellDiscount":
                    return LogicCalendarEventFunctionData.FUNCTION_TYPE_SPELL_DISCOUNT;
                case "ClanXPMultiplier":
                    return LogicCalendarEventFunctionData.FUNCTION_TYPE_CLAN_XP_MULTIPLIER;
                case "StarBonusMultiplier":
                    return LogicCalendarEventFunctionData.FUNCTION_TYPE_STAR_BONUS_MULTIPLIER;
                case "OfferBundle":
                    return LogicCalendarEventFunctionData.FUNCTION_TYPE_OFFER_BUNDLE;
                case "EnableTroop":
                    return LogicCalendarEventFunctionData.FUNCTION_TYPE_ENABLE_TROOP;
                case "EnableSpell":
                    return LogicCalendarEventFunctionData.FUNCTION_TYPE_ENABLE_SPELL;
                case "EnableTrap":
                    return LogicCalendarEventFunctionData.FUNCTION_TYPE_ENABLE_TRAP;
                case "UseTroop":
                    return LogicCalendarEventFunctionData.FUNCTION_TYPE_USE_TROOP;
                case "EnableBillingPackage":
                    return LogicCalendarEventFunctionData.FUNCTION_TYPE_ENABLE_BILLING_PACKAGE;
                case "TargetingTownHallLevel":
                    return LogicCalendarEventFunctionData.FUNCTION_TYPE_TARGETING_TOWN_HALL_LEVEL;
                case "TargetingPurchasedDiamonds":
                    return LogicCalendarEventFunctionData.FUNCTION_TYPE_TARGETING_PURCHASED_DIAMONDS;
                case "ChangeWorkerLook":
                    return LogicCalendarEventFunctionData.FUNCTION_TYPE_CHANGE_WORKER_LOOK;
                case "GiveFreeTroops":
                    return LogicCalendarEventFunctionData.FUNCTION_TYPE_GIVE_FREE_TROOPS;
                case "GiveFreeSpells":
                    return LogicCalendarEventFunctionData.FUNCTION_TYPE_GIVE_FREE_SPELLS;
                case "GiveFreeHeroHealth":
                    return LogicCalendarEventFunctionData.FUNCTION_TYPE_GIVE_FREE_HERO_HEALTH;
                case "BuildingSign":
                    return LogicCalendarEventFunctionData.FUNCTION_TYPE_BUILDING_SIGN;
                case "BuildingDestroyedSpawnUnit":
                    return LogicCalendarEventFunctionData.FUNCTION_TYPE_BUILDING_DESTROYED_SPAWN_UNIT;
                case "UseSpell":
                    return LogicCalendarEventFunctionData.FUNCTION_TYPE_USE_SPELL;
                case "ClanWarLootMultiplier":
                    return LogicCalendarEventFunctionData.FUNCTION_TYPE_CLAN_WAR_LOOT_MULTIPLIER;
                case "UseTroopGiveBooster":
                    return LogicCalendarEventFunctionData.FUNCTION_TYPE_USE_TROOP_GIVE_BOOSTER;
                case "UseSpellGiveBooster":
                    return LogicCalendarEventFunctionData.FUNCTION_TYPE_USE_SPELL_GIVE_BOOSTER;
                case "TroopTrainingTime":
                    return LogicCalendarEventFunctionData.FUNCTION_TYPE_TROOP_TRAINING_TIME;
                case "SpellBrewingTime":
                    return LogicCalendarEventFunctionData.FUNCTION_TYPE_SPELL_BREWING_TIME;
                case "TroopTrainingTimeAll":
                    return LogicCalendarEventFunctionData.FUNCTION_TYPE_TROOP_TRAINING_TIME_ALL;
                case "SpellBrewingTimeAll":
                    return LogicCalendarEventFunctionData.FUNCTION_TYPE_SPELL_BREWING_TIME_ALL;
                case "HeroHealTime":
                    return LogicCalendarEventFunctionData.FUNCTION_TYPE_HERO_HEAL_TIME;
                case "BuilderBaseStarBonusMultiplier":
                    return LogicCalendarEventFunctionData.FUNCTION_TYPE_BUILDER_BASE_STAR_BONUS_MULTIPLIER;
                case "BuildingCost":
                    return LogicCalendarEventFunctionData.FUNCTION_TYPE_BUILDING_COST;
                case "ClanWarLootMultiplierOre":
                    return LogicCalendarEventFunctionData.FUNCTION_TYPE_CLAN_WAR_LOOT_MULTIPLIER_ORE;
                case "GiveFreeSuperLicence":
                    return LogicCalendarEventFunctionData.FUNCTION_TYPE_GIVE_FREE_SUPER_LICENCE;
                case "BuildingUpgradeTimeDiscount":
                    return LogicCalendarEventFunctionData.FUNCTION_TYPE_BUILDING_UPGRADE_TIME_DISCOUNT;
                case "LabResearchTimeDiscount":
                    return LogicCalendarEventFunctionData.FUNCTION_TYPE_LAB_RESEARCH_TIME_DISCOUNT;
                case "BonusMultiplayerTroops":
                    return LogicCalendarEventFunctionData.FUNCTION_TYPE_BONUS_MULTIPLAYER_TROOPS;
                case "BonusMultiplayerSpells":
                    return LogicCalendarEventFunctionData.FUNCTION_TYPE_BONUS_MULTIPLAYER_SPELLS;
                case "EnableHero":
                    return LogicCalendarEventFunctionData.FUNCTION_TYPE_ENABLE_HERO;
                case "EnableDeco":
                    return LogicCalendarEventFunctionData.FUNCTION_TYPE_ENABLE_DECO;
                case "ExpendableTroops":
                    return LogicCalendarEventFunctionData.FUNCTION_TYPE_EXPENDABLE_TROOPS;
                case "ExpendableSpells":
                    return LogicCalendarEventFunctionData.FUNCTION_TYPE_EXPENDABLE_SPELLS;
                default:
                    return -1;
            }
        }

        private int GetParameterTypeByName(string name)
        {
            switch (name.ToLowerInvariant())
            {
                case "boolean":
                    return LogicCalendarEventFunctionData.PARAMETER_TYPE_BOOLEAN;
                case "int":
                    return LogicCalendarEventFunctionData.PARAMETER_TYPE_INT;
                case "string":
                    return LogicCalendarEventFunctionData.PARAMETER_TYPE_STRING;
                case "troop":
                    return LogicCalendarEventFunctionData.PARAMETER_TYPE_TROOP;
                case "spell":
                    return LogicCalendarEventFunctionData.PARAMETER_TYPE_SPELL;
                case "building":
                    return LogicCalendarEventFunctionData.PARAMETER_TYPE_BUILDING;
                case "trap":
                    return LogicCalendarEventFunctionData.PARAMETER_TYPE_TRAP;
                case "bundle":
                    return LogicCalendarEventFunctionData.PARAMETER_TYPE_BUNDLE;
                case "billingpackage":
                    return LogicCalendarEventFunctionData.PARAMETER_TYPE_BILLING_PACKAGE;
                case "animation":
                    return LogicCalendarEventFunctionData.PARAMETER_TYPE_ANIMATION;
                case "hero":
                    return LogicCalendarEventFunctionData.PARAMETER_TYPE_HERO;
                case "booster":
                    return LogicCalendarEventFunctionData.PARAMETER_TYPE_BOOSTER;
                case "resource":
                    return LogicCalendarEventFunctionData.PARAMETER_TYPE_RESOURCE;
                case "deco":
                    return LogicCalendarEventFunctionData.PARAMETER_TYPE_DECO;
                case "superlicence":
                    return LogicCalendarEventFunctionData.PARAMETER_TYPE_SUPER_LICENCE;
                default:
                    return -1;
            }
        }

        public int GetParameterType(int index)
        {
            if (index >= this.m_parameterType.Length)
            {
                Debugger.Warning(string.Format("Functions can only takes {0} parameters. index={1}", this.m_parameterType.Length, index));
                return -1;
            }

            return this.m_parameterType[index];
        }

        public string GetParameterName(int index)
        {
            return index < this.m_parameterName.Length ? this.m_parameterName[index] : string.Empty;
        }

        public string GetDescription(int index)
        {
            return this.m_description[index];
        }

        public int GetMinValue(int index)
        {
            return this.m_minValue[index];
        }

        public int GetMaxValue(int index)
        {
            return this.m_maxValue[index];
        }

        public int GetFunctionType()
        {
            return this.m_functionType;
        }

        public bool IsParameterOptional(int index) => this.m_optional[index];

        public int GetParameterCount()
        {
            return this.m_parameterType.Length;
        }
    }
}