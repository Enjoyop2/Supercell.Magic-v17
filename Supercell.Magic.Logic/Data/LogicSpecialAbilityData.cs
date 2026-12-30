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

		private int i_levelCount;
		private bool b_isCapitalAbility;
		private string s_swf;
		private string s_iconExportName;
		private string[] as_animation;
		private string s_bigPictureSWF;
		private string s_hideOnActivationClipName;
		private string s_hideOnDepletionClipName;
		private string[] as_bigPicture;

		private int[] ai_infoScreenAttribute1;
		private int[] ai_infoScreenAttribute1Divider;
		private int[] ai_preActivationDelayTime;
		private int[] ai_preDeactivationDelayTime;
		private int[] ai_maxActivations;
		private bool[] ab_spawnRemainingTroopsOnDeath;
		private bool[] ab_simulatePlayerInputOnDeath;
		private bool[] ab_activationCanOverrideActiveAbility;
		private bool[] ab_deactivateWhenAnyCriteriaMet;
		private int[] ai_activeAfterTime;
		private int[] ai_activeAfterTakingDamage;
		private bool[] ab_activeAfterPlayerInput;
		private bool[] ab_activeAfterPlaceCommand;
		private int[] ai_activeOnExtraPowerLevel;
		private int[] ai_activeAfterNumHits;
		private int[] ai_activateAfterNumReceivedHits;
		private bool[] ab_activeOnDeath;
		private bool[] ab_activeOnMasterDeath;
		private int[] ai_activeAfterFriendlyHousingSpaceDied;
		private int[] ai_deactivateAfterTime;
		private int[] ai_deactivateAfterNumberOfHits;
		private int[] ai_deactivateAfterTakingDamage;
		private int[] ai_deactivateAfterNumReceivedHits;
		private bool[] ab_deactivateAfterPlayerInput;
		private bool[] ab_deactivateAfterMasterDies;
		private bool[] ab_deactivateWhenAllSpawnsDone;
		private bool[] ab_triggerCooldownOnDeactivation;
		private bool[] ab_activateFromGameSystem;
		private bool[] ab_activeOnBattleBegin;
		private bool[] ab_deactivateFromGameSystem;
		private int[] ai_activeAfterTimeTargeting;
		private int[] ai_deactivateAfterTimeTargeting;
		private bool[] ab_deactivateAfterTargetingTimeReset;
		private int[] ai_activationCooldown;
		private int[] ai_growthScale;

		public LogicSpecialAbilityData(CSVRow row, LogicDataTable table) : base(row, table)
		{
			m_combatData = new LogicArrayList<LogicSpecialAbilityCombatData>();
			m_extraAbilities = new LogicArrayList<LogicArrayList<LogicSpecialAbilityData>>();
			m_extraAbilityLevels = new LogicArrayList<LogicArrayList<int>>();
		}

		public override void CreateReferences()
		{
			base.CreateReferences();

			i_levelCount = m_row.GetBiggestArraySize();
			s_iconExportName = GetValue("IconExportName", 0);
			as_animation = new string[i_levelCount];
			s_swf = GetValue("SWF", 0);
			s_bigPictureSWF = GetValue("BigPictureSWF", 0);
			b_isCapitalAbility = GetBooleanValue("IsCapitalAbility", 0);
			s_hideOnActivationClipName = GetValue("HideOnActivationClipName", 0);
			s_hideOnDepletionClipName = GetValue("HideOnDepletionClipName", 0);
			as_bigPicture = new string[i_levelCount];

			ai_infoScreenAttribute1 = new int[i_levelCount];
			ai_infoScreenAttribute1Divider = new int[i_levelCount];
			ai_preActivationDelayTime = new int[i_levelCount];
			ai_preDeactivationDelayTime = new int[i_levelCount];
			ai_maxActivations = new int[i_levelCount];
			ab_spawnRemainingTroopsOnDeath = new bool[i_levelCount];
			ab_simulatePlayerInputOnDeath = new bool[i_levelCount];
			ab_activationCanOverrideActiveAbility = new bool[i_levelCount];
			ab_deactivateWhenAnyCriteriaMet = new bool[i_levelCount];
			ai_activeAfterTime = new int[i_levelCount];
			ai_activeAfterTakingDamage = new int[i_levelCount];
			ab_activeAfterPlayerInput = new bool[i_levelCount];
			ab_activeAfterPlaceCommand = new bool[i_levelCount];
			ai_activeOnExtraPowerLevel = new int[i_levelCount];
			ai_activeAfterNumHits = new int[i_levelCount];
			ai_activateAfterNumReceivedHits = new int[i_levelCount];
			ab_activeOnDeath = new bool[i_levelCount];
			ab_activeOnMasterDeath = new bool[i_levelCount];
			ai_activeAfterFriendlyHousingSpaceDied = new int[i_levelCount];
			ai_deactivateAfterTime = new int[i_levelCount];
			ai_deactivateAfterNumberOfHits = new int[i_levelCount];
			ai_deactivateAfterTakingDamage = new int[i_levelCount];
			ai_deactivateAfterNumReceivedHits = new int[i_levelCount];
			ab_deactivateAfterPlayerInput = new bool[i_levelCount];
			ab_deactivateAfterMasterDies = new bool[i_levelCount];
			ab_deactivateWhenAllSpawnsDone = new bool[i_levelCount];
			ab_triggerCooldownOnDeactivation = new bool[i_levelCount];
			ab_activateFromGameSystem = new bool[i_levelCount];
			ab_activeOnBattleBegin = new bool[i_levelCount];
			ab_deactivateFromGameSystem = new bool[i_levelCount];
			ai_activeAfterTimeTargeting = new int[i_levelCount];
			ai_deactivateAfterTimeTargeting = new int[i_levelCount];
			ab_deactivateAfterTargetingTimeReset = new bool[i_levelCount];
			ai_activationCooldown = new int[i_levelCount];
			ai_growthScale = new int[i_levelCount];

			m_combatData.EnsureCapacity(i_levelCount);

			for (int i = 0; i < i_levelCount; i++)
			{
				LogicSpecialAbilityCombatData combatData = new LogicSpecialAbilityCombatData();

				combatData.Load(m_row, this, i);

				m_combatData.Add(combatData);
				// The animation table is not loaded by the server. Keep the per-level table name.
				as_animation[i] = GetClampedValue("Animation", i);
				as_bigPicture[i] = GetClampedValue("BigPicture", i);

				ai_infoScreenAttribute1[i] = GetClampedIntegerValue("InfoScreenAttribute1", i);
				ai_infoScreenAttribute1Divider[i] = LogicMath.Max(GetClampedIntegerValue("InfoScreenAttribute1Divider", i), 1);
				ai_preActivationDelayTime[i] = GetClampedIntegerValue("PreActivationDelayTime", i);
				ai_preDeactivationDelayTime[i] = GetClampedIntegerValue("PreDeactivationDelayTime", i);
				ai_maxActivations[i] = GetClampedIntegerValue("MaxActivations", i);
				ab_spawnRemainingTroopsOnDeath[i] = GetClampedBooleanValue("SpawnRemainingTroopsOnDeath", i);
				ab_simulatePlayerInputOnDeath[i] = GetClampedBooleanValue("SimulatePlayerInputOnDeath", i);
				ab_activationCanOverrideActiveAbility[i] = GetClampedBooleanValue("ActivationCanOverrideActiveAbility", i);
				ab_deactivateWhenAnyCriteriaMet[i] = GetClampedBooleanValue("DeactivateWhenAnyCriteriaMet", i);
				ai_activeAfterTime[i] = GetClampedIntegerValue("ActiveAfterTime", i);
				ai_activeAfterTakingDamage[i] = 100 * GetClampedIntegerValue("ActiveAfterTakingDamage", i);
				ab_activeAfterPlayerInput[i] = GetClampedBooleanValue("ActiveAfterPlayerInput", i);
				ab_activeAfterPlaceCommand[i] = GetClampedBooleanValue("ActiveAfterPlaceCommand", i);
				ai_activeOnExtraPowerLevel[i] = GetClampedIntegerValue("ActiveOnExtraPowerLevel", i);
				ai_activeAfterNumHits[i] = GetClampedIntegerValue("ActiveAfterNumHits", i);
				ai_activateAfterNumReceivedHits[i] = GetClampedIntegerValue("ActivateAfterNumReceivedHits", i);
				ab_activeOnDeath[i] = GetClampedBooleanValue("ActiveOnDeath", i);
				ab_activeOnMasterDeath[i] = GetClampedBooleanValue("ActiveOnMasterDeath", i);
				ai_activeAfterFriendlyHousingSpaceDied[i] = GetClampedIntegerValue("ActiveAfterFriendlyHousingSpaceDied", i);
				ai_deactivateAfterTime[i] = GetClampedIntegerValue("DeactivateAfterTime", i);
				ai_deactivateAfterNumberOfHits[i] = GetClampedIntegerValue("DeactivateAfterNumberOfHits", i);
				ai_deactivateAfterTakingDamage[i] = GetClampedIntegerValue("DeactivateAfterTakingDamage", i);
				ai_deactivateAfterNumReceivedHits[i] = GetClampedIntegerValue("DeactivateAfterNumReceivedHits", i);
				ab_deactivateAfterPlayerInput[i] = GetClampedBooleanValue("DeactivateAfterPlayerInput", i);
				ab_deactivateAfterMasterDies[i] = GetClampedBooleanValue("DeactivateAfterMasterDies", i);
				ab_deactivateWhenAllSpawnsDone[i] = GetClampedBooleanValue("DeactivateWhenAllSpawnsDone", i);
				ab_triggerCooldownOnDeactivation[i] = GetClampedBooleanValue("TriggerCooldownOnDeactivation", i);
				ab_activateFromGameSystem[i] = GetClampedBooleanValue("ActivateFromGameSystem", i);
				ab_activeOnBattleBegin[i] = GetClampedBooleanValue("ActiveOnBattleBegin", i);
				ab_deactivateFromGameSystem[i] = GetClampedBooleanValue("DeactivateFromGameSystem", i);
				ai_activeAfterTimeTargeting[i] = GetClampedIntegerValue("ActiveAfterTimeTargeting", i);
				ai_deactivateAfterTimeTargeting[i] = GetClampedIntegerValue("DeactivateAfterTimeTargeting", i);
				ab_deactivateAfterTargetingTimeReset[i] = GetClampedBooleanValue("DeactivateAfterTargetingTimeReset", i);
				ai_activationCooldown[i] = GetClampedIntegerValue("ActivationCooldown", i);
				ai_growthScale[i] = GetClampedIntegerValue("GrowthScale", i);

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
			return i_levelCount;
		}

		public bool IsCapitalAbility()
		{
			return b_isCapitalAbility;
		}

		public string GetSWF()
		{
			return s_swf;
		}

		public string GetBigPictureSWF()
		{
			return s_bigPictureSWF;
		}

		public string GetBigPictureExportName(int level)
		{
			return as_bigPicture[level];
		}

		public string GetHideOnActivationClipName()
		{
			return s_hideOnActivationClipName;
		}

		public string GetHideOnDepletionClipName()
		{
			return s_hideOnDepletionClipName;
		}

		public int GetInfoScreenAttribute1(int level)
		{
			return ai_infoScreenAttribute1[level];
		}

		public int GetInfoScreenAttribute1Divider(int level)
		{
			return ai_infoScreenAttribute1Divider[level];
		}

		public int GetPreActivationDelayTime(int level)
		{
			return ai_preActivationDelayTime[level];
		}

		public int GetPreDeactivationDelayTime(int level)
		{
			return ai_preDeactivationDelayTime[level];
		}

		public int GetMaxActivations(int level)
		{
			return ai_maxActivations[level];
		}

		public bool GetSpawnRemainingTroopsOnDeath(int level)
		{
			return ab_spawnRemainingTroopsOnDeath[level];
		}

		public bool GetSimulatePlayerInputOnDeath(int level)
		{
			return ab_simulatePlayerInputOnDeath[level];
		}

		public bool GetActivationCanOverrideActiveAbility(int level)
		{
			return ab_activationCanOverrideActiveAbility[level];
		}

		public bool GetDeactivateWhenAnyCriteriaMet(int level)
		{
			return ab_deactivateWhenAnyCriteriaMet[level];
		}

		public int GetActiveAfterTime(int level)
		{
			return ai_activeAfterTime[level];
		}

		public int GetActiveAfterTakingDamage(int level)
		{
			return ai_activeAfterTakingDamage[level];
		}

		public bool GetActiveAfterPlayerInput(int level)
		{
			return ab_activeAfterPlayerInput[level];
		}

		public bool GetActiveAfterPlaceCommand(int level)
		{
			return ab_activeAfterPlaceCommand[level];
		}

		public int GetActiveOnExtraPowerLevel(int level)
		{
			return ai_activeOnExtraPowerLevel[level];
		}

		public int GetActiveAfterNumHits(int level)
		{
			return ai_activeAfterNumHits[level];
		}

		public int GetActivateAfterNumReceivedHits(int level)
		{
			return ai_activateAfterNumReceivedHits[level];
		}

		public bool GetActiveOnDeath(int level)
		{
			return ab_activeOnDeath[level];
		}

		public bool GetActiveOnMasterDeath(int level)
		{
			return ab_activeOnMasterDeath[level];
		}

		public int GetActiveAfterFriendlyHousingSpaceDied(int level)
		{
			return ai_activeAfterFriendlyHousingSpaceDied[level];
		}

		public int GetDeactivateAfterTime(int level)
		{
			return ai_deactivateAfterTime[level];
		}

		public int GetDeactivateAfterNumberOfHits(int level)
		{
			return ai_deactivateAfterNumberOfHits[level];
		}

		public int GetDeactivateAfterTakingDamage(int level)
		{
			return ai_deactivateAfterTakingDamage[level];
		}

		public int GetDeactivateAfterNumReceivedHits(int level)
		{
			return ai_deactivateAfterNumReceivedHits[level];
		}

		public bool GetDeactivateAfterPlayerInput(int level)
		{
			return ab_deactivateAfterPlayerInput[level];
		}

		public bool GetDeactivateAfterMasterDies(int level)
		{
			return ab_deactivateAfterMasterDies[level];
		}

		public bool GetDeactivateWhenAllSpawnsDone(int level)
		{
			return ab_deactivateWhenAllSpawnsDone[level];
		}

		public bool GetTriggerCooldownOnDeactivation(int level)
		{
			return ab_triggerCooldownOnDeactivation[level];
		}

		public bool GetActivateFromGameSystem(int level)
		{
			return ab_activateFromGameSystem[level];
		}

		public bool GetActiveOnBattleBegin(int level)
		{
			return ab_activeOnBattleBegin[level];
		}

		public bool GetDeactivateFromGameSystem(int level)
		{
			return ab_deactivateFromGameSystem[level];
		}

		public int GetActiveAfterTimeTargeting(int level)
		{
			return ai_activeAfterTimeTargeting[level];
		}

		public int GetDeactivateAfterTimeTargeting(int level)
		{
			return ai_deactivateAfterTimeTargeting[level];
		}

		public bool GetDeactivateAfterTargetingTimeReset(int level)
		{
			return ab_deactivateAfterTargetingTimeReset[level];
		}

		public int GetActivationCooldown(int level)
		{
			return ai_activationCooldown[level];
		}

		public int GetGrowthScale(int level)
		{
			return ai_growthScale[level];
		}
	}
}