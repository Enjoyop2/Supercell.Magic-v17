using Supercell.Magic.Logic.Level;
using Supercell.Magic.Logic.Util;
using Supercell.Magic.Titan.CSV;
using Supercell.Magic.Titan.Math;

namespace Supercell.Magic.Logic.Data
{
	/// <summary>v17.360.13 LogicWeaponComponentData: one upgrade level of a weapon.</summary>
	public class LogicWeaponComponentData
	{
		private string m_exportName;
		private int m_upgradeTime;
		private int m_upgradeCost;
		private int m_strengthWeight;
		private int m_attackRange;
		private int m_attackSpeed;
		private int m_damage;
		private int m_dieDamage;
		private int m_dieDamageRadius;
		private int m_dieDamageDelay;
		private int m_pushback;
		private int m_cooldownOverride;
		private int m_numMultiTargets;
		private int m_damageToTriggerSpell;
		private int m_spellOnDamageCount;

		private bool m_airTargets;
		private bool m_groundTargets;
		private bool m_multiTargets;
		private bool m_multiHitsTarget;
		private bool m_selfAsAoeCenter;
		private bool m_customTargetHitBuildingInRange;
		private bool m_attackCenterOnDeath;

		private LogicResourceData m_upgradeResource;
		private LogicProjectileData m_projectileData;
		private LogicSpellData m_dieDamageSpellData;
		private LogicSpellData m_spellOnDamageData;
		private LogicEffectData m_attackEffectData;
		private LogicEffectData m_attackEffect2Data;
		private LogicEffectData m_hitEffectData;
		private LogicEffectData m_value96;
		private LogicEffectData m_value104;

		public void CreateReferences(CSVRow row, LogicData data, int upgLevel)
		{
			// LogicWeaponComponentData::load (0x100AA4580).
			m_exportName = row.GetClampedValue("ExportName", upgLevel);
			m_upgradeTime = 86400 * row.GetClampedIntegerValue("BuildTimeD", upgLevel) +
								 3600 * row.GetClampedIntegerValue("BuildTimeH", upgLevel) +
								 60 * row.GetClampedIntegerValue("BuildTimeM", upgLevel) +
								 row.GetClampedIntegerValue("BuildTimeS", upgLevel);
			m_upgradeResource = LogicDataTables.GetResourceByName(row.GetClampedValue("BuildResource", upgLevel), data);
			m_upgradeCost = row.GetClampedIntegerValue("BuildCost", upgLevel);
			m_attackRange = (row.GetClampedIntegerValue("AttackRange", upgLevel) << 9) / 100;
			m_attackSpeed = row.GetClampedIntegerValue("AttackSpeed", upgLevel);
			m_damage = LogicGamePlayUtil.DPSToSingleHit(row.GetClampedIntegerValue("DPS", upgLevel), m_attackSpeed);
			m_dieDamage = LogicGamePlayUtil.DPSToSingleHit(row.GetClampedIntegerValue("DieDamage", upgLevel), 1000);
			m_dieDamageRadius = (row.GetClampedIntegerValue("DieDamageRadius", upgLevel) << 9) / 100;
			m_dieDamageDelay = row.GetClampedIntegerValue("DieDamageDelay", upgLevel);
			m_pushback = (row.GetClampedIntegerValue("Pushback", upgLevel) << 9) / 100;
			m_cooldownOverride = row.GetClampedIntegerValue("CoolDownOverride", upgLevel);
			m_projectileData = LogicDataTables.GetProjectileByName(row.GetClampedValue("Projectile", upgLevel), data);
			m_dieDamageSpellData = LogicDataTables.GetSpellByName(row.GetClampedValue("DieDamageSpell", upgLevel), data);
			m_attackEffectData = LogicDataTables.GetEffectByName(row.GetClampedValue("AttackEffect", upgLevel), data);
			m_attackEffect2Data = LogicDataTables.GetEffectByName(row.GetClampedValue("AttackEffect2", upgLevel), data);
			m_hitEffectData = LogicDataTables.GetEffectByName(row.GetClampedValue("HitEffect", upgLevel), data);
			m_value96 = LogicDataTables.GetEffectByName(row.GetClampedValue("ActivationEffect", upgLevel), data);
			m_value104 = LogicDataTables.GetEffectByName(row.GetClampedValue("DieDamageEffect", upgLevel), data);
			m_airTargets = row.GetClampedBooleanValue("AirTargets", upgLevel);
			m_groundTargets = row.GetClampedBooleanValue("GroundTargets", upgLevel);
			m_multiTargets = row.GetClampedBooleanValue("MultiTargets", upgLevel);
			m_selfAsAoeCenter = row.GetClampedBooleanValue("SelfAsAoeCenter", upgLevel);
			m_numMultiTargets = m_multiTargets ? LogicMath.Max(row.GetClampedIntegerValue("NumMultiTargets", upgLevel), 1) : 1;
			m_strengthWeight = row.GetClampedIntegerValue("StrengthWeight", upgLevel);
			m_spellOnDamageData = LogicDataTables.GetSpellByName(row.GetClampedValue("SpellOnDamage", upgLevel), data);
			m_damageToTriggerSpell = 100 * row.GetClampedIntegerValue("DamageToTriggerSpell", upgLevel);
			m_spellOnDamageCount = row.GetClampedIntegerValue("SpellOnDamageCount", upgLevel);
			m_customTargetHitBuildingInRange = row.GetBooleanValue("CustomTargetHitBuildingInRange", 0);
			m_attackCenterOnDeath = row.GetBooleanValue("AttackCenterOnDeath", 0);
			m_multiHitsTarget = row.GetClampedBooleanValue("MultiHitsTarget", upgLevel);
		}

