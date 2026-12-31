namespace Supercell.Magic.Logic.Data
{
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Logic.Util;
    using Supercell.Magic.Titan.CSV;
    using Supercell.Magic.Titan.Math;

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
        private int m_useHealthToHealPercentModifier;

        private bool m_airTargets;
        private bool m_groundTargets;
        private bool m_multiTargets;
        private bool m_multiHitsTarget;
        private bool m_selfAsAoeCenter;
        private bool m_customTargetHitBuildingInRange;
        private bool m_attackCenterOnDeath;
        private bool m_onlyHealDamagedTargets;
        private bool m_useHealthToHeal;

        private LogicResourceData m_upgradeResource;
        private LogicProjectileData m_projectileData;
        private LogicSpellData m_dieDamageSpellData;
        private LogicSpellData m_spellOnDamageData;
        private LogicEffectData m_attackEffectData;
        private LogicEffectData m_attackEffect2Data;
        private LogicEffectData m_hitEffectData;
        private LogicEffectData m_activationEffect;
        private LogicEffectData m_dieDamageEffect;

        public void CreateReferences(CSVRow row, LogicData data, int upgLevel)
        {
            this.m_exportName = row.GetClampedValue("ExportName", upgLevel);
            this.m_upgradeTime = 86400 * row.GetClampedIntegerValue("BuildTimeD", upgLevel) +
                                 3600 * row.GetClampedIntegerValue("BuildTimeH", upgLevel) +
                                 60 * row.GetClampedIntegerValue("BuildTimeM", upgLevel) +
                                 row.GetClampedIntegerValue("BuildTimeS", upgLevel);
            this.m_upgradeResource = LogicDataTables.GetResourceByName(row.GetClampedValue("BuildResource", upgLevel), data);
            this.m_upgradeCost = row.GetClampedIntegerValue("BuildCost", upgLevel);
            this.m_attackRange = (row.GetClampedIntegerValue("AttackRange", upgLevel) << 9) / 100;
            this.m_attackSpeed = row.GetClampedIntegerValue("AttackSpeed", upgLevel);
            this.m_damage = LogicGamePlayUtil.DPSToSingleHit(row.GetClampedIntegerValue("DPS", upgLevel), this.m_attackSpeed);
            this.m_dieDamage = LogicGamePlayUtil.DPSToSingleHit(row.GetClampedIntegerValue("DieDamage", upgLevel), 1000);
            this.m_dieDamageRadius = (row.GetClampedIntegerValue("DieDamageRadius", upgLevel) << 9) / 100;
            this.m_dieDamageDelay = row.GetClampedIntegerValue("DieDamageDelay", upgLevel);
            this.m_pushback = (row.GetClampedIntegerValue("Pushback", upgLevel) << 9) / 100;
            this.m_cooldownOverride = row.GetClampedIntegerValue("CoolDownOverride", upgLevel);
            this.m_projectileData = LogicDataTables.GetProjectileByName(row.GetClampedValue("Projectile", upgLevel), data);
            this.m_dieDamageSpellData = LogicDataTables.GetSpellByName(row.GetClampedValue("DieDamageSpell", upgLevel), data);
            this.m_attackEffectData = LogicDataTables.GetEffectByName(row.GetClampedValue("AttackEffect", upgLevel), data);
            this.m_attackEffect2Data = LogicDataTables.GetEffectByName(row.GetClampedValue("AttackEffect2", upgLevel), data);
            this.m_hitEffectData = LogicDataTables.GetEffectByName(row.GetClampedValue("HitEffect", upgLevel), data);
            this.m_activationEffect = LogicDataTables.GetEffectByName(row.GetClampedValue("ActivationEffect", upgLevel), data);
            this.m_dieDamageEffect = LogicDataTables.GetEffectByName(row.GetClampedValue("DieDamageEffect", upgLevel), data);
            this.m_airTargets = row.GetClampedBooleanValue("AirTargets", upgLevel);
            this.m_groundTargets = row.GetClampedBooleanValue("GroundTargets", upgLevel);
            this.m_multiTargets = row.GetClampedBooleanValue("MultiTargets", upgLevel);
            this.m_selfAsAoeCenter = row.GetClampedBooleanValue("SelfAsAoeCenter", upgLevel);
            this.m_numMultiTargets = this.m_multiTargets ? LogicMath.Max(row.GetClampedIntegerValue("NumMultiTargets", upgLevel), 1) : 1;
            this.m_strengthWeight = row.GetClampedIntegerValue("StrengthWeight", upgLevel);
            this.m_spellOnDamageData = LogicDataTables.GetSpellByName(row.GetClampedValue("SpellOnDamage", upgLevel), data);
            this.m_damageToTriggerSpell = 100 * row.GetClampedIntegerValue("DamageToTriggerSpell", upgLevel);
            this.m_spellOnDamageCount = row.GetClampedIntegerValue("SpellOnDamageCount", upgLevel);
            this.m_customTargetHitBuildingInRange = row.GetBooleanValue("CustomTargetHitBuildingInRange", 0);
            this.m_attackCenterOnDeath = row.GetBooleanValue("AttackCenterOnDeath", 0);
            this.m_multiHitsTarget = row.GetClampedBooleanValue("MultiHitsTarget", upgLevel);

            if (row.GetColumnIndexByName("UseHealthToHeal") >= 0)
            {
                this.m_onlyHealDamagedTargets = row.GetBooleanValue("OnlyHealDamagedTargets", 0);
                this.m_useHealthToHeal = row.GetBooleanValue("UseHealthToHeal", 0);
                this.m_useHealthToHealPercentModifier = row.GetClampedIntegerValue("UseHealthToHealPercentModifier", upgLevel);
            }
        }

        public LogicResourceData GetUpgradeResource()
        {
            return this.m_upgradeResource;
        }

        public int GetUpgradeCost(LogicLevel level, LogicGameObjectData data, int upgLevel)
        {
            return LogicGamePlayUtil.CalcBuildingCostWithDiscounts(this.m_upgradeCost, level, data, upgLevel);
        }

        public int GetUpgradeTime(LogicLevel level, LogicGameObjectData data, int upgLevel)
        {
            return LogicGamePlayUtil.CalcBuildingTimeWithDiscounts(this.m_upgradeTime, level, data, upgLevel);
        }

        public int GetUpgradeTimeUnmodified()
        {
            return this.m_upgradeTime;
        }

        public int GetStrengthWeight()
        {
            return this.m_strengthWeight;
        }

        public int GetAttackRange()
        {
            return this.m_attackRange;
        }

        public int GetAttackSpeed()
        {
            return this.m_attackSpeed;
        }

        public string GetExportName()
        {
            return this.m_exportName;
        }

        public int GetDPS()
        {
            return LogicGamePlayUtil.SingleHitToDPS(this.m_numMultiTargets * this.m_damage, this.m_attackSpeed);
        }

        public int GetDamage()
        {
            return this.m_damage;
        }

        public int GetDieDamage()
        {
            return this.m_dieDamage;
        }

        public int GetDieDamageRadius()
        {
            return this.m_dieDamageRadius;
        }

        public int GetDieDamageDelay()
        {
            return this.m_dieDamageDelay;
        }

        public int GetPushback()
        {
            return this.m_pushback;
        }

        public int GetCooldownOverride()
        {
            return this.m_cooldownOverride;
        }

        public int GetNumMultiTargets()
        {
            return this.m_numMultiTargets;
        }

        public int GetDamageToTriggerSpell()
        {
            return this.m_damageToTriggerSpell;
        }

        public int GetSpellOnDamageCount()
        {
            return this.m_spellOnDamageCount;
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

        public bool GetMultiHitsTarget()
        {
            return this.m_multiHitsTarget;
        }

        public bool GetSelfAsAoeCenter()
        {
            return this.m_selfAsAoeCenter;
        }

        public bool GetCustomTargetHitBuildingInRange()
        {
            return this.m_customTargetHitBuildingInRange;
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

        public bool GetAttackCenterOnDeath()
        {
            return this.m_attackCenterOnDeath;
        }

        public LogicProjectileData GetProjectile()
        {
            return this.m_projectileData;
        }

        public LogicEffectData GetDieDamageEffect()
        {
            return this.m_dieDamageEffect;
        }

        public LogicSpellData GetDieDamageSpell()
        {
            return this.m_dieDamageSpellData;
        }

        public LogicSpellData GetSpellOnDamage()
        {
            return this.m_spellOnDamageData;
        }

        public LogicEffectData GetAttackEffect()
        {
            return this.m_attackEffectData;
        }

        public LogicEffectData GetAttackEffect2()
        {
            return this.m_attackEffect2Data;
        }

        public LogicEffectData GetHitEffect()
        {
            return this.m_hitEffectData;
        }
    }
}
