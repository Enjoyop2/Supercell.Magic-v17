using Supercell.Magic.Logic.Level;
using Supercell.Magic.Logic.Util;
using Supercell.Magic.Titan.CSV;
using Supercell.Magic.Titan.Debug;
using Supercell.Magic.Titan.Math;
using Supercell.Magic.Titan.Util;

namespace Supercell.Magic.Logic.Data
{
	public class LogicBuildingData : LogicGameObjectData
	{
		private LogicBuildingData m_gearUpBuildingData;
		private LogicBuildingClassData m_buildingClass;
		private LogicBuildingClassData m_secondaryTargetingClass;
		private LogicBuildingClassData m_shopBuildingClass;
		private LogicResourceData[] m_buildResourceData;
		private LogicResourceData[] m_altBuildResourceData;
		private LogicResourceData[] m_ammoResourceData;
		private LogicResourceData m_gearUpResourceData;
		private LogicResourceData m_produceResourceData;
		private LogicHeroData m_heroData;
		private LogicArrayList<int>[] m_storedResourceCounts;
		private LogicArrayList<int>[] m_percentageStoredResourceCounts;
		private LogicArrayList<LogicAttackerItemData> m_attackItemData;
		private LogicSpellData m_areaOfEffectSpellData;
		private LogicSpellData m_alternativeAreaOfEffectSpellData;
		private LogicEffectData m_loadAmmoEffect;
		private LogicEffectData m_noAmmoEffect;
		private LogicEffectData m_toggleAttackModeEffect;
		private LogicEffectData m_pickUpEffect;
		private LogicEffectData m_placingEffect;
		private LogicEffectData[] m_appearEffect;
		private LogicEffectData[] m_dieDamageEffect;
		private LogicEffectData[] m_value736;
		private LogicEffectData[] m_value744;
		private string[] m_value208;
		private int[] m_value1144;
		private int[] m_value1288;
		private LogicData[] m_value1224;
		private LogicData[] m_value1240;
		private readonly LogicArrayList<int> m_value1400 = new LogicArrayList<int>();
		private bool m_value308;
		private int m_value288;
		private LogicCharacterData[] m_defenceTroopCharacter;
		private LogicCharacterData[] m_defenceTroopCharacter2;

		private int[] m_buildCost;
		private int[] m_constructionTimes;
		private int[] m_townHallLevel;
		private int[] m_gearUpTime;
		private int[] m_gearUpCost;
		private int[] m_boostCost;
		private int[] m_ammoCost;
		private int[] m_housingSpace;
		private int[] m_housingSpaceAlt;
		private int[] m_housingSpaceSiege;
		private int[] m_resourcePer100Hours;
		private int[] m_resourceMax;
		private int[] m_resourceIconLimit;
		private int[] m_hitpoints;
		private int[] m_regenTime;
		private int[] m_amountCanBeUpgraded;
		private int[] m_unitProduction;
		private int[] m_strengthWeight;
		private int[] m_destructionXP;
		private int[] m_defenceTroopLevel;
		private int[] m_defenceTroopCount;
		private int[] m_dieDamage;

		private int m_width;
		private int m_height;
		private LogicArmySlotType m_armySlotType;
		private int m_producesUnitsOfType;
		private int m_chainAttackDistance;
		private int m_buildingW;
		private int m_buildingH;
		private int m_baseGfx;
		private int m_startingHomeCount;
		private int m_triggerRadius;
		private int m_aimRotateStep;
		private int m_turnSpeed;
		private int m_dieDamageRadius;
		private int m_dieDamageDelay;
		private int m_redMul;
		private int m_greenMul;
		private int m_blueMul;
		private int m_newTargetAttackDelay;
		private int m_gearUpLevelRequirement;
		private int m_upgradeLevelCount;
		private int m_targetingConeAngle;

		private bool m_lootOnDestruction;
		private bool m_bunker;
		private bool m_upgradesUnits;
		private bool m_upgradesPets;
		private bool m_heroTavern;
		private bool m_seasonalDefense;
		private LogicBuildingPartLayoutData m_partsLayout;
		private LogicBuildingPartLayoutData m_unoccupiedPartsLayout;
		private bool m_upgradeTasks;
		private int[] m_upgradeTasksRequired;
		private int[] m_startUpgradeBoosterCost;
		private LogicArrayList<LogicMergeRequirement> m_mergeRequirements;
		private LogicMiniLevelData m_miniLevelData;
		private LogicWeaponData[] m_weaponData;
		private LogicWeaponData[] m_unlockWeaponMode;
		private bool m_freeBoost;
		private bool m_locked;
		private bool m_hidden;
		private bool m_forgesSpells;
		private bool m_blacksmith;
		private bool m_forgesMiniSpells;
		private bool m_isHeroBarrack;
		private bool m_needsAim;
		private bool m_shareHeroCombatData;
		private bool m_isRed;
		private bool m_selfAsAoeCenter;
		private bool m_isClockTower;
		private bool m_isFlamer;
		private bool m_isBarrackVillage2;

		private string m_value392;
		private string m_value424;
		private string m_value440;
		private string m_value456;
		private string m_value472;
		private string m_value488;
		private string[] m_value512;
		private string[] m_exportName;
		private string[] m_alternateExportName;
		private string[] m_exportNameNpc;
		private string[] m_exportNameTriggered;
		private string[] m_exportNameBuildAnim;
		private string[] m_exportNameDamaged;
		private string[] m_exportNameUpgrading;
		private string[] m_alternateUpgradeExportName;
		private int[] m_wallCornerType;
		private bool[] m_value1312;
		private bool[] m_value1328;
		private bool[] m_value1344;
		private string m_exportNameConstruction;
		private string m_exportNameLocked;
		private string m_exportNameBeamStart;
		private string m_exportNameBeamEnd;

		private LogicBuildingClassData m_activatedCombatAddBuildingClassData;
		private LogicSpellData m_spellOnNearbyDamageData;
		private bool m_defenceTroopDynamic;
		private int[] m_defenderCount;
		private int[] m_defenderZ;
		private int[] m_altDefenderZ;
		private int[] m_secondaryTroopCnt;
		private int[] m_secondaryTroopLvl;
		private int[] m_loot;
		private int[] m_reward;
		private LogicCharacterData m_secondaryTroopData;
		private int m_spawnTimer;
		private int m_secondaryTroopAttacker;
		private bool m_dieSpellAttacker;
		private LogicArrayList<LogicSpecialAbilityData>[] m_specialAbilities;
		private LogicArrayList<int>[] m_specialAbilitiesLevel;

