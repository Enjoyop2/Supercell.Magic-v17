using Supercell.Magic.Titan.CSV;
using Supercell.Magic.Titan.Debug;
using Supercell.Magic.Titan.Util;

namespace Supercell.Magic.Logic.Data
{
	public class LogicDataTables
	{
		public const int TABLE_COUNT = 104;

		private static LogicDataTable[] m_tables;
		private static LogicAnimationTable m_animationTable;

		private static LogicCharacterData m_barbarianData;
		private static LogicSpellData m_lightningData;

		private static LogicCombatItemData
			m_skeletonData,
			m_balloonSkeletonData;

		private static LogicObstacleData m_deployAreaMarker;

		private static LogicBuildingData
			m_clashoweenBuildingData,
			m_villagerApprenticeHQData,
			m_townHallData,
			m_townHallVillage2Data,
			m_allianceCastleData,
			m_bowData,
			m_darkTowerData,
			m_ancientArtilleryData,
			m_workerData,
			m_laboratoryVillage2Data,
			m_petShopData,
			m_recoveryBuildingData,
			m_capitalHallData,
			m_districtHallData,
			m_capitalHouse;

		private static LogicResourceData
			m_diamondsData,
			m_goldData,
			m_elixirData,
			m_darkElixirData,
			m_gold2Data,
			m_elixir2Data,
			m_warGoldData,
			m_warElixirData,
			m_warDarkElixirData,
			m_medalsData,
			m_sourElixirData,
			m_eventTokenData,
			m_bankedGoldData,
			m_bankedElixirData,
			m_bankedDarkElixirData,
			m_bankedGold2Data,
			m_bankedElixir2Data,
			m_capitalResourceData,
			m_clanEventResourceData,
			m_capitalRewardData,
			m_commonOreData,
			m_rareOreData,
			m_epicOreData;

		private static LogicMissionData
			m_capitalIntroMissionData,
			m_medalEventIntroMissionData,
			m_medalEventOutroMissionData;

		private static LogicDecoData m_clashoweenCompletionDeco;

		private static LogicBoosterData
			m_resourceBoosterData,
			m_maxArmyBoosterData,
			m_moveObstacleBoosterData,
			m_trainingBoosterData,
			m_upgradeWallBoosterData,
			m_builderBoosterData,
			m_clocktowerBoosterData,
			m_heroPotionBoosterData,
			m_laboratoryBoosterData,
			m_petShopBoosterData;

		private static LogicArrayList<LogicBoosterData> m_upgradeBoosters;
		private static LogicArrayList<LogicBoosterData> m_speedUpBoosters;

		private static LogicBuildingPartLayoutData m_capitalHousePartLayout;


		private static LogicArrayList<LogicCombatItemData> m_allCapitalCombatItems;

		public static int GetMaxMovableObjectCount() =>
			2000;

		public static void Init()
		{
			m_tables = new LogicDataTable[TABLE_COUNT];
		}

		public static void DeInit()
		{
			if (m_tables != null)
			{
				for (int i = 0; i < m_tables.Length; i++)
				{
					if (m_tables[i] != null)
					{
						m_tables[i].Destruct();
						m_tables[i] = null;
					}
				}

				m_barbarianData = null;
				m_lightningData = null;
				m_skeletonData = null;
				m_balloonSkeletonData = null;

				m_diamondsData = null;
				m_goldData = null;
				m_elixirData = null;
				m_darkElixirData = null;
				m_gold2Data = null;
				m_deployAreaMarker = null;
				m_elixir2Data = null;
				m_warGoldData = null;
				m_warElixirData = null;
				m_warDarkElixirData = null;
				m_medalsData = null;
				m_sourElixirData = null;
				m_eventTokenData = null;
				m_bankedGoldData = null;
				m_bankedElixirData = null;
				m_bankedDarkElixirData = null;
				m_bankedGold2Data = null;
				m_bankedElixir2Data = null;
				m_capitalResourceData = null;
				m_clanEventResourceData = null;
				m_capitalHousePartLayout = null;
				m_capitalIntroMissionData = null;
				m_capitalRewardData = null;
				m_townHallData = null;
				m_townHallVillage2Data = null;
				m_allianceCastleData = null;
				m_bowData = null;
				m_darkTowerData = null;
				m_ancientArtilleryData = null;
				m_workerData = null;
				m_laboratoryVillage2Data = null;
				m_petShopData = null;
				m_recoveryBuildingData = null;
				m_capitalHallData = null;
				m_districtHallData = null;
				m_capitalHouse = null;
				m_allCapitalCombatItems = null;
			}
		}

