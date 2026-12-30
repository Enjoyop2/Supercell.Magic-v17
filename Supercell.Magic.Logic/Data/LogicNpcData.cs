using Supercell.Magic.Logic.Avatar;
using Supercell.Magic.Logic.Util;
using Supercell.Magic.Titan.CSV;
using Supercell.Magic.Titan.Debug;
using Supercell.Magic.Titan.Math;
using Supercell.Magic.Titan.Util;

namespace Supercell.Magic.Logic.Data
{
	public partial class LogicNpcData : LogicData
	{
		public const int TYPE_CLASSIC = 0;
		public const int TYPE_CHALLENGE = 1;
		public const int TYPE_TUTORIAL = 2;
		public const int TYPE_TROOP_INTRO = 3;
		public const int TYPE_EVENT_SLOT = 4;

		private const int GEAR_COUNT = 2; // per hero

		private string m_mapInstanceName;
		private string m_levelFile;
		private string m_playerName;
		private string m_allianceName;
		private string m_tutorialInfoTID;

		private int m_type;
		private int m_villageType;
		private int m_tutorialUnlockTownHallLevel;
		private int m_tutorialTownHallLevel;
		private int m_minRecommendedTownHallLevel;
		private int m_expLevel;
		private int m_goldCount;
		private int m_elixirCount;
		private int m_darkElixirCount;
		private int m_allianceBadge;
		private int m_attackTimeSeconds;
		private bool m_allowSpecialBuildings;
		private bool m_directHeroControls;
		private bool m_heroAutoAbilityStepDisabled;

		private bool m_alwaysUnlocked;
		private bool m_singlePlayer;
		private bool m_useFullMapSize;

		private LogicCapitalDistrictData m_capitalDistrict;

		private readonly LogicArrayList<LogicNpcData> m_dependencies;
		private readonly LogicArrayList<LogicDataSlot> m_unitCount;
		private readonly LogicArrayList<LogicUnitSlot> m_allianceUnitCount;
		private readonly LogicArrayList<LogicUnitSlot> m_fixedArmyUnits;
		private readonly LogicArrayList<LogicUnitSlot> m_fixedArmyAllianceUnits;
		private readonly LogicArrayList<LogicUnitSlot> m_fixedArmyPets; // the count is the global ID of the hero
		private readonly LogicArrayList<LogicUnitSlot> m_fixedArmyGear; // the data is the hero, the count the global ID of the item
		private readonly LogicArrayList<LogicSkinData> m_fixedArmySkins;
		private readonly LogicArrayList<LogicDataSlot> m_defendingHeroLevels;
		private readonly LogicArrayList<LogicSkinData> m_defendingHeroSkins;
		private readonly LogicArrayList<LogicData> m_deploySteps;
		private readonly LogicArrayList<LogicVillageBackgroundData> m_villageBackgrounds;

		public LogicNpcData(CSVRow row, LogicDataTable table) : base(row, table)
		{
			m_dependencies = new LogicArrayList<LogicNpcData>();
			m_unitCount = new LogicArrayList<LogicDataSlot>();
			m_allianceUnitCount = new LogicArrayList<LogicUnitSlot>();
			m_fixedArmyUnits = new LogicArrayList<LogicUnitSlot>();
			m_fixedArmyAllianceUnits = new LogicArrayList<LogicUnitSlot>();
			m_fixedArmyPets = new LogicArrayList<LogicUnitSlot>();
			m_fixedArmyGear = new LogicArrayList<LogicUnitSlot>();
			m_fixedArmySkins = new LogicArrayList<LogicSkinData>();
			m_defendingHeroLevels = new LogicArrayList<LogicDataSlot>();
			m_defendingHeroSkins = new LogicArrayList<LogicSkinData>();
			m_deploySteps = new LogicArrayList<LogicData>();
			m_villageBackgrounds = new LogicArrayList<LogicVillageBackgroundData>();
		}

