namespace Supercell.Magic.Logic.Data
{
    using Supercell.Magic.Logic.GameObject;
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Logic.Util;
    using Supercell.Magic.Titan.CSV;
    using Supercell.Magic.Titan.Debug;
    using Supercell.Magic.Titan.Math;

    public class LogicTrapData : LogicGameObjectData
    {
        private string m_swf;
        private string m_bigPictureSWF;
        private string m_exportNameLocked;
        private int m_hintPriority;
        private LogicData m_previewScenario;
        private LogicData m_altPreviewScenario;
        private string[] m_exportName;
        private string[] m_bigPicture;
        private string[] m_exportNameTriggered;
        private string[] m_exportNameBuildAnim;
        private string[] m_exportNameBroken;
        private string[] m_exportNameTriggeredAir;
        private string[] m_exportNameAir;
        private string[] m_exportNameBuildAnimAir;
        private string[] m_exportNameBrokenAir;

        private bool m_enableByCalendar;
        private bool m_hasAltMode;
        private bool m_visible;
        private bool m_ejectVictims;
        private bool m_airTrigger;
        private bool m_groundTrigger;

        private int m_upgradeLevelCount;
        private int m_preferredTargetDamageMod;
        private int m_minTriggerHousingLimit;
        private int m_timeBetweenSpawnsMS;
        private int m_spawnInitialDelayMS;
        private int m_throwDistance;
        private int m_triggerRadius;
        private int m_directionCount;
        private int m_actionFrame;
        private int m_pushback;
        private int m_speedMod;
        private int m_damageMod;
        private int m_hitDelayMS;
        private int m_hitCount;

        private int[] m_constructionTimes;
        private int[] m_townHallLevel;
        private int[] m_buildCost;
        private int[] m_strenghtWeight;
        private int[] m_damage;
        private int[] m_damageRadius;
        private int[] m_ejectHousingLimit;
        private int[] m_numSpawns;
        private int[] m_durationMS;

        private int m_width;
        private int m_height;

        private LogicProjectileData[] m_projectileData;

        private LogicSpellData m_spell;
        private LogicEffectData m_effectData;
        private LogicEffectData m_effect2Data;
        private LogicEffectData m_effectBrokenData;
        private LogicEffectData m_damageEffectData;
        private LogicEffectData m_pickUpEffectData;
        private LogicEffectData m_placingEffectData;
        private LogicEffectData m_appearEffectData;
        private LogicEffectData m_toggleAttackModeEffectData;
        private LogicCharacterData m_preferredTargetData;
        private LogicCharacterData m_spawnedCharGroundData;
        private LogicCharacterData m_spawnedCharAirData;
        private LogicResourceData m_buildResourceData;

        private int[] m_maxProjectileCount;
        private int[] m_spawnLvl;
        private int m_pushbackTime;
        private int m_pushbackHousingLimit;
        private bool m_disabled;
        private bool m_penetratingProjectile;
        private int m_penetratingRadius;
        private int m_penetratingExtraRange;
        private int m_maxTargetRange;
        private int m_ejectRadius;
        private int m_radialThrowDistance;
        private int m_radialThrowRadius;
        private int m_radialThrowPushTimeOverride;
        private int m_heroDamagePercent;
        private int m_petDamagePercent;
        private int m_siegeDamagePercent;
        private int m_triggerTickModulo;
        private bool m_ejectWhenKilling;
        private bool m_attemptEjectBeforeDamage;
        private bool m_targetHighestHousing;
        private int m_fadeTimeMS;

        public LogicTrapData(CSVRow row, LogicDataTable table) : base(row, table)
        {
            // LogicTrapData.
        }

