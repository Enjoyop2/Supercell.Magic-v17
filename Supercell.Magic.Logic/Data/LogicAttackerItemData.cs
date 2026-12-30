using System;

using Supercell.Magic.Logic.Util;
using Supercell.Magic.Titan.CSV;
using Supercell.Magic.Titan.Debug;
using Supercell.Magic.Titan.Math;
using Supercell.Magic.Titan.Util;

namespace Supercell.Magic.Logic.Data
{
	public class LogicAttackerItemData
	{
		private LogicData m_data;
		private CSVRow m_row;

		private int i_index;

		private bool
			b_airTargets,
			b_groundTargets,
			b_altAttackMode,
			b_selfAsAoeCenter,
			b_increasingDamage,
			b_preventsHealing,
			b_penetratingProjectile,
			b_targetGroups,
			b_fightWithGroups,
			b_preferredTargetNoTargeting,
			b_altAirTargets,
			b_altGroundTargets,
			b_altMultiTargets,
			b_spawnOnAttack,
			b_multiTargets,
			b_multiHitsTarget,
			b_splashAirAndGround;

		private int
			i_pushback,
			i_damage,
			i_attackSpeed,
			i_altAttackSpeed,
			i_cooldownOverride,
			i_prepareSpeed,
			i_damageLvl2,
			i_damageLvl3,
			i_altDamage,
			i_attackRange,
			i_damageRadius,
			i_ammoCount,
			i_altNumMultiTargets,
			i_switchTimeLv2,
			i_switchTimeLv3,
			i_statusEffectTime,
			i_speedMod,
			i_altAttackRange,
			i_shockwavePushStrength,
			i_hitSpellLevel,
			i_damage2,
			i_damage2Radius,
			i_damage2Delay,
			i_damage2Min,
			i_damage2FalloffStart,
			i_damage2FalloffEnd,
			i_alternatePickNewTargetDelay,
			i_shockwaveArcLength,
			i_shockwaveExpandRadius,
			i_targetingConeAngle,
			i_penetratingRadius,
			i_penetratingExtraRange,
			i_targetGroupsRadius,
			i_targetGroupsRange,
			i_targetGroupsMinWeight,
			i_wakeUpSpace,
			i_wakeUpSpeed,
			i_preferredTargetDamageMod,
			i_minAttackRange,
			i_summonTroopCount,
			i_summonCooldown,
			i_summonLimit,
			i_projectileBounces,
			i_burstCount,
			i_burstDelay,
			i_altBurstCount,
			i_altBurstDelay,
			i_dummyProjectileCount,
			i_chainAttackDistance,
			i_newTargetAttackDelay,
			i_pushbackTime,
			i_pushbackHousingLimit,
			i_numMultiTargets,
			i_defaultProjectileVariant,
			i_summonTime,
			i_summonDelay,
			i_chainAttackDepth;

		private int i_chainAttackFactor;
		private int i_chainAttackDamageReductionPercent;
		private int i_chainAttackDelay;
		private int i_chainShootingDistance;
		private int i_activateCombatOnDamageTaken;
		private int i_activateAfterSeconds;
		private int i_combatActivationDelay;
		private bool b_canAttackWhileMoving;
		private int i_damageMultiplierPercent;
		private int i_frostOnHitTime;
		private int i_frostOnHitPercent;
		private int i_damageReductionToStorages;
		private int i_heroDamageMultiplier;
		private bool b_immuneToHealing;
		private bool b_preferHeroes;
		private bool b_preferMasterTarget;
		private bool b_randomizeTarget;
		private bool b_summonsInheritMaster;
		private int i_damagePermilHp;
		private bool b_customTargetHitBuildingInRange;
		private bool b_meteoriteGolemSmall;
		private bool b_reflectsDamage;
		private bool b_retargetAfterHit;

		private LogicEffectData
			m_hitEffectData,
			m_hitEffect2Data,
			m_hitEffectActiveData,
			m_attackEffectData,
			m_attackEffect2Data,
			m_altAttackEffectData,
			m_attackEffectLv2Data,
			m_attackEffectLv3Data,
			m_transitionEffectLv2Data,
			m_transitionEffectLv3Data,
			m_preAttackEffectData,
			m_becomesTargetableEffectData,
			m_hideEffectData,
			m_summonEffectData,
			m_attackEffectSharedData,
			m_chainAttackEffectData,
			m_noAmmoEffectData,
			m_combatActivationEffectData;

		private LogicArrayList<LogicProjectileData>
			m_projectileData,
			m_altProjectileData;
	
		private LogicArrayList<int>
			m_projectileVariantByTargetMaxHP;

		private LogicData
			m_damageMultiplierTargetData,
			m_preferredTargetData;

