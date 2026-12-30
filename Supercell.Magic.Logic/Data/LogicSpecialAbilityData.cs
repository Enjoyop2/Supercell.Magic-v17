using System;

using Supercell.Magic.Titan.CSV;
using Supercell.Magic.Titan.Debug;
using Supercell.Magic.Titan.Math;
using Supercell.Magic.Titan.Util;

namespace Supercell.Magic.Logic.Data
{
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
			m_combatData = new LogicArrayList<LogicSpecialAbilityCombatData>();
			m_extraAbilities = new LogicArrayList<LogicArrayList<LogicSpecialAbilityData>>();
			m_extraAbilityLevels = new LogicArrayList<LogicArrayList<int>>();
		}

		public override void CreateReferences()
		{
			base.CreateReferences();

			m_levelCount = m_row.GetBiggestArraySize();
			m_iconExportName = GetValue("IconExportName", 0);
			m_animation = new string[m_levelCount];
			m_swf = GetValue("SWF", 0);
			m_bigPictureSWF = GetValue("BigPictureSWF", 0);
			m_isCapitalAbility = GetBooleanValue("IsCapitalAbility", 0);
			m_hideOnActivationClipName = GetValue("HideOnActivationClipName", 0);
			m_hideOnDepletionClipName = GetValue("HideOnDepletionClipName", 0);
			m_bigPicture = new string[m_levelCount];

			m_infoScreenAttribute1 = new int[m_levelCount];
			m_infoScreenAttribute1Divider = new int[m_levelCount];
			m_preActivationDelayTime = new int[m_levelCount];
			m_preDeactivationDelayTime = new int[m_levelCount];
			m_maxActivations = new int[m_levelCount];
			m_spawnRemainingTroopsOnDeath = new bool[m_levelCount];
			m_simulatePlayerInputOnDeath = new bool[m_levelCount];
			m_activationCanOverrideActiveAbility = new bool[m_levelCount];
			m_deactivateWhenAnyCriteriaMet = new bool[m_levelCount];
			m_activeAfterTime = new int[m_levelCount];
			m_activeAfterTakingDamage = new int[m_levelCount];
			m_activeAfterPlayerInput = new bool[m_levelCount];
			m_activeAfterPlaceCommand = new bool[m_levelCount];
			m_activeOnExtraPowerLevel = new int[m_levelCount];
			m_activeAfterNumHits = new int[m_levelCount];
			m_activateAfterNumReceivedHits = new int[m_levelCount];
			m_activeOnDeath = new bool[m_levelCount];
			m_activeOnMasterDeath = new bool[m_levelCount];
			m_activeAfterFriendlyHousingSpaceDied = new int[m_levelCount];
			m_deactivateAfterTime = new int[m_levelCount];
			m_deactivateAfterNumberOfHits = new int[m_levelCount];
			m_deactivateAfterTakingDamage = new int[m_levelCount];
			m_deactivateAfterNumReceivedHits = new int[m_levelCount];
			m_deactivateAfterPlayerInput = new bool[m_levelCount];
			m_deactivateAfterMasterDies = new bool[m_levelCount];
			m_deactivateWhenAllSpawnsDone = new bool[m_levelCount];
			m_triggerCooldownOnDeactivation = new bool[m_levelCount];
			m_activateFromGameSystem = new bool[m_levelCount];
			m_activeOnBattleBegin = new bool[m_levelCount];
			m_deactivateFromGameSystem = new bool[m_levelCount];
			m_activeAfterTimeTargeting = new int[m_levelCount];
			m_deactivateAfterTimeTargeting = new int[m_levelCount];
			m_deactivateAfterTargetingTimeReset = new bool[m_levelCount];
			m_activationCooldown = new int[m_levelCount];
			m_growthScale = new int[m_levelCount];

			m_combatData.EnsureCapacity(m_levelCount);

			for (int i = 0; i < m_levelCount; i++)
			{
				LogicSpecialAbilityCombatData combatData = new LogicSpecialAbilityCombatData();

				combatData.Load(m_row, this, i);

				m_combatData.Add(combatData);
				// The animation table is not loaded by the server. Keep the per-level table name.
				m_animation[i] = GetClampedValue("Animation", i);
				m_bigPicture[i] = GetClampedValue("BigPicture", i);

				m_infoScreenAttribute1[i] = GetClampedIntegerValue("InfoScreenAttribute1", i);
				m_infoScreenAttribute1Divider[i] = LogicMath.Max(GetClampedIntegerValue("InfoScreenAttribute1Divider", i), 1);
				m_preActivationDelayTime[i] = GetClampedIntegerValue("PreActivationDelayTime", i);
				m_preDeactivationDelayTime[i] = GetClampedIntegerValue("PreDeactivationDelayTime", i);
				m_maxActivations[i] = GetClampedIntegerValue("MaxActivations", i);
				m_spawnRemainingTroopsOnDeath[i] = GetClampedBooleanValue("SpawnRemainingTroopsOnDeath", i);
				m_simulatePlayerInputOnDeath[i] = GetClampedBooleanValue("SimulatePlayerInputOnDeath", i);
				m_activationCanOverrideActiveAbility[i] = GetClampedBooleanValue("ActivationCanOverrideActiveAbility", i);
				m_deactivateWhenAnyCriteriaMet[i] = GetClampedBooleanValue("DeactivateWhenAnyCriteriaMet", i);
				m_activeAfterTime[i] = GetClampedIntegerValue("ActiveAfterTime", i);
				m_activeAfterTakingDamage[i] = 100 * GetClampedIntegerValue("ActiveAfterTakingDamage", i);
				m_activeAfterPlayerInput[i] = GetClampedBooleanValue("ActiveAfterPlayerInput", i);
				m_activeAfterPlaceCommand[i] = GetClampedBooleanValue("ActiveAfterPlaceCommand", i);
				m_activeOnExtraPowerLevel[i] = GetClampedIntegerValue("ActiveOnExtraPowerLevel", i);
				m_activeAfterNumHits[i] = GetClampedIntegerValue("ActiveAfterNumHits", i);
				m_activateAfterNumReceivedHits[i] = GetClampedIntegerValue("ActivateAfterNumReceivedHits", i);
				m_activeOnDeath[i] = GetClampedBooleanValue("ActiveOnDeath", i);
				m_activeOnMasterDeath[i] = GetClampedBooleanValue("ActiveOnMasterDeath", i);
				m_activeAfterFriendlyHousingSpaceDied[i] = GetClampedIntegerValue("ActiveAfterFriendlyHousingSpaceDied", i);
				m_deactivateAfterTime[i] = GetClampedIntegerValue("DeactivateAfterTime", i);
				m_deactivateAfterNumberOfHits[i] = GetClampedIntegerValue("DeactivateAfterNumberOfHits", i);
				m_deactivateAfterTakingDamage[i] = GetClampedIntegerValue("DeactivateAfterTakingDamage", i);
				m_deactivateAfterNumReceivedHits[i] = GetClampedIntegerValue("DeactivateAfterNumReceivedHits", i);
				m_deactivateAfterPlayerInput[i] = GetClampedBooleanValue("DeactivateAfterPlayerInput", i);
				m_deactivateAfterMasterDies[i] = GetClampedBooleanValue("DeactivateAfterMasterDies", i);
				m_deactivateWhenAllSpawnsDone[i] = GetClampedBooleanValue("DeactivateWhenAllSpawnsDone", i);
				m_triggerCooldownOnDeactivation[i] = GetClampedBooleanValue("TriggerCooldownOnDeactivation", i);
				m_activateFromGameSystem[i] = GetClampedBooleanValue("ActivateFromGameSystem", i);
				m_activeOnBattleBegin[i] = GetClampedBooleanValue("ActiveOnBattleBegin", i);
				m_deactivateFromGameSystem[i] = GetClampedBooleanValue("DeactivateFromGameSystem", i);
				m_activeAfterTimeTargeting[i] = GetClampedIntegerValue("ActiveAfterTimeTargeting", i);
				m_deactivateAfterTimeTargeting[i] = GetClampedIntegerValue("DeactivateAfterTimeTargeting", i);
				m_deactivateAfterTargetingTimeReset[i] = GetClampedBooleanValue("DeactivateAfterTargetingTimeReset", i);
				m_activationCooldown[i] = GetClampedIntegerValue("ActivationCooldown", i);
				m_growthScale[i] = GetClampedIntegerValue("GrowthScale", i);

				string extraAbilities = GetClampedValue("ExtraAbilities", i);
				string extraAbilityLevels = GetClampedValue("ExtraAbilityLevels", i);

				if (extraAbilities.Length == 0)
				{
					m_extraAbilities.Add(null);
					m_extraAbilityLevels.Add(null);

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

				m_extraAbilities.Add(abilities);
				m_extraAbilityLevels.Add(levels);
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
			return m_combatData[level];
		}

		public bool IsConsideredAttackingAbility(int level)
		{
			return m_combatData[level].IsConsideredAttackingAbility();
		}

		/// <summary>The abilities that the owner has as well while this one is active. Null when there are none.</summary>
		public LogicArrayList<LogicSpecialAbilityData> GetExtraAbilities(int level)
		{
			return LogicSpecialAbilityData.GetLastFoundAbilityArrayForIndex(level, m_extraAbilities);
		}

		public LogicArrayList<int> GetExtraAbilityLevels(int level)
		{
			return LogicSpecialAbilityData.GetLastFoundValueArrayForIndex(level, m_extraAbilityLevels);
		}

		public int GetLevelCount()
		{
			return m_levelCount;
		}

		public bool IsCapitalAbility()
		{
			return m_isCapitalAbility;
		}

		public string GetSWF()
		{
			return m_swf;
		}

		public string GetBigPictureSWF()
		{
			return m_bigPictureSWF;
		}

		public string GetBigPictureExportName(int level)
		{
			return m_bigPicture[level];
		}

		public string GetHideOnActivationClipName()
		{
			return m_hideOnActivationClipName;
		}

		public string GetHideOnDepletionClipName()
		{
			return m_hideOnDepletionClipName;
		}

		public int GetInfoScreenAttribute1(int level)
		{
			return m_infoScreenAttribute1[level];
		}

		public int GetInfoScreenAttribute1Divider(int level)
		{
			return m_infoScreenAttribute1Divider[level];
		}

		public int GetPreActivationDelayTime(int level)
		{
			return m_preActivationDelayTime[level];
		}

		public int GetPreDeactivationDelayTime(int level)
		{
			return m_preDeactivationDelayTime[level];
		}

		public int GetMaxActivations(int level)
		{
			return m_maxActivations[level];
		}

		public bool GetSpawnRemainingTroopsOnDeath(int level)
		{
			return m_spawnRemainingTroopsOnDeath[level];
		}

		public bool GetSimulatePlayerInputOnDeath(int level)
		{
			return m_simulatePlayerInputOnDeath[level];
		}

		public bool GetActivationCanOverrideActiveAbility(int level)
		{
			return m_activationCanOverrideActiveAbility[level];
		}

		public bool GetDeactivateWhenAnyCriteriaMet(int level)
		{
			return m_deactivateWhenAnyCriteriaMet[level];
		}

		public int GetActiveAfterTime(int level)
		{
			return m_activeAfterTime[level];
		}

		public int GetActiveAfterTakingDamage(int level)
		{
			return m_activeAfterTakingDamage[level];
		}

		public bool GetActiveAfterPlayerInput(int level)
		{
			return m_activeAfterPlayerInput[level];
		}

		public bool GetActiveAfterPlaceCommand(int level)
		{
			return m_activeAfterPlaceCommand[level];
		}

		public int GetActiveOnExtraPowerLevel(int level)
		{
			return m_activeOnExtraPowerLevel[level];
		}

		public int GetActiveAfterNumHits(int level)
		{
			return m_activeAfterNumHits[level];
		}

		public int GetActivateAfterNumReceivedHits(int level)
		{
			return m_activateAfterNumReceivedHits[level];
		}

		public bool GetActiveOnDeath(int level)
		{
			return m_activeOnDeath[level];
		}

		public bool GetActiveOnMasterDeath(int level)
		{
			return m_activeOnMasterDeath[level];
		}

		public int GetActiveAfterFriendlyHousingSpaceDied(int level)
		{
			return m_activeAfterFriendlyHousingSpaceDied[level];
		}

		public int GetDeactivateAfterTime(int level)
		{
			return m_deactivateAfterTime[level];
		}

		public int GetDeactivateAfterNumberOfHits(int level)
		{
			return m_deactivateAfterNumberOfHits[level];
		}

		public int GetDeactivateAfterTakingDamage(int level)
		{
			return m_deactivateAfterTakingDamage[level];
		}

		public int GetDeactivateAfterNumReceivedHits(int level)
		{
			return m_deactivateAfterNumReceivedHits[level];
		}

		public bool GetDeactivateAfterPlayerInput(int level)
		{
			return m_deactivateAfterPlayerInput[level];
		}

		public bool GetDeactivateAfterMasterDies(int level)
		{
			return m_deactivateAfterMasterDies[level];
		}

		public bool GetDeactivateWhenAllSpawnsDone(int level)
		{
			return m_deactivateWhenAllSpawnsDone[level];
		}

		public bool GetTriggerCooldownOnDeactivation(int level)
		{
			return m_triggerCooldownOnDeactivation[level];
		}

		public bool GetActivateFromGameSystem(int level)
		{
			return m_activateFromGameSystem[level];
		}

		public bool GetActiveOnBattleBegin(int level)
		{
			return m_activeOnBattleBegin[level];
		}

		public bool GetDeactivateFromGameSystem(int level)
		{
			return m_deactivateFromGameSystem[level];
		}

		public int GetActiveAfterTimeTargeting(int level)
		{
			return m_activeAfterTimeTargeting[level];
		}

		public int GetDeactivateAfterTimeTargeting(int level)
		{
			return m_deactivateAfterTimeTargeting[level];
		}

		public bool GetDeactivateAfterTargetingTimeReset(int level)
		{
			return m_deactivateAfterTargetingTimeReset[level];
		}

		public int GetActivationCooldown(int level)
		{
			return m_activationCooldown[level];
		}

		public int GetGrowthScale(int level)
		{
			return m_growthScale[level];
		}
	}
}