		public static void InitDataTable(CSVNode node, LogicDataType index)
		{
			if (index == LogicDataType.ANIMATION)
			{
				if (m_animationTable != null)
				{
					m_animationTable.SetTable(node);
				}
				else
				{
					m_animationTable = new LogicAnimationTable(node, index);
				}
			}
			else
			{
				if (m_tables[(int)index] != null)
				{
					m_tables[(int)index].SetTable(node.GetTable());
				}
				else
				{
					switch (index)
					{
						case LogicDataType.GLOBAL:
							m_tables[(int)index] = new LogicGlobals(node.GetTable(), index);
							break;
						case LogicDataType.CLIENT_GLOBAL:
							m_tables[(int)index] = new LogicClientGlobals(node.GetTable(), index);
							break;
						case LogicDataType.UPGRADE_TASK:
							m_tables[(int)index] = new LogicUpgradeTaskDataTable(node.GetTable(), index);
							break;
						default:
							m_tables[(int)index] = new LogicDataTable(node.GetTable(), index);
							break;
					}
				}
			}
		}

		public static void CreateReferences()
		{
			if (m_tables[(int)LogicDataType.PARTICLE_EMITTER] != null)
			{
				m_tables[(int)LogicDataType.PARTICLE_EMITTER].CreateReferences();
			}

			for (int i = 0; i < m_tables.Length; i++)
			{
				if ((LogicDataType)i != LogicDataType.PARTICLE_EMITTER)
				{
					if (m_tables[i] != null)
					{
						m_tables[i].CreateReferences();
					}
				}
			}

			for (int i = 0; i < m_tables.Length; i++)
			{
				if (m_tables[i] != null)
				{
					m_tables[i].CreateReferences2();
				}
			}

			// m_animationTable.CreateReferences();

			LogicDataTable buildingDataTable = m_tables[(int)LogicDataType.BUILDING];

			if (buildingDataTable != null)
			{
				for (int i = 0; i < buildingDataTable.GetItemCount(); i++)
				{
					LogicBuildingData buildingData = (LogicBuildingData)buildingDataTable.GetItemAt(i);

					if (buildingData.IsAllianceCastle() && m_allianceCastleData == null)
					{
						m_allianceCastleData = buildingData;
					}

					if (buildingData.IsTownHall() && m_townHallData == null)
					{
						m_townHallData = buildingData;
					}

					if (buildingData.IsTownHallVillage2() && m_townHallVillage2Data == null)
					{
						m_townHallVillage2Data = buildingData;
					}
				}
			}

			m_bowData = GetBuildingByName("Bow", null);
			m_darkTowerData = GetBuildingByName("Dark Tower", null);
			m_ancientArtilleryData = GetBuildingByName("Ancient Artillery", null);
			m_workerData = GetBuildingByName("Worker Building", null);
			m_laboratoryVillage2Data = GetBuildingByName("Laboratory2", null);
			m_petShopData = GetBuildingByName("Pet Shop", null);
			m_recoveryBuildingData = GetBuildingByName("Recovery Building", null);
			m_capitalHallData = GetCapitalBuildingByName("Capital Hall", null);
			m_districtHallData = GetCapitalBuildingByName("District Hall", null);
			m_capitalHouse = GetCapitalBuildingByName("Player House", null);
			m_diamondsData = GetResourceByName("Diamonds", null);
			m_goldData = GetResourceByName("Gold", null);
			m_elixirData = GetResourceByName("Elixir", null);
			m_darkElixirData = GetResourceByName("DarkElixir", null);
			m_gold2Data = GetResourceByName("Gold2", null);
			m_deployAreaMarker = GetObstacleByName("DeployAreaMarker", null);
			m_elixir2Data = GetResourceByName("Elixir2", null);
			m_warGoldData = GetResourceByName("WarGold", null);
			m_warElixirData = GetResourceByName("WarElixir", null);
			m_warDarkElixirData = GetResourceByName("WarDarkElixir", null);
			m_medalsData = GetResourceByName("Medals", null);
			m_eventTokenData = GetResourceByName("EventTokens", null);
			m_sourElixirData = GetResourceByName("SourElixir", null);
			m_bankedGoldData = GetResourceByName("BankedGold", null);
			m_bankedElixirData = GetResourceByName("BankedElixir", null);
			m_bankedDarkElixirData = GetResourceByName("BankedDarkElixir", null);
			m_bankedGold2Data = GetResourceByName("BankedGold2", null);
			m_bankedElixir2Data = GetResourceByName("BankedElixir2", null);
			m_capitalResourceData = GetResourceByName("CapitalResource", null);
			m_clanEventResourceData = GetResourceByName("ClanEventResource", null);
			m_capitalHousePartLayout = GetBuildingPartLayoutByName("CcPlayerHouse", null);
			m_capitalRewardData = GetResourceByName("CapitalReward", null);
			m_commonOreData = GetResourceByName("CommonOre", null);
			m_rareOreData = GetResourceByName("RareOre", null);
			m_epicOreData = GetResourceByName("EpicOre", null);
			m_capitalIntroMissionData = GetMissionByName("Capital Intro Sentry", null);
			m_medalEventIntroMissionData = GetMissionByName("medal event intro", null);
			m_medalEventOutroMissionData = GetMissionByName("medal event outro", null);
			m_clashoweenBuildingData = GetBuildingByName("ClashoweenBuilding", null);
			m_clashoweenCompletionDeco = GetDecoByName("Halloween2023_completion_cauldron", null);
			m_villagerApprenticeHQData = GetBuildingByName("VillagerApprenticeHQ", null);
			m_resourceBoosterData = GetBoosterByName("BoostResource", null);
			m_maxArmyBoosterData = GetBoosterByName("MaxLevelArmy", null);
			m_moveObstacleBoosterData = GetBoosterByName("MoveObstacle", null);
			m_trainingBoosterData = GetBoosterByName("BoostProduction", null);
			m_upgradeWallBoosterData = GetBoosterByName("UpgradeWall", null);
			m_builderBoosterData = GetBoosterByName("BoostBuilders", null);
			m_clocktowerBoosterData = GetBoosterByName("BoostClocktower", null);
			m_heroPotionBoosterData = GetBoosterByName("HeroPotion", null);
			m_laboratoryBoosterData = GetBoosterByName("LabPotion", null);
			m_petShopBoosterData = GetBoosterByName("PetPotion", null);
			m_upgradeBoosters = new LogicArrayList<LogicBoosterData>();
			m_speedUpBoosters = new LogicArrayList<LogicBoosterData>();

			LogicDataTable boosterTable = GetTable(LogicDataType.BOOSTER);

			for (int i = 0; i < boosterTable.GetItemCount(); i++)
			{
				LogicBoosterData boosterData = (LogicBoosterData)boosterTable.GetItemAt(i);

				if (boosterData.IsStartAndFinishUpgrade())
				{
					m_upgradeBoosters.Add(boosterData);
				}

				if (boosterData.IsFinishUpgrade())
				{
					m_speedUpBoosters.Add(boosterData);
				}
			}

			m_barbarianData = GetCharacterByName("Barbarian", null);
			m_lightningData = GetSpellByName("LighningStorm", null);
			m_skeletonData = GetCharacterByName("Skeleton", null);
			m_balloonSkeletonData = GetCharacterByName("Balloon Skeleton", null);

			BuildAllCapitalCombatItemsList();
			// LogicDataTables::initGlobals (0x100A1D0E4).
			LogicEffectData.InitGlobalEffects();
		}

