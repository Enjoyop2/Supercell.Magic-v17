using Supercell.Magic.Logic.Util;
using Supercell.Magic.Titan.CSV;
using Supercell.Magic.Titan.Math;
using Supercell.Magic.Titan.Util;

namespace Supercell.Magic.Logic.Data
{
	/// <summary>What one level of an ability changes. A property is a column that the ability overrides.</summary>
	public class LogicSpecialAbilityCombatData
	{
		private bool
			b_increasingDamage,
			b_chainAttackFrostOrStunEnabled,
			b_fightWithGroups,
			b_projectileOnActivationCopyTarget,
			b_giveAbilityToMaster,
			b_givenAbilityTargetsOwner,
			b_airTargets,
			b_groundTargets,
			b_multiTargets,
			b_isJumper,
			b_smoothJump,
			b_ignoreObstacles,
			b_reflectsDamage,
			b_isInvisible,
			b_dontHealDuringPreactivateDelay,
			b_copySpawnnedTroopLevelFromAvatar,
			b_giveAbilityToSpawnedTroop,
			b_retargetAfterHit,
			b_fixedTargeting;

		private int
			i_attackRange,
			i_minAttackRange,
			i_attackSpeed,
			i_singleHitDamage,
			i_damage,
			i_damageRadius,
			i_pushback,
			i_coolDownOverride,
			i_speed,
			i_stunOnHitTime,
			i_frostOnHitTime,
			i_frostOnHitPercent,
			i_jumpHeightPercentage,
			i_dieDamage,
			i_boostDamagePercentage,
			i_extraDamageFlat,
			i_extraDamagePercentageAgainstTarget,
			i_speedBoost,
			i_healthOverride,
			i_percentHealthIncrease,
			i_auraSpellLevel,
			i_selfSpellLevel,
			i_projectileBounces,
			i_chainShootingDistance,
			i_chainAttackDistance,
			i_chainAttackDepth,
			i_chainAttackFactor,
			i_chainAttackDelay,
			i_chainAttackDamageReductionPercent,
			i_projectileOnActivationDirection,
			i_penetratingExtraRange,
			i_penetratingRadius,
			i_givenAbilityLevel,
			i_numMultiTargets,
			i_shieldProtectionPercent,
			i_trapShieldProtectionPercent,
			i_healOnActivation,
			i_troopCount,
			i_troopLevel,
			i_spawnDelayBetweenHitsMS,
			i_spawnnedTroopsPerHit,
			i_spawnnedTroopsChancePercentage,
			i_spawnnedTroopsPerDamage,
			i_spawnPattern,
			i_burstCount,
			i_burstDelay,
			i_selfDamagePerHit,
			i_regeneration,
			i_regenerationTimeBetweenHitsMS,
			i_extraDamageTaken,
			i_lootIncreasePercentage,
			i_turnSpeed;

		private string
			s_exportName,
			s_overrideExportName,
			s_overrideExportNameBase,
			s_overrideTID,
			s_overrideInfoTID;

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

		private readonly LogicArrayList<int> m_overrideStatBars = new LogicArrayList<int>();
		private LogicData m_overridePreviewScenario;

		private LogicBuildingClassData m_preferedTargetBuildingClass;
		private LogicBuildingClassData m_secondaryTargetBuildingClass;
		private LogicBuildingClassData m_extraDamageTarget;
		private LogicEffectData m_attackEffect;
		private LogicEffectData m_hitEffect;
		private LogicEffectData m_abilityEffect;
		private LogicEffectData m_activationEffect;
		private LogicEffectData m_preActivationDelayEffect;
		private LogicEffectData m_preDeactivationDelayEffect;
		private LogicEffectData m_activationCriteriaProgressEffect;
		private LogicSpellData m_auraSpell;
		private LogicSpellData m_selfSpell;
		private LogicEffectData m_chainAttackEffect;
		private LogicEffectData m_preAttackEffect;
		private LogicProjectileData m_projectile;
		private LogicProjectileData m_projectileOnActivation;
		private LogicCharacterData m_giveAbilityToCharacter;
		private LogicSpecialAbilityData m_givenAbility;
		private LogicCharacterData m_spawnedTroop;

		public LogicSpecialAbilityCombatData()
		{
			m_properties = new long[2];
		}