        public override void CreateReferences()
        {
            base.CreateReferences();

            this.m_width = this.GetIntegerValue("Width", 0);
            this.m_height = this.GetIntegerValue("Height", 0);

            this.m_upgradeLevelCount = this.m_row.GetBiggestArraySize();

            this.m_swf = this.GetValue("SWF", 0);
            this.m_bigPictureSWF = this.GetValue("BigPictureSWF", 0);
            this.m_exportNameLocked = this.GetValue("ExportNameLocked", 0);
            this.m_hintPriority = this.GetIntegerValue("HintPriority", 0);
            this.m_previewScenario = LogicDataTables.GetPreviewScenarioByName(this.GetValue("PreviewScenario", 0), this);
            this.m_altPreviewScenario = LogicDataTables.GetPreviewScenarioByName(this.GetValue("AltPreviewScenario", 0), this);
            this.m_exportName = new string[this.m_upgradeLevelCount];
            this.m_bigPicture = new string[this.m_upgradeLevelCount];
            this.m_exportNameTriggered = new string[this.m_upgradeLevelCount];
            this.m_exportNameBuildAnim = new string[this.m_upgradeLevelCount];
            this.m_exportNameBroken = new string[this.m_upgradeLevelCount];
            this.m_exportNameTriggeredAir = new string[this.m_upgradeLevelCount];
            this.m_exportNameAir = new string[this.m_upgradeLevelCount];
            this.m_exportNameBuildAnimAir = new string[this.m_upgradeLevelCount];
            this.m_exportNameBrokenAir = new string[this.m_upgradeLevelCount];

            this.m_buildCost = new int[this.m_upgradeLevelCount];
            this.m_townHallLevel = new int[this.m_upgradeLevelCount];
            this.m_strenghtWeight = new int[this.m_upgradeLevelCount];
            this.m_damage = new int[this.m_upgradeLevelCount];
            this.m_damageRadius = new int[this.m_upgradeLevelCount];
            this.m_ejectHousingLimit = new int[this.m_upgradeLevelCount];
            this.m_numSpawns = new int[this.m_upgradeLevelCount];
            this.m_durationMS = new int[this.m_upgradeLevelCount];
            this.m_constructionTimes = new int[this.m_upgradeLevelCount];

            this.m_projectileData = new LogicProjectileData[this.m_upgradeLevelCount];
            this.m_maxProjectileCount = new int[this.m_upgradeLevelCount];
            this.m_spawnLvl = new int[this.m_upgradeLevelCount];

            // The v17 table counts the spawn level from 0.
            int firstSpawnLvl = this.HasColumn(LogicData.GlobalIdColumn) ? 1 : 0;

            for (int i = 0; i < this.m_upgradeLevelCount; i++)
            {
                this.m_exportName[i] = this.GetClampedValue("ExportName", i);
                this.m_bigPicture[i] = this.GetClampedValue("BigPicture", i);
                this.m_exportNameTriggered[i] = this.GetClampedValue("ExportNameTriggered", i);
                this.m_exportNameBuildAnim[i] = this.GetClampedValue("ExportNameBuildAnim", i);
                this.m_exportNameBroken[i] = this.GetClampedValue("ExportNameBroken", i);
                this.m_exportNameTriggeredAir[i] = this.GetClampedValue("ExportNameTriggeredAir", i);
                this.m_exportNameAir[i] = this.GetClampedValue("ExportNameAir", i);
                this.m_exportNameBuildAnimAir[i] = this.GetClampedValue("ExportNameBuildAnimAir", i);
                this.m_exportNameBrokenAir[i] = this.GetClampedValue("ExportNameBrokenAir", i);

                this.m_buildCost[i] = this.GetClampedIntegerValue("BuildCost", i);
                this.m_townHallLevel[i] = LogicMath.Max(this.GetClampedIntegerValue("TownHallLevel", i) - 1, 0);
                this.m_strenghtWeight[i] = this.GetClampedIntegerValue("StrengthWeight", i);
                this.m_damage[i] = LogicGamePlayUtil.DPSToSingleHit(this.GetClampedIntegerValue("Damage", i), 1000);
                this.m_damageRadius[i] = (this.GetClampedIntegerValue("DamageRadius", i) << 9) / 100;
                this.m_ejectHousingLimit[i] = this.GetIntegerValue("EjectHousingLimit", i);
                this.m_numSpawns[i] = this.GetClampedIntegerValue("NumSpawns", i);
                this.m_durationMS[i] = this.GetClampedIntegerValue("DurationMS", i);
                this.m_constructionTimes[i] = 86400 * this.GetIntegerValue("BuildTimeD", i) +
                                              3600 * this.GetIntegerValue("BuildTimeH", i) +
                                              60 * this.GetIntegerValue("BuildTimeM", i);
                this.m_projectileData[i] = LogicDataTables.GetProjectileByName(this.GetValue("Projectile", i), this);

                this.m_maxProjectileCount[i] = this.GetClampedIntegerValue("MaxProjectileCount", i);
                this.m_spawnLvl[i] = this.GetClampedIntegerValue("SpawnLvl", i) - firstSpawnLvl;
            }

            this.m_preferredTargetData = LogicDataTables.GetCharacterByName(this.GetValue("PreferredTarget", 0), this);
            this.m_preferredTargetDamageMod = this.GetIntegerValue("PreferredTargetDamageMod", 0);

            if (this.m_preferredTargetDamageMod == 0)
            {
                this.m_preferredTargetDamageMod = 100;
            }

            this.m_buildResourceData = LogicDataTables.GetResourceByName(this.GetValue("BuildResource", 0), this);

            if (this.m_buildResourceData == null)
            {
                Debugger.Error("build resource is not defined for trap: " + this.GetName());
            }

            this.m_ejectVictims = this.GetBooleanValue("EjectVictims", 0);
            this.m_actionFrame = 1000 * this.GetIntegerValue("ActionFrame", 0) / 24;
            this.m_pushback = (this.GetIntegerValue("Pushback", 0) << 9) / 100;
            this.m_effectData = LogicDataTables.GetEffectByName(this.GetValue("Effect", 0), this);
            this.m_effect2Data = LogicDataTables.GetEffectByName(this.GetValue("Effect2", 0), this);
            this.m_effectBrokenData = LogicDataTables.GetEffectByName(this.GetValue("EffectBroken", 0), this);
            this.m_damageEffectData = LogicDataTables.GetEffectByName(this.GetValue("DamageEffect", 0), this);
            this.m_pickUpEffectData = LogicDataTables.GetEffectByName(this.GetValue("PickUpEffect", 0), this);
            this.m_placingEffectData = LogicDataTables.GetEffectByName(this.GetValue("PlacingEffect", 0), this);
            this.m_appearEffectData = LogicDataTables.GetEffectByName(this.GetValue("AppearEffect", 0), this);
            this.m_toggleAttackModeEffectData = LogicDataTables.GetEffectByName(this.GetValue("ToggleAttackModeEffect", 0), this);
            this.m_triggerRadius = (this.GetIntegerValue("TriggerRadius", 0) << 9) / 100;
            this.m_directionCount = this.GetIntegerValue("DirectionCount", 0);
            this.m_spell = LogicDataTables.GetSpellByName(this.GetValue("Spell", 0), this);
            this.m_airTrigger = this.GetBooleanValue("AirTrigger", 0);
            this.m_groundTrigger = this.GetBooleanValue("GroundTrigger", 0);
            this.m_speedMod = this.GetIntegerValue("SpeedMod", 0);
            this.m_damageMod = this.GetIntegerValue("DamageMod", 0);
            this.m_hitDelayMS = this.GetIntegerValue("HitDelayMS", 0);
            this.m_hitCount = this.GetIntegerValue("HitCnt", 0);
            this.m_minTriggerHousingLimit = this.GetIntegerValue("MinTriggerHousingLimit", 0);
            this.m_spawnedCharGroundData = LogicDataTables.GetCharacterByName(this.GetValue("SpawnedCharGround", 0), this);
            this.m_spawnedCharAirData = LogicDataTables.GetCharacterByName(this.GetValue("SpawnedCharAir", 0), this);
            this.m_timeBetweenSpawnsMS = this.GetIntegerValue("TimeBetweenSpawnsMs", 0);
            this.m_spawnInitialDelayMS = this.GetIntegerValue("SpawnInitialDelayMs", 0);
            this.m_throwDistance = this.GetIntegerValue("ThrowDistance", 0);
            this.m_hasAltMode = this.GetBooleanValue("HasAltMode", 0);
            this.m_visible = this.GetBooleanValue("Visible", 0);
            this.m_enableByCalendar = this.GetBooleanValue("EnabledByCalendar", 0);

            if (this.m_enableByCalendar)
            {
                if (this.m_upgradeLevelCount > 1)
                {
                    Debugger.Error("Temporary traps should not have upgrade levels!");
                }
            }

            this.m_pushbackTime = this.GetIntegerValue("PushbackTime", 0);
            this.m_pushbackHousingLimit = this.GetIntegerValue("PushbackHousingLimit", 0);
            this.m_disabled = this.GetBooleanValue("Disabled", 0);
            this.m_penetratingProjectile = this.GetBooleanValue("PenetratingProjectile", 0);
            this.m_penetratingRadius = (this.GetIntegerValue("PenetratingRadius", 0) << 9) / 100;
            this.m_penetratingExtraRange = (this.GetIntegerValue("PenetratingExtraRange", 0) << 9) / 100;
            this.m_maxTargetRange = 2 * this.m_triggerRadius;

            int maxTargetRange = this.GetIntegerValue("MaxTargetRange", 0);

            if (maxTargetRange >= 1)
            {
                this.m_maxTargetRange = (maxTargetRange << 9) / 100;
            }

            this.m_ejectRadius = this.HasColumn("EjectRadius") ? (this.GetIntegerValue("EjectRadius", 0) << 9) / 100 : this.m_triggerRadius;
            this.m_radialThrowDistance = this.HasColumn("RadialThrowDistance") ? this.GetIntegerValue("RadialThrowDistance", 0) : this.m_throwDistance;
            this.m_radialThrowRadius = this.HasColumn("RadialThrowRadius") ? (this.GetIntegerValue("RadialThrowRadius", 0) << 9) / 100 : this.m_damageRadius[0];
            this.m_radialThrowPushTimeOverride = this.GetIntegerValue("RadialThrowPushTimeOverride", 0);
            this.m_heroDamagePercent = LogicMath.Clamp(100 - this.GetIntegerValue("HeroDamageReductionPercent", 0), 0, 100);
            this.m_petDamagePercent = LogicMath.Clamp(100 - this.GetIntegerValue("PetDamageReductionPercent", 0), 0, 100);
            this.m_siegeDamagePercent = LogicMath.Clamp(100 - this.GetIntegerValue("SiegeDamageReductionPercent", 0), 0, 100);
            this.m_triggerTickModulo = this.GetIntegerValue("TriggerTickModulo", 0);
            this.m_ejectWhenKilling = this.GetBooleanValue("EjectWhenKilling", 0);
            this.m_attemptEjectBeforeDamage = this.GetBooleanValue("AttemptEjectBeforeDamage", 0);
            this.m_targetHighestHousing = this.GetBooleanValue("TargetHighestHousing", 0);
            this.m_fadeTimeMS = 1000;

            int fadeTimeMS = this.GetIntegerValue("FadeTimeMS", 0);

            if (fadeTimeMS >= 1)
            {
                this.m_fadeTimeMS = fadeTimeMS;
            }
        }

