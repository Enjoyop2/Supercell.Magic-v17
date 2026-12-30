using Supercell.Magic.Logic.Avatar;
using Supercell.Magic.Logic.Calendar;
using Supercell.Magic.Logic.Data;
using Supercell.Magic.Logic.GameObject.Component;
using Supercell.Magic.Logic.GameObject.Listener;
using Supercell.Magic.Logic.Helper;
using Supercell.Magic.Logic.Level;
using Supercell.Magic.Logic.Mode;
using Supercell.Magic.Logic.Time;
using Supercell.Magic.Logic.Unit;
using Supercell.Magic.Logic.Util;
using Supercell.Magic.Titan.Debug;
using Supercell.Magic.Titan.Json;
using Supercell.Magic.Titan.Math;
using Supercell.Magic.Titan.Util;

namespace Supercell.Magic.Logic.GameObject
{
	public sealed class LogicGameObjectManager
	{
		private readonly int m_villageType;
		private readonly int[] m_gameObjectIds;

		private LogicLevel m_level;
		private LogicUnitProduction m_unitProduction;
		private LogicUnitProduction m_spellProduction;
		private LogicUnitProduction m_siegeProduction;
		private LogicGameObjectManagerListener m_listener;
		private LogicRandom m_obstacleRespawnRandom;
		private LogicRandom m_tallGrassRespawnRandom;
		private readonly LogicComponentManager m_componentManager;
		private readonly LogicArrayList<LogicGameObject>[] m_gameObjects;
		private bool b_refundFlags;
		private bool b_value840; // The units of m_value824 have not been created yet.

		private readonly LogicArrayList<LogicBuilding> m_barracks;
		private readonly LogicArrayList<LogicBuilding> m_darkBarracks;
		private readonly LogicArrayList<LogicVillageObject> m_value576;
		private readonly LogicArrayList<LogicArrayList<LogicCharacter>> m_value608;
		private readonly LogicArrayList<LogicArrayList<LogicCharacter>> m_value624;
		private readonly LogicArrayList<LogicCharacter> m_value816; // The defenders of a district that stay for the next attack.
		private readonly LogicArrayList<int> m_value824; // The same units as they were saved: data, x, y, hitpoints and level of each.
		private readonly LogicArrayList<int> m_obstacleDiamondsReward;
		private readonly LogicArrayList<int> m_obstacleDiamondsRewardVillage2;

		private LogicBuilding m_allianceCastle;
		private LogicBuilding m_clockTower;
		private LogicArrayList<LogicBuilding> m_townHalls;
		private LogicBuilding m_laboratory;
		private LogicBuilding m_petShop;
		private LogicBuilding m_blacksmith;
		private LogicBuilding m_heroTavern;
		private LogicBuilding m_seasonalDefenseBuilding;
		private LogicBuilding m_spellForge;
		private LogicBuilding m_darkSpellForge;

		private LogicAlliancePortal m_alliancePortal;
		private LogicVillageObject m_lootCart;
		private LogicArrayList<LogicGameObject> m_value784;
		private LogicCharacter m_value848;
		private LogicVillageObject m_forge;
		private LogicVillageObject m_shipyard;
		private LogicVillageObject m_rowBoat;
		private LogicVillageObject m_clanGate;
		private LogicObstacleData m_bonusGemboxData;
		private LogicObstacleData m_specialObstacleData;

		private LogicRect m_playArea;

		private int i_secondsFromLastRespawn;
		private int i_secondsFromLastTallGrassRespawn;
		private int i_specialObstacleDropSecs;
		private int i_specialObstaclePeriodSecs;
		private int i_obstacleClearCounter;
		private int i_gemBoxDropSecs;
		private int i_gemBoxPeriodSecs;
		private int i_unitProductionCount;

		public LogicGameObjectManager(LogicLevel level, int villageType)
		{
			m_level = level;
			m_villageType = villageType;

			m_gameObjectIds = new int[LogicGameObject.GAMEOBJECT_TYPE_COUNT];
			m_gameObjects = new LogicArrayList<LogicGameObject>[LogicGameObject.GAMEOBJECT_TYPE_COUNT];

			for (int i = 0; i < LogicGameObject.GAMEOBJECT_TYPE_COUNT; i++)
			{
				m_gameObjects[i] = new LogicArrayList<LogicGameObject>(32);
			}

			m_obstacleDiamondsReward = new LogicArrayList<int>(20);
			m_obstacleDiamondsRewardVillage2 = new LogicArrayList<int>(20);

			for (int i = 0; i < 20; i++)
			{
				m_obstacleDiamondsReward.Add(0);
				m_obstacleDiamondsRewardVillage2.Add(0);
			}

			m_obstacleDiamondsReward[1] = 3;
			m_obstacleDiamondsReward[3] = 1;
			m_obstacleDiamondsReward[4] = 2;
			m_obstacleDiamondsReward[6] = 1;
			m_obstacleDiamondsReward[7] = 1;
			m_obstacleDiamondsReward[10] = 3;
			m_obstacleDiamondsReward[11] = 1;
			m_obstacleDiamondsReward[13] = 2;
			m_obstacleDiamondsReward[14] = 2;
			m_obstacleDiamondsReward[17] = 3;
			m_obstacleDiamondsReward[19] = 1;
			m_obstacleDiamondsRewardVillage2[17] = -1;
			m_obstacleDiamondsRewardVillage2[10] = -1;
			m_obstacleDiamondsRewardVillage2[11] = -1;
			m_obstacleDiamondsRewardVillage2[3] = 2;
			m_obstacleDiamondsRewardVillage2[4] = 1;
			m_obstacleDiamondsRewardVillage2[5] = 1;
			m_obstacleDiamondsRewardVillage2[6] = 1;
			m_obstacleDiamondsRewardVillage2[13] = -1;
			m_obstacleDiamondsRewardVillage2[19] = -1;

			m_townHalls = new LogicArrayList<LogicBuilding>();
			m_barracks = new LogicArrayList<LogicBuilding>();
			m_darkBarracks = new LogicArrayList<LogicBuilding>();
			m_value576 = new LogicArrayList<LogicVillageObject>();
			m_value608 = new LogicArrayList<LogicArrayList<LogicCharacter>>();
			m_value624 = new LogicArrayList<LogicArrayList<LogicCharacter>>();
			m_value816 = new LogicArrayList<LogicCharacter>();
			m_value824 = new LogicArrayList<int>();
			m_bonusGemboxData = LogicDataTables.GetObstacleByName("Bonus Gembox", null);
			m_componentManager = new LogicComponentManager(level);
			m_listener = new LogicGameObjectManagerListener();
			m_obstacleRespawnRandom = new LogicRandom();
			m_tallGrassRespawnRandom = new LogicRandom();

			m_unitProduction = new LogicUnitProduction(level, LogicCombatItemData.COMBAT_ITEM_TYPE_CHARACTER, m_villageType);
			m_spellProduction = new LogicUnitProduction(level, LogicCombatItemData.COMBAT_ITEM_TYPE_SPELL, m_villageType);
			m_siegeProduction = new LogicUnitProduction(level, LogicCombatItemData.COMBAT_ITEM_TYPE_SIEGE_MACHINE, m_villageType);
		}

		public void Destruct()
		{
			for (int i = 0; i < LogicGameObject.GAMEOBJECT_TYPE_COUNT; i++)
			{
				LogicArrayList<LogicGameObject> gameObjects = m_gameObjects[i];

				if (gameObjects != null)
				{
					for (int j = gameObjects.Size() - 1; j >= 0; j--)
					{
						gameObjects[j].Destruct();
						gameObjects.Remove(j);
					}

					m_gameObjects[i] = null;
				}
			}

			m_barracks.Clear();
			m_darkBarracks.Clear();
			m_value576.Clear();
			m_value608.Clear();
			m_value624.Clear();
			m_value816.Clear();
			m_value824.Clear();

			if (m_unitProduction != null)
			{
				m_unitProduction.Destruct();
				m_unitProduction = null;
			}

			if (m_spellProduction != null)
			{
				m_spellProduction.Destruct();
				m_spellProduction = null;
			}

			if (m_siegeProduction != null)
			{
				m_siegeProduction.Destruct();
				m_siegeProduction = null;
			}

			m_listener = null;
			m_obstacleRespawnRandom = null;
			m_tallGrassRespawnRandom = null;
			m_level = null;
			m_allianceCastle = null;
			m_clockTower = null;
			m_townHalls = null;
			m_laboratory = null;
			m_petShop = null;
			m_blacksmith = null;
			m_heroTavern = null;
			m_spellForge = null;
			m_darkSpellForge = null;
			m_lootCart = null;
			m_forge = null;
			m_shipyard = null;
			m_rowBoat = null;
			m_clanGate = null;
			m_bonusGemboxData = null;
			m_specialObstacleData = null;
		}

		public void Init(LogicLevel level, int villageType)
		{
			// SetAttackValues.
		}

		public void SetPlayArea(LogicRect playArea)
		{
			m_playArea = playArea;
		}

		/// <summary>
		///     Returns false for a building, trap or hero flag that stands outside of the village. It becomes an unplaced object instead.
		/// </summary>
		public bool AddGameObject(LogicGameObject gameObject, int globalId)
		{
			LogicGameObjectType gameObjectType = gameObject.GetGameObjectType();

			if (!gameObject.GetData().IsEnabledInVillageType(m_villageType))
			{
				Debugger.Error(string.Format("Invalid item in level for villageType {0} DataId: {1}", m_villageType, gameObject.GetData().GetGlobalID()));
			}

			// v17.360.13 LogicGameObjectManager::addGameObject (0x100B0243C)
			bool capitalLevel = m_level.GetValue1296() != null;

			if (capitalLevel != gameObject.IsCapitalObject() && !gameObject.IsHero())
			{
				Debugger.Error(string.Format(capitalLevel ? "Only capital items allowed in level. DataId: {0}" : "Tried to add capital item to level. DataId: {0}", gameObject.GetData().GetGlobalID()));
			}

			if (globalId == -1)
			{
				globalId = GenerateGameObjectGlobalID(gameObject);
			}
			else
			{
				int table = GlobalID.GetClassID(globalId);
				int idx = GlobalID.GetInstanceID(globalId);

				if (table - 500 != (int)gameObjectType)
				{
					Debugger.Error(string.Format("LogicGameObjectManager::addGameObject with global ID {0}, doesn't have right index", globalId));
				}

				if (GetGameObjectByID(globalId) != null)
				{
					Debugger.Error(string.Format("LogicGameObjectManager::addGameObject with global ID {0}, global ID already taken", globalId));
				}

				if (m_gameObjectIds[(int)gameObjectType] <= idx)
				{
					m_gameObjectIds[(int)gameObjectType] = idx + 1;
				}
			}

			gameObject.SetGlobalID(globalId);

			LogicRandom random = new LogicRandom(m_level.GetGameMode().GetStartTime() + globalId);
			random.Rand(0x7fffffff);
			random.Rand(0x7fffffff);
			random.Rand(0x7fffffff);
			gameObject.SetSeed(random.Rand(0x7fffffff));

			if (!IsInsideVillage(gameObject))
			{
				switch (gameObjectType)
				{
					case LogicGameObjectType.BUILDING:
						m_level.AddUnplacedBuilding(new LogicDataSlot(gameObject.GetData(), ((LogicBuilding)gameObject).GetUpgradeLevel()));
						return false;
					case LogicGameObjectType.TRAP:
						m_level.AddUnplacedBuilding(new LogicDataSlot(gameObject.GetData(), ((LogicTrap)gameObject).GetUpgradeLevel()));
						return false;
					case LogicGameObjectType.HERO_FLAG:
						m_level.AddUnplacedBuilding(new LogicDataSlot(gameObject.GetData(), 0));
						return false;
					case LogicGameObjectType.OBSTACLE when ((LogicObstacle)gameObject).IsShoveled():
					case LogicGameObjectType.DECO:
						gameObject.SetPositionXY(-1 << 9, -1 << 9, 0);
						break;
				}
			}

			if (gameObjectType == LogicGameObjectType.BUILDING)
			{
				LogicBuilding building = (LogicBuilding)gameObject;
				LogicBuildingData buildingData = building.GetBuildingData();

				if (buildingData.IsAllianceCastle())
				{
					m_allianceCastle = building;
				}

				if (buildingData.GetUnitProduction(0) >= 1)
				{
					if (!buildingData.IsForgesSpells())
					{
						if (buildingData.GetProducesUnitsOfType() == 1)
						{
							m_barracks.Add(building);
						}
						else if (buildingData.GetProducesUnitsOfType() == 2)
						{
							m_darkBarracks.Add(building);
						}
					}
				}

				if (buildingData.IsClockTower())
				{
					m_clockTower = building;
				}

				if (buildingData.IsTownHall() || buildingData.IsTownHallVillage2() || buildingData.IsOutpost())
				{
					SetTownHall(building.GetStage(), building);
				}

				if (buildingData.IsWorkerBuilding() || buildingData.IsTownHallVillage2() || buildingData.IsOutpost())
				{
					m_level.GetWorkerManagerById(m_villageType).AddWorker(building);
				}

				if (buildingData.IsLaboratory())
				{
					m_laboratory = building;
				}

				if (buildingData.IsPetShop())
				{
					m_petShop = building;
				}

				if (buildingData.IsBlacksmith())
				{
					m_blacksmith = building;
				}

				if (buildingData.IsSeasonalDefense())
				{
					m_seasonalDefenseBuilding = building;
				}

				if (buildingData.IsHeroTavern())
				{
					m_heroTavern = building;
				}

				if (buildingData.GetUnitProduction(0) >= 1)
				{
					i_unitProductionCount += 1;
				}

				if (buildingData.HasUpgradeTasks() && !building.IsMaxUpgradeLevel())
				{
					m_level.GetUpgradeTaskManager().AddTasks(building, LogicDataTables.GetUpgradeTaskTable());
				}

				if (buildingData.IsForgesSpells())
				{
					int unitsOfType = buildingData.GetProducesUnitsOfType();

					if (unitsOfType == 1)
					{
						m_darkSpellForge = building;
					}
					else
					{
						m_spellForge = building;
					}
				}
			}
			else if (gameObjectType == LogicGameObjectType.ALLIANCE_PORTAL)
			{
				m_alliancePortal = (LogicAlliancePortal)gameObject;
			}
			else if (gameObjectType == LogicGameObjectType.VILLAGE_OBJECT)
			{
				LogicVillageObject villageObject = (LogicVillageObject)gameObject;
				LogicVillageObjectData villageObjectData = villageObject.GetVillageObjectData();

				if (villageObjectData.IsShipyard())
				{
					m_shipyard = villageObject;
				}

				if (villageObjectData.IsRowBoat())
				{
					m_rowBoat = villageObject;
				}

				if (villageObjectData.IsClanGate())
				{
					m_clanGate = villageObject;
				}

				if (villageObjectData.IsLootCart())
				{
					m_lootCart = villageObject;
				}

				if (villageObjectData.IsForge())
				{
					m_forge = villageObject;
				}

				if (villageObjectData.GetGoToStage() >= 1)
				{
					while (m_value576.Size() <= villageObject.GetStage() + 1)
					{
						m_value576.Add(null);
					}

					m_value576[villageObject.GetStage()] = villageObject;
				}
			}

			m_gameObjects[(int)gameObject.GetGameObjectType()].Add(gameObject);

			if (m_level.GetVillageType() == m_villageType)
			{
				gameObject.GetTileMap().AddGameObject(gameObject);
				m_listener.AddGameObject(gameObject);
			}

			return true;
		}

