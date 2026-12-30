using System;

using Supercell.Magic.Titan.CSV;
using Supercell.Magic.Titan.Debug;
using Supercell.Magic.Titan.Math;
using Supercell.Magic.Titan.Util;

namespace Supercell.Magic.Logic.Data
{
	/// <summary>v17.360.13 LogicCharacterItemData (character_items): a piece of hero equipment.</summary>
	public class LogicCharacterItemData : LogicData
	{
		private readonly LogicArrayList<LogicCharacterData> m_allowedCharacters;

		private int i_rarity; // 0 common, 1 epic, 2 legendary
		private bool b_claimable;
		private int i_diamondValue;
		private int i_upgradeLevelCount;
		private int[] ai_requiredBlacksmithLevel;
		private int[] ai_requiredCharacterLevel;
		private LogicArrayList<LogicArrayList<LogicResourceData>> m_upgradeResources;
		private LogicArrayList<LogicArrayList<int>> m_upgradeCosts;
		private int[] ai_speed;
		private int[] ai_hitPoints;
		private int[] ai_attackRange;
		private int[] ai_attackSpeedPercentage;
		private int[] ai_dps;
		private int[] ai_healOnActivation;
		private int[] ai_strengthWeight;
		private LogicData[] m_value408;

		private LogicArrayList<LogicArrayList<LogicSpecialAbilityData>> m_mainAbilities;
		private LogicArrayList<LogicArrayList<int>> m_mainAbilityLevels;
		private LogicArrayList<LogicArrayList<LogicSpecialAbilityData>> m_extraAbilities;
		private LogicArrayList<LogicArrayList<int>> m_extraAbilityLevels;

		public LogicCharacterItemData(CSVRow row, LogicDataTable table) : base(row, table)
		{
			m_allowedCharacters = new LogicArrayList<LogicCharacterData>();
		}

		public override void CreateReferences()
		{
			base.CreateReferences();

			foreach (string name in GetValue("AllowedCharacters", 0).Split(';', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries))
			{
				LogicData character = LogicDataTables.GetTable(LogicDataType.HERO).GetDataByName(name, null) ??
									  LogicDataTables.GetTable(LogicDataType.CHARACTER).GetDataByName(name, null) ??
									  LogicDataTables.GetTable(LogicDataType.PET).GetDataByName(name, this);

				if (character != null)
				{
					m_allowedCharacters.Add((LogicCharacterData)character);
				}
			}

			string rarity = GetValue("Rarity", 0);
			i_rarity = string.Equals("LEGENDARY", rarity, StringComparison.OrdinalIgnoreCase) ? 2 :
							string.Equals("EPIC", rarity, StringComparison.OrdinalIgnoreCase) ? 1 : 0;
			b_claimable = GetBooleanValue("Claimable", 0);
			i_diamondValue = GetIntegerValue("DiamondValue", 0);
			i_upgradeLevelCount = m_row.GetBiggestArraySize();
			ai_requiredBlacksmithLevel = GetIntegerValues("RequiredBlacksmithLevel");
			ai_requiredCharacterLevel = GetIntegerValues("RequiredCharacterLevel");
			ai_speed = GetIntegerValues("Speed");
			ai_hitPoints = GetIntegerValues("HitPoints");
			ai_attackRange = GetIntegerValues("AttackRange");
			ai_attackSpeedPercentage = GetIntegerValues("AttackSpeedPercentage");
			ai_dps = GetIntegerValues("DPS");
			ai_healOnActivation = GetIntegerValues("HealOnActivation");
			ai_strengthWeight = GetIntegerValues("StrengthWeight");

			LoadAbilities("MainAbilities", "MainAbilityLevels", out m_mainAbilities, out m_mainAbilityLevels);
			LoadAbilities("ExtraAbilities", "ExtraAbilityLevels", out m_extraAbilities, out m_extraAbilityLevels);

			// 0x1009F6BE4. A price change can reuse the previous list of resource types.
			int size = GetArraySize("UpgradeCosts");

			m_upgradeResources = new LogicArrayList<LogicArrayList<LogicResourceData>>(size);
			m_upgradeCosts = new LogicArrayList<LogicArrayList<int>>(size);

			for (int i = 0; i < size; i++)
			{
				string upgradeResources = GetClampedValue("UpgradeResources", i);

				if (string.IsNullOrEmpty(upgradeResources))
				{
					m_upgradeResources.Add(null);
					m_upgradeCosts.Add(null);
					continue;
				}

				string[] resourceNames = upgradeResources.Split(';', StringSplitOptions.TrimEntries);
				string[] costs = GetClampedValue("UpgradeCosts", i).Split(';', StringSplitOptions.TrimEntries);

				if (resourceNames.Length != costs.Length)
				{
					Debugger.Error("LogicCharacterItemData::createReferencesCustom - Upgrade resource count doesn't match upgrade cost count");
				}

				LogicArrayList<LogicResourceData> resourceArray = new LogicArrayList<LogicResourceData>(resourceNames.Length);
				LogicArrayList<int> costArray = new LogicArrayList<int>(costs.Length);

				for (int j = 0; j < resourceNames.Length; j++)
				{
					resourceArray.Add(LogicDataTables.GetResourceByName(resourceNames[j], this));
				}

				for (int j = 0; j < costs.Length; j++)
				{
					costArray.Add(LogicStringUtil.ConvertToInt(costs[j]));
				}

				m_upgradeResources.Add(resourceArray);
				m_upgradeCosts.Add(costArray);
			}

			if (m_row.GetColumnIndexByName("PreviewScenario") >= 0)
			{
				int count = GetArraySize("PreviewScenario");
				m_value408 = new LogicData[i_upgradeLevelCount];
				LogicData preview = null;

				for (int i = 0; i < i_upgradeLevelCount; i++)
				{
					if (i < count)
					{
						string name = GetValue("PreviewScenario", i);

						if (name.Length > 0)
						{
							preview = LogicDataTables.GetPreviewScenarioByName(name, this);
						}
					}

					m_value408[i] = preview;
				}
			}

			ParseStatBars();
		}