		private LogicSpellData m_hitSpellData;
		private LogicCharacterData m_summonTroopData;
		private LogicProjectileData m_rageProjectileData;

		public void CreateReferences(CSVRow row, LogicData data, int idx)
		{
			m_row = row;
			m_data = data;
			i_index = idx;

			i_pushback = (row.GetClampedIntegerValue("Pushback", idx) << 9) / 100;
			b_airTargets = row.GetClampedBooleanValue("AirTargets", idx);
			b_groundTargets = row.GetClampedBooleanValue("GroundTargets", idx);
			b_altAttackMode = row.GetClampedBooleanValue("AltAttackMode", idx);
			i_damage = 100 * row.GetClampedIntegerValue("Damage", idx);

			int dps = row.GetClampedIntegerValue("DPS", idx);
			int attackSpeed = row.GetClampedIntegerValue("AttackSpeed", idx);
			int altDps = row.GetClampedIntegerValue("AltDPS", idx);
			int altAttackSpeed = row.GetClampedIntegerValue("AltAttackSpeed", idx);

			if (b_altAttackMode && altAttackSpeed == 0)
			{
				altAttackSpeed = attackSpeed;
			}

			int cooldownOverride = row.GetClampedIntegerValue("CoolDownOverride", idx);

			if (cooldownOverride == 0)
			{
				int tmp = (int)(((dps | i_damage) >> 31) & 0xFFFFFAEC) + 1500;

				if (attackSpeed > tmp)
				{
					cooldownOverride = attackSpeed - tmp;
				}
			}

			i_prepareSpeed = row.GetClampedIntegerValue("PrepareSpeed", idx);

			i_attackSpeed = attackSpeed - cooldownOverride;
			i_altAttackSpeed = altAttackSpeed - cooldownOverride;
			i_cooldownOverride = cooldownOverride;

			i_damageLvl2 = 100 * row.GetClampedIntegerValue("DamageLv2", idx);
			i_damageLvl3 = 100 * row.GetClampedIntegerValue("DamageLv3", idx);

			i_altDamage = i_damage;

			if (dps != 0)
			{
				if (altDps == 0)
				{
					altDps = dps;
				}

				i_damage = LogicGamePlayUtil.DPSToSingleHit(dps, i_attackSpeed + i_cooldownOverride);
				i_altDamage = LogicGamePlayUtil.DPSToSingleHit(altDps, i_altAttackSpeed + i_cooldownOverride);
				i_damageLvl2 = LogicGamePlayUtil.DPSToSingleHit(row.GetClampedIntegerValue("DPSLv2", idx), i_attackSpeed + i_cooldownOverride);
				i_damageLvl3 = LogicGamePlayUtil.DPSToSingleHit(row.GetClampedIntegerValue("DPSLv3", idx), i_attackSpeed + i_cooldownOverride);
			}

			m_hitEffectData = LogicDataTables.GetEffectByName(row.GetClampedValue("HitEffect", idx), data);
			m_hitEffect2Data = LogicDataTables.GetEffectByName(row.GetClampedValue("HitEffect2", idx), data);
			m_hitEffectActiveData = LogicDataTables.GetEffectByName(row.GetClampedValue("HitEffectActive", idx), data);

			i_attackRange = (row.GetClampedIntegerValue("AttackRange", idx) << 9) / 100;
			i_damageRadius = (row.GetClampedIntegerValue("DamageRadius", idx) << 9) / 100;

			m_attackEffectData = LogicDataTables.GetEffectByName(row.GetClampedValue("AttackEffect", idx), data);
			m_altAttackEffectData = LogicDataTables.GetEffectByName(row.GetClampedValue("AttackEffectAlt", idx), data);
			i_ammoCount = row.GetClampedIntegerValue("AmmoCount", idx);
			m_attackEffect2Data = LogicDataTables.GetEffectByName(row.GetClampedValue("AttackEffect2", idx), data);
			m_attackEffectLv2Data = LogicDataTables.GetEffectByName(row.GetClampedValue("AttackEffectLv2", idx), data);
			m_attackEffectLv3Data = LogicDataTables.GetEffectByName(row.GetClampedValue("AttackEffectLv3", idx), data);
			m_transitionEffectLv2Data = LogicDataTables.GetEffectByName(row.GetClampedValue("TransitionEffectLv2", idx), data);
			m_transitionEffectLv3Data = LogicDataTables.GetEffectByName(row.GetClampedValue("TransitionEffectLv3", idx), data);
			i_altNumMultiTargets = LogicMath.Max(row.GetClampedIntegerValue("AltNumMultiTargets", idx), 1);
			i_switchTimeLv2 = row.GetClampedIntegerValue("Lv2SwitchTime", idx);
			i_switchTimeLv3 = row.GetClampedIntegerValue("Lv3SwitchTime", idx);
			i_statusEffectTime = row.GetClampedIntegerValue("StatusEffectTime", idx);
			i_speedMod = row.GetClampedIntegerValue("SpeedMod", idx);
			i_altAttackRange = (row.GetClampedIntegerValue("AltAttackRange", idx) << 9) / 100;
			m_projectileData = new LogicArrayList<LogicProjectileData>();

			foreach (string name in row.GetClampedValue("Projectile", idx).Split(';', StringSplitOptions.RemoveEmptyEntries))
			{
				m_projectileData.Add(LogicDataTables.GetProjectileByName(name, data));
			}

			m_altProjectileData = new LogicArrayList<LogicProjectileData>();

			foreach (string name in row.GetClampedValue("AltProjectile", idx).Split(';', StringSplitOptions.RemoveEmptyEntries))
			{
				m_altProjectileData.Add(LogicDataTables.GetProjectileByName(name, data));
			}

			m_projectileVariantByTargetMaxHP = new LogicArrayList<int>();

			foreach (string value in row.GetValue("ProjectileVariantByTargetMaxHP", 0).Split(';', StringSplitOptions.RemoveEmptyEntries))
			{
				m_projectileVariantByTargetMaxHP.Add(LogicStringUtil.ConvertToInt(value));
			}

			i_shockwavePushStrength = row.GetClampedIntegerValue("ShockwavePushStrength", idx);
			m_hitSpellData = LogicDataTables.GetSpellByName(row.GetClampedValue("HitSpell", idx), data);
			i_hitSpellLevel = row.GetClampedIntegerValue("HitSpellLevel", idx);
			i_damage2 = 100 * row.GetClampedIntegerValue("Damage2", idx);
			i_damage2Radius = (row.GetClampedIntegerValue("Damage2Radius", idx) << 9) / 100;
			i_damage2Delay = row.GetClampedIntegerValue("Damage2Delay", idx);
			i_damage2Min = 100 * row.GetClampedIntegerValue("Damage2Min", idx);
			i_damage2FalloffStart = (row.GetClampedIntegerValue("Damage2FalloffStart", idx) << 9) / 100;
			i_damage2FalloffEnd = (row.GetClampedIntegerValue("Damage2FalloffEnd", idx) << 9) / 100;

			if (i_damage2FalloffEnd < i_damage2FalloffStart)
			{
				Debugger.Error("Building " + row.GetName() + " has falloff end less than falloff start!");
			}

			if (i_damage2FalloffEnd > i_damage2Radius)
			{
				Debugger.Error("Building " + row.GetName() + " has falloff end greater than the damage radius!");
			}

			m_preAttackEffectData = LogicDataTables.GetEffectByName(row.GetClampedValue("PreAttackEffect", idx), data);
			m_becomesTargetableEffectData = LogicDataTables.GetEffectByName(row.GetClampedValue("BecomesTargetableEffect", idx), data);
			b_increasingDamage = row.GetClampedBooleanValue("IncreasingDamage", idx);
			b_preventsHealing = row.GetClampedBooleanValue("PreventsHealing", idx);
			i_alternatePickNewTargetDelay = row.GetClampedIntegerValue("AlternatePickNewTargetDelay", idx);
			i_shockwaveArcLength = row.GetClampedIntegerValue("ShockwaveArcLength", idx);
			i_shockwaveExpandRadius = row.GetClampedIntegerValue("ShockwaveExpandRadius", idx);
			i_targetingConeAngle = row.GetClampedIntegerValue("TargetingConeAngle", idx);
			b_penetratingProjectile = row.GetClampedBooleanValue("PenetratingProjectile", idx);
			i_penetratingRadius = (row.GetClampedIntegerValue("PenetratingRadius", idx) << 9) / 100;
			i_penetratingExtraRange = (row.GetClampedIntegerValue("PenetratingExtraRange", idx) << 9) / 100;
			b_targetGroups = row.GetClampedBooleanValue("TargetGroups", idx);
			b_fightWithGroups = row.GetClampedBooleanValue("FightWithGroups", idx);
			i_targetGroupsRadius = (row.GetClampedIntegerValue("TargetGroupsRadius", idx) << 9) / 100;
			i_targetGroupsRange = (row.GetClampedIntegerValue("TargetGroupsRange", idx) << 9) / 100;
			i_targetGroupsMinWeight = row.GetClampedIntegerValue("TargetGroupsMinWeight", idx);
			i_wakeUpSpace = row.GetClampedIntegerValue("WakeUpSpace", idx);
			i_wakeUpSpeed = row.GetClampedIntegerValue("WakeUpSpeed", idx);
			m_preferredTargetData = LogicDataTables.GetCharacterByName(row.GetClampedValue("PreferredTarget", idx), data);
			i_preferredTargetDamageMod = row.GetClampedIntegerValue("PreferredTargetDamageMod", idx);
			b_preferredTargetNoTargeting = row.GetClampedBooleanValue("PreferredTargetNoTargeting", idx);
			b_altAirTargets = row.GetClampedBooleanValue("AltAirTargets", idx);
			b_altGroundTargets = row.GetClampedBooleanValue("AltGroundTargets", idx);
			b_altMultiTargets = row.GetClampedBooleanValue("AltMultiTargets", idx);
			i_minAttackRange = (row.GetClampedIntegerValue("MinAttackRange", idx) << 9) / 100;

			if (m_preferredTargetData == null)
			{
				m_preferredTargetData = LogicDataTables.GetBuildingClassByName(row.GetClampedValue("PreferedTargetBuildingClass", idx), data);

				if (m_preferredTargetData == null)
				{
					m_preferredTargetData = LogicDataTables.GetBuildingByName(row.GetClampedValue("PreferedTargetBuilding", idx), data);
				}

				i_preferredTargetDamageMod = row.GetClampedIntegerValue("PreferedTargetDamageMod", idx);

				if (i_preferredTargetDamageMod == 0)
				{
					i_preferredTargetDamageMod = 1;
				}
			}

			i_summonTroopCount = row.GetClampedIntegerValue("SummonTroopCount", idx);
			i_summonCooldown = row.GetClampedIntegerValue("SummonCooldown", idx);
			m_summonEffectData = LogicDataTables.GetEffectByName(row.GetClampedValue("SummonEffect", idx), data);
			i_summonLimit = row.GetClampedIntegerValue("SummonLimit", idx);
			m_summonTroopData = LogicDataTables.GetCharacterByName(row.GetClampedValue("SummonTroop", idx), data);
			b_spawnOnAttack = row.GetBooleanValue("SpawnOnAttack", 0);
			m_hideEffectData = LogicDataTables.GetEffectByName(row.GetClampedValue("HideEffect", idx), data);
			m_rageProjectileData = LogicDataTables.GetProjectileByName(row.GetClampedValue("RageProjectile", idx), data);
			i_projectileBounces = row.GetClampedIntegerValue("ProjectileBounces", idx);
			b_selfAsAoeCenter = row.GetClampedBooleanValue("SelfAsAoeCenter", idx);

			if (i_damage2Delay > i_cooldownOverride + i_attackSpeed)
			{
				Debugger.Error(row.GetName() + " has Damage2Delay greater than the attack speed!");
			}

			if (i_ammoCount > 0 && (i_attackSpeed & 63) != 0)
			{
				Debugger.Error(string.Format("Invalid attack speed {0} (must be multiple of 64)", i_attackSpeed));
			}

			i_burstCount = row.GetClampedIntegerValue("BurstCount", idx);
			i_burstDelay = row.GetClampedIntegerValue("BurstDelay", idx);
			i_altBurstCount = row.GetClampedIntegerValue("AltBurstCount", idx);
			i_altBurstDelay = row.GetClampedIntegerValue("AltBurstDelay", idx);
			i_dummyProjectileCount = row.GetClampedIntegerValue("DummyProjectileCount", idx);
			m_attackEffectSharedData = LogicDataTables.GetEffectByName(row.GetClampedValue("AttackEffectShared", idx), data);
			i_chainAttackDistance = (row.GetClampedIntegerValue("ChainAttackDistance", idx) << 9) / 100;
			i_newTargetAttackDelay = row.GetClampedIntegerValue("NewTargetAttackDelay", idx);

			if (i_newTargetAttackDelay != 0)
			{
				i_newTargetAttackDelay = LogicMath.Clamp(attackSpeed - i_newTargetAttackDelay, 0, attackSpeed);
			}

			i_pushbackTime = row.GetClampedIntegerValue("PushbackTime", idx);
			i_pushbackHousingLimit = row.GetClampedIntegerValue("PushbackHousingLimit", idx);
			b_multiTargets = row.GetClampedBooleanValue("MultiTargets", idx);
			b_multiHitsTarget = row.GetClampedBooleanValue("MultiHitsTarget", idx);
			i_numMultiTargets = LogicMath.Max(row.GetClampedIntegerValue("NumMultiTargets", idx), 1);
			i_defaultProjectileVariant = row.GetIntegerValue("DefaultProjectileVariant", 0) - 1;

			if (i_damageRadius > 0 && b_airTargets && b_groundTargets && m_projectileData.Size() > 0 && !m_projectileData[0].GetTrackTarget())
			{
				b_splashAirAndGround = row.GetClampedBooleanValue("SplashAirAndGround", idx);
			}

			i_summonTime = row.GetClampedIntegerValue("SummonTime", idx);
			i_summonDelay = row.GetClampedIntegerValue("SummonDelay", idx);
			i_chainAttackDepth = row.GetClampedIntegerValue("ChainAttackDepth", idx);
			i_chainAttackFactor = row.GetClampedIntegerValue("ChainAttackFactor", idx);
			i_chainAttackDamageReductionPercent = LogicMath.Clamp(row.GetClampedIntegerValue("ChainAttackDamageReductionPercent", idx), 0, 100);
			i_chainAttackDelay = row.GetClampedIntegerValue("ChainAttackDelay", idx);
			i_chainShootingDistance = row.GetClampedIntegerValue("ChainShootingDistance", idx);
			i_activateCombatOnDamageTaken = 100 * row.GetClampedIntegerValue("ActivateCombatOnDamageTaken", idx);
			i_activateAfterSeconds = row.GetClampedIntegerValue("ActivateAfterSeconds", idx);
			i_combatActivationDelay = row.GetClampedIntegerValue("CombatActivationDelay", idx);
			b_canAttackWhileMoving = row.GetClampedBooleanValue("CanAttackWhileMoving", idx);
			m_damageMultiplierTargetData = LogicDataTables.GetTable(data.IsCapitalObject() ? LogicDataType.CAPITAL_CHARACTER : LogicDataType.CHARACTER)
															   .GetDataByName(row.GetClampedValue("DamageMultiplierTarget", idx), null);

			if (m_damageMultiplierTargetData == null)
			{
				m_damageMultiplierTargetData = LogicDataTables.GetBuildingClassByName(row.GetClampedValue("DamageMultiplierTarget", idx), null);

				if (m_damageMultiplierTargetData == null)
				{
					m_damageMultiplierTargetData = LogicDataTables.GetBuildingByName(row.GetClampedValue("DamageMultiplierTarget", idx), data);
				}
			}

			i_damageMultiplierPercent = row.GetClampedIntegerValue("DamageMultiplierPercent", idx);
			i_frostOnHitTime = row.GetClampedIntegerValue("FrostOnHitTime", idx);
			i_frostOnHitPercent = row.GetClampedIntegerValue("FrostOnHitPercent", idx);
			i_damageReductionToStorages = row.GetIntegerValue("DamageReductionToStorages", 0);
			i_heroDamageMultiplier = row.GetClampedIntegerValue("HeroDamageMultiplier", idx);

			if (i_heroDamageMultiplier == 0)
			{
				i_heroDamageMultiplier = 100;
			}

			b_immuneToHealing = row.GetBooleanValue("ImmuneToHealing", 0);
			b_preferHeroes = row.GetBooleanValue("PreferHeroes", 0);
			b_preferMasterTarget = row.GetBooleanValue("PreferMasterTarget", 0);
			b_randomizeTarget = row.GetBooleanValue("RandomizeTarget", 0);
			b_summonsInheritMaster = row.GetBooleanValue("SummonsInheritMaster", 0);
			i_damagePermilHp = row.GetClampedIntegerValue("DamagePermilHp", idx);
			b_customTargetHitBuildingInRange = row.GetBooleanValue("CustomTargetHitBuildingInRange", 0);
			b_meteoriteGolemSmall = string.Equals("MeteoriteGolemSmall", row.GetName());
			b_reflectsDamage = row.GetBooleanValue("ReflectsDamage", 0);
			b_retargetAfterHit = row.GetBooleanValue("RetargetAfterHit", 0);
			m_chainAttackEffectData = LogicDataTables.GetEffectByName(row.GetClampedValue("ChainAttackEffect", idx), data);
			m_noAmmoEffectData = LogicDataTables.GetEffectByName(row.GetClampedValue("NoAmmoEffect", idx), data);
			m_combatActivationEffectData = LogicDataTables.GetEffectByName(row.GetClampedValue("CombatActivationEffect", idx), data);
		}

