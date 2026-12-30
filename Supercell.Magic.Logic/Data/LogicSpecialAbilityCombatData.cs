using Supercell.Magic.Logic.Util;
using Supercell.Magic.Titan.CSV;
using Supercell.Magic.Titan.Math;
using Supercell.Magic.Titan.Util;

namespace Supercell.Magic.Logic.Data
{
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

			m_exportName = row.GetClampedValue("ExportName", index);
			m_overrideExportName = row.GetClampedValue("OverrideExportName", index);
			m_overrideExportNameBase = row.GetClampedValue("OverrideExportNameBase", index);
			m_overrideTID = row.GetClampedValue("OverrideTID", index);
			m_overrideInfoTID = row.GetClampedValue("OverrideInfoTID", index);
			data.ParseStatBars(row.GetClampedValue("OverrideStatBars", index), m_overrideStatBars);
			string preview = row.GetClampedValue("OverridePreviewScenario", index);
			m_overridePreviewScenario = preview.Length > 0 ? LogicDataTables.GetPreviewScenarioByName(preview, data) : null;
			m_attackRange = (row.GetClampedIntegerValue("AttackRange", index) << 9) / 100;
			m_minAttackRange = (row.GetClampedIntegerValue("MinAttackRange", index) << 9) / 100;
			m_attackSpeed = row.GetClampedIntegerValue("AttackSpeed", index);
			m_singleHitDamage = LogicGamePlayUtil.DPSToSingleHit(row.GetClampedIntegerValue("DPS", index), m_attackSpeed);
			m_damage = 100 * row.GetClampedIntegerValue("Damage", index);
			m_damageRadius = (row.GetClampedIntegerValue("DamageRadius", index) << 9) / 100;
			m_preferedTargetBuildingClass = LogicDataTables.GetBuildingClassByName(row.GetClampedValue("PreferedTargetBuildingClass", index), data);
			m_secondaryTargetBuildingClass = LogicDataTables.GetBuildingClassByName(row.GetClampedValue("SecondaryTargetBuildingClass", index), data);
			m_pushback = (row.GetClampedIntegerValue("Pushback", index) << 9) / 100;
			m_coolDownOverride = row.GetClampedIntegerValue("CoolDownOverride", index);
			m_speed = (row.GetClampedIntegerValue("Speed", index) << 9) / 100;
			m_stunOnHitTime = row.GetClampedIntegerValue("StunOnHitTime", index);
			m_frostOnHitTime = row.GetClampedIntegerValue("FrostOnHitTime", index);
			m_frostOnHitPercent = row.GetClampedIntegerValue("FrostOnHitPercent", index);
			m_jumpHeightPercentage = row.GetClampedIntegerValue("JumpHeightPercentage", index);
			m_dieDamage = 100 * row.GetClampedIntegerValue("DieDamage", index);
			m_boostDamagePercentage = row.GetClampedIntegerValue("BoostDamagePercentage", index);
			m_extraDamageFlat = 100 * row.GetClampedIntegerValue("ExtraDamageFlat", index);
			m_extraDamagePercentageAgainstTarget = row.GetClampedIntegerValue("ExtraDamagePercentageAgainstTarget", index);
			m_speedBoost = (row.GetClampedIntegerValue("SpeedBoost", index) << 9) / 100;
			m_extraDamageTarget = LogicDataTables.GetBuildingClassByName(row.GetClampedValue("ExtraDamageTarget", index), data);
			m_healthOverride = 100 * row.GetClampedIntegerValue("HealthOverride", index);
			m_percentHealthIncrease = row.GetClampedIntegerValue("PercentHealthIncrease", index);
			m_attackEffect = LogicDataTables.GetEffectByName(row.GetClampedValue("AttackEffect", index), data);
			m_hitEffect = LogicDataTables.GetEffectByName(row.GetClampedValue("HitEffect", index), data);
			m_abilityEffect = LogicDataTables.GetEffectByName(row.GetClampedValue("AbilityEffect", index), data);
			m_activationEffect = LogicDataTables.GetEffectByName(row.GetClampedValue("ActivationEffect", index), data);
			m_preActivationDelayEffect = LogicDataTables.GetEffectByName(row.GetClampedValue("PreActivationDelayEffect", index), data);
			m_preDeactivationDelayEffect = LogicDataTables.GetEffectByName(row.GetClampedValue("PreDeactivationDelayEffect", index), data);
			m_activationCriteriaProgressEffect = LogicDataTables.GetEffectByName(row.GetClampedValue("ActivationCriteriaProgressEffect", index), data);
			m_auraSpell = LogicDataTables.GetSpellByName(row.GetClampedValue("AuraSpell", index), data);
			m_auraSpellLevel = LogicMath.Max(row.GetClampedIntegerValue("AuraSpellLevel", index), 1) - 1;
			m_selfSpell = LogicDataTables.GetSpellByName(row.GetClampedValue("SelfSpell", index), data);