		/// <summary>The troops, then the spells. v17.360.13 LogicDataTables::buildAllCapitalCombatItemsList (0x100A1F7F0).</summary>
		private static void BuildAllCapitalCombatItemsList()
		{
			LogicDataTable characters = m_tables[(int)LogicDataType.CAPITAL_CHARACTER];
			LogicDataTable spells = m_tables[(int)LogicDataType.CAPITAL_SPELL];

			m_allCapitalCombatItems = new LogicArrayList<LogicCombatItemData>(characters.GetItemCount() + spells.GetItemCount());

			for (int i = 0; i < characters.GetItemCount(); i++)
			{
				m_allCapitalCombatItems.Add((LogicCombatItemData)characters.GetItemAt(i));
			}

			for (int i = 0; i < spells.GetItemCount(); i++)
			{
				m_allCapitalCombatItems.Add((LogicCombatItemData)spells.GetItemAt(i));
			}
		}

		public int GetTableCount() =>
			TABLE_COUNT;

		public static bool CanReloadTable(LogicDataTable table) =>
			true;

		public static bool IsSkeleton(LogicCharacterData data) =>
			data == m_skeletonData || data == m_balloonSkeletonData;

		public static LogicDataTable GetTable(LogicDataType tableIndex)
		{
			if (m_tables == null)
				return null;
			int idx = (int)tableIndex;
			if (idx < 0 || idx >= m_tables.Length)
				return null;
			return m_tables[idx];
		}

		public static LogicData GetDataById(int globalId)
		{
			if (m_tables == null)
				return null;

			int tableIndex = GlobalID.GetClassID(globalId) - 1;

			if (tableIndex >= 0 && tableIndex < TABLE_COUNT && m_tables[tableIndex] != null)
			{
				return m_tables[tableIndex].GetItemById(globalId);
			}

			return null;
		}

		public static LogicData GetDataById(int globalId, LogicDataType dataType)
		{
			LogicData data = GetDataById(globalId);

			return data?.GetDataType() == dataType ? data : null;
		}

		public static LogicData GetDataById(int globalId, LogicDataType dataType, LogicDataType otherDataType) =>
			GetDataById(globalId, dataType) ?? GetDataById(globalId, otherDataType);

		public static LogicBuildingData GetBuildingByName(string name, LogicData data) =>
			(LogicBuildingData)m_tables[(int)(data != null && data.IsCapitalObject() ? LogicDataType.CAPITAL_BUILDING : LogicDataType.BUILDING)].GetDataByName(name, data);

		public static LogicLocaleData GetLocaleByName(string name, LogicData data) =>
			(LogicLocaleData)m_tables[(int)LogicDataType.LOCALE].GetDataByName(name, data);

		public static LogicDecoData GetDecoByName(string name, LogicData data) =>
			(LogicDecoData)m_tables[(int)(data != null && data.IsCapitalObject() ? LogicDataType.CAPITAL_DECO : LogicDataType.DECO)].GetDataByName(name, data);

		public static LogicBillingPackageData GetBillingPackageByName(string name, LogicData data) =>
			(LogicBillingPackageData)m_tables[(int)LogicDataType.BILLING_PACKAGE].GetDataByName(name, data);