		private bool IsInsideVillage(LogicGameObject gameObject)
		{
			if (m_villageType == 1 && m_level.IsBeforeBuilderBaseStages())
			{
				return true;
			}

			LogicGameObjectType type = gameObject.GetGameObjectType();

			if (type != LogicGameObjectType.BUILDING && type != LogicGameObjectType.TRAP && type != LogicGameObjectType.OBSTACLE &&
				type != LogicGameObjectType.DECO && type != LogicGameObjectType.COMPOUND_BUILDING && type != LogicGameObjectType.HERO_FLAG)
			{
				return true;
			}

			LogicRect area = m_playArea != null && (type == LogicGameObjectType.BUILDING || type == LogicGameObjectType.TRAP)
				? m_playArea
				: new LogicRect(0, 0, m_level.GetWidthInTiles(m_villageType), m_level.GetHeightInTiles(m_villageType));

			int x = gameObject.GetTileX();
			int y = gameObject.GetTileY();

			return area.IsInside(x, y) && area.IsInside(x + gameObject.GetWidthInTiles(), y + gameObject.GetHeightInTiles());
		}

		public void RemoveGameObject(LogicGameObject gameObject)
		{
			LogicArrayList<LogicGameObject> gameObjects = m_gameObjects[(int)gameObject.GetGameObjectType()];

			for (int i = 0; i < gameObjects.Size(); i++)
			{
				if (gameObjects[i].GetGlobalID() == gameObject.GetGlobalID())
				{
					LogicGameObject removedGameObject = gameObjects[i];

					gameObjects.Remove(i);
					DestructGameObject(removedGameObject);

					break;
				}
			}
		}

		public void DestructGameObject(LogicGameObject gameObject)
		{
			LogicGameObjectType gameObjectType = gameObject.GetGameObjectType();

			if (m_level.GetVillageType() == m_villageType)
			{
				gameObject.GetTileMap().RemoveGameObject(gameObject);
			}

			m_listener.RemoveGameObject(gameObject);

			for (int i = 0; i < m_townHalls.Size(); i++)
			{
				if (m_townHalls[i] == gameObject)
				{
					m_townHalls[i] = null;
				}
			}

			if (m_clockTower == gameObject)
			{
				m_clockTower = null;
			}

			if (gameObjectType == LogicGameObjectType.BUILDING)
			{
				LogicBuildingData buildingData = ((LogicBuilding)gameObject).GetBuildingData();

				if (buildingData.IsWorkerBuilding() || buildingData.IsTownHallVillage2() || buildingData.IsOutpost())
				{
					m_level.GetWorkerManagerById(m_villageType).RemoveWorker(gameObject);
				}

				if (buildingData.HasUpgradeTasks())
				{
					m_level.GetUpgradeTaskManager().RemoveTasks(gameObject);
				}

				if (buildingData.GetUnitProduction(0) > 0)
				{
					i_unitProductionCount -= 1;

					if (!buildingData.IsForgesSpells())
					{
						if (buildingData.GetProducesUnitsOfType() == 1)
						{
							for (int i = 0; i < m_barracks.Size(); i++)
							{
								if (m_barracks[i] == gameObject)
								{
									m_barracks.Remove(i);
									break;
								}
							}
						}
						else if (buildingData.GetProducesUnitsOfType() == 2)
						{
							for (int i = 0; i < m_darkBarracks.Size(); i++)
							{
								if (m_darkBarracks[i] == gameObject)
								{
									m_darkBarracks.Remove(i);
									break;
								}
							}
						}
					}
				}
			}

			if (m_allianceCastle == gameObject)
			{
				m_allianceCastle = null;
			}

			if (m_petShop == gameObject)
			{
				m_petShop = null;
			}

			if (m_blacksmith == gameObject)
			{
				m_blacksmith = null;
			}

			if (m_seasonalDefenseBuilding == gameObject)
			{
				m_seasonalDefenseBuilding = null;
			}

			if (m_heroTavern == gameObject)
			{
				m_heroTavern = null;
			}

			if (m_laboratory == gameObject)
			{
				m_laboratory = null;
			}

			if (m_spellForge == gameObject)
			{
				m_spellForge = null;
			}

			if (m_darkSpellForge == gameObject)
			{
				m_darkSpellForge = null;
			}

			if (gameObjectType == LogicGameObjectType.VILLAGE_OBJECT && ((LogicVillageObject)gameObject).GetVillageObjectData().GetGoToStage() >= 1)
			{
				m_value576[gameObject.GetStage()] = null;
			}

			gameObject.Destruct();

			RemoveGameObjectReferences(gameObject);
		}

		/// <summary>National flags left the game. The owner gets back what they cost.</summary>
		public void RefundFlags()
		{
			// v17.360.13 LogicGameObjectManager::refundFlags (0x100B0A6B8)
			if (b_refundFlags && m_level.GetState() == 1)
			{
				LogicArrayList<LogicGameObject> decos = m_gameObjects[(int)LogicGameObjectType.DECO];
				LogicClientAvatar homeOwnerAvatar = (LogicClientAvatar)m_level.GetHomeOwnerAvatar();

				for (int i = decos.Size() - 1; i >= 0; i--)
				{
					LogicDecoData data = ((LogicDeco)decos[i]).GetDecoData();

					if (!data.IsNationalFlag())
					{
						continue;
					}

					RemoveGameObject(decos[i]);

					LogicResourceData resource = data.GetBuildResource();
					int cost = data.GetBuildCost();

					if (resource == null || cost < 1)
					{
						continue;
					}

					if (resource.IsPremiumCurrency())
					{
						homeOwnerAvatar.SetDiamonds(homeOwnerAvatar.GetDiamonds() + cost);
						homeOwnerAvatar.SetFreeDiamonds(homeOwnerAvatar.GetFreeDiamonds() + cost);
						homeOwnerAvatar.GetChangeListener().FreeDiamondsAdded(cost, 14);
					}
					else
					{
						int count = homeOwnerAvatar.GetResourceCount(resource) + cost;

						homeOwnerAvatar.SetResourceCount(resource, count);
						homeOwnerAvatar.GetChangeListener().CommodityCountChanged(0, resource, count);
					}
				}
			}

			b_refundFlags = false;
		}

		/// <summary>A home has one barracks of each kind. Of several, the best one stays.</summary>
		public void RemoveExtraBarracks()
		{
			// v17.360.13 LogicGameObjectManager::removeExtraBarracks (0x100B0A968)
			foreach (LogicArrayList<LogicBuilding> barracks in new[] { m_barracks, m_darkBarracks })
			{
				if (barracks.Size() < 2)
				{
					continue;
				}

				LogicBuilding best = barracks[barracks.Size() - 1];

				for (int i = barracks.Size() - 2; i >= 0; i--)
				{
					LogicBuilding other = barracks[i];
					LogicBuilding removed = other;

					if (other.GetUpgradeLevel() > best.GetUpgradeLevel() ||
						other.GetUpgradeLevel() == best.GetUpgradeLevel() &&
						(!best.IsUpgrading() || other.IsUpgrading() && other.GetRemainingConstructionTime() <= best.GetRemainingConstructionTime()))
					{
						removed = best;
						best = other;
					}

					RemoveGameObject(removed);
				}

				m_level.GetHomeOwnerAvatar().SetProductionBuildingLevel(best);
			}
		}

		/// <summary>A war base needs more than four buildings and the Clan Castle on it. v17.360.13 LogicGameObjectManager::isWarLayoutValid (0x100B05294).</summary>
		public bool IsWarLayoutValid()
		{
			int warLayout = m_level.GetWarLayout();

			return LogicGamePlayUtil.IsValidLayoutWar(m_level, m_villageType, warLayout) > 4 && m_allianceCastle != null &&
				   LogicGamePlayUtil.IsInGameArea(m_level, m_allianceCastle, m_allianceCastle.GetPositionLayout(warLayout, false));
		}

		public bool IsLayoutValidForLegends(int layoutId)
		{
			// v17.360.13 LogicGameObjectManager::isLayoutValidForLegends (0x100B09CF8)
			return LogicGamePlayUtil.IsValidLayoutWar(m_level, m_villageType, layoutId) >= LogicDataTables.GetGlobals().GetMinBuildingsForValidLegendLayout();
		}

		private void RemoveGameObjectReferences(LogicGameObject gameObject)
		{
			if (gameObject.GetGameObjectType() == LogicGameObjectType.CHARACTER)
			{
				int persistedIndex = m_value816.IndexOf((LogicCharacter)gameObject);

				if (persistedIndex != -1)
				{
					m_value816.Remove(persistedIndex);
				}

				for (int i = 0; i < 2; i++)
				{
					LogicArrayList<LogicArrayList<LogicCharacter>> recalledUnitLists = GetRecalledUnitLists(i == 1);

					for (int j = 0; j < recalledUnitLists.Size(); j++)
					{
						int index = recalledUnitLists[j].IndexOf((LogicCharacter)gameObject);

						if (index != -1)
						{
							recalledUnitLists[j].Remove(index);
						}
					}
				}
			}

			for (int i = 0; i < LogicGameObject.GAMEOBJECT_TYPE_COUNT; i++)
			{
				LogicArrayList<LogicGameObject> gameObjects = m_gameObjects[i];

				for (int j = 0; j < gameObjects.Size(); j++)
				{
					gameObjects[j].RemoveGameObjectReferences(gameObject);
				}
			}

			for (int i = 0; i < 2; i++)
			{
				m_level.GetWorkerManagerById(i).RemoveGameObjectReference(gameObject);
			}

			m_componentManager.RemoveGameObjectReferences(gameObject);

			if (m_lootCart == gameObject)
			{
				m_lootCart = null;
			}

			if (m_value848 == gameObject)
			{
				m_value848 = null;
			}
		}

		public int GenerateGameObjectGlobalID(LogicGameObject gameObject)
		{
			LogicGameObjectType type = gameObject.GetGameObjectType();

			if ((int)type >= LogicGameObject.GAMEOBJECT_TYPE_COUNT)
			{
				Debugger.Error("LogicGameObjectManager::generateGameObjectGlobalID(). Index is out of bounds.");
			}

			return GlobalID.CreateGlobalID((int)type + 500, m_gameObjectIds[(int)type]++);
		}

		public LogicArrayList<LogicGameObject> GetGameObjects(LogicGameObjectType index)
		{
			return m_gameObjects[(int)index];
		}

		public LogicGameObject GetGameObjectByID(int globalId)
		{
			int gameObjectType = GlobalID.GetClassID(globalId) - 500;

			if (gameObjectType < 0 || gameObjectType >= m_gameObjects.Length)
			{
				return null;
			}

			LogicArrayList<LogicGameObject> gameObjects = m_gameObjects[gameObjectType];

			for (int i = 0, cnt = gameObjects.Size(); i < cnt; i++)
			{
				LogicGameObject gameObject = gameObjects[i];

				if (gameObject.GetGlobalID() == globalId)
				{
					return gameObject;
				}
			}

			return null;
		}

		public LogicGameObject GetGameObjectByIndex(int idx)
		{
			for (int i = 0, sum = 0; i < LogicGameObject.GAMEOBJECT_TYPE_COUNT; i++)
			{
				LogicArrayList<LogicGameObject> gameObjects = m_gameObjects[i];

				if (sum + gameObjects.Size() > idx)
				{
					return gameObjects[idx - sum];
				}

				sum += gameObjects.Size();
			}

			return null;
		}

		public int GetNumGameObjects()
		{
			int count = 0;

			for (int i = 0; i < LogicGameObject.GAMEOBJECT_TYPE_COUNT; i++)
			{
				count += m_gameObjects[i].Size();
			}

			return count;
		}

		public LogicGameObject GetFirstGameObjectByData(LogicData data)
		{
			LogicGameObjectType gameObjectType = LogicGameObjectFactory.GetGameObjectType(data.GetDataType());

			if (gameObjectType != (LogicGameObjectType)(-1))
			{
				LogicArrayList<LogicGameObject> gameObjects = m_gameObjects[(int)gameObjectType];

				for (int i = 0; i < gameObjects.Size(); i++)
				{
					if (gameObjects[i].GetData() == data)
					{
						return gameObjects[i];
					}
				}
			}

			return null;
		}

		/// <summary>The number of objects with the same data that come before this one, or -1. v17.360.13 LogicGameObjectManager::getGameObjectIndex (0x100B03FC8).</summary>
		public int GetGameObjectIndex(LogicGameObject gameObject)
		{
			LogicArrayList<LogicGameObject> gameObjects = m_gameObjects[(int)gameObject.GetGameObjectType()];
			int index = 0;

			for (int i = 0; i < gameObjects.Size(); i++)
			{
				if (gameObjects[i] == gameObject)
				{
					return index;
				}

				if (gameObjects[i].GetData() == gameObject.GetData())
				{
					index += 1;
				}
			}

			return -1;
		}

		/// <summary>Counts the objects on one stage, or on all of them for stage -1.</summary>
		public int GetGameObjectCountByData(LogicData data, int stage = -1)
		{
			int cnt = 0;

			for (int i = 0; i < LogicGameObject.GAMEOBJECT_TYPE_COUNT; i++)
			{
				LogicArrayList<LogicGameObject> gameObjects = m_gameObjects[i];

				if (gameObjects.Size() > 0)
				{
					if (gameObjects[0].GetData().GetDataType() == data.GetDataType())
					{
						for (int j = 0; j < gameObjects.Size(); j++)
						{
							LogicGameObject gameObject = gameObjects[j];

							if (gameObject.GetData() == data && (stage == -1 || gameObject.GetStage() == stage))
							{
								++cnt;
							}
						}
					}
				}
			}

			return cnt;
		}

		/// <summary>The buildings of this data that have a place in the layout.</summary>
		public int GetBuildingTypeCountByLayout(LogicData data, int layoutId)
		{
			LogicArrayList<LogicGameObject> buildings = m_gameObjects[(int)LogicGameObjectType.BUILDING];
			int count = 0;

			for (int i = 0; i < buildings.Size(); i++)
			{
				if (buildings[i].GetData() == data)
				{
					LogicVector2 position = buildings[i].GetLayoutComponent().GetPositionLayout(layoutId);

					if (position.m_x != -1 && position.m_y != -1)
					{
						count += 1;
					}
				}
			}

			return count;
		}

		public int GetGearUpBuildingCount()
		{
			// v17.360.13 LogicGameObjectManager::getTotalGearedUpBuildingCount (0x100B08E9C)
			return GetGearUpBuildingCount(null);
		}

		/// <summary>Counts the geared up buildings of one kind, or of all kinds without data. A merged building keeps the ones it was made of.</summary>
		public int GetGearUpBuildingCount(LogicBuildingData data)
		{
			LogicArrayList<LogicGameObject> gameObjects = m_gameObjects[(int)LogicGameObjectType.BUILDING];
			int cnt = 0;

			for (int i = 0; i < gameObjects.Size(); i++)
			{
				LogicBuilding building = (LogicBuilding)gameObjects[i];

				if ((data == null || building.GetData() == data) && (building.GetGearLevel() > 0 || building.IsGearing()))
				{
					cnt += 1;
				}
				else
				{
					LogicMergeRequirement mergeRequirement = building.GetBuildingData().GetMergeRequirements(0);

					for (int j = 0; mergeRequirement != null && j < mergeRequirement.Buildings.Size(); j++)
					{
						cnt += (data == null || mergeRequirement.Buildings[j] == data) && mergeRequirement.GearUpLevels[j] != 0 ? 1 : 0;
					}
				}
			}

			return cnt;
		}