		public override void CreateReferences()
		{
			base.CreateReferences();

			m_type = ParseType(GetValue("Type", 0));

			if (m_type == LogicNpcData.TYPE_EVENT_SLOT)
			{
				m_singlePlayer = true;
				return;
			}

			m_capitalDistrict = LogicCapitalDistrictData.GetDistrictByName(GetValue("CapitalDistrict", 0), this);
			m_villageType = GetIntegerValue("VillageType", 0);
			m_heroAutoAbilityStepDisabled = GetBooleanValue("HERO_AUTO_ABILITY_STEP_DISABLED", 0);
			m_tutorialInfoTID = GetValue("TutorialInfoTID", 0);
			m_useFullMapSize = GetBooleanValue("UseFullMapSize", 0);
			m_alwaysUnlocked = GetBooleanValue("AlwaysUnlocked", 0);
			m_mapInstanceName = GetValue("MapInstanceName", 0);
			m_expLevel = GetIntegerValue("ExpLevel", 0);
			m_levelFile = GetValue("LevelFile", 0);
			m_goldCount = GetIntegerValue("Gold", 0);
			m_elixirCount = GetIntegerValue("Elixir", 0);
			m_darkElixirCount = GetIntegerValue("DarkElixir", 0);
			m_tutorialUnlockTownHallLevel = GetIntegerValue("TutorialUnlockTHLevel", 0);

			if (m_type != LogicNpcData.TYPE_TUTORIAL && m_tutorialUnlockTownHallLevel >= 1)
			{
				Debugger.Warning("Only tutorial npc maps can have TH unlock level.");
			}

			m_tutorialTownHallLevel = GetIntegerValue("TutorialTHLevel", 0);

			if (m_type == LogicNpcData.TYPE_CLASSIC && m_tutorialTownHallLevel >= 1)
			{
				Debugger.Warning("Classic NPC maps cannot have TH level.");
			}

			m_playerName = GetValue("PlayerName", 0);
			m_allianceName = GetValue("AllianceName", 0);
			m_allianceBadge = m_allianceName.Length != 0 ? GetIntegerValue("AllianceBadge", 0) : -1;

			int mapDependencySize = GetArraySize("MapDependencies");

			for (int i = 0; i < mapDependencySize; i++)
			{
				LogicNpcData data = LogicDataTables.GetNpcByName(GetValue("MapDependencies", i), this);

				if (data != null)
				{
					m_dependencies.Add(data);
				}
			}

			int unitCountSize = GetArraySize("UnitType");

			if (unitCountSize > 0)
			{
				m_unitCount.EnsureCapacity(unitCountSize);

				for (int i = 0; i < unitCountSize; i++)
				{
					int count = GetIntegerValue("UnitCount", i);

					if (count > 0)
					{
						m_unitCount.Add(new LogicDataSlot(LogicDataTables.GetCharacterByName(GetValue("UnitType", i), this), count));
					}
				}
			}

			int deployStepSize = GetArraySize("DeploySteps");

			for (int i = 0; i < deployStepSize; i++)
			{
				LogicData data = LogicDataTables.GetTable(LogicDataType.DEPLOY_STEP)?.GetDataByName(GetValue("DeploySteps", i), this);

				if (data != null)
				{
					m_deploySteps.Add(data);
				}
			}

			m_singlePlayer = GetBooleanValue("SinglePlayer", 0);
			m_minRecommendedTownHallLevel = LogicMath.Max(GetIntegerValue("minRecommendedTHLevel", 0), 1) - 1;

			int villageBackgroundSize = GetArraySize("VillageBackground");

			for (int i = 0; i < villageBackgroundSize; i++)
			{
				LogicData data = LogicDataTables.GetDataById(GetIntegerValue("VillageBackground", i), LogicDataType.VILLAGE_BACKGROUND);

				if (data == null)
				{
					break;
				}

				m_villageBackgrounds.Add((LogicVillageBackgroundData)data);
			}

			m_attackTimeSeconds = GetIntegerValue("AttackTimeSeconds", 0);
			m_directHeroControls = GetBooleanValue("DirectHeroControls", 0);
			m_allowSpecialBuildings = GetBooleanValue("AllowSpecialBuildings", 0);
		}