		public LogicResourceData GetUpgradeResource()
		{
			return m_upgradeResource;
		}

		public int GetUpgradeCost(LogicLevel level, LogicGameObjectData data, int upgLevel)
		{
			return LogicGamePlayUtil.CalcBuildingCostWithDiscounts(m_upgradeCost, level, data, upgLevel);
		}

		public int GetUpgradeTime(LogicLevel level, LogicGameObjectData data, int upgLevel)
		{
			return LogicGamePlayUtil.CalcBuildingTimeWithDiscounts(m_upgradeTime, level, data, upgLevel);
		}

		public int GetUpgradeTimeUnmodified()
		{
			return m_upgradeTime;
		}

		public int GetStrengthWeight()
		{
			return m_strengthWeight;
		}

		public int GetAttackRange()
		{
			return m_attackRange;
		}

		public int GetAttackSpeed()
		{
			return m_attackSpeed;
		}

		// The first field is returned directly by LogicBuilding::getExportWeaponModeName (0x100AEC154).
		public string GetExportName()
		{
			return m_exportName;
		}

		public int GetDPS()
		{
			// LogicWeaponComponentData::getDPS (0x100AA4C90), before subtracting the weapon's cooldown.
			return LogicGamePlayUtil.SingleHitToDPS(m_numMultiTargets * m_damage, m_attackSpeed);
		}

		public int GetDamage()
		{
			return m_damage;
		}

		public int GetDieDamage()
		{
			return m_dieDamage;
		}

		public int GetDieDamageRadius()
		{
			return m_dieDamageRadius;
		}

		public int GetDieDamageDelay()
		{
			return m_dieDamageDelay;
		}

		public int GetPushback()
		{
			return m_pushback;
		}

		public int GetCooldownOverride()
		{
			return m_cooldownOverride;
		}

		public int GetNumMultiTargets()
		{
			return m_numMultiTargets;
		}

		public int GetDamageToTriggerSpell()
		{
			return m_damageToTriggerSpell;
		}

		public int GetSpellOnDamageCount()
		{
			return m_spellOnDamageCount;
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

		public bool GetMultiHitsTarget()
		{
			return m_multiHitsTarget;
		}

		public bool GetSelfAsAoeCenter()
		{
			return m_selfAsAoeCenter;
		}

		public bool GetCustomTargetHitBuildingInRange()
		{
			return m_customTargetHitBuildingInRange;
		}

		public bool GetAttackCenterOnDeath()
		{
			return m_attackCenterOnDeath;
		}

		public LogicProjectileData GetProjectile()
		{
			return m_projectileData;
		}

		public LogicEffectData GetDieDamageEffect()
		{
			return m_value104;
		}

		public LogicSpellData GetDieDamageSpell()
		{
			return m_dieDamageSpellData;
		}

		public LogicSpellData GetSpellOnDamage()
		{
			return m_spellOnDamageData;
		}

		public LogicEffectData GetAttackEffect()
		{
			return m_attackEffectData;
		}

		public LogicEffectData GetAttackEffect2()
		{
			return m_attackEffect2Data;
		}

		public LogicEffectData GetHitEffect()
		{
			return m_hitEffectData;
		}
	}
}