		public int GetTallGrassCount()
		{
			LogicArrayList<LogicGameObject> gameObjects = m_gameObjects[(int)LogicGameObjectType.OBSTACLE];
			int count = 0;

			for (int i = 0; i < gameObjects.Size(); i++)
			{
				LogicObstacle obstacle = (LogicObstacle)gameObjects[i];

				if (obstacle.GetObstacleData().IsTallGrass())
				{
					++count;
				}
			}

			return count;
		}

		public int GetHighestBuildingLevel(LogicBuildingData data)
		{
			return GetHighestBuildingLevel(data, true);
		}

		public int GetBarrackCount()
		{
			if (m_barracks != null)
			{
				return m_barracks.Size();
			}

			return 0;
		}

		public int GetDarkBarrackCount()
		{
			if (m_darkBarracks != null)
			{
				return m_darkBarracks.Size();
			}

			return 0;
		}

		public LogicGameObject GetBarrack(int idx)
		{
			return m_barracks[idx];
		}

		public LogicGameObject GetDarkBarrack(int idx)
		{
			return m_darkBarracks[idx];
		}

		public int GetHighestBuildingLevel(LogicBuildingData data, bool completeProduction)
		{
			LogicArrayList<LogicGameObject> gameObjects = m_gameObjects[(int)LogicGameObjectType.BUILDING];
			int maxLevel = -1;

			for (int i = 0; i < gameObjects.Size(); i++)
			{
				if (gameObjects[i].GetData() == data)
				{
					LogicBuilding building = (LogicBuilding)gameObjects[i];

					if (building.IsConstructing())
					{
						if (!building.IsUpgrading())
						{
							continue;
						}
					}

					if (!building.IsLocked())
					{
						int upgLevel = building.GetUpgradeLevel();

						if (completeProduction && building.IsConstructing())
						{
							++upgLevel;
						}

						maxLevel = LogicMath.Max(maxLevel, upgLevel);
					}
				}
			}

			return maxLevel;
		}

		public LogicBuilding GetHighestBuilding(LogicBuildingData data)
		{
			LogicArrayList<LogicGameObject> gameObjects = m_gameObjects[(int)LogicGameObjectType.BUILDING];
			LogicBuilding highestBuilding = null;

			for (int i = 0; i < gameObjects.Size(); i++)
			{
				if (gameObjects[i].GetData() == data)
				{
					LogicBuilding building = (LogicBuilding)gameObjects[i];

					if (building.IsConstructing())
					{
						if (!building.IsUpgrading())
						{
							continue;
						}
					}

					if (!building.IsLocked())
					{
						int upgLevel = building.GetUpgradeLevel();

						if (highestBuilding != null)
						{
							if (upgLevel > highestBuilding.GetUpgradeLevel())
							{
								highestBuilding = building;
							}
						}
						else
						{
							highestBuilding = building;
						}
					}
				}
			}

			return highestBuilding;
		}

		public LogicComponentManager GetComponentManager()
		{
			return m_componentManager;
		}

		/// <summary>The town hall, the Builder Hall or, on a later Builder Base stage, the outpost.</summary>
		public LogicBuilding GetTownHall(int stage = 0)
		{
			return stage < m_townHalls.Size() ? m_townHalls[stage] : null;
		}

		private void SetTownHall(int stage, LogicBuilding building)
		{
			while (m_townHalls.Size() <= stage)
			{
				m_townHalls.Add(null);
			}

			m_townHalls[stage] = building;
		}

		/// <summary>The queue for a combat item type. Heroes and pets have none.</summary>
		public LogicUnitProduction GetUnitProduction(int combatItemType)
		{
			switch (combatItemType)
			{
				case LogicCombatItemData.COMBAT_ITEM_TYPE_CHARACTER:
					return m_unitProduction;
				case LogicCombatItemData.COMBAT_ITEM_TYPE_SPELL:
					return m_spellProduction;
				case LogicCombatItemData.COMBAT_ITEM_TYPE_SIEGE_MACHINE:
					return m_siegeProduction;
				default:
					return null;
			}
		}

		/// <summary>
		///     Moves a finished unit of an old barracks into a camp. The biggest unit that fits goes first, whichever barracks made it.
		///     v17.360.13 LogicGameObjectManager::unitFinished (0x100B0A080)
		/// </summary>
		public bool UnitFinished(LogicUnitProductionComponent component)
		{
			LogicAvatar homeOwnerAvatar = m_level.GetHomeOwnerAvatar();
			int productionType = component.GetProductionType();
			int freeHousing = m_componentManager.GetTotalMaxHousing(productionType) - homeOwnerAvatar.GetCombatItemTotalCapacity(productionType);

			LogicArrayList<LogicComponent> components = m_componentManager.GetComponents(LogicComponentType.UNIT_PRODUCTION);
			LogicUnitProductionComponent finished = null;
			LogicCombatItemData data = null;

			for (int i = 0; i < components.Size(); i++)
			{
				LogicUnitProductionComponent other = (LogicUnitProductionComponent)components[i];
				LogicCombatItemData unit = other.GetCurrentlyTrainedUnit();

				if (other.GetProductionType() == productionType && unit != null && other.GetRemainingMS() <= 0 &&
					unit.GetHousingSpace() <= freeHousing && (data == null || unit.GetHousingSpace() > data.GetHousingSpace()))
				{
					finished = other;
					data = unit;
				}
			}

			if (finished == null)
			{
				return false;
			}

			LogicComponentFilter filter = new LogicComponentFilter();
			filter.SetComponentType(LogicComponentType.UNIT_STORAGE);

			LogicGameObject parent = finished.GetParent();

			while (m_componentManager.GetClosestComponent(parent.GetX(), parent.GetY(), filter) is LogicUnitStorageComponent storage)
			{
				if (storage.CanAddUnit(data))
				{
					homeOwnerAvatar.CommodityCountChangeHelper(0, data, 1);
					storage.AddUnit(data);
					finished.StartProducingNextUnit();
					return true;
				}

				filter.AddIgnoreObject(storage.GetParent());
			}

			return false;
		}

		/// <summary>Puts a unit that needs no training into the camp next to the building that makes such units.</summary>
		public void UnitFinished(LogicCombatItemData data, LogicBuilding building)
		{
			// v17.360.13 LogicGameObjectManager::unitFinished (0x100B0A394)
			LogicComponentFilter filter = new LogicComponentFilter();
			filter.SetComponentType(LogicComponentType.UNIT_STORAGE);

			while (m_componentManager.GetClosestComponent(building.GetX(), building.GetY(), filter) is LogicUnitStorageComponent storage)
			{
				if (storage.CanAddUnit(data))
				{
					storage.AddUnit(data);
					break;
				}

				filter.AddIgnoreObject(storage.GetParent());
			}

			filter.Destruct();
		}

		public LogicUnitProduction GetSpellProduction()
		{
			return m_spellProduction;
		}

		public LogicUnitProduction GetUnitProduction()
		{
			return m_unitProduction;
		}

		public LogicVillageObject GetLootCart()
		{
			return m_lootCart;
		}

		public LogicVillageObject GetForge()
		{
			return m_forge;
		}

		public void GetChecksum(ChecksumHelper checksum, bool includeGameObjects)
		{
			checksum.StartObject("LogicGameObjectManager");
			checksum.WriteValue("numGameObjects", GetNumGameObjects());

			if (includeGameObjects)
			{
				for (int i = 0; i < LogicGameObject.GAMEOBJECT_TYPE_COUNT; i++)
				{
					checksum.StartArray("type" + i);

					for (int j = 0; j < m_gameObjects[i].Size(); j++)
					{
						m_gameObjects[i][j].GetChecksum(checksum, true);
					}

					checksum.EndArray();
				}
			}
			else
			{
				checksum.StartArray("type0");

				LogicArrayList<LogicGameObject> gameObjects = m_gameObjects[(int)LogicGameObjectType.BUILDING];

				for (int i = 0; i < gameObjects.Size(); i++)
				{
					gameObjects[i].GetChecksum(checksum, false);
				}

				checksum.EndArray();
			}

			checksum.EndObject();
		}

		public LogicGameObjectManagerListener GetListener()
		{
			return m_listener;
		}

		public void SetListener(LogicGameObjectManagerListener listener)
		{
			m_listener = listener;
		}

		public void Village2TownHallFixed()
		{
			LogicArrayList<LogicGameObject> gameObjects = m_gameObjects[(int)LogicGameObjectType.BUILDING];

			for (int i = 0; i < gameObjects.Size(); i++)
			{
				LogicBuilding building = (LogicBuilding)gameObjects[i];

				if (building.IsLocked())
				{
					if (building.GetBuildingData().GetRequiredTownHallLevel(0) <= 1)
					{
						building.FinishConstruction(true, true);

						LogicVillage2UnitComponent village2UnitComponent = building.GetVillage2UnitComponent();

						if (village2UnitComponent != null)
						{
							village2UnitComponent.SetUnitType(LogicDataTables.GetGlobals().GetVillage2StartUnitData());
						}
					}
				}
			}
		}

		/// <summary>Adds the missing village objects of every open stage.</summary>
		public void AddVillageObjects()
		{
			// v17.360.13 LogicGameObjectManager::addVillageObjects (0x100B09D38)
			if (m_level.GetValue1296() != null)
			{
				return;
			}

			LogicDataTable dataTable = LogicDataTables.GetTable(LogicDataType.VILLAGE_OBJECT);

			for (int i = 0; i < dataTable.GetItemCount(); i++)
			{
				LogicVillageObjectData data = (LogicVillageObjectData)dataTable.GetItemAt(i);

				if (!data.IsEnabledInVillageType(m_villageType) || data.IsDisabled())
				{
					continue;
				}

				for (int stage = 0, maxStage = m_level.GetMaxUnlockedStage(m_villageType); stage <= maxStage; stage++)
				{
					if (data.IsEnabledOnStage(stage) && GetGameObjectCountByData(data, stage) == 0)
					{
						LogicGameObject villageObject = LogicGameObjectFactory.CreateGameObject(data, m_level, m_villageType, stage);
						villageObject.SetInitialPosition((data.GetTileX100() << 9) / 100, (data.GetTileY100() << 9) / 100);
						AddGameObject(villageObject, -1);
					}
				}
			}
		}

		public void LoadingFinished()
		{
			RespawnObstacles();

			LogicArrayList<LogicGameObject> buildings = m_gameObjects[(int)LogicGameObjectType.BUILDING];

			for (int i = 0; i < buildings.Size(); i++)
			{
				buildings[i].LoadingFinished();
			}

			LogicArrayList<LogicGameObject> obstacles = m_gameObjects[(int)LogicGameObjectType.OBSTACLE];

			for (int i = 0; i < obstacles.Size(); i++)
			{
				obstacles[i].LoadingFinished();
			}

			LogicArrayList<LogicGameObject> traps = m_gameObjects[(int)LogicGameObjectType.TRAP];

			for (int i = 0; i < traps.Size(); i++)
			{
				traps[i].LoadingFinished();
			}

			LogicArrayList<LogicGameObject> decos = m_gameObjects[(int)LogicGameObjectType.DECO];

			for (int i = 0; i < decos.Size(); i++)
			{
				decos[i].LoadingFinished();
			}

			LogicArrayList<LogicGameObject> heroFlags = m_gameObjects[(int)LogicGameObjectType.HERO_FLAG];

			for (int i = 0; i < heroFlags.Size(); i++)
			{
				heroFlags[i].LoadingFinished();
			}

			LogicArrayList<LogicGameObject> villageObjects = m_gameObjects[(int)LogicGameObjectType.VILLAGE_OBJECT];

			for (int i = 0; i < villageObjects.Size(); i++)
			{
				villageObjects[i].LoadingFinished();
			}

			LogicArrayList<LogicGameObject> spells = m_gameObjects[(int)LogicGameObjectType.SPELL];

			for (int i = 0; i < spells.Size(); i++)
			{
				spells[i].LoadingFinished();
			}

			m_unitProduction.LoadingFinished();
			m_spellProduction.LoadingFinished();
			m_siegeProduction.LoadingFinished();
		}

		public void FastForwardTime(int secs)
		{
			i_secondsFromLastRespawn += secs;
			i_secondsFromLastTallGrassRespawn += secs;
			i_gemBoxDropSecs -= secs;
			i_specialObstacleDropSecs -= secs;

			if (secs > 0)
			{
				int secsSinceLastMaintenance = m_level.GetGameMode().GetSecondsSinceLastMaintenance();
				int offlineServerTime = -1;

				if (secsSinceLastMaintenance > 0)
				{
					offlineServerTime = secs - secsSinceLastMaintenance;
				}

				int idx = 0;
				int passTimestamp = m_level.GetGameMode().GetCurrentTime() - secs;

				do
				{
					bool stopBoost;

					int maxFastForwardTime = secs;
					int fastForwardTime = 1;

					if (idx == 999)
					{
						Debugger.Warning("LogicGameObjectManager::fastForwardTime - Pass limit reached");
					}
					else
					{
						for (int i = 0; i < LogicGameObject.GAMEOBJECT_TYPE_COUNT; i++)
						{
							LogicArrayList<LogicGameObject> gameObjects = m_gameObjects[i];

							for (int j = 0; j < gameObjects.Size(); j++)
							{
								int tmp = gameObjects[j].GetMaxFastForwardTime();

								if (tmp >= 0)
								{
									maxFastForwardTime = LogicMath.Min(maxFastForwardTime, tmp);
								}
							}
						}

						int maxEventFastForwardTime = m_level.GetCalendar().GetFastForwardHelper().GetMaxFastForwardTime();

						if (maxEventFastForwardTime > 0)
						{
							maxFastForwardTime = LogicMath.Min(maxFastForwardTime, maxEventFastForwardTime);
						}
					}

					if (offlineServerTime < 1)
					{
						stopBoost = false;

						if (offlineServerTime == 0)
						{
							stopBoost = true;
							offlineServerTime = -1;
						}
					}
					else
					{
						maxFastForwardTime = LogicMath.Min(maxFastForwardTime, offlineServerTime);
						offlineServerTime -= maxFastForwardTime;
						stopBoost = false;
					}

					if (maxFastForwardTime > 0)
					{
						fastForwardTime = maxFastForwardTime;
					}

					if (fastForwardTime > secs)
					{
						fastForwardTime = secs;
					}

					if (m_villageType == 0 && m_level.GetHomeOwnerAvatar().IsClientAvatar())
					{
						LogicClientAvatar homeOwnerAvatar = (LogicClientAvatar)m_level.GetHomeOwnerAvatar();

						if (stopBoost)
						{
							int threshold = LogicDataTables.GetGlobals().GetPauseBoostsThresholdSeconds();
							bool pauseMaxArmy = threshold == 0 || homeOwnerAvatar.GetMaxArmyRemainingSeconds() < threshold;
							bool pauseHeroPotion = threshold == 0 || homeOwnerAvatar.GetHeroPotionRemainingSeconds() < threshold;

							// Before the first pass the end of a timer is still a sub tick of the last session.
							if (pauseMaxArmy)
							{
								if (idx == 0)
								{
									homeOwnerAvatar.FastForwardMaxArmyTimerSeconds(0, passTimestamp);
								}

								homeOwnerAvatar.PauseMaxArmyTimer();
							}

							if (pauseHeroPotion)
							{
								if (idx == 0)
								{
									homeOwnerAvatar.FastForwardHeroPotionTimerSeconds(0, passTimestamp);
								}

								homeOwnerAvatar.PauseHeroPotionTimer();
							}
						}

						homeOwnerAvatar.FastForwardMaxArmyTimerSeconds(fastForwardTime, passTimestamp);
						homeOwnerAvatar.FastForwardHeroPotionTimerSeconds(fastForwardTime, passTimestamp);
						homeOwnerAvatar.FastForwardStarBonusMultiplierTimerSeconds(fastForwardTime, passTimestamp);
					}

					if (m_villageType == 0)
					{
						m_level.GetForge().FastForwardTime(fastForwardTime);
					}

					for (int i = 0; i < LogicGameObject.GAMEOBJECT_TYPE_COUNT; i++)
					{
						LogicArrayList<LogicGameObject> gameObjects = m_gameObjects[i];

						for (int j = 0; j < gameObjects.Size(); j++)
						{
							LogicGameObject gameObject = gameObjects[j];

							if (stopBoost)
							{
								gameObject.StopBoost();
							}

							gameObjects[j].FastForwardTime(fastForwardTime);
						}
					}

					LogicArrayList<LogicGameObject> buildings = m_gameObjects[(int)LogicGameObjectType.BUILDING];

					for (int i = 0; i < buildings.Size(); i++)
					{
						buildings[i].FastForwardBoost(fastForwardTime);
					}

					if (stopBoost)
					{
						m_unitProduction.StopBoost();
						m_spellProduction.StopBoost();
						m_siegeProduction.StopBoost();
					}

					m_unitProduction.FastForwardTime(fastForwardTime);
					m_spellProduction.FastForwardTime(fastForwardTime);
					m_siegeProduction.FastForwardTime(fastForwardTime);

					m_level.GetCalendar().GetFastForwardHelper().FastForwardTime(fastForwardTime);

					if (idx++ > 998)
					{
						break;
					}

					passTimestamp += fastForwardTime;
					secs -= fastForwardTime;
				} while (secs > 0);
			}

			RespawnObstacles();
		}

