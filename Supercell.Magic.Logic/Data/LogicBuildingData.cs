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
		private string[] as_value208;
		private int[] ai_value1144;
		private int[] ai_value1288;
		private LogicData[] m_value1224;
		private LogicData[] m_value1240;
		private readonly LogicArrayList<int> m_value1400 = new LogicArrayList<int>();
		private bool b_value308;
		private int i_value288;
		private LogicCharacterData[] m_defenceTroopCharacter;
		private LogicCharacterData[] m_defenceTroopCharacter2;

		private int[] ai_buildCost;
		private int[] ai_constructionTimes;
		private int[] ai_townHallLevel;
		private int[] ai_gearUpTime;
		private int[] ai_gearUpCost;
		private int[] ai_boostCost;
		private int[] ai_ammoCost;
		private int[] ai_housingSpace;
		private int[] ai_housingSpaceAlt;
		private int[] ai_housingSpaceSiege;
		private int[] ai_resourcePer100Hours;
		private int[] ai_resourceMax;
		private int[] ai_resourceIconLimit;
		private int[] ai_hitpoints;
		private int[] ai_regenTime;
		private int[] ai_amountCanBeUpgraded;
		private int[] ai_unitProduction;
		private int[] ai_strengthWeight;
		private int[] ai_destructionXP;
		private int[] ai_defenceTroopLevel;
		private int[] ai_defenceTroopCount;
		private int[] ai_dieDamage;

		private int i_width;
		private int i_height;
		private LogicArmySlotType m_armySlotType;
		private int i_producesUnitsOfType;
		private int i_chainAttackDistance;
		private int i_buildingW;
		private int i_buildingH;
		private int i_baseGfx;
		private int i_startingHomeCount;
		private int i_triggerRadius;
		private int i_aimRotateStep;
		private int i_turnSpeed;
		private int i_dieDamageRadius;
		private int i_dieDamageDelay;
		private int i_redMul;
		private int i_greenMul;
		private int i_blueMul;
		private int i_newTargetAttackDelay;
		private int i_gearUpLevelRequirement;
		private int i_upgradeLevelCount;
		private int i_targetingConeAngle;

		private bool b_lootOnDestruction;
		private bool b_bunker;
		private bool b_upgradesUnits;
		private bool b_upgradesPets;
		private bool b_heroTavern;
		private bool b_seasonalDefense;
		private LogicBuildingPartLayoutData m_partsLayout;
		private LogicBuildingPartLayoutData m_unoccupiedPartsLayout;
		private bool b_upgradeTasks;
		private int[] ai_upgradeTasksRequired;
		private int[] ai_startUpgradeBoosterCost;
		private LogicArrayList<LogicMergeRequirement> m_mergeRequirements;
		private LogicMiniLevelData m_miniLevelData;
		private LogicWeaponData[] m_weaponData;
		private LogicWeaponData[] m_unlockWeaponMode;
		private bool b_freeBoost;
		private bool b_locked;
		private bool b_hidden;
		private bool b_forgesSpells;
		private bool b_blacksmith;
		private bool b_forgesMiniSpells;
		private bool b_isHeroBarrack;
		private bool b_needsAim;
		private bool b_shareHeroCombatData;
		private bool b_isRed;
		private bool b_selfAsAoeCenter;
		private bool b_isClockTower;
		private bool b_isFlamer;
		private bool b_isBarrackVillage2;

		private string s_value392;
		private string s_value424;
		private string s_value440;
		private string s_value456;
		private string s_value472;
		private string s_value488;
		private string[] as_value512;
		private string[] as_exportName;
		private string[] as_alternateExportName;
		private string[] as_exportNameNpc;
		private string[] as_exportNameTriggered;
		private string[] as_exportNameBuildAnim;
		private string[] as_exportNameDamaged;
		private string[] as_exportNameUpgrading;
		private string[] as_alternateUpgradeExportName;
		private int[] ai_wallCornerType;
		private bool[] ab_value1312;
		private bool[] ab_value1328;
		private bool[] ab_value1344;
		private string s_exportNameConstruction;
		private string s_exportNameLocked;
		private string s_exportNameBeamStart;
		private string s_exportNameBeamEnd;

		private LogicBuildingClassData m_activatedCombatAddBuildingClassData;
		private LogicSpellData m_spellOnNearbyDamageData;
		private bool b_defenceTroopDynamic;
		private int[] ai_defenderCount;
		private int[] ai_defenderZ;
		private int[] ai_altDefenderZ;
		private int[] ai_secondaryTroopCnt;
		private int[] ai_secondaryTroopLvl;
		private int[] ai_loot;
		private int[] ai_reward;
		private LogicCharacterData m_secondaryTroopData;
		private int i_spawnTimer;
		private int i_secondaryTroopAttacker;
		private bool b_dieSpellAttacker;
		private LogicArrayList<LogicSpecialAbilityData>[] m_specialAbilities;
		private LogicArrayList<int>[] m_specialAbilitiesLevel;

		public LogicBuildingData(CSVRow row, LogicDataTable table) : base(row, table)
		{
			// LogicBuildingData.
		}

		public override void CreateReferences()
		{
			base.CreateReferences();

			i_upgradeLevelCount = m_row.GetBiggestArraySize();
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
			b_value308 = GetBooleanValue("AnimateTurret", 0);
			i_value288 = GetIntegerValue("HintPriority", 0);
			s_value392 = GetValue("SWF", 0);
			s_value424 = GetValue("ExportNameDamagedSWF", 0);
			if (s_value424.Length == 0)
			{
				s_value424 = "sc/buildings.sc";
			}

			s_value440 = GetValue("GearUpTID", 0);
			s_value456 = GetValue("NormalModeTID", 0);
			s_value472 = GetValue("AlternateModeTID", 0);
			s_value488 = GetValue("LevelRequirementTID", 0);
			s_exportNameConstruction = GetValue("ExportNameConstruction", 0);
			s_exportNameLocked = GetValue("ExportNameLocked", 0);
			i_width = GetIntegerValue("Width", 0);
			i_height = GetIntegerValue("Height", 0);
			b_lootOnDestruction = GetBooleanValue("LootOnDestruction", 0);
			b_bunker = GetBooleanValue("Bunker", 0);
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

			b_seasonalDefense = GetBooleanValue("SeasonalDefense", 0);
			b_blacksmith = GetBooleanValue("Blacksmith", 0);
			b_heroTavern = GetBooleanValue("HeroTavern", 0);
			b_upgradeTasks = !string.IsNullOrEmpty(GetValue("UpgradeTasks", 0));

			if (b_upgradeTasks)
			{
				ai_upgradeTasksRequired = new int[i_upgradeLevelCount];

				for (int i = 0; i < i_upgradeLevelCount; i++)
				{
					ai_upgradeTasksRequired[i] = GetIntegerValue("UpgradeTasksRequired", i);
				}
			}

			m_mergeRequirements = new LogicArrayList<LogicMergeRequirement>();
			string upgradesUnitType = GetValue("UpgradesUnitType", 0);

			b_upgradesUnits = upgradesUnitType == "UNIT";
			b_upgradesPets = upgradesUnitType == "PET";
			i_producesUnitsOfType = GetIntegerValue("ProducesUnitsOfType", 0);
			b_freeBoost = GetBooleanValue("FreeBoost", 0);
			i_chainAttackDistance = GetIntegerValue("ChainAttackDistance", 0);
			i_buildingW = GetIntegerValue("BuildingW", 0);
			i_buildingH = GetIntegerValue("BuildingH", 0);

			if (i_buildingW == 0)
			{
				i_buildingW = i_width;
			}

			if (i_buildingH == 0)
			{
				i_buildingH = i_height;
			}

			i_baseGfx = GetIntegerValue("BaseGfx", 0);
			m_loadAmmoEffect = LogicDataTables.GetEffectByName(GetValue("LoadAmmoEffect", 0), this);
			m_noAmmoEffect = LogicDataTables.GetEffectByName(GetValue("NoAmmoEffect", 0), this);
			m_toggleAttackModeEffect = LogicDataTables.GetEffectByName(GetValue("ToggleAttackModeEffect", 0), this);
			m_pickUpEffect = LogicDataTables.GetEffectByName(GetValue("PickUpEffect", 0), this);
			m_placingEffect = LogicDataTables.GetEffectByName(GetValue("PlacingEffect", 0), this);
			b_locked = GetBooleanValue("Locked", 0);
			i_startingHomeCount = GetIntegerValue("StartingHomeCount", 0);
			b_hidden = GetBooleanValue("Hidden", 0);
			i_triggerRadius = (GetIntegerValue("TriggerRadius", 0) << 9) / 100;
			b_forgesSpells = GetBooleanValue("ForgesSpells", 0);
			b_forgesMiniSpells = GetBooleanValue("ForgesMiniSpells", 0);
			b_isHeroBarrack = GetBooleanValue("IsHeroBarrack", 0);
			i_aimRotateStep = GetIntegerValue("AimRotateStep", 0);
			i_turnSpeed = GetIntegerValue("TurnSpeed", 0);

			if (i_turnSpeed == 0)
			{
				i_turnSpeed = 500;
			}

			b_needsAim = GetBooleanValue("NeedsAim", 0);
			s_exportNameBeamStart = GetValue("ExportNameBeamStart", 0);
			s_exportNameBeamEnd = GetValue("ExportNameBeamEnd", 0);
			b_shareHeroCombatData = GetBooleanValue("ShareHeroCombatData", 0);
			i_dieDamageRadius = (GetIntegerValue("DieDamageRadius", 0) << 9) / 100;
			i_dieDamageDelay = GetIntegerValue("DieDamageDelay", 0);

			if (i_dieDamageDelay > 4000)
			{
				Debugger.Warning("m_dieDamageDelay too big");
				i_dieDamageDelay = 4000;
			}

			b_isRed = GetBooleanValue("IsRed", 0);
			i_redMul = GetIntegerValue("RedMul", 0);
			i_greenMul = GetIntegerValue("GreenMul", 0);
			i_blueMul = GetIntegerValue("BlueMul", 0);

			b_selfAsAoeCenter = GetBooleanValue("SelfAsAoeCenter", 0);
			i_newTargetAttackDelay = GetIntegerValue("NewTargetAttackDelay", 0);
			i_gearUpLevelRequirement = GetIntegerValue("GearUpLevelRequirement", 0);
			b_bunker = GetBooleanValue("Bunker", 0);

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

			ai_buildCost = new int[longestArraySize];
			ai_ammoCost = new int[longestArraySize];
			ai_townHallLevel = new int[longestArraySize];
			ai_startUpgradeBoosterCost = new int[longestArraySize];
			ai_constructionTimes = new int[longestArraySize];
			ai_gearUpTime = new int[longestArraySize];
			ai_gearUpCost = new int[longestArraySize];
			ai_boostCost = new int[longestArraySize];
			ai_housingSpace = new int[longestArraySize];
			ai_housingSpaceAlt = new int[longestArraySize];
			ai_housingSpaceSiege = new int[longestArraySize];
			ai_resourcePer100Hours = new int[longestArraySize];
			ai_resourceMax = new int[longestArraySize];
			ai_resourceIconLimit = new int[longestArraySize];
			ai_hitpoints = new int[longestArraySize];
			ai_regenTime = new int[longestArraySize];
			ai_amountCanBeUpgraded = new int[longestArraySize];
			ai_unitProduction = new int[longestArraySize];
			ai_strengthWeight = new int[longestArraySize];
			ai_destructionXP = new int[longestArraySize];
			ai_defenceTroopCount = new int[longestArraySize];
			ai_defenceTroopLevel = new int[longestArraySize];
			ai_dieDamage = new int[longestArraySize];
			m_dieDamageEffect = new LogicEffectData[longestArraySize];
			m_value736 = new LogicEffectData[longestArraySize];
			m_value744 = new LogicEffectData[longestArraySize];
			m_appearEffect = new LogicEffectData[longestArraySize];
			as_value208 = new string[longestArraySize];
			ai_value1144 = new int[longestArraySize];
			ai_value1288 = GetName() == "Recovery Building" ? new int[longestArraySize] : null;
			m_value1224 = new LogicData[longestArraySize];
			m_value1240 = new LogicData[longestArraySize];
			as_value512 = new string[longestArraySize];
			as_exportName = new string[longestArraySize];
			as_alternateExportName = new string[longestArraySize];
			as_exportNameNpc = new string[longestArraySize];
			as_exportNameTriggered = new string[longestArraySize];
			as_exportNameBuildAnim = new string[longestArraySize];
			as_exportNameDamaged = new string[longestArraySize];
			as_exportNameUpgrading = new string[longestArraySize];
			as_alternateUpgradeExportName = new string[longestArraySize];
			ai_wallCornerType = new int[longestArraySize];
			ab_value1312 = new bool[longestArraySize];
			ab_value1328 = new bool[longestArraySize];
			ab_value1344 = new bool[longestArraySize];
			ai_defenderCount = new int[i_upgradeLevelCount];
			ai_defenderZ = new int[i_upgradeLevelCount];
			ai_altDefenderZ = new int[i_upgradeLevelCount];
			ai_secondaryTroopCnt = new int[i_upgradeLevelCount];
			ai_secondaryTroopLvl = new int[i_upgradeLevelCount];
			ai_loot = new int[i_upgradeLevelCount];
			ai_reward = new int[i_upgradeLevelCount];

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

				ai_dieDamage[i] = GetClampedIntegerValue("DieDamage", i);
				m_dieDamageEffect[i] = LogicDataTables.GetEffectByName(GetClampedValue("DieDamageEffect", i), this);
				m_value736[i] = LogicDataTables.GetEffectByName(GetClampedValue("DestroyEffect", i), this);
				m_value744[i] = LogicDataTables.GetEffectByName(GetClampedValue("DestroyDamageEffect", i), this);
				m_appearEffect[i] = LogicDataTables.GetEffectByName(GetClampedValue("AppearEffect", i), this);

				// DefenderCharacter names an animation table, independent of the defending troop.
				as_value208[i] = GetClampedValue("DefenderCharacter", i);
				ai_value1144[i] = GetClampedIntegerValue("AnimationActionFrame", i);

				if (ai_value1288 != null)
				{
					ai_value1288[i] = GetClampedIntegerValue("HealthRecoveryPercent", i);
				}

				as_value512[i] = GetClampedValue("ExportNameBase", i);
				as_exportName[i] = GetClampedValue("ExportName", i);
				as_exportNameTriggered[i] = GetClampedValue("ExportNameTriggered", i);
				as_exportNameBuildAnim[i] = GetClampedValue("ExportNameBuildAnim", i);
				as_exportNameDamaged[i] = GetClampedValue("ExportNameDamaged", i);

				string alternate = GetClampedValue("AlternateExportName", i);
				string npc = GetClampedValue("ExportNameNpc", i);
				string upgrading = GetClampedValue("ExportNameUpgradeAnim", i);
				string alternateUpgrade = upgrading.Length > 0 ? GetClampedValue("AlternateUpgradeExportName", i) : string.Empty;
				as_alternateExportName[i] = alternate.Length > 0 ? alternate : as_exportName[i];
				as_exportNameNpc[i] = npc.Length > 0 ? npc : as_exportName[i];
				as_exportNameUpgrading[i] = upgrading.Length > 0 ? upgrading : as_exportName[i];
				as_alternateUpgradeExportName[i] = alternateUpgrade.Length > 0 ? alternateUpgrade : as_exportNameUpgrading[i];

				string wallCorner = GetClampedValue("WallCornerPieces", i);

				if (string.Equals(wallCorner, "Looping", System.StringComparison.OrdinalIgnoreCase))
				{
					ai_wallCornerType[i] = 1;
				}
				else if (string.Equals(wallCorner, "Synced", System.StringComparison.OrdinalIgnoreCase))
				{
					ai_wallCornerType[i] = 2;
				}
				else if (wallCorner.Length > 0 && !string.Equals(wallCorner, "None", System.StringComparison.OrdinalIgnoreCase))
				{
					Debugger.Error("Unknown wall corner type " + wallCorner);
				}

				ab_value1312[i] = GetBooleanValue("UseCustomCornerPiecesInEnds", i);
				ab_value1328[i] = GetBooleanValue("UseCustomCornerPiecesInTurns", i);
				ab_value1344[i] = GetBooleanValue("UseCustomCornerPiecesInTJunctions", i);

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

				ai_buildCost[i] = GetClampedIntegerValue("BuildCost", i);
				ai_housingSpace[i] = GetClampedIntegerValue("HousingSpace", i);
				ai_housingSpaceAlt[i] = GetClampedIntegerValue("HousingSpaceAlt", i);
				ai_housingSpaceSiege[i] = GetClampedIntegerValue("HousingSpaceSiege", i);
				ai_unitProduction[i] = GetClampedIntegerValue("UnitProduction", i);
				ai_gearUpCost[i] = GetClampedIntegerValue("GearUpCost", i);
				ai_boostCost[i] = GetClampedIntegerValue("BoostCost", i);
				ai_resourcePer100Hours[i] = GetClampedIntegerValue("ResourcePer100Hours", i);
				ai_resourceMax[i] = GetClampedIntegerValue("ResourceMax", i);
				ai_resourceIconLimit[i] = GetClampedIntegerValue("ResourceIconLimit", i);
				ai_hitpoints[i] = GetClampedIntegerValue("Hitpoints", i);
				ai_regenTime[i] = GetClampedIntegerValue("RegenTime", i);
				ai_amountCanBeUpgraded[i] = GetClampedIntegerValue("AmountCanBeUpgraded", i);
				m_buildResourceData[i] = LogicDataTables.GetResourceByName(GetClampedValue("BuildResource", i), this);
				m_altBuildResourceData[i] = LogicDataTables.GetResourceByName(GetClampedValue("AltBuildResource", i), this);
				ai_startUpgradeBoosterCost[i] = LogicMath.Max(GetClampedIntegerValue("StartUpgradeBoosterCost", i), 1);
				ai_townHallLevel[i] = LogicMath.Max(GetClampedIntegerValue("TownHallLevel", i) - 1, 0);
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
				ai_gearUpTime[i] = 60 * GetClampedIntegerValue("GearUpTime", i);
				ai_constructionTimes[i] = 86400 * GetClampedIntegerValue("BuildTimeD", i) +
											  3600 * GetClampedIntegerValue("BuildTimeH", i) +
											  60 * GetClampedIntegerValue("BuildTimeM", i) +
											  GetIntegerValue("BuildTimeS", i);
				ai_destructionXP[i] = GetClampedIntegerValue("DestructionXP", i);
				m_ammoResourceData[i] = LogicDataTables.GetResourceByName(GetClampedValue("AmmoResource", i), this);
				ai_ammoCost[i] = GetClampedIntegerValue("AmmoCost", i);
				ai_strengthWeight[i] = GetClampedIntegerValue("StrengthWeight", i);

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

				ai_defenceTroopCount[i] = GetIntegerValue("DefenceTroopCount", i);
				ai_defenceTroopLevel[i] = GetIntegerValue("DefenceTroopLevel", i);

				if (i > 0 && ai_housingSpace[i] < ai_housingSpace[i - 1])
					Debugger.Error("Building " + GetName() + " unit storage space decreases by upgrade level!");
				if (ai_gearUpCost[i] > 0 && ai_gearUpTime[i] <= 0 || ai_gearUpCost[i] <= 0 && ai_gearUpTime[i] > 0)
					Debugger.Error("invalid gear up settings. gear up time and cost must be set for levels where available");

				ai_defenderCount[i] = GetClampedIntegerValue("DefenderCount", i);
				ai_defenderZ[i] = (GetClampedIntegerValue("DefenderZ", i) << 9) / 100;
				ai_altDefenderZ[i] = (GetClampedIntegerValue("AltDefenderZ", i) << 9) / 100;
				ai_secondaryTroopCnt[i] = GetClampedIntegerValue("SecondaryTroopCnt", i);
				ai_secondaryTroopLvl[i] = GetClampedIntegerValue("SecondaryTroopLvl", i);
				ai_loot[i] = GetClampedIntegerValue("Loot", i);
				ai_reward[i] = GetClampedIntegerValue("Reward", i);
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

			b_isClockTower = GetName().Equals("Clock Tower");
			b_isFlamer = GetName().Equals("Flamer");
			b_isBarrackVillage2 = GetName().Equals("Barrack2");

			m_activatedCombatAddBuildingClassData = LogicDataTables.GetBuildingClassByName(GetValue("ActivatedCombatAddBuildingClass", 0), this);
			m_spellOnNearbyDamageData = LogicDataTables.GetSpellByName(GetValue("SpellOnNearbyDamage", 0), this);
			b_defenceTroopDynamic = GetBooleanValue("DefenceTroopDynamic", 0);
			m_secondaryTroopData = LogicDataTables.GetCharacterByName(GetValue("SecondaryTroop", 0), this);
			i_spawnTimer = GetIntegerValue("SpawnTimer", 0);
			i_secondaryTroopAttacker = GetIntegerValue("SecondaryTroopAttacker", 0);
			b_dieSpellAttacker = GetBooleanValue("DieSpellAttacker", 0);
			m_specialAbilities = new LogicArrayList<LogicSpecialAbilityData>[i_upgradeLevelCount];
			m_specialAbilitiesLevel = new LogicArrayList<int>[i_upgradeLevelCount];

			for (int i = 0; i < i_upgradeLevelCount; i++)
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
			return i_upgradeLevelCount;
		}

		public int GetConstructionTime(int upgLevel, LogicLevel level, int ignoreBuildingCnt)
		{
			int time = ai_constructionTimes[upgLevel];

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
			return b_bunker;
		}

		public bool IsLaboratory()
		{
			return b_upgradesUnits;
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
			return ai_startUpgradeBoosterCost[index];
		}

		/// <summary>Levels up by completing tasks instead of an ordinary upgrade.</summary>
		public bool HasUpgradeTasks()
		{
			return b_upgradeTasks;
		}

		public int GetRequiredTasksForLevel(int upgLevel)
		{
			return b_upgradeTasks && upgLevel >= 0 && upgLevel < i_upgradeLevelCount ? ai_upgradeTasksRequired[upgLevel] : 0;
		}

		public LogicMiniLevelData GetMiniLevelData()
		{
			return m_miniLevelData;
		}

		// The access to offset 1288 is inlined in LogicGameObjectManager::setNextStageAttack (0x100B0DBDC).
		public int GetHealthRecoveryPercent(int upgLevel)
		{
			return ai_value1288 != null && upgLevel >= 0 ? ai_value1288[LogicMath.Min(upgLevel, i_upgradeLevelCount - 1)] : 0;
		}

		public string GetExportName(int upgLevel, bool npc, bool alternate)
		{
			return (alternate ? as_alternateExportName : npc ? as_exportNameNpc : as_exportName)[upgLevel];
		}

		public string GetExportNameUpgrading(int upgLevel, bool alternate)
		{
			return (alternate ? as_alternateUpgradeExportName : as_exportNameUpgrading)[upgLevel];
		}

		public string GetExportNameBuildAnim(int upgLevel)
		{
			return as_exportNameBuildAnim[upgLevel].Length > 0 ? as_exportNameBuildAnim[upgLevel] : as_exportNameBuildAnim[0];
		}

		public string GetExportNameTriggered(int upgLevel)
		{
			return as_exportNameTriggered[upgLevel];
		}

		public string GetExportNameDamaged(int upgLevel)
		{
			return as_exportNameDamaged[upgLevel];
		}

		public bool HasWallCornerPieces(int upgLevel)
		{
			return GetWallCornerType(upgLevel) != 0;
		}

		public int GetWallCornerType(int upgLevel)
		{
			return upgLevel >= 0 && upgLevel < ai_wallCornerType.Length ? ai_wallCornerType[upgLevel] : 0;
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
			return b_seasonalDefense;
		}

		public bool IsBlacksmith()
		{
			return b_blacksmith;
		}

		public bool IsHeroTavern()
		{
			return b_heroTavern;
		}

		public bool IsPetShop()
		{
			return b_upgradesPets;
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
			return b_locked;
		}

		public bool IsClockTower()
		{
			return b_isClockTower;
		}

		public bool IsFlamer()
		{
			return b_isFlamer;
		}

		public bool IsBarrackVillage2()
		{
			return b_isBarrackVillage2;
		}

		public int GetUnitStorageCapacity(int level)
		{
			return ai_housingSpace[level];
		}

		public bool HasCombatStorageCapacity(int level)
		{
			return ai_housingSpace[level] > 0 || ai_housingSpaceAlt[level] > 0 || ai_housingSpaceSiege[level] > 0;
		}

		/// <summary>Housing for one combat item type: 0 troops, 1 spells, 3 siege machines.</summary>
		public int GetCombatStorageCapacity(int level, int combatItemType)
		{
			switch (combatItemType)
			{
				case 1:
					return ai_housingSpaceAlt[level];
				case 3:
					return ai_housingSpaceSiege[level];
				default:
					return ai_housingSpace[level];
			}
		}

		public int GetAltUnitStorageCapacity(int level)
		{
			return ai_housingSpaceAlt[level];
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
				return districtData != null && m_buildingClass.IsWall() ? ai_buildCost[index] * districtData.GetWallCostMultiplier() : ai_buildCost[index];
			}

			if (m_armySlotType == LogicArmySlotType.NONE)
			{
				if (this == LogicDataTables.GetWorkerData() && index == 0)
				{
					return LogicDataTables.GetGlobals().GetWorkerCost(level);
				}

				return LogicGamePlayUtil.CalcBuildingCostWithDiscounts(ai_buildCost[index], level, this, index);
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
				return ai_townHallLevel[index];
			}

			for (int i = 0; i < LogicDataTables.GetTownHallLevelCount(); i++)
			{
				LogicTownhallLevelData townHallLevel = LogicDataTables.GetTownHallLevel(i);

				if (townHallLevel.GetUnlockedBuildingCount(this) > 0)
				{
					return i;
				}
			}

			return ai_townHallLevel[index];
		}

		public int GetWidth()
		{
			return i_width;
		}

		public int GetHeight()
		{
			return i_height;
		}

		public override int GetImmunityType()
		{
			if (m_buildingClass.IsWall())
			{
				return 16;
			}

			if (b_bunker || m_buildingClass.IsTownHall() || m_buildingClass.IsTownHall2() && GetStage() >= 0)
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
			int count = i_upgradeLevelCount;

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
			int count = i_upgradeLevelCount;

			for (int i = 0; i < count; i++)
			{
				if (ai_gearUpCost[i] > 0)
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
			return ai_resourcePer100Hours[index];
		}

		public int GetResourceMax(int index)
		{
			return ai_resourceMax[index];
		}

		public int GetResourceIconLimit(int index)
		{
			return ai_resourceIconLimit[index];
		}

		public int GetBoostCost(int index)
		{
			return ai_boostCost[index];
		}

		public int GetHitpoints(int index)
		{
			return ai_hitpoints[index];
		}

		public int GetRegenerationTime(int index)
		{
			return ai_regenTime[index];
		}

		public int GetAmmoCost(int index, int count)
		{
			if (count < 1)
			{
				return 0;
			}

			return LogicMath.Max(ai_ammoCost[index] * count / m_attackItemData[index].GetAmmoCount(), 1);
		}

		public LogicResourceData GetAmmoResourceData(int idx)
		{
			return m_ammoResourceData[idx];
		}

		public int GetAmountCanBeUpgraded(int index)
		{
			return ai_amountCanBeUpgraded[index];
		}

		public int GetGearUpCost(int index, LogicLevel level)
		{
			return LogicGamePlayUtil.CalcBuildingCostWithDiscounts(ai_gearUpCost[index], level, null, 0);
		}

		public int GetGearUpTime(int index, LogicLevel level)
		{
			return LogicGamePlayUtil.CalcBuildingTimeWithDiscounts(ai_gearUpTime[index], level, null, 0);
		}

		public string GetExportNameNpc()
		{
			return as_exportNameNpc[0];
		}

		public string GetExportNameConstruction()
		{
			return s_exportNameConstruction;
		}

		public string GetExportNameLocked()
		{
			return s_exportNameLocked;
		}

		public bool IsLootOnDestruction()
		{
			return b_lootOnDestruction;
		}

		public LogicArmySlotType GetArmySlotType()
		{
			return m_armySlotType;
		}

		public bool IsFreeBoost()
		{
			return b_freeBoost;
		}

		public int GetChainAttackDistance()
		{
			return i_chainAttackDistance;
		}

		public int GetBuildingW()
		{
			return i_buildingW;
		}

		public int GetBuildingH()
		{
			return i_buildingH;
		}

		public int GetBaseGfx()
		{
			return i_baseGfx;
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
			return i_startingHomeCount;
		}

		public bool IsHidden()
		{
			return b_hidden;
		}

		public int GetTriggerRadius()
		{
			return i_triggerRadius;
		}

		public LogicEffectData GetAppearEffect()
		{
			return m_appearEffect[0];
		}

		public bool IsForgesSpells()
		{
			return b_forgesSpells;
		}

		public bool IsForgesMiniSpells()
		{
			return b_forgesMiniSpells;
		}

		public int GetAimRotateStep()
		{
			return i_aimRotateStep;
		}

		public int GetTurnSpeed()
		{
			return i_turnSpeed;
		}

		public bool IsNeedsAim()
		{
			return b_needsAim;
		}

		public string GetExportNameBeamStart()
		{
			return s_exportNameBeamStart;
		}

		public string GetExportNameBeamEnd()
		{
			return s_exportNameBeamEnd;
		}

		public bool GetShareHeroCombatData()
		{
			return b_shareHeroCombatData;
		}

		public int GetDieDamageRadius()
		{
			return i_dieDamageRadius;
		}

		public LogicEffectData GetDieDamageEffect(int upgLevel = 0)
		{
			return m_dieDamageEffect[upgLevel];
		}

		public int GetDieDamage(int upgLevel)
		{
			return LogicGamePlayUtil.DPSToSingleHit(ai_dieDamage[upgLevel], 1000);
		}

		public int GetDieDamageDelay()
		{
			return i_dieDamageDelay;
		}

		public int GetRedMul()
		{
			return i_redMul;
		}

		public int GetGreenMul()
		{
			return i_greenMul;
		}

		public int GetBlueMul()
		{
			return i_blueMul;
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
			return ai_defenceTroopCount[upgLevel];
		}

		public int GetDefenceTroopLevel(int upgLevel)
		{
			return ai_defenceTroopLevel[upgLevel];
		}

		public bool IsSelfAsAoeCenter()
		{
			return b_selfAsAoeCenter;
		}

		public int GetNewTargetAttackDelay()
		{
			return i_newTargetAttackDelay;
		}

		public int GetGearUpLevelRequirement()
		{
			return i_gearUpLevelRequirement;
		}

		public int GetProducesUnitsOfType()
		{
			return i_producesUnitsOfType;
		}

		/// <summary>The combat item type that the building trains, or -1.</summary>
		public int GetUnitProductionType()
		{
			// v17.360.13 LogicBuildingData +140
			switch (i_producesUnitsOfType)
			{
				case 1:
				case 2:
					return b_forgesSpells ? LogicCombatItemData.COMBAT_ITEM_TYPE_SPELL : LogicCombatItemData.COMBAT_ITEM_TYPE_CHARACTER;
				case 3:
					return LogicCombatItemData.COMBAT_ITEM_TYPE_SIEGE_MACHINE;
				default:
					return -1;
			}
		}

		public bool IsHeroBarrack()
		{
			return b_isHeroBarrack;
		}

		public bool IsRed()
		{
			return b_isRed;
		}

		public int GetUnitProduction(int index)
		{
			return ai_unitProduction[index];
		}

		public int GetStrengthWeight(int index)
		{
			return ai_strengthWeight[index];
		}

		public int GetDestructionXP(int index)
		{
			return ai_destructionXP[index];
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
			return b_defenceTroopDynamic;
		}

		public int GetDefenderCount(int upgLevel)
		{
			return ai_defenderCount[upgLevel];
		}

		public int GetDefenderZ(int upgLevel)
		{
			return ai_defenderZ[upgLevel];
		}

		public int GetAltDefenderZ(int upgLevel)
		{
			return ai_altDefenderZ[upgLevel];
		}

		public int GetSecondaryTroopCnt(int upgLevel)
		{
			return ai_secondaryTroopCnt[upgLevel];
		}

		public int GetSecondaryTroopLvl(int upgLevel)
		{
			return ai_secondaryTroopLvl[upgLevel];
		}

		public int GetLoot(int upgLevel)
		{
			return ai_loot[upgLevel];
		}

		public int GetReward(int upgLevel)
		{
			return ai_reward[upgLevel];
		}

		public LogicCharacterData GetSecondaryTroop()
		{
			return m_secondaryTroopData;
		}

		public int GetSpawnTimer()
		{
			return i_spawnTimer;
		}

		public int GetSecondaryTroopAttacker()
		{
			return i_secondaryTroopAttacker;
		}

		public bool GetDieSpellAttacker()
		{
			return b_dieSpellAttacker;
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