		public static LogicBuildingData GetRecoveryBuildingData() =>
			m_recoveryBuildingData;

		public static LogicBuildingData GetLaboratoryData() =>
			GetBuildingByName("Laboratory", null);

		public static LogicBuildingData GetLaboratoryVillage2Data() =>
			GetBuildingByName("Laboratory2", null);

		public static LogicBuildingData GetPetShopData() =>
			m_petShopData;

		public static LogicBuildingData GetHeroTavernData()
		{
			LogicDataTable table = m_tables[(int)LogicDataType.BUILDING];

			for (int i = 0; i < table.GetItemCount(); i++)
			{
				LogicBuildingData data = (LogicBuildingData)table.GetItemAt(i);

				if (data.IsHeroTavern())
				{
					return data;
				}
			}

			return null;
		}

		// 0x100A20C74. The value compared at offset 132 is the numeric row name minus one (0x1009CE520).
		public static LogicBuilderBaseTrophiesData GetBuilderBaseTrophiesByBHLevel(int builderHallLevel)
		{
			LogicDataTable table = GetTable(LogicDataType.BB_TROPHIES);

			for (int i = 0; i < table.GetItemCount(); i++)
			{
				LogicBuilderBaseTrophiesData data = (LogicBuilderBaseTrophiesData)table.GetItemAt(i);

				if (int.Parse(data.GetName()) - 1 == builderHallLevel)
					return data;
			}

			return null;
		}

		public static LogicData GetBuilderBaseHeroSlot()
		{
			LogicDataTable table = m_tables[(int)LogicDataType.BB_UNIT_SLOT];

			for (int i = 0; i < table.GetItemCount(); i++)
			{
				if (table.GetItemAt(i).GetBooleanValue("Hero", 0))
				{
					return table.GetItemAt(i);
				}
			}

			return null;
		}

		public static LogicVillageObjectData GetHeroTavernUpgradeObject()
		{
			LogicDataTable table = m_tables[(int)LogicDataType.VILLAGE_OBJECT];

			for (int i = table.GetItemCount() - 1; i >= 0; i--)
			{
				LogicVillageObjectData data = (LogicVillageObjectData)table.GetItemAt(i);

				if (data.IsHeroTavern())
				{
					return data;
				}
			}

			return null;
		}

		/// <summary>The CSV file has room for more tables, but holds only one, so there is nothing to choose by name.</summary>
		public static LogicUpgradeTaskDataTable GetUpgradeTaskTable() =>
			(LogicUpgradeTaskDataTable)m_tables[(int)LogicDataType.UPGRADE_TASK];

		public static LogicVillageObjectData GetForgeVillageObjectData()
		{
			LogicDataTable table = m_tables[(int)LogicDataType.VILLAGE_OBJECT];

			for (int i = table.GetItemCount() - 1; i >= 0; i--)
			{
				LogicVillageObjectData data = (LogicVillageObjectData)table.GetItemAt(i);

				if (data.IsForge())
				{
					return data;
				}
			}

			return null;
		}

		public static LogicVillageObjectData GetSeasonalDefenseUpgradeObject()
		{
			LogicDataTable table = m_tables[(int)LogicDataType.VILLAGE_OBJECT];

			for (int i = table.GetItemCount() - 1; i >= 0; i--)
			{
				LogicVillageObjectData data = (LogicVillageObjectData)table.GetItemAt(i);

				if (data.IsSeasonalDefenseUpgradeObject())
				{
					return data;
				}
			}

			return null;
		}

		public static LogicVillageObjectData GetVillageObjectByName(string name, LogicData data) =>
			(LogicVillageObjectData)m_tables[(int)(data != null && data.IsCapitalObject() ? LogicDataType.CAPITAL_VILLAGE_OBJECT : LogicDataType.VILLAGE_OBJECT)].GetDataByName(name, data);

		public static LogicHeroFlagData GetHeroFlagByName(string name, LogicData data) =>
			(LogicHeroFlagData)m_tables[(int)LogicDataType.HERO_FLAG].GetDataByName(name, data);

		public static LogicVillageBackgroundData GetVillageBackgroundByName(string name, LogicData data) =>
			(LogicVillageBackgroundData)m_tables[(int)LogicDataType.VILLAGE_BACKGROUND].GetDataByName(name, data);

		public static LogicVillageBackgroundData GetDefaultVillageBackground(int homeType, int stage)
		{
			// v17.360.13 LogicDataTables::getDefaultVillageBackground (0x100A20B18)
			switch (homeType)
			{
				case LogicVillageBackgroundData.HOME_TYPE_HOME:
					return GetVillageBackgroundByName("HomeDefault", null);
				case LogicVillageBackgroundData.HOME_TYPE_WAR:
					return GetVillageBackgroundByName("WarDefault", null);
				case LogicVillageBackgroundData.HOME_TYPE_BUILDER_BASE:
					return GetBuilderBaseStageData(stage).GetDefaultScenery();
				case LogicVillageBackgroundData.HOME_TYPE_NPC:
					return GetVillageBackgroundByName("NPCDefault", null);
				case LogicVillageBackgroundData.HOME_TYPE_CAPITAL:
					return GetVillageBackgroundByName("CapitalCore", null);
				default:
					Debugger.Warning(string.Format("unknown home type ({0})", homeType));
					return null;
			}
		}