			if (m_selfSpell != null)
			{
				m_selfSpellLevel = row.GetClampedIntegerValue("SelfSpellLevel", index) - 1;
			}

			m_increasingDamage = row.GetClampedBooleanValue("IncreasingDamage", index);
			m_projectileBounces = row.GetClampedIntegerValue("ProjectileBounces", index);
			m_chainShootingDistance = row.GetClampedIntegerValue("ChainShootingDistance", index);
			m_chainAttackFrostOrStunEnabled = row.GetClampedBooleanValue("ChainAttackFrostOrStunEnabled", index);
			m_chainAttackDistance = (row.GetClampedIntegerValue("ChainAttackDistance", index) << 9) / 100;
			m_chainAttackDepth = row.GetClampedIntegerValue("ChainAttackDepth", index);
			m_chainAttackFactor = row.GetClampedIntegerValue("ChainAttackFactor", index);
			m_chainAttackDelay = row.GetClampedIntegerValue("ChainAttackDelay", index);
			m_chainAttackDamageReductionPercent = row.GetClampedIntegerValue("ChainAttackDamageReductionPercent", index);
			m_chainAttackEffect = LogicDataTables.GetEffectByName(row.GetClampedValue("ChainAttackEffect", index), data);
			m_preAttackEffect = LogicDataTables.GetEffectByName(row.GetClampedValue("PreAttackEffect", index), data);
			m_fightWithGroups = row.GetClampedBooleanValue("FightWithGroups", index);

			string projectile = row.GetClampedValue("Projectile", index);

			if (projectile.Length != 0 && !string.Equals(projectile, "null", System.StringComparison.OrdinalIgnoreCase))
			{
				m_projectile = LogicDataTables.GetProjectileByName(projectile, data);
			}

			m_projectileOnActivation = LogicDataTables.GetProjectileByName(row.GetClampedValue("ProjectileOnActivation", index), data);
			m_projectileOnActivationDirection = row.GetClampedIntegerValue("ProjectileOnActivationDirection", index);
			m_projectileOnActivationCopyTarget = row.GetClampedBooleanValue("ProjectileOnActivationCopyTarget", index);
			m_penetratingExtraRange = row.GetClampedIntegerValue("PenetratingExtraRange", index);
			m_penetratingRadius = (row.GetClampedIntegerValue("PenetratingRadius", index) << 9) / 100;
			m_giveAbilityToCharacter = LogicDataTables.GetCharacterByName(row.GetClampedValue("GiveAbilityToCharacter", index), data);
			m_giveAbilityToMaster = row.GetClampedBooleanValue("GiveAbilityToMaster", index);
			m_givenAbility = LogicDataTables.GetSpecialAbilityByName(row.GetClampedValue("GivenAbility", index), data);
			m_givenAbilityLevel = LogicMath.Max(row.GetClampedIntegerValue("GivenAbilityLevel", index), 1) - 1;
			m_givenAbilityTargetsOwner = row.GetClampedBooleanValue("GivenAbilityTargetsOwner", index);
			m_airTargets = row.GetClampedBooleanValue("AirTargets", index);
			m_groundTargets = row.GetClampedBooleanValue("GroundTargets", index);
			m_multiTargets = row.GetClampedBooleanValue("MultiTargets", index);
			m_numMultiTargets = m_multiTargets ? LogicMath.Max(row.GetClampedIntegerValue("NumMultiTargets", index), 1) : 1;
			m_isJumper = row.GetClampedBooleanValue("IsJumper", index);
			m_smoothJump = row.GetClampedBooleanValue("SmoothJump", index);
			m_ignoreObstacles = row.GetClampedBooleanValue("IgnoreObstacles", index);
			m_reflectsDamage = row.GetClampedBooleanValue("ReflectsDamage", index);
			m_shieldProtectionPercent = row.GetClampedIntegerValue("ShieldProtectionPercent", index);
			m_trapShieldProtectionPercent = row.GetClampedIntegerValue("TrapShieldProtectionPercent", index);
			m_isInvisible = row.GetClampedBooleanValue("IsInvisible", index);
			m_healOnActivation = row.GetClampedIntegerValue("HealOnActivation", index);
			m_dontHealDuringPreactivateDelay = row.GetClampedBooleanValue("DontHealDuringPreactivateDelay", index);
			m_spawnedTroop = LogicDataTables.GetCharacterOrHeroByName(row.GetClampedValue("SpawnedTroop", index), data);
			m_troopCount = row.GetClampedIntegerValue("TroopCount", index);
			m_troopLevel = LogicMath.Max(row.GetClampedIntegerValue("TroopLevel", index), 1) - 1;
			m_spawnDelayBetweenHitsMS = row.GetClampedIntegerValue("SpawnDelayBetweenHitsMS", index);
			m_spawnnedTroopsPerHit = row.GetClampedIntegerValue("SpawnnedTroopsPerHit", index);
			m_copySpawnnedTroopLevelFromAvatar = row.GetClampedBooleanValue("CopySpawnnedTroopLevelFromAvatar", index);
			m_giveAbilityToSpawnedTroop = row.GetClampedBooleanValue("GiveAbilityToSpawnedTroop", index);
			m_spawnnedTroopsChancePercentage = row.GetClampedIntegerValue("SpawnnedTroopsChancePercentage", index);
			m_spawnnedTroopsPerDamage = row.GetClampedIntegerValue("SpawnnedTroopsPerDamage", index);