		public LogicBuildingData(CSVRow row, LogicDataTable table) : base(row, table)
		{
			// LogicBuildingData.
		}

		public override void CreateReferences()
		{
			base.CreateReferences();

			m_upgradeLevelCount = m_row.GetBiggestArraySize();
			m_buildingClass = LogicDataTables.GetBuildingClassByName(GetValue("BuildingClass", 0), this);

			if (m_buildingClass == null)
			{
				Debugger.Error("Building class is not defined for " + GetName());
			}

			m_secondaryTargetingClass = LogicDataTables.GetBuildingClassByName(GetValue("SecondaryTargetingClass", 0), this);
			m_shopBuildingClass = LogicDataTables.GetBuildingClassByName(GetValue("ShopBuildingClass", 0), this);

			if (m_shopBuildingClass == null)
			{
				m_shopBuildingClass = m_buildingClass;
			}

			// LogicBuildingData::createReferences (0x1009D25F4).
			m_value308 = GetBooleanValue("AnimateTurret", 0);
			m_value288 = GetIntegerValue("HintPriority", 0);
			m_value392 = GetValue("SWF", 0);
			m_value424 = GetValue("ExportNameDamagedSWF", 0);
			if (m_value424.Length == 0)
			{
				m_value424 = "sc/buildings.sc";
			}

			m_value440 = GetValue("GearUpTID", 0);
			m_value456 = GetValue("NormalModeTID", 0);
			m_value472 = GetValue("AlternateModeTID", 0);
			m_value488 = GetValue("LevelRequirementTID", 0);
			m_exportNameConstruction = GetValue("ExportNameConstruction", 0);
			m_exportNameLocked = GetValue("ExportNameLocked", 0);
			m_width = GetIntegerValue("Width", 0);
			m_height = GetIntegerValue("Height", 0);
			m_lootOnDestruction = GetBooleanValue("LootOnDestruction", 0);
			m_bunker = GetBooleanValue("Bunker", 0);
			m_armySlotType = GetValue("ArmySlotType", 0) switch
			{
				"Normal" => LogicArmySlotType.NORMAL,
				"Reinforcement" => LogicArmySlotType.REINFORCEMENT,
				_ => LogicArmySlotType.NONE
			};

			m_partsLayout = LogicDataTables.GetBuildingPartLayoutByName(GetValue("PartsLayout", 0), this);

			if (m_row.GetColumnIndexByName("UnoccupiedPartsLayout") != -1)
			{
				m_unoccupiedPartsLayout = LogicDataTables.GetBuildingPartLayoutByName(GetValue("UnoccupiedPartsLayout", 0), this);
			}

			m_seasonalDefense = GetBooleanValue("SeasonalDefense", 0);
			m_blacksmith = GetBooleanValue("Blacksmith", 0);
			m_heroTavern = GetBooleanValue("HeroTavern", 0);
			m_upgradeTasks = !string.IsNullOrEmpty(GetValue("UpgradeTasks", 0));

			if (m_upgradeTasks)
			{
				m_upgradeTasksRequired = new int[m_upgradeLevelCount];

				for (int i = 0; i < m_upgradeLevelCount; i++)
				{
					m_upgradeTasksRequired[i] = GetIntegerValue("UpgradeTasksRequired", i);
				}
			}

			m_mergeRequirements = new LogicArrayList<LogicMergeRequirement>();
			string upgradesUnitType = GetValue("UpgradesUnitType", 0);

			m_upgradesUnits = upgradesUnitType == "UNIT";
			m_upgradesPets = upgradesUnitType == "PET";
			m_producesUnitsOfType = GetIntegerValue("ProducesUnitsOfType", 0);
			m_freeBoost = GetBooleanValue("FreeBoost", 0);
			m_chainAttackDistance = GetIntegerValue("ChainAttackDistance", 0);
			m_buildingW = GetIntegerValue("BuildingW", 0);
			m_buildingH = GetIntegerValue("BuildingH", 0);

			if (m_buildingW == 0)
			{
				m_buildingW = m_width;
			}

			if (m_buildingH == 0)
			{
				m_buildingH = m_height;
			}

			m_baseGfx = GetIntegerValue("BaseGfx", 0);
			m_loadAmmoEffect = LogicDataTables.GetEffectByName(GetValue("LoadAmmoEffect", 0), this);
			m_noAmmoEffect = LogicDataTables.GetEffectByName(GetValue("NoAmmoEffect", 0), this);
			m_toggleAttackModeEffect = LogicDataTables.GetEffectByName(GetValue("ToggleAttackModeEffect", 0), this);
			m_pickUpEffect = LogicDataTables.GetEffectByName(GetValue("PickUpEffect", 0), this);
			m_placingEffect = LogicDataTables.GetEffectByName(GetValue("PlacingEffect", 0), this);
			m_locked = GetBooleanValue("Locked", 0);
			m_startingHomeCount = GetIntegerValue("StartingHomeCount", 0);
			m_hidden = GetBooleanValue("Hidden", 0);
			m_triggerRadius = (GetIntegerValue("TriggerRadius", 0) << 9) / 100;
			m_forgesSpells = GetBooleanValue("ForgesSpells", 0);
			m_forgesMiniSpells = GetBooleanValue("ForgesMiniSpells", 0);
			m_isHeroBarrack = GetBooleanValue("IsHeroBarrack", 0);
			m_aimRotateStep = GetIntegerValue("AimRotateStep", 0);
			m_turnSpeed = GetIntegerValue("TurnSpeed", 0);

			if (m_turnSpeed == 0)
			{
				m_turnSpeed = 500;
			}

			m_needsAim = GetBooleanValue("NeedsAim", 0);
			m_exportNameBeamStart = GetValue("ExportNameBeamStart", 0);
			m_exportNameBeamEnd = GetValue("ExportNameBeamEnd", 0);
			m_shareHeroCombatData = GetBooleanValue("ShareHeroCombatData", 0);
			m_dieDamageRadius = (GetIntegerValue("DieDamageRadius", 0) << 9) / 100;
			m_dieDamageDelay = GetIntegerValue("DieDamageDelay", 0);

			if (m_dieDamageDelay > 4000)
			{
				Debugger.Warning("m_dieDamageDelay too big");
				m_dieDamageDelay = 4000;
			}

			m_isRed = GetBooleanValue("IsRed", 0);
			m_redMul = GetIntegerValue("RedMul", 0);
			m_greenMul = GetIntegerValue("GreenMul", 0);
			m_blueMul = GetIntegerValue("BlueMul", 0);

			m_selfAsAoeCenter = GetBooleanValue("SelfAsAoeCenter", 0);
			m_newTargetAttackDelay = GetIntegerValue("NewTargetAttackDelay", 0);
			m_gearUpLevelRequirement = GetIntegerValue("GearUpLevelRequirement", 0);
			m_bunker = GetBooleanValue("Bunker", 0);

			int longestArraySize = m_row.GetBiggestArraySize();

			m_buildResourceData = new LogicResourceData[longestArraySize];
			m_altBuildResourceData = new LogicResourceData[longestArraySize];
			m_storedResourceCounts = new LogicArrayList<int>[longestArraySize];
			m_percentageStoredResourceCounts = new LogicArrayList<int>[longestArraySize];
			m_ammoResourceData = new LogicResourceData[longestArraySize];
			m_attackItemData = new LogicArrayList<LogicAttackerItemData>(longestArraySize);
			m_defenceTroopCharacter = new LogicCharacterData[longestArraySize];
			m_weaponData = new LogicWeaponData[longestArraySize];
			m_unlockWeaponMode = new LogicWeaponData[longestArraySize];
			m_defenceTroopCharacter2 = new LogicCharacterData[longestArraySize];

			m_buildCost = new int[longestArraySize];
			m_ammoCost = new int[longestArraySize];
			m_townHallLevel = new int[longestArraySize];
			m_startUpgradeBoosterCost = new int[longestArraySize];
			m_constructionTimes = new int[longestArraySize];
			m_gearUpTime = new int[longestArraySize];
			m_gearUpCost = new int[longestArraySize];
			m_boostCost = new int[longestArraySize];
			m_housingSpace = new int[longestArraySize];
			m_housingSpaceAlt = new int[longestArraySize];
			m_housingSpaceSiege = new int[longestArraySize];
			m_resourcePer100Hours = new int[longestArraySize];
			m_resourceMax = new int[longestArraySize];
			m_resourceIconLimit = new int[longestArraySize];
			m_hitpoints = new int[longestArraySize];
			m_regenTime = new int[longestArraySize];
			m_amountCanBeUpgraded = new int[longestArraySize];
			m_unitProduction = new int[longestArraySize];
			m_strengthWeight = new int[longestArraySize];
			m_destructionXP = new int[longestArraySize];
			m_defenceTroopCount = new int[longestArraySize];
			m_defenceTroopLevel = new int[longestArraySize];
			m_dieDamage = new int[longestArraySize];
			m_dieDamageEffect = new LogicEffectData[longestArraySize];
			m_value736 = new LogicEffectData[longestArraySize];
			m_value744 = new LogicEffectData[longestArraySize];
			m_appearEffect = new LogicEffectData[longestArraySize];
			m_value208 = new string[longestArraySize];
			m_value1144 = new int[longestArraySize];
			m_value1288 = GetName() == "Recovery Building" ? new int[longestArraySize] : null;
			m_value1224 = new LogicData[longestArraySize];
			m_value1240 = new LogicData[longestArraySize];
			m_value512 = new string[longestArraySize];
			m_exportName = new string[longestArraySize];
			m_alternateExportName = new string[longestArraySize];
			m_exportNameNpc = new string[longestArraySize];
			m_exportNameTriggered = new string[longestArraySize];
			m_exportNameBuildAnim = new string[longestArraySize];
			m_exportNameDamaged = new string[longestArraySize];
			m_exportNameUpgrading = new string[longestArraySize];
			m_alternateUpgradeExportName = new string[longestArraySize];
			m_wallCornerType = new int[longestArraySize];
			m_value1312 = new bool[longestArraySize];
			m_value1328 = new bool[longestArraySize];
			m_value1344 = new bool[longestArraySize];
			m_defenderCount = new int[m_upgradeLevelCount];
			m_defenderZ = new int[m_upgradeLevelCount];
			m_altDefenderZ = new int[m_upgradeLevelCount];
			m_secondaryTroopCnt = new int[m_upgradeLevelCount];
			m_secondaryTroopLvl = new int[m_upgradeLevelCount];
			m_loot = new int[m_upgradeLevelCount];
			m_reward = new int[m_upgradeLevelCount];

			int scenarioCount = GetArraySize("PreviewScenario");
			int altScenarioCount = GetArraySize("AltPreviewScenario");
			LogicData scenario = null;
			LogicData altScenario = null;

			for (int i = 0; i < longestArraySize; i++)
			{
				LogicAttackerItemData itemData = new LogicAttackerItemData();
				itemData.CreateReferences(m_row, this, i);
				m_attackItemData.Add(itemData);

				string mergeRequirement = GetValue("MergeRequirement", i);

				if (!string.IsNullOrEmpty(mergeRequirement))
				{
					m_mergeRequirements.Add(new LogicMergeRequirement(i, mergeRequirement, this));
				}

				m_dieDamage[i] = GetClampedIntegerValue("DieDamage", i);
				m_dieDamageEffect[i] = LogicDataTables.GetEffectByName(GetClampedValue("DieDamageEffect", i), this);
				m_value736[i] = LogicDataTables.GetEffectByName(GetClampedValue("DestroyEffect", i), this);
				m_value744[i] = LogicDataTables.GetEffectByName(GetClampedValue("DestroyDamageEffect", i), this);
				m_appearEffect[i] = LogicDataTables.GetEffectByName(GetClampedValue("AppearEffect", i), this);

				// DefenderCharacter names an animation table, independent of the defending troop.
				m_value208[i] = GetClampedValue("DefenderCharacter", i);
				m_value1144[i] = GetClampedIntegerValue("AnimationActionFrame", i);

				if (m_value1288 != null)
				{
					m_value1288[i] = GetClampedIntegerValue("HealthRecoveryPercent", i);
				}

				m_value512[i] = GetClampedValue("ExportNameBase", i);
				m_exportName[i] = GetClampedValue("ExportName", i);
				m_exportNameTriggered[i] = GetClampedValue("ExportNameTriggered", i);
				m_exportNameBuildAnim[i] = GetClampedValue("ExportNameBuildAnim", i);
				m_exportNameDamaged[i] = GetClampedValue("ExportNameDamaged", i);

				string alternate = GetClampedValue("AlternateExportName", i);
				string npc = GetClampedValue("ExportNameNpc", i);
				string upgrading = GetClampedValue("ExportNameUpgradeAnim", i);
				string alternateUpgrade = upgrading.Length > 0 ? GetClampedValue("AlternateUpgradeExportName", i) : string.Empty;
				m_alternateExportName[i] = alternate.Length > 0 ? alternate : m_exportName[i];
				m_exportNameNpc[i] = npc.Length > 0 ? npc : m_exportName[i];
				m_exportNameUpgrading[i] = upgrading.Length > 0 ? upgrading : m_exportName[i];
				m_alternateUpgradeExportName[i] = alternateUpgrade.Length > 0 ? alternateUpgrade : m_exportNameUpgrading[i];

				string wallCorner = GetClampedValue("WallCornerPieces", i);

				if (string.Equals(wallCorner, "Looping", System.StringComparison.OrdinalIgnoreCase))
				{
					m_wallCornerType[i] = 1;
				}
				else if (string.Equals(wallCorner, "Synced", System.StringComparison.OrdinalIgnoreCase))
				{
					m_wallCornerType[i] = 2;
				}
				else if (wallCorner.Length > 0 && !string.Equals(wallCorner, "None", System.StringComparison.OrdinalIgnoreCase))
				{
					Debugger.Error("Unknown wall corner type " + wallCorner);
				}

				m_value1312[i] = GetBooleanValue("UseCustomCornerPiecesInEnds", i);
				m_value1328[i] = GetBooleanValue("UseCustomCornerPiecesInTurns", i);
				m_value1344[i] = GetBooleanValue("UseCustomCornerPiecesInTJunctions", i);

				string preview = i < scenarioCount ? GetValue("PreviewScenario", i) : string.Empty;
				string altPreview = i < altScenarioCount ? GetValue("AltPreviewScenario", i) : string.Empty;
				if (preview.Length > 0)
				{
					scenario = LogicDataTables.GetPreviewScenarioByName(preview, this);
				}
				if (altPreview.Length > 0)
				{
					altScenario = LogicDataTables.GetPreviewScenarioByName(altPreview, this);
				}

				m_value1224[i] = scenario;
				m_value1240[i] = altScenario;

				m_buildCost[i] = GetClampedIntegerValue("BuildCost", i);
				m_housingSpace[i] = GetClampedIntegerValue("HousingSpace", i);
				m_housingSpaceAlt[i] = GetClampedIntegerValue("HousingSpaceAlt", i);
				m_housingSpaceSiege[i] = GetClampedIntegerValue("HousingSpaceSiege", i);
				m_unitProduction[i] = GetClampedIntegerValue("UnitProduction", i);
				m_gearUpCost[i] = GetClampedIntegerValue("GearUpCost", i);
				m_boostCost[i] = GetClampedIntegerValue("BoostCost", i);
				m_resourcePer100Hours[i] = GetClampedIntegerValue("ResourcePer100Hours", i);
				m_resourceMax[i] = GetClampedIntegerValue("ResourceMax", i);
				m_resourceIconLimit[i] = GetClampedIntegerValue("ResourceIconLimit", i);
				m_hitpoints[i] = GetClampedIntegerValue("Hitpoints", i);
				m_regenTime[i] = GetClampedIntegerValue("RegenTime", i);
				m_amountCanBeUpgraded[i] = GetClampedIntegerValue("AmountCanBeUpgraded", i);
				m_buildResourceData[i] = LogicDataTables.GetResourceByName(GetClampedValue("BuildResource", i), this);
				m_altBuildResourceData[i] = LogicDataTables.GetResourceByName(GetClampedValue("AltBuildResource", i), this);
				m_startUpgradeBoosterCost[i] = LogicMath.Max(GetClampedIntegerValue("StartUpgradeBoosterCost", i), 1);
				m_townHallLevel[i] = LogicMath.Max(GetClampedIntegerValue("TownHallLevel", i) - 1, 0);
				m_storedResourceCounts[i] = new LogicArrayList<int>();
				m_percentageStoredResourceCounts[i] = new LogicArrayList<int>();

				LogicDataTable table = LogicDataTables.GetTable(LogicDataType.RESOURCE);

				for (int j = 0; j < table.GetItemCount(); j++)
				{
					m_storedResourceCounts[i].Add(GetClampedIntegerValue("MaxStored" + table.GetItemAt(j).GetName(), i));
					m_percentageStoredResourceCounts[i].Add(GetClampedIntegerValue("PercentageStored" + table.GetItemAt(j).GetName(), i));
				}

				m_weaponData[i] = LogicDataTables.GetWeaponByName(GetClampedValue("Weapon", i), this);
				m_unlockWeaponMode[i] = LogicDataTables.GetWeaponByName(GetClampedValue("UnlockWeaponMode", i), this);
				m_gearUpTime[i] = 60 * GetClampedIntegerValue("GearUpTime", i);
				m_constructionTimes[i] = 86400 * GetClampedIntegerValue("BuildTimeD", i) +
											  3600 * GetClampedIntegerValue("BuildTimeH", i) +
											  60 * GetClampedIntegerValue("BuildTimeM", i) +
											  GetIntegerValue("BuildTimeS", i);
				m_destructionXP[i] = GetClampedIntegerValue("DestructionXP", i);
				m_ammoResourceData[i] = LogicDataTables.GetResourceByName(GetClampedValue("AmmoResource", i), this);
				m_ammoCost[i] = GetClampedIntegerValue("AmmoCost", i);
				m_strengthWeight[i] = GetClampedIntegerValue("StrengthWeight", i);

				string defenceTroopCharacter = GetClampedValue("DefenceTroopCharacter", i);

				if (defenceTroopCharacter.Length > 0)
				{
					m_defenceTroopCharacter[i] = LogicDataTables.GetCharacterByName(defenceTroopCharacter, this);
				}

				string defenceTroopCharacter2 = GetClampedValue("DefenceTroopCharacter2", i);

				if (defenceTroopCharacter2.Length > 0)
				{
					m_defenceTroopCharacter2[i] = LogicDataTables.GetCharacterByName(defenceTroopCharacter2, this);
				}

				m_defenceTroopCount[i] = GetIntegerValue("DefenceTroopCount", i);
				m_defenceTroopLevel[i] = GetIntegerValue("DefenceTroopLevel", i);

				if (i > 0 && m_housingSpace[i] < m_housingSpace[i - 1])
					Debugger.Error("Building " + GetName() + " unit storage space decreases by upgrade level!");
				if (m_gearUpCost[i] > 0 && m_gearUpTime[i] <= 0 || m_gearUpCost[i] <= 0 && m_gearUpTime[i] > 0)
					Debugger.Error("invalid gear up settings. gear up time and cost must be set for levels where available");

				m_defenderCount[i] = GetClampedIntegerValue("DefenderCount", i);
				m_defenderZ[i] = (GetClampedIntegerValue("DefenderZ", i) << 9) / 100;
				m_altDefenderZ[i] = (GetClampedIntegerValue("AltDefenderZ", i) << 9) / 100;
				m_secondaryTroopCnt[i] = GetClampedIntegerValue("SecondaryTroopCnt", i);
				m_secondaryTroopLvl[i] = GetClampedIntegerValue("SecondaryTroopLvl", i);
				m_loot[i] = GetClampedIntegerValue("Loot", i);
				m_reward[i] = GetClampedIntegerValue("Reward", i);
			}

			m_areaOfEffectSpellData = LogicDataTables.GetSpellByName(GetValue("AOESpell", 0), this);
			m_alternativeAreaOfEffectSpellData = LogicDataTables.GetSpellByName(GetValue("AOESpellAlternate", 0), this);
			m_produceResourceData = LogicDataTables.GetResourceByName(GetValue("ProducesResource", 0), this);
			m_miniLevelData = LogicDataTables.GetMiniLevelDataByName(GetValue("MiniLevels", 0), this);
			m_gearUpResourceData = LogicDataTables.GetResourceByName(GetValue("GearUpResource", 0), this);

			string heroType = GetValue("HeroType", 0);

			if (!string.IsNullOrEmpty(heroType))
			{
				m_heroData = LogicDataTables.GetHeroByName(heroType, this);
			}

			string gearUpBuilding = GetValue("GearUpBuilding", 0);

			if (gearUpBuilding.Length > 0)
			{
				m_gearUpBuildingData = LogicDataTables.GetBuildingByName(gearUpBuilding, this);
			}

			m_isClockTower = GetName().Equals("Clock Tower");
			m_isFlamer = GetName().Equals("Flamer");
			m_isBarrackVillage2 = GetName().Equals("Barrack2");

			m_activatedCombatAddBuildingClassData = LogicDataTables.GetBuildingClassByName(GetValue("ActivatedCombatAddBuildingClass", 0), this);
			m_spellOnNearbyDamageData = LogicDataTables.GetSpellByName(GetValue("SpellOnNearbyDamage", 0), this);
			m_defenceTroopDynamic = GetBooleanValue("DefenceTroopDynamic", 0);
			m_secondaryTroopData = LogicDataTables.GetCharacterByName(GetValue("SecondaryTroop", 0), this);
			m_spawnTimer = GetIntegerValue("SpawnTimer", 0);
			m_secondaryTroopAttacker = GetIntegerValue("SecondaryTroopAttacker", 0);
			m_dieSpellAttacker = GetBooleanValue("DieSpellAttacker", 0);
			m_specialAbilities = new LogicArrayList<LogicSpecialAbilityData>[m_upgradeLevelCount];
			m_specialAbilitiesLevel = new LogicArrayList<int>[m_upgradeLevelCount];

			for (int i = 0; i < m_upgradeLevelCount; i++)
			{
				string specialAbilities = GetClampedValue("SpecialAbilities", i);

				if (specialAbilities.Length > 0)
				{
					m_specialAbilities[i] = new LogicArrayList<LogicSpecialAbilityData>();
					m_specialAbilitiesLevel[i] = new LogicArrayList<int>();

					foreach (string specialAbility in specialAbilities.Split(';'))
					{
						m_specialAbilities[i].Add(LogicDataTables.GetSpecialAbilityByName(specialAbility, this));
					}

					foreach (string specialAbilityLevel in GetClampedValue("SpecialAbilitiesLevel", i).Split(';'))
					{
						m_specialAbilitiesLevel[i].Add(specialAbilityLevel.Length > 0 ? int.Parse(specialAbilityLevel) : 0);
					}
				}
			}

			ParseStatBars();
			ParseStatBars(GetValue("AltModeStatBars", 0), m_value1400);
		}