		public override void CreateReferences2()
		{
			base.CreateReferences2();

			if (m_type == LogicNpcData.TYPE_EVENT_SLOT)
			{
				return;
			}

			if (m_villageType == 0 && m_capitalDistrict == null)
			{
				int allianceUnitSize = GetArraySize("AllianceUnitType");

				for (int i = 0; i < allianceUnitSize; i++)
				{
					LogicCharacterData data = LogicDataTables.GetCharacterByName(GetValue("AllianceUnitType", i), this);
					int level = GetIntegerValue("AllianceUnitLevel", i) - 1;
					int count = GetIntegerValue("AllianceUnitCount", i);

					if (data.IsEnabledBySuperLicence())
					{
						level -= data.GetVisualUpgradeLevel(0);
					}

					if (count >= 1)
					{
						m_allianceUnitCount.Add(new LogicUnitSlot(data, level, count));
					}
				}
			}

			int fixedArmySize = GetArraySize("FixedArmyUnitType");

			for (int i = 0; i < 2 * fixedArmySize; i++)
			{
				// The own units come first, then those of the clan castle.
				bool alliance = i >= fixedArmySize;
				int index = i % fixedArmySize;

				if (GetBooleanValue("FixedArmyUnitAlliance", index) != alliance)
				{
					continue;
				}

				string name = GetValue("FixedArmyUnitType", index);
				LogicCombatItemData data = (LogicCombatItemData)
					(LogicDataTables.GetTable(m_capitalDistrict != null ? LogicDataType.CAPITAL_CHARACTER : LogicDataType.CHARACTER).GetDataByName(name, null) ??
					 LogicDataTables.GetTable(m_capitalDistrict != null ? LogicDataType.CAPITAL_SPELL : LogicDataType.SPELL).GetDataByName(name, null) ??
					 LogicDataTables.GetHeroByName(name, null));

				if (data == null)
				{
					Debugger.Warning(string.Format("npcs.csv - invalid {0}character: {1} row: {2}", m_capitalDistrict != null ? "capital " : string.Empty, name, GetName()));
					continue;
				}

				int combatItemType = data.GetProductionQueueType();
				int upgLevel = GetIntegerValue("FixedArmyUnitLevel", index) - 1;
				int unitCount = GetIntegerValue("FixedArmyUnitCountOrStage", index);
				int stage = 0;

				if (data.GetVillageType() == 1)
				{
					upgLevel -= data.GetVisualUpgradeLevel(0);
					stage = unitCount;
					unitCount = combatItemType != LogicCombatItemData.COMBAT_ITEM_TYPE_CHARACTER ? 1 : ((LogicCharacterData)data).GetUnitsInCamp(upgLevel);
				}
				else if (data.IsEnabledBySuperLicence())
				{
					upgLevel -= data.GetVisualUpgradeLevel(0);
				}

				if (combatItemType == LogicCombatItemData.COMBAT_ITEM_TYPE_HERO || combatItemType == LogicCombatItemData.COMBAT_ITEM_TYPE_SIEGE_MACHINE)
				{
					if (alliance)
					{
						Debugger.Error("npcs.csv - fixed army alliance units includes: " + name);
					}

					if (unitCount >= 2)
					{
						Debugger.Warning("npcs.csv - multiple units not allowed. Unit name: " + name);
						unitCount = 1;
					}
				}

				if (m_villageType != data.GetVillageType())
				{
					Debugger.Warning("npcs.csv - village type mismatch. Unit name: " + name);
				}

				if (unitCount < 1)
				{
					continue;
				}

				(alliance ? m_fixedArmyAllianceUnits : m_fixedArmyUnits).Add(new LogicUnitSlot(data, upgLevel, data.GetVillageType() == 1 ? stage : unitCount));

				string petName = GetValue("FixedArmyUnitPet", index);

				if (petName.Length != 0)
				{
					if (alliance)
					{
						Debugger.Warning("npcs.csv - Cannot assign pet to alliance unit: " + name);
					}
					else if (combatItemType == LogicCombatItemData.COMBAT_ITEM_TYPE_HERO)
					{
						LogicPetData petData = LogicDataTables.GetPetByName(petName, this);

						if (petData == null)
						{
							Debugger.Error("npcs.csv - invalid pet: " + petName);
						}

						m_fixedArmyPets.Add(new LogicUnitSlot(petData, GetIntegerValue("FixedArmyUnitPetLevel", index) - 1, data.GetGlobalID()));
					}
					else
					{
						Debugger.Warning("npcs.csv - Pet can only be assigned to heroes: " + name);
					}
				}

				int skinId = GetIntegerValue("FixedArmySkin", index);

				if (skinId != 0)
				{
					if (combatItemType == LogicCombatItemData.COMBAT_ITEM_TYPE_HERO)
					{
						LogicData skinData = LogicDataTables.GetDataById(skinId, LogicDataType.SKIN);

						if (skinData == null)
						{
							Debugger.Error("npcs.csv - invalid skin global id: " + skinId);
						}

						m_fixedArmySkins.Add((LogicSkinData)skinData);
					}
					else
					{
						Debugger.Warning("npcs.csv - Skin can only be assigned to heroes: " + name);
					}
				}

				if (data.GetVillageType() != 0 || combatItemType != LogicCombatItemData.COMBAT_ITEM_TYPE_HERO)
				{
					continue;
				}

				LogicHeroData heroData = (LogicHeroData)data;
				bool hasGear = false;

				for (int j = 1; j <= LogicNpcData.GEAR_COUNT; j++)
				{
					int gearId = GetIntegerValue("FixedArmyGear" + j, index);

					if (gearId == 0)
					{
						if (hasGear)
						{
							Debugger.Error("npcs.csv - none or all gear pieces need to specified for hero " + heroData.GetName());
						}

						continue;
					}

					if (alliance)
					{
						Debugger.Warning("npcs.csv - Cannot assign gear to alliance unit: " + name);
						continue;
					}

					LogicCharacterItemData gearData = (LogicCharacterItemData)LogicDataTables.GetDataById(gearId, LogicDataType.CHARACTER_ITEM);

					if (gearData == null)
					{
						Debugger.Error("npcs.csv - invalid gear global id: " + gearId);
					}

					int gearLevel = GetIntegerValue(string.Format("FixedArmyGear{0}Level", j), index);

					if (gearLevel < 1 || gearLevel > gearData.GetUpgradeLevelCount())
					{
						Debugger.Error(string.Format("npcs.csv - invalid gear level for {0}: {1}", gearData.GetName(), gearLevel));
					}

					if (!gearData.IsAllowedForCharacter(heroData))
					{
						Debugger.Error(string.Format("npcs.csv - gear {0} not allowed for hero {1}", gearData.GetName(), heroData.GetName()));
					}

					m_fixedArmyGear.Add(new LogicUnitSlot(heroData, gearLevel - 1, gearId));
					hasGear = true;
				}

				if (!hasGear)
				{
					LogicDataTable gearTable = LogicDataTables.GetTable(LogicDataType.CHARACTER_ITEM);
					int missingGearCount = LogicNpcData.GEAR_COUNT;

					for (int j = 0; j < gearTable.GetItemCount() && missingGearCount > 0; j++)
					{
						if (((LogicCharacterItemData)gearTable.GetItemAt(j)).IsAllowedForCharacter(heroData))
						{
							m_fixedArmyGear.Add(new LogicUnitSlot(heroData, heroData.GetMigrationGearLevel(upgLevel), gearTable.GetItemAt(j).GetGlobalID()));
							missingGearCount -= 1;
						}
					}

					if (missingGearCount > 0)
					{
						Debugger.Error(string.Format("character_items.csv - unable to find {0} default pieces of gear for hero: {1}", LogicNpcData.GEAR_COUNT, heroData.GetName()));
					}
				}
			}

			for (int i = 0; i < m_fixedArmyUnits.Size(); i++)
			{
				LogicCombatItemData data = (LogicCombatItemData)m_fixedArmyUnits[i].GetData();

				if (data.IsEnabledBySuperLicence())
				{
					LogicCombatItemData originalData = LogicSuperLicenceData.FindLicenceGivingItem(data).GetOriginal();
					int originalLevel = m_fixedArmyUnits[i].GetLevel() + data.GetVisualUpgradeLevel(0);

					for (int j = 0; j < m_fixedArmyUnits.Size(); j++)
					{
						if (m_fixedArmyUnits[j].GetData() == originalData && m_fixedArmyUnits[j].GetLevel() != originalLevel)
						{
							Debugger.Error("npcs.csv - attacker army contains both super troop and original troop with different levels");
						}
					}
				}
			}

			int defendingHeroSize = GetArraySize("DefendingHero");

			for (int i = 0; i < defendingHeroSize; i++)
			{
				LogicHeroData heroData = LogicDataTables.GetHeroByName(GetValue("DefendingHero", i), this);
				int level = GetIntegerValue("DefendingHeroLevel", i);

				if (level < 1 || level > heroData.GetUpgradeLevelCount())
				{
					Debugger.Error(string.Format("npcs.csv - Incorrect defending hero unit level for {0} in NPC {1}, valid range: 1 - {2}",
												 heroData.GetName(), GetName(), heroData.GetUpgradeLevelCount()));
				}

				for (int j = 0; j < m_defendingHeroLevels.Size(); j++)
				{
					if (m_defendingHeroLevels[j].GetData() == heroData)
					{
						Debugger.Error(string.Format("npcs.csv - Same defending heroes found twice from NPC {0} ({1})", GetName(), heroData.GetName()));
					}
				}

				m_defendingHeroLevels.Add(new LogicDataSlot(heroData, level - 1));
				m_defendingHeroSkins.Add((LogicSkinData)LogicDataTables.GetDataById(GetIntegerValue("DefendingHeroSkin", i), LogicDataType.SKIN));
			}
		}

