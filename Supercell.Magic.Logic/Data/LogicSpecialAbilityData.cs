namespace Supercell.Magic.Logic.Data
{
    using System;
    using Supercell.Magic.Titan.CSV;
    using Supercell.Magic.Titan.Debug;
    using Supercell.Magic.Titan.Math;
    using Supercell.Magic.Titan.Util;

    public class LogicSpecialAbilityData : LogicData
    {
        private readonly LogicArrayList<LogicSpecialAbilityCombatData> m_combatData;
        private readonly LogicArrayList<LogicArrayList<LogicSpecialAbilityData>> m_extraAbilities;
        private readonly LogicArrayList<LogicArrayList<int>> m_extraAbilityLevels;

        private int m_levelCount;
        private bool m_isCapitalAbility;
        private string m_swf;
        private string m_iconExportName;
        private string[] m_animation;
        private string m_bigPictureSWF;
        private string m_hideOnActivationClipName;
        private string m_hideOnDepletionClipName;
        private string[] m_bigPicture;

        private int[] m_infoScreenAttribute1;
        private int[] m_infoScreenAttribute1Divider;
        private int[] m_preActivationDelayTime;
        private int[] m_preDeactivationDelayTime;
        private int[] m_maxActivations;
        private bool[] m_spawnRemainingTroopsOnDeath;
        private bool[] m_simulatePlayerInputOnDeath;
        private bool[] m_activationCanOverrideActiveAbility;
        private bool[] m_deactivateWhenAnyCriteriaMet;
        private int[] m_activeAfterTime;
        private int[] m_activeAfterTakingDamage;
        private bool[] m_activeAfterPlayerInput;
        private bool[] m_activeAfterPlaceCommand;
        private int[] m_activeOnExtraPowerLevel;
        private int[] m_activeAfterNumHits;
        private int[] m_activateAfterNumReceivedHits;
        private bool[] m_activeOnDeath;
        private bool[] m_activeOnMasterDeath;
        private int[] m_activeAfterFriendlyHousingSpaceDied;
        private int[] m_deactivateAfterTime;
        private int[] m_deactivateAfterNumberOfHits;
        private int[] m_deactivateAfterTakingDamage;
        private int[] m_deactivateAfterNumReceivedHits;
        private bool[] m_deactivateAfterPlayerInput;
        private bool[] m_deactivateAfterMasterDies;
        private bool[] m_deactivateWhenAllSpawnsDone;
        private bool[] m_triggerCooldownOnDeactivation;
        private bool[] m_activateFromGameSystem;
        private bool[] m_activeOnBattleBegin;
        private bool[] m_deactivateFromGameSystem;
        private int[] m_activeAfterTimeTargeting;
        private int[] m_deactivateAfterTimeTargeting;
        private bool[] m_deactivateAfterTargetingTimeReset;
        private int[] m_activationCooldown;
        private int[] m_growthScale;

        public LogicSpecialAbilityData(CSVRow row, LogicDataTable table) : base(row, table)
        {
            this.m_combatData = new LogicArrayList<LogicSpecialAbilityCombatData>();
            this.m_extraAbilities = new LogicArrayList<LogicArrayList<LogicSpecialAbilityData>>();
            this.m_extraAbilityLevels = new LogicArrayList<LogicArrayList<int>>();
        }

        public override void CreateReferences()
        {
            base.CreateReferences();

            this.m_levelCount = this.m_row.GetBiggestArraySize();
            this.m_iconExportName = this.GetValue("IconExportName", 0);
            this.m_animation = new string[this.m_levelCount];
            this.m_swf = this.GetValue("SWF", 0);
            this.m_bigPictureSWF = this.GetValue("BigPictureSWF", 0);
            this.m_isCapitalAbility = this.GetBooleanValue("IsCapitalAbility", 0);
            this.m_hideOnActivationClipName = this.GetValue("HideOnActivationClipName", 0);
            this.m_hideOnDepletionClipName = this.GetValue("HideOnDepletionClipName", 0);
            this.m_bigPicture = new string[this.m_levelCount];

            this.m_infoScreenAttribute1 = new int[this.m_levelCount];
            this.m_infoScreenAttribute1Divider = new int[this.m_levelCount];
            this.m_preActivationDelayTime = new int[this.m_levelCount];
            this.m_preDeactivationDelayTime = new int[this.m_levelCount];
            this.m_maxActivations = new int[this.m_levelCount];
            this.m_spawnRemainingTroopsOnDeath = new bool[this.m_levelCount];
            this.m_simulatePlayerInputOnDeath = new bool[this.m_levelCount];
            this.m_activationCanOverrideActiveAbility = new bool[this.m_levelCount];
            this.m_deactivateWhenAnyCriteriaMet = new bool[this.m_levelCount];
            this.m_activeAfterTime = new int[this.m_levelCount];
            this.m_activeAfterTakingDamage = new int[this.m_levelCount];
            this.m_activeAfterPlayerInput = new bool[this.m_levelCount];
            this.m_activeAfterPlaceCommand = new bool[this.m_levelCount];
            this.m_activeOnExtraPowerLevel = new int[this.m_levelCount];
            this.m_activeAfterNumHits = new int[this.m_levelCount];
            this.m_activateAfterNumReceivedHits = new int[this.m_levelCount];
            this.m_activeOnDeath = new bool[this.m_levelCount];
            this.m_activeOnMasterDeath = new bool[this.m_levelCount];
            this.m_activeAfterFriendlyHousingSpaceDied = new int[this.m_levelCount];
            this.m_deactivateAfterTime = new int[this.m_levelCount];
            this.m_deactivateAfterNumberOfHits = new int[this.m_levelCount];
            this.m_deactivateAfterTakingDamage = new int[this.m_levelCount];
            this.m_deactivateAfterNumReceivedHits = new int[this.m_levelCount];
            this.m_deactivateAfterPlayerInput = new bool[this.m_levelCount];
            this.m_deactivateAfterMasterDies = new bool[this.m_levelCount];
            this.m_deactivateWhenAllSpawnsDone = new bool[this.m_levelCount];
            this.m_triggerCooldownOnDeactivation = new bool[this.m_levelCount];
            this.m_activateFromGameSystem = new bool[this.m_levelCount];
            this.m_activeOnBattleBegin = new bool[this.m_levelCount];
            this.m_deactivateFromGameSystem = new bool[this.m_levelCount];
            this.m_activeAfterTimeTargeting = new int[this.m_levelCount];
            this.m_deactivateAfterTimeTargeting = new int[this.m_levelCount];
            this.m_deactivateAfterTargetingTimeReset = new bool[this.m_levelCount];
            this.m_activationCooldown = new int[this.m_levelCount];
            this.m_growthScale = new int[this.m_levelCount];

            this.m_combatData.EnsureCapacity(this.m_levelCount);

            for (int i = 0; i < this.m_levelCount; i++)
            {
                LogicSpecialAbilityCombatData combatData = new LogicSpecialAbilityCombatData();

                combatData.Load(this.m_row, this, i);

                this.m_combatData.Add(combatData);
                this.m_animation[i] = this.GetClampedValue("Animation", i);
                this.m_bigPicture[i] = this.GetClampedValue("BigPicture", i);

                this.m_infoScreenAttribute1[i] = this.GetClampedIntegerValue("InfoScreenAttribute1", i);
                this.m_infoScreenAttribute1Divider[i] = LogicMath.Max(this.GetClampedIntegerValue("InfoScreenAttribute1Divider", i), 1);
                this.m_preActivationDelayTime[i] = this.GetClampedIntegerValue("PreActivationDelayTime", i);
                this.m_preDeactivationDelayTime[i] = this.GetClampedIntegerValue("PreDeactivationDelayTime", i);
                this.m_maxActivations[i] = this.GetClampedIntegerValue("MaxActivations", i);
                this.m_spawnRemainingTroopsOnDeath[i] = this.GetClampedBooleanValue("SpawnRemainingTroopsOnDeath", i);
                this.m_simulatePlayerInputOnDeath[i] = this.GetClampedBooleanValue("SimulatePlayerInputOnDeath", i);
                this.m_activationCanOverrideActiveAbility[i] = this.GetClampedBooleanValue("ActivationCanOverrideActiveAbility", i);
                this.m_deactivateWhenAnyCriteriaMet[i] = this.GetClampedBooleanValue("DeactivateWhenAnyCriteriaMet", i);
                this.m_activeAfterTime[i] = this.GetClampedIntegerValue("ActiveAfterTime", i);
                this.m_activeAfterTakingDamage[i] = 100 * this.GetClampedIntegerValue("ActiveAfterTakingDamage", i);
                this.m_activeAfterPlayerInput[i] = this.GetClampedBooleanValue("ActiveAfterPlayerInput", i);
                this.m_activeAfterPlaceCommand[i] = this.GetClampedBooleanValue("ActiveAfterPlaceCommand", i);
                this.m_activeOnExtraPowerLevel[i] = this.GetClampedIntegerValue("ActiveOnExtraPowerLevel", i);
                this.m_activeAfterNumHits[i] = this.GetClampedIntegerValue("ActiveAfterNumHits", i);
                this.m_activateAfterNumReceivedHits[i] = this.GetClampedIntegerValue("ActivateAfterNumReceivedHits", i);
                this.m_activeOnDeath[i] = this.GetClampedBooleanValue("ActiveOnDeath", i);
                this.m_activeOnMasterDeath[i] = this.GetClampedBooleanValue("ActiveOnMasterDeath", i);
                this.m_activeAfterFriendlyHousingSpaceDied[i] = this.GetClampedIntegerValue("ActiveAfterFriendlyHousingSpaceDied", i);
                this.m_deactivateAfterTime[i] = this.GetClampedIntegerValue("DeactivateAfterTime", i);
                this.m_deactivateAfterNumberOfHits[i] = this.GetClampedIntegerValue("DeactivateAfterNumberOfHits", i);
                this.m_deactivateAfterTakingDamage[i] = this.GetClampedIntegerValue("DeactivateAfterTakingDamage", i);
                this.m_deactivateAfterNumReceivedHits[i] = this.GetClampedIntegerValue("DeactivateAfterNumReceivedHits", i);
                this.m_deactivateAfterPlayerInput[i] = this.GetClampedBooleanValue("DeactivateAfterPlayerInput", i);
                this.m_deactivateAfterMasterDies[i] = this.GetClampedBooleanValue("DeactivateAfterMasterDies", i);
                this.m_deactivateWhenAllSpawnsDone[i] = this.GetClampedBooleanValue("DeactivateWhenAllSpawnsDone", i);
                this.m_triggerCooldownOnDeactivation[i] = this.GetClampedBooleanValue("TriggerCooldownOnDeactivation", i);
                this.m_activateFromGameSystem[i] = this.GetClampedBooleanValue("ActivateFromGameSystem", i);
                this.m_activeOnBattleBegin[i] = this.GetClampedBooleanValue("ActiveOnBattleBegin", i);
                this.m_deactivateFromGameSystem[i] = this.GetClampedBooleanValue("DeactivateFromGameSystem", i);
                this.m_activeAfterTimeTargeting[i] = this.GetClampedIntegerValue("ActiveAfterTimeTargeting", i);
                this.m_deactivateAfterTimeTargeting[i] = this.GetClampedIntegerValue("DeactivateAfterTimeTargeting", i);
                this.m_deactivateAfterTargetingTimeReset[i] = this.GetClampedBooleanValue("DeactivateAfterTargetingTimeReset", i);
                this.m_activationCooldown[i] = this.GetClampedIntegerValue("ActivationCooldown", i);
                this.m_growthScale[i] = this.GetClampedIntegerValue("GrowthScale", i);

                string extraAbilities = this.GetClampedValue("ExtraAbilities", i);
                string extraAbilityLevels = this.GetClampedValue("ExtraAbilityLevels", i);

                if (extraAbilities.Length == 0)
                {
                    this.m_extraAbilities.Add(null);
                    this.m_extraAbilityLevels.Add(null);

                    continue;
                }

                string[] abilityNames = extraAbilities.Split(';', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
                string[] abilityLevels = extraAbilityLevels.Split(';', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

                if (abilityNames.Length != abilityLevels.Length)
                {
                    Debugger.Error("LogicSpecialAbilityData::createReferencesCustom - Ability count doesn't match level count");
                }

                LogicArrayList<LogicSpecialAbilityData> abilities = new LogicArrayList<LogicSpecialAbilityData>(abilityNames.Length);
                LogicArrayList<int> levels = new LogicArrayList<int>(abilityLevels.Length);

                for (int j = 0; j < abilityNames.Length; j++)
                {
                    abilities.Add(LogicDataTables.GetSpecialAbilityByName(abilityNames[j], this));
                }

                for (int j = 0; j < abilityLevels.Length; j++)
                {
                    levels.Add(int.Parse(abilityLevels[j]) - 1);
                }

                this.m_extraAbilities.Add(abilities);
                this.m_extraAbilityLevels.Add(levels);
            }
        }

        private static LogicArrayList<LogicSpecialAbilityData> GetLastFoundAbilityArrayForIndex(int index, LogicArrayList<LogicArrayList<LogicSpecialAbilityData>> arrays)
        {
            return arrays.Size() != 0 ? arrays[LogicMath.Min(index, arrays.Size() - 1)] : null;
        }

        private static LogicArrayList<int> GetLastFoundValueArrayForIndex(int index, LogicArrayList<LogicArrayList<int>> arrays)
        {
            return arrays.Size() != 0 ? arrays[LogicMath.Min(index, arrays.Size() - 1)] : null;
        }

        public LogicSpecialAbilityCombatData GetCombatData(int level)
        {
            return this.m_combatData[level];
        }

        public bool IsConsideredAttackingAbility(int level)
        {
            return this.m_combatData[level].IsConsideredAttackingAbility();
        }

        public LogicArrayList<LogicSpecialAbilityData> GetExtraAbilities(int level)
        {
            return LogicSpecialAbilityData.GetLastFoundAbilityArrayForIndex(level, this.m_extraAbilities);
        }

        public LogicArrayList<int> GetExtraAbilityLevels(int level)
        {
            return LogicSpecialAbilityData.GetLastFoundValueArrayForIndex(level, this.m_extraAbilityLevels);
        }

        public int GetLevelCount()
        {
            return this.m_levelCount;
        }

        public override bool IsCapitalObject()
        {
            return this.m_isCapitalAbility;
        }

        public bool IsCapitalAbility()
        {
            return this.m_isCapitalAbility;
        }

        public string GetSWF()
        {
            return this.m_swf;
        }

        public string GetBigPictureSWF()
        {
            return this.m_bigPictureSWF;
        }

        public string GetBigPictureExportName(int level)
        {
            return this.m_bigPicture[level];
        }

        public string GetHideOnActivationClipName()
        {
            return this.m_hideOnActivationClipName;
        }

        public string GetHideOnDepletionClipName()
        {
            return this.m_hideOnDepletionClipName;
        }

        public int GetInfoScreenAttribute1(int level)
        {
            return this.m_infoScreenAttribute1[level];
        }

        public int GetInfoScreenAttribute1Divider(int level)
        {
            return this.m_infoScreenAttribute1Divider[level];
        }

        public int GetPreActivationDelayTime(int level)
        {
            return this.m_preActivationDelayTime[level];
        }

        public int GetPreDeactivationDelayTime(int level)
        {
            return this.m_preDeactivationDelayTime[level];
        }

        public int GetMaxActivations(int level)
        {
            return this.m_maxActivations[level];
        }

        public bool GetSpawnRemainingTroopsOnDeath(int level)
        {
            return this.m_spawnRemainingTroopsOnDeath[level];
        }

        public bool GetSimulatePlayerInputOnDeath(int level)
        {
            return this.m_simulatePlayerInputOnDeath[level];
        }

        public bool GetActivationCanOverrideActiveAbility(int level)
        {
            return this.m_activationCanOverrideActiveAbility[level];
        }

        public bool GetDeactivateWhenAnyCriteriaMet(int level)
        {
            return this.m_deactivateWhenAnyCriteriaMet[level];
        }

        public int GetActiveAfterTime(int level)
        {
            return this.m_activeAfterTime[level];
        }

        public int GetActiveAfterTakingDamage(int level)
        {
            return this.m_activeAfterTakingDamage[level];
        }

        public bool GetActiveAfterPlayerInput(int level)
        {
            return this.m_activeAfterPlayerInput[level];
        }

        public bool GetActiveAfterPlaceCommand(int level)
        {
            return this.m_activeAfterPlaceCommand[level];
        }

        public int GetActiveOnExtraPowerLevel(int level)
        {
            return this.m_activeOnExtraPowerLevel[level];
        }

        public int GetActiveAfterNumHits(int level)
        {
            return this.m_activeAfterNumHits[level];
        }

        public int GetActivateAfterNumReceivedHits(int level)
        {
            return this.m_activateAfterNumReceivedHits[level];
        }

        public bool GetActiveOnDeath(int level)
        {
            return this.m_activeOnDeath[level];
        }

        public bool GetActiveOnMasterDeath(int level)
        {
            return this.m_activeOnMasterDeath[level];
        }

        public int GetActiveAfterFriendlyHousingSpaceDied(int level)
        {
            return this.m_activeAfterFriendlyHousingSpaceDied[level];
        }

        public int GetDeactivateAfterTime(int level)
        {
            return this.m_deactivateAfterTime[level];
        }

        public int GetDeactivateAfterNumberOfHits(int level)
        {
            return this.m_deactivateAfterNumberOfHits[level];
        }

        public int GetDeactivateAfterTakingDamage(int level)
        {
            return this.m_deactivateAfterTakingDamage[level];
        }

        public int GetDeactivateAfterNumReceivedHits(int level)
        {
            return this.m_deactivateAfterNumReceivedHits[level];
        }

        public bool GetDeactivateAfterPlayerInput(int level)
        {
            return this.m_deactivateAfterPlayerInput[level];
        }

        public bool GetDeactivateAfterMasterDies(int level)
        {
            return this.m_deactivateAfterMasterDies[level];
        }

        public bool GetDeactivateWhenAllSpawnsDone(int level)
        {
            return this.m_deactivateWhenAllSpawnsDone[level];
        }

        public bool GetTriggerCooldownOnDeactivation(int level)
        {
            return this.m_triggerCooldownOnDeactivation[level];
        }

        public bool GetActivateFromGameSystem(int level)
        {
            return this.m_activateFromGameSystem[level];
        }

        public bool GetActiveOnBattleBegin(int level)
        {
            return this.m_activeOnBattleBegin[level];
        }

        public bool GetDeactivateFromGameSystem(int level)
        {
            return this.m_deactivateFromGameSystem[level];
        }

        public int GetActiveAfterTimeTargeting(int level)
        {
            return this.m_activeAfterTimeTargeting[level];
        }

        public int GetDeactivateAfterTimeTargeting(int level)
        {
            return this.m_deactivateAfterTimeTargeting[level];
        }

        public bool GetDeactivateAfterTargetingTimeReset(int level)
        {
            return this.m_deactivateAfterTargetingTimeReset[level];
        }

        public int GetActivationCooldown(int level)
        {
            return this.m_activationCooldown[level];
        }

        public int GetGrowthScale(int level)
        {
            return this.m_growthScale[level];
        }

        public int GetPriority() => GetIntegerValue("Priority", 0);
        public int GetInfoScreenAttribute2(int index) => GetClampedIntegerValue("InfoScreenAttribute2", index);
        public int GetInfoScreenAttribute2Divider(int index) => GetClampedIntegerValue("InfoScreenAttribute2Divider", index);
        public int GetInfoScreenAttribute3(int index) => GetClampedIntegerValue("InfoScreenAttribute3", index);
        public int GetInfoScreenAttribute3Divider(int index) => GetClampedIntegerValue("InfoScreenAttribute3Divider", index);
        public int GetAnimationActivationLength(int index) => GetClampedIntegerValue("AnimationActivationLength", index);
        public bool IsPlaceholder() => GetBooleanValue("IsPlaceholder", 0);
        public bool GetCreateAoEFromRange(int index) => GetClampedBooleanValue("CreateAoEFromRange", index);
        public int GetDieDamageRadius(int index) => (GetClampedIntegerValue("DieDamageRadius", index) << 9) / 100;
        public string GetDieDamageEffect(int index) => GetClampedValue("DieDamageEffect", index);
        public int GetDieDamageDelay(int index) => GetClampedIntegerValue("DieDamageDelay", index);
        public bool GetTriggersTraps(int index) => GetClampedBooleanValue("TriggersTraps", index);
        public int GetStunTargetOnActivateTime(int index) => GetClampedIntegerValue("StunTargetOnActivateTime", index);
        public string GetPoisonOnHitSpell(int index) => GetClampedValue("PoisonOnHitSpell", index);
        public int GetPoisonOnHitSpellLevel(int index) => GetClampedIntegerValue("PoisonOnHitSpellLevel", index) - 1;
        public int GetPoisonOnHitDuration(int index) => GetClampedIntegerValue("PoisonOnHitDuration", index);
        public string GetRageOnHitSpell(int index) => GetClampedValue("RageOnHitSpell", index);
        public int GetRageOnHitSpellLevel(int index) => GetClampedIntegerValue("RageOnHitSpellLevel", index) - 1;
        public string GetReflectBehavior(int index) => GetClampedValue("ReflectBehavior", index);
        public int GetReflectedDamage(int index) => 100 * GetClampedIntegerValue("ReflectedDamage", index);
        public int GetReflectedRange(int index) => (GetClampedIntegerValue("ReflectedRange", index) << 9) / 100;
        public int GetReflectCooldownMS(int index) => GetClampedIntegerValue("ReflectCooldownMS", index);
        public int GetHealOnReflect(int index) => 100 * GetClampedIntegerValue("HealOnReflect", index);
        public string GetReflectProjectile(int index) => GetClampedValue("ReflectProjectile", index);
        public bool GetSpellsBoostedByParent(int index) => !HasColumn("SpellsBoostedByParent") || GetClampedBooleanValue("SpellsBoostedByParent", index);
        public string GetCastSpell(int index) => GetClampedValue("CastSpell", index);
        public int GetCastSpellLevel(int index) => LogicMath.Max(0, GetClampedIntegerValue("CastSpellLevel", index) - 1);
        public string GetCastSpellTarget(int index) => GetClampedValue("CastSpellTarget", index);
        public int GetBoostAttackSpeedPercentage(int index) => GetClampedIntegerValue("BoostAttackSpeedPercentage", index);
        public bool GetCanTargetInvisibleEnemies(int index) => GetClampedBooleanValue("CanTargetInvisibleEnemies", index);
        public int GetMovementOverrideDistance(int index) => GetClampedIntegerValue("MovementOverrideDistance", index);
        public string GetMovementOverrideTarget(int index) => GetClampedValue("MovementOverrideTarget", index);
        public int GetProjectileOnActivationCircleOutDistance(int index) => (GetClampedIntegerValue("ProjectileOnActivationCircleOutDistance", index) << 9) / 100;
        public int GetProjectileOnActivationCount(int index) => LogicMath.Max(GetClampedIntegerValue("ProjectileOnActivationCount", index), 1);
        public bool GetProjectileOnActivationDifferentTargets(int index) => GetClampedBooleanValue("ProjectileOnActivationDifferentTargets", index);

        public int GetSpawnDist(int index)
        {
            int distance = (GetClampedIntegerValue("SpawnDist", index) << 9) / 100;
            return distance == 0 ? -1 : distance;
        }

        public bool GetActAsPenetratingProjectile(int index) => GetClampedBooleanValue("ActAsPenetratingProjectile", index);
        public int GetActAsPenetratingDamage(int index) => 100 * GetClampedIntegerValue("ActAsPenetratingDamage", index);
        public int GetActAsPenetratingRadius(int index) => (GetClampedIntegerValue("ActAsPenetratingRadius", index) << 9) / 100;
        public bool GetActAsPenetratingGroundTargets(int index) => GetClampedBooleanValue("ActAsPenetratingGroundTargets", index);
        public bool GetActAsPenetratingAirTargets(int index) => GetClampedBooleanValue("ActAsPenetratingAirTargets", index);
        public string GetActAsPenetratingHitEffect(int index) => GetClampedValue("ActAsPenetratingHitEffect", index);
        public bool GetNotPausedWhileRecalled(int index) => GetClampedBooleanValue("NotPausedWhileRecalled", index);
        public bool GetAffectOtherTeam(int index) => GetClampedBooleanValue("AffectOtherTeam", index);
        public bool GetDontActivateWhenDead(int index) => GetClampedBooleanValue("DontActivateWhenDead", index);
        public bool GetActiveOnBecomingTargetable(int index) => GetClampedBooleanValue("ActiveOnBecomingTargetable", index);
        public bool GetActiveWhileAlive(int index) => GetClampedBooleanValue("ActiveWhileAlive", index);
        public int GetActiveAfterNumBuildingsDestroyed(int index) => GetClampedIntegerValue("ActiveAfterNumBuildingsDestroyed", index);
        public bool GetActivateAfterHomeBuildingDies(int index) => GetClampedBooleanValue("ActivateAfterHomeBuildingDies", index);
        public bool GetDeactivateOnDeath(int index) => GetClampedBooleanValue("DeactivateOnDeath", index);
        public int GetDeactivateAfterNumBuildingsDestroyed(int index) => GetClampedIntegerValue("DeactivateAfterNumBuildingsDestroyed", index);
        public bool GetDeactivateAfterHomeBuildingDies(int index) => GetClampedBooleanValue("DeactivateAfterHomeBuildingDies", index);
        public int GetDeactivateAfterHousingSpaceDeployed(int index) => GetClampedIntegerValue("DeactivateAfterHousingSpaceDeployed", index);
        public bool GetImmuneToFriendlySpells(int index) => GetClampedBooleanValue("ImmuneToFriendlySpells", index);
        public string GetOverrideSWF(int index) => GetClampedValue("OverrideSWF", index);
        public bool GetActiveOnAttackBegin(int index) => GetClampedBooleanValue("ActiveOnAttackBegin", index);
        public int GetActiveAfterBattleBegin(int index) => GetClampedIntegerValue("ActiveAfterBattleBegin", index);
        public bool GetDeactivateFromBecomingTargetable(int index) => GetClampedBooleanValue("DeactivateFromBecomingTargetable", index);
        public bool GetActiveOnUnderground(int index) => GetClampedBooleanValue("ActiveOnUnderground", index);
        public bool GetHideDefender(int index) => GetClampedBooleanValue("HideDefender", index);
        public string GetOverrideConstructionExportName(int index) => GetClampedValue("OverrideConstructionExportName", index);
        public string GetOverrideUpgradeExportName(int index) => GetClampedValue("OverrideUpgradeExportName", index);
        public string GetOverrideLockedExportName(int index) => GetClampedValue("OverrideLockedExportName", index);
        public string GetOverrideDamagedExportName(int index) => GetClampedValue("OverrideDamagedExportName", index);
        public bool GetHideBuildingAnimation(int index) => GetClampedBooleanValue("HideBuildingAnimation", index);
        public bool GetOverrideUseBattleIdleAnimation(int index) => GetClampedBooleanValue("OverrideUseBattleIdleAnimation", index);
        public string GetOverrideAOEIndicator(int index) => GetClampedValue("OverrideAOEIndicator", index);
        public int GetTargetKilledCooldownTimer(int index) => GetClampedIntegerValue("TargetKilledCooldownTimer", index);
        public int GetDamagePermilHp(int index) => GetClampedIntegerValue("DamagePermilHp", index);
        public string GetProjectileVariantByTargetMaxHP(int index) => GetClampedValue("ProjectileVariantByTargetMaxHP", index);
        public int GetSelfDamagePerHitMid(int index) => GetClampedIntegerValue("SelfDamagePerHitMid", index);
        public int GetSelfDamagePerHitMin(int index) => GetClampedIntegerValue("SelfDamagePerHitMin", index);
        public bool GetChainAttackKeepOriginalDamageForInitialHit(int index) => GetClampedBooleanValue("ChainAttackKeepOriginalDamageForInitialHit", index);
        public bool GetChainAttackAllowMultipleChains(int index) => GetClampedBooleanValue("ChainAttackAllowMultipleChains", index);
        public bool GetMultiHitsTarget(int index) => GetClampedBooleanValue("MultiHitsTarget", index);
        public string GetOverrideDefenderCharacter(int index) => GetClampedValue("OverrideDefenderCharacter", index);
        public int GetOverrideDefenderCount(int index) => GetClampedIntegerValue("OverrideDefenderCount", index);
        public int GetOverrideDefenderZ(int index) => (GetClampedIntegerValue("OverrideDefenderZ", index) << 9) / 100;
        public int GetLoseHpPerTick(int index) => GetClampedIntegerValue("LoseHpPerTick", index);
        public int GetLoseHpInterval(int index) => GetClampedIntegerValue("LoseHpInterval", index);
        public bool GetPreferHeroes(int index) => GetClampedBooleanValue("PreferHeroes", index);
        public int GetHeroDamageMultiplier(int index) => GetClampedIntegerValue("HeroDamageMultiplier", index);
        public bool GetAnimateTurret(int index) => GetClampedBooleanValue("AnimateTurret", index);
        public string GetHitSpellOverride(int index) => GetClampedValue("HitSpellOverride", index);
        public int GetHitSpellLevelOverride(int index) => GetClampedIntegerValue("HitSpellLevelOverride", index) - 1;
        public int GetProximityRadius(int index) => (GetClampedIntegerValue("ProximityRadius", index) << 9) / 100;
        public int GetMaxProximityRadius(int index, bool active)
        {
            int radius = this.GetProximityRadius(index);
            int deactivateRadius = this.GetProximityDeactivateRadius(index);

            if (active)
            {
                return deactivateRadius > 0 ? deactivateRadius : radius;
            }

            return radius > 0 ? radius : deactivateRadius;
        }

        public int GetProximityDeactivateRadius(int index) => (GetClampedIntegerValue("ProximityDeactivateRadius", index) << 9) / 100;
        public string GetProximityTeam(int index) => GetClampedValue("ProximityTeam", index);
        public string GetProximityAltitude(int index) => GetClampedValue("ProximityAltitude", index);
        public bool GetProximityActivateOnAbsence(int index) => GetClampedBooleanValue("ProximityActivateOnAbsence", index);
        public bool GetProximityDetectsUntargetable(int index) => GetClampedBooleanValue("ProximityDetectsUntargetable", index);
        public bool GetProximityDetectsInvisible(int index) => GetClampedBooleanValue("ProximityDetectsInvisible", index);
        public bool GetProximityDetectsDashing(int index) => GetClampedBooleanValue("ProximityDetectsDashing", index);
        public bool GetProximityRequiresCanOpenCC(int index) => GetClampedBooleanValue("ProximityRequiresCanOpenCC", index);
        public bool GetProximityIgnoreSquadMembers(int index) => GetClampedBooleanValue("ProximityIgnoreSquadMembers", index);
        public int GetSquadSplashDamageCap(int index) => GetClampedIntegerValue("SquadSplashDamageCap", index);
        public bool GetSquadSharedTargeting(int index) => GetClampedBooleanValue("SquadSharedTargeting", index);
        public int GetAbsorbBurstRadiusMin(int index) => (GetClampedIntegerValue("AbsorbBurstRadiusMin", index) << 9) / 100;
        public string GetAbsorbChargeEffect(int index) => GetClampedValue("AbsorbChargeEffect", index);
        public int GetAbsorbChargeMax(int index) => 100 * GetClampedIntegerValue("AbsorbChargeMax", index);
        public string GetAbsorbHitEffect(int index) => GetClampedValue("AbsorbHitEffect", index);
        public bool GetActivateAfterTownHallDies(int index) => GetClampedBooleanValue("ActivateAfterTownHallDies", index);
        public bool GetAmmoClipShowsAmmo(int index) => GetClampedBooleanValue("AmmoClipShowsAmmo", index);
        public int GetAmmoCount(int index) => GetClampedIntegerValue("AmmoCount", index);
        public int GetAnimationActionFrame(int index) => GetClampedIntegerValue("AnimationActionFrame", index);
        public int GetBarrierRadius(int index) => (GetClampedIntegerValue("BarrierRadius", index) << 9) / 100;
        public bool GetBlockActivationWhileActive(int index) => GetClampedBooleanValue("BlockActivationWhileActive", index);
        public bool GetCastSpellOnDeactivation(int index) => GetClampedBooleanValue("CastSpellOnDeactivation", index);
        public string GetCombatActiveLoopEffect(int index) => GetClampedValue("CombatActiveLoopEffect", index);
        public bool GetForceRetargetOnActivation(int index) => GetClampedBooleanValue("ForceRetargetOnActivation", index);
        public string GetProjectileVariantByTargetType(int index) => GetClampedValue("ProjectileVariantByTargetType", index);
        public string GetProjectileVisOverride(int index) => GetClampedValue("ProjectileVisOverride", index);
        public int GetRecallHealPercent(int index) => GetClampedIntegerValue("RecallHealPercent", index);
        public int GetRecallHousing(int index) => GetClampedIntegerValue("RecallHousing", index);
        public string GetRecallRadiusRingEffect(int index) => GetClampedValue("RecallRadiusRingEffect", index);
        public string GetRecallRedeployEffect(int index) => GetClampedValue("RecallRedeployEffect", index);
        public int GetRecallSpeedBoost(int index) => GetClampedIntegerValue("RecallSpeedBoost", index);
        public int GetRecallSpeedBoostTimeMS(int index) => GetClampedIntegerValue("RecallSpeedBoostTimeMS", index);
        public int GetRecallTroopsRadius(int index) => (GetClampedIntegerValue("RecallTroopsRadius", index) << 9) / 100;
        public bool GetSkipSpawnedDeployEffects(int index) => GetClampedBooleanValue("SkipSpawnedDeployEffects", index);
        public bool GetUseRemainingAmmoOnDeath(int index) => GetClampedBooleanValue("UseRemainingAmmoOnDeath", index);
    }
}
