namespace Supercell.Magic.Logic.Data
{
    using System;
    using Supercell.Magic.Logic.Util;
    using Supercell.Magic.Titan.CSV;
    using Supercell.Magic.Titan.Debug;
    using Supercell.Magic.Titan.Math;
    using Supercell.Magic.Titan.Util;

    public class LogicCharacterData : LogicCombatItemData
    {
        public const int SPECIAL_ABILITY_TYPE_SPECIAL_PROJECTILE = 0;
        public const int SPECIAL_ABILITY_TYPE_RAGE_ALONE = 1;
        public const int SPECIAL_ABILITY_TYPE_POISON_TARGET = 2;
        public const int SPECIAL_ABILITY_TYPE_SHOOT_PROJECTILES_ON_DEATH = 3;
        public const int SPECIAL_ABILITY_TYPE_PHOENIX_EGG = 4;
        public const int SPECIAL_ABILITY_TYPE_STUN_TARGET_ON_SURFACING = 5;

        private LogicCharacterData m_secondaryTroopData;
        private LogicCharacterData m_mergeToCharacterData;
        private LogicSpellData m_specialAbilitySpellData;
        private LogicObstacleData m_tombstoneData;
        private LogicEffectData m_moveStartsEffect;

        private string[] m_animation;
        private LogicEffectData[] m_deployEffect2;
        private LogicEffectData[] m_undergroundEffect;
        private LogicEffectData[] m_underwaterEffect;
        private LogicEffectData[] m_movingEffect;
        private LogicData[] m_previewScenario;
        private LogicData[] m_altPreviewScenario;

        private LogicEffectData[] m_specialAbilityEffectData;
        private LogicEffectData[] m_deployEffectData;
        private LogicEffectData[] m_dieEffectData;
        private LogicEffectData[] m_dieEffect2Data;
        private LogicEffectData[] m_dieDamageEffectData;
        private LogicSpellData[] m_auraSpellData;
        private LogicSpellData[] m_retributionSpellData;

        private bool m_flying;
        private bool m_jumper;
        private bool m_isUnderground;
        private bool m_isSecondaryTroop;
        private bool m_guardian;
        private bool m_ignoreDamageOnlyBoosts;
        private bool m_attackMultipleBuildings;
        private int m_itemSlotCount;
        private LogicSkinData m_defaultSkin;
        private LogicArrayList<LogicData> m_defaultItems;
        private LogicSquadData m_squad;
        private bool m_balloonGoblin;
        private bool m_randomizeSecSpawnDist;
        private bool m_smoothJump;
        private bool m_scaleByTH;
        private bool m_triggersTraps;
        private bool m_boostedIfAlone;
        private bool m_cantBeEjected;
        private bool m_totem;
        private bool m_pickNewTargetAfterPushback;

        private int m_speed;
        private int m_pushbackSpeed;
        private int m_hitEffectOffset;
        private int m_targetedEffectOffset;
        private int m_specialAbilityType;
        private int m_unlockedBarrackLevel;
        private int m_dieDamageRadius;
        private int m_dieDamageDelay;
        private int m_secondarySpawnDistance;
        private int m_secondarySpawnOffset;
        private int m_maxTrainingCount;
        private int m_movementOffsetAmount;
        private int m_movementOffsetSpeed;
        private int m_spawnIdle;
        private int m_autoMergeDistance;
        private int m_autoMergeGroupSize;
        private int m_invisibilityRadius;
        private int m_healthReductionPerSecond;
        private int m_friendlyGroupWeight;
        private int m_enemyGroupWeight;
        private int m_chainShootingDistance;
        private int m_boostRadius;
        private int m_boostDamagePerfect;
        private int m_boostAttackSpeed;
        private int m_loseHpPerTick;
        private int m_loseHpInterval;

        protected int[] m_hitpoints;
        protected int[] m_unitsInCamp;
        protected int[] m_strengthWeight;
        protected int[] m_specialAbilityLevel;
        protected int[] m_specialAbilityAttribute;
        protected int[] m_specialAbilityAttribute2;
        protected int[] m_specialAbilityAttribute3;

        private int[] m_secondaryTroopCount;
        private int[] m_attackCount;
        private int[] m_abilityAttackCount;
        private int[] m_dieDamage;
        private int[] m_scale;
        private int[] m_auraSpellLevel;
        private int[] m_retributionSpellLevel;
        private int[] m_retributionSpellTriggerHealth;

        private string m_specialAbilityIcon;
        private string m_specialAbilityHideClipName;
        private string m_customDefenderIcon;
        private int m_jumpHeightPercent;

        private string m_specialAbilityName;
        private string m_specialAbilityInfo;
        private string m_bigPictureSWF;
        private string m_auraTID;
        private string m_auraDescTID;
        private string m_auraBigPictureExportName;

        protected LogicAttackerItemData[] m_attackerItemData;

        private int[] m_defenseBonus;
        private LogicEffectData m_spawnWhenDamagedEffectData;
        private bool m_noDieDamageForSuicide;
        private bool m_dontSpawnSecondaryWhenEjected;
        private bool m_noClipping;
        private int m_pushbackAfterHit;
        private LogicEffectData m_loseHpEffectData;
        private LogicData m_preferredMovementTargetData;
        private bool m_avoidNoiseInAttackPositionSelection;
        private LogicCharacterData m_defensiveTroopData;
        private int m_wallMovementCost;
        private int m_bunkerDegenerationTime;
        private int m_bunkerSpawnDist;
        private int m_spawnWhenDamaged;
        private int m_spawnWhenDamagedFlag;
        private int m_darkCrownHousing;
        private bool m_carryOverToNextStage;
        private bool m_forceRetaliation;
        private int m_deathShowTimeMS;
        private LogicCharacterData[] m_evolveToCharacterData;
        private LogicEffectData[] m_evolveEffectData;
        private int[] m_evolveOnDamageDealt;
        private int[] m_evolveTime;
        private LogicArrayList<LogicSpecialAbilityData>[] m_specialAbilities;
        private LogicArrayList<int>[] m_specialAbilitiesLevel;
        private LogicArrayList<LogicCharacterData> m_bunkerTroops;
        private int[][] m_bunkerTroopCount;
        private bool m_goblinDragonOrGiantPekka;
        private bool m_doesNotOpenCC;
        private bool m_partyCharacter;