		public LogicBuildingClassData GetBuildingClass()
		{
			return m_buildingClass;
		}

		public LogicAttackerItemData GetAttackerItemData(int idx)
		{
			return m_attackItemData[idx];
		}

		public int GetUpgradeLevelCount()
		{
			return m_upgradeLevelCount;
		}

		public int GetConstructionTime(int upgLevel, LogicLevel level, int ignoreBuildingCnt)
		{
			int time = m_constructionTimes[upgLevel];

			if (m_armySlotType != LogicArmySlotType.NONE)
			{
				int campCount = level.GetGameObjectManagerAt(1).GetGameObjectCountByData(this);
				LogicGlobals globals = LogicDataTables.GetGlobals();

				time = m_armySlotType == LogicArmySlotType.NORMAL
					? globals.GetVillage2HousingBuildingTime(campCount - ignoreBuildingCnt)
					: globals.GetReinforcementCampBuildingTime(campCount - ignoreBuildingCnt);
			}

			return LogicGamePlayUtil.CalcBuildingTimeWithDiscounts(time, level, this, upgLevel);
		}

		public bool IsTownHall()
		{
			return m_buildingClass.IsTownHall();
		}

		public bool IsTownHallVillage2()
		{
			return m_buildingClass.IsTownHall2() && GetStage() == 0;
		}