		public int GetDamage(int level)
		{
			Debugger.DoAssert((uint)level < 3, string.Empty);

			switch (level)
			{
				case 1:
					return i_damageLvl2;
				case 2:
					return i_damageLvl3;
				default:
					return i_damage;
			}
		}

		public int GetAltDamage(int level)
		{
			Debugger.DoAssert((uint)level < 3, string.Empty);
			return i_altDamage;
		}

		public int GetDPS(int level)
		{
			return LogicGamePlayUtil.SingleHitToDPS(GetDamage(level), i_attackSpeed + i_cooldownOverride);
		}

		public int GetAltDPS(int level)
		{
			return LogicGamePlayUtil.SingleHitToDPS(GetAltDamage(level), i_altAttackSpeed + i_cooldownOverride);
		}

		public int GetDamage2()
		{
			return i_damage2;
		}

		public int GetDamage2Delay()
		{
			return i_damage2Delay;
		}

		public int GetAttackCooldownOverride()
		{
			return i_cooldownOverride;
		}

		public int GetShockwavePushStrength()
		{
			return i_shockwavePushStrength;
		}

		public LogicSpellData GetHitSpell()
		{
			return m_hitSpellData;
		}

		public bool HasAlternativeAttackMode()
		{
			return b_altAttackMode;
		}