		public int IncreaseObstacleClearCounter(int lootMultiplier)
		{
			i_obstacleClearCounter = (i_obstacleClearCounter + 1) % m_obstacleDiamondsReward.Size();
			int diamondsReward = m_obstacleDiamondsReward[i_obstacleClearCounter];

			if (lootMultiplier >= 2)
			{
				diamondsReward = m_obstacleDiamondsRewardVillage2[i_obstacleClearCounter] + lootMultiplier * diamondsReward;
			}

			return diamondsReward;
		}

		public void GenerateNextGemboxDropTime(bool clamp)
		{
			int random = m_obstacleRespawnRandom.Rand(m_bonusGemboxData.GetAppearancePeriodHours());
			int timeToGemboxDrop = i_gemBoxPeriodSecs + 3600 * random;

			if (clamp)
			{
				int minTime = 3600 * m_bonusGemboxData.GetMinRespawnTimeHours();

				if (timeToGemboxDrop < minTime)
				{
					timeToGemboxDrop = minTime;
				}
			}

			i_gemBoxDropSecs = timeToGemboxDrop;
			i_gemBoxPeriodSecs = 3600 * (m_bonusGemboxData.GetAppearancePeriodHours() - random);
		}

		public void RespawnObstacles()
		{
			int villageType = m_level.GetVillageType();
			int matchType = m_level.GetMatchType();

			if (m_level.GetValue1296() == null && villageType == m_villageType && matchType != 3 && matchType != 7)
			{
				if (villageType == 0 && matchType == 0)
				{
					if (m_level.GetMatchType() == 0)
					{
						Village1RespawnObstacle();

						if (m_bonusGemboxData != null && i_gemBoxDropSecs <= 0 && m_bonusGemboxData.GetLootCount() > 0)
						{
							CreateSpecialObstacle(m_bonusGemboxData, true);
							GenerateNextGemboxDropTime(true);
						}

						if (m_specialObstacleData != null && i_specialObstacleDropSecs <= 0 && m_specialObstacleData.GetLootCount() > 0)
						{
							CreateSpecialObstacle(m_specialObstacleData, false);

							int rnd = m_obstacleRespawnRandom.Rand(m_specialObstacleData.GetAppearancePeriodHours());

							i_specialObstacleDropSecs = 3600 * rnd + i_specialObstaclePeriodSecs;
							i_specialObstaclePeriodSecs = 3600 * (m_specialObstacleData.GetAppearancePeriodHours() - rnd);
						}
					}
				}
				else if (villageType == 1 && matchType != 5)
				{
					Village2RespawnObstacles();
				}
			}
		}

		public void Village1RespawnObstacle()
		{
			if (m_villageType == 0 && m_level.GetVillageType() == 0)
			{
				int obstacleRespawnTime = LogicDataTables.GetGlobals().GetObstacleRespawnSecs();
				int obstacleMaxCount = LogicDataTables.GetGlobals().GetObstacleMaxCount();

				int tombStoneCount = m_level.GetTombStoneCnt();
				int tallGrassCount = m_level.GetTallgrassCnt();

				if (i_secondsFromLastRespawn > obstacleRespawnTime)
				{
					int ignoreCount = tombStoneCount + tallGrassCount;

					do
					{
						int count = m_gameObjects[(int)LogicGameObjectType.OBSTACLE].Size() - ignoreCount;

						if (count >= obstacleMaxCount)
						{
							i_secondsFromLastRespawn = 0;
							break;
						}

						Village1CreateObstacle();
						i_secondsFromLastRespawn -= obstacleRespawnTime;
					} while (i_secondsFromLastRespawn > obstacleRespawnTime);
				}
			}
		}

		public void Village2RespawnObstacles()
		{
			if (m_villageType == 1 && m_level.GetVillageType() == 1)
			{
				int respawnObstacleSecs = LogicDataTables.GetGlobals().GetBuilderBaseObstacleRespawnSecs();

				while (i_secondsFromLastRespawn > respawnObstacleSecs)
				{
					Village2CreateObstacle();
					i_secondsFromLastRespawn -= respawnObstacleSecs;
				}

				RespawnTallGrass();
			}
		}

		public void RespawnTallGrass()
		{
			int oldBarbarianStatueCount = GetGameObjectCountByData(LogicDataTables.GetDecoByName("Old Barbarian Statue", null));
			int maxTallGrassCount = oldBarbarianStatueCount > 0 ? 50 : 25;
			int tallGrassRespawnSecs = LogicDataTables.GetGlobals().GetTallGrassRespawnSecs();

			while (i_secondsFromLastTallGrassRespawn > tallGrassRespawnSecs)
			{
				if (GetTallGrassCount() >= maxTallGrassCount)
				{
					i_secondsFromLastTallGrassRespawn = 0;
					break;
				}

				CreateTallGrass();
				i_secondsFromLastTallGrassRespawn -= tallGrassRespawnSecs;
			}
		}

		public bool CreateSpecialObstacle(LogicObstacleData data, bool oneOnly)
		{
			if (oneOnly)
			{
				LogicArrayList<LogicGameObject> gameObjects = m_gameObjects[(int)LogicGameObjectType.OBSTACLE];

				for (int i = 0; i < gameObjects.Size(); i++)
				{
					if (gameObjects[i].GetData() == data)
					{
						return false;
					}
				}
			}

			bool created = RandomlyPlaceObstacle(data);

			if (!created)
			{
				created = CreateObstacleIfAnyPlaceExists(data, data.GetWidth(), data.GetHeight());
			}

			return created;
		}

		public bool PlaceGameObjectIfAnyFreeSpaceExists(LogicGameObject gameObject, int width, int height)
		{
			int levelWidth = m_level.GetWidthInTiles(m_villageType);
			int levelHeight = m_level.GetHeightInTiles(m_villageType);
			int possibility = levelWidth * levelHeight;
			int x = levelWidth / 2;
			int y = levelHeight / 2;

			if (possibility > 0)
			{
				do
				{
					if (!m_level.IsValidPlaceForBuilding(x, y, 0, width, height, null))
					{
						if (++x + width > levelWidth)
						{
							if (++y + height > levelHeight)
							{
								y = 0;
							}

							x = 0;
						}
					}
					else
					{
						gameObject.SetInitialPosition(x << 9, y << 9);
						return true;
					}
				} while (--possibility > 0);
			}

			return false;
		}

		public void Village1CreateObstacle()
		{
			if (m_villageType != 0)
			{
				Debugger.Warning("invalid village type home!");
			}

			if (m_level.GetVillageType() != 0)
			{
				Debugger.Warning("invalid village type home (2)!");
			}

			LogicDataTable table = LogicDataTables.GetTable(LogicDataType.OBSTACLE);
			int respawnWeights = 0;

			for (int i = 0; i < table.GetItemCount(); i++)
			{
				LogicObstacleData obstacleData = (LogicObstacleData)table.GetItemAt(i);

				if (obstacleData.IsEnabledInVillageType(m_villageType))
				{
					respawnWeights += obstacleData.GetRespawnWeight();
				}
			}

			int rnd = m_obstacleRespawnRandom.Rand(respawnWeights);
			LogicObstacleData respawnObstacleData = null;

			for (int i = 0, weights = 0; i < table.GetItemCount(); i++)
			{
				LogicObstacleData obstacleData = (LogicObstacleData)table.GetItemAt(i);

				if (obstacleData.IsEnabledInVillageType(m_villageType))
				{
					weights += obstacleData.GetRespawnWeight();

					if (weights > rnd)
					{
						respawnObstacleData = obstacleData;
						break;
					}
				}
			}

			if (respawnObstacleData != null && respawnObstacleData.IsEnabledInVillageType(m_villageType))
			{
				RandomlyPlaceObstacle(respawnObstacleData);
			}
		}

		public void Village2CreateObstacle()
		{
			if (m_villageType != 1)
			{
				Debugger.Warning("invalid village type home!");
			}

			if (m_level.GetVillageType() != 1)
			{
				Debugger.Warning("invalid village type home (2)!");
			}

			LogicDataTable table = LogicDataTables.GetTable(LogicDataType.OBSTACLE);
			int respawnWeights = 0;

			for (int i = 0; i < table.GetItemCount(); i++)
			{
				LogicObstacleData obstacleData = (LogicObstacleData)table.GetItemAt(i);

				if (obstacleData.IsEnabledInVillageType(m_villageType) && m_level.IsStageUnlocked(1, obstacleData.GetRespawnStage()) &&
					obstacleData.GetVillage2RespawnCount() > GetGameObjectCountByData(obstacleData))
				{
					respawnWeights += obstacleData.GetRespawnWeight();
				}
			}

			if (respawnWeights > 0)
			{
				int rnd = m_obstacleRespawnRandom.Rand(respawnWeights);
				LogicObstacleData respawnObstacleData = null;

				for (int i = 0, weights = 0; i < table.GetItemCount(); i++)
				{
					LogicObstacleData obstacleData = (LogicObstacleData)table.GetItemAt(i);

					if (obstacleData.IsEnabledInVillageType(m_villageType) && m_level.IsStageUnlocked(1, obstacleData.GetRespawnStage()) &&
						obstacleData.GetVillage2RespawnCount() > GetGameObjectCountByData(obstacleData))
					{
						weights += obstacleData.GetRespawnWeight();

						if (weights > rnd)
						{
							respawnObstacleData = obstacleData;
							break;
						}
					}
				}

				if (respawnObstacleData != null && respawnObstacleData.IsEnabledInVillageType(m_villageType))
				{
					RandomlyPlaceObstacle(respawnObstacleData, respawnObstacleData.GetRespawnStage());
				}
			}
		}

		public void CreateTallGrass()
		{
			LogicDataTable obstacleTable = LogicDataTables.GetTable(LogicDataType.OBSTACLE);
			int respawnWeights = 0;

			for (int i = 0; i < obstacleTable.GetItemCount(); i++)
			{
				LogicObstacleData obstacleData = (LogicObstacleData)obstacleTable.GetItemAt(i);

				if (obstacleData.IsTallGrass())
				{
					respawnWeights += obstacleData.GetRespawnWeight();
				}
			}

			int rnd = m_obstacleRespawnRandom.Rand(respawnWeights);
			LogicObstacleData tallGrassData = null;

			for (int i = 0, weights = 0; i < obstacleTable.GetItemCount(); i++)
			{
				LogicObstacleData obstacleData = (LogicObstacleData)obstacleTable.GetItemAt(i);

				if (obstacleData.IsTallGrass())
				{
					weights += obstacleData.GetRespawnWeight();

					if (weights > rnd)
					{
						tallGrassData = obstacleData;
						break;
					}
				}
			}

			if (GetTallGrassCount() == 0 || m_tallGrassRespawnRandom.Rand(100) <= 80)
			{
				LogicArrayList<int> validX = new LogicArrayList<int>();
				LogicArrayList<int> validY = new LogicArrayList<int>();
				LogicArrayList<int> validStage = new LogicArrayList<int>();

				LogicDecoData oldBarbarianStatueData = LogicDataTables.GetDecoByName("Old Barbarian Statue", null);

				if (GetGameObjectCountByData(oldBarbarianStatueData) > 0)
				{
					LogicArrayList<LogicGameObject> gameObjects = m_gameObjects[(int)LogicGameObjectType.DECO];

					for (int i = 0; i < gameObjects.Size(); i++)
					{
						LogicDeco deco = (LogicDeco)gameObjects[i];

						if (deco.GetData() == oldBarbarianStatueData)
						{
							int tileX = deco.GetTileX();
							int tileY = deco.GetTileY();
							int width = deco.GetWidthInTiles();
							int height = deco.GetHeightInTiles();

							for (int j = 0; j < 2; j++)
							{
								for (int k = 0; k < width; k++)
								{
									int x = tileX + k;
									int y = tileY - 1;

									if (m_level.IsValidPlaceForObstacle(x, y, deco.GetStage(), 1, 1, false, false))
									{
										validX.Add(x);
										validY.Add(y);
										validStage.Add(deco.GetStage());
									}

									y = tileY + height;

									if (m_level.IsValidPlaceForObstacle(x, y, deco.GetStage(), 1, 1, false, false))
									{
										validX.Add(x);
										validY.Add(y);
										validStage.Add(deco.GetStage());
									}
								}

								for (int k = 0; k < height; k++)
								{
									int x = tileX - 1;
									int y = tileY + k;

									if (m_level.IsValidPlaceForObstacle(x, y, deco.GetStage(), 1, 1, false, false))
									{
										validX.Add(x);
										validY.Add(y);
										validStage.Add(deco.GetStage());
									}

									x = tileX + width;

									if (m_level.IsValidPlaceForObstacle(x, y, deco.GetStage(), 1, 1, false, false))
									{
										validX.Add(x);
										validY.Add(y);
										validStage.Add(deco.GetStage());
									}
								}
							}
						}
					}
				}

				LogicArrayList<LogicGameObject> obstacles = m_gameObjects[(int)LogicGameObjectType.OBSTACLE];

				for (int i = 0; i < obstacles.Size(); i++)
				{
					LogicObstacle obstacle = (LogicObstacle)obstacles[i];

					if (obstacle.GetObstacleData().IsTallGrassSpawnPoint())
					{
						int tileX = obstacle.GetTileX();
						int tileY = obstacle.GetTileY();
						int width = obstacle.GetWidthInTiles();
						int height = obstacle.GetHeightInTiles();

						for (int j = 0; j < width; j++)
						{
							int x = tileX + j;
							int y = tileY - 1;

							if (m_level.IsValidPlaceForObstacle(x, y, obstacle.GetStage(), 1, 1, false, false))
							{
								validX.Add(x);
								validY.Add(y);
								validStage.Add(obstacle.GetStage());
							}

							y = tileY + height;

							if (m_level.IsValidPlaceForObstacle(x, y, obstacle.GetStage(), 1, 1, false, false))
							{
								validX.Add(x);
								validY.Add(y);
								validStage.Add(obstacle.GetStage());
							}
						}

						for (int j = 0; j < height; j++)
						{
							int x = tileX - 1;
							int y = tileY + j;

							if (m_level.IsValidPlaceForObstacle(x, y, obstacle.GetStage(), 1, 1, false, false))
							{
								validX.Add(x);
								validY.Add(y);
								validStage.Add(obstacle.GetStage());
							}

							x = tileX + width;

							if (m_level.IsValidPlaceForObstacle(x, y, obstacle.GetStage(), 1, 1, false, false))
							{
								validX.Add(x);
								validY.Add(y);
								validStage.Add(obstacle.GetStage());
							}
						}
					}
				}

				if (validX.Size() > 0)
				{
					int rndIdx = m_tallGrassRespawnRandom.Rand(validX.Size());
					int x = validX[rndIdx];
					int y = validY[rndIdx];
					int stage = validStage[rndIdx];

					if (!m_level.IsValidPlaceForObstacle(x, y, stage, 1, 1, false, true))
					{
						Debugger.Warning("Trying to spawn units on non empty area");
					}

					LogicObstacle obstacle = (LogicObstacle)LogicGameObjectFactory.CreateGameObject(tallGrassData, m_level, m_villageType, stage);
					obstacle.SetInitialPosition(x << 9, y << 9);
					AddGameObject(obstacle, -1);
				}
			}
		}