		public void Load(CSVRow row, LogicData data, int index)
		{
			System.Array.Clear(m_properties);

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
						m_properties[property / 64] |= 1L << (property % 64);
						return;
					}
				}
			}

			s_exportName = row.GetClampedValue("ExportName", index);
			s_overrideExportName = row.GetClampedValue("OverrideExportName", index);
			s_overrideExportNameBase = row.GetClampedValue("OverrideExportNameBase", index);
			s_overrideTID = row.GetClampedValue("OverrideTID", index);
			s_overrideInfoTID = row.GetClampedValue("OverrideInfoTID", index);
			data.ParseStatBars(row.GetClampedValue("OverrideStatBars", index), m_overrideStatBars);
			string preview = row.GetClampedValue("OverridePreviewScenario", index);
			m_overridePreviewScenario = preview.Length > 0 ? LogicDataTables.GetPreviewScenarioByName(preview, data) : null;
			i_attackRange = (row.GetClampedIntegerValue("AttackRange", index) << 9) / 100;
			i_minAttackRange = (row.GetClampedIntegerValue("MinAttackRange", index) << 9) / 100;
			i_attackSpeed = row.GetClampedIntegerValue("AttackSpeed", index);
			i_singleHitDamage = LogicGamePlayUtil.DPSToSingleHit(row.GetClampedIntegerValue("DPS", index), i_attackSpeed);
			i_damage = 100 * row.GetClampedIntegerValue("Damage", index);
			i_damageRadius = (row.GetClampedIntegerValue("DamageRadius", index) << 9) / 100;
			m_preferedTargetBuildingClass = LogicDataTables.GetBuildingClassByName(row.GetClampedValue("PreferedTargetBuildingClass", index), data);
			m_secondaryTargetBuildingClass = LogicDataTables.GetBuildingClassByName(row.GetClampedValue("SecondaryTargetBuildingClass", index), data);
			i_pushback = (row.GetClampedIntegerValue("Pushback", index) << 9) / 100;
			i_coolDownOverride = row.GetClampedIntegerValue("CoolDownOverride", index);
			i_speed = (row.GetClampedIntegerValue("Speed", index) << 9) / 100;
			i_stunOnHitTime = row.GetClampedIntegerValue("StunOnHitTime", index);
			i_frostOnHitTime = row.GetClampedIntegerValue("FrostOnHitTime", index);
			i_frostOnHitPercent = row.GetClampedIntegerValue("FrostOnHitPercent", index);
			i_jumpHeightPercentage = row.GetClampedIntegerValue("JumpHeightPercentage", index);
			i_dieDamage = 100 * row.GetClampedIntegerValue("DieDamage", index);
			i_boostDamagePercentage = row.GetClampedIntegerValue("BoostDamagePercentage", index);
			i_extraDamageFlat = 100 * row.GetClampedIntegerValue("ExtraDamageFlat", index);
			i_extraDamagePercentageAgainstTarget = row.GetClampedIntegerValue("ExtraDamagePercentageAgainstTarget", index);
			i_speedBoost = (row.GetClampedIntegerValue("SpeedBoost", index) << 9) / 100;
			m_extraDamageTarget = LogicDataTables.GetBuildingClassByName(row.GetClampedValue("ExtraDamageTarget", index), data);
			i_healthOverride = 100 * row.GetClampedIntegerValue("HealthOverride", index);
			i_percentHealthIncrease = row.GetClampedIntegerValue("PercentHealthIncrease", index);
			m_attackEffect = LogicDataTables.GetEffectByName(row.GetClampedValue("AttackEffect", index), data);
			m_hitEffect = LogicDataTables.GetEffectByName(row.GetClampedValue("HitEffect", index), data);
			m_abilityEffect = LogicDataTables.GetEffectByName(row.GetClampedValue("AbilityEffect", index), data);
			m_activationEffect = LogicDataTables.GetEffectByName(row.GetClampedValue("ActivationEffect", index), data);
			m_preActivationDelayEffect = LogicDataTables.GetEffectByName(row.GetClampedValue("PreActivationDelayEffect", index), data);
			m_preDeactivationDelayEffect = LogicDataTables.GetEffectByName(row.GetClampedValue("PreDeactivationDelayEffect", index), data);
			m_activationCriteriaProgressEffect = LogicDataTables.GetEffectByName(row.GetClampedValue("ActivationCriteriaProgressEffect", index), data);
			m_auraSpell = LogicDataTables.GetSpellByName(row.GetClampedValue("AuraSpell", index), data);
			i_auraSpellLevel = LogicMath.Max(row.GetClampedIntegerValue("AuraSpellLevel", index), 1) - 1;
			m_selfSpell = LogicDataTables.GetSpellByName(row.GetClampedValue("SelfSpell", index), data);

			if (m_selfSpell != null)
			{
				i_selfSpellLevel = row.GetClampedIntegerValue("SelfSpellLevel", index) - 1;
			}

			b_increasingDamage = row.GetClampedBooleanValue("IncreasingDamage", index);
			i_projectileBounces = row.GetClampedIntegerValue("ProjectileBounces", index);
			i_chainShootingDistance = row.GetClampedIntegerValue("ChainShootingDistance", index);
			b_chainAttackFrostOrStunEnabled = row.GetClampedBooleanValue("ChainAttackFrostOrStunEnabled", index);
			i_chainAttackDistance = (row.GetClampedIntegerValue("ChainAttackDistance", index) << 9) / 100;
			i_chainAttackDepth = row.GetClampedIntegerValue("ChainAttackDepth", index);
			i_chainAttackFactor = row.GetClampedIntegerValue("ChainAttackFactor", index);
			i_chainAttackDelay = row.GetClampedIntegerValue("ChainAttackDelay", index);
			i_chainAttackDamageReductionPercent = row.GetClampedIntegerValue("ChainAttackDamageReductionPercent", index);
			m_chainAttackEffect = LogicDataTables.GetEffectByName(row.GetClampedValue("ChainAttackEffect", index), data);
			m_preAttackEffect = LogicDataTables.GetEffectByName(row.GetClampedValue("PreAttackEffect", index), data);
			b_fightWithGroups = row.GetClampedBooleanValue("FightWithGroups", index);

			string projectile = row.GetClampedValue("Projectile", index);

			if (projectile.Length != 0 && !string.Equals(projectile, "null", System.StringComparison.OrdinalIgnoreCase))
			{
				m_projectile = LogicDataTables.GetProjectileByName(projectile, data);
			}

			m_projectileOnActivation = LogicDataTables.GetProjectileByName(row.GetClampedValue("ProjectileOnActivation", index), data);
			i_projectileOnActivationDirection = row.GetClampedIntegerValue("ProjectileOnActivationDirection", index);
			b_projectileOnActivationCopyTarget = row.GetClampedBooleanValue("ProjectileOnActivationCopyTarget", index);
			i_penetratingExtraRange = row.GetClampedIntegerValue("PenetratingExtraRange", index);
			i_penetratingRadius = (row.GetClampedIntegerValue("PenetratingRadius", index) << 9) / 100;
			m_giveAbilityToCharacter = LogicDataTables.GetCharacterByName(row.GetClampedValue("GiveAbilityToCharacter", index), data);
			b_giveAbilityToMaster = row.GetClampedBooleanValue("GiveAbilityToMaster", index);
			m_givenAbility = LogicDataTables.GetSpecialAbilityByName(row.GetClampedValue("GivenAbility", index), data);
			i_givenAbilityLevel = LogicMath.Max(row.GetClampedIntegerValue("GivenAbilityLevel", index), 1) - 1;
			b_givenAbilityTargetsOwner = row.GetClampedBooleanValue("GivenAbilityTargetsOwner", index);
			b_airTargets = row.GetClampedBooleanValue("AirTargets", index);
			b_groundTargets = row.GetClampedBooleanValue("GroundTargets", index);
			b_multiTargets = row.GetClampedBooleanValue("MultiTargets", index);
			i_numMultiTargets = b_multiTargets ? LogicMath.Max(row.GetClampedIntegerValue("NumMultiTargets", index), 1) : 1;
			b_isJumper = row.GetClampedBooleanValue("IsJumper", index);
			b_smoothJump = row.GetClampedBooleanValue("SmoothJump", index);
			b_ignoreObstacles = row.GetClampedBooleanValue("IgnoreObstacles", index);
			b_reflectsDamage = row.GetClampedBooleanValue("ReflectsDamage", index);
			i_shieldProtectionPercent = row.GetClampedIntegerValue("ShieldProtectionPercent", index);
			i_trapShieldProtectionPercent = row.GetClampedIntegerValue("TrapShieldProtectionPercent", index);
			b_isInvisible = row.GetClampedBooleanValue("IsInvisible", index);
			i_healOnActivation = row.GetClampedIntegerValue("HealOnActivation", index);
			b_dontHealDuringPreactivateDelay = row.GetClampedBooleanValue("DontHealDuringPreactivateDelay", index);
			m_spawnedTroop = LogicDataTables.GetCharacterOrHeroByName(row.GetClampedValue("SpawnedTroop", index), data);
			i_troopCount = row.GetClampedIntegerValue("TroopCount", index);
			i_troopLevel = LogicMath.Max(row.GetClampedIntegerValue("TroopLevel", index), 1) - 1;
			i_spawnDelayBetweenHitsMS = row.GetClampedIntegerValue("SpawnDelayBetweenHitsMS", index);
			i_spawnnedTroopsPerHit = row.GetClampedIntegerValue("SpawnnedTroopsPerHit", index);
			b_copySpawnnedTroopLevelFromAvatar = row.GetClampedBooleanValue("CopySpawnnedTroopLevelFromAvatar", index);
			b_giveAbilityToSpawnedTroop = row.GetClampedBooleanValue("GiveAbilityToSpawnedTroop", index);
			i_spawnnedTroopsChancePercentage = row.GetClampedIntegerValue("SpawnnedTroopsChancePercentage", index);
			i_spawnnedTroopsPerDamage = row.GetClampedIntegerValue("SpawnnedTroopsPerDamage", index);

			i_spawnPattern = row.GetClampedValue("SpawnPattern", index).ToUpperInvariant() switch
			{
				"CIRCLE" => 1,
				"SEMICIRCLEBEHIND" => 2,
				"SEMICIRCLEINFRONT" => 3,
				"INFRONT" => 4,
				_ => 0
			};

			b_retargetAfterHit = row.GetClampedBooleanValue("RetargetAfterHit", index);
			i_burstCount = row.GetClampedIntegerValue("BurstCount", index);
			i_burstDelay = row.GetClampedIntegerValue("BurstDelay", index);
			i_selfDamagePerHit = 100 * row.GetClampedIntegerValue("SelfDamagePerHit", index);
			i_regeneration = 100 * row.GetClampedIntegerValue("Regeneration", index);
			i_regenerationTimeBetweenHitsMS = LogicMath.Max(row.GetClampedIntegerValue("RegenerationTimeBetweenHitsMS", index), 1);
			i_extraDamageTaken = 100 * row.GetClampedIntegerValue("ExtraDamageTaken", index);
			i_lootIncreasePercentage = row.GetClampedIntegerValue("LootIncreasePercentage", index);
			i_turnSpeed = row.GetClampedIntegerValue("TurnSpeed", index);
			b_fixedTargeting = row.GetClampedBooleanValue("FixedTargeting", index);
		}

		public bool HasProperty(int property) =>
			((m_properties[property / 64] >> (property % 64)) & 1) != 0;

		// 0x100A7E27C sums factor^i for i = 0 through depth - 1.
		public int GetChainAttackMaxTargets()
		{
			int targets = 0;
			int count = 1;

			for (int i = 0; i < i_chainAttackDepth; i++)
			{
				targets += count;
				count *= i_chainAttackFactor;
			}

			return targets;
		}

		// 0x100A7E2F0 prefers fixed damage to a converted DPS value.
		public int GetDPS()
		{
			int damage = i_damage > 0 ? i_damage : i_singleHitDamage;
			return LogicGamePlayUtil.SingleHitToDPS(i_numMultiTargets * damage, i_attackSpeed);
		}

		public bool IsConsideredAttackingAbility() =>
			i_damage > 0 || i_singleHitDamage > 0 || i_extraDamageFlat > 0 || i_dieDamage > 0 || b_increasingDamage || b_reflectsDamage || m_givenAbility != null && m_givenAbility.IsConsideredAttackingAbility(i_givenAbilityLevel) || m_auraSpell != null && m_auraSpell.IsConsideredAttackingSpell(i_auraSpellLevel, true) || m_selfSpell != null && m_selfSpell.IsConsideredAttackingSpell(i_selfSpellLevel, true) || m_spawnedTroop != null;

		public string GetExportName() =>
			s_exportName;

		public string GetOverrideExportName() =>
			s_overrideExportName;

		public string GetOverrideExportNameBase() =>
			s_overrideExportNameBase;

		public string GetOverrideTID() =>
			s_overrideTID;

		public string GetOverrideInfoTID() =>
			s_overrideInfoTID;

		public LogicArrayList<int> GetOverrideStatBars() =>
			m_overrideStatBars;

		public LogicData GetOverridePreviewScenario() =>
			m_overridePreviewScenario;

		public int GetAttackRange() =>
			i_attackRange;

		public int GetMinAttackRange() =>
			i_minAttackRange;

		public int GetAttackSpeed() =>
			i_attackSpeed;

		/// <summary>The damage of one hit that comes from the damage per second.</summary>
		public int GetSingleHitDamage() =>
			i_singleHitDamage;

		public int GetDamage() =>
			i_damage;

		public int GetDamageRadius() =>
			i_damageRadius;

		public LogicBuildingClassData GetPreferedTargetBuildingClass() =>
			m_preferedTargetBuildingClass;

		public LogicBuildingClassData GetSecondaryTargetBuildingClass() =>
			m_secondaryTargetBuildingClass;

		public int GetPushback() =>
			i_pushback;

		public int GetCoolDownOverride() =>
			i_coolDownOverride;

		public int GetSpeed() =>
			i_speed;

		public int GetStunOnHitTime() =>
			i_stunOnHitTime;

		public int GetFrostOnHitTime() =>
			i_frostOnHitTime;

		public int GetFrostOnHitPercent() =>
			i_frostOnHitPercent;

		public int GetJumpHeightPercentage() =>
			i_jumpHeightPercentage;

		public int GetDieDamage() =>
			i_dieDamage;

		public int GetBoostDamagePercentage() =>
			i_boostDamagePercentage;

		public int GetExtraDamageFlat() =>
			i_extraDamageFlat;

		public int GetExtraDamagePercentageAgainstTarget() =>
			i_extraDamagePercentageAgainstTarget;

		public int GetSpeedBoost() =>
			i_speedBoost;

		public LogicBuildingClassData GetExtraDamageTarget() =>
			m_extraDamageTarget;

		/// <summary>The hitpoints that the owner gets instead of its own, times 100. Zero when it keeps them.</summary>
		public int GetHealthOverride() =>
			i_healthOverride;

		public int GetPercentHealthIncrease() =>
			i_percentHealthIncrease;

		public LogicEffectData GetAttackEffect() =>
			m_attackEffect;

		public LogicEffectData GetHitEffect() =>
			m_hitEffect;

		public LogicEffectData GetAbilityEffect() =>
			m_abilityEffect;

		public LogicEffectData GetActivationEffect() =>
			m_activationEffect;

		public LogicEffectData GetPreActivationDelayEffect() =>
			m_preActivationDelayEffect;

		public LogicEffectData GetPreDeactivationDelayEffect() =>
			m_preDeactivationDelayEffect;

		public LogicEffectData GetActivationCriteriaProgressEffect() =>
			m_activationCriteriaProgressEffect;

		public LogicSpellData GetAuraSpell() =>
			m_auraSpell;

		public int GetAuraSpellLevel() =>
			i_auraSpellLevel;

		public LogicSpellData GetSelfSpell() =>
			m_selfSpell;

		public int GetSelfSpellLevel() =>
			i_selfSpellLevel;

		public bool GetIncreasingDamage() =>
			b_increasingDamage;

		public int GetProjectileBounces() =>
			i_projectileBounces;

		public int GetChainShootingDistance() =>
			i_chainShootingDistance;

		public bool IsChainAttackFrostOrStunEnabled() =>
			b_chainAttackFrostOrStunEnabled;

		public int GetChainAttackDistance() =>
			i_chainAttackDistance;

		public int GetChainAttackDepth() =>
			i_chainAttackDepth;

		public int GetChainAttackFactor() =>
			i_chainAttackFactor;

		public int GetChainAttackDelay() =>
			i_chainAttackDelay;

		public int GetChainAttackDamageReductionPercent() =>
			i_chainAttackDamageReductionPercent;

		public LogicEffectData GetChainAttackEffect() =>
			m_chainAttackEffect;

		public LogicEffectData GetPreAttackEffect() =>
			m_preAttackEffect;

		public bool GetFightWithGroups() =>
			b_fightWithGroups;

		public LogicProjectileData GetProjectile() =>
			m_projectile;

		public LogicProjectileData GetProjectileOnActivation() =>
			m_projectileOnActivation;

		public int GetProjectileOnActivationDirection() =>
			i_projectileOnActivationDirection;

		public bool GetProjectileOnActivationCopyTarget() =>
			b_projectileOnActivationCopyTarget;

		public int GetPenetratingExtraRange() =>
			i_penetratingExtraRange;

		public int GetPenetratingRadius() =>
			i_penetratingRadius;

		public LogicCharacterData GetGiveAbilityToCharacter() =>
			m_giveAbilityToCharacter;

		public bool GetGiveAbilityToMaster() =>
			b_giveAbilityToMaster;

		public LogicSpecialAbilityData GetGivenAbility() =>
			m_givenAbility;

		public int GetGivenAbilityLevel() =>
			i_givenAbilityLevel;

		public bool GetGivenAbilityTargetsOwner() =>
			b_givenAbilityTargetsOwner;

		public bool GetAirTargets() =>
			b_airTargets;

		public bool GetGroundTargets() =>
			b_groundTargets;

		public bool GetMultiTargets() =>
			b_multiTargets;

		public int GetNumMultiTargets() =>
			i_numMultiTargets;

		public bool IsJumper() =>
			b_isJumper;

		public bool GetSmoothJump() =>
			b_smoothJump;

		public bool GetIgnoreObstacles() =>
			b_ignoreObstacles;

		public bool GetReflectsDamage() =>
			b_reflectsDamage;

		public int GetShieldProtectionPercent() =>
			i_shieldProtectionPercent;

		public int GetTrapShieldProtectionPercent() =>
			i_trapShieldProtectionPercent;

		public bool IsInvisible() =>
			b_isInvisible;

		public int GetHealOnActivation() =>
			i_healOnActivation;

		public bool GetDontHealDuringPreactivateDelay() =>
			b_dontHealDuringPreactivateDelay;

		public LogicCharacterData GetSpawnedTroop() =>
			m_spawnedTroop;

		public int GetTroopCount() =>
			i_troopCount;

		public int GetTroopLevel() =>
			i_troopLevel;

		public int GetSpawnDelayBetweenHitsMS() =>
			i_spawnDelayBetweenHitsMS;

		public int GetSpawnnedTroopsPerHit() =>
			i_spawnnedTroopsPerHit;

		public bool GetCopySpawnnedTroopLevelFromAvatar() =>
			b_copySpawnnedTroopLevelFromAvatar;

		public bool GetGiveAbilityToSpawnedTroop() =>
			b_giveAbilityToSpawnedTroop;

		public int GetSpawnnedTroopsChancePercentage() =>
			i_spawnnedTroopsChancePercentage;

		public int GetSpawnnedTroopsPerDamage() =>
			i_spawnnedTroopsPerDamage;

		/// <summary>0 like other spawns, 1 circle, 2 half circle behind, 3 half circle in front, 4 in front.</summary>
		public int GetSpawnPattern() =>
			i_spawnPattern;

		public bool GetRetargetAfterHit() =>
			b_retargetAfterHit;

		public int GetBurstCount() =>
			i_burstCount;

		public int GetBurstDelay() =>
			i_burstDelay;

		public int GetSelfDamagePerHit() =>
			i_selfDamagePerHit;

		public int GetRegeneration() =>
			i_regeneration;

		public int GetRegenerationTimeBetweenHitsMS() =>
			i_regenerationTimeBetweenHitsMS;

		public int GetExtraDamageTaken() =>
			i_extraDamageTaken;

		public int GetLootIncreasePercentage() =>
			i_lootIncreasePercentage;

		public int GetTurnSpeed() =>
			i_turnSpeed;

		public bool GetFixedTargeting() =>
			b_fixedTargeting;
	}
}