		public int GetAmmoCount()
		{
			return i_ammoCount;
		}

		public int GetTargetingConeAngle()
		{
			return i_targetingConeAngle;
		}

		public LogicData GetPreferredTargetData()
		{
			return m_preferredTargetData;
		}

		public LogicEffectData GetHitEffect()
		{
			return m_hitEffectData;
		}

		public LogicEffectData GetHitEffect2()
		{
			return m_hitEffect2Data;
		}

		public LogicEffectData GetHitEffectActive()
		{
			return m_hitEffectActiveData;
		}

		public LogicEffectData GetAttackEffect()
		{
			return m_attackEffectData;
		}

		public LogicEffectData GetAttackEffect2()
		{
			return m_attackEffect2Data;
		}

		public LogicEffectData GetAltAttackEffect()
		{
			return m_altAttackEffectData;
		}

		public LogicEffectData GetAttackEffectLv2()
		{
			return m_attackEffectLv2Data;
		}

		public LogicEffectData GetAttackEffectLv3()
		{
			return m_attackEffectLv3Data;
		}

		public LogicEffectData GetTransitionEffectLv2()
		{
			return m_transitionEffectLv2Data;
		}

		public LogicEffectData GetTransitionEffectLv3()
		{
			return m_transitionEffectLv3Data;
		}

