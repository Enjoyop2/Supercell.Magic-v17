using Supercell.Magic.Logic.Level;
using Supercell.Magic.Logic.Util;
using Supercell.Magic.Titan.CSV;
using Supercell.Magic.Titan.Math;

namespace Supercell.Magic.Logic.Data
{
	/// <summary>v17.360.13 LogicWeaponComponentData: one upgrade level of a weapon.</summary>
	public class LogicWeaponComponentData
	{
		private string s_exportName;
		private int i_upgradeTime;
		private int i_upgradeCost;
		private int i_strengthWeight;
		private int i_attackRange;
		private int i_attackSpeed;
		private int i_damage;
		private int i_dieDamage;
		private int i_dieDamageRadius;
		private int i_dieDamageDelay;
		private int i_pushback;
		private int i_cooldownOverride;
		private int i_numMultiTargets;
		private int i_damageToTriggerSpell;
		private int i_spellOnDamageCount;

		private bool b_airTargets;
		private bool b_groundTargets;
		private bool b_multiTargets;
		private bool b_multiHitsTarget;
		private bool b_selfAsAoeCenter;
		private bool b_customTargetHitBuildingInRange;
		private bool b_attackCenterOnDeath;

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
			s_exportName = row.GetClampedValue("ExportName", upgLevel);
			i_upgradeTime = 86400 * row.GetClampedIntegerValue("BuildTimeD", upgLevel) +
								 3600 * row.GetClampedIntegerValue("BuildTimeH", upgLevel) +
								 60 * row.GetClampedIntegerValue("BuildTimeM", upgLevel) +
								 row.GetClampedIntegerValue("BuildTimeS", upgLevel);
			m_upgradeResource = LogicDataTables.GetResourceByName(row.GetClampedValue("BuildResource", upgLevel), data);
			i_upgradeCost = row.GetClampedIntegerValue("BuildCost", upgLevel);
			i_attackRange = (row.GetClampedIntegerValue("AttackRange", upgLevel) << 9) / 100;
			i_attackSpeed = row.GetClampedIntegerValue("AttackSpeed", upgLevel);
			i_damage = LogicGamePlayUtil.DPSToSingleHit(row.GetClampedIntegerValue("DPS", upgLevel), i_attackSpeed);
			i_dieDamage = LogicGamePlayUtil.DPSToSingleHit(row.GetClampedIntegerValue("DieDamage", upgLevel), 1000);
			i_dieDamageRadius = (row.GetClampedIntegerValue("DieDamageRadius", upgLevel) << 9) / 100;
			i_dieDamageDelay = row.GetClampedIntegerValue("DieDamageDelay", upgLevel);
			i_pushback = (row.GetClampedIntegerValue("Pushback", upgLevel) << 9) / 100;
			i_cooldownOverride = row.GetClampedIntegerValue("CoolDownOverride", upgLevel);
			m_projectileData = LogicDataTables.GetProjectileByName(row.GetClampedValue("Projectile", upgLevel), data);
			m_dieDamageSpellData = LogicDataTables.GetSpellByName(row.GetClampedValue("DieDamageSpell", upgLevel), data);
			m_attackEffectData = LogicDataTables.GetEffectByName(row.GetClampedValue("AttackEffect", upgLevel), data);
			m_attackEffect2Data = LogicDataTables.GetEffectByName(row.GetClampedValue("AttackEffect2", upgLevel), data);
			m_hitEffectData = LogicDataTables.GetEffectByName(row.GetClampedValue("HitEffect", upgLevel), data);
			m_value96 = LogicDataTables.GetEffectByName(row.GetClampedValue("ActivationEffect", upgLevel), data);
			m_value104 = LogicDataTables.GetEffectByName(row.GetClampedValue("DieDamageEffect", upgLevel), data);
			b_airTargets = row.GetClampedBooleanValue("AirTargets", upgLevel);
			b_groundTargets = row.GetClampedBooleanValue("GroundTargets", upgLevel);
			b_multiTargets = row.GetClampedBooleanValue("MultiTargets", upgLevel);
			b_selfAsAoeCenter = row.GetClampedBooleanValue("SelfAsAoeCenter", upgLevel);
			i_numMultiTargets = b_multiTargets ? LogicMath.Max(row.GetClampedIntegerValue("NumMultiTargets", upgLevel), 1) : 1;
			i_strengthWeight = row.GetClampedIntegerValue("StrengthWeight", upgLevel);
			m_spellOnDamageData = LogicDataTables.GetSpellByName(row.GetClampedValue("SpellOnDamage", upgLevel), data);
			i_damageToTriggerSpell = 100 * row.GetClampedIntegerValue("DamageToTriggerSpell", upgLevel);
			i_spellOnDamageCount = row.GetClampedIntegerValue("SpellOnDamageCount", upgLevel);
			b_customTargetHitBuildingInRange = row.GetBooleanValue("CustomTargetHitBuildingInRange", 0);
			b_attackCenterOnDeath = row.GetBooleanValue("AttackCenterOnDeath", 0);
			b_multiHitsTarget = row.GetClampedBooleanValue("MultiHitsTarget", upgLevel);
		}

		public LogicResourceData GetUpgradeResource()
		{
			return m_upgradeResource;
		}

		public int GetUpgradeCost(LogicLevel level, LogicGameObjectData data, int upgLevel)
		{
			return LogicGamePlayUtil.CalcBuildingCostWithDiscounts(i_upgradeCost, level, data, upgLevel);
		}

		public int GetUpgradeTime(LogicLevel level, LogicGameObjectData data, int upgLevel)
		{
			return LogicGamePlayUtil.CalcBuildingTimeWithDiscounts(i_upgradeTime, level, data, upgLevel);
		}

		public int GetUpgradeTimeUnmodified()
		{
			return i_upgradeTime;
		}

		public int GetStrengthWeight()
		{
			return i_strengthWeight;
		}

		public int GetAttackRange()
		{
			return i_attackRange;
		}

		public int GetAttackSpeed()
		{
			return i_attackSpeed;
		}

		// The first field is returned directly by LogicBuilding::getExportWeaponModeName (0x100AEC154).
		public string GetExportName()
		{
			return s_exportName;
		}

		public int GetDPS()
		{
			// LogicWeaponComponentData::getDPS (0x100AA4C90), before subtracting the weapon's cooldown.
			return LogicGamePlayUtil.SingleHitToDPS(i_numMultiTargets * i_damage, i_attackSpeed);
		}

		public int GetDamage()
		{
			return i_damage;
		}

		public int GetDieDamage()
		{
			return i_dieDamage;
		}

		public int GetDieDamageRadius()
		{
			return i_dieDamageRadius;
		}

		public int GetDieDamageDelay()
		{
			return i_dieDamageDelay;
		}

		public int GetPushback()
		{
			return i_pushback;
		}

		public int GetCooldownOverride()
		{
			return i_cooldownOverride;
		}

		public int GetNumMultiTargets()
		{
			return i_numMultiTargets;
		}

		public int GetDamageToTriggerSpell()
		{
			return i_damageToTriggerSpell;
		}

		public int GetSpellOnDamageCount()
		{
			return i_spellOnDamageCount;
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

		public bool GetMultiHitsTarget()
		{
			return b_multiHitsTarget;
		}

		public bool GetSelfAsAoeCenter()
		{
			return b_selfAsAoeCenter;
		}

		public bool GetCustomTargetHitBuildingInRange()
		{
			return b_customTargetHitBuildingInRange;
		}

		public bool GetAttackCenterOnDeath()
		{
			return b_attackCenterOnDeath;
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