		public static LogicVariableData GetVariableByName(string name, LogicData data) =>
			(LogicVariableData)m_tables[(int)LogicDataType.VARIABLE].GetDataByName(name, data);

		public static LogicAlliancePortalData GetAlliancePortalData(string name, LogicData data) =>
			(LogicAlliancePortalData)m_tables[(int)LogicDataType.ALLIANCE_PORTAL].GetDataByName(name, data);

		public static LogicObstacleData GetObstacleByName(string name, LogicData data) =>
			(LogicObstacleData)m_tables[(int)(data != null && data.IsCapitalObject() ? LogicDataType.CAPITAL_OBSTACLE : LogicDataType.OBSTACLE)].GetDataByName(name, data);

		public static LogicBuildingPartData GetBuildingPartByName(string name, LogicData data) =>
			(LogicBuildingPartData)m_tables[(int)LogicDataType.BUILDING_PART].GetDataByName(name, data);

		public static LogicBuildingPartLayoutData GetBuildingPartLayoutByName(string name, LogicData data) =>
			(LogicBuildingPartLayoutData)m_tables[(int)LogicDataType.BUILDING_PART_LAYOUT].GetDataByName(name, data);

		public static LogicSpecialAbilityData GetSpecialAbilityByName(string name, LogicData data) =>
			(LogicSpecialAbilityData)m_tables[(int)LogicDataType.SPECIAL_ABILITY].GetDataByName(name, data);

		public static LogicSeasonalDefenseArchetypeData GetSeasonalDefenseArchetypeDataByName(string name, LogicData data) =>
			(LogicSeasonalDefenseArchetypeData)m_tables[(int)LogicDataType.SEASONAL_DEFENSE_ARCHETYPE].GetDataByName(name, data);

		public static LogicSeasonalDefenseData GetSeasonalDefenseDataByName(string name, LogicData data) =>
			(LogicSeasonalDefenseData)m_tables[(int)LogicDataType.SEASONAL_DEFENSE].GetDataByName(name, data);

		/// <summary>The platform that carries the defenses of a season.</summary>
		public static LogicBuildingData GetSeasonalDefenseBuildingData()
		{
			LogicDataTable table = m_tables[(int)LogicDataType.BUILDING];

			for (int i = table.GetItemCount() - 1; i >= 0; i--)
			{
				LogicBuildingData data = (LogicBuildingData)table.GetItemAt(i);

				if (data.IsSeasonalDefense())
				{
					return data;
				}
			}

			return null;
		}

		public static LogicSeasonalDefenseModuleData GetSeasonalDefenseModuleDataByName(string name, LogicData data) =>
			(LogicSeasonalDefenseModuleData)m_tables[(int)LogicDataType.SEASONAL_DEFENSE_MODULE].GetDataByName(name, data);

		public static LogicCookbookArmyData GetCookbookArmyByName(string name, LogicData data) =>
			(LogicCookbookArmyData)m_tables[(int)LogicDataType.COOKBOOK_ARMY].GetDataByName(name, data);

		public static LogicMiniLevelData GetMiniLevelDataByName(string name, LogicData data) =>
			(LogicMiniLevelData)m_tables[(int)LogicDataType.MINI_LEVEL].GetDataByName(name, data);

		public static LogicWeaponData GetWeaponByName(string name, LogicData data) =>
			(LogicWeaponData)m_tables[(int)LogicDataType.WEAPON].GetDataByName(name, data);

		public static LogicHeroData GetHeroByName(string name, LogicData data) =>
			(LogicHeroData)m_tables[(int)LogicDataType.HERO].GetDataByName(name, data);

		/// <summary>A troop or, without one of that name, a spell.</summary>
		public static LogicCombatItemData GetCombatItemByName(string name, LogicData data) =>
			(LogicCombatItemData)m_tables[(int)(data != null && data.IsCapitalObject() ? LogicDataType.CAPITAL_CHARACTER : LogicDataType.CHARACTER)].GetDataByName(name, null) ?? GetSpellByName(name, data);

		public static LogicCharacterData GetCharacterByName(string name, LogicData data) =>
			(LogicCharacterData)m_tables[(int)(data != null && data.IsCapitalObject() ? LogicDataType.CAPITAL_CHARACTER : LogicDataType.CHARACTER)].GetDataByName(name, data);

		public static LogicCharacterData GetCharacterOrHeroByName(string name, LogicData data) =>
			(LogicCharacterData)m_tables[(int)LogicDataType.CHARACTER].GetDataByName(name, null) ?? (LogicCharacterData)m_tables[(int)LogicDataType.HERO].GetDataByName(name, data);

		public static LogicSpellData GetSpellByName(string name, LogicData data) =>
			(LogicSpellData)m_tables[(int)(data != null && data.IsCapitalObject() ? LogicDataType.CAPITAL_SPELL : LogicDataType.SPELL)].GetDataByName(name, data);