		public LogicArrayList<LogicDataSlot> GetClonedUnits()
		{
			LogicArrayList<LogicDataSlot> units = new LogicArrayList<LogicDataSlot>();

			for (int i = 0; i < m_unitCount.Size(); i++)
			{
				units.Add(m_unitCount[i].Clone());
			}

			return units;
		}

		public LogicArrayList<LogicUnitSlot> GetClonedAllianceUnits()
		{
			return LogicUnitSlot.CloneArray(m_allianceUnitCount);
		}

		/// <summary>The army that this NPC gives to the player, null without one.</summary>
		public LogicArrayList<LogicUnitSlot> GetClonedFixedArmyUnits()
		{
			return m_fixedArmyUnits.Size() != 0 ? LogicUnitSlot.CloneArray(m_fixedArmyUnits) : null;
		}

		/// <summary>The clan castle troops and spells of the fixed army, null without any.</summary>
		public LogicArrayList<LogicUnitSlot> GetClonedFixedArmyAllianceUnits()
		{
			return m_fixedArmyAllianceUnits.Size() != 0 ? LogicUnitSlot.CloneArray(m_fixedArmyAllianceUnits) : null;
		}

		public LogicArrayList<LogicDataSlot> GetClonedDefendingHeroLevels()
		{
			LogicArrayList<LogicDataSlot> levels = new LogicArrayList<LogicDataSlot>();

			for (int i = 0; i < m_defendingHeroLevels.Size(); i++)
			{
				levels.Add(m_defendingHeroLevels[i].Clone());
			}

			return levels;
		}