		/// <summary>The main building of a later Builder Base stage.</summary>
		public bool IsOutpost()
		{
			return m_buildingClass.IsTownHall2() && GetStage() > 0;
		}

		/// <summary>Defenses share one limit per Builder Base stage. Walls have their own.</summary>
		public bool IsDefenseForBuildingLimits()
		{
			return m_shopBuildingClass.IsShopCategoryDefense() && !m_shopBuildingClass.IsWall();
		}

		public bool IsWorkerBuilding()
		{
			return m_buildingClass.IsWorker();
		}

		public bool IsWall()
		{
			return m_buildingClass.IsWall();
		}

		public bool IsDefenseShopClass()
		{
			return m_buildingClass.IsShopCategoryDefense();
		}

		public bool IsAllianceCastle()
		{
			return m_bunker;
		}

		public bool IsLaboratory()
		{
			return m_upgradesUnits;
		}

		public LogicArrayList<LogicMergeRequirement> GetMergeRequirements()
		{
			return m_mergeRequirements;
		}

		/// <summary>The buildings needed to reach this level, or null when it is an ordinary upgrade.</summary>
		public LogicMergeRequirement GetMergeRequirements(int upgradeLevel)
		{
			for (int i = 0; i < m_mergeRequirements.Size(); i++)
			{
				if (m_mergeRequirements[i].UpgradeLevel == upgradeLevel)
				{
					return m_mergeRequirements[i];
				}
			}

			return null;
		}