		public bool RandomlyPlaceObstacle(LogicObstacleData data, int stage = 0)
		{
			if (data.IsEnabledInVillageType(m_villageType))
			{
				if (m_level.GetVillageType() != m_villageType)
				{
					Debugger.Warning("invalid village type for randomlyPlaceObstacle");
				}

				for (int i = 0; i <= 20; i++)
				{
					int widthInTiles = m_level.GetWidthInTiles(m_villageType);
					int heightInTiles = m_level.GetHeightInTiles(m_villageType);
					int x = m_obstacleRespawnRandom.Rand(widthInTiles - data.GetWidth() + 1);
					int y = m_obstacleRespawnRandom.Rand(heightInTiles - data.GetHeight() + 1);

					if (m_level.IsValidPlaceForObstacle(x, y, stage, data.GetWidth(), data.GetHeight(), true, true))
					{
						LogicObstacle obstacle = (LogicObstacle)LogicGameObjectFactory.CreateGameObject(data, m_level, m_villageType, stage);

						if (data.GetLootCount() > 0)
						{
							obstacle.SetLootMultiplyVersion(2);
						}

						obstacle.SetInitialPosition(x << 9, y << 9);

						AddGameObject(obstacle, -1);

						return true;
					}
				}
			}
			else
			{
				Debugger.Warning("randomlyPlaceObstacle; trying to place obstacle in wrong village");
			}

			return false;
		}

		public bool CreateObstacleIfAnyPlaceExists(LogicObstacleData data, int width, int height)
		{
			int levelWidth = m_level.GetWidthInTiles(m_villageType);
			int levelHeight = m_level.GetHeightInTiles(m_villageType);
			int possibility = levelWidth * levelHeight;
			int y = m_obstacleRespawnRandom.Rand(levelHeight);
			int x = m_obstacleRespawnRandom.Rand(levelWidth);

			while (possibility-- > 0)
			{
				if (!m_level.IsValidPlaceForObstacle(x, y, 0, width, height, false, true))
				{
					if (++x + width > levelWidth)
					{
						if (++y + height > levelHeight)
						{
							y = 0;
						}

						x = 0;
					}
				}
				else
				{
					LogicObstacle obstacle = (LogicObstacle)LogicGameObjectFactory.CreateGameObject(data, m_level, m_villageType);
					obstacle.SetInitialPosition(x << 9, y << 9);
					AddGameObject(obstacle, -1);

					return true;
				}
			}

			return false;
		}

		public void RefreshArmyCampSize()
		{
			LogicArrayList<LogicComponent> components = m_componentManager.GetComponents(LogicComponentType.VILLAGE2_UNIT);

			for (int i = 0; i < components.Size(); i++)
			{
				((LogicVillage2UnitComponent)components[i]).RefreshUnitCount();
			}
		}

		public LogicGameObject GetClosestGameObject(int x, int y, LogicGameObjectFilter filter)
		{
			if (filter.IsComponentFilter())
			{
				return m_componentManager.GetClosestComponent(x, y, (LogicComponentFilter)filter)?.GetParent();
			}

			LogicGameObject closestGameObject = null;
			int minDistance = 0;

			for (int i = 0; i < LogicGameObject.GAMEOBJECT_TYPE_COUNT; i++)
			{
				if (filter.ContainsGameObjectType(i))
				{
					LogicArrayList<LogicGameObject> gameObjects = m_gameObjects[i];

					for (int j = 0; j < gameObjects.Size(); j++)
					{
						LogicGameObject gameObject = gameObjects[j];

						if (filter.TestGameObject(gameObject))
						{
							int distance = gameObject.GetPosition().GetDistanceSquaredTo(x, y);

							if (closestGameObject == null || distance < minDistance)
							{
								closestGameObject = gameObject;
								minDistance = distance;
							}
						}
					}
				}
			}

			return closestGameObject;
		}

		public void GetGameObjects(LogicArrayList<LogicGameObject> output, LogicGameObjectFilter filter)
		{
			output.Clear();

			if (filter.IsComponentFilter())
			{
				LogicComponentFilter componentFilter = (LogicComponentFilter)filter;
				LogicArrayList<LogicComponent> components = m_componentManager.GetComponents(componentFilter.GetComponentType());

				for (int i = 0, size = components.Size(); i < size; i++)
				{
					LogicGameObject parent = components[i].GetParent();

					if (componentFilter.TestGameObject(parent))
					{
						output.Add(parent);
					}
				}
			}
			else
			{
				for (int i = 0; i < LogicGameObject.GAMEOBJECT_TYPE_COUNT; i++)
				{
					LogicArrayList<LogicGameObject> gameObjects = m_gameObjects[i];

					for (int j = 0, size = gameObjects.Size(); j < size; j++)
					{
						LogicGameObject gameObject = gameObjects[j];

						if (filter.TestGameObject(gameObject))
						{
							output.Add(gameObject);
						}
					}
				}
			}
		}

		public int GetAvailableBuildingUpgradeCount(LogicBuilding gameObject)
		{
			LogicBuildingData data = gameObject.GetBuildingData();
			int upgradeLevel = gameObject.GetUpgradeLevel() + 1;

			if (data.GetUpgradeLevelCount() > upgradeLevel)
			{
				int amount = data.GetAmountCanBeUpgraded(upgradeLevel);

				if (amount != 0)
				{
					int count = 0;
					LogicArrayList<LogicGameObject> gameObjects = m_gameObjects[(int)LogicGameObjectType.BUILDING];

					for (int i = 0; i < gameObjects.Size(); i++)
					{
						LogicBuilding building = (LogicBuilding)gameObjects[i];

						if (building.GetData() == data)
						{
							if (building.GetUpgradeLevel() > gameObject.GetUpgradeLevel())
							{
								count += 1;
							}
						}
					}

					return amount - count;
				}

				return 1;
			}

			return 0;
		}

		/// <summary>The maps only hold the objects of the village on the screen.</summary>
		public void SetVillageVisible(bool visible)
		{
			int maxUnlockedStage = m_level.GetMaxUnlockedStage(m_villageType);

			for (int i = 0; visible && i <= maxUnlockedStage; i++)
			{
				m_level.GetTileMap(i).RemoveAllGameObjects();
			}

			for (int i = 0; i < LogicGameObject.GAMEOBJECT_TYPE_COUNT; i++)
			{
				LogicArrayList<LogicGameObject> gameObjects = m_gameObjects[i];

				for (int j = 0; j < gameObjects.Size(); j++)
				{
					if (visible)
					{
						gameObjects[j].GetTileMap().AddGameObject(gameObjects[j]);
						m_listener.AddGameObject(gameObjects[j]);
					}
					else
					{
						m_listener.RemoveGameObject(gameObjects[j]);
					}
				}
			}

			for (int i = 0; visible && i <= maxUnlockedStage; i++)
			{
				m_level.GetTileMap(i).UpdateRoomIndices();
			}
		}

		public void DoDestructing()
		{
			bool projectileDestructed = false;

			for (int type = 0; type < LogicGameObject.GAMEOBJECT_TYPE_COUNT; type++)
			{
				LogicArrayList<LogicGameObject> gameObjects = m_gameObjects[type];

				for (int i = 0; i < gameObjects.Size(); i++)
				{
					LogicGameObject gameObject = gameObjects[i];

					if (gameObject.ShouldDestruct())
					{
						gameObjects.Remove(i--);

						RemoveGameObjectReferences(gameObject);
						m_listener.RemoveGameObject(gameObject);

						gameObject.Destruct();

						if (type == 2)
						{
							projectileDestructed = true;
						}
					}
				}
			}

			if (projectileDestructed && m_gameObjects[(int)LogicGameObjectType.PROJECTILE].Size() == 0 && m_level.IsInCombatState())
			{
				m_level.UpdateBattleStatus();
			}
		}

		/// <summary>
		///     v17.360.13 LogicGameObjectManager::subTick (0x100B02FEC). What is added during the step runs in the same step.
		/// </summary>
		public void SubTick()
		{
			m_componentManager.SubTick();

			m_unitProduction.SubTick();
			m_spellProduction.SubTick();
			m_siegeProduction.SubTick();

			LogicArrayList<LogicGameObject> buildings = m_gameObjects[(int)LogicGameObjectType.BUILDING];
			LogicArrayList<LogicGameObject> characters = m_gameObjects[(int)LogicGameObjectType.CHARACTER];
			LogicArrayList<LogicGameObject> projectiles = m_gameObjects[(int)LogicGameObjectType.PROJECTILE];
			LogicArrayList<LogicGameObject> spells = m_gameObjects[(int)LogicGameObjectType.SPELL];
			LogicArrayList<LogicGameObject> vObjects = m_gameObjects[(int)LogicGameObjectType.VILLAGE_OBJECT];

			for (int i = 0; i < characters.Size(); i++)
			{
				characters[i].SubTick();
			}

			for (int i = 0; i < spells.Size(); i++)
			{
				spells[i].SubTick();
			}

			for (int i = 0; i < buildings.Size(); i++)
			{
				buildings[i].SubTick();
			}

			for (int i = 0; i < projectiles.Size(); i++)
			{
				projectiles[i].SubTick();
			}

			for (int i = 0; i < vObjects.Size(); i++)
			{
				vObjects[i].SubTick();
			}
		}

		public void Tick()
		{
			DoDestructing();

			m_unitProduction.Tick();
			m_spellProduction.Tick();
			m_siegeProduction.Tick();

			m_componentManager.Tick();

			for (int i = 0; i < LogicGameObject.GAMEOBJECT_TYPE_COUNT; i++)
			{
				LogicArrayList<LogicGameObject> gameObjects = m_gameObjects[i];

				for (int j = 0, size = gameObjects.Size(); j < size; j++)
				{
					gameObjects[j].Tick();
				}
			}

			if (b_value840 && !m_level.IsCapitalScout())
			{
				CreatePersistedUnits();
			}
		}

		private void CreatePersistedUnits()
		{
			for (int i = 0; i + 4 < m_value824.Size(); i += 5)
			{
				LogicGameObjectData data = (LogicGameObjectData)LogicDataTables.GetDataById(m_value824[i], GetPersistedUnitTable());
				LogicCharacter character = (LogicCharacter)LogicGameObjectFactory.CreateGameObject(data, m_level, m_villageType);

				character.SetUpgradeLevel(m_value824[i + 4]);
				character.GetHitpointComponent().SetTeam(1);
				character.SetInitialPosition(m_value824[i + 1], m_value824[i + 2]);

				if (character.GetCharacterData().IsJumper())
				{
					character.GetMovementComponent().EnableJump(3600000);
				}

				character.GetHitpointComponent().SetHitpoints(m_value824[i + 3]);

				AddGameObject(character, -1);
				AddPersistedUnit(character);
			}

			m_value824.Clear();
		}

		private LogicDataType GetPersistedUnitTable()
		{
			return m_level.GetValue1296() != null ? LogicDataType.CAPITAL_CHARACTER : LogicDataType.CHARACTER;
		}

		/// <summary>v17.360.13 LogicGameObjectManager::addPersistedUnit (0x100B02EA0).</summary>
		public void AddPersistedUnit(LogicCharacter character)
		{
			m_value816.Add(character);
		}

		public void Load(LogicJSONObject jsonObject)
		{
			Load(jsonObject, false, true);
		}

		/// <summary>v17.360.13 LogicGameObjectManager::loadSnapShot (0x100B06B84).</summary>
		public void LoadFromSnapshot(LogicJSONObject jsonObject, bool loadState = false)
		{
			LogicGameMode gameMode = m_level.GetGameMode();

			if (loadState)
			{
				LoadPersistedUnits(jsonObject.GetJSONArray("persisted_units"));
			}

			if (gameMode.GetVisitType() != 1 &&
				gameMode.GetVisitType() != 4 &&
				gameMode.GetVisitType() != 5)
			{
				Load(jsonObject, true, true, loadState);
			}
			else
			{
				Load(jsonObject, true, false, loadState);

				int layout = 7;

				if (gameMode.GetVisitType() != 4 && !m_level.GetArrangedWar() || !m_level.GetArrangedWarBase())
				{
					int warLayout = m_level.GetWarLayout();

					if (warLayout < 0 || !m_level.IsWarBase())
					{
						layout = m_level.GetActiveLayout(0);
					}
					else
					{
						layout = warLayout;
					}
				}

				bool useDraft = false;

				for (int i = 0; i < LogicGameObject.GAMEOBJECT_TYPE_COUNT; i++)
				{
					LogicArrayList<LogicGameObject> gameObjects = m_gameObjects[i];

					for (int j = 0; j < gameObjects.Size(); j++)
					{
						LogicGameObject gameObject = gameObjects[j];

						if (gameObject.GetComponent(LogicComponentType.LAYOUT) != null &&
							gameObject.GetPositionLayout(layout, true).m_x != -1)
						{
							useDraft = true;
						}
					}
				}

				if (useDraft)
				{
					for (int i = 0; i < LogicGameObject.GAMEOBJECT_TYPE_COUNT; i++)
					{
						LogicArrayList<LogicGameObject> gameObjects = m_gameObjects[i];

						for (int j = 0; j < gameObjects.Size(); j++)
						{
							LogicGameObject gameObject = gameObjects[j];

							if (gameObject.GetComponent(LogicComponentType.LAYOUT) != null)
							{
								LogicVector2 editModePosition = gameObject.GetPositionLayout(layout, true);

								if (editModePosition.m_x == -1 || editModePosition.m_y == -1)
								{
									gameObject.SetPositionLayoutXY(-1, -1, layout, false);
								}
								else
								{
									gameObject.SetInitialPosition(editModePosition.m_x << 9, editModePosition.m_y << 9);
									gameObject.SetPositionLayoutXY(editModePosition.m_x, editModePosition.m_y, layout, false);
								}
							}
						}
					}
				}
			}
		}