        public LogicCharacterData(CSVRow row, LogicDataTable table) : base(row, table)
        {
        }

        public override void CreateReferences()
        {
            base.CreateReferences();

            int upgradeLevelCount = this.GetUpgradeLevelCount();

            this.m_attackerItemData = new LogicAttackerItemData[upgradeLevelCount];
            this.m_specialAbilityEffectData = new LogicEffectData[upgradeLevelCount];
            this.m_auraSpellData = new LogicSpellData[upgradeLevelCount];
            this.m_retributionSpellData = new LogicSpellData[upgradeLevelCount];
            this.m_deployEffectData = new LogicEffectData[upgradeLevelCount];
            this.m_dieEffectData = new LogicEffectData[upgradeLevelCount];
            this.m_dieEffect2Data = new LogicEffectData[upgradeLevelCount];
            this.m_dieDamageEffectData = new LogicEffectData[upgradeLevelCount];

            this.m_hitpoints = new int[upgradeLevelCount];
            this.m_secondaryTroopCount = new int[upgradeLevelCount];
            this.m_unitsInCamp = new int[upgradeLevelCount];
            this.m_strengthWeight = new int[upgradeLevelCount];
            this.m_animation = new string[upgradeLevelCount];
            this.m_deployEffect2 = new LogicEffectData[upgradeLevelCount];
            this.m_undergroundEffect = new LogicEffectData[upgradeLevelCount];
            this.m_underwaterEffect = new LogicEffectData[upgradeLevelCount];
            this.m_movingEffect = new LogicEffectData[upgradeLevelCount];
            this.m_previewScenario = new LogicData[upgradeLevelCount];
            this.m_altPreviewScenario = new LogicData[upgradeLevelCount];

            this.m_specialAbilityLevel = new int[upgradeLevelCount];
            this.m_specialAbilityAttribute = new int[upgradeLevelCount];
            this.m_specialAbilityAttribute2 = new int[upgradeLevelCount];
            this.m_specialAbilityAttribute3 = new int[upgradeLevelCount];
            this.m_scale = new int[upgradeLevelCount];
            this.m_attackCount = new int[upgradeLevelCount];
            this.m_abilityAttackCount = new int[upgradeLevelCount];
            this.m_dieDamage = new int[upgradeLevelCount];
            this.m_auraSpellLevel = new int[upgradeLevelCount];
            this.m_retributionSpellLevel = new int[upgradeLevelCount];
            this.m_retributionSpellTriggerHealth = new int[upgradeLevelCount];

            this.m_defenseBonus = new int[upgradeLevelCount];
            this.m_evolveToCharacterData = new LogicCharacterData[upgradeLevelCount];
            this.m_evolveEffectData = new LogicEffectData[upgradeLevelCount];
            this.m_evolveOnDamageDealt = new int[upgradeLevelCount];
            this.m_evolveTime = new int[upgradeLevelCount];
            this.m_specialAbilities = new LogicArrayList<LogicSpecialAbilityData>[upgradeLevelCount];
            this.m_specialAbilitiesLevel = new LogicArrayList<int>[upgradeLevelCount];

            int previewCount = this.GetArraySize("PreviewScenario");
            int altPreviewCount = this.GetArraySize("AltPreviewScenario");

            // The v17 tables count the aura level from 0.
            int firstAuraSpellLevel = this.HasColumn("SpecialAbilityEffect") ? 0 : 1;

            for (int i = 0; i < this.m_hitpoints.Length; i++)
            {
                this.m_attackerItemData[i] = new LogicAttackerItemData();
                this.m_attackerItemData[i].CreateReferences(this.m_row, this, i);

                this.m_animation[i] = this.GetClampedValue("Animation", i);
                this.m_deployEffect2[i] = LogicDataTables.GetEffectByName(this.GetClampedValue("DeployEffect2", i), this);
                this.m_undergroundEffect[i] = LogicDataTables.GetEffectByName(this.GetClampedValue("UndergroundEffect", i), this);
                this.m_underwaterEffect[i] = LogicDataTables.GetEffectByName(this.GetClampedValue("UnderwaterEffect", i), this);
                this.m_movingEffect[i] = LogicDataTables.GetEffectByName(this.GetClampedValue("MovingEffect", i), this);

                string previewScenario = i < previewCount ? this.GetValue("PreviewScenario", i) : string.Empty;
                this.m_previewScenario[i] = previewScenario.Length > 0
                    ? LogicDataTables.GetPreviewScenarioByName(previewScenario, this)
                    : i > 0 ? this.m_previewScenario[i - 1] : null;

                string altPreviewScenario = i < altPreviewCount ? this.GetValue("AltPreviewScenario", i) : string.Empty;
                this.m_altPreviewScenario[i] = altPreviewScenario.Length > 0
                    ? LogicDataTables.GetPreviewScenarioByName(altPreviewScenario, this)
                    : i > 0 ? this.m_altPreviewScenario[i - 1] : null;

                this.m_hitpoints[i] = this.GetClampedIntegerValue("Hitpoints", i);
                this.m_secondaryTroopCount[i] = this.GetClampedIntegerValue("SecondaryTroopCnt", i);
                this.m_unitsInCamp[i] = this.GetClampedIntegerValue("UnitsInCamp", i);
                this.m_specialAbilityLevel[i] = this.GetClampedIntegerValue("SpecialAbilityLevel", i);
                this.m_specialAbilityEffectData[i] = LogicDataTables.GetEffectByName(this.GetClampedValue("SpecialAbilityEffect", i), this);
                this.m_deployEffectData[i] = LogicDataTables.GetEffectByName(this.GetClampedValue("DeployEffect", i), this);
                this.m_dieEffectData[i] = LogicDataTables.GetEffectByName(this.GetClampedValue("DieEffect", i), this);
                this.m_dieEffect2Data[i] = LogicDataTables.GetEffectByName(this.GetClampedValue("DieEffect2", i), this);
                this.m_dieDamageEffectData[i] = LogicDataTables.GetEffectByName(this.GetClampedValue("DieDamageEffect", i), this);
                this.m_attackCount[i] = this.GetClampedIntegerValue("AttackCount", i);
                this.m_abilityAttackCount[i] = this.GetClampedIntegerValue("AbilityAttackCount", i);
                this.m_dieDamage[i] = this.GetClampedIntegerValue("DieDamage", i);
                this.m_strengthWeight[i] = this.GetClampedIntegerValue("StrengthWeight", i);
                this.m_scale[i] = this.GetClampedIntegerValue("Scale", i);

                if (this.m_scale[i] == 0)
                {
                    this.m_scale[i] = 100;
                }

                this.m_auraSpellData[i] = LogicDataTables.GetSpellByName(this.GetClampedValue("AuraSpell", i), this);
                this.m_auraSpellLevel[i] = this.GetClampedIntegerValue("AuraSpellLevel", i) - firstAuraSpellLevel;
                this.m_retributionSpellData[i] = LogicDataTables.GetSpellByName(this.GetClampedValue("RetributionSpell", i), this);
                this.m_retributionSpellLevel[i] = this.GetClampedIntegerValue("RetributionSpellLevel", i);
                this.m_retributionSpellTriggerHealth[i] = this.GetClampedIntegerValue("RetributionSpellTriggerHealth", i);
                this.m_specialAbilityAttribute[i] = this.GetClampedIntegerValue("SpecialAbilityAttribute", i);
                this.m_specialAbilityAttribute2[i] = this.GetClampedIntegerValue("SpecialAbilityAttribute2", i);
                this.m_specialAbilityAttribute3[i] = this.GetClampedIntegerValue("SpecialAbilityAttribute3", i);

                this.m_evolveToCharacterData[i] = LogicDataTables.GetCharacterByName(this.GetClampedValue("EvolveToCharacter", i), this);
                this.m_evolveEffectData[i] = LogicDataTables.GetEffectByName(this.GetClampedValue("EvolveEffect", i), this);
                this.m_evolveOnDamageDealt[i] = this.GetClampedIntegerValue("EvolveOnDamageDealt", i);
                this.m_evolveTime[i] = this.GetClampedIntegerValue("EvolveTime", i);
                this.m_defenseBonus[i] = this.GetClampedIntegerValue("DefenseBonus", i);
                this.LoadSpecialAbilities(i);
            }

            this.m_moveStartsEffect = LogicDataTables.GetEffectByName(this.GetValue("MoveStartsEffect", 0), this);
            this.m_specialAbilityType = this.GetSpecialAbilityTypeFromCSV();

            string specialAbilitySpell = this.GetValue("SpecialAbilitySpell", 0);

            if (specialAbilitySpell.Length > 0)
            {
                this.m_specialAbilitySpellData = LogicDataTables.GetSpellByName(specialAbilitySpell, this);
            }

            this.m_specialAbilityIcon = this.GetValue("SpecialAbilityIcon", 0);
            this.m_specialAbilityHideClipName = this.GetValue("SpecialAbilityHideClipName", 0);
            this.m_customDefenderIcon = this.GetValue("CustomDefenderIcon", 0);
            this.m_jumpHeightPercent = this.GetIntegerValue("JumpHeightPercent", 0);

            if (this.m_jumpHeightPercent == 0)
            {
                this.m_jumpHeightPercent = 100;
            }

            this.m_specialAbilityName = this.GetValue("SpecialAbilityName", 0);
            this.m_specialAbilityInfo = this.GetValue("SpecialAbilityInfo", 0);
            this.m_bigPictureSWF = this.GetValue("BigPictureSWF", 0);
            this.m_dieDamageRadius = (this.GetIntegerValue("DieDamageRadius", 0) << 9) / 100;
            this.m_dieDamageDelay = this.GetIntegerValue("DieDamageDelay", 0);

            if (this.m_dieDamageDelay > 4000)
            {
                Debugger.Warning("m_dieDamageDelay too big");
                this.m_dieDamageDelay = 4000;
            }

            this.m_deathShowTimeMS = this.GetIntegerValue("DeathShowTimeMS", 0);

            if (this.m_deathShowTimeMS == 0)
            {
                this.m_deathShowTimeMS = 5000;
            }

            this.m_secondaryTroopData = LogicDataTables.GetCharacterByName(this.GetValue("SecondaryTroop", 0), this);
            this.m_isSecondaryTroop = this.GetBooleanValue("IsSecondaryTroop", 0);
            this.m_mergeToCharacterData = LogicDataTables.GetCharacterByName(this.GetValue("MergeToCharacter", 0), this);

            if (this.GetName().Equals("MeteoriteGolemSmall"))
            {
                this.m_mergeToCharacterData = LogicDataTables.GetCharacterByName("MeteoriteGolem", this);
            }

            this.m_ignoreDamageOnlyBoosts = this.GetBooleanValue("IgnoreDamageOnlyBoosts", 0);
            this.m_secondarySpawnDistance = (this.GetIntegerValue("SecondarySpawnDist", 0) << 9) / 100;
            this.m_secondarySpawnOffset = (this.GetIntegerValue("SecondarySpawnOffset", 0) << 9) / 100;
            this.m_tombstoneData = LogicDataTables.GetObstacleByName(this.GetValue("TombStone", 0), this);
            this.m_maxTrainingCount = this.GetIntegerValue("MaxTrainingCount", 0);
            this.m_unlockedBarrackLevel = this.GetIntegerValue("BarrackLevel", 0) - 1;
            this.m_flying = this.GetBooleanValue("IsFlying", 0);
            this.m_jumper = this.GetBooleanValue("IsJumper", 0);
            this.m_movementOffsetAmount = this.GetIntegerValue("MovementOffsetAmount", 0);
            this.m_movementOffsetSpeed = this.GetIntegerValue("MovementOffsetSpeed", 0);
            this.m_balloonGoblin = this.GetName().Equals("Balloon Goblin");
            this.m_spawnIdle = this.GetIntegerValue("SpawnIdle", 0);

            this.m_attackMultipleBuildings = this.GetBooleanValue("AttackMultipleBuildings", 0);
            this.m_defaultSkin = (LogicSkinData) LogicDataTables.GetTable(LogicDataType.SKIN).GetDataByName(this.GetValue("DefaultSkin", 0), this);
            this.m_squad = LogicDataTables.GetSquadByName(this.GetValue("Squad", 0), this);
            this.m_itemSlotCount = this.GetIntegerValue("ItemSlotCount", 0);
            this.m_defaultItems = new LogicArrayList<LogicData>();

            foreach (string name in this.GetValue("DefaultItems", 0).Split(';', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries))
            {
                this.m_defaultItems.Add(LogicDataTables.GetTable(LogicDataType.CHARACTER_ITEM).GetDataByName(name, this));
            }

            if (!this.m_attackerItemData[0].IsSelfAsAoeCenter())
            {
                this.m_attackMultipleBuildings = false;
            }

            this.m_speed = (this.GetIntegerValue("Speed", 0) << 9) / 100;
            this.m_pickNewTargetAfterPushback = this.GetBooleanValue("PickNewTargetAfterPushback", 0);
            this.m_pushbackSpeed = this.GetIntegerValue("PushbackSpeed", 0);
            this.m_targetedEffectOffset = (this.GetIntegerValue("TargetedEffectOffset", 0) << 9) / 100;
            this.m_hitEffectOffset = LogicMath.Min(-1414 * this.m_targetedEffectOffset / 1000, 0);
            this.m_randomizeSecSpawnDist = this.GetBooleanValue("RandomizeSecSpawnDist", 0);
            this.m_autoMergeDistance = (this.GetIntegerValue("AutoMergeDistance", 0) << 9) / 100;
            this.m_autoMergeGroupSize = this.GetIntegerValue("AutoMergeGroupSize", 0);
            this.m_invisibilityRadius = (this.GetIntegerValue("InvisibilityRadius", 0) << 9) / 100;
            this.m_healthReductionPerSecond = this.GetIntegerValue("HealthReductionPerSecond", 0);
            this.m_isUnderground = this.GetBooleanValue("IsUnderground", 0);
            this.m_smoothJump = this.GetBooleanValue("SmoothJump", 0);
            this.m_auraTID = this.GetValue("AuraTID", 0);
            this.m_auraDescTID = this.GetValue("AuraDescTID", 0);
            this.m_auraBigPictureExportName = this.GetValue("AuraBigPictureExportName", 0);
            this.m_friendlyGroupWeight = this.GetIntegerValue("FriendlyGroupWeight", 0);
            this.m_enemyGroupWeight = this.GetIntegerValue("EnemyGroupWeight", 0);
            this.m_scaleByTH = this.GetBooleanValue("ScaleByTH", 0);
            this.m_loseHpPerTick = this.GetIntegerValue("LoseHpPerTick", 0);
            this.m_loseHpInterval = this.GetIntegerValue("LoseHpInterval", 0);
            this.m_triggersTraps = this.GetBooleanValue("TriggersTraps", 0);
            this.m_chainShootingDistance = this.GetIntegerValue("ChainShootingDistance", 0);
            this.m_boostedIfAlone = this.GetBooleanValue("BoostedIfAlone", 0);
            this.m_boostRadius = (this.GetIntegerValue("BoostRadius", 0) << 9) / 100;
            this.m_boostDamagePerfect = this.GetIntegerValue("BoostDmgPerfect", 0);
            this.m_boostAttackSpeed = this.GetIntegerValue("BoostAttackSpeed", 0);

            this.m_spawnWhenDamagedEffectData = LogicDataTables.GetEffectByName(this.GetValue("SpawnWhenDamagedEffect", 0), this);
            this.m_noDieDamageForSuicide = this.GetBooleanValue("NoDieDamageForSuicide", 0);
            this.m_dontSpawnSecondaryWhenEjected = this.GetBooleanValue("DontSpawnSecondaryWhenEjected", 0);
            this.m_cantBeEjected = this.GetBooleanValue("CantBeEjected", 0);
            this.m_totem = this.GetBooleanValue("IsTotem", 0);
            this.m_noClipping = this.GetBooleanValue("NoClipping", 0);
            this.m_pushbackAfterHit = this.GetIntegerValue("PushbackAfterHit", 0);
            this.m_loseHpEffectData = LogicDataTables.GetEffectByName(this.GetValue("LoseHpEffect", 0), this);

            string preferredMovementTarget = this.GetValue("PreferredMovementTarget", 0);

            if (preferredMovementTarget.Length > 0)
            {
                this.m_preferredMovementTargetData = (LogicData) LogicDataTables.GetBuildingClassByName(preferredMovementTarget, null) ??
                                                     LogicDataTables.GetBuildingByName(preferredMovementTarget, this);
            }

            this.m_avoidNoiseInAttackPositionSelection = this.GetBooleanValue("AvoidNoiseInAttackPositionSelection", 0);
            this.m_defensiveTroopData = LogicDataTables.GetCharacterByName(this.GetValue("DefensiveTroop", 0), this);
            this.m_wallMovementCost = this.GetIntegerValue("WallMovementCost", 0);
            this.LoadBunkerTroops();
            this.m_spawnWhenDamaged = 100 * this.GetIntegerValue("SpawnWhenDamaged", 0);
            this.m_darkCrownHousing = this.GetValue("DarkCrownHousing", 0).Length != 0 ? this.GetIntegerValue("DarkCrownHousing", 0) : this.GetHousingSpace();
            this.m_spawnWhenDamagedFlag = this.m_spawnWhenDamaged >= 1 ? 1 : 0;
            this.m_carryOverToNextStage = !this.m_isSecondaryTroop || this.GetBooleanValue("CarryOverToNextStage", 0);
            this.m_forceRetaliation = this.GetBooleanValue("ForceRetaliation", 0);
            this.m_goblinDragonOrGiantPekka = this.GetName().Equals("Golden Dragon") || this.GetName().Equals("MOMMA") ||
                                               this.GetName().Equals("GoblinDragon") || this.GetName().Equals("Giant PEKKA");
            this.m_partyCharacter = this.GetName().Contains("Party");
            this.m_doesNotOpenCC = this.GetBooleanValue("DoesNotOpenCC", 0);
            this.ParseStatBars();
        }