		public LogicEffectData GetPreAttackEffect()
		{
			return m_preAttackEffectData;
		}

		public LogicEffectData GetBecomesTargetableEffect()
		{
			return m_becomesTargetableEffectData;
		}

		public LogicEffectData GetHideEffect()
		{
			return m_hideEffectData;
		}

		public LogicEffectData GetSummonEffect()
		{
			return m_summonEffectData;
		}

		public LogicEffectData GetAttackEffectShared()
		{
			return m_attackEffectSharedData;
		}

		public LogicProjectileData GetProjectile(bool alt, int variant)
		{
			LogicArrayList<LogicProjectileData> projectileData = alt ? m_altProjectileData : m_projectileData;

			if (projectileData.Size() > variant)
			{
				return projectileData[variant];
			}

			return null;
		}

		public int GetNumProjectileVariants(bool alt)
		{
			return alt ? m_altProjectileData.Size() : m_projectileData.Size();
		}

		public LogicArrayList<int> GetProjectileVariantByTargetMaxHP()
		{
			return m_projectileVariantByTargetMaxHP;
		}

		public LogicData GetDamageMultiplierTarget()
		{
			return m_damageMultiplierTargetData;
		}

		public int GetDPSFromBurstAttack(bool alt, int extraDamage)
		{
			int damage = i_damage;
			int burstCount = i_burstCount;
			int burstDelay = i_burstDelay;
			int attackSpeed = i_attackSpeed + i_cooldownOverride;

			if (alt)
			{
				damage = i_altDamage;
				burstCount = i_altBurstCount;
				burstDelay = i_altBurstDelay;
				attackSpeed = LogicMath.Max(i_altAttackSpeed, 0) + i_cooldownOverride;
			}

			int remainder = attackSpeed % 64;

			if (remainder > 0)
			{
				attackSpeed += 64 - remainder;
			}

			return LogicGamePlayUtil.SingleHitToDPS((damage + extraDamage) * burstCount, attackSpeed + burstDelay * (burstCount - 1) + (b_targetGroups ? 0 : burstDelay));
		}