		public static LogicEffectData GetEffectByName(string name, LogicData data) =>
			(LogicEffectData)m_tables[(int)LogicDataType.EFFECT].GetDataByName(name, data);

		public static LogicParticleEmitterData GetParticleEmitterByName(string name, LogicData data) =>
			(LogicParticleEmitterData)m_tables[(int)LogicDataType.PARTICLE_EMITTER].GetDataByName(name, data);

		public static LogicProjectileData GetProjectileByName(string name, LogicData data) =>
			(LogicProjectileData)m_tables[(int)(data != null && data.IsCapitalObject() ? LogicDataType.CAPITAL_PROJECTILE : LogicDataType.PROJECTILE)].GetDataByName(name, data);

		public static LogicRegionData GetRegionByName(string name, LogicData data) =>
			(LogicRegionData)m_tables[(int)LogicDataType.REGION].GetDataByName(name, data);

		public static LogicCalendarEventFunctionData GetCalendarEventFunctionByName(string name, LogicData data) =>
			(LogicCalendarEventFunctionData)m_tables[(int)LogicDataType.CALENDAR_EVENT_FUNCTION].GetDataByName(name, data);

		public static LogicEventEntryData GetEventEntryByName(string name, LogicData data) =>
			(LogicEventEntryData)m_tables[(int)LogicDataType.EVENT_ENTRY].GetDataByName(name, data);

		public static LogicData GetDataByName(string name, int tableIdx, LogicData caller)
		{
			if (m_tables[tableIdx] != null)
			{
				return m_tables[tableIdx].GetDataByName(name, caller);
			}

			return null;
		}

		public static LogicLeagueData GetLeagueDataById(int id) =>
			(LogicLeagueData)m_tables[(int)LogicDataType.LEAGUE].GetItemAt(id);

		public static LogicExperienceLevelData GetExperienceLevel(int level)
		{
			if (level > 0)
			{
				if (level - 1 < m_tables[(int)LogicDataType.EXPERIENCE_LEVEL].GetItemCount())
				{
					return (LogicExperienceLevelData)m_tables[(int)LogicDataType.EXPERIENCE_LEVEL].GetItemAt(level - 1);
				}
			}

			Debugger.Error("LogicDataTables::getExperienceLevel parameter out of bounds");

			return null;
		}

		/// <summary>v17.360.13 LogicDataTables::getCapitalBuildingByName (0x100A1EF1C).</summary>
		public static LogicCapitalBuildingData GetCapitalBuildingByName(string name, LogicData data) =>
			(LogicCapitalBuildingData)m_tables[(int)LogicDataType.CAPITAL_BUILDING].GetDataByName(name, data);

		/// <summary>v17.360.13 LogicDataTables::getCapitalCharacterByName (0x100A1FAF8).</summary>
		public static LogicCapitalCharacterData GetCapitalCharacterByName(string name, LogicData data) =>
			(LogicCapitalCharacterData)m_tables[(int)LogicDataType.CAPITAL_CHARACTER].GetDataByName(name, data);

		/// <summary>v17.360.13 LogicDataTables::getCapitalSpellByName (0x100A1FB9C).</summary>
		public static LogicCapitalSpellData GetCapitalSpellByName(string name, LogicData data) =>
			(LogicCapitalSpellData)m_tables[(int)LogicDataType.CAPITAL_SPELL].GetDataByName(name, data);

		/// <summary>v17.360.13 LogicDataTables::getCapitalMissionByName (0x100A1FC2C).</summary>
		public static LogicCapitalMissionData GetCapitalMissionByName(string name, LogicData data) =>
			(LogicCapitalMissionData)m_tables[(int)LogicDataType.CAPITAL_MISSION].GetDataByName(name, data);

		/// <summary>v17.360.13 LogicDataTables::getCapitalSquadByName (0x100A202FC).</summary>
		public static LogicCapitalSquadData GetCapitalSquadByName(string name, LogicData data) =>
			(LogicCapitalSquadData)m_tables[(int)LogicDataType.CAPITAL_SQUAD].GetDataByName(name, data);

		/// <summary>The highest league that a clan with these trophies has reached. v17.360.13 LogicDataTables::getCapitalLeagueByTrophies (0x100A20C08).</summary>
		public static LogicCapitalLeagueData GetCapitalLeagueByTrophies(int trophies)
		{
			LogicDataTable table = m_tables[(int)LogicDataType.CAPITAL_LEAGUE];

			for (int i = table.GetItemCount() - 1; i >= 0; i--)
			{
				LogicCapitalLeagueData data = (LogicCapitalLeagueData)table.GetItemAt(i);

				if (data.GetRequiredTrophies() <= trophies)
				{
					return data;
				}
			}

			return null;
		}

		public static LogicCapitalReputationData GetCapitalReputationLevel(int level) =>
			(LogicCapitalReputationData)m_tables[(int)LogicDataType.CAPITAL_REPUTATION].GetItemAt(level - 1);

