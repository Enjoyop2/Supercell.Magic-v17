namespace Supercell.Magic.Logic.Data
{
    using Supercell.Magic.Titan.CSV;
    using Supercell.Magic.Titan.Math;
    using Supercell.Magic.Titan.Util;

    public class LogicHeroData : LogicCharacterData
    {
        private bool m_noDefence;
        private bool m_abilityOnce;
        private bool m_abilityStealth;
        private bool m_abilityAffectsHero;
        private bool m_hasAltMode;
        private bool m_altModeFlying;

        private int m_maxSearchRadiusForDefender;
        private int m_abilityCooldown;
        private int m_activationTime;
        private int m_activeDuration;
        private int m_alertRadius;
        private int m_abilityRadius;
        private int m_sleepOffsetX;
        private int m_sleepOffsetY;
        private int m_patrolRadius;
        private int m_abilityDelay;

        private int[] m_abilityLevelFromHeroLevel; // 1456
        private int m_value1620;
        private int[] m_abilityTime;
        private int[] m_requiredHeroTavernLevel;
        private int[] m_levelGrantedByTavernLevel;
        private int[] m_abilitySpeedBoost;
        private int[] m_abilitySpeedBoost2;
        private int[] m_abilityDamageBoostPercent;
        private int[] m_abilitySummonTroopCount;
        private int[] m_abilityHealthIncrease;
        private int[] m_abilityShieldProjectileSpeed;
        private int[] m_abilityShieldProjectileDamageMod;
        private int[] m_abilitySpellLevel;
        private int[] m_abilityDamageBoostOffset;
        private int[] m_abilityDamageBoost;
        private int[] m_regenerationTimeSecs;
        private int[] m_requiredTownHallLevel;
        private int[] m_strengthWeight2;
        private int[] m_migrationGearLevel;

        private string m_value1208;
        private string m_value1256;
        private string m_value1272;
        private string m_value1288;
        private string m_value1304;
        private string m_value1320;
        private string m_value1336;
        private string m_value1352;
        private string m_value1368;
        private string[] m_value1672;
        private string[] m_value1688;
        private string m_value1696;
        private string m_smallPictureSWF;
        private string m_smallPicture;
        private string m_abilityTID;
        private string m_abilityDescTID;
        private string m_abilityIcon;
        private string m_abilityBigPictureExportName;

        private LogicCharacterData m_abilityAffectsCharacterData;
        private LogicCharacterData m_abilitySummonTroopData;
        private LogicEffectData m_abilityTriggerEffectData;
        private LogicEffectData m_specialAbilityEffectData;
        private LogicEffectData m_celebreateEffectData;

        private LogicSpellData[] m_abilitySpellData;

        private LogicProjectileData[] m_abilityProjectileData;
        private int[] m_abilityDamage;
        private int[] m_abilityExtraPowerMaxLevel;
        private bool m_abilityAffectsSummonedUnits;
        private bool m_useAutoHeroAbility;
        private int m_abilityProjectileBounces;
        private int m_abilityProjectileRange;
        private int m_abilityProjectileCount;
        private LogicEffectData m_controlledMoveEffectData;

        public LogicHeroData(CSVRow row, LogicDataTable table) : base(row, table)
        {
            // LogicHeroData.
        }

        public override void CreateReferences()
        {
            base.CreateReferences();

            this.m_maxSearchRadiusForDefender = (this.GetIntegerValue("MaxSearchRadiusForDefender", 0) << 9) / 100;

            int biggestArraySize = this.m_row.GetBiggestArraySize();

            this.m_abilitySpellData = new LogicSpellData[biggestArraySize];
            this.m_regenerationTimeSecs = new int[biggestArraySize];
            this.m_requiredTownHallLevel = new int[biggestArraySize];
            this.m_abilityLevelFromHeroLevel = new int[biggestArraySize];
            this.m_value1620 = 0;
            this.m_value1672 = new string[biggestArraySize];
            this.m_value1688 = new string[biggestArraySize];
            this.m_abilityTime = new int[biggestArraySize];
            this.m_requiredHeroTavernLevel = new int[biggestArraySize];
            this.m_levelGrantedByTavernLevel = new int[biggestArraySize];
            this.m_abilitySpeedBoost = new int[biggestArraySize];
            this.m_abilitySpeedBoost2 = new int[biggestArraySize];
            this.m_abilityDamageBoostPercent = new int[biggestArraySize];
            this.m_abilitySummonTroopCount = new int[biggestArraySize];
            this.m_abilityHealthIncrease = new int[biggestArraySize];
            this.m_abilityShieldProjectileSpeed = new int[biggestArraySize];
            this.m_abilityShieldProjectileDamageMod = new int[biggestArraySize];
            this.m_abilitySpellLevel = new int[biggestArraySize];
            this.m_abilityDamageBoostOffset = new int[biggestArraySize];
            this.m_abilityDamageBoost = new int[biggestArraySize];
            this.m_strengthWeight2 = new int[biggestArraySize];
            this.m_migrationGearLevel = new int[biggestArraySize];
            this.m_abilityProjectileData = new LogicProjectileData[biggestArraySize];
            this.m_abilityDamage = new int[biggestArraySize];
            this.m_abilityExtraPowerMaxLevel = new int[biggestArraySize];

            for (int i = 0; i < biggestArraySize; i++)
            {
                this.m_regenerationTimeSecs[i] = LogicMath.Max(60 * this.GetClampedIntegerValue("RegenerationTimeMinutes", i), 1);
                this.m_requiredTownHallLevel[i] = this.GetClampedIntegerValue("RequiredTownHallLevel", i) - 1;
                this.m_requiredHeroTavernLevel[i] = this.GetClampedIntegerValue("RequiredHeroTavernLevel", i) - 1;
                this.m_levelGrantedByTavernLevel[i] = this.GetClampedIntegerValue("LevelGrantedByTavernLevel", i) - 1;
                this.m_abilityTime[i] = this.GetClampedIntegerValue("AbilityTime", i);
                this.m_abilitySpeedBoost[i] = this.GetClampedIntegerValue("AbilitySpeedBoost", i);
                this.m_abilitySpeedBoost2[i] = this.GetClampedIntegerValue("AbilitySpeedBoost2", i);
                this.m_abilityDamageBoostPercent[i] = this.GetClampedIntegerValue("AbilityDamageBoostPercent", i);
                this.m_abilitySummonTroopCount[i] = this.GetClampedIntegerValue("AbilitySummonTroopCount", i);
                this.m_abilityHealthIncrease[i] = this.GetClampedIntegerValue("AbilityHealthIncrease", i);
                this.m_abilityShieldProjectileSpeed[i] = this.GetClampedIntegerValue("AbilityShieldProjectileSpeed", i);
                this.m_abilityShieldProjectileDamageMod[i] = this.GetClampedIntegerValue("AbilityShieldProjectileDamageMod", i);
                this.m_abilitySpellData[i] = LogicDataTables.GetSpellByName(this.GetClampedValue("AbilitySpell", i), this);
                this.m_abilitySpellLevel[i] = this.GetClampedIntegerValue("AbilitySpellLevel", i);
                // 0x100A417C8. A simultaneous change to several ability values still advances the level just once.
                if (i > 0 && (this.m_abilityDamageBoostPercent[i] != this.m_abilityDamageBoostPercent[i - 1] ||
                              this.m_abilityTime[i] != this.m_abilityTime[i - 1] ||
                              this.m_abilitySpellLevel[i] != this.m_abilitySpellLevel[i - 1] ||
                              this.m_abilitySpellData[i] != this.m_abilitySpellData[i - 1] ||
                              this.m_abilitySummonTroopCount[i] != this.m_abilitySummonTroopCount[i - 1] ||
                              this.m_abilityHealthIncrease[i] != this.m_abilityHealthIncrease[i - 1]))
                {
                    this.m_value1620++;
                }

                this.m_abilityLevelFromHeroLevel[i] = this.m_value1620;
                this.m_abilityDamageBoostOffset[i] = this.GetClampedIntegerValue("AbilityDamageBoostOffset", i);

                int damage = this.m_attackerItemData[i].GetDPS(0);
                int offset = this.m_abilityDamageBoostOffset[i];

                this.m_abilityDamageBoost[i] = (100 * (damage + offset) + damage / 2) / damage - 100;
                this.m_strengthWeight2[i] = this.GetClampedIntegerValue("StrengthWeight2", i);
                this.m_migrationGearLevel[i] = this.GetClampedIntegerValue("MigrationGearLevel", i) - 1;

                this.m_abilityProjectileData[i] = LogicDataTables.GetProjectileByName(this.GetClampedValue("AbilityProjectile", i), this);
                this.m_abilityDamage[i] = 100 * this.GetClampedIntegerValue("AbilityDamage", i);
                this.m_abilityExtraPowerMaxLevel[i] = this.GetClampedIntegerValue("AbilityExtraPowerMaxLevel", i);

                // Keep animation table names. The server resource list omits the multi-table animations.csv.
                this.m_value1688[i] = this.GetClampedValue("AltModeAnimation", i);
                this.m_value1672[i] = this.GetClampedValue("AnimationActivated", i);
            }

            this.m_alertRadius = (this.GetIntegerValue("AlertRadius", 0) << 9) / 100;
            this.m_abilityStealth = this.GetBooleanValue("AbilityStealth", 0);
            this.m_abilityRadius = this.GetIntegerValue("AbilityRadius", 0);
            this.m_abilityAffectsHero = this.GetBooleanValue("AbilityAffectsHero", 0);
            this.m_abilityAffectsCharacterData = LogicDataTables.GetCharacterByName(this.GetValue("AbilityAffectsCharacter", 0), this);
            this.m_abilityTriggerEffectData = LogicDataTables.GetEffectByName(this.GetValue("AbilityTriggerEffect", 0), this);
            this.m_abilityOnce = this.GetBooleanValue("AbilityOnce", 0);
            this.m_abilityCooldown = this.GetIntegerValue("AbilityCooldown", 0);
            this.m_abilitySummonTroopData = LogicDataTables.GetCharacterByName(this.GetValue("AbilitySummonTroop", 0), this);
            this.m_specialAbilityEffectData = LogicDataTables.GetEffectByName(this.GetValue("SpecialAbilityEffect", 0), this);
            this.m_celebreateEffectData = LogicDataTables.GetEffectByName(this.GetValue("CelebrateEffect", 0), this);
            this.m_sleepOffsetX = (this.GetIntegerValue("SleepOffsetX", 0) << 9) / 100;
            this.m_sleepOffsetY = (this.GetIntegerValue("SleepOffsetY", 0) << 9) / 100;
            this.m_patrolRadius = (this.GetIntegerValue("PatrolRadius", 0) << 9) / 100;
            this.m_value1208 = this.GetValue("ShortInfoTID", 0);
            this.m_smallPictureSWF = this.GetValue("SmallPictureSWF", 0);
            this.m_smallPicture = this.GetValue("SmallPicture", 0);
            this.m_value1256 = this.GetValue("SquarePictureSWF", 0);
            this.m_value1272 = this.GetValue("SquarePicture", 0);
            this.m_value1288 = this.GetValue("ArmyTrainingPictureSWF", 0);
            this.m_value1304 = this.GetValue("ArmyTrainingPicture", 0);
            this.m_value1320 = this.GetValue("HeroFlagSWF", 0);
            this.m_value1336 = this.GetValue("HeroFlagExportName", 0);
            this.m_value1352 = this.GetValue("HeroFlagBaseExportName", 0);
            this.m_value1368 = this.GetValue("HeroBannerPrefix", 0);
            this.m_abilityTID = this.GetValue("AbilityTID", 0);
            this.m_abilityDescTID = this.GetValue("AbilityDescTID", 0);
            this.m_abilityIcon = this.GetValue("AbilityIcon", 0);
            this.m_abilityDelay = this.GetIntegerValue("AbilityDelay", 0);
            this.m_abilityBigPictureExportName = this.GetValue("AbilityBigPictureExportName", 0);
            this.m_hasAltMode = this.GetBooleanValue("HasAltMode", 0);
            this.m_altModeFlying = this.GetBooleanValue("AltModeFlying", 0);
            this.m_noDefence = this.GetBooleanValue("NoDefence", 0);
            this.m_activationTime = this.GetIntegerValue("ActivationTime", 0);
            this.m_activeDuration = this.GetIntegerValue("ActiveDuration", 0);

            this.m_abilityAffectsSummonedUnits = this.GetBooleanValue("AbilityAffectsSummonedUnits", 0);
            this.m_useAutoHeroAbility = this.GetBooleanValue("UseAutoHeroAbility", 0);
            this.m_abilityProjectileBounces = this.GetIntegerValue("AbilityProjectileBounces", 0);
            this.m_abilityProjectileRange = (this.GetIntegerValue("AbilityProjectileRange", 0) << 9) / 100;
            this.m_abilityProjectileCount = this.GetIntegerValue("AbilityProjectileCount", 0);
            this.m_value1696 = this.GetValue("Gender", 0);
            this.m_controlledMoveEffectData = LogicDataTables.GetEffectByName(this.GetValue("ControlledMoveEffect", 0), this);
        }

        public int GetAbilityLevelFromHeroLevel(int upgLevel)
        {
            return upgLevel < 0 || upgLevel >= this.GetUpgradeLevelCount() ? 0 : this.m_abilityLevelFromHeroLevel[upgLevel];
        }

        public int GetNextHeroLevelWithAbilityUpgrade(int upgLevel)
        {
            int level = this.GetAbilityLevelFromHeroLevel(upgLevel);

            for (int i = upgLevel + 1; i < this.GetUpgradeLevelCount(); i++)
            {
                if (this.GetAbilityLevelFromHeroLevel(i) > level)
                {
                    return i;
                }
            }

            return 0;
        }

        /// <summary>0x100A42748. The first upgrade of any already unlocked special ability.</summary>
        public int GetNextHeroLevelWithSpecialAbilityUpgrade(int upgLevel)
        {
            if (this.HasSpecialAbilities(upgLevel))
            {
                LogicArrayList<int> levels = this.GetSpecialAbilitiesLevel(upgLevel);

                for (int i = upgLevel + 1; i < this.GetUpgradeLevelCount(); i++)
                {
                    LogicArrayList<int> nextLevels = this.GetSpecialAbilitiesLevel(i);

                    for (int j = 0; j < levels.Size(); j++)
                    {
                        if (nextLevels[j] > levels[j])
                        {
                            return i;
                        }
                    }
                }
            }

            return 0;
        }

        public int GetUnlockSpecialAbilityLevel()
        {
            for (int i = 0; i < this.GetUpgradeLevelCount(); i++)
            {
                if (this.HasSpecialAbilities(i))
                {
                    return i;
                }
            }

            return 0;
        }

        public int GetMigrationGearLevel(int upgLevel)
        {
            return this.m_migrationGearLevel[upgLevel];
        }

        public bool GetAbilityStealth()
        {
            return this.m_abilityStealth;
        }

        public bool GetAbilityAffectsHero()
        {
            return this.m_abilityAffectsHero;
        }

        public int GetAbilityHealthIncrease(int upgLevel)
        {
            return this.m_abilityHealthIncrease[upgLevel];
        }

        public bool HasHasAltMode()
        {
            return this.m_hasAltMode;
        }

        public bool GetAltModeFlying()
        {
            return this.m_altModeFlying;
        }

        public int GetMaxSearchRadiusForDefender()
        {
            return this.m_maxSearchRadiusForDefender;
        }

        public int GetActivationTime()
        {
            return this.m_activationTime;
        }

        public int GetActiveDuration()
        {
            return this.m_activeDuration;
        }

        public int GetAlertRadius()
        {
            return this.m_alertRadius;
        }

        public int GetAbilityRadius()
        {
            return this.m_abilityRadius;
        }

        public int GetSleepOffsetX()
        {
            return this.m_sleepOffsetX;
        }

        public int GetSleepOffsetY()
        {
            return this.m_sleepOffsetY;
        }

        public int GetPatrolRadius()
        {
            return this.m_patrolRadius;
        }

        public int GetAbilityDelay()
        {
            return this.m_abilityDelay;
        }

        public string GetSmallPictureSWF()
        {
            return this.m_smallPictureSWF;
        }

        public string GetSmallPicture()
        {
            return this.m_smallPicture;
        }

        public string GetAbilityTID()
        {
            return this.m_abilityTID;
        }

        public string GetAbilityDescTID()
        {
            return this.m_abilityDescTID;
        }

        public string GetAbilityIcon()
        {
            return this.m_abilityIcon;
        }

        public string GetAbilityBigPictureExportName()
        {
            return this.m_abilityBigPictureExportName;
        }

        public LogicCharacterData GetAbilityAffectsCharacter()
        {
            return this.m_abilityAffectsCharacterData;
        }

        public LogicCharacterData GetAbilitySummonTroop()
        {
            return this.m_abilitySummonTroopData;
        }

        public LogicEffectData GetAbilityTriggerEffect()
        {
            return this.m_abilityTriggerEffectData;
        }

        public LogicEffectData GetSpecialAbilityEffect()
        {
            return this.m_specialAbilityEffectData;
        }

        public LogicEffectData GetCelebreateEffect()
        {
            return this.m_celebreateEffectData;
        }

        public LogicSpellData GetAbilitySpell(int upgLevel)
        {
            return this.m_abilitySpellData[upgLevel];
        }

        public int GetAbilitySpellLevel(int upgLevel)
        {
            return this.m_abilitySpellLevel[upgLevel];
        }

        /// <summary>Heroes of the Hero Hall depend on the hall this town hall allows, the others on the town hall itself.</summary>
        public override int GetMaxUpgradeLevelForTownHallLevel(int townHallLevel)
        {
            if (this.m_requiredHeroTavernLevel[this.GetUpgradeLevelCount() - 1] > 0)
            {
                return this.GetMaxUpgradeLevelForHeroTavernLevel(LogicDataTables.GetHeroTavernData().GetMaxUpgradeLevelForTownHallLevel(townHallLevel));
            }

            for (int i = this.GetUpgradeLevelCount() - 1; i >= 0; i--)
            {
                if (this.m_requiredTownHallLevel[i] <= townHallLevel)
                {
                    return i;
                }
            }

            return -1;
        }

        /// <summary>v17.360.13 LogicHeroData::getRecommendedLevel (0x100A428AC): half of what the town hall allows, down to a multiple of five.</summary>
        public int GetRecommendedLevel(int townHallLevel)
        {
            return 5 * ((this.GetMaxUpgradeLevelForTownHallLevel(townHallLevel) / 2 + 1) / 5) - 1;
        }

        public int GetMaxUpgradeLevelForHeroTavernLevel(int heroTavernLevel)
        {
            for (int i = this.GetUpgradeLevelCount() - 1; i >= 0; i--)
            {
                if (this.m_requiredHeroTavernLevel[i] <= heroTavernLevel)
                {
                    return i;
                }
            }

            return -1;
        }

        public int GetLevelGrantedByTavernLevel(int index)
        {
            return this.m_levelGrantedByTavernLevel[index];
        }

        public int GetRequiredHeroTavernLevel(int index)
        {
            return this.m_requiredHeroTavernLevel[index];
        }

        public int GetRequiredTownHallLevel(int index)
        {
            return this.m_requiredTownHallLevel[index];
        }

        public int GetAbilityShieldProjectileSpeed(int upgLevel)
        {
            return this.m_abilityShieldProjectileSpeed[upgLevel];
        }

        public int GetAbilityShieldProjectileDamageMod(int upgLevel)
        {
            return this.m_abilityShieldProjectileDamageMod[upgLevel];
        }

        public int GetAbilityTime(int index)
        {
            return this.m_abilityTime[index];
        }

        public int GetAbilityCooldown()
        {
            return this.m_abilityCooldown;
        }

        public int GetAbilitySpeedBoost(int index)
        {
            return this.m_abilitySpeedBoost[index];
        }

        public int GetAbilitySpeedBoost2(int index)
        {
            return this.m_abilitySpeedBoost2[index];
        }

        public int GetAbilityDamageBoostPercent(int index)
        {
            return this.m_abilityDamageBoostPercent[index];
        }

        public int GetAbilityDamageBoost(int index)
        {
            return this.m_abilityDamageBoost[index];
        }

        public int GetAbilitySummonTroopCount(int index)
        {
            return this.m_abilitySummonTroopCount[index];
        }

        public bool HasNoDefence()
        {
            return this.m_noDefence;
        }

        public bool HasOnceAbility()
        {
            return this.m_abilityOnce;
        }

        public int GetHeroHitpoints(int hp, int upgLevel)
        {
            int regenTime = this.m_regenerationTimeSecs[upgLevel];
            int hitpoints = this.m_hitpoints[upgLevel];

            if (regenTime == 1)
            {
                return hp > 0 ? 0 : hitpoints;
            }

            return hitpoints * (LogicMath.Max(regenTime - LogicMath.Max(0, hp), 0) / 60) / (regenTime / 60);
        }

        public bool HasEnoughHealthForDefence(int hp, int upgLevel)
        {
            return this.m_hitpoints[upgLevel] == hp;
        }

        public bool HasAbility(int upgLevel)
        {
            if (this.m_abilityTime[upgLevel] <= 0)
            {
                return this.m_abilitySpellData[upgLevel] != null;
            }

            return true;
        }

        public int GetFullRegenerationTimeSec(int upgLevel)
        {
            return this.m_regenerationTimeSecs[upgLevel];
        }

        public int GetSecondsToFullHealth(int hp, int upgLevel, bool noRegeneration)
        {
            if (noRegeneration)
            {
                return 0;
            }

            int maxHp = this.m_hitpoints[upgLevel];
            int regenTime = this.m_regenerationTimeSecs[upgLevel];
            int missingHp = maxHp - LogicMath.Clamp(hp, 0, maxHp);

            if (regenTime == 1 && missingHp > 0)
            {
                return 1;
            }

            return 60 * (missingHp * (regenTime / 60) / maxHp);
        }

        public int GetStrengthWeight2(int upgLevel)
        {
            return this.m_strengthWeight2[upgLevel];
        }

        public bool IsFlying(int mode)
        {
            if (mode == 1)
            {
                if (this.m_hasAltMode)
                {
                    return this.m_altModeFlying;
                }
            }

            return this.IsFlying();
        }

        public override int GetCombatItemType()
        {
            return LogicCombatItemData.COMBAT_ITEM_TYPE_HERO;
        }

        public LogicProjectileData GetAbilityProjectile(int upgLevel)
        {
            return this.m_abilityProjectileData[upgLevel];
        }

        public int GetAbilityDamage(int upgLevel)
        {
            return this.m_abilityDamage[upgLevel];
        }

        public int GetAbilityExtraPowerMaxLevel(int upgLevel)
        {
            return this.m_abilityExtraPowerMaxLevel[upgLevel];
        }

        public bool GetAbilityAffectsSummonedUnits()
        {
            return this.m_abilityAffectsSummonedUnits;
        }

        public bool GetUseAutoHeroAbility()
        {
            return this.m_useAutoHeroAbility;
        }

        public int GetAbilityProjectileBounces()
        {
            return this.m_abilityProjectileBounces;
        }

        public int GetAbilityProjectileRange()
        {
            return this.m_abilityProjectileRange;
        }

        public int GetAbilityProjectileCount()
        {
            return this.m_abilityProjectileCount;
        }

        public LogicEffectData GetControlledMoveEffect()
        {
            return this.m_controlledMoveEffectData;
        }

        public bool GetRefreshTargetAfterAbilityProjectile()
        {
            return this.m_abilityProjectileRange > 0;
        }
    }
}