        public string GetIconExportName(int upgLevel)
        {
            return this.m_directionCount > 0 ? this.m_exportName[upgLevel] + "_0" : this.m_exportName[upgLevel];
        }

        public string GetExportName(int upgLevel, bool air, int direction)
        {
            string name = air ? this.m_exportNameAir[upgLevel] : this.m_exportName[upgLevel];
            return this.m_directionCount > 0 ? name + "_" + direction : name;
        }

        public string GetExportNameTriggered(int upgLevel, bool air, int direction)
        {
            string name = air ? this.m_exportNameTriggeredAir[upgLevel] : this.m_exportNameTriggered[upgLevel];
            return this.m_directionCount > 0 ? name + "_" + direction : name;
        }

        public string GetExportNameUpgrade(int upgLevel, bool air)
        {
            return air ? this.m_exportNameBuildAnimAir[upgLevel] : this.m_exportNameBuildAnim[upgLevel];
        }

        public string GetExportNameBroken(int upgLevel, bool air, int direction)
        {
            string name = air ? this.m_exportNameBrokenAir[upgLevel] : this.m_exportNameBroken[upgLevel];
            return this.m_directionCount > 0 ? name + "_" + direction : name;
        }

        public string GetExportNameLocked()
        {
            return this.m_exportNameLocked;
        }

