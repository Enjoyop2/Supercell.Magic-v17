using Supercell.Magic.Logic.Level;
using Supercell.Magic.Logic.Util;
using Supercell.Magic.Titan.CSV;
using Supercell.Magic.Titan.Math;

namespace Supercell.Magic.Logic.Data
{
	/// <summary>v17.360.13 LogicWeaponComponentData: one upgrade level of a weapon.</summary>
	public class LogicWeaponComponentData
	{
		private bool
			b_airTargets,
			b_groundTargets,
			b_multiTargets,
			b_multiHitsTarget,
			b_selfAsAoeCenter,
			b_customTargetHitBuildingInRange,
			b_attackCenterOnDeath;

		private int
			i_upgradeTime,
			i_upgradeCost,
			i_strengthWeight,
			i_attackRange,
			i_attackSpeed,
			i_damage,
			i_dieDamage,
			i_dieDamageRadius,
			i_dieDamageDelay,
			i_pushback,
			i_cooldownOverride,
			i_numMultiTargets,
			i_damageToTriggerSpell,
			i_spellOnDamageCount;

		private string s_exportName;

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

		public LogicResourceData GetUpgradeResource() =>
			m_upgradeResource;

		public int GetUpgradeCost(LogicLevel level, LogicGameObjectData data, int upgLevel) =>
			LogicGamePlayUtil.CalcBuildingCostWithDiscounts(i_upgradeCost, level, data, upgLevel);

		public int GetUpgradeTime(LogicLevel level, LogicGameObjectData data, int upgLevel) =>
			LogicGamePlayUtil.CalcBuildingTimeWithDiscounts(i_upgradeTime, level, data, upgLevel);

		public int GetUpgradeTimeUnmodified() =>
			i_upgradeTime;

		public int GetStrengthWeight() =>
			i_strengthWeight;

		public int GetAttackRange() =>
			i_attackRange;

		public int GetAttackSpeed() =>
			i_attackSpeed;

		// The first field is returned directly by LogicBuilding::getExportWeaponModeName (0x100AEC154).
		public string GetExportName() =>
			s_exportName;

		public int GetDPS()
		{
			// LogicWeaponComponentData::getDPS (0x100AA4C90), before subtracting the weapon's cooldown.
			return LogicGamePlayUtil.SingleHitToDPS(i_numMultiTargets * i_damage, i_attackSpeed);
		}

		public int GetDamage() =>
			i_damage;

		public int GetDieDamage() =>
			i_dieDamage;

		public int GetDieDamageRadius() =>
			i_dieDamageRadius;

		public int GetDieDamageDelay() =>
			i_dieDamageDelay;

		public int GetPushback() =>
			i_pushback;

		public int GetCooldownOverride() =>
			i_cooldownOverride;

		public int GetNumMultiTargets() =>
			i_numMultiTargets;

		public int GetDamageToTriggerSpell() =>
			i_damageToTriggerSpell;

		public int GetSpellOnDamageCount() =>
			i_spellOnDamageCount;

		public bool GetAirTargets() =>
			b_airTargets;

		public bool GetGroundTargets() =>
			b_groundTargets;

		public bool GetMultiTargets() =>
			b_multiTargets;

		public bool GetMultiHitsTarget() =>
			b_multiHitsTarget;

		public bool GetSelfAsAoeCenter() =>
			b_selfAsAoeCenter;

		public bool GetCustomTargetHitBuildingInRange() =>
			b_customTargetHitBuildingInRange;

		public bool GetAttackCenterOnDeath() =>
			b_attackCenterOnDeath;

		public LogicProjectileData GetProjectile() =>
			m_projectileData;

		public LogicEffectData GetDieDamageEffect() =>
			m_value104;

		public LogicSpellData GetDieDamageSpell() =>
			m_dieDamageSpellData;

		public LogicSpellData GetSpellOnDamage() =>
			m_spellOnDamageData;

		public LogicEffectData GetAttackEffect() =>
			m_attackEffectData;

		public LogicEffectData GetAttackEffect2() =>
			m_attackEffect2Data;

		public LogicEffectData GetHitEffect() =>
			m_hitEffectData;
	}
}