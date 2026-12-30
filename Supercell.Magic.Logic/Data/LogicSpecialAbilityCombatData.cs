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

		private string s_exportName;
		private string s_overrideExportName;
		private string s_overrideExportNameBase;
		private string s_overrideTID;
		private string s_overrideInfoTID;
		private readonly LogicArrayList<int> m_overrideStatBars = new LogicArrayList<int>();
		private LogicData m_overridePreviewScenario;

		private int i_attackRange;
		private int i_minAttackRange;
		private int i_attackSpeed;
		private int i_singleHitDamage;
		private int i_damage;
		private int i_damageRadius;
		private LogicBuildingClassData m_preferedTargetBuildingClass;
		private LogicBuildingClassData m_secondaryTargetBuildingClass;
		private int i_pushback;
		private int i_coolDownOverride;
		private int i_speed;
		private int i_stunOnHitTime;
		private int i_frostOnHitTime;
		private int i_frostOnHitPercent;
		private int i_jumpHeightPercentage;
		private int i_dieDamage;
		private int i_boostDamagePercentage;
		private int i_extraDamageFlat;
		private int i_extraDamagePercentageAgainstTarget;
		private int i_speedBoost;
		private LogicBuildingClassData m_extraDamageTarget;
		private int i_healthOverride;
		private int i_percentHealthIncrease;
		private LogicEffectData m_attackEffect;
		private LogicEffectData m_hitEffect;
		private LogicEffectData m_abilityEffect;
		private LogicEffectData m_activationEffect;
		private LogicEffectData m_preActivationDelayEffect;
		private LogicEffectData m_preDeactivationDelayEffect;
		private LogicEffectData m_activationCriteriaProgressEffect;
		private LogicSpellData m_auraSpell;
		private int i_auraSpellLevel;
		private LogicSpellData m_selfSpell;
		private int i_selfSpellLevel;
		private bool b_increasingDamage;
		private int i_projectileBounces;
		private int i_chainShootingDistance;
		private bool b_chainAttackFrostOrStunEnabled;
		private int i_chainAttackDistance;
		private int i_chainAttackDepth;
		private int i_chainAttackFactor;
		private int i_chainAttackDelay;
		private int i_chainAttackDamageReductionPercent;
		private LogicEffectData m_chainAttackEffect;
		private LogicEffectData m_preAttackEffect;
		private bool b_fightWithGroups;
		private LogicProjectileData m_projectile;
		private LogicProjectileData m_projectileOnActivation;
		private int i_projectileOnActivationDirection;
		private bool b_projectileOnActivationCopyTarget;
		private int i_penetratingExtraRange;
		private int i_penetratingRadius;
		private LogicCharacterData m_giveAbilityToCharacter;
		private bool b_giveAbilityToMaster;
		private LogicSpecialAbilityData m_givenAbility;
		private int i_givenAbilityLevel;
		private bool b_givenAbilityTargetsOwner;
		private bool b_airTargets;
		private bool b_groundTargets;
		private bool b_multiTargets;
		private int i_numMultiTargets;
		private bool b_isJumper;
		private bool b_smoothJump;
		private bool b_ignoreObstacles;
		private bool b_reflectsDamage;
		private int i_shieldProtectionPercent;
		private int i_trapShieldProtectionPercent;
		private bool b_isInvisible;
		private int i_healOnActivation;
		private bool b_dontHealDuringPreactivateDelay;
		private LogicCharacterData m_spawnedTroop;
		private int i_troopCount;
		private int i_troopLevel;
		private int i_spawnDelayBetweenHitsMS;
		private int i_spawnnedTroopsPerHit;
		private bool b_copySpawnnedTroopLevelFromAvatar;
		private bool b_giveAbilityToSpawnedTroop;
		private int i_spawnnedTroopsChancePercentage;
		private int i_spawnnedTroopsPerDamage;
		private int i_spawnPattern;
		private bool b_retargetAfterHit;
		private int i_burstCount;
		private int i_burstDelay;
		private int i_selfDamagePerHit;
		private int i_regeneration;
		private int i_regenerationTimeBetweenHitsMS;
		private int i_extraDamageTaken;
		private int i_lootIncreasePercentage;
		private int i_turnSpeed;
		private bool b_fixedTargeting;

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

		public bool HasProperty(int property)
		{
			return ((m_properties[property / 64] >> (property % 64)) & 1) != 0;
		}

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

		public bool IsConsideredAttackingAbility()
		{
			return i_damage > 0 ||
				   i_singleHitDamage > 0 ||
				   i_extraDamageFlat > 0 ||
				   i_dieDamage > 0 ||
				   b_increasingDamage ||
				   b_reflectsDamage ||
				   m_givenAbility != null && m_givenAbility.IsConsideredAttackingAbility(i_givenAbilityLevel) ||
				   m_auraSpell != null && m_auraSpell.IsConsideredAttackingSpell(i_auraSpellLevel, true) ||
				   m_selfSpell != null && m_selfSpell.IsConsideredAttackingSpell(i_selfSpellLevel, true) ||
				   m_spawnedTroop != null;
		}

		public string GetExportName()
		{
			return s_exportName;
		}

		public string GetOverrideExportName()
		{
			return s_overrideExportName;
		}

		public string GetOverrideExportNameBase()
		{
			return s_overrideExportNameBase;
		}

		public string GetOverrideTID()
		{
			return s_overrideTID;
		}

		public string GetOverrideInfoTID()
		{
			return s_overrideInfoTID;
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
			return i_attackRange;
		}

		public int GetMinAttackRange()
		{
			return i_minAttackRange;
		}

		public int GetAttackSpeed()
		{
			return i_attackSpeed;
		}

		/// <summary>The damage of one hit that comes from the damage per second.</summary>
		public int GetSingleHitDamage()
		{
			return i_singleHitDamage;
		}

		public int GetDamage()
		{
			return i_damage;
		}

		public int GetDamageRadius()
		{
			return i_damageRadius;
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
			return i_pushback;
		}

		public int GetCoolDownOverride()
		{
			return i_coolDownOverride;
		}

		public int GetSpeed()
		{
			return i_speed;
		}

		public int GetStunOnHitTime()
		{
			return i_stunOnHitTime;
		}

		public int GetFrostOnHitTime()
		{
			return i_frostOnHitTime;
		}

		public int GetFrostOnHitPercent()
		{
			return i_frostOnHitPercent;
		}

		public int GetJumpHeightPercentage()
		{
			return i_jumpHeightPercentage;
		}

		public int GetDieDamage()
		{
			return i_dieDamage;
		}

		public int GetBoostDamagePercentage()
		{
			return i_boostDamagePercentage;
		}

		public int GetExtraDamageFlat()
		{
			return i_extraDamageFlat;
		}

		public int GetExtraDamagePercentageAgainstTarget()
		{
			return i_extraDamagePercentageAgainstTarget;
		}

		public int GetSpeedBoost()
		{
			return i_speedBoost;
		}

		public LogicBuildingClassData GetExtraDamageTarget()
		{
			return m_extraDamageTarget;
		}

		/// <summary>The hitpoints that the owner gets instead of its own, times 100. Zero when it keeps them.</summary>
		public int GetHealthOverride()
		{
			return i_healthOverride;
		}

		public int GetPercentHealthIncrease()
		{
			return i_percentHealthIncrease;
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
			return i_auraSpellLevel;
		}

		public LogicSpellData GetSelfSpell()
		{
			return m_selfSpell;
		}

		public int GetSelfSpellLevel()
		{
			return i_selfSpellLevel;
		}

		public bool GetIncreasingDamage()
		{
			return b_increasingDamage;
		}

		public int GetProjectileBounces()
		{
			return i_projectileBounces;
		}

		public int GetChainShootingDistance()
		{
			return i_chainShootingDistance;
		}

		public bool IsChainAttackFrostOrStunEnabled()
		{
			return b_chainAttackFrostOrStunEnabled;
		}

		public int GetChainAttackDistance()
		{
			return i_chainAttackDistance;
		}

		public int GetChainAttackDepth()
		{
			return i_chainAttackDepth;
		}

		public int GetChainAttackFactor()
		{
			return i_chainAttackFactor;
		}

		public int GetChainAttackDelay()
		{
			return i_chainAttackDelay;
		}

		public int GetChainAttackDamageReductionPercent()
		{
			return i_chainAttackDamageReductionPercent;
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
			return b_fightWithGroups;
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
			return i_projectileOnActivationDirection;
		}

		public bool GetProjectileOnActivationCopyTarget()
		{
			return b_projectileOnActivationCopyTarget;
		}

		public int GetPenetratingExtraRange()
		{
			return i_penetratingExtraRange;
		}

		public int GetPenetratingRadius()
		{
			return i_penetratingRadius;
		}

		public LogicCharacterData GetGiveAbilityToCharacter()
		{
			return m_giveAbilityToCharacter;
		}

		public bool GetGiveAbilityToMaster()
		{
			return b_giveAbilityToMaster;
		}

		public LogicSpecialAbilityData GetGivenAbility()
		{
			return m_givenAbility;
		}

		public int GetGivenAbilityLevel()
		{
			return i_givenAbilityLevel;
		}

		public bool GetGivenAbilityTargetsOwner()
		{
			return b_givenAbilityTargetsOwner;
		}

		public bool GetAirTargets()
		{
			return b_airTargets;
		}

		public bool GetGroundTargets()
		{
			return b_groundTargets;
		}

		public bool GetMultiTargets()
		{
			return b_multiTargets;
		}

		public int GetNumMultiTargets()
		{
			return i_numMultiTargets;
		}

		public bool IsJumper()
		{
			return b_isJumper;
		}

		public bool GetSmoothJump()
		{
			return b_smoothJump;
		}

		public bool GetIgnoreObstacles()
		{
			return b_ignoreObstacles;
		}

		public bool GetReflectsDamage()
		{
			return b_reflectsDamage;
		}

		public int GetShieldProtectionPercent()
		{
			return i_shieldProtectionPercent;
		}

		public int GetTrapShieldProtectionPercent()
		{
			return i_trapShieldProtectionPercent;
		}

		public bool IsInvisible()
		{
			return b_isInvisible;
		}

		public int GetHealOnActivation()
		{
			return i_healOnActivation;
		}

		public bool GetDontHealDuringPreactivateDelay()
		{
			return b_dontHealDuringPreactivateDelay;
		}

		public LogicCharacterData GetSpawnedTroop()
		{
			return m_spawnedTroop;
		}

		public int GetTroopCount()
		{
			return i_troopCount;
		}

		public int GetTroopLevel()
		{
			return i_troopLevel;
		}

		public int GetSpawnDelayBetweenHitsMS()
		{
			return i_spawnDelayBetweenHitsMS;
		}

		public int GetSpawnnedTroopsPerHit()
		{
			return i_spawnnedTroopsPerHit;
		}

		public bool GetCopySpawnnedTroopLevelFromAvatar()
		{
			return b_copySpawnnedTroopLevelFromAvatar;
		}

		public bool GetGiveAbilityToSpawnedTroop()
		{
			return b_giveAbilityToSpawnedTroop;
		}

		public int GetSpawnnedTroopsChancePercentage()
		{
			return i_spawnnedTroopsChancePercentage;
		}

		public int GetSpawnnedTroopsPerDamage()
		{
			return i_spawnnedTroopsPerDamage;
		}

		/// <summary>0 like other spawns, 1 circle, 2 half circle behind, 3 half circle in front, 4 in front.</summary>
		public int GetSpawnPattern()
		{
			return i_spawnPattern;
		}

		public bool GetRetargetAfterHit()
		{
			return b_retargetAfterHit;
		}

		public int GetBurstCount()
		{
			return i_burstCount;
		}

		public int GetBurstDelay()
		{
			return i_burstDelay;
		}

		public int GetSelfDamagePerHit()
		{
			return i_selfDamagePerHit;
		}

		public int GetRegeneration()
		{
			return i_regeneration;
		}

		public int GetRegenerationTimeBetweenHitsMS()
		{
			return i_regenerationTimeBetweenHitsMS;
		}

		public int GetExtraDamageTaken()
		{
			return i_extraDamageTaken;
		}

		public int GetLootIncreasePercentage()
		{
			return i_lootIncreasePercentage;
		}

		public int GetTurnSpeed()
		{
			return i_turnSpeed;
		}

		public bool GetFixedTargeting()
		{
			return b_fixedTargeting;
		}
	}
}