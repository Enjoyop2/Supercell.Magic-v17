namespace Supercell.Magic.Logic.Data
{
    using Supercell.Magic.Logic.Util;
    using Supercell.Magic.Titan.CSV;
    using Supercell.Magic.Titan.Math;
    using Supercell.Magic.Titan.Util;

    /// <summary>What one level of an ability changes. A property is a column that the ability overrides.</summary>
    public class LogicSpecialAbilityCombatData
    {
        /// <summary>The column of every property. A level has the property when one of the levels up to it has a value there. DPS counts as Damage.</summary>
        private static readonly string[] PROPERTY_COLUMNS =
        {
            "AttackRange", // 0
            "MinAttackRange", // 1
            "CoolDownOverride", // 2
            "AttackSpeed", // 3
            "Damage", // 4
            "AirTargets", // 5
            "GroundTargets", // 6
            null, // 7
            "Pushback", // 8
            "Speed", // 9
            "Projectile", // 10
            "AuraSpell", // 11
            "IsJumper", // 12
            "FrostOnHitTime", // 13
            "AttackEffect", // 14
            "SmoothJump", // 15
            "JumpHeightPercentage", // 16
            "HitEffect", // 17
            "DamageRadius", // 18
            "PreferedTargetBuildingClass", // 19
            "IncreasingDamage", // 20
            "ProjectileBounces", // 21
            "ChainShootingDistance", // 22
            "ReflectsDamage", // 23
            "IgnoreObstacles", // 24
            "SelfSpell", // 25
            "ShieldProtectionPercent", // 26
            "TrapShieldProtectionPercent", // 27
            "DieDamage", // 28
            "GiveAbilityToCharacter", // 29
            "GiveAbilityToMaster", // 30
            "ChainAttackDistance", // 31
            "PreAttackEffect", // 32
            "FightWithGroups", // 33
            "IsInvisible", // 34
            "HealOnActivation", // 35
            "ProjectileOnActivation", // 36
            "SpawnedTroop", // 37
            "BoostDamagePercentage", // 38
            "ExtraDamageTarget", // 39
            "ExtraDamageFlat", // 40
            "PenetratingExtraRange", // 41
            "SpawnnedTroopsChancePercentage", // 42
            "SpawnnedTroopsPerDamage", // 43
            "Regeneration", // 44
            "ExtraDamageTaken", // 45
            "SpeedBoost", // 46
            "SelfDestruct", // 47
            "DisableAttacking", // 48
            "SecondaryTargetBuildingClass", // 49
            "DisableDefaultEquipment", // 50
            "Untargetable", // 51
            "AttachToMaster", // 52
            "HealthOverride", // 53
            "StunOnHitTime", // 54
            "DisableRetargeting", // 55
            "RetargetAfterHit", // 56
            "BurstCount", // 57
            "BurstDelay", // 58
            "OverrideExportName", // 59
            "OverrideExportNameBase", // 60
            "OverrideTID", // 61
            "OverrideInfoTID", // 62
            "OverrideStatBars", // 63
            "OverridePreviewScenario", // 64
            "PercentHealthIncrease", // 65
            "LootIncreasePercentage", // 66
            "TurnSpeed", // 67
            "FixedTargeting" // 68
        };

        private readonly long[] m_properties;

        private string m_exportName;
        private string m_overrideExportName;
        private string m_overrideExportNameBase;
        private string m_overrideTID;
        private string m_overrideInfoTID;
        private readonly LogicArrayList<int> m_overrideStatBars = new LogicArrayList<int>();
        private LogicData m_overridePreviewScenario;

        private int m_attackRange;
        private int m_minAttackRange;
        private int m_attackSpeed;
        private int m_singleHitDamage;
        private int m_damage;
        private int m_damageRadius;
        private LogicBuildingClassData m_preferedTargetBuildingClass;
        private LogicBuildingClassData m_secondaryTargetBuildingClass;
        private int m_pushback;
        private int m_coolDownOverride;
        private int m_speed;
        private int m_stunOnHitTime;
        private int m_frostOnHitTime;
        private int m_frostOnHitPercent;
        private int m_jumpHeightPercentage;
        private int m_dieDamage;
        private int m_boostDamagePercentage;
        private int m_extraDamageFlat;
        private int m_extraDamagePercentageAgainstTarget;
        private int m_speedBoost;
        private LogicBuildingClassData m_extraDamageTarget;
        private int m_healthOverride;
        private int m_percentHealthIncrease;
        private LogicEffectData m_attackEffect;
        private LogicEffectData m_hitEffect;
        private LogicEffectData m_abilityEffect;
        private LogicEffectData m_activationEffect;
        private LogicEffectData m_preActivationDelayEffect;
        private LogicEffectData m_preDeactivationDelayEffect;
        private LogicEffectData m_activationCriteriaProgressEffect;
        private LogicSpellData m_auraSpell;
        private int m_auraSpellLevel;
        private LogicSpellData m_selfSpell;
        private int m_selfSpellLevel;
        private bool m_increasingDamage;
        private int m_projectileBounces;
        private int m_chainShootingDistance;
        private bool m_chainAttackFrostOrStunEnabled;
        private int m_chainAttackDistance;
        private int m_chainAttackDepth;
        private int m_chainAttackFactor;
        private int m_chainAttackDelay;
        private int m_chainAttackDamageReductionPercent;
        private LogicEffectData m_chainAttackEffect;
        private LogicEffectData m_preAttackEffect;
        private bool m_fightWithGroups;
        private LogicProjectileData m_projectile;
        private LogicProjectileData m_projectileOnActivation;
        private int m_projectileOnActivationDirection;
        private bool m_projectileOnActivationCopyTarget;
        private int m_penetratingExtraRange;
        private int m_penetratingRadius;
        private LogicCharacterData m_giveAbilityToCharacter;
        private bool m_giveAbilityToMaster;
        private LogicSpecialAbilityData m_givenAbility;
        private int m_givenAbilityLevel;
        private bool m_givenAbilityTargetsOwner;
        private bool m_airTargets;
        private bool m_groundTargets;
        private bool m_multiTargets;
        private int m_numMultiTargets;
        private bool m_isJumper;
        private bool m_smoothJump;
        private bool m_ignoreObstacles;
        private bool m_reflectsDamage;
        private int m_shieldProtectionPercent;
        private int m_trapShieldProtectionPercent;
        private bool m_isInvisible;
        private int m_healOnActivation;
        private bool m_dontHealDuringPreactivateDelay;
        private LogicCharacterData m_spawnedTroop;
        private int m_troopCount;
        private int m_troopLevel;
        private int m_spawnDelayBetweenHitsMS;
        private int m_spawnnedTroopsPerHit;
        private bool m_copySpawnnedTroopLevelFromAvatar;
        private bool m_giveAbilityToSpawnedTroop;
        private int m_spawnnedTroopsChancePercentage;
        private int m_spawnnedTroopsPerDamage;
        private int m_spawnPattern;
        private bool m_retargetAfterHit;
        private int m_burstCount;
        private int m_burstDelay;
        private int m_selfDamagePerHit;
        private int m_regeneration;
        private int m_regenerationTimeBetweenHitsMS;
        private int m_extraDamageTaken;
        private int m_lootIncreasePercentage;
        private int m_turnSpeed;
        private bool m_fixedTargeting;

        public LogicSpecialAbilityCombatData()
        {
            this.m_properties = new long[2];
        }

        public void Load(CSVRow row, LogicData data, int index)
        {
            System.Array.Clear(this.m_properties);

            for (int i = 0; i < LogicSpecialAbilityCombatData.PROPERTY_COLUMNS.Length; i++)
            {
                if (LogicSpecialAbilityCombatData.PROPERTY_COLUMNS[i] != null)
                {
                    LoadProperty(i, LogicSpecialAbilityCombatData.PROPERTY_COLUMNS[i]);
                }
            }

            LoadProperty(4, "DPS");

            void LoadProperty(int property, string column)
            {
                int columnIndex = row.GetColumnIndexByName(column);

                for (int i = 0; i <= index; i++)
                {
                    if (row.GetValueAt(columnIndex, i).Length != 0)
                    {
                        this.m_properties[property / 64] |= 1L << (property % 64);
                        return;
                    }
                }
            }

            this.m_exportName = row.GetClampedValue("ExportName", index);
            this.m_overrideExportName = row.GetClampedValue("OverrideExportName", index);
            this.m_overrideExportNameBase = row.GetClampedValue("OverrideExportNameBase", index);
            this.m_overrideTID = row.GetClampedValue("OverrideTID", index);
            this.m_overrideInfoTID = row.GetClampedValue("OverrideInfoTID", index);
            data.ParseStatBars(row.GetClampedValue("OverrideStatBars", index), this.m_overrideStatBars);
            string preview = row.GetClampedValue("OverridePreviewScenario", index);
            this.m_overridePreviewScenario = preview.Length > 0 ? LogicDataTables.GetPreviewScenarioByName(preview, data) : null;
            this.m_attackRange = (row.GetClampedIntegerValue("AttackRange", index) << 9) / 100;
            this.m_minAttackRange = (row.GetClampedIntegerValue("MinAttackRange", index) << 9) / 100;
            this.m_attackSpeed = row.GetClampedIntegerValue("AttackSpeed", index);
            this.m_singleHitDamage = LogicGamePlayUtil.DPSToSingleHit(row.GetClampedIntegerValue("DPS", index), this.m_attackSpeed);
            this.m_damage = 100 * row.GetClampedIntegerValue("Damage", index);
            this.m_damageRadius = (row.GetClampedIntegerValue("DamageRadius", index) << 9) / 100;
            this.m_preferedTargetBuildingClass = LogicDataTables.GetBuildingClassByName(row.GetClampedValue("PreferedTargetBuildingClass", index), data);
            this.m_secondaryTargetBuildingClass = LogicDataTables.GetBuildingClassByName(row.GetClampedValue("SecondaryTargetBuildingClass", index), data);
            this.m_pushback = (row.GetClampedIntegerValue("Pushback", index) << 9) / 100;
            this.m_coolDownOverride = row.GetClampedIntegerValue("CoolDownOverride", index);
            this.m_speed = (row.GetClampedIntegerValue("Speed", index) << 9) / 100;
            this.m_stunOnHitTime = row.GetClampedIntegerValue("StunOnHitTime", index);
            this.m_frostOnHitTime = row.GetClampedIntegerValue("FrostOnHitTime", index);
            this.m_frostOnHitPercent = row.GetClampedIntegerValue("FrostOnHitPercent", index);
            this.m_jumpHeightPercentage = row.GetClampedIntegerValue("JumpHeightPercentage", index);
            this.m_dieDamage = 100 * row.GetClampedIntegerValue("DieDamage", index);
            this.m_boostDamagePercentage = row.GetClampedIntegerValue("BoostDamagePercentage", index);
            this.m_extraDamageFlat = 100 * row.GetClampedIntegerValue("ExtraDamageFlat", index);
            this.m_extraDamagePercentageAgainstTarget = row.GetClampedIntegerValue("ExtraDamagePercentageAgainstTarget", index);
            this.m_speedBoost = (row.GetClampedIntegerValue("SpeedBoost", index) << 9) / 100;
            this.m_extraDamageTarget = LogicDataTables.GetBuildingClassByName(row.GetClampedValue("ExtraDamageTarget", index), data);
            this.m_healthOverride = 100 * row.GetClampedIntegerValue("HealthOverride", index);
            this.m_percentHealthIncrease = row.GetClampedIntegerValue("PercentHealthIncrease", index);
            this.m_attackEffect = LogicDataTables.GetEffectByName(row.GetClampedValue("AttackEffect", index), data);
            this.m_hitEffect = LogicDataTables.GetEffectByName(row.GetClampedValue("HitEffect", index), data);
            this.m_abilityEffect = LogicDataTables.GetEffectByName(row.GetClampedValue("AbilityEffect", index), data);
            this.m_activationEffect = LogicDataTables.GetEffectByName(row.GetClampedValue("ActivationEffect", index), data);
            this.m_preActivationDelayEffect = LogicDataTables.GetEffectByName(row.GetClampedValue("PreActivationDelayEffect", index), data);
            this.m_preDeactivationDelayEffect = LogicDataTables.GetEffectByName(row.GetClampedValue("PreDeactivationDelayEffect", index), data);
            this.m_activationCriteriaProgressEffect = LogicDataTables.GetEffectByName(row.GetClampedValue("ActivationCriteriaProgressEffect", index), data);
            this.m_auraSpell = LogicDataTables.GetSpellByName(row.GetClampedValue("AuraSpell", index), data);
            this.m_auraSpellLevel = LogicMath.Max(row.GetClampedIntegerValue("AuraSpellLevel", index), 1) - 1;
            this.m_selfSpell = LogicDataTables.GetSpellByName(row.GetClampedValue("SelfSpell", index), data);

            if (this.m_selfSpell != null)
            {
                this.m_selfSpellLevel = row.GetClampedIntegerValue("SelfSpellLevel", index) - 1;
            }

            this.m_increasingDamage = row.GetClampedBooleanValue("IncreasingDamage", index);
            this.m_projectileBounces = row.GetClampedIntegerValue("ProjectileBounces", index);
            this.m_chainShootingDistance = row.GetClampedIntegerValue("ChainShootingDistance", index);
            this.m_chainAttackFrostOrStunEnabled = row.GetClampedBooleanValue("ChainAttackFrostOrStunEnabled", index);
            this.m_chainAttackDistance = (row.GetClampedIntegerValue("ChainAttackDistance", index) << 9) / 100;
            this.m_chainAttackDepth = row.GetClampedIntegerValue("ChainAttackDepth", index);
            this.m_chainAttackFactor = row.GetClampedIntegerValue("ChainAttackFactor", index);
            this.m_chainAttackDelay = row.GetClampedIntegerValue("ChainAttackDelay", index);
            this.m_chainAttackDamageReductionPercent = row.GetClampedIntegerValue("ChainAttackDamageReductionPercent", index);
            this.m_chainAttackEffect = LogicDataTables.GetEffectByName(row.GetClampedValue("ChainAttackEffect", index), data);
            this.m_preAttackEffect = LogicDataTables.GetEffectByName(row.GetClampedValue("PreAttackEffect", index), data);
            this.m_fightWithGroups = row.GetClampedBooleanValue("FightWithGroups", index);

            string projectile = row.GetClampedValue("Projectile", index);

            if (projectile.Length != 0 && !string.Equals(projectile, "null", System.StringComparison.OrdinalIgnoreCase))
            {
                this.m_projectile = LogicDataTables.GetProjectileByName(projectile, data);
            }

            this.m_projectileOnActivation = LogicDataTables.GetProjectileByName(row.GetClampedValue("ProjectileOnActivation", index), data);
            this.m_projectileOnActivationDirection = row.GetClampedIntegerValue("ProjectileOnActivationDirection", index);
            this.m_projectileOnActivationCopyTarget = row.GetClampedBooleanValue("ProjectileOnActivationCopyTarget", index);
            this.m_penetratingExtraRange = row.GetClampedIntegerValue("PenetratingExtraRange", index);
            this.m_penetratingRadius = (row.GetClampedIntegerValue("PenetratingRadius", index) << 9) / 100;
            this.m_giveAbilityToCharacter = LogicDataTables.GetCharacterByName(row.GetClampedValue("GiveAbilityToCharacter", index), data);
            this.m_giveAbilityToMaster = row.GetClampedBooleanValue("GiveAbilityToMaster", index);
            this.m_givenAbility = LogicDataTables.GetSpecialAbilityByName(row.GetClampedValue("GivenAbility", index), data);
            this.m_givenAbilityLevel = LogicMath.Max(row.GetClampedIntegerValue("GivenAbilityLevel", index), 1) - 1;
            this.m_givenAbilityTargetsOwner = row.GetClampedBooleanValue("GivenAbilityTargetsOwner", index);
            this.m_airTargets = row.GetClampedBooleanValue("AirTargets", index);
            this.m_groundTargets = row.GetClampedBooleanValue("GroundTargets", index);
            this.m_multiTargets = row.GetClampedBooleanValue("MultiTargets", index);
            this.m_numMultiTargets = this.m_multiTargets ? LogicMath.Max(row.GetClampedIntegerValue("NumMultiTargets", index), 1) : 1;
            this.m_isJumper = row.GetClampedBooleanValue("IsJumper", index);
            this.m_smoothJump = row.GetClampedBooleanValue("SmoothJump", index);
            this.m_ignoreObstacles = row.GetClampedBooleanValue("IgnoreObstacles", index);
            this.m_reflectsDamage = row.GetClampedBooleanValue("ReflectsDamage", index);
            this.m_shieldProtectionPercent = row.GetClampedIntegerValue("ShieldProtectionPercent", index);
            this.m_trapShieldProtectionPercent = row.GetClampedIntegerValue("TrapShieldProtectionPercent", index);
            this.m_isInvisible = row.GetClampedBooleanValue("IsInvisible", index);
            this.m_healOnActivation = row.GetClampedIntegerValue("HealOnActivation", index);
            this.m_dontHealDuringPreactivateDelay = row.GetClampedBooleanValue("DontHealDuringPreactivateDelay", index);
            this.m_spawnedTroop = LogicDataTables.GetCharacterOrHeroByName(row.GetClampedValue("SpawnedTroop", index), data);
            this.m_troopCount = row.GetClampedIntegerValue("TroopCount", index);
            this.m_troopLevel = LogicMath.Max(row.GetClampedIntegerValue("TroopLevel", index), 1) - 1;
            this.m_spawnDelayBetweenHitsMS = row.GetClampedIntegerValue("SpawnDelayBetweenHitsMS", index);
            this.m_spawnnedTroopsPerHit = row.GetClampedIntegerValue("SpawnnedTroopsPerHit", index);
            this.m_copySpawnnedTroopLevelFromAvatar = row.GetClampedBooleanValue("CopySpawnnedTroopLevelFromAvatar", index);
            this.m_giveAbilityToSpawnedTroop = row.GetClampedBooleanValue("GiveAbilityToSpawnedTroop", index);
            this.m_spawnnedTroopsChancePercentage = row.GetClampedIntegerValue("SpawnnedTroopsChancePercentage", index);
            this.m_spawnnedTroopsPerDamage = row.GetClampedIntegerValue("SpawnnedTroopsPerDamage", index);

            this.m_spawnPattern = row.GetClampedValue("SpawnPattern", index).ToUpperInvariant() switch
            {
                "CIRCLE" => 1,
                "SEMICIRCLEBEHIND" => 2,
                "SEMICIRCLEINFRONT" => 3,
                "INFRONT" => 4,
                _ => 0
            };

            this.m_retargetAfterHit = row.GetClampedBooleanValue("RetargetAfterHit", index);
            this.m_burstCount = row.GetClampedIntegerValue("BurstCount", index);
            this.m_burstDelay = row.GetClampedIntegerValue("BurstDelay", index);
            this.m_selfDamagePerHit = 100 * row.GetClampedIntegerValue("SelfDamagePerHit", index);
            this.m_regeneration = 100 * row.GetClampedIntegerValue("Regeneration", index);
            this.m_regenerationTimeBetweenHitsMS = LogicMath.Max(row.GetClampedIntegerValue("RegenerationTimeBetweenHitsMS", index), 1);
            this.m_extraDamageTaken = 100 * row.GetClampedIntegerValue("ExtraDamageTaken", index);
            this.m_lootIncreasePercentage = row.GetClampedIntegerValue("LootIncreasePercentage", index);
            this.m_turnSpeed = row.GetClampedIntegerValue("TurnSpeed", index);
            this.m_fixedTargeting = row.GetClampedBooleanValue("FixedTargeting", index);
        }

        public bool HasProperty(int property)
        {
            return ((this.m_properties[property / 64] >> (property % 64)) & 1) != 0;
        }

        // 0x100A7E27C sums factor^i for i = 0 through depth - 1.
        public int GetChainAttackMaxTargets()
        {
            int targets = 0;
            int count = 1;

            for (int i = 0; i < this.m_chainAttackDepth; i++)
            {
                targets += count;
                count *= this.m_chainAttackFactor;
            }

            return targets;
        }

        // 0x100A7E2F0 prefers fixed damage to a converted DPS value.
        public int GetDPS()
        {
            int damage = this.m_damage > 0 ? this.m_damage : this.m_singleHitDamage;
            return LogicGamePlayUtil.SingleHitToDPS(this.m_numMultiTargets * damage, this.m_attackSpeed);
        }

        public bool IsConsideredAttackingAbility()
        {
            return this.m_damage > 0 ||
                   this.m_singleHitDamage > 0 ||
                   this.m_extraDamageFlat > 0 ||
                   this.m_dieDamage > 0 ||
                   this.m_increasingDamage ||
                   this.m_reflectsDamage ||
                   this.m_givenAbility != null && this.m_givenAbility.IsConsideredAttackingAbility(this.m_givenAbilityLevel) ||
                   this.m_auraSpell != null && this.m_auraSpell.IsConsideredAttackingSpell(this.m_auraSpellLevel, true) ||
                   this.m_selfSpell != null && this.m_selfSpell.IsConsideredAttackingSpell(this.m_selfSpellLevel, true) ||
                   this.m_spawnedTroop != null;
        }

        public string GetExportName()
        {
            return this.m_exportName;
        }

        public string GetOverrideExportName()
        {
            return this.m_overrideExportName;
        }

        public string GetOverrideExportNameBase()
        {
            return this.m_overrideExportNameBase;
        }

        public string GetOverrideTID()
        {
            return this.m_overrideTID;
        }

        public string GetOverrideInfoTID()
        {
            return this.m_overrideInfoTID;
        }

        public LogicArrayList<int> GetOverrideStatBars()
        {
            return this.m_overrideStatBars;
        }

        public LogicData GetOverridePreviewScenario()
        {
            return this.m_overridePreviewScenario;
        }

        public int GetAttackRange()
        {
            return this.m_attackRange;
        }

        public int GetMinAttackRange()
        {
            return this.m_minAttackRange;
        }

        public int GetAttackSpeed()
        {
            return this.m_attackSpeed;
        }

        /// <summary>The damage of one hit that comes from the damage per second.</summary>
        public int GetSingleHitDamage()
        {
            return this.m_singleHitDamage;
        }

        public int GetDamage()
        {
            return this.m_damage;
        }

        public int GetDamageRadius()
        {
            return this.m_damageRadius;
        }

        public LogicBuildingClassData GetPreferedTargetBuildingClass()
        {
            return this.m_preferedTargetBuildingClass;
        }

        public LogicBuildingClassData GetSecondaryTargetBuildingClass()
        {
            return this.m_secondaryTargetBuildingClass;
        }

        public int GetPushback()
        {
            return this.m_pushback;
        }

        public int GetCoolDownOverride()
        {
            return this.m_coolDownOverride;
        }

        public int GetSpeed()
        {
            return this.m_speed;
        }

        public int GetStunOnHitTime()
        {
            return this.m_stunOnHitTime;
        }

        public int GetFrostOnHitTime()
        {
            return this.m_frostOnHitTime;
        }

        public int GetFrostOnHitPercent()
        {
            return this.m_frostOnHitPercent;
        }

        public int GetJumpHeightPercentage()
        {
            return this.m_jumpHeightPercentage;
        }

        public int GetDieDamage()
        {
            return this.m_dieDamage;
        }

        public int GetBoostDamagePercentage()
        {
            return this.m_boostDamagePercentage;
        }

        public int GetExtraDamageFlat()
        {
            return this.m_extraDamageFlat;
        }

        public int GetExtraDamagePercentageAgainstTarget()
        {
            return this.m_extraDamagePercentageAgainstTarget;
        }

        public int GetSpeedBoost()
        {
            return this.m_speedBoost;
        }

        public LogicBuildingClassData GetExtraDamageTarget()
        {
            return this.m_extraDamageTarget;
        }

        /// <summary>The hitpoints that the owner gets instead of its own, times 100. Zero when it keeps them.</summary>
        public int GetHealthOverride()
        {
            return this.m_healthOverride;
        }

        public int GetPercentHealthIncrease()
        {
            return this.m_percentHealthIncrease;
        }

        public LogicEffectData GetAttackEffect()
        {
            return this.m_attackEffect;
        }

        public LogicEffectData GetHitEffect()
        {
            return this.m_hitEffect;
        }

        public LogicEffectData GetAbilityEffect()
        {
            return this.m_abilityEffect;
        }

        public LogicEffectData GetActivationEffect()
        {
            return this.m_activationEffect;
        }

        public LogicEffectData GetPreActivationDelayEffect()
        {
            return this.m_preActivationDelayEffect;
        }

        public LogicEffectData GetPreDeactivationDelayEffect()
        {
            return this.m_preDeactivationDelayEffect;
        }

        public LogicEffectData GetActivationCriteriaProgressEffect()
        {
            return this.m_activationCriteriaProgressEffect;
        }

        public LogicSpellData GetAuraSpell()
        {
            return this.m_auraSpell;
        }

        public int GetAuraSpellLevel()
        {
            return this.m_auraSpellLevel;
        }

        public LogicSpellData GetSelfSpell()
        {
            return this.m_selfSpell;
        }

        public int GetSelfSpellLevel()
        {
            return this.m_selfSpellLevel;
        }

        public bool GetIncreasingDamage()
        {
            return this.m_increasingDamage;
        }

        public int GetProjectileBounces()
        {
            return this.m_projectileBounces;
        }

        public int GetChainShootingDistance()
        {
            return this.m_chainShootingDistance;
        }

        public bool IsChainAttackFrostOrStunEnabled()
        {
            return this.m_chainAttackFrostOrStunEnabled;
        }

        public int GetChainAttackDistance()
        {
            return this.m_chainAttackDistance;
        }

        public int GetChainAttackDepth()
        {
            return this.m_chainAttackDepth;
        }

        public int GetChainAttackFactor()
        {
            return this.m_chainAttackFactor;
        }

        public int GetChainAttackDelay()
        {
            return this.m_chainAttackDelay;
        }

        public int GetChainAttackDamageReductionPercent()
        {
            return this.m_chainAttackDamageReductionPercent;
        }

        public LogicEffectData GetChainAttackEffect()
        {
            return this.m_chainAttackEffect;
        }

        public LogicEffectData GetPreAttackEffect()
        {
            return this.m_preAttackEffect;
        }

        public bool GetFightWithGroups()
        {
            return this.m_fightWithGroups;
        }

        public LogicProjectileData GetProjectile()
        {
            return this.m_projectile;
        }

        public LogicProjectileData GetProjectileOnActivation()
        {
            return this.m_projectileOnActivation;
        }

        public int GetProjectileOnActivationDirection()
        {
            return this.m_projectileOnActivationDirection;
        }

        public bool GetProjectileOnActivationCopyTarget()
        {
            return this.m_projectileOnActivationCopyTarget;
        }

        public int GetPenetratingExtraRange()
        {
            return this.m_penetratingExtraRange;
        }

        public int GetPenetratingRadius()
        {
            return this.m_penetratingRadius;
        }

        public LogicCharacterData GetGiveAbilityToCharacter()
        {
            return this.m_giveAbilityToCharacter;
        }

        public bool GetGiveAbilityToMaster()
        {
            return this.m_giveAbilityToMaster;
        }

        public LogicSpecialAbilityData GetGivenAbility()
        {
            return this.m_givenAbility;
        }

        public int GetGivenAbilityLevel()
        {
            return this.m_givenAbilityLevel;
        }

        public bool GetGivenAbilityTargetsOwner()
        {
            return this.m_givenAbilityTargetsOwner;
        }

        public bool GetAirTargets()
        {
            return this.m_airTargets;
        }

        public bool GetGroundTargets()
        {
            return this.m_groundTargets;
        }

        public bool GetMultiTargets()
        {
            return this.m_multiTargets;
        }

        public int GetNumMultiTargets()
        {
            return this.m_numMultiTargets;
        }

        public bool IsJumper()
        {
            return this.m_isJumper;
        }

        public bool GetSmoothJump()
        {
            return this.m_smoothJump;
        }

        public bool GetIgnoreObstacles()
        {
            return this.m_ignoreObstacles;
        }

        public bool GetReflectsDamage()
        {
            return this.m_reflectsDamage;
        }

        public int GetShieldProtectionPercent()
        {
            return this.m_shieldProtectionPercent;
        }

        public int GetTrapShieldProtectionPercent()
        {
            return this.m_trapShieldProtectionPercent;
        }

        public bool IsInvisible()
        {
            return this.m_isInvisible;
        }

        public int GetHealOnActivation()
        {
            return this.m_healOnActivation;
        }

        public bool GetDontHealDuringPreactivateDelay()
        {
            return this.m_dontHealDuringPreactivateDelay;
        }

        public LogicCharacterData GetSpawnedTroop()
        {
            return this.m_spawnedTroop;
        }

        public int GetTroopCount()
        {
            return this.m_troopCount;
        }

        public int GetTroopLevel()
        {
            return this.m_troopLevel;
        }

        public int GetSpawnDelayBetweenHitsMS()
        {
            return this.m_spawnDelayBetweenHitsMS;
        }

        public int GetSpawnnedTroopsPerHit()
        {
            return this.m_spawnnedTroopsPerHit;
        }

        public bool GetCopySpawnnedTroopLevelFromAvatar()
        {
            return this.m_copySpawnnedTroopLevelFromAvatar;
        }

        public bool GetGiveAbilityToSpawnedTroop()
        {
            return this.m_giveAbilityToSpawnedTroop;
        }

        public int GetSpawnnedTroopsChancePercentage()
        {
            return this.m_spawnnedTroopsChancePercentage;
        }

        public int GetSpawnnedTroopsPerDamage()
        {
            return this.m_spawnnedTroopsPerDamage;
        }

        /// <summary>0 like other spawns, 1 circle, 2 half circle behind, 3 half circle in front, 4 in front.</summary>
        public int GetSpawnPattern()
        {
            return this.m_spawnPattern;
        }

        public bool GetRetargetAfterHit()
        {
            return this.m_retargetAfterHit;
        }

        public int GetBurstCount()
        {
            return this.m_burstCount;
        }

        public int GetBurstDelay()
        {
            return this.m_burstDelay;
        }

        public int GetSelfDamagePerHit()
        {
            return this.m_selfDamagePerHit;
        }

        public int GetRegeneration()
        {
            return this.m_regeneration;
        }

        public int GetRegenerationTimeBetweenHitsMS()
        {
            return this.m_regenerationTimeBetweenHitsMS;
        }

        public int GetExtraDamageTaken()
        {
            return this.m_extraDamageTaken;
        }

        public int GetLootIncreasePercentage()
        {
            return this.m_lootIncreasePercentage;
        }

        public int GetTurnSpeed()
        {
            return this.m_turnSpeed;
        }

        public bool GetFixedTargeting()
        {
            return this.m_fixedTargeting;
        }
    }
}
