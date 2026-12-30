using Supercell.Magic.Titan.CSV;
using Supercell.Magic.Titan.Debug;

namespace Supercell.Magic.Logic.Data
{
	public class LogicCalendarEventFunctionData : LogicData
	{
		public const int FUNCTION_TYPE_TROOP_TRAINING_BOOST = 1;
		public const int FUNCTION_TYPE_SPELL_BREWING_BOOST = 2;
		public const int FUNCTION_TYPE_BUILDING_BOOST = 3;
		public const int FUNCTION_TYPE_TROOP_DISCOUNT = 4;
		public const int FUNCTION_TYPE_SPELL_DISCOUNT = 5;
		public const int FUNCTION_TYPE_CLAN_XP_MULTIPLIER = 6;
		public const int FUNCTION_TYPE_OFFER_BUNDLE = 7;
		public const int FUNCTION_TYPE_STAR_BONUS_MULTIPLIER = 8;
		public const int FUNCTION_TYPE_ENABLE_TROOP = 9;
		public const int FUNCTION_TYPE_ENABLE_SPELL = 10;
		public const int FUNCTION_TYPE_ENABLE_TRAP = 11;
		public const int FUNCTION_TYPE_USE_TROOP = 12;
		public const int FUNCTION_TYPE_TARGETING_TOWN_HALL_LEVEL = 13;
		public const int FUNCTION_TYPE_TARGETING_PURCHASED_DIAMONDS = 14;
		public const int FUNCTION_TYPE_ENABLE_BILLING_PACKAGE = 15;
		public const int FUNCTION_TYPE_CHANGE_WORKER_LOOK = 16;
		public const int FUNCTION_TYPE_GIVE_FREE_TROOPS = 17;
		public const int FUNCTION_TYPE_GIVE_FREE_SPELLS = 18;
		public const int FUNCTION_TYPE_GIVE_FREE_HERO_HEALTH = 19;
		public const int FUNCTION_TYPE_BUILDING_SIGN = 20;
		public const int FUNCTION_TYPE_BUILDING_DESTROYED_SPAWN_UNIT = 21;
		public const int FUNCTION_TYPE_USE_SPELL = 22;
		public const int FUNCTION_TYPE_CLAN_WAR_LOOT_MULTIPLIER = 23;
		public const int FUNCTION_TYPE_USE_TROOP_GIVE_BOOSTER = 24;
		public const int FUNCTION_TYPE_USE_SPELL_GIVE_BOOSTER = 25;
		public const int FUNCTION_TYPE_TROOP_TRAINING_TIME = 26;
		public const int FUNCTION_TYPE_SPELL_BREWING_TIME = 27;
		public const int FUNCTION_TYPE_TROOP_TRAINING_TIME_ALL = 28;
		public const int FUNCTION_TYPE_SPELL_BREWING_TIME_ALL = 29;
		public const int FUNCTION_TYPE_HERO_HEAL_TIME = 30;
		public const int FUNCTION_TYPE_BUILDER_BASE_STAR_BONUS_MULTIPLIER = 31;
		public const int FUNCTION_TYPE_BUILDING_COST = 32;
		public const int FUNCTION_TYPE_CLAN_WAR_LOOT_MULTIPLIER_ORE = 33;
		public const int FUNCTION_TYPE_GIVE_FREE_SUPER_LICENCE = 34;
		public const int FUNCTION_TYPE_BUILDING_UPGRADE_TIME_DISCOUNT = 35;
		public const int FUNCTION_TYPE_LAB_RESEARCH_TIME_DISCOUNT = 36;
		public const int FUNCTION_TYPE_BONUS_MULTIPLAYER_TROOPS = 37;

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

		private bool b_targetingSupported;

		private int[] ai_parameterType;
		private string[] as_parameterName;
		private string[] as_description;

		private int[] ai_minValue;
		private int[] ai_maxValue;

		private int i_category;
		private int i_functionType;

		public LogicCalendarEventFunctionData(CSVRow row, LogicDataTable table) : base(row, table)
		{
			// LogicCalendarEventFunctionData.
		}

		public override void CreateReferences()
		{
			base.CreateReferences();

			int size = GetArraySize("ParameterType");

			ai_parameterType = new int[size];
			as_parameterName = new string[size];
			as_description = new string[size];
			ai_minValue = new int[size];
			ai_maxValue = new int[size];

			for (int i = 0; i < size; i++)
			{
				ai_parameterType[i] = GetParameterTypeByName(GetValue("ParameterType", i));
				as_parameterName[i] = GetValue("ParameterName", i);
				as_description[i] = GetValue("Description", i);
				ai_minValue[i] = GetValue("MinValue", i).Length > 0 ? GetIntegerValue("MinValue", i) : int.MinValue;
				ai_maxValue[i] = GetValue("MaxValue", i).Length > 0 ? GetIntegerValue("MaxValue", i) : int.MaxValue;
			}

			i_category = GetCategoryByName(GetValue("Category", 0));
			i_functionType = GetFunctionByName(GetName());

			b_targetingSupported = GetBooleanValue("TargetingSupported", 0);

			for (int i = 0; i < size; i++)
			{
				if (ai_parameterType[i] == null)
				{
					break;
				}

				Debugger.DoAssert(as_parameterName[i] != null, "Parameter index " + i + " name missing!");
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
				case "superlicence":
					return LogicCalendarEventFunctionData.PARAMETER_TYPE_SUPER_LICENCE;
				default:
					return -1;
			}
		}

		public int GetParameterType(int index)
		{
			if (index >= ai_parameterType.Length)
			{
				Debugger.Warning(string.Format("Functions can only takes {0} parameters. index={1}", ai_parameterType.Length, index));
				return -1;
			}

			return ai_parameterType[index];
		}

		public string GetParameterName(int index)
		{
			return index < as_parameterName.Length ? as_parameterName[index] : string.Empty;
		}

		public string GetDescription(int index)
		{
			return as_description[index];
		}

		public int GetMinValue(int index)
		{
			return ai_minValue[index];
		}

		public int GetMaxValue(int index)
		{
			return ai_maxValue[index];
		}

		public int GetFunctionType()
		{
			return i_functionType;
		}

		public int GetParameterCount()
		{
			return ai_parameterType.Length;
		}
	}
}