		private void LoadPersistedUnits(LogicJSONArray unitArray)
		{
			for (int i = 0, size = unitArray != null ? unitArray.Size() : 0; i < size; i++)
			{
				LogicJSONObject unitObject = unitArray.GetJSONObject(i);
				LogicCharacterData data = (LogicCharacterData)LogicDataTables.GetDataById(LogicJSONHelper.GetInt(unitObject, "id", 0), GetPersistedUnitTable());
				LogicJSONNumber xNumber = unitObject.GetJSONNumber("x");
				LogicJSONNumber yNumber = unitObject.GetJSONNumber("y");

				if (data == null || xNumber == null || yNumber == null)
				{
					continue;
				}

				int upgLevel = LogicJSONHelper.GetInt(unitObject, "lvl", 0);

				m_value824.Add(data.GetGlobalID());
				m_value824.Add(xNumber.GetIntValue());
				m_value824.Add(yNumber.GetIntValue());
				m_value824.Add(LogicJSONHelper.GetInt(unitObject, "hp", data.GetHitpoints(upgLevel)));
				m_value824.Add(upgLevel);
			}

			b_value840 = m_value824.Size() != 0;
		}

		/// <summary>v17.360.13 LogicGameObjectManager::loadCommon (0x100B06480).</summary>
		public void Load(LogicJSONObject jsonObject, bool snapshot, bool loadObstacle, bool loadState = false)
		{
			m_specialObstacleData = m_level.GetGameMode().GetConfiguration().GetSpecialObstacleData();

			if (GetNumGameObjects() != 0)
			{
				Debugger.Error("LogicGameObjectManager::load - numGameObjects is non zero!");
				return;
			}

			if (m_villageType == 1)
			{
				LogicJSONArray buildingArray = jsonObject.GetJSONArray("buildings2");
				LogicJSONArray trapArray = jsonObject.GetJSONArray("traps2");
				LogicJSONArray decoArray = jsonObject.GetJSONArray("decos2");
				LogicJSONArray heroFlagArray = jsonObject.GetJSONArray("heroFlags2");
				LogicJSONArray compoundArray = jsonObject.GetJSONArray("compounds2");

				if (buildingArray != null)
				{
					LoadGameObjectsJsonArray(buildingArray, snapshot, loadState);
				}

				if (loadObstacle)
				{
					LogicJSONArray vObjArray = jsonObject.GetJSONArray("vobjs2");
					LogicJSONArray obstacleArray = jsonObject.GetJSONArray("obstacles2");

					if (obstacleArray != null)
					{
						LoadGameObjectsJsonArray(obstacleArray, snapshot, loadState);
					}

					if (vObjArray != null)
					{
						LoadGameObjectsJsonArray(vObjArray, snapshot, loadState);
					}
				}

				if (trapArray != null)
				{
					LoadGameObjectsJsonArray(trapArray, snapshot, loadState);
				}

				if (decoArray != null)
				{
					LoadGameObjectsJsonArray(decoArray, snapshot, loadState);
				}

				if (heroFlagArray != null)
				{
					LoadGameObjectsJsonArray(heroFlagArray, snapshot, loadState);
				}

				if (compoundArray != null)
				{
					LoadGameObjectsJsonArray(compoundArray, snapshot, loadState);
				}

				if (!snapshot)
				{
					LogicJSONNumber respawnSecondsObject = jsonObject.GetJSONNumber("v2rs");

					if (respawnSecondsObject != null)
					{
						i_secondsFromLastRespawn = respawnSecondsObject.GetIntValue();
					}

					LogicJSONNumber respawnSeedObject = jsonObject.GetJSONNumber("v2rseed");

					if (respawnSeedObject != null)
					{
						m_obstacleRespawnRandom.SetIteratedRandomSeed(respawnSeedObject.GetIntValue());
					}
					else
					{
						m_obstacleRespawnRandom.SetIteratedRandomSeed(112);
					}

					LogicJSONNumber respawnClearCounterObject = jsonObject.GetJSONNumber("v2ccounter");

					if (respawnClearCounterObject != null)
					{
						i_obstacleClearCounter = respawnClearCounterObject.GetIntValue();
					}

					LogicJSONNumber respawnTallGrassSecondsObject = jsonObject.GetJSONNumber("tgsec");

					if (respawnTallGrassSecondsObject != null)
					{
						i_secondsFromLastTallGrassRespawn = respawnTallGrassSecondsObject.GetIntValue();
					}

					LogicJSONNumber respawnTallGrassSeedObject = jsonObject.GetJSONNumber("tgseed");

					if (respawnTallGrassSeedObject != null)
					{
						m_tallGrassRespawnRandom.SetIteratedRandomSeed(respawnTallGrassSeedObject.GetIntValue());
					}
				}
			}
			else
			{
				LogicJSONArray buildingArray = jsonObject.GetJSONArray("buildings");
				LogicJSONArray trapArray = jsonObject.GetJSONArray("traps");
				LogicJSONArray decoArray = jsonObject.GetJSONArray("decos");
				LogicJSONArray heroFlagArray = jsonObject.GetJSONArray("heroFlags");
				LogicJSONArray compoundArray = jsonObject.GetJSONArray("compounds");

				if (buildingArray != null)
				{
					LoadGameObjectsJsonArray(buildingArray, snapshot, loadState);
				}
				else
				{
					if (m_level.GetMatchType() != 9)
					{
						Debugger.Error("LogicGameObjectManager::load - Building array is nullptr!");
					}

					return;
				}

				if (loadObstacle)
				{
					LogicJSONArray obstacleArray = jsonObject.GetJSONArray("obstacles");
					LogicJSONArray vObjArray = jsonObject.GetJSONArray("vobjs");

					if (obstacleArray != null)
					{
						LoadGameObjectsJsonArray(obstacleArray, snapshot, loadState);
					}

					if (vObjArray != null)
					{
						LoadGameObjectsJsonArray(vObjArray, snapshot, loadState);
					}
				}

				if (trapArray != null)
				{
					LoadGameObjectsJsonArray(trapArray, snapshot, loadState);
				}

				if (decoArray != null)
				{
					LoadGameObjectsJsonArray(decoArray, snapshot, loadState);
				}

				if (heroFlagArray != null)
				{
					LoadGameObjectsJsonArray(heroFlagArray, snapshot, loadState);
				}

				if (compoundArray != null)
				{
					LoadGameObjectsJsonArray(compoundArray, snapshot, loadState);
				}

				if (!snapshot)
				{
					LogicJSONObject respawnVarsObject = jsonObject.GetJSONObject("respawnVars");

					if (respawnVarsObject != null)
					{
						i_secondsFromLastRespawn = respawnVarsObject.GetJSONNumber("secondsFromLastRespawn").GetIntValue();
						m_obstacleRespawnRandom.SetIteratedRandomSeed(respawnVarsObject.GetJSONNumber("respawnSeed").GetIntValue());
						i_obstacleClearCounter = respawnVarsObject.GetJSONNumber("obstacleClearCounter").GetIntValue();

						LogicJSONNumber timeToGemboxDropObject = respawnVarsObject.GetJSONNumber("time_to_gembox_drop");

						if (timeToGemboxDropObject != null)
						{
							i_gemBoxDropSecs = timeToGemboxDropObject.GetIntValue();
						}
						else
						{
							if (m_bonusGemboxData != null)
							{
								int random = m_obstacleRespawnRandom.Rand(m_bonusGemboxData.GetAppearancePeriodHours());

								i_gemBoxDropSecs = 3600 * random + i_gemBoxPeriodSecs;
								i_gemBoxPeriodSecs = 3600 * (m_bonusGemboxData.GetAppearancePeriodHours() - random);
							}
						}

						LogicJSONNumber timeToGemboxPeriodObject = respawnVarsObject.GetJSONNumber("time_in_gembox_period");

						if (timeToGemboxPeriodObject != null)
						{
							i_gemBoxPeriodSecs = timeToGemboxPeriodObject.GetIntValue();
						}

						if (m_specialObstacleData != null)
						{
							LogicJSONNumber timeToSpecialDropObject = respawnVarsObject.GetJSONNumber("time_to_special_drop");

							if (timeToSpecialDropObject != null)
							{
								i_specialObstacleDropSecs = timeToSpecialDropObject.GetIntValue();
							}
							else
							{
								i_specialObstaclePeriodSecs = 0;

								int random = m_obstacleRespawnRandom.Rand(m_specialObstacleData.GetAppearancePeriodHours());

								i_specialObstacleDropSecs = 3600 * random + i_specialObstaclePeriodSecs;
								i_specialObstaclePeriodSecs = 3600 * (m_specialObstacleData.GetAppearancePeriodHours() - random);
							}

							LogicJSONNumber timeToSpecialPeriodObject = respawnVarsObject.GetJSONNumber("time_to_special_period");

							if (timeToSpecialPeriodObject != null)
							{
								i_specialObstaclePeriodSecs = timeToSpecialPeriodObject.GetIntValue();
							}
						}
					}
					else
					{
						if (m_level.GetValue1296() == null)
						{
							Debugger.Warning("Can't find respawn variables");
						}

						m_obstacleRespawnRandom.SetIteratedRandomSeed(112);
						i_gemBoxDropSecs = 604800;
						i_specialObstacleDropSecs = 604800;
						i_specialObstaclePeriodSecs = 0;

						if (m_bonusGemboxData != null)
						{
							i_gemBoxDropSecs = 3600 * m_bonusGemboxData.GetAppearancePeriodHours();
						}

						if (m_specialObstacleData != null)
						{
							i_specialObstacleDropSecs = 3600 * m_specialObstacleData.GetAppearancePeriodHours();
						}
					}
				}

				LogicJSONObject unitsObject = jsonObject.GetJSONObject("units");
				LogicJSONObject spellsObjects = jsonObject.GetJSONObject("spells");
				LogicJSONObject siegeMachinesObject = jsonObject.GetJSONObject("siege_machines");

				if (unitsObject != null)
				{
					m_unitProduction.Load(unitsObject);
				}

				if (spellsObjects != null)
				{
					m_spellProduction.Load(spellsObjects);
				}

				if (siegeMachinesObject != null)
				{
					m_siegeProduction.Load(siegeMachinesObject);
				}

				LogicJSONArray spellArray = jsonObject.GetJSONArray("spell_state");

				if (loadState && spellArray != null && LogicDataTables.GetGlobals().SaveSpellState())
				{
					LoadGameObjectsJsonArray(spellArray, snapshot, true);
				}
			}

			for (int i = 0; i < LogicLevel.STAGE_COUNT; i++)
			{
				m_level.GetTileMap(i).UpdateRoomIndices();
			}

			m_level.GetWorkerManagerById(m_villageType).LoadingFinished();
		}

		/// <summary>Spells are only a part of the state of a battle.</summary>
		private static bool IsSavedType(LogicGameObjectType gameObjectType, bool loadState)
		{
			switch (gameObjectType)
			{
				case LogicGameObjectType.BUILDING:
				case LogicGameObjectType.OBSTACLE:
				case LogicGameObjectType.TRAP:
				case LogicGameObjectType.DECO:
				case LogicGameObjectType.VILLAGE_OBJECT:
				case LogicGameObjectType.COMPOUND_BUILDING:
				case LogicGameObjectType.HERO_FLAG:
					return true;
				case LogicGameObjectType.SPELL:
					return loadState;
				default:
					return false;
			}
		}

		public void LoadGameObjectsJsonArray(LogicJSONArray jsonArray, bool snapshot, bool loadState = false)
		{
			for (int i = 0, size = jsonArray.Size(); i < size; i++)
			{
				LogicJSONObject jsonObject = (LogicJSONObject)jsonArray.Get(i);

				if (jsonObject != null)
				{
					LogicJSONNumber dataObject = jsonObject.GetJSONNumber("data");

					if (dataObject != null)
					{
						LogicGameObjectData data = (LogicGameObjectData)LogicDataTables.GetDataById(dataObject.GetIntValue());

						if (data != null)
						{
							LogicDataType dataType = data.GetDataType();

							LogicGameObjectType gameObjectType = LogicGameObjectFactory.GetGameObjectType(dataType);

							if (gameObjectType == (LogicGameObjectType)(-1) || !LogicGameObjectManager.IsSavedType(gameObjectType, loadState))
							{
								continue;
							}

							LogicGameObject gameObject = LogicGameObjectFactory.CreateGameObject(data, m_level, m_villageType);

							if (gameObject != null)
							{
								LogicJSONNumber idObject = jsonObject.GetJSONNumber("id");
								int globalId = -1;

								if (idObject != null)
								{
									globalId = idObject.GetIntValue();
								}

								if (snapshot)
								{
									gameObject.LoadFromSnapshot(jsonObject, loadState);
								}
								else
								{
									gameObject.Load(jsonObject);
								}

								bool needDestruct = false;

								if (data.IsEnableByCalendar())
								{
									int matchType = m_level.GetMatchType();

									if (matchType != 3 && matchType != 5 && matchType != 7 && matchType != 11 && matchType != 13 && m_level.GetGameMode().GetVisitType() != 1)
									{
										needDestruct = !m_level.GetGameMode().GetCalendar().IsEnabled(data);
									}
								}

								if (dataType == LogicDataType.VILLAGE_OBJECT)
								{
									LogicVillageObjectData villageObjectData = (LogicVillageObjectData)data;

									if (villageObjectData.IsDisabled())
									{
										needDestruct = true;
									}
								}

								if (dataType == LogicDataType.DECO && ((LogicDecoData)data).IsNationalFlag())
								{
									gameObject.SetPositionXY(-1 << 9, -1 << 9, 0);
									b_refundFlags = true;
								}

								if (dataType == LogicDataType.CAPITAL_RUIN && gameObject.ShouldDestruct())
								{
									needDestruct = true;
								}

								if (snapshot)
								{
									if (gameObject.GetTileX() == -1 && gameObject.GetTileY() == -1)
									{
										needDestruct = true;
									}
								}

								if (needDestruct || !AddGameObject(gameObject, globalId))
								{
									RemoveGameObjectReferences(gameObject);
									gameObject.Destruct();
								}
							}
						}
						else
						{
							Debugger.Error("LogicGameObjectManager::load - Data is NULL!");
						}
					}
					else
					{
						Debugger.Error("LogicGameObjectManager::load - Data id was not found!");
					}
				}
				else
				{
					Debugger.Error("LogicGameObjectManager::load - Building is NULL!");
				}
			}
		}