		public LogicBoosterData GetStartUpgradeBooster()
		{
			return IsWall() ? LogicDataTables.GetUpgradeWallBoosterData() : LogicGamePlayUtil.GetUpgradeBoosterData(this);
		}

		public int GetStartUpgradeBoosterCost(int index)
		{
			return m_startUpgradeBoosterCost[index];
		}

		/// <summary>Levels up by completing tasks instead of an ordinary upgrade.</summary>
		public bool HasUpgradeTasks()
		{
			return m_upgradeTasks;
		}

		public int GetRequiredTasksForLevel(int upgLevel)
		{
			return m_upgradeTasks && upgLevel >= 0 && upgLevel < m_upgradeLevelCount ? m_upgradeTasksRequired[upgLevel] : 0;
		}

		public LogicMiniLevelData GetMiniLevelData()
		{
			return m_miniLevelData;
		}

		// The access to offset 1288 is inlined in LogicGameObjectManager::setNextStageAttack (0x100B0DBDC).
		public int GetHealthRecoveryPercent(int upgLevel)
		{
			return m_value1288 != null && upgLevel >= 0 ? m_value1288[LogicMath.Min(upgLevel, m_upgradeLevelCount - 1)] : 0;
		}

		public string GetExportName(int upgLevel, bool npc, bool alternate)
		{
			return (alternate ? m_alternateExportName : npc ? m_exportNameNpc : m_exportName)[upgLevel];
		}