		public LogicArrayList<LogicUnitSlot> GetFixedArmyPets()
		{
			return m_fixedArmyPets;
		}

		public LogicArrayList<LogicUnitSlot> GetFixedArmyGear()
		{
			return m_fixedArmyGear;
		}

		public LogicArrayList<LogicSkinData> GetFixedArmySkins()
		{
			return m_fixedArmySkins;
		}

		public LogicSkinData GetDefendingHeroSkin(int idx)
		{
			return m_defendingHeroSkins[idx];
		}

		public LogicData GetDeployStep(int idx)
		{
			return m_deploySteps[idx];
		}

		public int GetDeployStepCount()
		{
			return m_deploySteps.Size();
		}

		public LogicArrayList<LogicVillageBackgroundData> GetVillageBackgrounds()
		{
			return m_villageBackgrounds;
		}

		public bool IsUnlockedInMap(LogicClientAvatar avatar)
		{
			if (m_alwaysUnlocked)
			{
				return true;
			}

			if (string.IsNullOrEmpty(m_mapInstanceName))
			{
				return false;
			}

			if (m_dependencies.Size() == 0)
			{
				return true;
			}

			for (int i = 0; i < m_dependencies.Size(); i++)
			{
				if (avatar.GetNpcStars(m_dependencies[i]) > 0)
				{
					return true;
				}
			}

			return false;
		}

		public int GetHighestMapDepth()
		{
			if (m_dependencies.Size() == 0)
			{
				return 0;
			}

			int depth = 0;

			for (int i = 0; i < m_dependencies.Size(); i++)
			{
				depth = LogicMath.Max(depth, m_dependencies[i].GetHighestMapDepth());
			}

			return depth + 1;
		}