		public bool HasBurstAttack(bool alt)
		{
			return (alt ? i_altBurstCount : i_burstCount) > 1;
		}

		public LogicCharacterData GetSummonTroop()
		{
			return m_summonTroopData;
		}

		public LogicProjectileData GetRageProjectile()
		{
			return m_rageProjectileData;
		}

		public int GetPushback()
		{
			return i_pushback;
		}

		public int GetAttackSpeed()
		{
			return i_attackSpeed;
		}

		public int GetAltAttackSpeed()
		{
			return i_altAttackSpeed;
		}

		public int GetPrepareSpeed()
		{
			return i_prepareSpeed;
		}

		public int GetAttackRange(bool alt)
		{
			if (alt)
			{
				return i_altAttackRange;
			}

			return i_attackRange;
		}

		public int GetDamageRadius()
		{
			return i_damageRadius;
		}

		public int GetDamage2Radius()
		{
			return i_damage2Radius;
		}

		public int GetSwitchTimeLv2()
		{
			return i_switchTimeLv2;
		}

		public int GetSwitchTimeLv3()
		{
			return i_switchTimeLv3;
		}

		public int GetStatusEffectTime()
		{
			return i_statusEffectTime;
		}

		public int GetSpeedMod()
		{
			return i_speedMod;
		}