        public int GetWidth()
        {
            return this.m_width;
        }

        public int GetHeight()
        {
            return this.m_height;
        }

        public int GetUpgradeLevelCount()
        {
            return this.m_upgradeLevelCount;
        }

        public int GetSpawnInitialDelayMS()
        {
            return this.m_spawnInitialDelayMS;
        }

        public int GetNumSpawns(int upgLevel)
        {
            return this.m_numSpawns[upgLevel];
        }

        public int GetConstructionTime(int upgLevel, LogicLevel level)
        {
            return LogicGamePlayUtil.CalcBuildingTimeWithDiscounts(this.m_constructionTimes[upgLevel], level, this, upgLevel);
        }

        public LogicResourceData GetBuildResource()
        {
            return this.m_buildResourceData;
        }

        public int GetBuildCost(int upgLevel, LogicLevel level)
        {
            if (upgLevel >= this.GetUpgradeLevelCount())
            {
                return 0;
            }

            if (this.IsCapitalObject())
            {
                return this.m_buildCost[upgLevel];
            }

            return LogicGamePlayUtil.CalcBuildingCostWithDiscounts(this.m_buildCost[upgLevel], level, this, upgLevel);
        }

        public int GetRequiredTownHallLevel(int upgLevel)
        {
            return this.m_townHallLevel[upgLevel];
        }