        public override void CreateReferences2()
        {
            base.CreateReferences2();

            if (this.m_tombstoneData != null)
            {
                if (!this.m_tombstoneData.IsEnabledInVillageType(this.GetVillageType()))
                {
                    Debugger.Error(string.Format("invalid tombstone for unit '{0}' villageType's do not match", this.GetName()));
                }
            }

            LogicDataTable guardianTable = LogicDataTables.GetTable(LogicDataType.GUARDIAN);

            for (int i = 0; guardianTable != null && i < guardianTable.GetItemCount() && !this.m_guardian; i++)
            {
                LogicGuardianData guardianData = (LogicGuardianData) guardianTable.GetItemAt(i);
                LogicCharacterData[] characters = guardianData.GetCharacters(guardianData.GetLevelCount() - 1);

                for (int j = 0; j < characters.Length && !this.m_guardian; j++)
                {
                    this.m_guardian = characters[j] == this;
                }
            }
        }

        private void LoadSpecialAbilities(int upgLevel)
        {
            string names = this.GetClampedValue("SpecialAbilities", upgLevel);
            string levels = this.GetClampedValue("SpecialAbilitiesLevel", upgLevel);

            if (names.Length > 0)
            {
                string[] nameArray = names.Split(';', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
                string[] levelArray = levels.Split(';', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

                this.m_specialAbilities[upgLevel] = new LogicArrayList<LogicSpecialAbilityData>();
                this.m_specialAbilitiesLevel[upgLevel] = new LogicArrayList<int>();

                for (int i = 0; i < nameArray.Length; i++)
                {
                    this.m_specialAbilities[upgLevel].Add(LogicDataTables.GetSpecialAbilityByName(nameArray[i], this));
                    this.m_specialAbilitiesLevel[upgLevel].Add(LogicStringUtil.ConvertToInt(levelArray[i]));
                }
            }
        }

        private void LoadBunkerTroops()
        {
            this.m_bunkerTroops = new LogicArrayList<LogicCharacterData>();
            this.m_bunkerTroopCount = new int[this.GetArraySize("BunkerTroops")][];

            if (this.m_bunkerTroopCount.Length > 0)
            {
                this.m_bunkerDegenerationTime = this.GetIntegerValue("BunkerDegenerationTime", 0);
                this.m_bunkerSpawnDist = (this.GetIntegerValue("BunkerSpawnDist", 0) << 9) / 100;
            }

            for (int i = 0; i < this.m_bunkerTroopCount.Length; i++)
            {
                this.m_bunkerTroops.Add(LogicDataTables.GetCharacterByName(this.GetValue("BunkerTroops", i), this));
                this.m_bunkerTroopCount[i] = new int[this.GetUpgradeLevelCount()];

                for (int j = 0; j < this.m_bunkerTroopCount[i].Length; j++)
                {
                    this.m_bunkerTroopCount[i][j] = this.GetClampedIntegerValue(string.Format("BunkerTroopCount{0}", i + 1), j);
                }
            }
        }

        private int GetSpecialAbilityTypeFromCSV()
        {
            string name = this.GetValue("SpecialAbilityType", 0);

            if (string.Equals(name, "SpecialProjectile", StringComparison.InvariantCultureIgnoreCase))
            {
                return LogicCharacterData.SPECIAL_ABILITY_TYPE_SPECIAL_PROJECTILE;
            }

            if (string.Equals(name, "RageAlone", StringComparison.InvariantCultureIgnoreCase))
            {
                return LogicCharacterData.SPECIAL_ABILITY_TYPE_RAGE_ALONE;
            }

            if (string.Equals(name, "PoisonTarget", StringComparison.InvariantCultureIgnoreCase))
            {
                return LogicCharacterData.SPECIAL_ABILITY_TYPE_POISON_TARGET;
            }

            if (string.Equals(name, "ShootProjectilesOnDeath", StringComparison.InvariantCultureIgnoreCase))
            {
                return LogicCharacterData.SPECIAL_ABILITY_TYPE_SHOOT_PROJECTILES_ON_DEATH;
            }

            if (string.Equals(name, "PhoenixEgg", StringComparison.InvariantCultureIgnoreCase))
            {
                return LogicCharacterData.SPECIAL_ABILITY_TYPE_PHOENIX_EGG;
            }

            if (string.Equals(name, "StunTargetOnSurfacing", StringComparison.InvariantCultureIgnoreCase))
            {
                return LogicCharacterData.SPECIAL_ABILITY_TYPE_STUN_TARGET_ON_SURFACING;
            }

            return -1;
        }

        public int GetSpecialAbilityType()
        {
            return this.m_specialAbilityType;
        }

        public override int GetRequiredProductionHouseLevel()
        {
            return this.m_unlockedBarrackLevel;
        }

        public LogicAttackerItemData GetAttackerItemData(int idx)
        {
            return this.m_attackerItemData[idx];
        }

        public bool DoesHealing()
        {
            return this.m_attackerItemData[0].GetDamage(0) < 0;
        }

        public bool IsConsideredAttackingUnit(int upgLevel, bool checkSpecialAbilities)
        {
            if (checkSpecialAbilities)
            {
                LogicArrayList<LogicSpecialAbilityData> specialAbilities = this.GetSpecialAbilities(upgLevel);

                for (int i = 0; specialAbilities != null && i < specialAbilities.Size(); i++)
                {
                    if (specialAbilities[i].IsConsideredAttackingAbility(this.GetSpecialAbilitiesLevel(upgLevel)[i] - 1))
                    {
                        return true;
                    }
                }
            }

            return this.m_attackerItemData[upgLevel].GetDamage(0) >= 0 && !this.IsTotem() || this.m_secondaryTroopData != null || this.m_squad != null ||
                   this.GetEvolveToCharacter(upgLevel) != null;
        }

        public override bool IsUnderground()
        {
            return this.m_isUnderground;
        }

        public int GetHitpoints(int index)
        {
            return this.m_hitpoints[index];
        }

        public int GetUnitsInCamp(int index)
        {
            return this.m_unitsInCamp[index];
        }

        public LogicSkinData GetDefaultSkin()
        {
            return this.m_defaultSkin;
        }

        public LogicSquadData GetSquad()
        {
            return this.m_squad;
        }

        public int GetItemSlotCount()
        {
            return this.m_itemSlotCount;
        }

        public LogicArrayList<LogicData> GetDefaultItems()
        {
            return this.m_defaultItems;
        }

        public bool IsSecondaryTroop()
        {
            return this.m_isSecondaryTroop;
        }

        public int GetSpeed()
        {
            return this.m_speed;
        }

        public int GetSpecialAbilityLevel(int upgLevel)
        {
            return this.m_specialAbilityLevel[upgLevel];
        }

        public int GetSpecialAbilityAttribute(int upgLevel)
        {
            return this.m_specialAbilityAttribute[upgLevel];
        }

        public int GetSpecialAbilityAttribute2(int upgLevel)
        {
            return this.m_specialAbilityAttribute2[upgLevel];
        }

        public int GetSpecialAbilityAttribute3(int upgLevel)
        {
            return this.m_specialAbilityAttribute3[upgLevel];
        }

        public int GetAbilityAttackCount(int upgLevel)
        {
            return this.m_abilityAttackCount[upgLevel];
        }

        public bool GetAttackMultipleBuildings()
        {
            return this.m_attackMultipleBuildings;
        }

        public LogicCharacterData GetSecondaryTroop()
        {
            return this.m_secondaryTroopData;
        }

        public LogicSpellData GetSpecialAbilitySpell()
        {
            return this.m_specialAbilitySpellData;
        }

        public LogicObstacleData GetTombstone()
        {
            return this.m_tombstoneData;
        }

        public LogicEffectData GetMoveStartsEffect()
        {
            return this.m_moveStartsEffect;
        }

        public bool GetRandomizeSecSpawnDist()
        {
            return this.m_randomizeSecSpawnDist;
        }

        public bool GetSmoothJump()
        {
            return this.m_smoothJump;
        }

        public bool GetScaleByTH()
        {
            return this.m_scaleByTH;
        }

        public bool GetTriggersTraps()
        {
            return this.m_triggersTraps;
        }

        public bool GetBoostedIfAlone()
        {
            return this.m_boostedIfAlone;
        }

        public bool GetPickNewTargetAfterPushback()
        {
            return this.m_pickNewTargetAfterPushback;
        }

        public int GetPushbackSpeed()
        {
            return this.m_pushbackSpeed;
        }

        public int GetHitEffectOffset()
        {
            return this.m_hitEffectOffset;
        }

        public int GetTargetedEffectOffset()
        {
            return this.m_targetedEffectOffset;
        }

        public int GetDieDamageRadius()
        {
            return this.m_dieDamageRadius;
        }

        public int GetDieDamage(int upgLevel)
        {
            return LogicGamePlayUtil.DPSToSingleHit(this.m_dieDamage[upgLevel], 1000);
        }

        public int GetDieDamageDelay()
        {
            return this.m_dieDamageDelay;
        }

        public LogicEffectData GetDieEffect(int upgLevel)
        {
            return this.m_dieEffectData[upgLevel];
        }

        public LogicEffectData GetDieEffect2(int upgLevel)
        {
            return this.m_dieEffect2Data[upgLevel];
        }

        public LogicEffectData GetSpecialAbilityEffect(int upgLevel)
        {
            return this.m_specialAbilityEffectData[upgLevel];
        }

        public int GetSecondarySpawnDistance()
        {
            return this.m_secondarySpawnDistance;
        }

        public int GetSecondarySpawnOffset()
        {
            return this.m_secondarySpawnOffset;
        }

        public int GetJumpHeightPercent()
        {
            return this.m_jumpHeightPercent;
        }

        public string GetSpecialAbilityIconName(string name, int upgLevel, bool fallback)
        {
            LogicArrayList<LogicSpecialAbilityData> abilities = this.m_specialAbilities[upgLevel];

            if (abilities == null)
            {
                return string.Empty;
            }

            for (int i = 0; i < abilities.Size(); i++)
            {
                LogicSpecialAbilityData ability = abilities[i];

                if (name.Length == 0 || string.Equals(ability.GetName(), name, StringComparison.OrdinalIgnoreCase))
                {
                    string icon = ability.GetIconExportName();

                    if (!string.IsNullOrEmpty(icon))
                    {
                        return icon;
                    }
                }
            }

            return fallback ? this.m_specialAbilityIcon : string.Empty;
        }

        public LogicEffectData GetMovingEffect(int upgLevel)
        {
            return this.m_movingEffect[upgLevel];
        }

        public int GetMaxTrainingCount()
        {
            return this.m_maxTrainingCount;
        }

        public int GetMovementOffsetAmount()
        {
            return this.m_movementOffsetAmount;
        }

        public int GetMovementOffsetSpeed()
        {
            return this.m_movementOffsetSpeed;
        }

        public int GetSpawnIdle()
        {
            return this.m_spawnIdle;
        }

        public int GetAutoMergeDistance()
        {
            return this.m_autoMergeDistance;
        }

        public int GetAutoMergeGroupSize()
        {
            return this.m_autoMergeGroupSize;
        }

        public int GetInvisibilityRadius()
        {
            return this.m_invisibilityRadius;
        }

        public int GetHealthReductionPerSecond()
        {
            return this.m_healthReductionPerSecond;
        }

        public int GetDarkCrownHousing()
        {
            return this.m_darkCrownHousing;
        }

        public int GetFriendlyGroupWeight()
        {
            return this.m_friendlyGroupWeight;
        }

        public int GetEnemyGroupWeight()
        {
            return this.m_enemyGroupWeight;
        }

        public int GetChainShootingDistance()
        {
            return this.m_chainShootingDistance;
        }

        public int GetBoostRadius()
        {
            return this.m_boostRadius;
        }

        public int GetBoostDamagePerfect()
        {
            return this.m_boostDamagePerfect;
        }

        public int GetBoostAttackSpeed()
        {
            return this.m_boostAttackSpeed;
        }

        public int GetLoseHpPerTick()
        {
            return this.m_loseHpPerTick;
        }

        public int GetLoseHpInterval()
        {
            return this.m_loseHpInterval;
        }

        public string GetSpecialAbilityName()
        {
            return this.m_specialAbilityName;
        }

        public string GetSpecialAbilityInfo()
        {
            return this.m_specialAbilityInfo;
        }

        public string GetBigPictureSWF()
        {
            return this.m_bigPictureSWF;
        }

        public string GetAuraTID()
        {
            return this.m_auraTID;
        }

        public LogicSpellData GetAuraSpell(int upgLevel)
        {
            return this.m_auraSpellData[upgLevel];
        }

        public int GetAuraSpellLevel(int upgLevel)
        {
            return this.m_auraSpellLevel[upgLevel];
        }

        public LogicSpellData GetRetributionSpell(int upgLevel)
        {
            return this.m_retributionSpellData[upgLevel];
        }

        public int GetRetributionSpellLevel(int upgLevel)
        {
            return this.m_retributionSpellLevel[upgLevel];
        }

        public int GetRetributionSpellTriggerHealth(int upgLevel)
        {
            return this.m_retributionSpellTriggerHealth[upgLevel];
        }

        public string GetAuraDescTID()
        {
            return this.m_auraDescTID;
        }

        public string GetAuraBigPictureExportName()
        {
            return this.m_auraBigPictureExportName;
        }

        public bool IsFlying()
        {
            return this.m_flying;
        }

        public bool IsJumper()
        {
            return this.m_jumper;
        }

        public bool IsBalloonGoblin()
        {
            return this.m_balloonGoblin;
        }

        public bool IsUnlockedForBarrackLevel(int barrackLevel)
        {
            return this.IsEnabledBySuperLicence() || this.m_unlockedBarrackLevel != -1 && this.m_unlockedBarrackLevel <= barrackLevel;
        }

        public int GetStrengthWeight(int upgLevel)
        {
            return this.m_strengthWeight[upgLevel];
        }

        public int GetSecondaryTroopCount(int upgLevel)
        {
            return this.m_secondaryTroopCount[upgLevel];
        }

        public int GetAttackCount(int upgLevel)
        {
            return this.m_attackCount[upgLevel];
        }

        public override int GetCombatItemType()
        {
            return this.GetUnitOfType() == 3 ? LogicCombatItemData.COMBAT_ITEM_TYPE_SIEGE_MACHINE : LogicCombatItemData.COMBAT_ITEM_TYPE_CHARACTER;
        }

        public int GetDefenseBonus(int upgLevel)
        {
            return this.m_defenseBonus[upgLevel];
        }

        public LogicEffectData GetSpawnWhenDamagedEffect()
        {
            return this.m_spawnWhenDamagedEffectData;
        }

        public bool GetNoDieDamageForSuicide()
        {
            return this.m_noDieDamageForSuicide;
        }

        public bool GetDontSpawnSecondaryWhenEjected()
        {
            return this.m_dontSpawnSecondaryWhenEjected;
        }

        public bool GetNoClipping()
        {
            return this.m_noClipping;
        }

        public int GetPushbackAfterHit()
        {
            return this.m_pushbackAfterHit;
        }

        public LogicEffectData GetLoseHpEffect()
        {
            return this.m_loseHpEffectData;
        }

        public LogicData GetPreferredMovementTarget()
        {
            return this.m_preferredMovementTargetData;
        }

        public bool GetAvoidNoiseInAttackPositionSelection()
        {
            return this.m_avoidNoiseInAttackPositionSelection;
        }

        public LogicCharacterData GetDefensiveTroop()
        {
            return this.m_defensiveTroopData;
        }

        public int GetWallMovementCost()
        {
            return this.m_wallMovementCost;
        }

        public int GetBunkerDegenerationTime()
        {
            return this.m_bunkerDegenerationTime;
        }

        public int GetBunkerSpawnDist()
        {
            return this.m_bunkerSpawnDist;
        }

        public override int GetImmunityType()
        {
            if (this.GetUnitOfType() == 3)
            {
                return 1;
            }

            if (this.GetDataType() == LogicDataType.HERO)
            {
                return 64;
            }

            if (this.m_totem)
            {
                return 128;
            }

            return this.m_guardian ? 256 : 2;
        }

        public int GetSpawnWhenDamaged()
        {
            return this.m_spawnWhenDamaged;
        }

        public int GetSpawnWhenDamagedFlag()
        {
            return this.m_spawnWhenDamagedFlag;
        }

        public bool GetCarryOverToNextStage()
        {
            return this.m_carryOverToNextStage;
        }

        public bool GetForceRetaliation()
        {
            return this.m_forceRetaliation;
        }

        public int GetDeathShowTimeMS()
        {
            return this.m_deathShowTimeMS;
        }

        public LogicEffectData GetDieDamageEffect(int upgLevel)
        {
            return this.m_dieDamageEffectData[upgLevel];
        }

        public LogicCharacterData GetEvolveToCharacter(int upgLevel)
        {
            return this.m_evolveToCharacterData[upgLevel];
        }

        public LogicEffectData GetEvolveEffect(int upgLevel)
        {
            return this.m_evolveEffectData[upgLevel];
        }

        public int GetEvolveOnDamageDealt(int upgLevel)
        {
            return this.m_evolveOnDamageDealt[upgLevel];
        }

        public int GetEvolveTime(int upgLevel)
        {
            return this.m_evolveTime[upgLevel];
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

        public bool HasSpecialAbilityWithAltMode(int upgLevel)
        {
            LogicArrayList<LogicSpecialAbilityData> abilities = this.m_specialAbilities[upgLevel];

            for (int i = 0; abilities != null && i < abilities.Size(); i++)
            {
                int level = this.m_specialAbilitiesLevel[upgLevel][i] - 1;

                if (abilities[i].GetTriggerCooldownOnDeactivation(level))
                {
                    return true;
                }
            }

            return false;
        }

        public bool HasSpecialAbilityWithSingleActivation(int upgLevel)
        {
            LogicArrayList<LogicSpecialAbilityData> abilities = this.m_specialAbilities[upgLevel];

            for (int i = 0; abilities != null && i < abilities.Size(); i++)
            {
                int level = this.m_specialAbilitiesLevel[upgLevel][i] - 1;

                if (abilities[i].GetMaxActivations(level) == 1)
                {
                    return true;
                }
            }

            return false;
        }

        public bool IsAnySpecialAbilitiesActivatedByPlayerInput(int upgLevel)
        {
            LogicArrayList<LogicSpecialAbilityData> abilities = this.m_specialAbilities[upgLevel];

            for (int i = 0; abilities != null && i < abilities.Size(); i++)
            {
                int level = this.m_specialAbilitiesLevel[upgLevel][i] - 1;

                if (abilities[i].GetActiveAfterPlayerInput(level))
                {
                    return true;
                }
            }

            return false;
        }

        public int GetBunkerUnitTypeCount()
        {
            return this.m_bunkerTroops.Size();
        }

        public LogicCharacterData GetBunkerTroopType(int idx)
        {
            return this.m_bunkerTroops[idx];
        }

        public int GetBunkerTroopCount(int idx, int upgLevel)
        {
            return this.m_bunkerTroopCount[idx][upgLevel];
        }

        public bool GetProjetileConsumesBunkerTroops()
        {
            LogicProjectileData projectile = this.m_attackerItemData[0].GetProjectile(false, 0);
            return projectile != null && projectile.HasBunkerTroops();
        }

        public bool IsGoblinDragonOrGiantPekka()
        {
            return this.m_goblinDragonOrGiantPekka;
        }

        public bool GetDoesNotOpenCC()
        {
            return this.m_doesNotOpenCC;
        }

        public bool IsPartyCharacter()
        {
            return this.m_partyCharacter;
        }

        public bool GetTargetableByGroundAndAir() => GetBooleanValue("TargetableByGroundAndAir", 0);
        public bool IsTotem()
        {
            return this.m_totem;
        }

        public bool IsGuardian()
        {
            return this.m_guardian;
        }

        public bool IgnoresDamageOnlyBoosts()
        {
            return this.m_ignoreDamageOnlyBoosts;
        }

        public bool GetDieDamageAffectsAir() => GetBooleanValue("DieDamageAffectsAir", 0);
        public bool GetCantBeEjected()
        {
            return this.m_cantBeEjected;
        }

        public string GetSecondaryTroopPattern() => GetValue("SecondaryTroopPattern", 0);
        public int GetSummonLevel(int index) => GetClampedIntegerValue("SummonLevel", index);
        public int GetSummonDelay() => GetIntegerValue("SummonDelay", 0);
        public bool GetConsumeDebrisOnSummon() => GetBooleanValue("ConsumeDebrisOnSummon", 0);
        public int GetDebrisSummonCompletionTime() => GetIntegerValue("DebrisSummonCompletionTime", 0);
        public string GetSummonPattern() => GetValue("SummonPattern", 0);
        public LogicCharacterData GetMergeToCharacter() => this.m_mergeToCharacterData;
        public int GetMergeSearchRadius() => HasColumn("MergeSearchRadius") ? (GetIntegerValue("MergeSearchRadius", 0) << 9) / 100 : -1;
        public string GetMergeEffect() => GetValue("MergeEffect", 0);
        public string GetSplitEffect() => GetValue("SplitEffect", 0);
        public bool GetInheritHealthPercentage() => HasColumn("InheritHealthPercentage") ? GetBooleanValue("InheritHealthPercentage", 0) : this.m_mergeToCharacterData != null;
        public virtual int GetMaxSearchRadiusForDefender() => (GetIntegerValue("MaxSearchRadiusForDefender", 0) << 9) / 100;
        public virtual int GetAlertRadius() => (GetIntegerValue("AlertRadius", 0) << 9) / 100;
        public int GetTargetKilledCooldownTimer() => HasColumn("TargetKilledCooldownTimer") ? GetIntegerValue("TargetKilledCooldownTimer", 0) : -1;
        public int GetUndergroundThreshold() => (GetIntegerValue("UndergroundThreshold", 0) << 9) / 100;
        public bool GetSpawnAllianceTroopsWithBunkerTroops() => GetBooleanValue("SpawnAllianceTroopsWithBunkerTroops", 0);
        public string GetMakeCreator() => GetValue("MakeCreator", 0);
        public bool GetTargetAlwaysValidDuringAttack() => GetBooleanValue("TargetAlwaysValidDuringAttack", 0);
        public int GetColorMulR() => GetIntegerValue("ColorMulR", 0);
        public int GetColorMulG() => GetIntegerValue("ColorMulG", 0);
        public int GetColorMulB() => GetIntegerValue("ColorMulB", 0);
        public bool GetDiesWhenSpawnLimitReached() => GetBooleanValue("DiesWhenSpawnLimitReached", 0);
        public bool GetIgnoreDamageOnlyBoosts() => GetBooleanValue("IgnoreDamageOnlyBoosts", 0);
        public bool GetInheritSpecialAbilities() => GetBooleanValue("InheritSpecialAbilities", 0);
        public string GetSecondaryStatBars() => GetValue("SecondaryStatBars", 0);
        public int GetSummonLifetimeLimit() => GetIntegerValue("SummonLifetimeLimit", 0);
    }
}