		public void Save(LogicJSONObject jsonObject)
		{
			if (m_villageType == 1)
			{
				jsonObject.Put("buildings2", SaveGameObjects(LogicGameObjectType.BUILDING));
				jsonObject.Put("obstacles2", SaveObstacles());
				jsonObject.Put("traps2", SaveGameObjects(LogicGameObjectType.TRAP));
				jsonObject.Put("decos2", SaveGameObjects(LogicGameObjectType.DECO));
				jsonObject.Put("heroFlags2", SaveGameObjects(LogicGameObjectType.HERO_FLAG));

				if (m_gameObjects[(int)LogicGameObjectType.COMPOUND_BUILDING].Size() > 0)
				{
					jsonObject.Put("compounds2", SaveRuins());
				}

				if (!m_level.IsNpcVillage())
				{
					if (LogicDataTables.GetGlobals().SaveVillageObjects())
					{
						jsonObject.Put("vobjs2", SaveGameObjects(LogicGameObjectType.VILLAGE_OBJECT));
					}

					if (m_level.GetValue1296() != null)
					{
						return;
					}

					int passedSecs = LogicTime.GetTicksInSeconds(m_level.GetLogicTime().GetTick());

					jsonObject.Put("v2rs", new LogicJSONNumber(passedSecs + i_secondsFromLastRespawn));
					jsonObject.Put("v2rseed", new LogicJSONNumber(m_obstacleRespawnRandom.GetIteratedRandomSeed()));
					jsonObject.Put("v2ccounter", new LogicJSONNumber(i_obstacleClearCounter));
					jsonObject.Put("tgsec", new LogicJSONNumber(i_secondsFromLastTallGrassRespawn));
					jsonObject.Put("tgseed", new LogicJSONNumber(m_tallGrassRespawnRandom.GetIteratedRandomSeed()));
				}
			}
			else
			{
				jsonObject.Put("buildings", SaveGameObjects(LogicGameObjectType.BUILDING));
				jsonObject.Put("obstacles", SaveObstacles());
				jsonObject.Put("traps", SaveGameObjects(LogicGameObjectType.TRAP));
				jsonObject.Put("decos", SaveGameObjects(LogicGameObjectType.DECO));
				jsonObject.Put("heroFlags", SaveGameObjects(LogicGameObjectType.HERO_FLAG));

				if (m_gameObjects[(int)LogicGameObjectType.COMPOUND_BUILDING].Size() > 0)
				{
					jsonObject.Put("compounds", SaveRuins());
				}

				if (!m_level.IsNpcVillage())
				{
					if (LogicDataTables.GetGlobals().SaveVillageObjects())
					{
						jsonObject.Put("vobjs", SaveGameObjects(LogicGameObjectType.VILLAGE_OBJECT));
					}

					if (m_level.GetValue1296() != null)
					{
						return;
					}

					LogicJSONObject respawnObject = new LogicJSONObject();

					int passedSecs = LogicTime.GetTicksInSeconds(m_level.GetLogicTime().GetTick());

					respawnObject.Put("secondsFromLastRespawn", new LogicJSONNumber(passedSecs + i_secondsFromLastRespawn));
					respawnObject.Put("respawnSeed", new LogicJSONNumber(m_obstacleRespawnRandom.GetIteratedRandomSeed()));
					respawnObject.Put("obstacleClearCounter", new LogicJSONNumber(i_obstacleClearCounter));

					int maxGemBoxRespawnSecs = m_bonusGemboxData != null ? 7200 * m_bonusGemboxData.GetAppearancePeriodHours() : 1209600;

					if (i_gemBoxDropSecs > maxGemBoxRespawnSecs)
					{
						i_gemBoxDropSecs = 0;
						i_gemBoxPeriodSecs = 0;
					}

					respawnObject.Put("time_to_gembox_drop", new LogicJSONNumber(i_gemBoxDropSecs - passedSecs));
					respawnObject.Put("time_in_gembox_period", new LogicJSONNumber(i_gemBoxPeriodSecs - passedSecs));

					if (m_specialObstacleData != null)
					{
						respawnObject.Put("time_to_special_drop", new LogicJSONNumber(i_specialObstacleDropSecs - passedSecs));
						respawnObject.Put("time_to_special_period", new LogicJSONNumber(i_specialObstaclePeriodSecs - passedSecs));
					}

					jsonObject.Put("respawnVars", respawnObject);

					LogicJSONObject unitObject = new LogicJSONObject();
					LogicJSONObject spellObject = new LogicJSONObject();
					LogicJSONObject siegeMachinesObject = new LogicJSONObject();

					m_unitProduction.Save(unitObject);
					m_spellProduction.Save(spellObject);
					m_siegeProduction.Save(siegeMachinesObject);

					jsonObject.Put("units", unitObject);
					jsonObject.Put("spells", spellObject);
					jsonObject.Put("siege_machines", siegeMachinesObject);
				}
			}
		}

		public void SaveToSnapshot(LogicJSONObject jsonObject, int layoutId)
		{
			if (m_villageType == 1)
			{
				jsonObject.Put("buildings2", SaveGameObjects(LogicGameObjectType.BUILDING, layoutId));
				jsonObject.Put("obstacles2", SaveObstacles(layoutId));
				jsonObject.Put("traps2", SaveGameObjects(LogicGameObjectType.TRAP, layoutId));
				jsonObject.Put("decos2", SaveGameObjects(LogicGameObjectType.DECO, layoutId));
				jsonObject.Put("heroFlags2", SaveGameObjects(LogicGameObjectType.HERO_FLAG, layoutId));

				if (!m_level.IsNpcVillage())
				{
					if (LogicDataTables.GetGlobals().SaveVillageObjects())
					{
						jsonObject.Put("vobjs2", SaveGameObjects(LogicGameObjectType.VILLAGE_OBJECT, layoutId));
					}

					int passedSecs = LogicTime.GetTicksInSeconds(m_level.GetLogicTime().GetTick());

					jsonObject.Put("v2rs", new LogicJSONNumber(passedSecs + i_secondsFromLastRespawn));
					jsonObject.Put("v2rseed", new LogicJSONNumber(m_obstacleRespawnRandom.GetIteratedRandomSeed()));
					jsonObject.Put("v2ccounter", new LogicJSONNumber(i_obstacleClearCounter));
					jsonObject.Put("tgsec", new LogicJSONNumber(i_secondsFromLastTallGrassRespawn));
					jsonObject.Put("tgseed", new LogicJSONNumber(m_tallGrassRespawnRandom.GetIteratedRandomSeed()));
				}
			}
			else
			{
				jsonObject.Put("buildings", SaveGameObjects(LogicGameObjectType.BUILDING, layoutId));
				jsonObject.Put("obstacles", SaveObstacles(layoutId));
				jsonObject.Put("traps", SaveGameObjects(LogicGameObjectType.TRAP, layoutId));
				jsonObject.Put("decos", SaveGameObjects(LogicGameObjectType.DECO, layoutId));
				jsonObject.Put("heroFlags", SaveGameObjects(LogicGameObjectType.HERO_FLAG, layoutId));

				if (!m_level.IsNpcVillage())
				{
					if (LogicDataTables.GetGlobals().SaveVillageObjects())
					{
						jsonObject.Put("vobjs", SaveGameObjects(LogicGameObjectType.VILLAGE_OBJECT, layoutId));
					}

					if (m_gameObjects[(int)LogicGameObjectType.COMPOUND_BUILDING].Size() > 0)
					{
						jsonObject.Put("compounds", SaveGameObjects(LogicGameObjectType.COMPOUND_BUILDING, layoutId));
					}

					LogicJSONObject respawnObject = new LogicJSONObject();

					int passedSecs = LogicTime.GetTicksInSeconds(m_level.GetLogicTime().GetTick());

					respawnObject.Put("secondsFromLastRespawn", new LogicJSONNumber(passedSecs + i_secondsFromLastRespawn));
					respawnObject.Put("respawnSeed", new LogicJSONNumber(m_obstacleRespawnRandom.GetIteratedRandomSeed()));
					respawnObject.Put("obstacleClearCounter", new LogicJSONNumber(i_obstacleClearCounter));

					int maxGemBoxRespawnSecs = m_bonusGemboxData != null ? 7200 * m_bonusGemboxData.GetAppearancePeriodHours() : 1209600;

					if (i_gemBoxDropSecs > maxGemBoxRespawnSecs)
					{
						i_gemBoxDropSecs = 0;
						i_gemBoxPeriodSecs = 0;
					}

					respawnObject.Put("time_to_gembox_drop", new LogicJSONNumber(i_gemBoxDropSecs - passedSecs));
					respawnObject.Put("time_in_gembox_period", new LogicJSONNumber(i_gemBoxPeriodSecs - passedSecs));

					if (m_specialObstacleData != null)
					{
						respawnObject.Put("time_to_special_drop", new LogicJSONNumber(i_specialObstacleDropSecs - passedSecs));
						respawnObject.Put("time_to_special_period", new LogicJSONNumber(i_specialObstaclePeriodSecs - passedSecs));
					}

					jsonObject.Put("respawnVars", respawnObject);
				}
			}
		}

		/// <summary>
		///     v17.360.13 LogicGameObjectManager::saveSnapShot (0x100B05168): the layout in use. The game saves only a district this way, so the check of the layout of a
		///     war base is left out.
		/// </summary>
		public void SaveToSnapshot(LogicJSONObject jsonObject, bool saveState, int stage)
		{
			SaveToSnapshot(jsonObject, m_level.GetActiveLayout(m_villageType), m_level.GetValue1296() != null, true, false, saveState, stage, false);
		}

		/// <summary>v17.360.13 LogicGameObjectManager::saveSnapShot (0x100B052FC).</summary>
		/// <param name="saveObstacles">Whether the obstacles and the village objects are saved too.</param>
		/// <param name="value5">Leaves out the buildings that have no place in a layout that is not in use.</param>
		/// <param name="onlyPlaced">Leaves out everything that has no place in the layout.</param>
		/// <param name="saveState">Whether the state of a battle is saved: hitpoints, triggered traps, spells and defenders.</param>
		public void SaveToSnapshot(LogicJSONObject jsonObject, int layoutId, bool saveObstacles, bool value5, bool onlyPlaced, bool saveState, int stage, bool saveTombstones)
		{
			string suffix = m_villageType == 1 ? "2" : string.Empty;

			jsonObject.Put("buildings" + suffix, SaveGameObjects(LogicGameObjectType.BUILDING, layoutId, onlyPlaced || value5 && layoutId != m_level.GetActiveLayout(m_villageType), saveState, stage));

			if (saveObstacles)
			{
				LogicArrayList<LogicGameObject> obstacles = m_gameObjects[(int)LogicGameObjectType.OBSTACLE];
				LogicJSONArray obstacleArray = new LogicJSONArray(obstacles.Size());

				for (int i = 0; i < obstacles.Size(); i++)
				{
					LogicObstacle obstacle = (LogicObstacle)obstacles[i];

					if (!obstacle.IsFadingOut() && (!saveState || !obstacle.IsTombstone() || saveTombstones || m_level.GetValue1296() != null))
					{
						SaveGameObjectSnapshot(obstacleArray, obstacle, layoutId, saveState, stage);
					}
				}

				jsonObject.Put("obstacles" + suffix, obstacleArray);
			}

			jsonObject.Put("traps" + suffix, SaveGameObjects(LogicGameObjectType.TRAP, layoutId, onlyPlaced, saveState, stage));
			jsonObject.Put("decos" + suffix, SaveGameObjects(LogicGameObjectType.DECO, layoutId, onlyPlaced, saveState, stage));
			jsonObject.Put("heroFlags" + suffix, SaveGameObjects(LogicGameObjectType.HERO_FLAG, layoutId, onlyPlaced, saveState, stage));

			if (saveObstacles && stage == 0 && LogicDataTables.GetGlobals().SaveVillageObjects())
			{
				LogicArrayList<LogicGameObject> villageObjects = m_gameObjects[(int)LogicGameObjectType.VILLAGE_OBJECT];
				LogicJSONArray villageObjectArray = new LogicJSONArray(villageObjects.Size());

				for (int i = 0; i < villageObjects.Size(); i++)
				{
					SaveGameObjectSnapshot(villageObjectArray, villageObjects[i], layoutId, saveState, villageObjects[i].GetStage());
				}

				jsonObject.Put("vobjs" + suffix, villageObjectArray);
			}

			LogicArrayList<LogicGameObject> ruins = m_gameObjects[(int)LogicGameObjectType.COMPOUND_BUILDING];

			if (ruins.Size() >= 1)
			{
				LogicJSONArray ruinArray = new LogicJSONArray(ruins.Size());

				for (int i = 0; i < ruins.Size(); i++)
				{
					if (!ruins[i].ShouldDestruct())
					{
						SaveGameObjectSnapshot(ruinArray, ruins[i], layoutId, saveState, stage);
					}
				}

				jsonObject.Put("compounds" + suffix, ruinArray);
			}

			if (saveState && m_villageType == 0)
			{
				if (LogicDataTables.GetGlobals().SaveSpellState())
				{
					LogicArrayList<LogicGameObject> spells = m_gameObjects[(int)LogicGameObjectType.SPELL];
					LogicJSONArray spellArray = new LogicJSONArray(spells.Size());

					for (int i = 0; i < spells.Size(); i++)
					{
						if (((LogicSpell)spells[i]).CanPersist())
						{
							SaveGameObjectSnapshot(spellArray, spells[i], layoutId, true, stage);
						}
					}

					jsonObject.Put("spell_state", spellArray);
				}

				LogicJSONArray unitArray = SavePersistedUnits();

				if (unitArray.Size() != 0)
				{
					jsonObject.Put("persisted_units", unitArray);
				}
			}
		}

		private LogicJSONArray SavePersistedUnits()
		{
			LogicJSONArray unitArray = new LogicJSONArray();

			// As they were loaded, when no tick has created them yet.
			if (m_value824.Size() != 0)
			{
				for (int i = 0; i + 4 < m_value824.Size(); i += 5)
				{
					LogicJSONObject unitObject = new LogicJSONObject();

					unitObject.Put("id", new LogicJSONNumber(m_value824[i]));
					unitObject.Put("x", new LogicJSONNumber(m_value824[i + 1]));
					unitObject.Put("y", new LogicJSONNumber(m_value824[i + 2]));
					unitObject.Put("hp", new LogicJSONNumber(m_value824[i + 3]));
					unitObject.Put("lvl", new LogicJSONNumber(m_value824[i + 4]));
					unitArray.Add(unitObject);
				}

				return unitArray;
			}

			for (int i = 0; i < m_value816.Size(); i++)
			{
				LogicCharacter character = m_value816[i];

				if (!character.IsAlive())
				{
					continue;
				}

				LogicTile tile = character.GetTileMap().GetTile(character.GetX() >> 9, character.GetY() >> 9);

				// A unit that would come back in the water or in a wall is gone.
				if (tile != null && (character.IsFlying() || !tile.IsWater() && tile.GetWall() == null))
				{
					LogicJSONObject unitObject = new LogicJSONObject();

					unitObject.Put("id", new LogicJSONNumber(character.GetData().GetGlobalID()));
					unitObject.Put("hp", new LogicJSONNumber(character.GetHitpointComponent().GetHitpoints() / 100));
					unitObject.Put("lvl", new LogicJSONNumber(character.GetUpgradeLevel()));
					unitObject.Put("x", new LogicJSONNumber(character.GetX()));
					unitObject.Put("y", new LogicJSONNumber(character.GetY()));
					unitArray.Add(unitObject);
				}
			}

			return unitArray;
		}

		/// <summary>A ruin that was just repaired is still in the village, but not in its save.</summary>
		private LogicJSONArray SaveRuins()
		{
			LogicArrayList<LogicGameObject> ruins = m_gameObjects[(int)LogicGameObjectType.COMPOUND_BUILDING];
			LogicJSONArray jsonArray = new LogicJSONArray(ruins.Size());

			for (int i = 0; i < ruins.Size(); i++)
			{
				if (!ruins[i].ShouldDestruct())
				{
					LogicJSONObject jsonObject = new LogicJSONObject();

					jsonObject.Put("data", new LogicJSONNumber(ruins[i].GetData().GetGlobalID()));
					jsonObject.Put("id", new LogicJSONNumber(ruins[i].GetGlobalID()));
					ruins[i].Save(jsonObject, m_villageType);

					jsonArray.Add(jsonObject);
				}
			}

			return jsonArray;
		}