		public string GetExportNameUpgrading(int upgLevel, bool alternate)
		{
			return (alternate ? m_alternateUpgradeExportName : m_exportNameUpgrading)[upgLevel];
		}

		public string GetExportNameBuildAnim(int upgLevel)
		{
			return m_exportNameBuildAnim[upgLevel].Length > 0 ? m_exportNameBuildAnim[upgLevel] : m_exportNameBuildAnim[0];
		}

		public string GetExportNameTriggered(int upgLevel)
		{
			return m_exportNameTriggered[upgLevel];
		}

		public string GetExportNameDamaged(int upgLevel)
		{
			return m_exportNameDamaged[upgLevel];
		}

		public bool HasWallCornerPieces(int upgLevel)
		{
			return GetWallCornerType(upgLevel) != 0;
		}

		public int GetWallCornerType(int upgLevel)
		{
			return upgLevel >= 0 && upgLevel < m_wallCornerType.Length ? m_wallCornerType[upgLevel] : 0;
		}

		public LogicWeaponData GetWeaponData(int upgLevel)
		{
			return m_weaponData[upgLevel];
		}

		/// <summary>The weapon that the player has not changed yet, or null when this building has no choice of weapons.</summary>
		public LogicWeaponData GetDefaultWeaponMode()
		{
			return m_unlockWeaponMode[0];
		}

		/// <summary>The weapon that this building level brings to the choice.</summary>
		public LogicWeaponData GetUnlockedWeaponMode(int upgLevel)
		{
			return m_unlockWeaponMode[upgLevel];
		}

		public LogicBuildingPartLayoutData GetPartsLayout()
		{
			return m_partsLayout;
		}

		/// <summary>The parts of the house of a member while nobody lives in it.</summary>
		public LogicBuildingPartLayoutData GetUnoccupiedPartsLayout()
		{
			return m_unoccupiedPartsLayout;
		}

		public bool IsSeasonalDefense()
		{
			return m_seasonalDefense;
		}

		public bool IsBlacksmith()
		{
			return m_blacksmith;
		}

		public bool IsHeroTavern()
		{
			return m_heroTavern;
		}

		public bool IsPetShop()
		{
			return m_upgradesPets;
		}

		/// <summary>0 no builder, 1 builder's hut, 2 the master builder of the Builder Hall, 3 the outpost of the second stage, 4 the hut of the sixth builder.</summary>
		public int GetWorkerType()
		{
			if (m_buildingClass.IsWorker())
			{
				return GetGlobalID() == 1000064 ? 4 : 1;
			}

			if (m_buildingClass.IsTownHall2())
			{
				return GetStage() == 0 ? 2 : GetStage() > 0 ? 3 : 0;
			}

			return 0;
		}

		public bool IsLocked()
		{
			return m_locked;
		}

		public bool IsClockTower()
		{
			return m_isClockTower;
		}

		public bool IsFlamer()
		{
			return m_isFlamer;
		}

		public bool IsBarrackVillage2()
		{
			return m_isBarrackVillage2;
		}

		public int GetUnitStorageCapacity(int level)
		{
			return m_housingSpace[level];
		}

		public bool HasCombatStorageCapacity(int level)
		{
			return m_housingSpace[level] > 0 || m_housingSpaceAlt[level] > 0 || m_housingSpaceSiege[level] > 0;
		}

		/// <summary>Housing for one combat item type: 0 troops, 1 spells, 3 siege machines.</summary>
		public int GetCombatStorageCapacity(int level, int combatItemType)
		{
			switch (combatItemType)
			{
				case 1:
					return m_housingSpaceAlt[level];
				case 3:
					return m_housingSpaceSiege[level];
				default:
					return m_housingSpace[level];
			}
		}

		public int GetAltUnitStorageCapacity(int level)
		{
			return m_housingSpaceAlt[level];
		}

		public LogicResourceData GetGearUpResource()
		{
			return m_gearUpResourceData;
		}

		public LogicResourceData GetBuildResource(int idx)
		{
			return m_buildResourceData[idx];
		}

		public LogicResourceData GetAltBuildResource(int idx)
		{
			return m_altBuildResourceData[idx];
		}

		public LogicResourceData GetProduceResource()
		{
			return m_produceResourceData;
		}

		public LogicHeroData GetHeroData()
		{
			return m_heroData;
		}

		public LogicBuildingData GetGearUpBuildingData()
		{
			return m_gearUpBuildingData;
		}

		public LogicSpellData GetAreaOfEffectSpell()
		{
			return m_areaOfEffectSpellData;
		}

		public LogicSpellData GetAltAreaOfEffectSpell()
		{
			return m_alternativeAreaOfEffectSpellData;
		}