		public static LogicAllianceLevelData GetAllianceLevel(int level) =>
			(LogicAllianceLevelData)m_tables[(int)LogicDataType.ALLIANCE_LEVEL].GetItemAt(level - 1);

		public static int GetExperienceLevelCount() =>
			m_tables[(int)LogicDataType.EXPERIENCE_LEVEL].GetItemCount();

		public static int GetAllianceLevelCount() =>
			m_tables[(int)LogicDataType.ALLIANCE_LEVEL].GetItemCount();

		public static int GetTownHallLevelCount() =>
			m_tables[(int)LogicDataType.TOWNHALL_LEVEL].GetItemCount();

		/// <summary>The limits of a Builder Base stage, or null when there is no such stage.</summary>
		public static LogicBBStageData GetBuilderBaseStageData(int stage)
		{
			LogicDataTable table = GetTable(LogicDataType.BB_STAGE);
			return stage >= 0 && stage < table.GetItemCount() ? (LogicBBStageData)table.GetItemAt(stage) : null;
		}

		public static LogicTownhallLevelData GetTownHallLevel(int levelIndex)
		{
			if (levelIndex > -1)
			{
				if (levelIndex < m_tables[(int)LogicDataType.TOWNHALL_LEVEL].GetItemCount())
				{
					return (LogicTownhallLevelData)m_tables[(int)LogicDataType.TOWNHALL_LEVEL].GetItemAt(levelIndex);
				}
			}

			Debugger.Error("LogicDataTables::getTownHallLevel parameter out of bounds");

			return null;
		}

		public static LogicNpcData GetNpcByName(string name, LogicData data) =>
			(LogicNpcData)m_tables[(int)LogicDataType.NPC].GetDataByName(name, data);

		public static LogicMissionData GetMissionByName(string name, LogicData data) =>
			(LogicMissionData)m_tables[(int)(data != null && data.IsCapitalObject() ? LogicDataType.CAPITAL_MISSION : LogicDataType.MISSION)].GetDataByName(name, data);

		public static LogicResourceData GetResourceByName(string name, LogicData data) =>
			(LogicResourceData)m_tables[(int)LogicDataType.RESOURCE].GetDataByName(name, data);

		public static LogicData GetPreviewScenarioByName(string name, LogicData data) =>
			m_tables[(int)LogicDataType.PREVIEW_SCENARIO].GetDataByName(name, data);

		public static LogicPetData GetPetByName(string name, LogicData data) =>
			(LogicPetData)m_tables[(int)LogicDataType.PET].GetDataByName(name, data);

		public static LogicRandomRewardBoxData GetRandomRewardBoxByName(string name, LogicData data) =>
			(LogicRandomRewardBoxData)m_tables[(int)LogicDataType.RANDOM_REWARD_BOX].GetDataByName(name, data);

		public static LogicRandomRewardData GetRandomRewardByName(string name, LogicData data) =>
			(LogicRandomRewardData)m_tables[(int)LogicDataType.RANDOM_REWARD].GetDataByName(name, data);

		public static LogicRandomRewardPoolData GetRandomRewardPoolByName(string name, LogicData data) =>
			(LogicRandomRewardPoolData)m_tables[(int)LogicDataType.RANDOM_REWARD_POOL].GetDataByName(name, data);

		public static LogicBoosterData GetBoosterByName(string name, LogicData data) =>
			(LogicBoosterData)m_tables[(int)LogicDataType.BOOSTER].GetDataByName(name, data);

		public static LogicBoosterData GetResourceBoosterData() =>
			m_resourceBoosterData;

		public static LogicBoosterData GetTrainingBoosterData() =>
			m_trainingBoosterData;

		public static LogicBoosterData GetUpgradeWallBoosterData() =>
			m_upgradeWallBoosterData;

		public static LogicBoosterData GetBuilderBoosterData() =>
			m_builderBoosterData;

		public static LogicBoosterData GetClocktowerBoosterData() =>
			m_clocktowerBoosterData;

		public static LogicBoosterData GetMoveObstacleBoosterData() =>
			m_moveObstacleBoosterData;

		public static LogicBoosterData GetMaxArmyBoosterData() =>
			m_maxArmyBoosterData;

		public static LogicBoosterData GetHeroPotionBoosterData() =>
			m_heroPotionBoosterData;

		public static LogicBoosterData GetLaboratoryBoosterData() =>
			m_laboratoryBoosterData;

		public static LogicBoosterData GetPetShopBoosterData() =>
			m_petShopBoosterData;

		public static LogicArrayList<LogicBoosterData> GetSpeedUpBoosters() =>
			m_speedUpBoosters;

		public static LogicArrayList<LogicBoosterData> GetUpgradeBoosters() =>
			m_upgradeBoosters;

		public static LogicGlobalData GetClientGlobalByName(string name, LogicData data) =>
			(LogicGlobalData)m_tables[(int)LogicDataType.CLIENT_GLOBAL].GetDataByName(name, data);

		public static LogicGlobalData GetGlobalByName(string name, LogicData data) =>
			(LogicGlobalData)m_tables[(int)LogicDataType.GLOBAL].GetDataByName(name, data);