		private void LoadAbilities(string abilityColumn, string levelColumn, out LogicArrayList<LogicArrayList<LogicSpecialAbilityData>> abilities,
								   out LogicArrayList<LogicArrayList<int>> abilityLevels)
		{
			int count = LogicMath.Max(GetArraySize(abilityColumn), GetArraySize(levelColumn));

			abilities = new LogicArrayList<LogicArrayList<LogicSpecialAbilityData>>(count);
			abilityLevels = new LogicArrayList<LogicArrayList<int>>(count);

			for (int i = 0; i < count; i++)
			{
				string[] names = GetClampedValue(abilityColumn, i).Split(';', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
				string[] levels = GetClampedValue(levelColumn, i).Split(';', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

				if (names.Length == 0)
				{
					abilities.Add(null);
					abilityLevels.Add(null);
					continue;
				}

				Debugger.DoAssert(names.Length == levels.Length, "LogicCharacterItemData::createReferencesCustom - Ability count doesn't match level count");

				LogicArrayList<LogicSpecialAbilityData> abilityArray = new LogicArrayList<LogicSpecialAbilityData>(names.Length);
				LogicArrayList<int> levelArray = new LogicArrayList<int>(names.Length);

				for (int j = 0; j < names.Length; j++)
				{
					abilityArray.Add(LogicDataTables.GetSpecialAbilityByName(names[j], this));
					levelArray.Add(LogicStringUtil.ConvertToInt(levels[j]) - 1);
				}

				abilities.Add(abilityArray);
				abilityLevels.Add(levelArray);
			}
		}

		private int[] GetIntegerValues(string column)
		{
			int[] values = new int[GetArraySize(column)];

			for (int i = 0; i < values.Length; i++)
			{
				values[i] = GetIntegerValue(column, i);
			}

			return values;
		}

		private static int GetLastFoundValueForIndex(int index, int[] values)
		{
			return values.Length != 0 ? values[LogicMath.Min(index, values.Length - 1)] : 0;
		}

		private static LogicArrayList<LogicSpecialAbilityData> GetLastFoundAbilityArrayForIndex(int index, LogicArrayList<LogicArrayList<LogicSpecialAbilityData>> values)
		{
			return values.Size() != 0 ? values[LogicMath.Min(index, values.Size() - 1)] : null;
		}

		private static LogicArrayList<int> GetLastFoundValueArrayForIndex(int index, LogicArrayList<LogicArrayList<int>> values)
		{
			return values.Size() != 0 ? values[LogicMath.Min(index, values.Size() - 1)] : null;
		}

		public bool IsAllowedForCharacter(LogicCharacterData data)
		{
			return m_allowedCharacters.IndexOf(data) != -1;
		}

		public LogicArrayList<LogicCharacterData> GetAllowedCharacters()
		{
			return m_allowedCharacters;
		}

		/// <summary>The player has to win the item first. Other items come with a level of the blacksmith.</summary>
		public bool IsClaimable()
		{
			return b_claimable;
		}

		public int GetRarity()
		{
			return i_rarity;
		}

		public int GetDiamondValue()
		{
			return i_diamondValue;
		}

		public int GetUpgradeLevelCount()
		{
			return i_upgradeLevelCount;
		}

		public int GetRequiredBlacksmithLevel(int upgradeLevel)
		{
			return LogicCharacterItemData.GetLastFoundValueForIndex(upgradeLevel, ai_requiredBlacksmithLevel);
		}

		/// <summary>-1 when the blacksmith cannot even make the first level.</summary>
		public int GetMaxUpgradeLevelForBlacksmithLevel(int blacksmithLevel)
		{
			for (int i = 0; i < i_upgradeLevelCount; i++)
			{
				if (GetRequiredBlacksmithLevel(i) - 1 > blacksmithLevel)
				{
					return i - 1;
				}
			}

			return i_upgradeLevelCount - 1;
		}

		public int GetRequiredCharacterLevel(int upgradeLevel)
		{
			return LogicCharacterItemData.GetLastFoundValueForIndex(upgradeLevel, ai_requiredCharacterLevel);
		}

		/// <summary>null when the item cannot be upgraded from this level.</summary>
		public LogicArrayList<LogicResourceData> GetUpgradeResources(int upgradeLevel)
		{
			return m_upgradeResources.Size() != 0 ? m_upgradeResources[LogicMath.Min(upgradeLevel, m_upgradeResources.Size() - 1)] : null;
		}

		/// <summary>One price for each of <see cref="GetUpgradeResources" />.</summary>
		public LogicArrayList<int> GetUpgradeCosts(int upgradeLevel)
		{
			return m_upgradeCosts.Size() != 0 ? m_upgradeCosts[LogicMath.Min(upgradeLevel, m_upgradeCosts.Size() - 1)] : null;
		}

		public int GetSpeed(int upgradeLevel)
		{
			return LogicCharacterItemData.GetLastFoundValueForIndex(upgradeLevel, ai_speed);
		}

		public int GetHitPoints(int upgradeLevel)
		{
			return LogicCharacterItemData.GetLastFoundValueForIndex(upgradeLevel, ai_hitPoints);
		}

		public int GetAttackRange(int upgradeLevel)
		{
			return LogicCharacterItemData.GetLastFoundValueForIndex(upgradeLevel, ai_attackRange);
		}

		public int GetAttackSpeedPercentage(int upgradeLevel)
		{
			return LogicCharacterItemData.GetLastFoundValueForIndex(upgradeLevel, ai_attackSpeedPercentage);
		}

		public int GetDPS(int upgradeLevel)
		{
			return LogicCharacterItemData.GetLastFoundValueForIndex(upgradeLevel, ai_dps);
		}

		public int GetHealOnActivation(int upgradeLevel)
		{
			return LogicCharacterItemData.GetLastFoundValueForIndex(upgradeLevel, ai_healOnActivation);
		}

		public int GetStrengthWeight(int upgradeLevel)
		{
			return LogicCharacterItemData.GetLastFoundValueForIndex(upgradeLevel, ai_strengthWeight);
		}

		public LogicArrayList<LogicSpecialAbilityData> GetMainAbilities(int upgradeLevel)
		{
			return LogicCharacterItemData.GetLastFoundAbilityArrayForIndex(upgradeLevel, m_mainAbilities);
		}

		public LogicArrayList<int> GetMainAbilityLevels(int upgradeLevel)
		{
			return LogicCharacterItemData.GetLastFoundValueArrayForIndex(upgradeLevel, m_mainAbilityLevels);
		}

		public LogicArrayList<LogicSpecialAbilityData> GetExtraAbilities(int upgradeLevel)
		{
			return LogicCharacterItemData.GetLastFoundAbilityArrayForIndex(upgradeLevel, m_extraAbilities);
		}

		public LogicArrayList<int> GetExtraAbilityLevels(int upgradeLevel)
		{
			return LogicCharacterItemData.GetLastFoundValueArrayForIndex(upgradeLevel, m_extraAbilityLevels);
		}
	}
}