        // Zero triggers once.
        public virtual int GetCapitalTriggerCount()
        {
            return 0;
        }

        public LogicCharacterData GetSpawnedCharAir()
        {
            return this.m_spawnedCharAirData;
        }

        public LogicCharacterData GetSpawnedCharGround()
        {
            return this.m_spawnedCharGroundData;
        }

        public bool HasAlternativeMode()
        {
            return this.m_hasAltMode;
        }

        public bool IsVisible()
        {
            return this.m_visible;
        }

        public int GetThrowDistance()
        {
            return this.m_throwDistance;
        }

        public int GetDirectionCount()
        {
            return this.m_directionCount;
        }

        public int GetDamage(int idx)
        {
            return this.m_damage[idx];
        }

        public int GetDamageRadius(int idx)
        {
            return this.m_damageRadius[idx];
        }

        public override bool IsEnableByCalendar()
        {
            return this.m_enableByCalendar;
        }

        public int GetStrengthWeight(int idx)
        {
            return this.m_strenghtWeight[idx];
        }

        public int GetEjectHousingLimit(int idx)
        {
            return this.m_ejectHousingLimit[idx];
        }

        public int GetPushback()
        {
            return this.m_pushback;
        }

        public int GetMaxUpgradeLevelForTownHallLevel(int townHallLevel)
        {
            int count = this.m_upgradeLevelCount;

            while (count > 0)
            {
                if (this.GetRequiredTownHallLevel(--count) <= townHallLevel)
                {
                    return count;
                }
            }

            return -1;
        }

        public bool GetEjectVictims()
        {
            return this.m_ejectVictims;
        }

        public bool GetAirTrigger()
        {
            return this.m_airTrigger;
        }

        public bool GetGroundTrigger()
        {
            return this.m_groundTrigger;
        }

        public int GetMinTriggerHousingLimit()
        {
            return this.m_minTriggerHousingLimit;
        }

        public int GetTimeBetweenSpawnsMS()
        {
            return this.m_timeBetweenSpawnsMS;
        }

        public int GetTriggerRadius()
        {
            return this.m_triggerRadius;
        }

        public int GetActionFrame()
        {
            return this.m_actionFrame;
        }

        public int GetSpeedMod()
        {
            return this.m_speedMod;
        }

        public int GetDamageMod()
        {
            return this.m_damageMod;
        }

        public int GetDurationMS(int upgLevel)
        {
            return this.m_durationMS[upgLevel];
        }

        public int GetHitDelayMS()
        {
            return this.m_hitDelayMS;
        }

        public int GetHitCount()
        {
            return this.m_hitCount;
        }

        public LogicSpellData GetSpell()
        {
            return this.m_spell;
        }

        public LogicProjectileData GetProjectile(int idx)
        {
            return this.m_projectileData[idx];
        }

        public LogicEffectData GetEffect()
        {
            return this.m_effectData;
        }

        public LogicEffectData GetEffect2()
        {
            return this.m_effect2Data;
        }

        public LogicEffectData GetEffectBroken()
        {
            return this.m_effectBrokenData;
        }

        public LogicEffectData GetDamageEffect()
        {
            return this.m_damageEffectData;
        }

