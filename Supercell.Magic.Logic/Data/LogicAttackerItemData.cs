namespace Supercell.Magic.Logic.Data
{
    using System;
    using Supercell.Magic.Logic.Util;
    using Supercell.Magic.Titan.CSV;
    using Supercell.Magic.Titan.Debug;
    using Supercell.Magic.Titan.Math;
    using Supercell.Magic.Titan.Util;

    public class LogicAttackerItemData
    {
        private LogicData m_data;
        private CSVRow m_row;

        private int m_index;

        private LogicEffectData m_hitEffectData;
        private LogicEffectData m_hitEffect2Data;
        private LogicEffectData m_hitEffectActiveData;
        private LogicEffectData m_attackEffectData;
        private LogicEffectData m_attackEffect2Data;
        private LogicEffectData m_altAttackEffectData;
        private LogicEffectData m_attackEffectLv2Data;
        private LogicEffectData m_attackEffectLv3Data;
        private LogicEffectData m_transitionEffectLv2Data;
        private LogicEffectData m_transitionEffectLv3Data;
        private LogicEffectData m_preAttackEffectData;
        private LogicEffectData m_becomesTargetableEffectData;
        private LogicEffectData m_hideEffectData;
        private LogicEffectData m_summonEffectData;
        private LogicEffectData m_attackEffectSharedData;
        private LogicArrayList<LogicProjectileData> m_projectileData;
        private LogicArrayList<LogicProjectileData> m_altProjectileData;
        private LogicArrayList<int> m_projectileVariantByTargetMaxHP;
        private LogicData m_damageMultiplierTargetData;
        private LogicSpellData m_hitSpellData;
        private LogicData m_preferredTargetData;
        private LogicCharacterData m_summonTroopData;
        private LogicProjectileData m_rageProjectileData;

        private int m_pushback;
        private int m_damage;
        private int m_attackSpeed;
        private int m_altAttackSpeed;
        private int m_cooldownOverride;
        private int m_prepareSpeed;
        private int m_damageLvl2;
        private int m_damageLvl3;
        private int m_altDamage;
        private int m_attackRange;
        private int m_damageRadius;
        private int m_ammoCount;
        private int m_altNumMultiTargets;
        private int m_switchTimeLv2;
        private int m_switchTimeLv3;
        private int m_statusEffectTime;
        private int m_speedMod;
        private int m_altAttackRange;
        private int m_shockwavePushStrength;
        private int m_hitSpellLevel;
        private int m_damage2;
        private int m_damage2Radius;
        private int m_damage2Delay;
        private int m_damage2Min;
        private int m_damage2FalloffStart;
        private int m_damage2FalloffEnd;
        private int m_alternatePickNewTargetDelay;
        private int m_shockwaveArcLength;
        private int m_shockwaveExpandRadius;
        private int m_targetingConeAngle;
        private int m_penetratingRadius;
        private int m_penetratingExtraRange;
        private int m_targetGroupsRadius;
        private int m_targetGroupsRange;
        private int m_targetGroupsMinWeight;
        private int m_wakeUpSpace;
        private int m_wakeUpSpeed;
        private int m_preferredTargetDamageMod;
        private int m_minAttackRange;
        private int m_summonTroopCount;
        private int m_summonCooldown;
        private int m_summonLimit;
        private int m_projectileBounces;
        private int m_burstCount;
        private int m_burstDelay;
        private int m_altBurstCount;
        private int m_altBurstDelay;
        private int m_dummyProjectileCount;
        private int m_chainAttackDistance;
        private int m_newTargetAttackDelay;

        private bool m_airTargets;
        private bool m_groundTargets;
        private bool m_altAttackMode;
        private bool m_selfAsAoeCenter;
        private bool m_increasingDamage;
        private bool m_preventsHealing;
        private bool m_penetratingProjectile;
        private bool m_targetGroups;
        private bool m_fightWithGroups;
        private bool m_preferredTargetNoTargeting;
        private bool m_altAirTargets;
        private bool m_altGroundTargets;
        private bool m_altMultiTargets;
        private bool m_spawnOnAttack;

        private int m_pushbackTime;
        private int m_pushbackHousingLimit;
        private bool m_multiTargets;
        private bool m_multiHitsTarget;
        private int m_numMultiTargets;
        private int m_defaultProjectileVariant;
        private bool m_splashAirAndGround;
        private int m_summonTime;
        private int m_summonDelay;
        private int m_summonLifetimeLimit;
        private int m_debrisSummonCompletionTime;
        private int m_summonPattern;
        private bool m_diesWhenSpawnLimitReached;
        private bool m_consumeDebrisOnSummon;
        private int m_chainAttackDepth;
        private int m_chainAttackFactor;
        private int m_chainAttackDamageReductionPercent;
        private int m_chainAttackDelay;
        private int m_chainShootingDistance;
        private int m_activateCombatOnDamageTaken;
        private int m_activateAfterSeconds;
        private int m_combatActivationDelay;
        private bool m_canAttackWhileMoving;
        private int m_damageMultiplierPercent;
        private int m_frostOnHitTime;
        private int m_frostOnHitPercent;
        private int m_damageReductionToStorages;
        private int m_heroDamageMultiplier;
        private bool m_immuneToHealing;
        private bool m_preferHeroes;
        private bool m_preferMasterTarget;
        private bool m_randomizeTarget;
        private bool m_summonsInheritMaster;
        private int m_damagePermilHp;
        private bool m_customTargetHitBuildingInRange;
        private bool m_targetableByGroundAndAir;
        private bool m_reflectsDamage;
        private int m_spikeDamagePermilHp;
        private int m_spikeCooldownMS;
        private bool m_retargetAfterHit;
        private bool m_onlyHealDamagedTargets;
        private bool m_useHealthToHeal;
        private int m_useHealthToHealPercentModifier;
        private bool m_targetAlwaysValidDuringAttack;
        private int m_targetingImmunityMask;
        private LogicEffectData m_chainAttackEffectData;
        private LogicEffectData m_noAmmoEffectData;
        private LogicEffectData m_combatActivationEffectData;

        public void CreateReferences(CSVRow row, LogicData data, int idx)
        {
            this.m_row = row;
            this.m_data = data;
            this.m_index = idx;

            this.m_pushback = (row.GetClampedIntegerValue("Pushback", idx) << 9) / 100;
            this.m_airTargets = row.GetClampedBooleanValue("AirTargets", idx);
            this.m_groundTargets = row.GetClampedBooleanValue("GroundTargets", idx);
            this.m_altAttackMode = row.GetClampedBooleanValue("AltAttackMode", idx);
            this.m_damage = 100 * row.GetClampedIntegerValue("Damage", idx);

            int dps = row.GetClampedIntegerValue("DPS", idx);
            int attackSpeed = row.GetClampedIntegerValue("AttackSpeed", idx);
            int altDps = row.GetClampedIntegerValue("AltDPS", idx);
            int altAttackSpeed = row.GetClampedIntegerValue("AltAttackSpeed", idx);

            if (this.m_altAttackMode && altAttackSpeed == 0)
            {
                altAttackSpeed = attackSpeed;
            }

            int cooldownOverride = row.GetClampedIntegerValue("CoolDownOverride", idx);

            if (cooldownOverride == 0)
            {
                int tmp = (int) (((dps | this.m_damage) >> 31) & 0xFFFFFAEC) + 1500;

                if (attackSpeed > tmp)
                {
                    cooldownOverride = attackSpeed - tmp;
                }
            }

            int altCooldownOverride = row.GetClampedIntegerValue("AltCoolDownOverride", idx);

            if (altCooldownOverride == 0)
            {
                altCooldownOverride = cooldownOverride;
            }

            this.m_prepareSpeed = row.GetClampedIntegerValue("PrepareSpeed", idx);

            this.m_attackSpeed = attackSpeed - cooldownOverride;
            this.m_altAttackSpeed = altAttackSpeed - altCooldownOverride;
            this.m_cooldownOverride = cooldownOverride;

            this.m_damageLvl2 = 100 * row.GetClampedIntegerValue("DamageLv2", idx);
            this.m_damageLvl3 = 100 * row.GetClampedIntegerValue("DamageLv3", idx);

            this.m_altDamage = this.m_damage;

            this.m_burstCount = row.GetClampedIntegerValue("BurstCount", idx);
            this.m_burstDelay = row.GetClampedIntegerValue("BurstDelay", idx);
            this.m_altBurstCount = row.GetClampedIntegerValue("AltBurstCount", idx);
            this.m_altBurstDelay = row.GetClampedIntegerValue("AltBurstDelay", idx);

            if (dps != 0)
            {
                if (altDps == 0)
                {
                    altDps = dps;
                }

                this.m_damage = this.m_burstCount < 2
                    ? LogicGamePlayUtil.DPSToSingleHit(dps, this.m_attackSpeed + this.m_cooldownOverride)
                    : LogicGamePlayUtil.DPSToBurstHit(dps, this.m_burstCount, this.m_burstDelay, this.m_attackSpeed + this.m_cooldownOverride);
                this.m_altDamage = this.m_altBurstCount < 2
                    ? LogicGamePlayUtil.DPSToSingleHit(altDps, this.m_altAttackSpeed + this.m_cooldownOverride)
                    : LogicGamePlayUtil.DPSToBurstHit(altDps, this.m_altBurstCount, this.m_altBurstDelay, this.m_altAttackSpeed + this.m_cooldownOverride);
                this.m_damageLvl2 = LogicGamePlayUtil.DPSToSingleHit(row.GetClampedIntegerValue("DPSLv2", idx), this.m_attackSpeed + this.m_cooldownOverride);
                this.m_damageLvl3 = LogicGamePlayUtil.DPSToSingleHit(row.GetClampedIntegerValue("DPSLv3", idx), this.m_attackSpeed + this.m_cooldownOverride);
            }

            this.m_hitEffectData = LogicDataTables.GetEffectByName(row.GetClampedValue("HitEffect", idx), data);
            this.m_hitEffect2Data = LogicDataTables.GetEffectByName(row.GetClampedValue("HitEffect2", idx), data);
            this.m_hitEffectActiveData = LogicDataTables.GetEffectByName(row.GetClampedValue("HitEffectActive", idx), data);

            this.m_attackRange = (row.GetClampedIntegerValue("AttackRange", idx) << 9) / 100;
            this.m_damageRadius = (row.GetClampedIntegerValue("DamageRadius", idx) << 9) / 100;

            this.m_attackEffectData = LogicDataTables.GetEffectByName(row.GetClampedValue("AttackEffect", idx), data);
            this.m_altAttackEffectData = LogicDataTables.GetEffectByName(row.GetClampedValue("AttackEffectAlt", idx), data);
            this.m_ammoCount = row.GetClampedIntegerValue("AmmoCount", idx);
            this.m_attackEffect2Data = LogicDataTables.GetEffectByName(row.GetClampedValue("AttackEffect2", idx), data);
            this.m_attackEffectLv2Data = LogicDataTables.GetEffectByName(row.GetClampedValue("AttackEffectLv2", idx), data);
            this.m_attackEffectLv3Data = LogicDataTables.GetEffectByName(row.GetClampedValue("AttackEffectLv3", idx), data);
            this.m_transitionEffectLv2Data = LogicDataTables.GetEffectByName(row.GetClampedValue("TransitionEffectLv2", idx), data);
            this.m_transitionEffectLv3Data = LogicDataTables.GetEffectByName(row.GetClampedValue("TransitionEffectLv3", idx), data);
            this.m_altNumMultiTargets = LogicMath.Max(row.GetClampedIntegerValue("AltNumMultiTargets", idx), 1);
            this.m_switchTimeLv2 = row.GetClampedIntegerValue("Lv2SwitchTime", idx);
            this.m_switchTimeLv3 = row.GetClampedIntegerValue("Lv3SwitchTime", idx);
            this.m_statusEffectTime = row.GetClampedIntegerValue("StatusEffectTime", idx);
            this.m_speedMod = row.GetClampedIntegerValue("SpeedMod", idx);
            this.m_altAttackRange = (row.GetClampedIntegerValue("AltAttackRange", idx) << 9) / 100;
            this.m_projectileData = new LogicArrayList<LogicProjectileData>();

            foreach (string name in row.GetClampedValue("Projectile", idx).Split(';', StringSplitOptions.RemoveEmptyEntries))
            {
                this.m_projectileData.Add(LogicDataTables.GetProjectileByName(name, data));
            }

            this.m_altProjectileData = new LogicArrayList<LogicProjectileData>();

            foreach (string name in row.GetClampedValue("AltProjectile", idx).Split(';', StringSplitOptions.RemoveEmptyEntries))
            {
                this.m_altProjectileData.Add(LogicDataTables.GetProjectileByName(name, data));
            }

            this.m_projectileVariantByTargetMaxHP = new LogicArrayList<int>();

            foreach (string value in row.GetClampedValue("ProjectileVariantByTargetMaxHP", idx).Split(';', StringSplitOptions.RemoveEmptyEntries))
            {
                this.m_projectileVariantByTargetMaxHP.Add(LogicStringUtil.ConvertToInt(value));
            }

            this.m_shockwavePushStrength = row.GetClampedIntegerValue("ShockwavePushStrength", idx);
            this.m_hitSpellData = LogicDataTables.GetSpellByName(row.GetClampedValue("HitSpell", idx), data);
            this.m_hitSpellLevel = row.GetClampedIntegerValue("HitSpellLevel", idx);
            this.m_damage2 = 100 * row.GetClampedIntegerValue("Damage2", idx);
            this.m_damage2Radius = (row.GetClampedIntegerValue("Damage2Radius", idx) << 9) / 100;
            this.m_damage2Delay = row.GetClampedIntegerValue("Damage2Delay", idx);
            this.m_damage2Min = 100 * row.GetClampedIntegerValue("Damage2Min", idx);
            this.m_damage2FalloffStart = (row.GetClampedIntegerValue("Damage2FalloffStart", idx) << 9) / 100;
            this.m_damage2FalloffEnd = (row.GetClampedIntegerValue("Damage2FalloffEnd", idx) << 9) / 100;

            if (this.m_damage2FalloffEnd < this.m_damage2FalloffStart)
            {
                Debugger.Error("Building " + row.GetName() + " has falloff end less than falloff start!");
            }

            if (this.m_damage2FalloffEnd > this.m_damage2Radius)
            {
                Debugger.Error("Building " + row.GetName() + " has falloff end greater than the damage radius!");
            }

            this.m_preAttackEffectData = LogicDataTables.GetEffectByName(row.GetClampedValue("PreAttackEffect", idx), data);
            this.m_becomesTargetableEffectData = LogicDataTables.GetEffectByName(row.GetClampedValue("BecomesTargetableEffect", idx), data);
            this.m_increasingDamage = row.GetClampedBooleanValue("IncreasingDamage", idx);
            this.m_preventsHealing = row.GetClampedBooleanValue("PreventsHealing", idx);
            this.m_alternatePickNewTargetDelay = row.GetClampedIntegerValue("AlternatePickNewTargetDelay", idx);
            this.m_shockwaveArcLength = row.GetClampedIntegerValue("ShockwaveArcLength", idx);
            this.m_shockwaveExpandRadius = row.GetClampedIntegerValue("ShockwaveExpandRadius", idx);
            this.m_targetingConeAngle = row.GetClampedIntegerValue("TargetingConeAngle", idx);
            this.m_penetratingProjectile = row.GetClampedBooleanValue("PenetratingProjectile", idx);
            this.m_penetratingRadius = (row.GetClampedIntegerValue("PenetratingRadius", idx) << 9) / 100;
            this.m_penetratingExtraRange = (row.GetClampedIntegerValue("PenetratingExtraRange", idx) << 9) / 100;
            this.m_targetGroups = row.GetClampedBooleanValue("TargetGroups", idx);
            this.m_fightWithGroups = row.GetClampedBooleanValue("FightWithGroups", idx);
            this.m_targetGroupsRadius = (row.GetClampedIntegerValue("TargetGroupsRadius", idx) << 9) / 100;
            this.m_targetGroupsRange = (row.GetClampedIntegerValue("TargetGroupsRange", idx) << 9) / 100;
            this.m_targetGroupsMinWeight = row.GetClampedIntegerValue("TargetGroupsMinWeight", idx);
            this.m_wakeUpSpace = row.GetClampedIntegerValue("WakeUpSpace", idx);
            this.m_wakeUpSpeed = row.GetClampedIntegerValue("WakeUpSpeed", idx);
            this.m_preferredTargetData = LogicDataTables.GetCharacterByName(row.GetClampedValue("PreferredTarget", idx), data);
            this.m_preferredTargetDamageMod = row.GetClampedIntegerValue("PreferredTargetDamageMod", idx);
            this.m_preferredTargetNoTargeting = row.GetClampedBooleanValue("PreferredTargetNoTargeting", idx);
            this.m_altAirTargets = row.GetClampedBooleanValue("AltAirTargets", idx);
            this.m_altGroundTargets = row.GetClampedBooleanValue("AltGroundTargets", idx);
            this.m_altMultiTargets = row.GetClampedBooleanValue("AltMultiTargets", idx);
            this.m_minAttackRange = (row.GetClampedIntegerValue("MinAttackRange", idx) << 9) / 100;

            if (this.m_preferredTargetData == null)
            {
                this.m_preferredTargetData = LogicDataTables.GetBuildingClassByName(row.GetClampedValue("PreferedTargetBuildingClass", idx), data);

                if (this.m_preferredTargetData == null)
                {
                    this.m_preferredTargetData = LogicDataTables.GetBuildingByName(row.GetClampedValue("PreferedTargetBuilding", idx), data);
                }

                this.m_preferredTargetDamageMod = row.GetClampedIntegerValue("PreferedTargetDamageMod", idx);

                if (this.m_preferredTargetDamageMod == 0)
                {
                    this.m_preferredTargetDamageMod = 1;
                }
            }

            this.m_summonTroopCount = row.GetClampedIntegerValue("SummonTroopCount", idx);
            this.m_summonCooldown = row.GetClampedIntegerValue("SummonCooldown", idx);
            this.m_summonEffectData = LogicDataTables.GetEffectByName(row.GetClampedValue("SummonEffect", idx), data);
            this.m_summonLimit = row.GetClampedIntegerValue("SummonLimit", idx);
            this.m_summonTroopData = LogicDataTables.GetCharacterByName(row.GetClampedValue("SummonTroop", idx), data);
            this.m_spawnOnAttack = row.GetBooleanValue("SpawnOnAttack", 0);
            this.m_hideEffectData = LogicDataTables.GetEffectByName(row.GetClampedValue("HideEffect", idx), data);
            this.m_rageProjectileData = LogicDataTables.GetProjectileByName(row.GetClampedValue("RageProjectile", idx), data);
            this.m_projectileBounces = row.GetClampedIntegerValue("ProjectileBounces", idx);
            this.m_selfAsAoeCenter = row.GetClampedBooleanValue("SelfAsAoeCenter", idx);

            if (this.m_damage2Delay > this.m_cooldownOverride + this.m_attackSpeed)
            {
                Debugger.Error(row.GetName() + " has Damage2Delay greater than the attack speed!");
            }

            if (this.m_ammoCount > 0 && (this.m_attackSpeed & 63) != 0)
            {
                Debugger.Error(string.Format("Invalid attack speed {0} (must be multiple of 64)", this.m_attackSpeed));
            }

            this.m_dummyProjectileCount = row.GetClampedIntegerValue("DummyProjectileCount", idx);
            this.m_attackEffectSharedData = LogicDataTables.GetEffectByName(row.GetClampedValue("AttackEffectShared", idx), data);
            this.m_chainAttackDistance = (row.GetClampedIntegerValue("ChainAttackDistance", idx) << 9) / 100;
            this.m_newTargetAttackDelay = row.GetClampedIntegerValue("NewTargetAttackDelay", idx);

            if (this.m_newTargetAttackDelay != 0)
            {
                this.m_newTargetAttackDelay = LogicMath.Clamp(attackSpeed - this.m_newTargetAttackDelay, 0, attackSpeed);
            }

            this.m_pushbackTime = row.GetClampedIntegerValue("PushbackTime", idx);
            this.m_pushbackHousingLimit = row.GetClampedIntegerValue("PushbackHousingLimit", idx);
            this.m_multiTargets = row.GetClampedBooleanValue("MultiTargets", idx);
            this.m_multiHitsTarget = row.GetClampedBooleanValue("MultiHitsTarget", idx);
            this.m_numMultiTargets = LogicMath.Max(row.GetClampedIntegerValue("NumMultiTargets", idx), 1);
            this.m_defaultProjectileVariant = row.GetIntegerValue("DefaultProjectileVariant", 0) - 1;

            if (this.m_damageRadius > 0 && this.m_airTargets && this.m_groundTargets && this.m_projectileData.Size() > 0 && !this.m_projectileData[0].GetTrackTarget())
            {
                this.m_splashAirAndGround = row.GetClampedBooleanValue("SplashAirAndGround", idx);
            }

            this.m_summonTime = row.GetClampedIntegerValue("SummonTime", idx);
            this.m_summonDelay = row.GetClampedIntegerValue("SummonDelay", idx);
            this.m_summonLifetimeLimit = row.GetClampedIntegerValue("SummonLifetimeLimit", idx);
            this.m_diesWhenSpawnLimitReached = row.GetBooleanValue("DiesWhenSpawnLimitReached", 0);
            this.m_consumeDebrisOnSummon = row.GetBooleanValue("ConsumeDebrisOnSummon", 0);
            this.m_debrisSummonCompletionTime = row.GetClampedIntegerValue("DebrisSummonCompletionTime", idx);
            this.m_summonPattern = LogicGamePlayUtil.GetSpawnPattern(row.GetClampedValue("SummonPattern", idx));
            this.m_chainAttackDepth = row.GetClampedIntegerValue("ChainAttackDepth", idx);
            this.m_chainAttackFactor = row.GetClampedIntegerValue("ChainAttackFactor", idx);
            this.m_chainAttackDamageReductionPercent = LogicMath.Clamp(row.GetClampedIntegerValue("ChainAttackDamageReductionPercent", idx), 0, 100);
            this.m_chainAttackDelay = row.GetClampedIntegerValue("ChainAttackDelay", idx);
            this.m_chainShootingDistance = row.GetClampedIntegerValue("ChainShootingDistance", idx);
            this.m_activateCombatOnDamageTaken = 100 * row.GetClampedIntegerValue("ActivateCombatOnDamageTaken", idx);
            this.m_activateAfterSeconds = row.GetClampedIntegerValue("ActivateAfterSeconds", idx);
            this.m_combatActivationDelay = row.GetClampedIntegerValue("CombatActivationDelay", idx);
            this.m_canAttackWhileMoving = row.GetClampedBooleanValue("CanAttackWhileMoving", idx);
            this.m_damageMultiplierTargetData = LogicDataTables.GetTable(data.IsCapitalObject() ? LogicDataType.CAPITAL_CHARACTER : LogicDataType.CHARACTER)
                                                               .GetDataByName(row.GetClampedValue("DamageMultiplierTarget", idx), null);

            if (this.m_damageMultiplierTargetData == null)
            {
                this.m_damageMultiplierTargetData = LogicDataTables.GetBuildingClassByName(row.GetClampedValue("DamageMultiplierTarget", idx), null);

                if (this.m_damageMultiplierTargetData == null)
                {
                    this.m_damageMultiplierTargetData = LogicDataTables.GetBuildingByName(row.GetClampedValue("DamageMultiplierTarget", idx), data);
                }
            }

            this.m_damageMultiplierPercent = row.GetClampedIntegerValue("DamageMultiplierPercent", idx);
            this.m_frostOnHitTime = row.GetClampedIntegerValue("FrostOnHitTime", idx);
            this.m_frostOnHitPercent = row.GetClampedIntegerValue("FrostOnHitPercent", idx);
            this.m_damageReductionToStorages = row.GetIntegerValue("DamageReductionToStorages", 0);
            this.m_heroDamageMultiplier = row.GetClampedIntegerValue("HeroDamageMultiplier", idx);

            if (this.m_heroDamageMultiplier == 0)
            {
                this.m_heroDamageMultiplier = 100;
            }

            this.m_immuneToHealing = row.GetBooleanValue("ImmuneToHealing", 0);
            this.m_preferHeroes = row.GetBooleanValue("PreferHeroes", 0);
            this.m_preferMasterTarget = row.GetBooleanValue("PreferMasterTarget", 0);
            this.m_randomizeTarget = row.GetBooleanValue("RandomizeTarget", 0);
            this.m_summonsInheritMaster = row.GetBooleanValue("SummonsInheritMaster", 0);
            this.m_damagePermilHp = row.GetClampedIntegerValue("DamagePermilHp", idx);
            this.m_customTargetHitBuildingInRange = row.GetBooleanValue("CustomTargetHitBuildingInRange", 0);
            this.m_targetableByGroundAndAir = row.GetColumnIndexByName("TargetableByGroundAndAir") >= 0 && row.GetBooleanValue("TargetableByGroundAndAir", 0);
            this.m_reflectsDamage = row.GetBooleanValue("ReflectsDamage", 0);

            if (this.m_reflectsDamage && row.GetColumnIndexByName("SpikeDamagePermilHp") >= 0)
            {
                this.m_spikeDamagePermilHp = row.GetClampedIntegerValue("SpikeDamagePermilHp", idx);
                this.m_spikeCooldownMS = row.GetIntegerValue("SpikeCooldownMS", 0);
            }

            this.m_retargetAfterHit = row.GetBooleanValue("RetargetAfterHit", 0);

            if (row.GetColumnIndexByName("TargetAlwaysValidDuringAttack") >= 0)
            {
                this.m_targetAlwaysValidDuringAttack = row.GetBooleanValue("TargetAlwaysValidDuringAttack", 0);
            }

            if (row.GetColumnIndexByName("TargetingImmunityTotems") >= 0)
            {
                this.LoadTargetingImmunityMask(row);
            }

            this.m_chainAttackEffectData = LogicDataTables.GetEffectByName(row.GetClampedValue("ChainAttackEffect", idx), data);
            this.m_noAmmoEffectData = LogicDataTables.GetEffectByName(row.GetClampedValue("NoAmmoEffect", idx), data);
            this.m_combatActivationEffectData = LogicDataTables.GetEffectByName(row.GetClampedValue("CombatActivationEffect", idx), data);
        }

        private void LoadTargetingImmunityMask(CSVRow row)
        {
            this.m_targetingImmunityMask = 0;

            if (row.GetBooleanValue("TargetingImmunitySiegeMachines", 0))
            {
                this.m_targetingImmunityMask |= 1;
            }

            if (row.GetBooleanValue("TargetingImmunityHeroes", 0))
            {
                this.m_targetingImmunityMask |= 64;
            }

            if (row.GetBooleanValue("TargetingImmunityOtherCharacters", 0))
            {
                this.m_targetingImmunityMask |= 2;
            }

            if (row.GetBooleanValue("TargetingImmunityTH_CC", 0))
            {
                this.m_targetingImmunityMask |= 4;
            }

            if (row.GetBooleanValue("TargetingImmunityStorages", 0))
            {
                this.m_targetingImmunityMask |= 8;
            }

            if (row.GetBooleanValue("TargetingImmunityWalls", 0))
            {
                this.m_targetingImmunityMask |= 16;
            }

            if (row.GetBooleanValue("TargetingImmunityOtherBuildings", 0))
            {
                this.m_targetingImmunityMask |= 32;
            }

            if (row.GetBooleanValue("TargetingImmunityTotems", 0))
            {
                this.m_targetingImmunityMask |= 128;
            }
        }

        public int GetDamage(int level)
        {
            Debugger.DoAssert((uint) level < 3, string.Empty);

            switch (level)
            {
                case 1:
                    return this.m_damageLvl2;
                case 2:
                    return this.m_damageLvl3;
                default:
                    return this.m_damage;
            }
        }

        public int GetAltDamage(int level)
        {
            Debugger.DoAssert((uint) level < 3, string.Empty);
            return this.m_altDamage;
        }

        public int GetDPS(int level)
        {
            return this.m_burstCount < 2
                ? LogicGamePlayUtil.SingleHitToDPS(this.GetDamage(level), this.m_attackSpeed + this.m_cooldownOverride)
                : LogicGamePlayUtil.GetDPSFromBurstAttack(this.GetDamage(level), this.m_burstCount, this.m_burstDelay, this.m_attackSpeed + this.m_cooldownOverride);
        }

        public int GetAltDPS(int level)
        {
            return this.m_altBurstCount < 2
                ? LogicGamePlayUtil.SingleHitToDPS(this.GetAltDamage(level), this.m_altAttackSpeed + this.m_cooldownOverride)
                : LogicGamePlayUtil.GetDPSFromBurstAttack(this.GetAltDamage(level), this.m_altBurstCount, this.m_altBurstDelay, this.m_altAttackSpeed + this.m_cooldownOverride);
        }

        public int GetDamage2()
        {
            return this.m_damage2;
        }

        public int GetDamage2Delay()
        {
            return this.m_damage2Delay;
        }

        public int GetAttackCooldownOverride()
        {
            return this.m_cooldownOverride;
        }

        public int GetShockwavePushStrength()
        {
            return this.m_shockwavePushStrength;
        }

        public LogicSpellData GetHitSpell()
        {
            return this.m_hitSpellData;
        }

        public bool HasAlternativeAttackMode()
        {
            return this.m_altAttackMode;
        }

        public int GetAmmoCount()
        {
            return this.m_ammoCount;
        }

        public int GetTargetingConeAngle()
        {
            return this.m_targetingConeAngle;
        }

        public LogicData GetPreferredTargetData()
        {
            return this.m_preferredTargetData;
        }

        public LogicEffectData GetHitEffect()
        {
            return this.m_hitEffectData;
        }

        public LogicEffectData GetHitEffect2()
        {
            return this.m_hitEffect2Data;
        }

        public LogicEffectData GetHitEffectActive()
        {
            return this.m_hitEffectActiveData;
        }

        public LogicEffectData GetAttackEffect()
        {
            return this.m_attackEffectData;
        }

        public LogicEffectData GetAttackEffect2()
        {
            return this.m_attackEffect2Data;
        }

        public LogicEffectData GetAltAttackEffect()
        {
            return this.m_altAttackEffectData;
        }

        public LogicEffectData GetAttackEffectLv2()
        {
            return this.m_attackEffectLv2Data;
        }

        public LogicEffectData GetAttackEffectLv3()
        {
            return this.m_attackEffectLv3Data;
        }

        public LogicEffectData GetTransitionEffectLv2()
        {
            return this.m_transitionEffectLv2Data;
        }

        public LogicEffectData GetTransitionEffectLv3()
        {
            return this.m_transitionEffectLv3Data;
        }

        public LogicEffectData GetPreAttackEffect()
        {
            return this.m_preAttackEffectData;
        }

        public LogicEffectData GetBecomesTargetableEffect()
        {
            return this.m_becomesTargetableEffectData;
        }

        public LogicEffectData GetHideEffect()
        {
            return this.m_hideEffectData;
        }

        public LogicEffectData GetSummonEffect()
        {
            return this.m_summonEffectData;
        }

        public LogicEffectData GetAttackEffectShared()
        {
            return this.m_attackEffectSharedData;
        }

        public LogicProjectileData GetProjectile(bool alt, int variant)
        {
            LogicArrayList<LogicProjectileData> projectileData = alt ? this.m_altProjectileData : this.m_projectileData;

            if (projectileData.Size() > variant)
            {
                return projectileData[variant];
            }

            return null;
        }

        public int GetNumProjectileVariants(bool alt)
        {
            return alt ? this.m_altProjectileData.Size() : this.m_projectileData.Size();
        }

        public LogicArrayList<int> GetProjectileVariantByTargetMaxHP()
        {
            return this.m_projectileVariantByTargetMaxHP;
        }

        public LogicData GetDamageMultiplierTarget()
        {
            return this.m_damageMultiplierTargetData;
        }

        public int GetDPSFromBurstAttack(bool alt, int extraDamage)
        {
            int damage = this.m_damage;
            int burstCount = this.m_burstCount;
            int burstDelay = this.m_burstDelay;
            int attackSpeed = this.m_attackSpeed + this.m_cooldownOverride;

            if (alt)
            {
                damage = this.m_altDamage;
                burstCount = this.m_altBurstCount;
                burstDelay = this.m_altBurstDelay;
                attackSpeed = LogicMath.Max(this.m_altAttackSpeed, 0) + this.m_cooldownOverride;
            }

            return LogicGamePlayUtil.GetDPSFromBurstAttack(damage + extraDamage, burstCount, burstDelay, attackSpeed);
        }

        public bool HasBurstAttack(bool alt)
        {
            return (alt ? this.m_altBurstCount : this.m_burstCount) > 1;
        }

        public LogicCharacterData GetSummonTroop()
        {
            return this.m_summonTroopData;
        }

        public LogicProjectileData GetRageProjectile()
        {
            return this.m_rageProjectileData;
        }

        public int GetPushback()
        {
            return this.m_pushback;
        }

        public int GetAttackSpeed()
        {
            return this.m_attackSpeed;
        }

        public int GetAltAttackSpeed()
        {
            return this.m_altAttackSpeed;
        }

        public int GetPrepareSpeed()
        {
            return this.m_prepareSpeed;
        }

        public int GetAttackRange(bool alt)
        {
            if (alt)
            {
                return this.m_altAttackRange;
            }

            return this.m_attackRange;
        }

        public int GetDamageRadius()
        {
            return this.m_damageRadius;
        }

        public int GetDamage2Radius()
        {
            return this.m_damage2Radius;
        }

        public int GetSwitchTimeLv2()
        {
            return this.m_switchTimeLv2;
        }

        public int GetSwitchTimeLv3()
        {
            return this.m_switchTimeLv3;
        }

        public int GetStatusEffectTime()
        {
            return this.m_statusEffectTime;
        }

        public int GetSpeedMod()
        {
            return this.m_speedMod;
        }

        public int GetHitSpellLevel()
        {
            return this.m_hitSpellLevel;
        }

        public int GetDamage2Min()
        {
            return this.m_damage2Min;
        }

        public int GetDamage2FalloffStart()
        {
            return this.m_damage2FalloffStart;
        }

        public int GetDamage2FalloffEnd()
        {
            return this.m_damage2FalloffEnd;
        }

        public int GetAlternatePickNewTargetDelay()
        {
            return this.m_alternatePickNewTargetDelay;
        }

        public int GetShockwaveArcLength()
        {
            return this.m_shockwaveArcLength;
        }

        public int GetShockwaveExpandRadius()
        {
            return this.m_shockwaveExpandRadius;
        }

        public int GetPenetratingRadius()
        {
            return this.m_penetratingRadius;
        }

        public int GetPenetratingExtraRange()
        {
            return this.m_penetratingExtraRange;
        }

        public int GetTargetGroupsRadius()
        {
            return this.m_targetGroupsRadius;
        }

        public int GetTargetGroupsRange()
        {
            return this.m_targetGroupsRange;
        }

        public int GetTargetGroupsMinWeight()
        {
            return this.m_targetGroupsMinWeight;
        }

        public int GetWakeUpSpace()
        {
            return this.m_wakeUpSpace;
        }

        public int GetWakeUpSpeed()
        {
            return this.m_wakeUpSpeed;
        }

        public int GetPreferredTargetDamageMod()
        {
            return this.m_preferredTargetDamageMod;
        }

        public int GetMinAttackRange()
        {
            return this.m_minAttackRange;
        }

        public int GetSummonTroopCount()
        {
            return this.m_summonTroopCount;
        }

        public int GetSummonCooldown()
        {
            return this.m_summonCooldown;
        }

        public int GetSummonLimit()
        {
            return this.m_summonLimit;
        }

        public int GetProjectileBounces()
        {
            return this.m_projectileBounces;
        }

        public int GetBurstCount()
        {
            return this.m_burstCount;
        }

        public int GetBurstDelay()
        {
            return this.m_burstDelay;
        }

        public int GetAltBurstCount()
        {
            return this.m_altBurstCount;
        }

        public int GetAltBurstDelay()
        {
            return this.m_altBurstDelay;
        }

        public int GetDummyProjectileCount()
        {
            return this.m_dummyProjectileCount;
        }

        public int GetChainAttackDistance()
        {
            return this.m_chainAttackDistance;
        }

        public int GetNewTargetAttackDelay()
        {
            return this.m_newTargetAttackDelay;
        }

        public bool GetTrackAirTargets(bool alt)
        {
            if (alt)
            {
                return this.m_altAirTargets;
            }

            return this.m_airTargets;
        }

        public bool GetTrackGroundTargets(bool alt)
        {
            if (alt)
            {
                return this.m_altGroundTargets;
            }

            return this.m_groundTargets;
        }

        public bool IsSelfAsAoeCenter()
        {
            return this.m_selfAsAoeCenter;
        }

        public bool IsIncreasingDamage()
        {
            return this.m_increasingDamage;
        }

        public bool GetPreventsHealing()
        {
            return this.m_preventsHealing;
        }

        public bool IsPenetratingProjectile()
        {
            return this.m_penetratingProjectile;
        }

        public bool GetTargetGroups()
        {
            return this.m_targetGroups;
        }

        public bool GetFightWithGroups()
        {
            return this.m_fightWithGroups;
        }

        public bool GetPreferredTargetNoTargeting()
        {
            return this.m_preferredTargetNoTargeting;
        }

        public bool GetSpawnOnAttack()
        {
            return this.m_spawnOnAttack;
        }

        public bool GetMultiTargets(bool alt)
        {
            return alt ? this.m_altMultiTargets : this.m_multiTargets;
        }

        public LogicAttackerItemData Clone()
        {
            LogicAttackerItemData cloned = new LogicAttackerItemData();
            cloned.CreateReferences(this.m_row, this.m_data, this.m_index);
            return cloned;
        }

        public void AddAttackRange(int value)
        {
            this.m_attackRange += value;
            this.m_altAttackRange += value;
        }

        public void ApplyWeaponData(LogicWeaponComponentData weaponData)
        {
            this.m_attackRange = weaponData.GetAttackRange();
            this.m_attackSpeed = weaponData.GetAttackSpeed() - weaponData.GetCooldownOverride();
            this.m_cooldownOverride = weaponData.GetCooldownOverride();
            this.m_damage = weaponData.GetDamage();
            this.m_projectileData.Clear();

            if (weaponData.GetProjectile() != null)
            {
                this.m_projectileData.Add(weaponData.GetProjectile());
            }

            this.m_attackEffectData = weaponData.GetAttackEffect();
            this.m_attackEffect2Data = weaponData.GetAttackEffect2();
            this.m_hitEffectData = weaponData.GetHitEffect();
            this.m_airTargets = weaponData.GetAirTargets();
            this.m_groundTargets = weaponData.GetGroundTargets();
            this.m_multiTargets = weaponData.GetMultiTargets();
            this.m_numMultiTargets = weaponData.GetNumMultiTargets();
            this.m_multiHitsTarget = weaponData.GetMultiHitsTarget();
            this.m_pushback = weaponData.GetPushback();
            this.m_selfAsAoeCenter = weaponData.GetSelfAsAoeCenter();
            this.m_customTargetHitBuildingInRange = weaponData.GetCustomTargetHitBuildingInRange();
            this.m_onlyHealDamagedTargets = weaponData.GetOnlyHealDamagedTargets();
            this.m_useHealthToHeal = weaponData.GetUseHealthToHeal();
            this.m_useHealthToHealPercentModifier = weaponData.GetUseHealthToHealPercentModifier();
        }

        public int GetPushbackTime()
        {
            return this.m_pushbackTime;
        }

        public int GetPushbackHousingLimit()
        {
            return this.m_pushbackHousingLimit;
        }

        public bool GetMultiHitsTarget()
        {
            return this.m_multiHitsTarget;
        }

        public int GetNumMultiTargets(bool alt)
        {
            if (this.GetMultiTargets(alt))
            {
                return alt ? this.m_altNumMultiTargets : this.m_numMultiTargets;
            }

            return 1;
        }

        public int GetDefaultProjectileVariant()
        {
            return this.m_defaultProjectileVariant;
        }

        public bool GetSplashAirAndGround()
        {
            return this.m_splashAirAndGround;
        }

        public int GetSummonTime()
        {
            return this.m_summonTime;
        }

        public int GetSummonDelay()
        {
            return this.m_summonDelay;
        }

        public int GetSummonLifetimeLimit()
        {
            return this.m_summonLifetimeLimit;
        }

        public bool GetDiesWhenSpawnLimitReached()
        {
            return this.m_diesWhenSpawnLimitReached;
        }

        public bool GetConsumeDebrisOnSummon()
        {
            return this.m_consumeDebrisOnSummon;
        }

        public int GetDebrisSummonCompletionTime()
        {
            return this.m_debrisSummonCompletionTime;
        }

        public int GetSummonPattern()
        {
            return this.m_summonPattern;
        }

        public int GetChainAttackDepth()
        {
            return this.m_chainAttackDepth;
        }

        public int GetChainAttackFactor()
        {
            return this.m_chainAttackFactor;
        }

        public int GetChainAttackDamageReductionPercent()
        {
            return this.m_chainAttackDamageReductionPercent;
        }

        public int GetChainAttackDelay()
        {
            return this.m_chainAttackDelay;
        }

        public int GetChainShootingDistance()
        {
            return this.m_chainShootingDistance;
        }

        public int GetActivateCombatOnDamageTaken()
        {
            return this.m_activateCombatOnDamageTaken;
        }

        public int GetActivateAfterSeconds()
        {
            return this.m_activateAfterSeconds;
        }

        public int GetCombatActivationDelay()
        {
            return this.m_combatActivationDelay;
        }

        public bool CanAttackWhileMoving()
        {
            return this.m_canAttackWhileMoving;
        }

        public int GetDamageMultiplierPercent()
        {
            return this.m_damageMultiplierPercent;
        }

        public int GetFrostOnHitTime()
        {
            return this.m_frostOnHitTime;
        }

        public int GetFrostOnHitPercent()
        {
            return this.m_frostOnHitPercent;
        }

        public int GetDamageReductionToStorages()
        {
            return this.m_damageReductionToStorages;
        }

        public int GetHeroDamageMultiplier()
        {
            return this.m_heroDamageMultiplier;
        }

        public bool GetImmuneToHealing()
        {
            return this.m_immuneToHealing;
        }

        public bool GetPreferHeroes()
        {
            return this.m_preferHeroes;
        }

        public bool GetPreferMasterTarget()
        {
            return this.m_preferMasterTarget;
        }

        public bool GetRandomizeTarget()
        {
            return this.m_randomizeTarget;
        }

        public bool GetSummonsInheritMaster()
        {
            return this.m_summonsInheritMaster;
        }

        public int GetDamagePermilHp()
        {
            return this.m_damagePermilHp;
        }

        public bool GetCustomTargetHitBuildingInRange()
        {
            return this.m_customTargetHitBuildingInRange;
        }

        public bool GetTargetableByGroundAndAir()
        {
            return this.m_targetableByGroundAndAir;
        }

        public bool HasMergeToCharacter()
        {
            return this.m_data.GetDataType() == LogicDataType.CHARACTER && ((LogicCharacterData) this.m_data).GetMergeToCharacter() != null;
        }

        public bool GetReflectsDamage()
        {
            return this.m_reflectsDamage;
        }

        public int GetSpikeDamagePermilHp()
        {
            return this.m_spikeDamagePermilHp;
        }

        public int GetSpikeCooldownMS()
        {
            return this.m_spikeCooldownMS;
        }

        public bool GetRetargetAfterHit()
        {
            return this.m_retargetAfterHit;
        }

        public bool GetOnlyHealDamagedTargets()
        {
            return this.m_onlyHealDamagedTargets;
        }

        public bool GetUseHealthToHeal()
        {
            return this.m_useHealthToHeal;
        }

        public int GetUseHealthToHealPercentModifier()
        {
            return this.m_useHealthToHealPercentModifier;
        }

        public bool GetTargetAlwaysValidDuringAttack()
        {
            return this.m_targetAlwaysValidDuringAttack;
        }

        public int GetTargetingImmunityMask()
        {
            return this.m_targetingImmunityMask;
        }

        public LogicEffectData GetChainAttackEffect()
        {
            return this.m_chainAttackEffectData;
        }

        public LogicEffectData GetNoAmmoEffect()
        {
            return this.m_noAmmoEffectData;
        }

        public LogicEffectData GetCombatActivationEffect()
        {
            return this.m_combatActivationEffectData;
        }
    }
}