		public int GetBuildCost(int index, LogicLevel level)
		{
			// v17.360.13 LogicBuildingData::getBuildCost (0x1009D8164)
			if (index >= GetUpgradeLevelCount())
			{
				return 0;
			}

			if (IsCapitalObject())
			{
				LogicCapitalDistrictData districtData = level?.GetValue1296();
				return districtData != null && m_buildingClass.IsWall() ? m_buildCost[index] * districtData.GetWallCostMultiplier() : m_buildCost[index];
			}

			if (m_armySlotType == LogicArmySlotType.NONE)
			{
				if (this == LogicDataTables.GetWorkerData() && index == 0)
				{
					return LogicDataTables.GetGlobals().GetWorkerCost(level);
				}

				return LogicGamePlayUtil.CalcBuildingCostWithDiscounts(m_buildCost[index], level, this, index);
			}

			int campCount = level.GetGameObjectManagerAt(1).GetGameObjectCountByData(this);
			LogicGlobals globals = LogicDataTables.GetGlobals();

			return LogicGamePlayUtil.CalcBuildingCostWithDiscounts(
				m_armySlotType == LogicArmySlotType.NORMAL ? globals.GetVillage2HousingCost(campCount) : globals.GetReinforcementCampCost(campCount), level, this, index);
		}

		public int GetRequiredTownHallLevel(int index)
		{
			if (index < 0)
			{
				return 0;
			}

			if (index != 0 || LogicDataTables.GetTownHallLevelCount() < 1)
			{
				return m_townHallLevel[index];
			}

			for (int i = 0; i < LogicDataTables.GetTownHallLevelCount(); i++)
			{
				LogicTownhallLevelData townHallLevel = LogicDataTables.GetTownHallLevel(i);

				if (townHallLevel.GetUnlockedBuildingCount(this) > 0)
				{
					return i;
				}
			}

			return m_townHallLevel[index];
		}

		public int GetWidth()
		{
			return m_width;
		}

		public int GetHeight()
		{
			return m_height;
		}

		public override int GetImmunityType()
		{
			if (m_buildingClass.IsWall())
			{
				return 16;
			}

			if (m_bunker || m_buildingClass.IsTownHall() || m_buildingClass.IsTownHall2() && GetStage() >= 0)
			{
				return 4;
			}

			return StoresResources() ? 8 : 32;
		}

		public bool StoresResources()
		{
			LogicArrayList<int> storeCount = m_storedResourceCounts[0];

			for (int i = 0; i < storeCount.Size(); i++)
			{
				if (storeCount[i] > 0)
				{
					return true;
				}
			}

			return false;
		}

		public int GetMaxStoredGold(int upgLevel)
		{
			return m_storedResourceCounts[upgLevel][LogicDataTables.GetGoldData().GetInstanceID()];
		}

		public int GetMaxStoredElixir(int upgLevel)
		{
			return m_storedResourceCounts[upgLevel][LogicDataTables.GetElixirData().GetInstanceID()];
		}

		public int GetMaxStoredDarkElixir(int upgLevel)
		{
			return m_storedResourceCounts[upgLevel][LogicDataTables.GetDarkElixirData().GetInstanceID()];
		}

		public int GetMaxUpgradeLevelForTownHallLevel(int townHallLevel)
		{
			int count = m_upgradeLevelCount;

			while (count > 0)
			{
				if (GetRequiredTownHallLevel(--count) <= townHallLevel)
				{
					return count;
				}
			}

			return -1;
		}

		public int GetMinUpgradeLevelForGearUp()
		{
			int count = m_upgradeLevelCount;

			for (int i = 0; i < count; i++)
			{
				if (m_gearUpCost[i] > 0)
				{
					return i;
				}
			}

			return -1;
		}

		public LogicArrayList<int> GetMaxStoredResourceCounts(int idx)
		{
			return m_storedResourceCounts[idx];
		}

		public LogicArrayList<int> GetMaxPercentageStoredResourceCounts(int idx)
		{
			return m_percentageStoredResourceCounts[idx];
		}

		public int GetResourcePer100Hours(int index)
		{
			return m_resourcePer100Hours[index];
		}

		public int GetResourceMax(int index)
		{
			return m_resourceMax[index];
		}

		public int GetResourceIconLimit(int index)
		{
			return m_resourceIconLimit[index];
		}

		public int GetBoostCost(int index)
		{
			return m_boostCost[index];
		}

		public int GetHitpoints(int index)
		{
			return m_hitpoints[index];
		}

		public int GetRegenerationTime(int index)
		{
			return m_regenTime[index];
		}

		public int GetAmmoCost(int index, int count)
		{
			if (count < 1)
			{
				return 0;
			}

			return LogicMath.Max(m_ammoCost[index] * count / m_attackItemData[index].GetAmmoCount(), 1);
		}

		public LogicResourceData GetAmmoResourceData(int idx)
		{
			return m_ammoResourceData[idx];
		}

		public int GetAmountCanBeUpgraded(int index)
		{
			return m_amountCanBeUpgraded[index];
		}

		public int GetGearUpCost(int index, LogicLevel level)
		{
			return LogicGamePlayUtil.CalcBuildingCostWithDiscounts(m_gearUpCost[index], level, null, 0);
		}

		public int GetGearUpTime(int index, LogicLevel level)
		{
			return LogicGamePlayUtil.CalcBuildingTimeWithDiscounts(m_gearUpTime[index], level, null, 0);
		}

		public string GetExportNameNpc()
		{
			return m_exportNameNpc[0];
		}

		public string GetExportNameConstruction()
		{
			return m_exportNameConstruction;
		}

		public string GetExportNameLocked()
		{
			return m_exportNameLocked;
		}

		public bool IsLootOnDestruction()
		{
			return m_lootOnDestruction;
		}

		public LogicArmySlotType GetArmySlotType()
		{
			return m_armySlotType;
		}

		public bool IsFreeBoost()
		{
			return m_freeBoost;
		}

		public int GetChainAttackDistance()
		{
			return m_chainAttackDistance;
		}

		public int GetBuildingW()
		{
			return m_buildingW;
		}

		public int GetBuildingH()
		{
			return m_buildingH;
		}

		public int GetBaseGfx()
		{
			return m_baseGfx;
		}

		public LogicEffectData GetLoadAmmoEffect()
		{
			return m_loadAmmoEffect;
		}

		public LogicEffectData GetNoAmmoEffect()
		{
			return m_noAmmoEffect;
		}

