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
		private bool m_meteoriteGolemSmall;
		private bool m_reflectsDamage;
		private bool m_retargetAfterHit;
		private LogicEffectData m_chainAttackEffectData;
		private LogicEffectData m_noAmmoEffectData;
		private LogicEffectData m_combatActivationEffectData;

		public void CreateReferences(CSVRow row, LogicData data, int idx)
		{
			m_row = row;
			m_data = data;
			m_index = idx;

			m_pushback = (row.GetClampedIntegerValue("Pushback", idx) << 9) / 100;
			m_airTargets = row.GetClampedBooleanValue("AirTargets", idx);
			m_groundTargets = row.GetClampedBooleanValue("GroundTargets", idx);
			m_altAttackMode = row.GetClampedBooleanValue("AltAttackMode", idx);
			m_damage = 100 * row.GetClampedIntegerValue("Damage", idx);

			int dps = row.GetClampedIntegerValue("DPS", idx);
			int attackSpeed = row.GetClampedIntegerValue("AttackSpeed", idx);
			int altDps = row.GetClampedIntegerValue("AltDPS", idx);
			int altAttackSpeed = row.GetClampedIntegerValue("AltAttackSpeed", idx);

			if (m_altAttackMode && altAttackSpeed == 0)
			{
				altAttackSpeed = attackSpeed;
			}

			int cooldownOverride = row.GetClampedIntegerValue("CoolDownOverride", idx);

			if (cooldownOverride == 0)
			{
				int tmp = (int)(((dps | m_damage) >> 31) & 0xFFFFFAEC) + 1500;

				if (attackSpeed > tmp)
				{
					cooldownOverride = attackSpeed - tmp;
				}
			}

			m_prepareSpeed = row.GetClampedIntegerValue("PrepareSpeed", idx);

			m_attackSpeed = attackSpeed - cooldownOverride;
			m_altAttackSpeed = altAttackSpeed - cooldownOverride;
			m_cooldownOverride = cooldownOverride;

			m_damageLvl2 = 100 * row.GetClampedIntegerValue("DamageLv2", idx);
			m_damageLvl3 = 100 * row.GetClampedIntegerValue("DamageLv3", idx);

			m_altDamage = m_damage;

			if (dps != 0)
			{
				if (altDps == 0)
				{
					altDps = dps;
				}

				m_damage = LogicGamePlayUtil.DPSToSingleHit(dps, m_attackSpeed + m_cooldownOverride);
				m_altDamage = LogicGamePlayUtil.DPSToSingleHit(altDps, m_altAttackSpeed + m_cooldownOverride);
				m_damageLvl2 = LogicGamePlayUtil.DPSToSingleHit(row.GetClampedIntegerValue("DPSLv2", idx), m_attackSpeed + m_cooldownOverride);
				m_damageLvl3 = LogicGamePlayUtil.DPSToSingleHit(row.GetClampedIntegerValue("DPSLv3", idx), m_attackSpeed + m_cooldownOverride);
			}

			m_hitEffectData = LogicDataTables.GetEffectByName(row.GetClampedValue("HitEffect", idx), data);
			m_hitEffect2Data = LogicDataTables.GetEffectByName(row.GetClampedValue("HitEffect2", idx), data);
			m_hitEffectActiveData = LogicDataTables.GetEffectByName(row.GetClampedValue("HitEffectActive", idx), data);

			m_attackRange = (row.GetClampedIntegerValue("AttackRange", idx) << 9) / 100;
			m_damageRadius = (row.GetClampedIntegerValue("DamageRadius", idx) << 9) / 100;

			m_attackEffectData = LogicDataTables.GetEffectByName(row.GetClampedValue("AttackEffect", idx), data);
			m_altAttackEffectData = LogicDataTables.GetEffectByName(row.GetClampedValue("AttackEffectAlt", idx), data);
			m_ammoCount = row.GetClampedIntegerValue("AmmoCount", idx);
			m_attackEffect2Data = LogicDataTables.GetEffectByName(row.GetClampedValue("AttackEffect2", idx), data);
			m_attackEffectLv2Data = LogicDataTables.GetEffectByName(row.GetClampedValue("AttackEffectLv2", idx), data);
			m_attackEffectLv3Data = LogicDataTables.GetEffectByName(row.GetClampedValue("AttackEffectLv3", idx), data);
			m_transitionEffectLv2Data = LogicDataTables.GetEffectByName(row.GetClampedValue("TransitionEffectLv2", idx), data);
			m_transitionEffectLv3Data = LogicDataTables.GetEffectByName(row.GetClampedValue("TransitionEffectLv3", idx), data);
			m_altNumMultiTargets = LogicMath.Max(row.GetClampedIntegerValue("AltNumMultiTargets", idx), 1);
			m_switchTimeLv2 = row.GetClampedIntegerValue("Lv2SwitchTime", idx);
			m_switchTimeLv3 = row.GetClampedIntegerValue("Lv3SwitchTime", idx);
			m_statusEffectTime = row.GetClampedIntegerValue("StatusEffectTime", idx);
			m_speedMod = row.GetClampedIntegerValue("SpeedMod", idx);
			m_altAttackRange = (row.GetClampedIntegerValue("AltAttackRange", idx) << 9) / 100;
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

			m_shockwavePushStrength = row.GetClampedIntegerValue("ShockwavePushStrength", idx);
			m_hitSpellData = LogicDataTables.GetSpellByName(row.GetClampedValue("HitSpell", idx), data);
			m_hitSpellLevel = row.GetClampedIntegerValue("HitSpellLevel", idx);
			m_damage2 = 100 * row.GetClampedIntegerValue("Damage2", idx);
			m_damage2Radius = (row.GetClampedIntegerValue("Damage2Radius", idx) << 9) / 100;
			m_damage2Delay = row.GetClampedIntegerValue("Damage2Delay", idx);
			m_damage2Min = 100 * row.GetClampedIntegerValue("Damage2Min", idx);
			m_damage2FalloffStart = (row.GetClampedIntegerValue("Damage2FalloffStart", idx) << 9) / 100;
			m_damage2FalloffEnd = (row.GetClampedIntegerValue("Damage2FalloffEnd", idx) << 9) / 100;

			if (m_damage2FalloffEnd < m_damage2FalloffStart)
			{
				Debugger.Error("Building " + row.GetName() + " has falloff end less than falloff start!");
			}

			if (m_damage2FalloffEnd > m_damage2Radius)
			{
				Debugger.Error("Building " + row.GetName() + " has falloff end greater than the damage radius!");
			}

			m_preAttackEffectData = LogicDataTables.GetEffectByName(row.GetClampedValue("PreAttackEffect", idx), data);
			m_becomesTargetableEffectData = LogicDataTables.GetEffectByName(row.GetClampedValue("BecomesTargetableEffect", idx), data);
			m_increasingDamage = row.GetClampedBooleanValue("IncreasingDamage", idx);
			m_preventsHealing = row.GetClampedBooleanValue("PreventsHealing", idx);
			m_alternatePickNewTargetDelay = row.GetClampedIntegerValue("AlternatePickNewTargetDelay", idx);
			m_shockwaveArcLength = row.GetClampedIntegerValue("ShockwaveArcLength", idx);
			m_shockwaveExpandRadius = row.GetClampedIntegerValue("ShockwaveExpandRadius", idx);
			m_targetingConeAngle = row.GetClampedIntegerValue("TargetingConeAngle", idx);
			m_penetratingProjectile = row.GetClampedBooleanValue("PenetratingProjectile", idx);
			m_penetratingRadius = (row.GetClampedIntegerValue("PenetratingRadius", idx) << 9) / 100;
			m_penetratingExtraRange = (row.GetClampedIntegerValue("PenetratingExtraRange", idx) << 9) / 100;
			m_targetGroups = row.GetClampedBooleanValue("TargetGroups", idx);
			m_fightWithGroups = row.GetClampedBooleanValue("FightWithGroups", idx);
			m_targetGroupsRadius = (row.GetClampedIntegerValue("TargetGroupsRadius", idx) << 9) / 100;
			m_targetGroupsRange = (row.GetClampedIntegerValue("TargetGroupsRange", idx) << 9) / 100;
			m_targetGroupsMinWeight = row.GetClampedIntegerValue("TargetGroupsMinWeight", idx);
			m_wakeUpSpace = row.GetClampedIntegerValue("WakeUpSpace", idx);
			m_wakeUpSpeed = row.GetClampedIntegerValue("WakeUpSpeed", idx);
			m_preferredTargetData = LogicDataTables.GetCharacterByName(row.GetClampedValue("PreferredTarget", idx), data);
			m_preferredTargetDamageMod = row.GetClampedIntegerValue("PreferredTargetDamageMod", idx);
			m_preferredTargetNoTargeting = row.GetClampedBooleanValue("PreferredTargetNoTargeting", idx);
			m_altAirTargets = row.GetClampedBooleanValue("AltAirTargets", idx);
			m_altGroundTargets = row.GetClampedBooleanValue("AltGroundTargets", idx);
			m_altMultiTargets = row.GetClampedBooleanValue("AltMultiTargets", idx);
			m_minAttackRange = (row.GetClampedIntegerValue("MinAttackRange", idx) << 9) / 100;

			if (m_preferredTargetData == null)
			{
				m_preferredTargetData = LogicDataTables.GetBuildingClassByName(row.GetClampedValue("PreferedTargetBuildingClass", idx), data);

				if (m_preferredTargetData == null)
				{
					m_preferredTargetData = LogicDataTables.GetBuildingByName(row.GetClampedValue("PreferedTargetBuilding", idx), data);
				}

				m_preferredTargetDamageMod = row.GetClampedIntegerValue("PreferedTargetDamageMod", idx);

				if (m_preferredTargetDamageMod == 0)
				{
					m_preferredTargetDamageMod = 1;
				}
			}

			m_summonTroopCount = row.GetClampedIntegerValue("SummonTroopCount", idx);
			m_summonCooldown = row.GetClampedIntegerValue("SummonCooldown", idx);
			m_summonEffectData = LogicDataTables.GetEffectByName(row.GetClampedValue("SummonEffect", idx), data);
			m_summonLimit = row.GetClampedIntegerValue("SummonLimit", idx);
			m_summonTroopData = LogicDataTables.GetCharacterByName(row.GetClampedValue("SummonTroop", idx), data);
			m_spawnOnAttack = row.GetBooleanValue("SpawnOnAttack", 0);
			m_hideEffectData = LogicDataTables.GetEffectByName(row.GetClampedValue("HideEffect", idx), data);
			m_rageProjectileData = LogicDataTables.GetProjectileByName(row.GetClampedValue("RageProjectile", idx), data);
			m_projectileBounces = row.GetClampedIntegerValue("ProjectileBounces", idx);
			m_selfAsAoeCenter = row.GetClampedBooleanValue("SelfAsAoeCenter", idx);

			if (m_damage2Delay > m_cooldownOverride + m_attackSpeed)
			{
				Debugger.Error(row.GetName() + " has Damage2Delay greater than the attack speed!");
			}

			if (m_ammoCount > 0 && (m_attackSpeed & 63) != 0)
			{
				Debugger.Error(string.Format("Invalid attack speed {0} (must be multiple of 64)", m_attackSpeed));
			}

			m_burstCount = row.GetClampedIntegerValue("BurstCount", idx);
			m_burstDelay = row.GetClampedIntegerValue("BurstDelay", idx);
			m_altBurstCount = row.GetClampedIntegerValue("AltBurstCount", idx);
			m_altBurstDelay = row.GetClampedIntegerValue("AltBurstDelay", idx);
			m_dummyProjectileCount = row.GetClampedIntegerValue("DummyProjectileCount", idx);
			m_attackEffectSharedData = LogicDataTables.GetEffectByName(row.GetClampedValue("AttackEffectShared", idx), data);
			m_chainAttackDistance = (row.GetClampedIntegerValue("ChainAttackDistance", idx) << 9) / 100;
			m_newTargetAttackDelay = row.GetClampedIntegerValue("NewTargetAttackDelay", idx);

			if (m_newTargetAttackDelay != 0)
			{
				m_newTargetAttackDelay = LogicMath.Clamp(attackSpeed - m_newTargetAttackDelay, 0, attackSpeed);
			}

			m_pushbackTime = row.GetClampedIntegerValue("PushbackTime", idx);
			m_pushbackHousingLimit = row.GetClampedIntegerValue("PushbackHousingLimit", idx);
			m_multiTargets = row.GetClampedBooleanValue("MultiTargets", idx);
			m_multiHitsTarget = row.GetClampedBooleanValue("MultiHitsTarget", idx);
			m_numMultiTargets = LogicMath.Max(row.GetClampedIntegerValue("NumMultiTargets", idx), 1);
			m_defaultProjectileVariant = row.GetIntegerValue("DefaultProjectileVariant", 0) - 1;

			if (m_damageRadius > 0 && m_airTargets && m_groundTargets && m_projectileData.Size() > 0 && !m_projectileData[0].GetTrackTarget())
			{
				m_splashAirAndGround = row.GetClampedBooleanValue("SplashAirAndGround", idx);
			}

			m_summonTime = row.GetClampedIntegerValue("SummonTime", idx);
			m_summonDelay = row.GetClampedIntegerValue("SummonDelay", idx);
			m_chainAttackDepth = row.GetClampedIntegerValue("ChainAttackDepth", idx);
			m_chainAttackFactor = row.GetClampedIntegerValue("ChainAttackFactor", idx);
			m_chainAttackDamageReductionPercent = LogicMath.Clamp(row.GetClampedIntegerValue("ChainAttackDamageReductionPercent", idx), 0, 100);
			m_chainAttackDelay = row.GetClampedIntegerValue("ChainAttackDelay", idx);
			m_chainShootingDistance = row.GetClampedIntegerValue("ChainShootingDistance", idx);
			m_activateCombatOnDamageTaken = 100 * row.GetClampedIntegerValue("ActivateCombatOnDamageTaken", idx);
			m_activateAfterSeconds = row.GetClampedIntegerValue("ActivateAfterSeconds", idx);
			m_combatActivationDelay = row.GetClampedIntegerValue("CombatActivationDelay", idx);
			m_canAttackWhileMoving = row.GetClampedBooleanValue("CanAttackWhileMoving", idx);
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

			m_damageMultiplierPercent = row.GetClampedIntegerValue("DamageMultiplierPercent", idx);
			m_frostOnHitTime = row.GetClampedIntegerValue("FrostOnHitTime", idx);
			m_frostOnHitPercent = row.GetClampedIntegerValue("FrostOnHitPercent", idx);
			m_damageReductionToStorages = row.GetIntegerValue("DamageReductionToStorages", 0);
			m_heroDamageMultiplier = row.GetClampedIntegerValue("HeroDamageMultiplier", idx);

			if (m_heroDamageMultiplier == 0)
			{
				m_heroDamageMultiplier = 100;
			}

			m_immuneToHealing = row.GetBooleanValue("ImmuneToHealing", 0);
			m_preferHeroes = row.GetBooleanValue("PreferHeroes", 0);
			m_preferMasterTarget = row.GetBooleanValue("PreferMasterTarget", 0);
			m_randomizeTarget = row.GetBooleanValue("RandomizeTarget", 0);
			m_summonsInheritMaster = row.GetBooleanValue("SummonsInheritMaster", 0);
			m_damagePermilHp = row.GetClampedIntegerValue("DamagePermilHp", idx);
			m_customTargetHitBuildingInRange = row.GetBooleanValue("CustomTargetHitBuildingInRange", 0);
			m_meteoriteGolemSmall = string.Equals("MeteoriteGolemSmall", row.GetName());
			m_reflectsDamage = row.GetBooleanValue("ReflectsDamage", 0);
			m_retargetAfterHit = row.GetBooleanValue("RetargetAfterHit", 0);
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
					return m_damageLvl2;
				case 2:
					return m_damageLvl3;
				default:
					return m_damage;
			}
		}

		public int GetAltDamage(int level)
		{
			Debugger.DoAssert((uint)level < 3, string.Empty);
			return m_altDamage;
		}

		public int GetDPS(int level)
		{
			return LogicGamePlayUtil.SingleHitToDPS(GetDamage(level), m_attackSpeed + m_cooldownOverride);
		}

		public int GetAltDPS(int level)
		{
			return LogicGamePlayUtil.SingleHitToDPS(GetAltDamage(level), m_altAttackSpeed + m_cooldownOverride);
		}

		public int GetDamage2()
		{
			return m_damage2;
		}

		public int GetDamage2Delay()
		{
			return m_damage2Delay;
		}

		public int GetAttackCooldownOverride()
		{
			return m_cooldownOverride;
		}

		public int GetShockwavePushStrength()
		{
			return m_shockwavePushStrength;
		}

		public LogicSpellData GetHitSpell()
		{
			return m_hitSpellData;
		}

		public bool HasAlternativeAttackMode()
		{
			return m_altAttackMode;
		}

		public int GetAmmoCount()
		{
			return m_ammoCount;
		}

		public int GetTargetingConeAngle()
		{
			return m_targetingConeAngle;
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
			int damage = m_damage;
			int burstCount = m_burstCount;
			int burstDelay = m_burstDelay;
			int attackSpeed = m_attackSpeed + m_cooldownOverride;

			if (alt)
			{
				damage = m_altDamage;
				burstCount = m_altBurstCount;
				burstDelay = m_altBurstDelay;
				attackSpeed = LogicMath.Max(m_altAttackSpeed, 0) + m_cooldownOverride;
			}

			int remainder = attackSpeed % 64;

			if (remainder > 0)
			{
				attackSpeed += 64 - remainder;
			}

			return LogicGamePlayUtil.SingleHitToDPS((damage + extraDamage) * burstCount, attackSpeed + burstDelay * (burstCount - 1) + (m_targetGroups ? 0 : burstDelay));
		}

		public bool HasBurstAttack(bool alt)
		{
			return (alt ? m_altBurstCount : m_burstCount) > 1;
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
			return m_pushback;
		}

		public int GetAttackSpeed()
		{
			return m_attackSpeed;
		}

		public int GetAltAttackSpeed()
		{
			return m_altAttackSpeed;
		}

		public int GetPrepareSpeed()
		{
			return m_prepareSpeed;
		}

		public int GetAttackRange(bool alt)
		{
			if (alt)
			{
				return m_altAttackRange;
			}

			return m_attackRange;
		}

		public int GetDamageRadius()
		{
			return m_damageRadius;
		}

		public int GetDamage2Radius()
		{
			return m_damage2Radius;
		}

		public int GetSwitchTimeLv2()
		{
			return m_switchTimeLv2;
		}

		public int GetSwitchTimeLv3()
		{
			return m_switchTimeLv3;
		}

		public int GetStatusEffectTime()
		{
			return m_statusEffectTime;
		}

		public int GetSpeedMod()
		{
			return m_speedMod;
		}

		public int GetHitSpellLevel()
		{
			return m_hitSpellLevel;
		}

		public int GetDamage2Min()
		{
			return m_damage2Min;
		}

		public int GetDamage2FalloffStart()
		{
			return m_damage2FalloffStart;
		}

		public int GetDamage2FalloffEnd()
		{
			return m_damage2FalloffEnd;
		}

		public int GetAlternatePickNewTargetDelay()
		{
			return m_alternatePickNewTargetDelay;
		}

		public int GetShockwaveArcLength()
		{
			return m_shockwaveArcLength;
		}

		public int GetShockwaveExpandRadius()
		{
			return m_shockwaveExpandRadius;
		}

		public int GetPenetratingRadius()
		{
			return m_penetratingRadius;
		}

		public int GetPenetratingExtraRange()
		{
			return m_penetratingExtraRange;
		}

		public int GetTargetGroupsRadius()
		{
			return m_targetGroupsRadius;
		}

		public int GetTargetGroupsRange()
		{
			return m_targetGroupsRange;
		}

		public int GetTargetGroupsMinWeight()
		{
			return m_targetGroupsMinWeight;
		}

		public int GetWakeUpSpace()
		{
			return m_wakeUpSpace;
		}

		public int GetWakeUpSpeed()
		{
			return m_wakeUpSpeed;
		}

		public int GetPreferredTargetDamageMod()
		{
			return m_preferredTargetDamageMod;
		}

		public int GetMinAttackRange()
		{
			return m_minAttackRange;
		}

		public int GetSummonTroopCount()
		{
			return m_summonTroopCount;
		}

		public int GetSummonCooldown()
		{
			return m_summonCooldown;
		}

		public int GetSummonLimit()
		{
			return m_summonLimit;
		}

		public int GetProjectileBounces()
		{
			return m_projectileBounces;
		}

		public int GetBurstCount()
		{
			return m_burstCount;
		}

		public int GetBurstDelay()
		{
			return m_burstDelay;
		}

		public int GetAltBurstCount()
		{
			return m_altBurstCount;
		}

		public int GetAltBurstDelay()
		{
			return m_altBurstDelay;
		}

		public int GetDummyProjectileCount()
		{
			return m_dummyProjectileCount;
		}

		public int GetChainAttackDistance()
		{
			return m_chainAttackDistance;
		}

		public int GetNewTargetAttackDelay()
		{
			return m_newTargetAttackDelay;
		}

		public bool GetTrackAirTargets(bool alt)
		{
			if (alt)
			{
				return m_altAirTargets;
			}

			return m_airTargets;
		}

		public bool GetTrackGroundTargets(bool alt)
		{
			if (alt)
			{
				return m_altGroundTargets;
			}

			return m_groundTargets;
		}

		public bool IsSelfAsAoeCenter()
		{
			return m_selfAsAoeCenter;
		}

		public bool IsIncreasingDamage()
		{
			return m_increasingDamage;
		}

		public bool GetPreventsHealing()
		{
			return m_preventsHealing;
		}

		public bool IsPenetratingProjectile()
		{
			return m_penetratingProjectile;
		}

		public bool GetTargetGroups()
		{
			return m_targetGroups;
		}

		public bool GetFightWithGroups()
		{
			return m_fightWithGroups;
		}

		public bool GetPreferredTargetNoTargeting()
		{
			return m_preferredTargetNoTargeting;
		}

		public bool GetSpawnOnAttack()
		{
			return m_spawnOnAttack;
		}

		public bool GetMultiTargets(bool alt)
		{
			return alt ? m_altMultiTargets : m_multiTargets;
		}

		public LogicAttackerItemData Clone()
		{
			LogicAttackerItemData cloned = new LogicAttackerItemData();
			cloned.CreateReferences(m_row, m_data, m_index);
			return cloned;
		}

		public void AddAttackRange(int value)
		{
			m_attackRange += value;
			m_altAttackRange += value;
		}

		/// <summary>The weapon of a building replaces these values of its level. Only for a clone.</summary>
		public void ApplyWeaponData(LogicWeaponComponentData weaponData)
		{
			m_attackRange = weaponData.GetAttackRange();
			m_attackSpeed = weaponData.GetAttackSpeed() - weaponData.GetCooldownOverride();
			m_cooldownOverride = weaponData.GetCooldownOverride();
			m_damage = weaponData.GetDamage();
			m_projectileData.Clear();

			if (weaponData.GetProjectile() != null)
			{
				m_projectileData.Add(weaponData.GetProjectile());
			}

			m_attackEffectData = weaponData.GetAttackEffect();
			m_attackEffect2Data = weaponData.GetAttackEffect2();
			m_hitEffectData = weaponData.GetHitEffect();
			m_airTargets = weaponData.GetAirTargets();
			m_groundTargets = weaponData.GetGroundTargets();
			m_multiTargets = weaponData.GetMultiTargets();
			m_numMultiTargets = weaponData.GetNumMultiTargets();
			m_multiHitsTarget = weaponData.GetMultiHitsTarget();
			m_pushback = weaponData.GetPushback();
			m_selfAsAoeCenter = weaponData.GetSelfAsAoeCenter();
			m_customTargetHitBuildingInRange = weaponData.GetCustomTargetHitBuildingInRange();
		}

		public int GetPushbackTime()
		{
			return m_pushbackTime;
		}

		public int GetPushbackHousingLimit()
		{
			return m_pushbackHousingLimit;
		}

		public bool GetMultiHitsTarget()
		{
			return m_multiHitsTarget;
		}

		public int GetNumMultiTargets(bool alt)
		{
			if (GetMultiTargets(alt))
			{
				return alt ? m_altNumMultiTargets : m_numMultiTargets;
			}

			return 1;
		}

		public int GetDefaultProjectileVariant()
		{
			return m_defaultProjectileVariant;
		}

		public bool GetSplashAirAndGround()
		{
			return m_splashAirAndGround;
		}

		public int GetSummonTime()
		{
			return m_summonTime;
		}

		public int GetSummonDelay()
		{
			return m_summonDelay;
		}

		public int GetChainAttackDepth()
		{
			return m_chainAttackDepth;
		}

		public int GetChainAttackFactor()
		{
			return m_chainAttackFactor;
		}

		public int GetChainAttackDamageReductionPercent()
		{
			return m_chainAttackDamageReductionPercent;
		}

		public int GetChainAttackDelay()
		{
			return m_chainAttackDelay;
		}

		public int GetChainShootingDistance()
		{
			return m_chainShootingDistance;
		}

		public int GetActivateCombatOnDamageTaken()
		{
			return m_activateCombatOnDamageTaken;
		}

		public int GetActivateAfterSeconds()
		{
			return m_activateAfterSeconds;
		}

		public int GetCombatActivationDelay()
		{
			return m_combatActivationDelay;
		}

		public bool CanAttackWhileMoving()
		{
			return m_canAttackWhileMoving;
		}

		public int GetDamageMultiplierPercent()
		{
			return m_damageMultiplierPercent;
		}

		public int GetFrostOnHitTime()
		{
			return m_frostOnHitTime;
		}

		public int GetFrostOnHitPercent()
		{
			return m_frostOnHitPercent;
		}

		public int GetDamageReductionToStorages()
		{
			return m_damageReductionToStorages;
		}

		public int GetHeroDamageMultiplier()
		{
			return m_heroDamageMultiplier;
		}

		public bool GetImmuneToHealing()
		{
			return m_immuneToHealing;
		}

		public bool GetPreferHeroes()
		{
			return m_preferHeroes;
		}

		public bool GetPreferMasterTarget()
		{
			return m_preferMasterTarget;
		}

		public bool GetRandomizeTarget()
		{
			return m_randomizeTarget;
		}

		public bool GetSummonsInheritMaster()
		{
			return m_summonsInheritMaster;
		}

		public int GetDamagePermilHp()
		{
			return m_damagePermilHp;
		}

		public bool GetCustomTargetHitBuildingInRange()
		{
			return m_customTargetHitBuildingInRange;
		}

		public bool IsMeteoriteGolemSmall()
		{
			return m_meteoriteGolemSmall;
		}

		public bool GetReflectsDamage()
		{
			return m_reflectsDamage;
		}

		public bool GetRetargetAfterHit()
		{
			return m_retargetAfterHit;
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