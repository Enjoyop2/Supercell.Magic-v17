namespace Supercell.Magic.Logic.Data
{
    using System;
    using Supercell.Magic.Titan.CSV;
    using Supercell.Magic.Titan.Debug;
    using Supercell.Magic.Titan.Math;
    using Supercell.Magic.Titan.Util;

    /// <summary>An ability (special_abilities): when it starts and ends, and per level what it changes meanwhile.</summary>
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
                // The animation table is not loaded by the server. Keep the per-level table name.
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

        /// <summary>The abilities that the owner has as well while this one is active. Null when there are none.</summary>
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
    }
}