		public LogicEffectData GetToggleAttackModeEffect()
		{
			return m_toggleAttackModeEffect;
		}

		public LogicEffectData GetPickUpEffect()
		{
			return m_pickUpEffect;
		}

		public LogicEffectData GetPlacingEffect()
		{
			return m_placingEffect;
		}

		public int GetStartingHomeCount()
		{
			return m_startingHomeCount;
		}

		public bool IsHidden()
		{
			return m_hidden;
		}

		public int GetTriggerRadius()
		{
			return m_triggerRadius;
		}

		public LogicEffectData GetAppearEffect()
		{
			return m_appearEffect[0];
		}

		public bool IsForgesSpells()
		{
			return m_forgesSpells;
		}

		public bool IsForgesMiniSpells()
		{
			return m_forgesMiniSpells;
		}

		public int GetAimRotateStep()
		{
			return m_aimRotateStep;
		}

		public int GetTurnSpeed()
		{
			return m_turnSpeed;
		}

		public bool IsNeedsAim()
		{
			return m_needsAim;
		}

		public string GetExportNameBeamStart()
		{
			return m_exportNameBeamStart;
		}

		public string GetExportNameBeamEnd()
		{
			return m_exportNameBeamEnd;
		}

		public bool GetShareHeroCombatData()
		{
			return m_shareHeroCombatData;
		}

		public int GetDieDamageRadius()
		{
			return m_dieDamageRadius;
		}

		public LogicEffectData GetDieDamageEffect(int upgLevel = 0)
		{
			return m_dieDamageEffect[upgLevel];
		}

		public int GetDieDamage(int upgLevel)
		{
			return LogicGamePlayUtil.DPSToSingleHit(m_dieDamage[upgLevel], 1000);
		}

		public int GetDieDamageDelay()
		{
			return m_dieDamageDelay;
		}

		public int GetRedMul()
		{
			return m_redMul;
		}

		public int GetGreenMul()
		{
			return m_greenMul;
		}

		public int GetBlueMul()
		{
			return m_blueMul;
		}

		public LogicCharacterData GetDefenceTroopCharacter(int upgLevel)
		{
			return m_defenceTroopCharacter[upgLevel];
		}

		public LogicCharacterData GetDefenceTroopCharacter2(int upgLevel)
		{
			return m_defenceTroopCharacter2[upgLevel];
		}

		public int GetDefenceTroopCount(int upgLevel)
		{
			return m_defenceTroopCount[upgLevel];
		}

		public int GetDefenceTroopLevel(int upgLevel)
		{
			return m_defenceTroopLevel[upgLevel];
		}

		public bool IsSelfAsAoeCenter()
		{
			return m_selfAsAoeCenter;
		}

		public int GetNewTargetAttackDelay()
		{
			return m_newTargetAttackDelay;
		}

		public int GetGearUpLevelRequirement()
		{
			return m_gearUpLevelRequirement;
		}

		public int GetProducesUnitsOfType()
		{
			return m_producesUnitsOfType;
		}

		/// <summary>The combat item type that the building trains, or -1.</summary>
		public int GetUnitProductionType()
		{
			// v17.360.13 LogicBuildingData +140
			switch (m_producesUnitsOfType)
			{
				case 1:
				case 2:
					return m_forgesSpells ? LogicCombatItemData.COMBAT_ITEM_TYPE_SPELL : LogicCombatItemData.COMBAT_ITEM_TYPE_CHARACTER;
				case 3:
					return LogicCombatItemData.COMBAT_ITEM_TYPE_SIEGE_MACHINE;
				default:
					return -1;
			}
		}

		public bool IsHeroBarrack()
		{
			return m_isHeroBarrack;
		}

		public bool IsRed()
		{
			return m_isRed;
		}

		public int GetUnitProduction(int index)
		{
			return m_unitProduction[index];
		}

		public int GetStrengthWeight(int index)
		{
			return m_strengthWeight[index];
		}

		public int GetDestructionXP(int index)
		{
			return m_destructionXP[index];
		}

		public LogicBuildingClassData GetSecondaryTargetingClass()
		{
			return m_secondaryTargetingClass;
		}

		public LogicBuildingClassData GetShopBuildingClass()
		{
			return m_shopBuildingClass;
		}

		public LogicBuildingClassData GetActivatedCombatAddBuildingClass()
		{
			return m_activatedCombatAddBuildingClassData;
		}

		public LogicSpellData GetSpellOnNearbyDamage()
		{
			return m_spellOnNearbyDamageData;
		}

		public bool GetDefenceTroopDynamic()
		{
			return m_defenceTroopDynamic;
		}

		public int GetDefenderCount(int upgLevel)
		{
			return m_defenderCount[upgLevel];
		}

		public int GetDefenderZ(int upgLevel)
		{
			return m_defenderZ[upgLevel];
		}

		public int GetAltDefenderZ(int upgLevel)
		{
			return m_altDefenderZ[upgLevel];
		}

		public int GetSecondaryTroopCnt(int upgLevel)
		{
			return m_secondaryTroopCnt[upgLevel];
		}

		public int GetSecondaryTroopLvl(int upgLevel)
		{
			return m_secondaryTroopLvl[upgLevel];
		}

		public int GetLoot(int upgLevel)
		{
			return m_loot[upgLevel];
		}

		public int GetReward(int upgLevel)
		{
			return m_reward[upgLevel];
		}

		public LogicCharacterData GetSecondaryTroop()
		{
			return m_secondaryTroopData;
		}

		public int GetSpawnTimer()
		{
			return m_spawnTimer;
		}

		public int GetSecondaryTroopAttacker()
		{
			return m_secondaryTroopAttacker;
		}

		public bool GetDieSpellAttacker()
		{
			return m_dieSpellAttacker;
		}

		public LogicArrayList<LogicSpecialAbilityData> GetSpecialAbilities(int upgLevel)
		{
			return m_specialAbilities[upgLevel];
		}

		public LogicArrayList<int> GetSpecialAbilitiesLevel(int upgLevel)
		{
			return m_specialAbilitiesLevel[upgLevel];
		}

		public bool HasSpecialAbilities(int upgLevel)
		{
			LogicArrayList<int> levels = m_specialAbilitiesLevel[upgLevel];

			if (levels != null)
			{
				for (int i = 0; i < levels.Size(); i++)
				{
					if (levels[i] > 0)
					{
						return true;
					}
				}
			}

			return false;
		}
	}
}