		public int GetHitSpellLevel()
		{
			return i_hitSpellLevel;
		}

		public int GetDamage2Min()
		{
			return i_damage2Min;
		}

		public int GetDamage2FalloffStart()
		{
			return i_damage2FalloffStart;
		}

		public int GetDamage2FalloffEnd()
		{
			return i_damage2FalloffEnd;
		}

		public int GetAlternatePickNewTargetDelay()
		{
			return i_alternatePickNewTargetDelay;
		}

		public int GetShockwaveArcLength()
		{
			return i_shockwaveArcLength;
		}

		public int GetShockwaveExpandRadius()
		{
			return i_shockwaveExpandRadius;
		}

		public int GetPenetratingRadius()
		{
			return i_penetratingRadius;
		}

		public int GetPenetratingExtraRange()
		{
			return i_penetratingExtraRange;
		}

		public int GetTargetGroupsRadius()
		{
			return i_targetGroupsRadius;
		}

		public int GetTargetGroupsRange()
		{
			return i_targetGroupsRange;
		}

		public int GetTargetGroupsMinWeight()
		{
			return i_targetGroupsMinWeight;
		}

		public int GetWakeUpSpace()
		{
			return i_wakeUpSpace;
		}

		public int GetWakeUpSpeed()
		{
			return i_wakeUpSpeed;
		}

		public int GetPreferredTargetDamageMod()
		{
			return i_preferredTargetDamageMod;
		}

		public int GetMinAttackRange()
		{
			return i_minAttackRange;
		}

		public int GetSummonTroopCount()
		{
			return i_summonTroopCount;
		}

		public int GetSummonCooldown()
		{
			return i_summonCooldown;
		}

		public int GetSummonLimit()
		{
			return i_summonLimit;
		}

		public int GetProjectileBounces()
		{
			return i_projectileBounces;
		}

		public int GetBurstCount()
		{
			return i_burstCount;
		}

		public int GetBurstDelay()
		{
			return i_burstDelay;
		}

		public int GetAltBurstCount()
		{
			return i_altBurstCount;
		}

		public int GetAltBurstDelay()
		{
			return i_altBurstDelay;
		}

		public int GetDummyProjectileCount()
		{
			return i_dummyProjectileCount;
		}

		public int GetChainAttackDistance()
		{
			return i_chainAttackDistance;
		}

		public int GetNewTargetAttackDelay()
		{
			return i_newTargetAttackDelay;
		}

		public bool GetTrackAirTargets(bool alt)
		{
			if (alt)
			{
				return b_altAirTargets;
			}

			return b_airTargets;
		}

		public bool GetTrackGroundTargets(bool alt)
		{
			if (alt)
			{
				return b_altGroundTargets;
			}

			return b_groundTargets;
		}

		public bool IsSelfAsAoeCenter()
		{
			return b_selfAsAoeCenter;
		}

		public bool IsIncreasingDamage()
		{
			return b_increasingDamage;
		}

		public bool GetPreventsHealing()
		{
			return b_preventsHealing;
		}

		public bool IsPenetratingProjectile()
		{
			return b_penetratingProjectile;
		}

		public bool GetTargetGroups()
		{
			return b_targetGroups;
		}

		public bool GetFightWithGroups()
		{
			return b_fightWithGroups;
		}

		public bool GetPreferredTargetNoTargeting()
		{
			return b_preferredTargetNoTargeting;
		}

		public bool GetSpawnOnAttack()
		{
			return b_spawnOnAttack;
		}

		public bool GetMultiTargets(bool alt)
		{
			return alt ? b_altMultiTargets : b_multiTargets;
		}

		public LogicAttackerItemData Clone()
		{
			LogicAttackerItemData cloned = new LogicAttackerItemData();
			cloned.CreateReferences(m_row, m_data, i_index);
			return cloned;
		}

		public void AddAttackRange(int value)
		{
			i_attackRange += value;
			i_altAttackRange += value;
		}