		public static LogicBuildingClassData GetBuildingClassByName(string name, LogicData data) =>
			(LogicBuildingClassData)m_tables[(int)LogicDataType.BUILDING_CLASS].GetDataByName(name, data);

		public static LogicClientGlobals GetClientGlobals() =>
			(LogicClientGlobals)m_tables[(int)LogicDataType.CLIENT_GLOBAL];

		public static LogicGlobals GetGlobals() =>
			(LogicGlobals)m_tables[(int)LogicDataType.GLOBAL];

		public static LogicBuildingData GetAllianceCastleData() =>
			m_allianceCastleData;

		public static LogicBuildingData GetWorkerData() =>
			m_workerData;

		public static LogicBuildingData GetTownHallData() =>
			m_townHallData;

		public static LogicBuildingData GetTownHallVillage2Data() =>
			m_townHallVillage2Data;

		public static LogicResourceData GetDiamondsData() =>
			m_diamondsData;

		public static LogicResourceData GetGoldData() =>
			m_goldData;

		public static LogicResourceData GetElixirData() =>
			m_elixirData;

		/// <summary>Every troop, then every spell.</summary>
		public static LogicArrayList<LogicCombatItemData> GetAllCombatItems()
		{
			LogicArrayList<LogicCombatItemData> combatItems = new LogicArrayList<LogicCombatItemData>();

			foreach (LogicDataType dataType in new[] { LogicDataType.CHARACTER, LogicDataType.SPELL })
			{
				LogicDataTable table = GetTable(dataType);

				for (int i = 0; i < table.GetItemCount(); i++)
				{
					combatItems.Add((LogicCombatItemData)table.GetItemAt(i));
				}
			}

			return combatItems;
		}

		public static LogicCharacterData GetBarbarianData() =>
			m_barbarianData;

		public static LogicSpellData GetLightningData() =>
			m_lightningData;

		public static LogicResourceData GetDarkElixirData() =>
			m_darkElixirData;

		public static LogicResourceData GetGold2Data() =>
			m_gold2Data;

		public static LogicObstacleData GetDeployAreaMarker() =>
			m_deployAreaMarker;

		public static LogicResourceData GetElixir2Data() =>
			m_elixir2Data;

		public static LogicResourceData GetWarGoldData() =>
			m_warGoldData;

		public static LogicResourceData GetWarElixirData() =>
			m_warElixirData;

		public static LogicResourceData GetWarDarkElixirData() =>
			m_warDarkElixirData;

		public static LogicResourceData GetEventTokenData() =>
			m_eventTokenData;

		public static LogicResourceData GetSourElixirData() =>
			m_sourElixirData;

		public static LogicResourceData GetMedalsData() =>
			m_medalsData;

		public static LogicResourceData GetBankedGoldData() =>
			m_bankedGoldData;

		public static LogicResourceData GetBankedElixirData() =>
			m_bankedElixirData;

		public static LogicResourceData GetBankedDarkElixirData() =>
			m_bankedDarkElixirData;

		public static LogicResourceData GetBankedGold2Data() =>
			m_bankedGold2Data;

		public static LogicResourceData GetBankedElixir2Data() =>
			m_bankedElixir2Data;

		public static LogicResourceData GetCapitalResourceData() =>
			m_capitalResourceData;

		public static LogicResourceData GetClanEventResourceData() =>
			m_clanEventResourceData;

		public static LogicBuildingData GetCapitalHallData() =>
			m_capitalHallData;

		public static LogicBuildingData GetDistrictHallData() =>
			m_districtHallData;

		/// <summary>The house of a clan member in the Clan Capital.</summary>
		public static LogicBuildingData GetCapitalHouse() =>
			m_capitalHouse;

		public static LogicArrayList<LogicCombatItemData> GetAllCapitalCombatItems() =>
			m_allCapitalCombatItems;

		public static LogicBuildingPartLayoutData GetCapitalHousePartLayout() =>
			m_capitalHousePartLayout;

		public static LogicResourceData GetCapitalRewardData() =>
			m_capitalRewardData;

		public static bool IsOre(LogicData data) =>
			data == m_commonOreData || data == m_rareOreData || data == m_epicOreData;

		public static LogicResourceData GetCommonOreData() =>
			m_commonOreData;

		public static LogicResourceData GetRareOreData() =>
			m_rareOreData;

		public static LogicResourceData GetEpicOreData() =>
			m_epicOreData;

		/// <summary>The mission that opens the forge.</summary>
		public static LogicMissionData GetCapitalIntroMissionData() =>
			m_capitalIntroMissionData;

		public static LogicMissionData GetMedalEventIntroMissionData() =>
			m_medalEventIntroMissionData;

		public static LogicMissionData GetMedalEventOutroMissionData() =>
			m_medalEventOutroMissionData;

		public static LogicBuildingData GetClashoweenBuildingData() =>
			m_clashoweenBuildingData;

		public static LogicBuildingData GetVillagerApprenticeHQData() =>
			m_villagerApprenticeHQData;

		public static LogicDecoData GetClashoweenCompletionDeco() =>
			m_clashoweenCompletionDeco;
	}
}