		private int ParseType(string type)
		{
			switch (type)
			{
				case "":
				case "CLASSIC":
					return LogicNpcData.TYPE_CLASSIC;
				case "CHALLENGE":
					return LogicNpcData.TYPE_CHALLENGE;
				case "TUTORIAL":
					return LogicNpcData.TYPE_TUTORIAL;
				case "TROOP_INTRO":
					return LogicNpcData.TYPE_TROOP_INTRO;
				case "EVENT_SLOT":
					return LogicNpcData.TYPE_EVENT_SLOT;
				default:
					Debugger.Warning(string.Format("Illegal map type {0}, NPC row {1}", type, GetName()));
					return LogicNpcData.TYPE_CLASSIC;
			}
		}

		/// <summary>0 classic, 1 challenge, 2 tutorial, 3 troop introduction, 4 event slot.</summary>
		public int GetNpcType()
		{
			return m_type;
		}

		public int GetVillageType()
		{
			return m_villageType;
		}

		/// <summary>2 an attack on goblins, 9 a duel against goblins in the Builder Base, 12 an attack on a capital district.</summary>
		public int GetMatchType()
		{
			if (m_capitalDistrict != null)
			{
				return 12;
			}

			return m_villageType != 0 ? 9 : 2;
		}

		public bool UseNpcGraphicsVariants()
		{
			return m_type == LogicNpcData.TYPE_CLASSIC;
		}

		public LogicCapitalDistrictData GetCapitalDistrict()
		{
			return m_capitalDistrict;
		}

		/// <summary>The player steers the heroes of this battle by hand.</summary>
		public bool GetDirectHeroControls()
		{
			return m_directHeroControls;
		}

		public bool IsHeroAutoAbilityStepDisabled()
		{
			return m_heroAutoAbilityStepDisabled;
		}

		public int GetAttackTimeSeconds()
		{
			return m_attackTimeSeconds;
		}

		public bool GetAllowSpecialBuildings()
		{
			return m_allowSpecialBuildings;
		}

		public int GetTutorialUnlockTownHallLevel()
		{
			return m_tutorialUnlockTownHallLevel;
		}

		public int GetTutorialTownHallLevel()
		{
			return m_tutorialTownHallLevel;
		}

		public int GetMinRecommendedTownHallLevel()
		{
			return m_minRecommendedTownHallLevel;
		}

		public string GetTutorialInfoTID()
		{
			return m_tutorialInfoTID;
		}

		public string GetMapInstanceName()
		{
			return m_mapInstanceName;
		}

		public int GetExpLevel()
		{
			return m_expLevel;
		}

		public string GetLevelFile()
		{
			return m_levelFile;
		}

		public int GetGoldCount()
		{
			return m_goldCount;
		}

		public int GetElixirCount()
		{
			return m_elixirCount;
		}

		public int GetDarkElixirCount()
		{
			return m_darkElixirCount;
		}

		/// <param name="multiplier">In percent, see GetLootMultiplier.</param>
		public int GetGold(int multiplier)
		{
			return (m_goldCount * multiplier + 50) / 100;
		}

		public int GetElixir(int multiplier)
		{
			return (m_elixirCount * multiplier + 50) / 100;
		}

		public int GetDarkElixir(int multiplier)
		{
			return (m_darkElixirCount * multiplier + 50) / 100;
		}

		public int GetLootMultiplier(int townHallLevel)
		{
			return (m_type == LogicNpcData.TYPE_EVENT_SLOT || m_type == LogicNpcData.TYPE_CHALLENGE) && m_capitalDistrict == null
				? LogicDataTables.GetTownHallLevel(townHallLevel).GetResourceScalingPercentage()
				: 100;
		}

		public bool IsAlwaysUnlocked()
		{
			return m_alwaysUnlocked;
		}

		public string GetPlayerName()
		{
			return m_playerName;
		}

		public string GetAllianceName()
		{
			return m_allianceName;
		}

		public int GetAllianceBadge()
		{
			return m_allianceBadge;
		}

		public bool UseFullMapSize()
		{
			return m_useFullMapSize;
		}

		public bool IsSinglePlayer()
		{
			return m_singlePlayer;
		}
	}
}