		private LogicJSONArray SaveGameObjects(LogicGameObjectType gameObjectType, int layoutId, bool onlyPlaced, bool saveState, int stage)
		{
			LogicArrayList<LogicGameObject> gameObjects = m_gameObjects[(int)gameObjectType];
			LogicJSONArray jsonArray = new LogicJSONArray(gameObjects.Size());

			for (int i = 0; i < gameObjects.Size(); i++)
			{
				LogicVector2 position = gameObjects[i].GetPositionLayout(layoutId, false);

				if (!onlyPlaced || position.m_x != -1 && position.m_y != -1)
				{
					SaveGameObjectSnapshot(jsonArray, gameObjects[i], layoutId, saveState, stage);
				}
			}

			return jsonArray;
		}

		/// <summary>v17.360.13 LogicGameObjectManager::saveGOSnapshot. The Builder Base saves one stage at a time.</summary>
		private void SaveGameObjectSnapshot(LogicJSONArray jsonArray, LogicGameObject gameObject, int layoutId, bool saveState, int stage)
		{
			if (m_villageType == 1 && gameObject.GetStage() != stage)
			{
				return;
			}

			LogicJSONObject jsonObject = new LogicJSONObject();

			jsonObject.Put("data", new LogicJSONNumber(gameObject.GetData().GetGlobalID()));
			jsonObject.Put("id", new LogicJSONNumber(gameObject.GetGlobalID()));
			gameObject.SaveToSnapshot(jsonObject, layoutId, saveState);
			jsonArray.Add(jsonObject);
		}

		public LogicJSONArray SaveGameObjects(LogicGameObjectType gameObjectType)
		{
			LogicArrayList<LogicGameObject> gameObjects = m_gameObjects[(int)gameObjectType];
			LogicJSONArray jsonArray = new LogicJSONArray(gameObjects.Size());

			for (int i = 0, cnt = gameObjects.Size(); i < cnt; i++)
			{
				LogicGameObject gameObject = gameObjects[i];
				LogicJSONObject jsonObject = new LogicJSONObject();

				jsonObject.Put("data", new LogicJSONNumber(gameObject.GetData().GetGlobalID()));
				jsonObject.Put("id", new LogicJSONNumber(gameObject.GetGlobalID()));
				gameObject.Save(jsonObject, m_villageType);
				jsonArray.Add(jsonObject);
			}

			return jsonArray;
		}

		public LogicJSONArray SaveObstacles()
		{
			LogicArrayList<LogicGameObject> gameObjects = m_gameObjects[(int)LogicGameObjectType.OBSTACLE];
			LogicJSONArray jsonArray = new LogicJSONArray(gameObjects.Size());

			for (int i = 0, cnt = gameObjects.Size(); i < cnt; i++)
			{
				LogicObstacle gameObject = (LogicObstacle)gameObjects[i];

				if (!gameObject.IsFadingOut())
				{
					LogicJSONObject jsonObject = new LogicJSONObject();

					jsonObject.Put("data", new LogicJSONNumber(gameObject.GetData().GetGlobalID()));
					jsonObject.Put("id", new LogicJSONNumber(gameObject.GetGlobalID()));
					gameObject.Save(jsonObject, m_villageType);
					jsonArray.Add(jsonObject);
				}
			}

			return jsonArray;
		}

		public LogicJSONArray SaveGameObjects(LogicGameObjectType gameObjectType, int layoutId)
		{
			LogicArrayList<LogicGameObject> gameObjects = m_gameObjects[(int)gameObjectType];
			LogicJSONArray jsonArray = new LogicJSONArray(gameObjects.Size());

			for (int i = 0, cnt = gameObjects.Size(); i < cnt; i++)
			{
				LogicGameObject gameObject = gameObjects[i];
				LogicJSONObject jsonObject = new LogicJSONObject();

				jsonObject.Put("data", new LogicJSONNumber(gameObject.GetData().GetGlobalID()));
				jsonObject.Put("id", new LogicJSONNumber(gameObject.GetGlobalID()));
				gameObject.SaveToSnapshot(jsonObject, layoutId);
				jsonArray.Add(jsonObject);
			}

			return jsonArray;
		}

		public LogicJSONArray SaveObstacles(int layoutId)
		{
			LogicArrayList<LogicGameObject> gameObjects = m_gameObjects[(int)LogicGameObjectType.OBSTACLE];
			LogicJSONArray jsonArray = new LogicJSONArray(gameObjects.Size());

			for (int i = 0, cnt = gameObjects.Size(); i < cnt; i++)
			{
				LogicObstacle gameObject = (LogicObstacle)gameObjects[i];

				if (!gameObject.IsFadingOut())
				{
					LogicJSONObject jsonObject = new LogicJSONObject();

					jsonObject.Put("data", new LogicJSONNumber(gameObject.GetData().GetGlobalID()));
					jsonObject.Put("id", new LogicJSONNumber(gameObject.GetGlobalID()));
					gameObject.SaveToSnapshot(jsonObject, layoutId);
					jsonArray.Add(jsonObject);
				}
			}

			return jsonArray;
		}

		public LogicBuilding GetClockTower()
		{
			return m_clockTower;
		}

		public LogicBuilding GetAllianceCastle()
		{
			return m_allianceCastle;
		}

		public LogicAlliancePortal GetAlliancePortal()
		{
			return m_alliancePortal;
		}

		public LogicVillageObject GetShipyard()
		{
			return m_shipyard;
		}

		public LogicBuilding GetLaboratory()
		{
			return m_laboratory;
		}

		public LogicBuilding GetSeasonalDefenseBuilding()
		{
			return m_seasonalDefenseBuilding;
		}

		/// <summary>The Hero Hall, once it has been built.</summary>
		public LogicBuilding GetHeroTavern()
		{
			if (m_heroTavern != null && m_heroTavern.IsConstructing() && !m_heroTavern.IsUpgrading())
			{
				return null;
			}

			return m_heroTavern;
		}

		/// <summary>The hero that the player controls directly.</summary>
		public LogicCharacter GetValue848()
		{
			return m_value848;
		}

		public void SetValue848(LogicCharacter character)
		{
			m_value848 = character;
		}

		public LogicBuilding GetPetShop()
		{
			return m_petShop;
		}

		public LogicBuilding GetBlacksmith()
		{
			return m_blacksmith;
		}

		/// <summary>The stage gate of every stage, null where there is none.</summary>
		public LogicArrayList<LogicVillageObject> GetValue576()
		{
			return m_value576;
		}

		public void ClearRecalledUnits()
		{
			m_value608.Clear();
			m_value624.Clear();
		}

		public LogicArrayList<LogicArrayList<LogicCharacter>> GetRecalledUnitLists(bool value624)
		{
			return value624 ? m_value624 : m_value608;
		}

		public void AddRecalledUnits(LogicArrayList<LogicCharacter> units, bool value624)
		{
			GetRecalledUnitLists(value624).Add(units);
		}

		public LogicGameObject GetFirstWallPiece()
		{
			LogicArrayList<LogicGameObject> buildings = m_gameObjects[(int)LogicGameObjectType.BUILDING];

			for (int i = 0; i < buildings.Size(); i++)
			{
				if (buildings[i].IsWall())
				{
					return buildings[i];
				}
			}

			return null;
		}

		/// <summary>The building of a hero: the one that is made for it, or the one that it stands on.</summary>
		public LogicBuilding GetAltarForHeroData(LogicHeroData data, bool compareBuildingData)
		{
			LogicArrayList<LogicGameObject> buildings = m_gameObjects[(int)LogicGameObjectType.BUILDING];

			for (int i = 0; i < buildings.Size(); i++)
			{
				if (buildings[i].GetGameObjectType() == LogicGameObjectType.BUILDING)
				{
					LogicBuilding building = (LogicBuilding)buildings[i];

					if (compareBuildingData
						? building.GetBuildingData().GetHeroData() == data
						: building.GetHeroBaseComponent() != null && building.GetHeroBaseComponent().GetHeroData() == data)
					{
						return building;
					}
				}
			}

			return null;
		}

		/// <summary>Gives the Builder Base attacker a living hero for the next stage.</summary>
		public void ReplaceDeadHero()
		{
			if (m_villageType != 1)
			{
				return;
			}

			LogicNpcAvatar trainerAvatar = LogicNpcAvatar.GetTrainerAvatar(m_level.GetHomeOwnerAvatar());

			if (trainerAvatar != null)
			{
				LogicBuilderBaseUnitSlot slot = trainerAvatar.GetBuilderBaseUnitSlot(LogicDataTables.GetBuilderBaseHeroSlot());
				LogicHeroData hero = trainerAvatar.GetFixedArmyHeroStage(m_level.GetStage());

				if (hero != null && hero != slot.Unit)
				{
					LogicData previous = slot.Unit;
					slot.Unit = hero;
					slot.UnitCount = 1;
					m_level.GetGameListener().BuilderBaseUnitsChanged(slot, previous);
				}
			}
			else
			{
				LogicAvatar visitorAvatar = m_level.GetVisitorAvatar();
				LogicCalendar calendar = m_level.GetCalendar();
				LogicDataTable heroTable = LogicDataTables.GetTable(LogicDataType.HERO);
				LogicBuilderBaseUnitSlot slot = visitorAvatar.GetBuilderBaseUnitSlot(LogicDataTables.GetBuilderBaseHeroSlot());

				if (slot != null && slot.Unit != null && slot.UnitCount == 0 && slot.GetUnits().Size() == 0)
				{
					for (int i = 0; i < heroTable.GetItemCount(); i++)
					{
						LogicHeroData hero = (LogicHeroData)heroTable.GetItemAt(i);

						if (hero.GetVillageType() == 1 && hero != slot.Unit && visitorAvatar.IsHeroAvailableForAttack(hero) && calendar.IsProductionEnabled(hero))
						{
							slot.Unit = hero;
							slot.UnitCount = 1;
							m_level.GetGameListener().BuilderBaseUnitsChanged(slot, hero);

							break;
						}
					}
				}
			}
		}

		// LogicGameObjectManager::setNextStageAttack (0x100B0DBDC)
		public void SetNextStageAttack(LogicJSONObject home)
		{
			if (m_villageType != 1)
				return;

			m_listener.ClearAllObjects();
			LogicNpcAvatar trainer = LogicNpcAvatar.GetTrainerAvatar(m_level.GetHomeOwnerAvatar());
			LogicAvatar army = trainer ?? m_level.GetVisitorAvatar();
			LogicArrayList<LogicGameObject> survivors = new LogicArrayList<LogicGameObject>(10);
			LogicArrayList<LogicGameObject> characters = GetGameObjects(LogicGameObjectType.CHARACTER);

			// Native pops the list from the back. This order also determines component iteration.
			while (characters.Size() > 0)
			{
				LogicCharacter unit = (LogicCharacter)characters[characters.Size() - 1];
				characters.Remove(characters.Size() - 1);
				if (!unit.CarriesOverToNextStage())
				{
					army.RemoveUnitFromBuilderBaseUnitSlot(unit);
					DestructGameObject(unit);
					continue;
				}

				unit.SetRecalled();
				unit.ResetHeroAbilityExtraPower();
				if (!unit.IsHero())
				{
					LogicHitpointComponent health = unit.GetHitpointComponent();
					LogicBuildingData recovery = LogicDataTables.GetRecoveryBuildingData();
					int level = trainer == null ? army.GetRecoveryBuildingLevel() : recovery.GetMaxUpgradeLevelForTownHallLevel(GetTownHall().GetUpgradeLevel());
					// The hitpoint component stores hundredths and adds whole hitpoints.
					health.AddHitpoints(health.GetMaxHitpoints() * recovery.GetHealthRecoveryPercent(level) / 10000);
					unit.GetListener().Healed();
				}

				LogicSpecialAbilityComponent abilities = unit.GetSpecialAbilityComponent();
				abilities?.DeactivateAbilities();
				abilities?.ResetCooldowns();
				unit.GetCombatComponent().SetWaitIdleTime(0);
				survivors.Add(unit);
			}

			m_gameObjects[(int)LogicGameObjectType.CHARACTER] = survivors;
			ReplaceDeadHero();
			LogicArrayList<LogicGameObject> projectiles = GetGameObjects(LogicGameObjectType.PROJECTILE);
			while (projectiles.Size() > 0)
			{
				LogicGameObject projectile = projectiles[projectiles.Size() - 1];
				projectiles.Remove(projectiles.Size() - 1);
				DestructGameObject(projectile);
			}

			LogicGameObjectType[] types = { LogicGameObjectType.BUILDING, LogicGameObjectType.OBSTACLE, LogicGameObjectType.TRAP, LogicGameObjectType.DECO, LogicGameObjectType.HERO_FLAG };
			m_value784 ??= new LogicArrayList<LogicGameObject>();
			foreach (LogicGameObjectType type in types)
			{
				LogicArrayList<LogicGameObject> objects = GetGameObjects(type);
				m_value784.AddAll(objects);
				objects.Clear();
			}

			m_componentManager.ClearComponents();
			for (int i = 0; i < survivors.Size(); i++)
			{
				for (int j = 0; j < LogicComponent.COMPONENT_TYPE_COUNT; j++)
				{
					LogicComponent component = survivors[i].GetComponent((LogicComponentType)j, false);
					if (component != null)
						m_componentManager.AddComponent(component);
				}
				m_listener.AddGameObject(survivors[i].GetListener());
			}

			foreach (string key in new[] { "buildings2", "traps2", "decos2", "heroFlags2", "obstacles2" })
			{
				LogicJSONArray objects = home.GetJSONArray(key);
				if (objects != null)
					LoadGameObjectsJsonArray(objects, true);
			}
			foreach (LogicGameObjectType type in types)
			{
				LogicArrayList<LogicGameObject> objects = GetGameObjects(type);
				for (int i = 0, size = objects.Size(); i < size; i++)
					objects[i].LoadingFinished();
			}
		}

		public void StageCompleted()
		{
			LogicArrayList<LogicGameObject> characters = m_gameObjects[(int)LogicGameObjectType.CHARACTER];

			for (int i = 0, size = characters.Size(); i < size; i++)
			{
				((LogicCharacter)characters[i]).OnStageCompleted();
			}

			if (m_level.GetLiveGlobalManager().GetDestroyProjectilesOnStageComplete())
			{
				LogicArrayList<LogicGameObject> projectiles = m_gameObjects[(int)LogicGameObjectType.PROJECTILE];

				while (projectiles.Size() > 0)
				{
					LogicGameObject projectile = projectiles[projectiles.Size() - 1];

					projectiles.Remove(projectiles.Size() - 1);
					DestructGameObject(projectile);
				}
			}
		}

		public LogicCharacter GetClosestAttackingHero(LogicVector2 position)
		{
			LogicArrayList<LogicGameObject> characters = m_gameObjects[(int)LogicGameObjectType.CHARACTER];
			LogicCharacter closestHero = null;
			int closestDistance = 0x7FFFFFFF;

			for (int i = 0; i < characters.Size(); i++)
			{
				LogicCharacter character = (LogicCharacter)characters[i];
				LogicHitpointComponent hitpointComponent = character.GetHitpointComponent();

				if (hitpointComponent != null && hitpointComponent.GetTeam() == 0 && hitpointComponent.GetHitpoints() >= 1 && character.IsHero())
				{
					int distance = position.GetDistance(character.GetPosition());

					if (distance < closestDistance)
					{
						closestHero = character;
						closestDistance = distance;
					}
				}
			}

			return closestHero;
		}
	}
}