        public LogicEffectData GetPickUpEffect()
        {
            return this.m_pickUpEffectData;
        }

        public LogicEffectData GetPlacingEffect()
        {
            return this.m_placingEffectData;
        }

        public LogicEffectData GetAppearEffect()
        {
            return this.m_appearEffectData;
        }

        public LogicEffectData GetToggleAttackModeEffect()
        {
            return this.m_toggleAttackModeEffectData;
        }

        public LogicCharacterData GetPreferredTarget()
        {
            return this.m_preferredTargetData;
        }

        public int GetPreferredTargetDamageMod()
        {
            return this.m_preferredTargetDamageMod;
        }

        public int GetMaxProjectileCount(int upgLevel)
        {
            return this.m_maxProjectileCount[upgLevel];
        }

        public int GetSpawnLvl(int upgLevel)
        {
            return this.m_spawnLvl[upgLevel];
        }

        public int GetPushbackTime()
        {
            return this.m_pushbackTime;
        }

        public int GetPushbackHousingLimit()
        {
            return this.m_pushbackHousingLimit;
        }

        public bool GetDisabled()
        {
            return this.m_disabled;
        }

        public bool GetPenetratingProjectile()
        {
            return this.m_penetratingProjectile;
        }

        public int GetPenetratingRadius()
        {
            return this.m_penetratingRadius;
        }

        public int GetPenetratingExtraRange()
        {
            return this.m_penetratingExtraRange;
        }

        public int GetMaxTargetRange()
        {
            return this.m_maxTargetRange;
        }

        public int GetFadeTimeMS()
        {
            return this.m_fadeTimeMS;
        }

        public bool IsSingleTarget()
        {
            if (this.m_damageRadius[0] != 0 || this.m_penetratingRadius != 0 || this.m_ejectVictims || this.m_spell != null)
            {
                return false;
            }

            return this.m_projectileData[0] == null || this.m_maxProjectileCount[0] < 2;
        }

        public bool HasRectangularTriggerArea(int upgLevel)
        {
            return this.m_directionCount >= 1 && this.m_projectileData[upgLevel] != null && this.m_projectileData[upgLevel].GetPenetratingHitBoxWidth() > 0;
        }

        public bool IsTriggeredByInvisibleUnits()
        {
            return this.m_damageRadius[0] > 0 || this.m_projectileData[0] != null || this.m_spell != null || this.m_ejectHousingLimit[0] > 0;
        }

        public int GetDamageAgainst(LogicGameObject target, int damage)
        {
            if (target != null)
            {
                if (target.IsHero() && this.m_heroDamagePercent != 100)
                {
                    return this.m_heroDamagePercent * damage / 100;
                }

                if (target.IsPet() && this.m_petDamagePercent != 100)
                {
                    return this.m_petDamagePercent * damage / 100;
                }

                if (target.IsSiegeMachine() && this.m_siegeDamagePercent != 100)
                {
                    return this.m_siegeDamagePercent * damage / 100;
                }
            }

            return damage;
        }

        public bool GetEjectWhenKilling()
        {
            return this.m_ejectWhenKilling;
        }

        public bool GetAttemptEjectBeforeDamage()
        {
            return this.m_attemptEjectBeforeDamage;
        }

        public int GetEjectRadius()
        {
            return this.m_ejectRadius;
        }

        public int GetHeroDamagePercent()
        {
            return this.m_heroDamagePercent;
        }

        public bool GetTargetHighestHousing()
        {
            return this.m_targetHighestHousing;
        }

        public int GetRadialThrowDistance()
        {
            return this.m_radialThrowDistance;
        }

        public int GetRadialThrowRadius()
        {
            return this.m_radialThrowRadius;
        }

        public int GetRadialThrowPushTimeOverride()
        {
            return this.m_radialThrowPushTimeOverride;
        }

        public int GetTriggerTickModulo()
        {
            return this.m_triggerTickModulo;
        }

        public string GetSpecialAbilities(int index) => GetClampedValue("SpecialAbilities", index);
        public string GetSpecialAbilitiesLevel(int index) => GetClampedValue("SpecialAbilitiesLevel", index);
        public string GetStatBars() => GetValue("StatBars", 0);
    }
}