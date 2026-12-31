namespace Supercell.Magic.Logic.Data
{
    using Supercell.Magic.Logic.Util;
    using Supercell.Magic.Titan.CSV;
    using Supercell.Magic.Titan.Debug;
    using Supercell.Magic.Titan.Math;
    using Supercell.Magic.Titan.Util;

    public class LogicSpellData : LogicCombatItemData
    {
        private int[] m_damage;
        private int[] m_troopDamagePermil;
        private int[] m_buildingDamagePermil;
        private int[] m_graveyardHousing;
        private int[] m_resurrectHitpointPercentage;
        private int[] m_poisonDamage;
        private int[] m_executeHealthPermil;
        private int[] m_damagePermilMin;
        private int[] m_damageBoostPercent;
        private int[] m_preferredDamagePermilMin;
        private int[] m_boostTimeMS;
        private int[] m_speedBoost;
        private int[] m_speedBoost2;
        private int[] m_duplicateLifetime;
        private int[] m_jumpBoostMS;
        private int[] m_jumpHousingLimit;
        private int[] m_freezeTimeMS;
        private int[] m_duplicateHousing;
        private int[] m_strengthWeight;
        private int[] m_radius;
        private int[] m_randomRadius;
        private int[] m_timeBetweenHitsMS;
        private int[] m_buildingDamageBoostPercent;
        private int[] m_shieldProjectileSpeed;
        private int[] m_shieldProjectileDamageMod;
        private int[] m_extraHealthPermil;
        private int[] m_extraHealthMin;
        private int[] m_extraHealthMax;
        private int[] m_attackSpeedBoost;
        private int[] m_maxUnitsHit;
        private int[] m_debrisCountLimit;
        private int[] m_numberOfHits;

        private bool m_randomRadiusAffectsOnlyGfx;
        private bool m_poisonIncreaseSlowly;
        private bool m_poisonAffectAir;
        private bool m_scaleByTownHall;
        private bool m_snapToGrid;
        private bool m_boostDefenders;
        private bool m_boostLinkedToPoison;
        private bool m_scaleDeployEffects;

        private int m_pauseCombatComponentMs;
        private int m_damageTHPercent;
        private int m_shrinkReduceSpeedRatio;
        private int m_shrinkHitpointsRatio;
        private int m_deployEffect2Delay;
        private int m_hitTimeMS;
        private int m_deployTimeMS;
        private int m_chargingTimeMS;
        private int m_spellForgeLevel;
        private int m_numObstacles;
        private int m_preferredTargetDamageMod;
        private int m_heroDamageMultiplier;

        private string m_targetInfoString;

        private LogicObstacleData m_spawnObstacle;
        private LogicData m_preferredTarget;
        private int m_graveyardUnitHousing;

        private LogicCharacterData[][] m_summonTroop;
        private int[][] m_unitsToSpawn;
        private int[][] m_spawnUpgradeLevel;
        private int[][] m_spawnDuration;
        private int[][] m_spawnFirstGroupSize;

        private LogicEffectData[] m_preDeployEffect;
        private LogicEffectData[] m_deployEffect;
        private LogicEffectData[] m_deployEffect2;
        private LogicEffectData[] m_enemyDeployEffect;
        private LogicEffectData[] m_chargingEffect;
        private LogicEffectData[] m_hitEffect;

        private int[] m_minDamage;
        private LogicEffectData[] m_inactiveEffectData;
        private LogicEffectData[] m_endEffectData;
        private int[] m_freezeOuterTimeMS;
        private int[] m_immortalTime;
        private int[] m_shieldTime;
        private int[] m_shieldProtectionPercent;
        private int[] m_changeTeamTime;
        private int[] m_invisibilityTime;
        private int[] m_stunTimeMS;
        private int[] m_givenSpecialAbilityLevel;
        private int[] m_tornadoForce1;
        private int[] m_tornadoForce2;
        private int[] m_tornadoForce3;
        private int[] m_tornadoForce4;
        private int[] m_tornadoForce5;
        private int[] m_tornadoForceAir1;
        private int[] m_tornadoForceAir2;
        private int[] m_tornadoForceAir3;
        private int[] m_tornadoForceAir4;
        private int[] m_tornadoForceAir5;
        private int[] m_tornadoRotationSpeed;
        private int[] m_tornadoSpeedTowardsCenter;
        private int[] m_tornadoInnerRadius;
        private int[] m_tornadoInnerForcePercent;
        private int[] m_tornadoOuterForcePercent;
        private int[] m_recallHousing;
        private int m_coneAngle;
        private int m_minRadius;
        private int[] m_freezePercent;
        private bool m_destroyWalls;
        private bool m_affectsSiegeMachines;
        private bool m_hideImmunityVFX;
        private LogicCharacterData m_graveyardGroundUnitData;
        private LogicCharacterData m_graveyardAirUnitData;
        private LogicSpecialAbilityData m_giveSpecialAbilityData;
        private LogicSpellData m_chainSpellData;
        private bool m_useNoSpawnDelay;
        private LogicObstacleData m_tombStoneData;
        private int m_numTombStones;
        private bool m_overgrowth;
        private int m_targetingRadius;
        private LogicProjectileData m_targetedProjectileData;
        private LogicProjectileData m_debrisProjectileFindNewTargetData;
        private LogicProjectileData m_debrisProjectileCenterNearestBuildingData;
        private LogicProjectileData m_debrisProjectileCenterData;
        private LogicEffectData m_targetedAgainEffectData;
        private bool m_masterAura;
        private bool m_noClipping;
        private int m_immunityMask;
        private LogicData[] m_previewScenario;

        public LogicSpellData(CSVRow row, LogicDataTable table) : base(row, table)
        {
        }

        public virtual int GetCapitalAttackCount()
        {
            return 0;
        }

        public override void CreateReferences()
        {
            base.CreateReferences();

            this.m_damage = new int[this.m_upgradeLevelCount];
            this.m_troopDamagePermil = new int[this.m_upgradeLevelCount];
            this.m_buildingDamagePermil = new int[this.m_upgradeLevelCount];
            this.m_graveyardHousing = new int[this.m_upgradeLevelCount];
            this.m_resurrectHitpointPercentage = new int[this.m_upgradeLevelCount];
            this.m_executeHealthPermil = new int[this.m_upgradeLevelCount];
            this.m_damagePermilMin = new int[this.m_upgradeLevelCount];
            this.m_preferredDamagePermilMin = new int[this.m_upgradeLevelCount];
            this.m_boostTimeMS = new int[this.m_upgradeLevelCount];
            this.m_speedBoost = new int[this.m_upgradeLevelCount];
            this.m_speedBoost2 = new int[this.m_upgradeLevelCount];
            this.m_damageBoostPercent = new int[this.m_upgradeLevelCount];
            this.m_duplicateLifetime = new int[this.m_upgradeLevelCount];
            this.m_duplicateHousing = new int[this.m_upgradeLevelCount];
            this.m_radius = new int[this.m_upgradeLevelCount];
            this.m_numberOfHits = new int[this.m_upgradeLevelCount];
            this.m_randomRadius = new int[this.m_upgradeLevelCount];
            this.m_timeBetweenHitsMS = new int[this.m_upgradeLevelCount];
            this.m_jumpBoostMS = new int[this.m_upgradeLevelCount];
            this.m_jumpHousingLimit = new int[this.m_upgradeLevelCount];
            this.m_freezeTimeMS = new int[this.m_upgradeLevelCount];
            this.m_freezePercent = new int[this.m_upgradeLevelCount];
            this.m_strengthWeight = new int[this.m_upgradeLevelCount];
            this.m_buildingDamageBoostPercent = new int[this.m_upgradeLevelCount];
            this.m_shieldProjectileSpeed = new int[this.m_upgradeLevelCount];
            this.m_shieldProjectileDamageMod = new int[this.m_upgradeLevelCount];
            this.m_extraHealthPermil = new int[this.m_upgradeLevelCount];
            this.m_extraHealthMin = new int[this.m_upgradeLevelCount];
            this.m_extraHealthMax = new int[this.m_upgradeLevelCount];
            this.m_poisonDamage = new int[this.m_upgradeLevelCount];
            this.m_attackSpeedBoost = new int[this.m_upgradeLevelCount];
            this.m_maxUnitsHit = new int[this.m_upgradeLevelCount];
            this.m_debrisCountLimit = new int[this.m_upgradeLevelCount];
            this.m_summonTroop = new LogicCharacterData[this.m_upgradeLevelCount][];
            this.m_unitsToSpawn = new int[this.m_upgradeLevelCount][];
            this.m_spawnUpgradeLevel = new int[this.m_upgradeLevelCount][];
            this.m_spawnDuration = new int[this.m_upgradeLevelCount][];
            this.m_spawnFirstGroupSize = new int[this.m_upgradeLevelCount][];

            this.m_preDeployEffect = new LogicEffectData[this.m_upgradeLevelCount];
            this.m_deployEffect = new LogicEffectData[this.m_upgradeLevelCount];
            this.m_deployEffect2 = new LogicEffectData[this.m_upgradeLevelCount];
            this.m_enemyDeployEffect = new LogicEffectData[this.m_upgradeLevelCount];
            this.m_chargingEffect = new LogicEffectData[this.m_upgradeLevelCount];
            this.m_hitEffect = new LogicEffectData[this.m_upgradeLevelCount];
            this.m_minDamage = new int[this.m_upgradeLevelCount];
            this.m_inactiveEffectData = new LogicEffectData[this.m_upgradeLevelCount];
            this.m_endEffectData = new LogicEffectData[this.m_upgradeLevelCount];
            this.m_freezeOuterTimeMS = new int[this.m_upgradeLevelCount];
            this.m_immortalTime = new int[this.m_upgradeLevelCount];
            this.m_shieldTime = new int[this.m_upgradeLevelCount];
            this.m_shieldProtectionPercent = new int[this.m_upgradeLevelCount];
            this.m_changeTeamTime = new int[this.m_upgradeLevelCount];
            this.m_invisibilityTime = new int[this.m_upgradeLevelCount];
            this.m_stunTimeMS = new int[this.m_upgradeLevelCount];
            this.m_givenSpecialAbilityLevel = new int[this.m_upgradeLevelCount];
            this.m_tornadoForce1 = new int[this.m_upgradeLevelCount];
            this.m_tornadoForce2 = new int[this.m_upgradeLevelCount];
            this.m_tornadoForce3 = new int[this.m_upgradeLevelCount];
            this.m_tornadoForce4 = new int[this.m_upgradeLevelCount];
            this.m_tornadoForce5 = new int[this.m_upgradeLevelCount];
            this.m_tornadoForceAir1 = new int[this.m_upgradeLevelCount];
            this.m_tornadoForceAir2 = new int[this.m_upgradeLevelCount];
            this.m_tornadoForceAir3 = new int[this.m_upgradeLevelCount];
            this.m_tornadoForceAir4 = new int[this.m_upgradeLevelCount];
            this.m_tornadoForceAir5 = new int[this.m_upgradeLevelCount];
            this.m_tornadoRotationSpeed = new int[this.m_upgradeLevelCount];
            this.m_tornadoSpeedTowardsCenter = new int[this.m_upgradeLevelCount];
            this.m_tornadoInnerRadius = new int[this.m_upgradeLevelCount];
            this.m_tornadoInnerForcePercent = new int[this.m_upgradeLevelCount];
            this.m_tornadoOuterForcePercent = new int[this.m_upgradeLevelCount];
            this.m_recallHousing = new int[this.m_upgradeLevelCount];

            for (int i = 0; i < this.m_upgradeLevelCount; i++)
            {
                this.m_damage[i] = LogicGamePlayUtil.DPSToSingleHit(this.GetClampedIntegerValue("Damage", i), 1000);
                this.m_troopDamagePermil[i] = this.GetClampedIntegerValue("TroopDamagePermil", i);
                this.m_buildingDamagePermil[i] = this.GetClampedIntegerValue("BuildingDamagePermil", i);
                this.m_graveyardHousing[i] = this.GetClampedIntegerValue("GraveyardHousing", i);
                this.m_resurrectHitpointPercentage[i] = this.GetClampedIntegerValue("ResurrectHitpointPercentage", i);
                this.m_executeHealthPermil[i] = this.GetClampedIntegerValue("ExecuteHealthPermil", i);
                this.m_damagePermilMin[i] = this.GetClampedIntegerValue("DamagePermilMin", i);
                this.m_preferredDamagePermilMin[i] = this.GetClampedIntegerValue("PreferredDamagePermilMin", i);
                this.m_boostTimeMS[i] = this.GetClampedIntegerValue("BoostTimeMS", i);
                this.m_speedBoost[i] = this.GetClampedIntegerValue("SpeedBoost", i);
                this.m_speedBoost2[i] = this.GetClampedIntegerValue("SpeedBoost2", i);
                this.m_damageBoostPercent[i] = this.GetClampedIntegerValue("DamageBoostPercent", i);
                this.m_duplicateLifetime[i] = this.GetClampedIntegerValue("DuplicateLifetime", i);
                this.m_duplicateHousing[i] = this.GetClampedIntegerValue("DuplicateHousing", i);
                this.m_radius[i] = (this.GetClampedIntegerValue("Radius", i) << 9) / 100;
                this.m_numberOfHits[i] = this.GetClampedIntegerValue("NumberOfHits", i);
                this.m_randomRadius[i] = (this.GetClampedIntegerValue("RandomRadius", i) << 9) / 100;
                this.m_timeBetweenHitsMS[i] = this.GetClampedIntegerValue("TimeBetweenHitsMS", i);
                this.m_jumpBoostMS[i] = this.GetClampedIntegerValue("JumpBoostMS", i);
                this.m_jumpHousingLimit[i] = this.HasColumn("JumpHousingLimit") ? this.GetClampedIntegerValue("JumpHousingLimit", i) : 0x7FFFFFFF;
                this.m_hitEffect[i] = LogicDataTables.GetEffectByName(this.GetClampedValue("HitEffect", i), this);
                this.m_chargingEffect[i] = LogicDataTables.GetEffectByName(this.GetClampedValue("ChargingEffect", i), this);
                this.m_preDeployEffect[i] = LogicDataTables.GetEffectByName(this.GetClampedValue("PreDeployEffect", i), this);
                this.m_deployEffect[i] = LogicDataTables.GetEffectByName(this.GetClampedValue("DeployEffect", i), this);
                this.m_enemyDeployEffect[i] = LogicDataTables.GetEffectByName(this.GetClampedValue("EnemyDeployEffect", i), this);
                this.m_deployEffect2[i] = LogicDataTables.GetEffectByName(this.GetClampedValue("DeployEffect2", i), this);
                this.m_freezeTimeMS[i] = this.GetClampedIntegerValue("FreezeTimeMS", i);
                this.m_freezePercent[i] = LogicMath.Clamp(this.GetClampedIntegerValue("FreezePercent", i), 0, 100);

                if (this.m_freezePercent[i] == 0)
                {
                    this.m_freezePercent[i] = 100;
                }

                this.m_strengthWeight[i] = this.GetClampedIntegerValue("StrengthWeight", i);
                this.m_buildingDamageBoostPercent[i] = this.GetClampedIntegerValue("BuildingDamageBoostPercent", i);
                this.m_shieldProjectileSpeed[i] = this.GetClampedIntegerValue("ShieldProjectileSpeed", i);
                this.m_shieldProjectileDamageMod[i] = this.GetClampedIntegerValue("ShieldProjectileDamageMod", i);
                this.m_extraHealthPermil[i] = this.GetClampedIntegerValue("ExtraHealthPermil", i);
                this.m_extraHealthMin[i] = this.GetClampedIntegerValue("ExtraHealthMin", i);
                this.m_extraHealthMax[i] = this.GetClampedIntegerValue("ExtraHealthMax", i);
                this.m_poisonDamage[i] = LogicGamePlayUtil.DPSToSingleHit(this.GetClampedIntegerValue("PoisonDPS", i), 1000);
                this.m_attackSpeedBoost[i] = this.GetClampedIntegerValue("AttackSpeedBoost", i);
                this.m_maxUnitsHit[i] = this.GetClampedIntegerValue("MaxUnitsHit", i);
                this.m_debrisCountLimit[i] = this.GetClampedIntegerValue("DebrisCountLimit", i);

                this.m_minDamage[i] = LogicGamePlayUtil.DPSToSingleHit(this.GetClampedIntegerValue("MinDamage", i), 1000);
                this.m_inactiveEffectData[i] = LogicDataTables.GetEffectByName(this.GetClampedValue("InactiveEffect", i), this);
                this.m_endEffectData[i] = LogicDataTables.GetEffectByName(this.GetClampedValue("EndEffect", i), this);
                this.m_freezeOuterTimeMS[i] = this.GetClampedIntegerValue("FreezeOuterTimeMS", i);
                this.m_immortalTime[i] = this.GetClampedIntegerValue("ImmortalTime", i);
                this.m_shieldTime[i] = this.GetClampedIntegerValue("ShieldTime", i);
                this.m_shieldProtectionPercent[i] = this.GetClampedIntegerValue("ShieldProtectionPercent", i);
                this.m_changeTeamTime[i] = this.GetClampedIntegerValue("ChangeTeamTime", i);
                this.m_invisibilityTime[i] = this.GetClampedIntegerValue("InvisibilityTime", i);
                this.m_stunTimeMS[i] = this.GetClampedIntegerValue("StunTimeMS", i);
                this.m_givenSpecialAbilityLevel[i] = this.GetClampedIntegerValue("GivenSpecialAbilityLevel", i) - 1;
                this.m_tornadoForce1[i] = this.GetClampedIntegerValue("TornadoForce1", i);
                this.m_tornadoForce2[i] = this.GetClampedIntegerValue("TornadoForce2", i);
                this.m_tornadoForce3[i] = this.GetClampedIntegerValue("TornadoForce3", i);
                this.m_tornadoForce4[i] = this.GetClampedIntegerValue("TornadoForce4", i);
                this.m_tornadoForce5[i] = this.GetClampedIntegerValue("TornadoForce5", i);
                this.m_tornadoForceAir1[i] = this.GetClampedIntegerValue("TornadoForceAir1", i);
                this.m_tornadoForceAir2[i] = this.GetClampedIntegerValue("TornadoForceAir2", i);
                this.m_tornadoForceAir3[i] = this.GetClampedIntegerValue("TornadoForceAir3", i);
                this.m_tornadoForceAir4[i] = this.GetClampedIntegerValue("TornadoForceAir4", i);
                this.m_tornadoForceAir5[i] = this.GetClampedIntegerValue("TornadoForceAir5", i);
                this.m_tornadoRotationSpeed[i] = this.GetClampedIntegerValue("TornadoRotationSpeed", i);
                this.m_tornadoSpeedTowardsCenter[i] = this.GetClampedIntegerValue("TornadoSpeedTowardsCenter", i);
                this.m_tornadoInnerRadius[i] = this.GetClampedIntegerValue("TornadoInnerRadius", i);
                this.m_tornadoInnerForcePercent[i] = this.GetClampedIntegerValue("TornadoInnerForcePercent", i);
                this.m_tornadoOuterForcePercent[i] = this.GetClampedIntegerValue("TornadoOuterForcePercent", i);
                this.m_recallHousing[i] = this.GetClampedIntegerValue("RecallHousing", i);

                string summonTroop = this.GetClampedValue("SummonTroop", i);

                if (summonTroop.Length != 0)
                {
                    string[] summonTroops = summonTroop.Split(';');
                    string[] unitsToSpawn = this.GetClampedValue("UnitsToSpawn", i).Split(';');
                    string[] spawnUpgradeLevels = this.GetClampedValue("SpawnUpgradeLevel", i).Split(';');
                    string[] spawnDurations = this.GetClampedValue("SpawnDuration", i).Split(';');
                    string[] spawnFirstGroupSizes = this.GetClampedValue("SpawnFirstGroupSize", i).Split(';');

                    this.m_summonTroop[i] = new LogicCharacterData[summonTroops.Length];
                    this.m_unitsToSpawn[i] = new int[unitsToSpawn.Length];
                    this.m_spawnUpgradeLevel[i] = new int[spawnUpgradeLevels.Length];
                    this.m_spawnDuration[i] = new int[spawnDurations.Length];
                    this.m_spawnFirstGroupSize[i] = new int[spawnFirstGroupSizes.Length];

                    for (int j = 0; j < summonTroops.Length; j++)
                    {
                        this.m_summonTroop[i][j] = LogicDataTables.GetCharacterByName(summonTroops[j], this);
                    }

                    for (int j = 0; j < unitsToSpawn.Length; j++)
                    {
                        this.m_unitsToSpawn[i][j] = LogicStringUtil.ConvertToInt(unitsToSpawn[j]);
                    }

                    for (int j = 0; j < spawnUpgradeLevels.Length; j++)
                    {
                        this.m_spawnUpgradeLevel[i][j] = LogicMath.Max(LogicStringUtil.ConvertToInt(spawnUpgradeLevels[j]), 1) - 1;
                    }

                    for (int j = 0; j < spawnDurations.Length; j++)
                    {
                        this.m_spawnDuration[i][j] = LogicStringUtil.ConvertToInt(spawnDurations[j]);
                    }

                    for (int j = 0; j < spawnFirstGroupSizes.Length; j++)
                    {
                        this.m_spawnFirstGroupSize[i][j] = LogicStringUtil.ConvertToInt(spawnFirstGroupSizes[j]);
                    }
                }
            }

            this.m_poisonIncreaseSlowly = this.GetBooleanValue("PoisonIncreaseSlowly", 0);
            this.m_poisonAffectAir = this.GetBooleanValue("PoisonAffectAir", 0);
            this.m_scaleByTownHall = this.GetBooleanValue("ScaleByTH", 0);
            this.m_pauseCombatComponentMs = this.GetIntegerValue("PauseCombatComponentsMs", 0);
            this.m_damageTHPercent = this.GetIntegerValue("DamageTHPercent", 0);

            if (this.m_damageTHPercent <= 0)
            {
                this.m_damageTHPercent = 100;
            }

            this.m_shrinkReduceSpeedRatio = this.GetIntegerValue("ShrinkReduceSpeedRatio", 0);
            this.m_shrinkHitpointsRatio = this.GetIntegerValue("ShrinkHitpointsRatio", 0);
            this.m_deployEffect2Delay = this.GetIntegerValue("DeployEffect2Delay", 0);
            this.m_hitTimeMS = this.GetIntegerValue("HitTimeMS", 0);
            this.m_deployTimeMS = this.GetIntegerValue("DeployTimeMS", 0);
            this.m_chargingTimeMS = this.GetIntegerValue("ChargingTimeMS", 0);
            this.m_spellForgeLevel = this.GetIntegerValue("SpellForgeLevel", 0) - 1;
            this.m_randomRadiusAffectsOnlyGfx = this.GetBooleanValue("RandomRadiusAffectsOnlyGfx", 0);
            this.m_spawnObstacle = LogicDataTables.GetObstacleByName(this.GetValue("SpawnObstacle", 0), this);
            this.m_numObstacles = this.GetIntegerValue("NumObstacles", 0);
            this.m_targetInfoString = this.GetValue("TargetInfoString", 0);

            string preferredTarget = this.GetValue("PreferredTarget", 0);

            if (preferredTarget.Length != 0)
            {
                this.m_preferredTarget = LogicDataTables.GetBuildingClassByName(preferredTarget, null);

                if (this.m_preferredTarget == null)
                {
                    this.m_preferredTarget = LogicDataTables.GetBuildingByName(preferredTarget, null);

                    if (this.m_preferredTarget == null)
                    {
                        this.m_preferredTarget = LogicDataTables.GetCharacterByName(preferredTarget, null);

                        if (this.m_preferredTarget == null)
                        {
                            Debugger.Warning(string.Format("CSV row ({0}) has an invalid reference ({1})", this.GetName(), preferredTarget));
                        }
                    }
                }
            }

            this.m_preferredTargetDamageMod = this.GetIntegerValue("PreferredTargetDamageMod", 0);

            if (this.m_preferredTargetDamageMod == 0)
            {
                this.m_preferredTargetDamageMod = 100;
            }

            this.m_heroDamageMultiplier = this.GetIntegerValue("HeroDamageMultiplier", 0);

            if (this.m_heroDamageMultiplier == 0)
            {
                this.m_heroDamageMultiplier = 100;
            }

            this.m_snapToGrid = this.GetBooleanValue("SnapToGrid", 0);
            this.m_boostDefenders = this.GetBooleanValue("BoostDefenders", 0);
            this.m_boostLinkedToPoison = this.GetBooleanValue("BoostLinkedToPoison", 0);
            this.m_scaleDeployEffects = this.GetBooleanValue("ScaleDeployEffects", 0);
            this.m_graveyardUnitHousing = this.GetIntegerValue("GraveyardUnitHousing", 0);

            this.m_coneAngle = this.GetIntegerValue("ConeAngle", 0);
            this.m_minRadius = (this.GetIntegerValue("MinRadius", 0) << 9) / 100;

            this.m_destroyWalls = this.GetBooleanValue("DestroyWalls", 0);
            this.m_hideImmunityVFX = this.GetBooleanValue("HideImmunityVFX", 0);
            if (this.m_graveyardUnitHousing > 0)
            {
                this.m_graveyardGroundUnitData = LogicDataTables.GetCharacterByName(this.GetValue("GraveyardGroundUnit", 0), this);
                this.m_graveyardAirUnitData = LogicDataTables.GetCharacterByName(this.GetValue("GraveyardAirUnit", 0), this);
            }

            this.m_giveSpecialAbilityData = LogicDataTables.GetSpecialAbilityByName(this.GetValue("GiveSpecialAbility", 0), this);
            this.m_chainSpellData = LogicDataTables.GetSpellByName(this.GetValue("ChainSpell", 0), this);
            this.m_useNoSpawnDelay = this.GetBooleanValue("UseNoSpawnDelay", 0);

            if (this.m_row.GetColumnIndexByName("PreviewScenario") >= 0)
            {
                int count = this.GetArraySize("PreviewScenario");
                this.m_previewScenario = new LogicData[this.m_upgradeLevelCount];
                LogicData preview = null;

                for (int i = 0; i < this.m_upgradeLevelCount; i++)
                {
                    if (i < count)
                    {
                        string name = this.GetValue("PreviewScenario", i);

                        if (name.Length != 0)
                        {
                            preview = LogicDataTables.GetPreviewScenarioByName(name, this);
                        }
                    }

                    this.m_previewScenario[i] = preview;
                }
            }

            this.m_tombStoneData = LogicDataTables.GetObstacleByName(this.GetValue("TombStone", 0), this);
            this.m_numTombStones = this.GetIntegerValue("NumTombStones", 0);
            this.m_overgrowth = this.GetBooleanValue("Overgrowth", 0);
            this.m_targetingRadius = (this.GetIntegerValue("TargetingRadius", 0) << 9) / 100;
            this.m_targetedProjectileData = LogicDataTables.GetProjectileByName(this.GetValue("TargetedProjectile", 0), this);
            this.m_debrisProjectileFindNewTargetData = LogicDataTables.GetProjectileByName(this.GetValue("DebrisProjectileFindNewTarget", 0), this);
            this.m_debrisProjectileCenterData = LogicDataTables.GetProjectileByName(this.GetValue("DebrisProjectileCenter", 0), this);
            this.m_debrisProjectileCenterNearestBuildingData = LogicDataTables.GetProjectileByName(this.GetValue("DebrisProjectileCenterNearestBuilding", 0), this);
            this.m_targetedAgainEffectData = LogicDataTables.GetEffectByName(this.GetValue("TargetedAgainEffect", 0), this);
            this.m_masterAura = this.GetBooleanValue("MasterAura", 0);
            this.m_noClipping = this.GetBooleanValue("NoClipping", 0);
            bool immunityOtherCharacters = this.GetBooleanValue("ImmunityOtherCharacters", 0);
            bool immunityHeroes = this.HasColumn("ImmunityHeroes") ? this.GetBooleanValue("ImmunityHeroes", 0) : immunityOtherCharacters;

            this.m_immunityMask = (this.GetBooleanValue("ImmunitySiegeMachines", 0) ? 1 : 0) |
                               (immunityOtherCharacters ? 2 : 0) |
                               (this.GetBooleanValue("ImmunityTH_CC", 0) ? 4 : 0) |
                               (this.GetBooleanValue("ImmunityStorages", 0) ? 8 : 0) |
                               (this.GetBooleanValue("ImmunityWalls", 0) ? 16 : 0) |
                               (this.GetBooleanValue("ImmunityOtherBuildings", 0) ? 32 : 0) |
                               (immunityHeroes ? 64 : 0) |
                               (this.GetBooleanValue("ImmunityTotems", 0) ? 128 : 0) |
                               (this.GetBooleanValue("ImmunityGuardians", 0) ? 256 : 0);
            this.m_affectsSiegeMachines = this.HasColumn("AffectsSiegeMachines") ? this.GetBooleanValue("AffectsSiegeMachines", 0) : (this.m_immunityMask & 1) == 0;
            this.ParseStatBars();
        }

        public int GetImmunityMask()
        {
            return this.m_immunityMask;
        }

        public override int GetRequiredProductionHouseLevel()
        {
            return this.m_spellForgeLevel;
        }

        public int GetTotalTime(int upgLevel)
        {
            if (this.m_freezeTimeMS[upgLevel] != 0)
            {
                return this.m_freezeTimeMS[upgLevel];
            }

            int duration = this.m_shieldTime[upgLevel] != 0 ? this.m_shieldTime[upgLevel] : this.m_immortalTime[upgLevel];
            return duration + this.m_timeBetweenHitsMS[upgLevel] * (this.m_numberOfHits[upgLevel] - 1);
        }

        public bool IsDamageSpell()
        {
            return this.m_damage[0] > 0 || this.m_buildingDamagePermil[0] > 0 || this.m_troopDamagePermil[0] > 0 || this.m_poisonDamage[0] > 0;
        }

        public bool HasGraveyardCapability(int upgLevel)
        {
            return this.m_graveyardHousing[upgLevel] >= 1 && this.m_graveyardUnitHousing > 0;
        }

        public bool IsConsideredAttackingSpell(int upgLevel, bool graveyard)
        {
            return this.m_damage[0] > 0 || this.m_buildingDamagePermil[0] > 0 || this.m_summonTroop[upgLevel] != null ||
                   graveyard && (this.GetCapitalAttackCount() > 0 || this.HasGraveyardCapability(upgLevel)) || this.m_resurrectHitpointPercentage[upgLevel] > 0;
        }

        public bool GetRandomRadiusAffectsOnlyGfx()
        {
            return this.m_randomRadiusAffectsOnlyGfx;
        }

        public bool GetPoisonIncreaseSlowly()
        {
            return this.m_poisonIncreaseSlowly;
        }

        public bool GetPoisonAffectAir()
        {
            return this.m_poisonAffectAir;
        }

        public bool IsScaleByTownHall()
        {
            return this.m_scaleByTownHall;
        }

        public bool GetSnapToGrid()
        {
            return this.m_snapToGrid;
        }

        public bool GetBoostDefenders()
        {
            return this.m_boostDefenders;
        }

        public bool GetBoostLinkedToPoison()
        {
            return this.m_boostLinkedToPoison;
        }

        public bool GetScaleDeployEffects()
        {
            return this.m_scaleDeployEffects;
        }

        public int GetDamage(int upgLevel)
        {
            return this.m_damage[upgLevel];
        }

        public int GetPauseCombatComponentMs()
        {
            return this.m_pauseCombatComponentMs;
        }

        public int GetDamageTHPercent()
        {
            return this.m_damageTHPercent;
        }

        public int GetShrinkReduceSpeedRatio()
        {
            return this.m_shrinkReduceSpeedRatio;
        }

        public int GetShrinkHitpointsRatio()
        {
            return this.m_shrinkHitpointsRatio;
        }

        public int GetDeployEffect2Delay()
        {
            return this.m_deployEffect2Delay;
        }

        public int GetHitTimeMS()
        {
            return this.m_hitTimeMS;
        }

        public int GetDeployTimeMS()
        {
            return this.m_deployTimeMS;
        }

        public int GetChargingTimeMS()
        {
            return this.m_chargingTimeMS;
        }

        public int GetSpellForgeLevel()
        {
            return this.m_spellForgeLevel;
        }

        public int GetNumObstacles()
        {
            return this.m_numObstacles;
        }

        public int GetPreferredTargetDamageMod()
        {
            return this.m_preferredTargetDamageMod;
        }

        public int GetHeroDamageMultiplier()
        {
            return this.m_heroDamageMultiplier;
        }

        public string GetTargetInfoString()
        {
            return this.m_targetInfoString;
        }

        public int GetBuildingDamagePermil(int upgLevel)
        {
            return this.m_buildingDamagePermil[upgLevel];
        }

        public int GetTroopDamagePermil(int upgLevel)
        {
            return this.m_troopDamagePermil[upgLevel];
        }

        public int GetExecuteHealthPermil(int upgLevel)
        {
            return this.m_executeHealthPermil[upgLevel];
        }

        public int GetDamagePermilMin(int upgLevel)
        {
            return this.m_damagePermilMin[upgLevel];
        }

        public int GetPreferredDamagePermilMin(int upgLevel)
        {
            return this.m_preferredDamagePermilMin[upgLevel];
        }

        public int GetPoisonDamage(int upgLevel)
        {
            return this.m_poisonDamage[upgLevel];
        }

        public int GetDamageBoostPercent(int upgLevel)
        {
            return this.m_damageBoostPercent[upgLevel];
        }

        public int GetBuildingDamageBoostPercent(int upgLevel)
        {
            return this.m_buildingDamageBoostPercent[upgLevel];
        }

        public int GetSpeedBoost(int upgLevel)
        {
            return this.m_speedBoost[upgLevel];
        }

        public int GetSpeedBoost2(int upgLevel)
        {
            return this.m_speedBoost2[upgLevel];
        }

        public int GetJumpBoostMS(int upgLevel)
        {
            return this.m_jumpBoostMS[upgLevel];
        }

        public int GetJumpHousingLimit(int upgLevel)
        {
            return this.m_jumpHousingLimit[upgLevel];
        }

        public int GetFreezeTimeMS(int upgLevel)
        {
            return this.m_freezeTimeMS[upgLevel];
        }

        public int GetDuplicateHousing(int upgLevel)
        {
            return this.m_duplicateHousing[upgLevel];
        }

        public int GetDuplicateLifetime(int upgLevel)
        {
            return this.m_duplicateLifetime[upgLevel];
        }

        public int GetUnitsToSpawn(int upgLevel, int idx)
        {
            return this.m_unitsToSpawn[upgLevel][idx];
        }

        public int GetSpawnUpgradeLevel(int upgLevel, int idx)
        {
            return this.m_spawnUpgradeLevel[upgLevel][idx];
        }

        public int GetSpawnDuration(int upgLevel, int idx)
        {
            return this.m_spawnDuration[upgLevel][idx];
        }

        public int GetSpawnFirstGroupSize(int upgLevel, int idx)
        {
            return this.m_spawnFirstGroupSize[upgLevel][idx];
        }

        public int GetStrengthWeight(int upgLevel)
        {
            return this.m_strengthWeight[upgLevel];
        }

        public int GetRandomRadius(int upgLevel)
        {
            return this.m_randomRadius[upgLevel];
        }

        public int GetRadius(int upgLevel)
        {
            return this.m_radius[upgLevel];
        }

        public int GetTimeBetweenHitsMS(int upgLevel)
        {
            return this.m_timeBetweenHitsMS[upgLevel];
        }

        public int GetMaxUnitsHit(int upgLevel)
        {
            return this.m_maxUnitsHit[upgLevel];
        }

        public int GetNumberOfHits(int upgLevel)
        {
            return this.m_numberOfHits[upgLevel];
        }

        public int GetExtraHealthPermil(int upgLevel)
        {
            return this.m_extraHealthPermil[upgLevel];
        }

        public int GetExtraHealthMin(int upgLevel)
        {
            return this.m_extraHealthMin[upgLevel];
        }

        public int GetExtraHealthMax(int upgLevel)
        {
            return this.m_extraHealthMax[upgLevel];
        }

        public int GetShieldProjectileSpeed(int upgLevel)
        {
            return this.m_shieldProjectileSpeed[upgLevel];
        }

        public int GetShieldProjectileDamageMod(int upgLevel)
        {
            return this.m_shieldProjectileDamageMod[upgLevel];
        }

        public int GetAttackSpeedBoost(int upgLevel)
        {
            return this.m_attackSpeedBoost[upgLevel];
        }

        public int GetBoostTimeMS(int upgLevel)
        {
            return this.m_boostTimeMS[upgLevel];
        }

        public LogicObstacleData GetSpawnObstacle()
        {
            return this.m_spawnObstacle;
        }

        public LogicEffectData GetPreDeployEffect(int upgLevel)
        {
            return this.m_preDeployEffect[upgLevel];
        }

        public LogicEffectData GetDeployEffect(int upgLevel)
        {
            return this.m_deployEffect[upgLevel];
        }

        public LogicEffectData GetEnemyDeployEffect(int upgLevel)
        {
            return this.m_enemyDeployEffect[upgLevel];
        }

        public LogicEffectData GetDeployEffect2(int upgLevel)
        {
            return this.m_deployEffect2[upgLevel];
        }

        public LogicEffectData GetChargingEffect(int upgLevel)
        {
            return this.m_chargingEffect[upgLevel];
        }

        public LogicEffectData GetHitEffect(int upgLevel)
        {
            return this.m_hitEffect[upgLevel];
        }

        public LogicData GetPreferredTarget()
        {
            return this.m_preferredTarget;
        }

        public LogicCharacterData GetSummonTroop()
        {
            return this.m_summonTroop[0]?[0];
        }

        public LogicCharacterData GetSummonTroop(int upgLevel, int idx)
        {
            return this.m_summonTroop[upgLevel][idx];
        }

        public int GetSummonTroopCount(int upgLevel)
        {
            return this.m_summonTroop[upgLevel] != null ? this.m_summonTroop[upgLevel].Length : 0;
        }

        public override int GetCombatItemType()
        {
            return 1;
        }

        public int GetMinDamage(int upgLevel)
        {
            return this.m_minDamage[upgLevel];
        }

        public LogicEffectData GetInactiveEffect(int upgLevel)
        {
            return this.m_inactiveEffectData[upgLevel];
        }

        public LogicEffectData GetEndEffect(int upgLevel)
        {
            return this.m_endEffectData[upgLevel];
        }

        public int GetFreezeOuterTimeMS(int upgLevel)
        {
            return this.m_freezeOuterTimeMS[upgLevel];
        }

        public int GetImmortalTime(int upgLevel)
        {
            return this.m_immortalTime[upgLevel];
        }

        public int GetShieldTime(int upgLevel)
        {
            return this.m_shieldTime[upgLevel];
        }

        public int GetShieldProtectionPercent(int upgLevel)
        {
            return this.m_shieldProtectionPercent[upgLevel];
        }

        public int GetChangeTeamTime(int upgLevel)
        {
            return this.m_changeTeamTime[upgLevel];
        }

        public int GetInvisibilityTime(int upgLevel)
        {
            return this.m_invisibilityTime[upgLevel];
        }

        public int GetStunTimeMS(int upgLevel)
        {
            return this.m_stunTimeMS[upgLevel];
        }

        public int GetGivenSpecialAbilityLevel(int upgLevel)
        {
            return this.m_givenSpecialAbilityLevel[upgLevel];
        }

        public int GetTornadoForce(int tier, int upgLevel, bool air)
        {
            if (tier <= 0)
            {
                return air ? this.m_tornadoForceAir1[upgLevel] : this.m_tornadoForce1[upgLevel];
            }

            switch (tier)
            {
                case 1: return air ? this.m_tornadoForceAir2[upgLevel] : this.m_tornadoForce2[upgLevel];
                case 2: return air ? this.m_tornadoForceAir3[upgLevel] : this.m_tornadoForce3[upgLevel];
                case 3: return air ? this.m_tornadoForceAir4[upgLevel] : this.m_tornadoForce4[upgLevel];
                default: return air ? this.m_tornadoForceAir5[upgLevel] : this.m_tornadoForce5[upgLevel];
            }
        }

        public int GetTornadoRotationSpeed(int upgLevel)
        {
            return this.m_tornadoRotationSpeed[upgLevel];
        }

        public int GetTornadoSpeedTowardsCenter(int upgLevel)
        {
            return this.m_tornadoSpeedTowardsCenter[upgLevel];
        }

        public int GetTornadoInnerRadius(int upgLevel)
        {
            return this.m_tornadoInnerRadius[upgLevel];
        }

        public int GetTornadoInnerForcePercent(int upgLevel)
        {
            return this.m_tornadoInnerForcePercent[upgLevel];
        }

        public int GetTornadoOuterForcePercent(int upgLevel)
        {
            return this.m_tornadoOuterForcePercent[upgLevel];
        }

        public int GetRecallHousing(int upgLevel)
        {
            return this.m_recallHousing[upgLevel];
        }

        public int GetGraveyardHousing(int upgLevel)
        {
            return this.m_graveyardHousing[upgLevel];
        }

        public int GetGraveyardUnitHousing()
        {
            return this.m_graveyardUnitHousing;
        }

        public int GetResurrectHitpointPercentage(int upgLevel)
        {
            return this.m_resurrectHitpointPercentage[upgLevel];
        }

        public int GetConeAngle()
        {
            return this.m_coneAngle;
        }

        public int GetMinRadius()
        {
            return this.m_minRadius;
        }

        public int GetFreezePercent(int upgLevel)
        {
            return this.m_freezePercent[upgLevel];
        }

        public bool GetDestroyWalls()
        {
            return this.m_destroyWalls;
        }

        public bool GetAffectsSiegeMachines()
        {
            return this.m_affectsSiegeMachines;
        }

        public bool GetHideImmunityVFX()
        {
            return this.m_hideImmunityVFX;
        }

        public LogicCharacterData GetGraveyardGroundUnit()
        {
            return this.m_graveyardGroundUnitData;
        }

        public LogicCharacterData GetGraveyardAirUnit()
        {
            return this.m_graveyardAirUnitData;
        }

        public LogicSpecialAbilityData GetGiveSpecialAbility()
        {
            return this.m_giveSpecialAbilityData;
        }

        public LogicSpellData GetChainSpell()
        {
            return this.m_chainSpellData;
        }

        public bool GetUseNoSpawnDelay()
        {
            return this.m_useNoSpawnDelay;
        }

        public LogicObstacleData GetTombStone()
        {
            return this.m_tombStoneData;
        }

        public int GetNumTombStones()
        {
            return this.m_numTombStones;
        }

        public bool GetOvergrowth()
        {
            return this.m_overgrowth;
        }

        public int GetTargetingRadius()
        {
            return this.m_targetingRadius;
        }

        public LogicProjectileData GetTargetedProjectile()
        {
            return this.m_targetedProjectileData;
        }

        public LogicProjectileData GetDebrisProjectileFindNewTarget()
        {
            return this.m_debrisProjectileFindNewTargetData;
        }

        public LogicProjectileData GetDebrisProjectileCenterNearestBuilding()
        {
            return this.m_debrisProjectileCenterNearestBuildingData;
        }

        public LogicProjectileData GetDebrisProjectileCenter()
        {
            return this.m_debrisProjectileCenterData;
        }

        public int GetDebrisCountLimit(int upgLevel)
        {
            return this.m_debrisCountLimit[upgLevel];
        }

        public LogicEffectData GetTargetedAgainEffect()
        {
            return this.m_targetedAgainEffectData;
        }

        public bool GetMasterAura()
        {
            return this.m_masterAura;
        }

        public bool GetNoClipping()
        {
            return this.m_noClipping;
        }

        public int GetHousingLimit(int index) => GetClampedIntegerValue("HousingLimit", index);
        public int GetGuardianDamageMultiplier() => GetArraySize("GuardianDamageMultiplier") == 0 ? 100 : GetIntegerValue("GuardianDamageMultiplier", 0);
        public int GetChainSpellLevel(int index) => GetClampedIntegerValue("ChainSpellLevel", index) - 1;
        public bool GetImmunityHeroes() => GetBooleanValue("ImmunityHeroes", 0);
        public bool GetImmunityTotems() => GetBooleanValue("ImmunityTotems", 0);
        public bool GetImmunityGuardians() => GetBooleanValue("ImmunityGuardians", 0);
        public bool GetDoesNotAffectOwner() => GetBooleanValue("DoesNotAffectOwner", 0);
        public bool GetFalloffDamageNotAppliedInsideMinRadius() => !HasColumn("FalloffDamageNotAppliedInsideMinRadius") || GetBooleanValue("FalloffDamageNotAppliedInsideMinRadius", 0);
        public int GetMinFreezePercent(int index) => GetClampedIntegerValue("MinFreezePercent", index);
        public bool GetUseNoPushbackSpawnDelay() => GetBooleanValue("UseNoPushbackSpawnDelay", 0);
    }
}