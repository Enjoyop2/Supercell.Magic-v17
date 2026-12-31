namespace Supercell.Magic.Logic.Data
{
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Logic.Util;
    using Supercell.Magic.Titan.CSV;
    using Supercell.Magic.Titan.Debug;
    using Supercell.Magic.Titan.Math;
    using Supercell.Magic.Titan.Util;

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
        private LogicEffectData[] m_destroyEffect;
        private LogicEffectData[] m_destroyDamageEffect;
        private string[] m_defenderCharacter;
        private int[] m_animationActionFrame;
        private int[] m_healthRecoveryPercent;
        private LogicData[] m_previewScenario;
        private LogicData[] m_altModePreviewScenario;
        private readonly LogicArrayList<int> m_altModeStatBars = new LogicArrayList<int>();
        private bool m_animateTurret;
        private int m_hintPriority;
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
        private LogicBuilderBaseArmySlotType m_armySlotType;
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

        private string m_swf;
        private string m_exportNameDamagedSWF;
        private string m_gearUpTID;
        private string m_normalModeTID;
        private string m_alternateModeTID;
        private string m_levelRequirementTID;
        private string[] m_exportNameBase;
        private string[] m_exportName;
        private string[] m_alternateExportName;
        private string[] m_exportNameNpc;
        private string[] m_exportNameTriggered;
        private string[] m_exportNameBuildAnim;
        private string[] m_exportNameDamaged;
        private string[] m_exportNameUpgrading;
        private string[] m_alternateUpgradeExportName;
        private int[] m_wallCornerType;
        private bool[] m_useCustomCornerPiecesInEnds;
        private bool[] m_useCustomCornerPiecesInTurns;
        private bool[] m_useCustomCornerPiecesInTJunctions;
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

            this.m_upgradeLevelCount = this.m_row.GetBiggestArraySize();
            this.m_buildingClass = LogicDataTables.GetBuildingClassByName(this.GetValue("BuildingClass", 0), this);

            if (this.m_buildingClass == null)
            {
                Debugger.Error("Building class is not defined for " + this.GetName());
            }

            this.m_secondaryTargetingClass = LogicDataTables.GetBuildingClassByName(this.GetValue("SecondaryTargetingClass", 0), this);
            this.m_shopBuildingClass = LogicDataTables.GetBuildingClassByName(this.GetValue("ShopBuildingClass", 0), this);

            if (this.m_shopBuildingClass == null)
            {
                this.m_shopBuildingClass = this.m_buildingClass;
            }

            this.m_animateTurret = this.GetBooleanValue("AnimateTurret", 0);
            this.m_hintPriority = this.GetIntegerValue("HintPriority", 0);
            this.m_swf = this.GetValue("SWF", 0);
            this.m_exportNameDamagedSWF = this.GetValue("ExportNameDamagedSWF", 0);
            if (this.m_exportNameDamagedSWF.Length == 0)
            {
                this.m_exportNameDamagedSWF = "sc/buildings.sc";
            }

            this.m_gearUpTID = this.GetValue("GearUpTID", 0);
            this.m_normalModeTID = this.GetValue("NormalModeTID", 0);
            this.m_alternateModeTID = this.GetValue("AlternateModeTID", 0);
            this.m_levelRequirementTID = this.GetValue("LevelRequirementTID", 0);
            this.m_exportNameConstruction = this.GetValue("ExportNameConstruction", 0);
            this.m_exportNameLocked = this.GetValue("ExportNameLocked", 0);
            this.m_width = this.GetIntegerValue("Width", 0);
            this.m_height = this.GetIntegerValue("Height", 0);
            this.m_lootOnDestruction = this.GetBooleanValue("LootOnDestruction", 0);
            this.m_bunker = this.GetBooleanValue("Bunker", 0);
            this.m_armySlotType = this.GetValue("ArmySlotType", 0) switch
            {
                "Normal" => LogicBuilderBaseArmySlotType.NORMAL,
                "Reinforcement" => LogicBuilderBaseArmySlotType.REINFORCEMENT,
                _ => LogicBuilderBaseArmySlotType.NONE
            };

            this.m_partsLayout = LogicDataTables.GetBuildingPartLayoutByName(this.GetValue("PartsLayout", 0), this);

            if (this.m_row.GetColumnIndexByName("UnoccupiedPartsLayout") != -1)
            {
                this.m_unoccupiedPartsLayout = LogicDataTables.GetBuildingPartLayoutByName(this.GetValue("UnoccupiedPartsLayout", 0), this);
            }

            this.m_seasonalDefense = this.GetBooleanValue("SeasonalDefense", 0);
            this.m_blacksmith = this.GetBooleanValue("Blacksmith", 0);
            this.m_heroTavern = this.GetBooleanValue("HeroTavern", 0);
            this.m_upgradeTasks = !string.IsNullOrEmpty(this.GetValue("UpgradeTasks", 0));

            if (this.m_upgradeTasks)
            {
                this.m_upgradeTasksRequired = new int[this.m_upgradeLevelCount];

                for (int i = 0; i < this.m_upgradeLevelCount; i++)
                {
                    this.m_upgradeTasksRequired[i] = this.GetIntegerValue("UpgradeTasksRequired", i);
                }
            }

            this.m_mergeRequirements = new LogicArrayList<LogicMergeRequirement>();
            string upgradesUnitType = this.GetValue("UpgradesUnitType", 0);

            this.m_upgradesUnits = upgradesUnitType == "UNIT";
            this.m_upgradesPets = upgradesUnitType == "PET";
            this.m_producesUnitsOfType = this.GetIntegerValue("ProducesUnitsOfType", 0);
            this.m_freeBoost = this.GetBooleanValue("FreeBoost", 0);
            this.m_chainAttackDistance = this.GetIntegerValue("ChainAttackDistance", 0);
            this.m_buildingW = this.GetIntegerValue("BuildingW", 0);
            this.m_buildingH = this.GetIntegerValue("BuildingH", 0);

            if (this.m_buildingW == 0)
            {
                this.m_buildingW = this.m_width;
            }

            if (this.m_buildingH == 0)
            {
                this.m_buildingH = this.m_height;
            }

            this.m_baseGfx = this.GetIntegerValue("BaseGfx", 0);
            this.m_loadAmmoEffect = LogicDataTables.GetEffectByName(this.GetValue("LoadAmmoEffect", 0), this);
            this.m_noAmmoEffect = LogicDataTables.GetEffectByName(this.GetValue("NoAmmoEffect", 0), this);
            this.m_toggleAttackModeEffect = LogicDataTables.GetEffectByName(this.GetValue("ToggleAttackModeEffect", 0), this);
            this.m_pickUpEffect = LogicDataTables.GetEffectByName(this.GetValue("PickUpEffect", 0), this);
            this.m_placingEffect = LogicDataTables.GetEffectByName(this.GetValue("PlacingEffect", 0), this);
            this.m_locked = this.GetBooleanValue("Locked", 0);
            this.m_startingHomeCount = this.GetIntegerValue("StartingHomeCount", 0);
            this.m_hidden = this.GetBooleanValue("Hidden", 0);
            this.m_triggerRadius = (this.GetIntegerValue("TriggerRadius", 0) << 9) / 100;
            this.m_forgesSpells = this.GetBooleanValue("ForgesSpells", 0);
            this.m_forgesMiniSpells = this.GetBooleanValue("ForgesMiniSpells", 0);
            this.m_isHeroBarrack = this.GetBooleanValue("IsHeroBarrack", 0);
            this.m_aimRotateStep = this.GetIntegerValue("AimRotateStep", 0);
            this.m_turnSpeed = this.GetIntegerValue("TurnSpeed", 0);

            if (this.m_turnSpeed == 0)
            {
                this.m_turnSpeed = 500;
            }

            this.m_needsAim = this.GetBooleanValue("NeedsAim", 0);
            this.m_exportNameBeamStart = this.GetValue("ExportNameBeamStart", 0);
            this.m_exportNameBeamEnd = this.GetValue("ExportNameBeamEnd", 0);
            this.m_shareHeroCombatData = this.GetBooleanValue("ShareHeroCombatData", 0);
            this.m_dieDamageRadius = (this.GetIntegerValue("DieDamageRadius", 0) << 9) / 100;
            this.m_dieDamageDelay = this.GetIntegerValue("DieDamageDelay", 0);

            if (this.m_dieDamageDelay > 4000)
            {
                Debugger.Warning("m_dieDamageDelay too big");
                this.m_dieDamageDelay = 4000;
            }

            this.m_isRed = this.GetBooleanValue("IsRed", 0);
            this.m_redMul = this.GetIntegerValue("RedMul", 0);
            this.m_greenMul = this.GetIntegerValue("GreenMul", 0);
            this.m_blueMul = this.GetIntegerValue("BlueMul", 0);

            this.m_selfAsAoeCenter = this.GetBooleanValue("SelfAsAoeCenter", 0);
            this.m_newTargetAttackDelay = this.GetIntegerValue("NewTargetAttackDelay", 0);
            this.m_gearUpLevelRequirement = this.GetIntegerValue("GearUpLevelRequirement", 0);
            this.m_bunker = this.GetBooleanValue("Bunker", 0);

            int longestArraySize = this.m_row.GetBiggestArraySize();

            this.m_buildResourceData = new LogicResourceData[longestArraySize];
            this.m_altBuildResourceData = new LogicResourceData[longestArraySize];
            this.m_storedResourceCounts = new LogicArrayList<int>[longestArraySize];
            this.m_percentageStoredResourceCounts = new LogicArrayList<int>[longestArraySize];
            this.m_ammoResourceData = new LogicResourceData[longestArraySize];
            this.m_attackItemData = new LogicArrayList<LogicAttackerItemData>(longestArraySize);
            this.m_defenceTroopCharacter = new LogicCharacterData[longestArraySize];
            this.m_weaponData = new LogicWeaponData[longestArraySize];
            this.m_unlockWeaponMode = new LogicWeaponData[longestArraySize];
            this.m_defenceTroopCharacter2 = new LogicCharacterData[longestArraySize];

            this.m_buildCost = new int[longestArraySize];
            this.m_ammoCost = new int[longestArraySize];
            this.m_townHallLevel = new int[longestArraySize];
            this.m_startUpgradeBoosterCost = new int[longestArraySize];
            this.m_constructionTimes = new int[longestArraySize];
            this.m_gearUpTime = new int[longestArraySize];
            this.m_gearUpCost = new int[longestArraySize];
            this.m_boostCost = new int[longestArraySize];
            this.m_housingSpace = new int[longestArraySize];
            this.m_housingSpaceAlt = new int[longestArraySize];
            this.m_housingSpaceSiege = new int[longestArraySize];
            this.m_resourcePer100Hours = new int[longestArraySize];
            this.m_resourceMax = new int[longestArraySize];
            this.m_resourceIconLimit = new int[longestArraySize];
            this.m_hitpoints = new int[longestArraySize];
            this.m_regenTime = new int[longestArraySize];
            this.m_amountCanBeUpgraded = new int[longestArraySize];
            this.m_unitProduction = new int[longestArraySize];
            this.m_strengthWeight = new int[longestArraySize];
            this.m_destructionXP = new int[longestArraySize];
            this.m_defenceTroopCount = new int[longestArraySize];
            this.m_defenceTroopLevel = new int[longestArraySize];
            this.m_dieDamage = new int[longestArraySize];
            this.m_dieDamageEffect = new LogicEffectData[longestArraySize];
            this.m_destroyEffect = new LogicEffectData[longestArraySize];
            this.m_destroyDamageEffect = new LogicEffectData[longestArraySize];
            this.m_appearEffect = new LogicEffectData[longestArraySize];
            this.m_defenderCharacter = new string[longestArraySize];
            this.m_animationActionFrame = new int[longestArraySize];
            this.m_healthRecoveryPercent = this.GetName() == "BB Healing Hut" || this.GetName() == "Recovery Building" ? new int[longestArraySize] : null;
            this.m_previewScenario = new LogicData[longestArraySize];
            this.m_altModePreviewScenario = new LogicData[longestArraySize];
            this.m_exportNameBase = new string[longestArraySize];
            this.m_exportName = new string[longestArraySize];
            this.m_alternateExportName = new string[longestArraySize];
            this.m_exportNameNpc = new string[longestArraySize];
            this.m_exportNameTriggered = new string[longestArraySize];
            this.m_exportNameBuildAnim = new string[longestArraySize];
            this.m_exportNameDamaged = new string[longestArraySize];
            this.m_exportNameUpgrading = new string[longestArraySize];
            this.m_alternateUpgradeExportName = new string[longestArraySize];
            this.m_wallCornerType = new int[longestArraySize];
            this.m_useCustomCornerPiecesInEnds = new bool[longestArraySize];
            this.m_useCustomCornerPiecesInTurns = new bool[longestArraySize];
            this.m_useCustomCornerPiecesInTJunctions = new bool[longestArraySize];
            this.m_defenderCount = new int[this.m_upgradeLevelCount];
            this.m_defenderZ = new int[this.m_upgradeLevelCount];
            this.m_altDefenderZ = new int[this.m_upgradeLevelCount];
            this.m_secondaryTroopCnt = new int[this.m_upgradeLevelCount];
            this.m_secondaryTroopLvl = new int[this.m_upgradeLevelCount];
            this.m_loot = new int[this.m_upgradeLevelCount];
            this.m_reward = new int[this.m_upgradeLevelCount];

            int scenarioCount = this.GetArraySize("PreviewScenario");
            int altScenarioCount = this.GetArraySize("AltPreviewScenario");
            LogicData scenario = null;
            LogicData altScenario = null;

            for (int i = 0; i < longestArraySize; i++)
            {
                LogicAttackerItemData itemData = new LogicAttackerItemData();
                itemData.CreateReferences(this.m_row, this, i);
                this.m_attackItemData.Add(itemData);

                string mergeRequirement = this.GetValue("MergeRequirement", i);

                if (!string.IsNullOrEmpty(mergeRequirement))
                {
                    this.m_mergeRequirements.Add(new LogicMergeRequirement(i, mergeRequirement, this));
                }

                this.m_dieDamage[i] = this.GetClampedIntegerValue("DieDamage", i);
                this.m_dieDamageEffect[i] = LogicDataTables.GetEffectByName(this.GetClampedValue("DieDamageEffect", i), this);
                this.m_destroyEffect[i] = LogicDataTables.GetEffectByName(this.GetClampedValue("DestroyEffect", i), this);
                this.m_destroyDamageEffect[i] = LogicDataTables.GetEffectByName(this.GetClampedValue("DestroyDamageEffect", i), this);
                this.m_appearEffect[i] = LogicDataTables.GetEffectByName(this.GetClampedValue("AppearEffect", i), this);

                this.m_defenderCharacter[i] = this.GetClampedValue("DefenderCharacter", i);
                this.m_animationActionFrame[i] = this.GetClampedIntegerValue("AnimationActionFrame", i);

                if (this.m_healthRecoveryPercent != null)
                {
                    this.m_healthRecoveryPercent[i] = this.GetClampedIntegerValue("HealthRecoveryPercent", i);
                }

                this.m_exportNameBase[i] = this.GetClampedValue("ExportNameBase", i);
                this.m_exportName[i] = this.GetClampedValue("ExportName", i);
                this.m_exportNameTriggered[i] = this.GetClampedValue("ExportNameTriggered", i);
                this.m_exportNameBuildAnim[i] = this.GetClampedValue("ExportNameBuildAnim", i);
                this.m_exportNameDamaged[i] = this.GetClampedValue("ExportNameDamaged", i);

                string alternate = this.GetClampedValue("AlternateExportName", i);
                string npc = this.GetClampedValue("ExportNameNpc", i);
                string upgrading = this.GetClampedValue("ExportNameUpgradeAnim", i);
                string alternateUpgrade = upgrading.Length > 0 ? this.GetClampedValue("AlternateUpgradeExportName", i) : string.Empty;
                this.m_alternateExportName[i] = alternate.Length > 0 ? alternate : this.m_exportName[i];
                this.m_exportNameNpc[i] = npc.Length > 0 ? npc : this.m_exportName[i];
                this.m_exportNameUpgrading[i] = upgrading.Length > 0 ? upgrading : this.m_exportName[i];
                this.m_alternateUpgradeExportName[i] = alternateUpgrade.Length > 0 ? alternateUpgrade : this.m_exportNameUpgrading[i];

                string wallCorner = this.GetClampedValue("WallCornerPieces", i);

                if (string.Equals(wallCorner, "Looping", System.StringComparison.OrdinalIgnoreCase))
                {
                    this.m_wallCornerType[i] = 1;
                }
                else if (string.Equals(wallCorner, "Synced", System.StringComparison.OrdinalIgnoreCase))
                {
                    this.m_wallCornerType[i] = 2;
                }
                else if (wallCorner.Length > 0 && !string.Equals(wallCorner, "None", System.StringComparison.OrdinalIgnoreCase))
                {
                    Debugger.Error("Unknown wall corner type " + wallCorner);
                }

                this.m_useCustomCornerPiecesInEnds[i] = this.GetBooleanValue("UseCustomCornerPiecesInEnds", i);
                this.m_useCustomCornerPiecesInTurns[i] = this.GetBooleanValue("UseCustomCornerPiecesInTurns", i);
                this.m_useCustomCornerPiecesInTJunctions[i] = this.GetBooleanValue("UseCustomCornerPiecesInTJunctions", i);

                string preview = i < scenarioCount ? this.GetValue("PreviewScenario", i) : string.Empty;
                string altPreview = i < altScenarioCount ? this.GetValue("AltPreviewScenario", i) : string.Empty;
                if (preview.Length > 0)
                {
                    scenario = LogicDataTables.GetPreviewScenarioByName(preview, this);
                }
                if (altPreview.Length > 0)
                {
                    altScenario = LogicDataTables.GetPreviewScenarioByName(altPreview, this);
                }

                this.m_previewScenario[i] = scenario;
                this.m_altModePreviewScenario[i] = altScenario;

                this.m_buildCost[i] = this.GetClampedIntegerValue("BuildCost", i);
                this.m_housingSpace[i] = this.GetClampedIntegerValue("HousingSpace", i);
                this.m_housingSpaceAlt[i] = this.GetClampedIntegerValue("HousingSpaceAlt", i);
                this.m_housingSpaceSiege[i] = this.GetClampedIntegerValue("HousingSpaceSiege", i);
                this.m_unitProduction[i] = this.GetClampedIntegerValue("UnitProduction", i);
                this.m_gearUpCost[i] = this.GetClampedIntegerValue("GearUpCost", i);
                this.m_boostCost[i] = this.GetClampedIntegerValue("BoostCost", i);
                this.m_resourcePer100Hours[i] = this.GetClampedIntegerValue("ResourcePer100Hours", i);
                this.m_resourceMax[i] = this.GetClampedIntegerValue("ResourceMax", i);
                this.m_resourceIconLimit[i] = this.GetClampedIntegerValue("ResourceIconLimit", i);
                this.m_hitpoints[i] = this.GetClampedIntegerValue("Hitpoints", i);
                this.m_regenTime[i] = this.GetClampedIntegerValue("RegenTime", i);
                this.m_amountCanBeUpgraded[i] = this.GetClampedIntegerValue("AmountCanBeUpgraded", i);
                this.m_buildResourceData[i] = LogicDataTables.GetResourceByName(this.GetClampedValue("BuildResource", i), this);
                this.m_altBuildResourceData[i] = LogicDataTables.GetResourceByName(this.GetClampedValue("AltBuildResource", i), this);
                this.m_startUpgradeBoosterCost[i] = LogicMath.Max(this.GetClampedIntegerValue("StartUpgradeBoosterCost", i), 1);
                this.m_townHallLevel[i] = LogicMath.Max(this.GetClampedIntegerValue("TownHallLevel", i) - 1, 0);
                this.m_storedResourceCounts[i] = new LogicArrayList<int>();
                this.m_percentageStoredResourceCounts[i] = new LogicArrayList<int>();

                LogicDataTable table = LogicDataTables.GetTable(LogicDataType.RESOURCE);

                for (int j = 0; j < table.GetItemCount(); j++)
                {
                    this.m_storedResourceCounts[i].Add(this.GetClampedIntegerValue("MaxStored" + table.GetItemAt(j).GetName(), i));
                    this.m_percentageStoredResourceCounts[i].Add(this.GetClampedIntegerValue("PercentageStored" + table.GetItemAt(j).GetName(), i));
                }

                this.m_weaponData[i] = LogicDataTables.GetWeaponByName(this.GetValue("Weapon", i), this);
                this.m_unlockWeaponMode[i] = LogicDataTables.GetWeaponByName(this.GetClampedValue("UnlockWeaponMode", i), this);
                this.m_gearUpTime[i] = 60 * this.GetClampedIntegerValue("GearUpTime", i);
                this.m_constructionTimes[i] = 86400 * this.GetClampedIntegerValue("BuildTimeD", i) +
                                              3600 * this.GetClampedIntegerValue("BuildTimeH", i) +
                                              60 * this.GetClampedIntegerValue("BuildTimeM", i) +
                                              this.GetIntegerValue("BuildTimeS", i);
                this.m_destructionXP[i] = this.GetClampedIntegerValue("DestructionXP", i);
                this.m_ammoResourceData[i] = LogicDataTables.GetResourceByName(this.GetClampedValue("AmmoResource", i), this);
                this.m_ammoCost[i] = this.GetClampedIntegerValue("AmmoCost", i);
                this.m_strengthWeight[i] = this.GetClampedIntegerValue("StrengthWeight", i);

                string defenceTroopCharacter = this.GetClampedValue("DefenceTroopCharacter", i);

                if (defenceTroopCharacter.Length > 0)
                {
                    this.m_defenceTroopCharacter[i] = LogicDataTables.GetCharacterByName(defenceTroopCharacter, this);
                }

                string defenceTroopCharacter2 = this.GetClampedValue("DefenceTroopCharacter2", i);

                if (defenceTroopCharacter2.Length > 0)
                {
                    this.m_defenceTroopCharacter2[i] = LogicDataTables.GetCharacterByName(defenceTroopCharacter2, this);
                }

                this.m_defenceTroopCount[i] = this.GetIntegerValue("DefenceTroopCount", i);
                this.m_defenceTroopLevel[i] = this.GetIntegerValue("DefenceTroopLevel", i);

                if (i > 0 && this.m_housingSpace[i] < this.m_housingSpace[i - 1])
                    Debugger.Error("Building " + this.GetName() + " unit storage space decreases by upgrade level!");
                if (this.m_gearUpCost[i] > 0 && this.m_gearUpTime[i] <= 0 || this.m_gearUpCost[i] <= 0 && this.m_gearUpTime[i] > 0)
                    Debugger.Error("invalid gear up settings. gear up time and cost must be set for levels where available");

                this.m_defenderCount[i] = this.GetClampedIntegerValue("DefenderCount", i);
                this.m_defenderZ[i] = (this.GetClampedIntegerValue("DefenderZ", i) << 9) / 100;
                this.m_altDefenderZ[i] = (this.GetClampedIntegerValue("AltDefenderZ", i) << 9) / 100;
                this.m_secondaryTroopCnt[i] = this.GetClampedIntegerValue("SecondaryTroopCnt", i);
                this.m_secondaryTroopLvl[i] = this.GetClampedIntegerValue("SecondaryTroopLvl", i);
                this.m_loot[i] = this.GetClampedIntegerValue("Loot", i);
                this.m_reward[i] = this.GetClampedIntegerValue("Reward", i);
            }

            this.m_areaOfEffectSpellData = LogicDataTables.GetSpellByName(this.GetValue("AOESpell", 0), this);
            this.m_alternativeAreaOfEffectSpellData = LogicDataTables.GetSpellByName(this.GetValue("AOESpellAlternate", 0), this);
            this.m_produceResourceData = LogicDataTables.GetResourceByName(this.GetValue("ProducesResource", 0), this);
            this.m_miniLevelData = LogicDataTables.GetMiniLevelDataByName(this.GetValue("MiniLevels", 0), this);
            this.m_gearUpResourceData = LogicDataTables.GetResourceByName(this.GetValue("GearUpResource", 0), this);

            string heroType = this.GetValue("HeroType", 0);

            if (!string.IsNullOrEmpty(heroType))
            {
                this.m_heroData = LogicDataTables.GetHeroByName(heroType, this);
            }

            string gearUpBuilding = this.GetValue("GearUpBuilding", 0);

            if (gearUpBuilding.Length > 0)
            {
                this.m_gearUpBuildingData = LogicDataTables.GetBuildingByName(gearUpBuilding, this);
            }

            this.m_isClockTower = this.GetName().Equals("BB Clock Tower") || this.GetName().Equals("Clock Tower");
            this.m_isFlamer = this.GetName().Equals("BB Roaster") || this.GetName().Equals("Flamer");
            this.m_isBarrackVillage2 = this.GetName().Equals("BB Barracks") || this.GetName().Equals("Barrack2");

            this.m_activatedCombatAddBuildingClassData = LogicDataTables.GetBuildingClassByName(this.GetValue("ActivatedCombatAddBuildingClass", 0), this);
            this.m_spellOnNearbyDamageData = LogicDataTables.GetSpellByName(this.GetValue("SpellOnNearbyDamage", 0), this);
            this.m_defenceTroopDynamic = this.GetBooleanValue("DefenceTroopDynamic", 0);
            this.m_secondaryTroopData = LogicDataTables.GetCharacterByName(this.GetValue("SecondaryTroop", 0), this);
            this.m_spawnTimer = this.GetIntegerValue("SpawnTimer", 0);
            this.m_secondaryTroopAttacker = this.GetIntegerValue("SecondaryTroopAttacker", 0);
            this.m_dieSpellAttacker = this.GetBooleanValue("DieSpellAttacker", 0);
            this.m_specialAbilities = new LogicArrayList<LogicSpecialAbilityData>[this.m_upgradeLevelCount];
            this.m_specialAbilitiesLevel = new LogicArrayList<int>[this.m_upgradeLevelCount];

            for (int i = 0; i < this.m_upgradeLevelCount; i++)
            {
                string specialAbilities = this.GetClampedValue("SpecialAbilities", i);

                if (specialAbilities.Length > 0)
                {
                    this.m_specialAbilities[i] = new LogicArrayList<LogicSpecialAbilityData>();
                    this.m_specialAbilitiesLevel[i] = new LogicArrayList<int>();

                    foreach (string specialAbility in specialAbilities.Split(';'))
                    {
                        this.m_specialAbilities[i].Add(LogicDataTables.GetSpecialAbilityByName(specialAbility, this));
                    }

                    foreach (string specialAbilityLevel in this.GetClampedValue("SpecialAbilitiesLevel", i).Split(';'))
                    {
                        this.m_specialAbilitiesLevel[i].Add(specialAbilityLevel.Length > 0 ? int.Parse(specialAbilityLevel) : 0);
                    }
                }
            }

            this.ParseStatBars();
            this.ParseStatBars(this.GetValue("AltModeStatBars", 0), this.m_altModeStatBars);
        }

        public LogicBuildingClassData GetBuildingClass()
        {
            return this.m_buildingClass;
        }

        public LogicAttackerItemData GetAttackerItemData(int idx)
        {
            return this.m_attackItemData[idx];
        }

        public int GetUpgradeLevelCount()
        {
            return this.m_upgradeLevelCount;
        }

        public int GetConstructionTime(int upgLevel, LogicLevel level, int ignoreBuildingCnt)
        {
            int time = this.m_constructionTimes[upgLevel];

            if (this.m_armySlotType != LogicBuilderBaseArmySlotType.NONE)
            {
                int campCount = level.GetGameObjectManagerAt(1).GetGameObjectCountByData(this);
                LogicGlobals globals = LogicDataTables.GetGlobals();

                time = this.m_armySlotType == LogicBuilderBaseArmySlotType.NORMAL
                    ? globals.GetVillage2HousingBuildingTime(campCount - ignoreBuildingCnt)
                    : globals.GetReinforcementCampBuildingTime(campCount - ignoreBuildingCnt);
            }

            return LogicGamePlayUtil.CalcBuildingTimeWithDiscounts(time, level, this, upgLevel);
        }

        public bool IsTownHall()
        {
            return this.m_buildingClass.IsTownHall();
        }

        public bool IsTownHallVillage2()
        {
            return this.m_buildingClass.IsTownHall2() && this.GetStage() == 0;
        }

        public bool IsOutpost()
        {
            return this.m_buildingClass.IsTownHall2() && this.GetStage() > 0;
        }

        public bool IsDefenseForBuildingLimits()
        {
            return this.m_shopBuildingClass.IsShopCategoryDefense() && !this.m_shopBuildingClass.IsWall();
        }

        public bool IsWorkerBuilding()
        {
            return this.m_buildingClass.IsWorker();
        }

        public bool IsWall()
        {
            return this.m_buildingClass.IsWall();
        }

        public bool IsDefenseShopClass()
        {
            return this.m_buildingClass.IsShopCategoryDefense();
        }

        public bool IsAllianceCastle()
        {
            return this.m_bunker;
        }

        public bool IsLaboratory()
        {
            return this.m_upgradesUnits;
        }

        public LogicArrayList<LogicMergeRequirement> GetMergeRequirements()
        {
            return this.m_mergeRequirements;
        }

        public LogicMergeRequirement GetMergeRequirements(int upgradeLevel)
        {
            for (int i = 0; i < this.m_mergeRequirements.Size(); i++)
            {
                if (this.m_mergeRequirements[i].GetUpgradeLevel() == upgradeLevel)
                {
                    return this.m_mergeRequirements[i];
                }
            }

            return null;
        }

        public LogicBoosterData GetStartUpgradeBooster()
        {
            return this.IsWall() ? LogicDataTables.GetUpgradeWallBoosterData() : LogicGamePlayUtil.GetUpgradeBoosterData(this);
        }

        public int GetStartUpgradeBoosterCost(int index)
        {
            return this.m_startUpgradeBoosterCost[index];
        }

        public bool HasUpgradeTasks()
        {
            return this.m_upgradeTasks;
        }

        public int GetRequiredTasksForLevel(int upgLevel)
        {
            return this.m_upgradeTasks && upgLevel >= 0 && upgLevel < this.m_upgradeLevelCount ? this.m_upgradeTasksRequired[upgLevel] : 0;
        }

        public LogicMiniLevelData GetMiniLevelData()
        {
            return this.m_miniLevelData;
        }

        public int GetHealthRecoveryPercent(int upgLevel)
        {
            return this.m_healthRecoveryPercent != null && upgLevel >= 0 ? this.m_healthRecoveryPercent[LogicMath.Min(upgLevel, this.m_upgradeLevelCount - 1)] : 0;
        }

        public string GetExportName(int upgLevel, bool npc, bool alternate)
        {
            return (alternate ? this.m_alternateExportName : npc ? this.m_exportNameNpc : this.m_exportName)[upgLevel];
        }

        public string GetExportNameUpgrading(int upgLevel, bool alternate)
        {
            return (alternate ? this.m_alternateUpgradeExportName : this.m_exportNameUpgrading)[upgLevel];
        }

        public string GetExportNameBuildAnim(int upgLevel)
        {
            return this.m_exportNameBuildAnim[upgLevel].Length > 0 ? this.m_exportNameBuildAnim[upgLevel] : this.m_exportNameBuildAnim[0];
        }

        public string GetExportNameTriggered(int upgLevel)
        {
            return this.m_exportNameTriggered[upgLevel];
        }

        public string GetExportNameDamaged(int upgLevel)
        {
            return this.m_exportNameDamaged[upgLevel];
        }

        public bool HasWallCornerPieces(int upgLevel)
        {
            return this.GetWallCornerType(upgLevel) != 0;
        }

        public int GetWallCornerType(int upgLevel)
        {
            return upgLevel >= 0 && upgLevel < this.m_wallCornerType.Length ? this.m_wallCornerType[upgLevel] : 0;
        }

        public LogicWeaponData GetWeaponData(int upgLevel)
        {
            return this.m_weaponData[upgLevel];
        }

        public LogicWeaponData GetDefaultWeaponMode()
        {
            return this.m_unlockWeaponMode[0];
        }

        public LogicWeaponData GetUnlockedWeaponMode(int upgLevel)
        {
            return this.m_unlockWeaponMode[upgLevel];
        }

        public LogicBuildingPartLayoutData GetPartsLayout()
        {
            return this.m_partsLayout;
        }

        public LogicBuildingPartLayoutData GetUnoccupiedPartsLayout()
        {
            return this.m_unoccupiedPartsLayout;
        }

        public bool IsSeasonalDefense()
        {
            return this.m_seasonalDefense;
        }

        public bool IsBlacksmith()
        {
            return this.m_blacksmith;
        }

        public bool IsHeroTavern()
        {
            return this.m_heroTavern;
        }

        public bool IsPetShop()
        {
            return this.m_upgradesPets;
        }

        // 0 none, 1 hut, 2 master builder, 3 outpost, 4 sixth builder.
        public int GetWorkerType()
        {
            if (this.m_buildingClass.IsWorker())
            {
                return this.GetGlobalID() == 1000064 ? 4 : 1;
            }

            if (this.m_buildingClass.IsTownHall2())
            {
                return this.GetStage() == 0 ? 2 : this.GetStage() > 0 ? 3 : 0;
            }

            return 0;
        }

        public bool IsLocked()
        {
            return this.m_locked;
        }

        public bool IsClockTower()
        {
            return this.m_isClockTower;
        }

        public bool IsFlamer()
        {
            return this.m_isFlamer;
        }

        public bool IsBarrackVillage2()
        {
            return this.m_isBarrackVillage2;
        }

        public int GetUnitStorageCapacity(int level)
        {
            return this.m_housingSpace[level];
        }

        public bool HasCombatStorageCapacity(int level)
        {
            return this.m_housingSpace[level] > 0 || this.m_housingSpaceAlt[level] > 0 || this.m_housingSpaceSiege[level] > 0;
        }

        // 0 troops, 1 spells, 3 siege machines.
        public int GetCombatStorageCapacity(int level, int combatItemType)
        {
            switch (combatItemType)
            {
                case 1:
                    return this.m_housingSpaceAlt[level];
                case 3:
                    return this.m_housingSpaceSiege[level];
                default:
                    return this.m_housingSpace[level];
            }
        }

        public int GetAltUnitStorageCapacity(int level)
        {
            return this.m_housingSpaceAlt[level];
        }

        public LogicResourceData GetGearUpResource()
        {
            return this.m_gearUpResourceData;
        }

        public LogicResourceData GetBuildResource(int idx)
        {
            return this.m_buildResourceData[idx];
        }

        public LogicResourceData GetAltBuildResource(int idx)
        {
            return this.m_altBuildResourceData[idx];
        }

        public LogicResourceData GetProduceResource()
        {
            return this.m_produceResourceData;
        }

        public LogicHeroData GetHeroData()
        {
            return this.m_heroData;
        }

        public LogicBuildingData GetGearUpBuildingData()
        {
            return this.m_gearUpBuildingData;
        }

        public LogicSpellData GetAreaOfEffectSpell()
        {
            return this.m_areaOfEffectSpellData;
        }

        public LogicSpellData GetAltAreaOfEffectSpell()
        {
            return this.m_alternativeAreaOfEffectSpellData;
        }

        public int GetBuildCost(int index, LogicLevel level)
        {
            if (index >= this.GetUpgradeLevelCount())
            {
                return 0;
            }

            if (this.IsCapitalObject())
            {
                LogicCapitalDistrictData districtData = level?.GetCapitalDistrict();
                return districtData != null && this.m_buildingClass.IsWall() ? this.m_buildCost[index] * districtData.GetWallCostMultiplier() : this.m_buildCost[index];
            }

            if (this.m_armySlotType == LogicBuilderBaseArmySlotType.NONE)
            {
                if (this == LogicDataTables.GetWorkerData() && index == 0)
                {
                    return LogicDataTables.GetGlobals().GetWorkerCost(level);
                }

                return LogicGamePlayUtil.CalcBuildingCostWithDiscounts(this.m_buildCost[index], level, this, index);
            }

            int campCount = level.GetGameObjectManagerAt(1).GetGameObjectCountByData(this);
            LogicGlobals globals = LogicDataTables.GetGlobals();

            return LogicGamePlayUtil.CalcBuildingCostWithDiscounts(
                this.m_armySlotType == LogicBuilderBaseArmySlotType.NORMAL ? globals.GetVillage2HousingCost(campCount) : globals.GetReinforcementCampCost(campCount), level, this, index);
        }

        public int GetRequiredTownHallLevel(int index)
        {
            if (index < 0)
            {
                return 0;
            }

            if (index != 0 || LogicDataTables.GetTownHallLevelCount() < 1)
            {
                return this.m_townHallLevel[index];
            }

            for (int i = 0; i < LogicDataTables.GetTownHallLevelCount(); i++)
            {
                LogicTownhallLevelData townHallLevel = LogicDataTables.GetTownHallLevel(i);

                if (townHallLevel.GetUnlockedBuildingCount(this) > 0)
                {
                    return i;
                }
            }

            return this.m_townHallLevel[index];
        }

        public int GetWidth()
        {
            return this.m_width;
        }

        public int GetHeight()
        {
            return this.m_height;
        }

        public override int GetImmunityType()
        {
            if (this.m_buildingClass.IsWall())
            {
                return 16;
            }

            if (this.m_bunker || this.m_buildingClass.IsTownHall() || this.m_buildingClass.IsTownHall2() && this.GetStage() >= 0)
            {
                return 4;
            }

            return this.StoresResources() && !this.IsBlacksmith() ? 8 : 32;
        }

        public bool StoresResources()
        {
            LogicArrayList<int> storeCount = this.m_storedResourceCounts[0];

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
            return this.m_storedResourceCounts[upgLevel][LogicDataTables.GetGoldData().GetInstanceID()];
        }

        public int GetMaxStoredElixir(int upgLevel)
        {
            return this.m_storedResourceCounts[upgLevel][LogicDataTables.GetElixirData().GetInstanceID()];
        }

        public int GetMaxStoredDarkElixir(int upgLevel)
        {
            return this.m_storedResourceCounts[upgLevel][LogicDataTables.GetDarkElixirData().GetInstanceID()];
        }

        public int GetMaxUpgradeLevelForTownHallLevel(int townHallLevel)
        {
            int count = this.m_upgradeLevelCount;

            while (count > 0)
            {
                if (this.GetRequiredTownHallLevel(--count) <= townHallLevel)
                {
                    return count;
                }
            }

            return -1;
        }

        public int GetMinUpgradeLevelForGearUp()
        {
            int count = this.m_upgradeLevelCount;

            for (int i = 0; i < count; i++)
            {
                if (this.m_gearUpCost[i] > 0)
                {
                    return i;
                }
            }

            return -1;
        }

        public LogicArrayList<int> GetMaxStoredResourceCounts(int idx)
        {
            return this.m_storedResourceCounts[idx];
        }

        public LogicArrayList<int> GetMaxPercentageStoredResourceCounts(int idx)
        {
            return this.m_percentageStoredResourceCounts[idx];
        }

        public int GetResourcePer100Hours(int index)
        {
            return this.m_resourcePer100Hours[index];
        }

        public int GetResourceMax(int index)
        {
            return this.m_resourceMax[index];
        }

        public int GetResourceIconLimit(int index)
        {
            return this.m_resourceIconLimit[index];
        }

        public int GetBoostCost(int index)
        {
            return this.m_boostCost[index];
        }

        public int GetHitpoints(int index)
        {
            return this.m_hitpoints[index];
        }

        public int GetRegenerationTime(int index)
        {
            return this.m_regenTime[index];
        }

        public int GetAmmoCost(int index, int count)
        {
            if (count < 1)
            {
                return 0;
            }

            return LogicMath.Max(this.m_ammoCost[index] * count / this.m_attackItemData[index].GetAmmoCount(), 1);
        }

        public LogicResourceData GetAmmoResourceData(int idx)
        {
            return this.m_ammoResourceData[idx];
        }

        public int GetAmountCanBeUpgraded(int index)
        {
            return this.m_amountCanBeUpgraded[index];
        }

        public int GetGearUpCost(int index, LogicLevel level)
        {
            return LogicGamePlayUtil.CalcBuildingCostWithDiscounts(this.m_gearUpCost[index], level, null, 0);
        }

        public int GetGearUpTime(int index, LogicLevel level)
        {
            return LogicGamePlayUtil.CalcBuildingTimeWithDiscounts(this.m_gearUpTime[index], level, null, 0);
        }

        public string GetExportNameNpc()
        {
            return this.m_exportNameNpc[0];
        }

        public string GetExportNameConstruction()
        {
            return this.m_exportNameConstruction;
        }

        public string GetExportNameLocked()
        {
            return this.m_exportNameLocked;
        }

        public bool IsLootOnDestruction()
        {
            return this.m_lootOnDestruction;
        }

        public LogicBuilderBaseArmySlotType GetArmySlotType()
        {
            return this.m_armySlotType;
        }

        public bool IsFreeBoost()
        {
            return this.m_freeBoost;
        }

        public int GetChainAttackDistance()
        {
            return this.m_chainAttackDistance;
        }

        public int GetBuildingW()
        {
            return this.m_buildingW;
        }

        public int GetBuildingH()
        {
            return this.m_buildingH;
        }

        public int GetBaseGfx()
        {
            return this.m_baseGfx;
        }

        public LogicEffectData GetLoadAmmoEffect()
        {
            return this.m_loadAmmoEffect;
        }

        public LogicEffectData GetNoAmmoEffect()
        {
            return this.m_noAmmoEffect;
        }

        public LogicEffectData GetToggleAttackModeEffect()
        {
            return this.m_toggleAttackModeEffect;
        }

        public LogicEffectData GetPickUpEffect()
        {
            return this.m_pickUpEffect;
        }

        public LogicEffectData GetPlacingEffect()
        {
            return this.m_placingEffect;
        }

        public int GetStartingHomeCount()
        {
            return this.m_startingHomeCount;
        }

        public bool IsHidden()
        {
            return this.m_hidden;
        }

        public int GetTriggerRadius()
        {
            return this.m_triggerRadius;
        }

        public LogicEffectData GetAppearEffect()
        {
            return this.m_appearEffect[0];
        }

        public bool IsForgesSpells()
        {
            return this.m_forgesSpells;
        }

        public bool IsForgesMiniSpells()
        {
            return this.m_forgesMiniSpells;
        }

        public int GetAimRotateStep()
        {
            return this.m_aimRotateStep;
        }

        public int GetTurnSpeed()
        {
            return this.m_turnSpeed;
        }

        public bool IsNeedsAim()
        {
            return this.m_needsAim;
        }

        public string GetExportNameBeamStart()
        {
            return this.m_exportNameBeamStart;
        }

        public string GetExportNameBeamEnd()
        {
            return this.m_exportNameBeamEnd;
        }

        public bool GetShareHeroCombatData()
        {
            return this.m_shareHeroCombatData;
        }

        public int GetDieDamageRadius()
        {
            return this.m_dieDamageRadius;
        }

        public LogicEffectData GetDieDamageEffect(int upgLevel = 0)
        {
            return this.m_dieDamageEffect[upgLevel];
        }

        public int GetDieDamage(int upgLevel)
        {
            return LogicGamePlayUtil.DPSToSingleHit(this.m_dieDamage[upgLevel], 1000);
        }

        public int GetDieDamageDelay()
        {
            return this.m_dieDamageDelay;
        }

        public int GetRedMul()
        {
            return this.m_redMul;
        }

        public int GetGreenMul()
        {
            return this.m_greenMul;
        }

        public int GetBlueMul()
        {
            return this.m_blueMul;
        }

        public LogicCharacterData GetDefenceTroopCharacter(int upgLevel)
        {
            return this.m_defenceTroopCharacter[upgLevel];
        }

        public LogicCharacterData GetDefenceTroopCharacter2(int upgLevel)
        {
            return this.m_defenceTroopCharacter2[upgLevel];
        }

        public int GetDefenceTroopCount(int upgLevel)
        {
            return this.m_defenceTroopCount[upgLevel];
        }

        public int GetDefenceTroopLevel(int upgLevel)
        {
            return this.m_defenceTroopLevel[upgLevel];
        }

        public bool IsSelfAsAoeCenter()
        {
            return this.m_selfAsAoeCenter;
        }

        public int GetNewTargetAttackDelay()
        {
            return this.m_newTargetAttackDelay;
        }

        public int GetGearUpLevelRequirement()
        {
            return this.m_gearUpLevelRequirement;
        }

        public int GetProducesUnitsOfType()
        {
            return this.m_producesUnitsOfType;
        }

        public int GetUnitProductionType()
        {
            switch (this.m_producesUnitsOfType)
            {
                case 1:
                case 2:
                case 4:
                    return this.m_forgesSpells ? LogicCombatItemData.COMBAT_ITEM_TYPE_SPELL : LogicCombatItemData.COMBAT_ITEM_TYPE_CHARACTER;
                case 3:
                    return LogicCombatItemData.COMBAT_ITEM_TYPE_SIEGE_MACHINE;
                default:
                    return -1;
            }
        }

        public bool IsHeroBarrack()
        {
            return this.m_isHeroBarrack;
        }

        public bool IsRed()
        {
            return this.m_isRed;
        }

        public int GetUnitProduction(int index)
        {
            return this.m_unitProduction[index];
        }

        public int GetStrengthWeight(int index)
        {
            return this.m_strengthWeight[index];
        }

        public int GetDestructionXP(int index)
        {
            return this.m_destructionXP[index];
        }

        public LogicBuildingClassData GetSecondaryTargetingClass()
        {
            return this.m_secondaryTargetingClass;
        }

        public LogicBuildingClassData GetShopBuildingClass()
        {
            return this.m_shopBuildingClass;
        }

        public LogicBuildingClassData GetActivatedCombatAddBuildingClass()
        {
            return this.m_activatedCombatAddBuildingClassData;
        }

        public LogicSpellData GetSpellOnNearbyDamage()
        {
            return this.m_spellOnNearbyDamageData;
        }

        public bool GetDefenceTroopDynamic()
        {
            return this.m_defenceTroopDynamic;
        }

        public int GetDefenderCount(int upgLevel)
        {
            return this.m_defenderCount[upgLevel];
        }

        public int GetDefenderZ(int upgLevel)
        {
            return this.m_defenderZ[upgLevel];
        }

        public int GetAltDefenderZ(int upgLevel)
        {
            return this.m_altDefenderZ[upgLevel];
        }

        public int GetSecondaryTroopCnt(int upgLevel)
        {
            return this.m_secondaryTroopCnt[upgLevel];
        }

        public int GetSecondaryTroopLvl(int upgLevel)
        {
            return this.m_secondaryTroopLvl[upgLevel];
        }

        public int GetLoot(int upgLevel)
        {
            return this.m_loot[upgLevel];
        }

        public int GetReward(int upgLevel)
        {
            return this.m_reward[upgLevel];
        }

        public LogicCharacterData GetSecondaryTroop()
        {
            return this.m_secondaryTroopData;
        }

        public int GetSpawnTimer()
        {
            return this.m_spawnTimer;
        }

        public int GetSecondaryTroopAttacker()
        {
            return this.m_secondaryTroopAttacker;
        }

        public bool GetDieSpellAttacker()
        {
            return this.m_dieSpellAttacker;
        }

        public LogicArrayList<LogicSpecialAbilityData> GetSpecialAbilities(int upgLevel)
        {
            return this.m_specialAbilities[upgLevel];
        }

        public LogicArrayList<int> GetSpecialAbilitiesLevel(int upgLevel)
        {
            return this.m_specialAbilitiesLevel[upgLevel];
        }

        public bool HasSpecialAbilities(int upgLevel)
        {
            LogicArrayList<int> levels = this.m_specialAbilitiesLevel[upgLevel];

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

        public string GetEarlyExportName() => GetValue("EarlyExportName", 0);
        public int GetEarlyExportNameMaxTownHall() => GetIntegerValue("EarlyExportNameMaxTownHall", 0);
        public bool GetAreEdgesUnpassableByVillagers(int index) => GetClampedBooleanValue("AreEdgesUnpassableByVillagers", index);
        public int GetAltCoolDownOverride() => GetIntegerValue("AltCoolDownOverride", 0);
        public bool GetHousesGuardians(int index) => GetClampedBooleanValue("HousesGuardians", index);
        public int GetStartUpgradeBoosterCostDivisor(int index) => LogicMath.Max(GetClampedIntegerValue("StartUpgradeBoosterCostDivisor", index), 0);
        public bool GetRandomizeTarget() => GetBooleanValue("RandomizeTarget", 0);
        public string GetPreviewScenarioUpgradePreview(int index) => GetClampedValue("PreviewScenarioUpgradePreview", index);
        public string GetPreviewScenarioUpgrading(int index) => GetClampedValue("PreviewScenarioUpgrading", index);
        public string GetAnimation(int index) => GetClampedValue("Animation", index);
        public bool GetUseBattleIdleAnimation() => GetBooleanValue("UseBattleIdleAnimation", 0);
        public string GetSkin() => GetValue("Skin", 0);
        public bool GetTargetingImmunitySiegeMachines() => GetBooleanValue("TargetingImmunitySiegeMachines", 0);
        public bool GetTargetingImmunityHeroes() => GetBooleanValue("TargetingImmunityHeroes", 0);
        public bool GetTargetingImmunityOtherCharacters() => GetBooleanValue("TargetingImmunityOtherCharacters", 0);
        public bool GetTargetingImmunityTH_CC() => GetBooleanValue("TargetingImmunityTH_CC", 0);
        public bool GetTargetingImmunityStorages() => GetBooleanValue("TargetingImmunityStorages", 0);
        public bool GetTargetingImmunityWalls() => GetBooleanValue("TargetingImmunityWalls", 0);
        public bool GetTargetingImmunityOtherBuildings() => GetBooleanValue("TargetingImmunityOtherBuildings", 0);
        public bool GetTargetingImmunityTotems(int index) => GetClampedBooleanValue("TargetingImmunityTotems", index);
        public int GetOffsetX() => GetIntegerValue("OffsetX", 0);
        public int GetOffsetY() => GetIntegerValue("OffsetY", 0);
        public int GetDirectionOffset() => GetIntegerValue("DirectionOffset", 0);
        public string GetExportNameBaseUpgrading(int index) => GetClampedValue("ExportNameBaseUpgrading", index);
        public bool GetAnimateTurretExcludeAmmo() => GetBooleanValue("AnimateTurretExcludeAmmo", 0);
        public string GetCombatActiveLoopEffect() => GetValue("CombatActiveLoopEffect", 0);
        public bool GetReflectsDamage() => GetBooleanValue("ReflectsDamage", 0);
    }
}