		/// <summary>The weapon of a building replaces these values of its level. Only for a clone.</summary>
		public void ApplyWeaponData(LogicWeaponComponentData weaponData)
		{
			i_attackRange = weaponData.GetAttackRange();
			i_attackSpeed = weaponData.GetAttackSpeed() - weaponData.GetCooldownOverride();
			i_cooldownOverride = weaponData.GetCooldownOverride();
			i_damage = weaponData.GetDamage();
			m_projectileData.Clear();

			if (weaponData.GetProjectile() != null)
			{
				m_projectileData.Add(weaponData.GetProjectile());
			}

			m_attackEffectData = weaponData.GetAttackEffect();
			m_attackEffect2Data = weaponData.GetAttackEffect2();
			m_hitEffectData = weaponData.GetHitEffect();
			b_airTargets = weaponData.GetAirTargets();
			b_groundTargets = weaponData.GetGroundTargets();
			b_multiTargets = weaponData.GetMultiTargets();
			i_numMultiTargets = weaponData.GetNumMultiTargets();
			b_multiHitsTarget = weaponData.GetMultiHitsTarget();
			i_pushback = weaponData.GetPushback();
			b_selfAsAoeCenter = weaponData.GetSelfAsAoeCenter();
			b_customTargetHitBuildingInRange = weaponData.GetCustomTargetHitBuildingInRange();
		}

		public int GetPushbackTime()
		{
			return i_pushbackTime;
		}

		public int GetPushbackHousingLimit()
		{
			return i_pushbackHousingLimit;
		}

		public bool GetMultiHitsTarget()
		{
			return b_multiHitsTarget;
		}

		public int GetNumMultiTargets(bool alt)
		{
			if (GetMultiTargets(alt))
			{
				return alt ? i_altNumMultiTargets : i_numMultiTargets;
			}

			return 1;
		}

		public int GetDefaultProjectileVariant()
		{
			return i_defaultProjectileVariant;
		}

		public bool GetSplashAirAndGround()
		{
			return b_splashAirAndGround;
		}

		public int GetSummonTime()
		{
			return i_summonTime;
		}

		public int GetSummonDelay()
		{
			return i_summonDelay;
		}

		public int GetChainAttackDepth()
		{
			return i_chainAttackDepth;
		}

		public int GetChainAttackFactor()
		{
			return i_chainAttackFactor;
		}

		public int GetChainAttackDamageReductionPercent()
		{
			return i_chainAttackDamageReductionPercent;
		}

		public int GetChainAttackDelay()
		{
			return i_chainAttackDelay;
		}

		public int GetChainShootingDistance()
		{
			return i_chainShootingDistance;
		}

		public int GetActivateCombatOnDamageTaken()
		{
			return i_activateCombatOnDamageTaken;
		}

		public int GetActivateAfterSeconds()
		{
			return i_activateAfterSeconds;
		}

		public int GetCombatActivationDelay()
		{
			return i_combatActivationDelay;
		}

		public bool CanAttackWhileMoving()
		{
			return b_canAttackWhileMoving;
		}

		public int GetDamageMultiplierPercent()
		{
			return i_damageMultiplierPercent;
		}

		public int GetFrostOnHitTime()
		{
			return i_frostOnHitTime;
		}

		public int GetFrostOnHitPercent()
		{
			return i_frostOnHitPercent;
		}

		public int GetDamageReductionToStorages()
		{
			return i_damageReductionToStorages;
		}

		public int GetHeroDamageMultiplier()
		{
			return i_heroDamageMultiplier;
		}

		public bool GetImmuneToHealing()
		{
			return b_immuneToHealing;
		}

		public bool GetPreferHeroes()
		{
			return b_preferHeroes;
		}

		public bool GetPreferMasterTarget()
		{
			return b_preferMasterTarget;
		}

		public bool GetRandomizeTarget()
		{
			return b_randomizeTarget;
		}

		public bool GetSummonsInheritMaster()
		{
			return b_summonsInheritMaster;
		}

		public int GetDamagePermilHp()
		{
			return i_damagePermilHp;
		}

		public bool GetCustomTargetHitBuildingInRange()
		{
			return b_customTargetHitBuildingInRange;
		}

		public bool IsMeteoriteGolemSmall()
		{
			return b_meteoriteGolemSmall;
		}

		public bool GetReflectsDamage()
		{
			return b_reflectsDamage;
		}

		public bool GetRetargetAfterHit()
		{
			return b_retargetAfterHit;
		}

		public LogicEffectData GetChainAttackEffect()
		{
			return m_chainAttackEffectData;
		}

		public LogicEffectData GetNoAmmoEffect()
		{
			return m_noAmmoEffectData;
		}

		public LogicEffectData GetCombatActivationEffect()
		{
			return m_combatActivationEffectData;
		}
	}
}