			m_spawnPattern = row.GetClampedValue("SpawnPattern", index).ToUpperInvariant() switch
			{
				"CIRCLE" => 1,
				"SEMICIRCLEBEHIND" => 2,
				"SEMICIRCLEINFRONT" => 3,
				"INFRONT" => 4,
				_ => 0
			};

			m_retargetAfterHit = row.GetClampedBooleanValue("RetargetAfterHit", index);
			m_burstCount = row.GetClampedIntegerValue("BurstCount", index);
			m_burstDelay = row.GetClampedIntegerValue("BurstDelay", index);
			m_selfDamagePerHit = 100 * row.GetClampedIntegerValue("SelfDamagePerHit", index);
			m_regeneration = 100 * row.GetClampedIntegerValue("Regeneration", index);
			m_regenerationTimeBetweenHitsMS = LogicMath.Max(row.GetClampedIntegerValue("RegenerationTimeBetweenHitsMS", index), 1);
			m_extraDamageTaken = 100 * row.GetClampedIntegerValue("ExtraDamageTaken", index);
			m_lootIncreasePercentage = row.GetClampedIntegerValue("LootIncreasePercentage", index);
			m_turnSpeed = row.GetClampedIntegerValue("TurnSpeed", index);
			m_fixedTargeting = row.GetClampedBooleanValue("FixedTargeting", index);
		}

		public bool HasProperty(int property)
		{
			return ((m_properties[property / 64] >> (property % 64)) & 1) != 0;
		}

		// 0x100A7E27C sums factor^i for i = 0 through depth - 1.
		public int GetChainAttackMaxTargets()
		{
			int targets = 0;
			int count = 1;

			for (int i = 0; i < m_chainAttackDepth; i++)
			{
				targets += count;
				count *= m_chainAttackFactor;
			}

			return targets;
		}

		// 0x100A7E2F0 prefers fixed damage to a converted DPS value.
		public int GetDPS()
		{
			int damage = m_damage > 0 ? m_damage : m_singleHitDamage;
			return LogicGamePlayUtil.SingleHitToDPS(m_numMultiTargets * damage, m_attackSpeed);
		}

		public bool IsConsideredAttackingAbility()
		{
			return m_damage > 0 ||
				   m_singleHitDamage > 0 ||
				   m_extraDamageFlat > 0 ||
				   m_dieDamage > 0 ||
				   m_increasingDamage ||
				   m_reflectsDamage ||
				   m_givenAbility != null && m_givenAbility.IsConsideredAttackingAbility(m_givenAbilityLevel) ||
				   m_auraSpell != null && m_auraSpell.IsConsideredAttackingSpell(m_auraSpellLevel, true) ||
				   m_selfSpell != null && m_selfSpell.IsConsideredAttackingSpell(m_selfSpellLevel, true) ||
				   m_spawnedTroop != null;
		}

		public string GetExportName()
		{
			return m_exportName;
		}

		public string GetOverrideExportName()
		{
			return m_overrideExportName;
		}

		public string GetOverrideExportNameBase()
		{
			return m_overrideExportNameBase;
		}

		public string GetOverrideTID()
		{
			return m_overrideTID;
		}

		public string GetOverrideInfoTID()
		{
			return m_overrideInfoTID;
		}

		public LogicArrayList<int> GetOverrideStatBars()
		{
			return m_overrideStatBars;
		}

		public LogicData GetOverridePreviewScenario()
		{
			return m_overridePreviewScenario;
		}

		public int GetAttackRange()
		{
			return m_attackRange;
		}

		public int GetMinAttackRange()
		{
			return m_minAttackRange;
		}

		public int GetAttackSpeed()
		{
			return m_attackSpeed;
		}

		/// <summary>The damage of one hit that comes from the damage per second.</summary>
		public int GetSingleHitDamage()
		{
			return m_singleHitDamage;
		}

		public int GetDamage()
		{
			return m_damage;
		}

		public int GetDamageRadius()
		{
			return m_damageRadius;
		}

		public LogicBuildingClassData GetPreferedTargetBuildingClass()
		{
			return m_preferedTargetBuildingClass;
		}

		public LogicBuildingClassData GetSecondaryTargetBuildingClass()
		{
			return m_secondaryTargetBuildingClass;
		}

		public int GetPushback()
		{
			return m_pushback;
		}

		public int GetCoolDownOverride()
		{
			return m_coolDownOverride;
		}

		public int GetSpeed()
		{
			return m_speed;
		}

		public int GetStunOnHitTime()
		{
			return m_stunOnHitTime;
		}

		public int GetFrostOnHitTime()
		{
			return m_frostOnHitTime;
		}

		public int GetFrostOnHitPercent()
		{
			return m_frostOnHitPercent;
		}

		public int GetJumpHeightPercentage()
		{
			return m_jumpHeightPercentage;
		}

		public int GetDieDamage()
		{
			return m_dieDamage;
		}

		public int GetBoostDamagePercentage()
		{
			return m_boostDamagePercentage;
		}

		public int GetExtraDamageFlat()
		{
			return m_extraDamageFlat;
		}

		public int GetExtraDamagePercentageAgainstTarget()
		{
			return m_extraDamagePercentageAgainstTarget;
		}

		public int GetSpeedBoost()
		{
			return m_speedBoost;
		}

		public LogicBuildingClassData GetExtraDamageTarget()
		{
			return m_extraDamageTarget;
		}

		/// <summary>The hitpoints that the owner gets instead of its own, times 100. Zero when it keeps them.</summary>
		public int GetHealthOverride()
		{
			return m_healthOverride;
		}

		public int GetPercentHealthIncrease()
		{
			return m_percentHealthIncrease;
		}

		public LogicEffectData GetAttackEffect()
		{
			return m_attackEffect;
		}

		public LogicEffectData GetHitEffect()
		{
			return m_hitEffect;
		}

		public LogicEffectData GetAbilityEffect()
		{
			return m_abilityEffect;
		}

		public LogicEffectData GetActivationEffect()
		{
			return m_activationEffect;
		}

		public LogicEffectData GetPreActivationDelayEffect()
		{
			return m_preActivationDelayEffect;
		}

		public LogicEffectData GetPreDeactivationDelayEffect()
		{
			return m_preDeactivationDelayEffect;
		}

		public LogicEffectData GetActivationCriteriaProgressEffect()
		{
			return m_activationCriteriaProgressEffect;
		}

		public LogicSpellData GetAuraSpell()
		{
			return m_auraSpell;
		}

		public int GetAuraSpellLevel()
		{
			return m_auraSpellLevel;
		}

		public LogicSpellData GetSelfSpell()
		{
			return m_selfSpell;
		}

		public int GetSelfSpellLevel()
		{
			return m_selfSpellLevel;
		}

		public bool GetIncreasingDamage()
		{
			return m_increasingDamage;
		}

		public int GetProjectileBounces()
		{
			return m_projectileBounces;
		}

		public int GetChainShootingDistance()
		{
			return m_chainShootingDistance;
		}

		public bool IsChainAttackFrostOrStunEnabled()
		{
			return m_chainAttackFrostOrStunEnabled;
		}

		public int GetChainAttackDistance()
		{
			return m_chainAttackDistance;
		}

		public int GetChainAttackDepth()
		{
			return m_chainAttackDepth;
		}

		public int GetChainAttackFactor()
		{
			return m_chainAttackFactor;
		}

		public int GetChainAttackDelay()
		{
			return m_chainAttackDelay;
		}

		public int GetChainAttackDamageReductionPercent()
		{
			return m_chainAttackDamageReductionPercent;
		}

		public LogicEffectData GetChainAttackEffect()
		{
			return m_chainAttackEffect;
		}

		public LogicEffectData GetPreAttackEffect()
		{
			return m_preAttackEffect;
		}

		public bool GetFightWithGroups()
		{
			return m_fightWithGroups;
		}

		public LogicProjectileData GetProjectile()
		{
			return m_projectile;
		}

		public LogicProjectileData GetProjectileOnActivation()
		{
			return m_projectileOnActivation;
		}

		public int GetProjectileOnActivationDirection()
		{
			return m_projectileOnActivationDirection;
		}

		public bool GetProjectileOnActivationCopyTarget()
		{
			return m_projectileOnActivationCopyTarget;
		}

		public int GetPenetratingExtraRange()
		{
			return m_penetratingExtraRange;
		}

		public int GetPenetratingRadius()
		{
			return m_penetratingRadius;
		}

		public LogicCharacterData GetGiveAbilityToCharacter()
		{
			return m_giveAbilityToCharacter;
		}

		public bool GetGiveAbilityToMaster()
		{
			return m_giveAbilityToMaster;
		}

		public LogicSpecialAbilityData GetGivenAbility()
		{
			return m_givenAbility;
		}

		public int GetGivenAbilityLevel()
		{
			return m_givenAbilityLevel;
		}

		public bool GetGivenAbilityTargetsOwner()
		{
			return m_givenAbilityTargetsOwner;
		}

		public bool GetAirTargets()
		{
			return m_airTargets;
		}

		public bool GetGroundTargets()
		{
			return m_groundTargets;
		}

		public bool GetMultiTargets()
		{
			return m_multiTargets;
		}

		public int GetNumMultiTargets()
		{
			return m_numMultiTargets;
		}

		public bool IsJumper()
		{
			return m_isJumper;
		}

		public bool GetSmoothJump()
		{
			return m_smoothJump;
		}

		public bool GetIgnoreObstacles()
		{
			return m_ignoreObstacles;
		}

		public bool GetReflectsDamage()
		{
			return m_reflectsDamage;
		}

		public int GetShieldProtectionPercent()
		{
			return m_shieldProtectionPercent;
		}

		public int GetTrapShieldProtectionPercent()
		{
			return m_trapShieldProtectionPercent;
		}

		public bool IsInvisible()
		{
			return m_isInvisible;
		}

		public int GetHealOnActivation()
		{
			return m_healOnActivation;
		}

		public bool GetDontHealDuringPreactivateDelay()
		{
			return m_dontHealDuringPreactivateDelay;
		}

		public LogicCharacterData GetSpawnedTroop()
		{
			return m_spawnedTroop;
		}

		public int GetTroopCount()
		{
			return m_troopCount;
		}

		public int GetTroopLevel()
		{
			return m_troopLevel;
		}

		public int GetSpawnDelayBetweenHitsMS()
		{
			return m_spawnDelayBetweenHitsMS;
		}

		public int GetSpawnnedTroopsPerHit()
		{
			return m_spawnnedTroopsPerHit;
		}

		public bool GetCopySpawnnedTroopLevelFromAvatar()
		{
			return m_copySpawnnedTroopLevelFromAvatar;
		}

		public bool GetGiveAbilityToSpawnedTroop()
		{
			return m_giveAbilityToSpawnedTroop;
		}

		public int GetSpawnnedTroopsChancePercentage()
		{
			return m_spawnnedTroopsChancePercentage;
		}

		public int GetSpawnnedTroopsPerDamage()
		{
			return m_spawnnedTroopsPerDamage;
		}

		/// <summary>0 like other spawns, 1 circle, 2 half circle behind, 3 half circle in front, 4 in front.</summary>
		public int GetSpawnPattern()
		{
			return m_spawnPattern;
		}

		public bool GetRetargetAfterHit()
		{
			return m_retargetAfterHit;
		}

		public int GetBurstCount()
		{
			return m_burstCount;
		}

		public int GetBurstDelay()
		{
			return m_burstDelay;
		}

		public int GetSelfDamagePerHit()
		{
			return m_selfDamagePerHit;
		}

		public int GetRegeneration()
		{
			return m_regeneration;
		}

		public int GetRegenerationTimeBetweenHitsMS()
		{
			return m_regenerationTimeBetweenHitsMS;
		}

		public int GetExtraDamageTaken()
		{
			return m_extraDamageTaken;
		}

		public int GetLootIncreasePercentage()
		{
			return m_lootIncreasePercentage;
		}

		public int GetTurnSpeed()
		{
			return m_turnSpeed;
		}

		public bool GetFixedTargeting()
		{
			return m_fixedTargeting;
		}
	}
}