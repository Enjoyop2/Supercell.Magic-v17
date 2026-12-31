namespace Supercell.Magic.Logic.GameObject
{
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

    public sealed class LogicGameObjectManager
    {
        private readonly int m_villageType;
        private readonly int[] m_gameObjectIds;
        private readonly LogicArrayList<string> m_unknownDecorations = new LogicArrayList<string>();

        private LogicLevel m_level;
        private LogicUnitProduction m_unitProduction;
        private LogicUnitProduction m_spellProduction;
        private LogicUnitProduction m_siegeProduction;
        private LogicGameObjectManagerListener m_listener;
        private LogicRandom m_obstacleRespawnRandom;
        private LogicRandom m_tallGrassRespawnRandom;
        private readonly LogicComponentManager m_componentManager;
        private readonly LogicArrayList<LogicGameObject>[] m_gameObjects;
        private bool m_refundFlags;
        private bool m_districtDefendersPending;

        private readonly LogicArrayList<LogicBuilding> m_barracks;
        private readonly LogicArrayList<LogicBuilding> m_darkBarracks;
        private readonly LogicArrayList<LogicVillageObject> m_villageObjectsByStage;
        private readonly LogicArrayList<LogicArrayList<LogicCharacter>> m_recalledUnitLists;
        private readonly LogicArrayList<LogicArrayList<LogicCharacter>> m_allianceRecalledUnitLists;
        private readonly LogicArrayList<LogicCharacter> m_districtDefenders;
        private readonly LogicArrayList<int> m_savedDistrictDefenders;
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
        private LogicArrayList<LogicGameObject> m_previousStageObjects;
        private LogicCharacter m_controlledHero;
        private LogicVillageObject m_forge;
        private LogicVillageObject m_shipyard;
        private LogicVillageObject m_rowBoat;
        private LogicVillageObject m_clanGate;
        private LogicObstacleData m_bonusGemboxData;
        private LogicSpecialObstacleSpawnData m_specialObstacleData;

        private LogicRect m_playArea;

        private int m_secondsFromLastRespawn;
        private int m_secondsFromLastTallGrassRespawn;
        private int m_specialObstacleDropSecs;
        private int m_specialObstaclePeriodSecs;
        private int m_obstacleClearCounter;
        private int m_gemBoxDropSecs;
        private int m_gemBoxPeriodSecs;
        private int m_unitProductionCount;

        public LogicGameObjectManager(LogicLevel level, int villageType)
        {
            this.m_level = level;
            this.m_villageType = villageType;

            this.m_gameObjectIds = new int[LogicGameObject.GAMEOBJECT_TYPE_COUNT];
            this.m_gameObjects = new LogicArrayList<LogicGameObject>[LogicGameObject.GAMEOBJECT_TYPE_COUNT];

            for (int i = 0; i < LogicGameObject.GAMEOBJECT_TYPE_COUNT; i++)
            {
                this.m_gameObjects[i] = new LogicArrayList<LogicGameObject>(32);
            }

            this.m_obstacleDiamondsReward = new LogicArrayList<int>(20);
            this.m_obstacleDiamondsRewardVillage2 = new LogicArrayList<int>(20);

            for (int i = 0; i < 20; i++)
            {
                this.m_obstacleDiamondsReward.Add(0);
                this.m_obstacleDiamondsRewardVillage2.Add(0);
            }

            this.m_obstacleDiamondsReward[1] = 3;
            this.m_obstacleDiamondsReward[3] = 1;
            this.m_obstacleDiamondsReward[4] = 2;
            this.m_obstacleDiamondsReward[6] = 1;
            this.m_obstacleDiamondsReward[7] = 1;
            this.m_obstacleDiamondsReward[10] = 3;
            this.m_obstacleDiamondsReward[11] = 1;
            this.m_obstacleDiamondsReward[13] = 2;
            this.m_obstacleDiamondsReward[14] = 2;
            this.m_obstacleDiamondsReward[17] = 3;
            this.m_obstacleDiamondsReward[19] = 1;
            this.m_obstacleDiamondsRewardVillage2[17] = -1;
            this.m_obstacleDiamondsRewardVillage2[10] = -1;
            this.m_obstacleDiamondsRewardVillage2[11] = -1;
            this.m_obstacleDiamondsRewardVillage2[3] = 2;
            this.m_obstacleDiamondsRewardVillage2[4] = 1;
            this.m_obstacleDiamondsRewardVillage2[5] = 1;
            this.m_obstacleDiamondsRewardVillage2[6] = 1;
            this.m_obstacleDiamondsRewardVillage2[13] = -1;
            this.m_obstacleDiamondsRewardVillage2[19] = -1;

            this.m_townHalls = new LogicArrayList<LogicBuilding>();
            this.m_barracks = new LogicArrayList<LogicBuilding>();
            this.m_darkBarracks = new LogicArrayList<LogicBuilding>();
            this.m_villageObjectsByStage = new LogicArrayList<LogicVillageObject>();
            this.m_recalledUnitLists = new LogicArrayList<LogicArrayList<LogicCharacter>>();
            this.m_allianceRecalledUnitLists = new LogicArrayList<LogicArrayList<LogicCharacter>>();
            this.m_districtDefenders = new LogicArrayList<LogicCharacter>();
            this.m_savedDistrictDefenders = new LogicArrayList<int>();
            this.m_bonusGemboxData = LogicDataTables.GetObstacleByName("Bonus Gembox", null);
            this.m_componentManager = new LogicComponentManager(level);
            this.m_listener = new LogicGameObjectManagerListener();
            this.m_obstacleRespawnRandom = new LogicRandom();
            this.m_tallGrassRespawnRandom = new LogicRandom();

            this.m_unitProduction = new LogicUnitProduction(level, LogicCombatItemData.COMBAT_ITEM_TYPE_CHARACTER, this.m_villageType);
            this.m_spellProduction = new LogicUnitProduction(level, LogicCombatItemData.COMBAT_ITEM_TYPE_SPELL, this.m_villageType);
            this.m_siegeProduction = new LogicUnitProduction(level, LogicCombatItemData.COMBAT_ITEM_TYPE_SIEGE_MACHINE, this.m_villageType);
        }

        public void Destruct()
        {
            this.m_unknownDecorations.Destruct();
            for (int i = 0; i < LogicGameObject.GAMEOBJECT_TYPE_COUNT; i++)
            {
                LogicArrayList<LogicGameObject> gameObjects = this.m_gameObjects[i];

                if (gameObjects != null)
                {
                    for (int j = gameObjects.Size() - 1; j >= 0; j--)
                    {
                        gameObjects[j].Destruct();
                        gameObjects.Remove(j);
                    }

                    this.m_gameObjects[i] = null;
                }
            }

            this.m_barracks.Clear();
            this.m_darkBarracks.Clear();
            this.m_villageObjectsByStage.Clear();
            this.m_recalledUnitLists.Clear();
            this.m_allianceRecalledUnitLists.Clear();
            this.m_districtDefenders.Clear();
            this.m_savedDistrictDefenders.Clear();

            if (this.m_unitProduction != null)
            {
                this.m_unitProduction.Destruct();
                this.m_unitProduction = null;
            }

            if (this.m_spellProduction != null)
            {
                this.m_spellProduction.Destruct();
                this.m_spellProduction = null;
            }

            if (this.m_siegeProduction != null)
            {
                this.m_siegeProduction.Destruct();
                this.m_siegeProduction = null;
            }

            this.m_listener = null;
            this.m_obstacleRespawnRandom = null;
            this.m_tallGrassRespawnRandom = null;
            this.m_level = null;
            this.m_allianceCastle = null;
            this.m_clockTower = null;
            this.m_townHalls = null;
            this.m_laboratory = null;
            this.m_petShop = null;
            this.m_blacksmith = null;
            this.m_heroTavern = null;
            this.m_spellForge = null;
            this.m_darkSpellForge = null;
            this.m_lootCart = null;
            this.m_forge = null;
            this.m_shipyard = null;
            this.m_rowBoat = null;
            this.m_clanGate = null;
            this.m_bonusGemboxData = null;
            this.m_specialObstacleData = null;
        }

        public void SetPlayArea(LogicRect playArea)
        {
            this.m_playArea = playArea;
        }

        public bool AddGameObject(LogicGameObject gameObject, int globalId)
        {
            LogicGameObjectType gameObjectType = gameObject.GetGameObjectType();

            if (!gameObject.GetData().IsEnabledInVillageType(this.m_villageType))
            {
                Debugger.Error(string.Format("Invalid item in level for villageType {0} DataId: {1}", this.m_villageType, gameObject.GetData().GetGlobalID()));
            }

            bool capitalLevel = this.m_level.GetCapitalDistrict() != null;

            if (capitalLevel != gameObject.IsCapitalObject() && !gameObject.IsHero())
            {
                Debugger.Error(string.Format(capitalLevel ? "Only capital items allowed in level. DataId: {0}" : "Tried to add capital item to level. DataId: {0}", gameObject.GetData().GetGlobalID()));
            }

            if (globalId == -1)
            {
                globalId = this.GenerateGameObjectGlobalID(gameObject);
            }
            else
            {
                int table = GlobalID.GetClassID(globalId);
                int idx = GlobalID.GetInstanceID(globalId);

                if (table - 500 != (int) gameObjectType)
                {
                    Debugger.Error(string.Format("LogicGameObjectManager::addGameObject with global ID {0}, doesn't have right index", globalId));
                }

                if (this.GetGameObjectByID(globalId) != null)
                {
                    Debugger.Error(string.Format("LogicGameObjectManager::addGameObject with global ID {0}, global ID already taken", globalId));
                }

                if (this.m_gameObjectIds[(int) gameObjectType] <= idx)
                {
                    this.m_gameObjectIds[(int) gameObjectType] = idx + 1;
                }
            }

            gameObject.SetGlobalID(globalId);

            LogicRandom random = new LogicRandom(this.m_level.GetGameMode().GetStartTime() + globalId);
            random.Rand(0x7fffffff);
            random.Rand(0x7fffffff);
            random.Rand(0x7fffffff);
            gameObject.SetSeed(random.Rand(0x7fffffff));

            if (!this.IsInsideVillage(gameObject))
            {
                switch (gameObjectType)
                {
                    case LogicGameObjectType.BUILDING:
                        this.m_level.AddUnplacedBuilding(new LogicDataSlot(gameObject.GetData(), ((LogicBuilding) gameObject).GetUpgradeLevel()));
                        return false;
                    case LogicGameObjectType.TRAP:
                        this.m_level.AddUnplacedBuilding(new LogicDataSlot(gameObject.GetData(), ((LogicTrap) gameObject).GetUpgradeLevel()));
                        return false;
                    case LogicGameObjectType.HERO_FLAG:
                        this.m_level.AddUnplacedBuilding(new LogicDataSlot(gameObject.GetData(), 0));
                        return false;
                    case LogicGameObjectType.OBSTACLE when ((LogicObstacle) gameObject).IsShoveled():
                    case LogicGameObjectType.DECO:
                        gameObject.SetPositionXY(-1 << 9, -1 << 9, 0);
                        break;
                }
            }

            if (gameObjectType == LogicGameObjectType.BUILDING)
            {
                LogicBuilding building = (LogicBuilding) gameObject;
                LogicBuildingData buildingData = building.GetBuildingData();

                if (buildingData.IsAllianceCastle())
                {
                    this.m_allianceCastle = building;
                }

                if (buildingData.GetUnitProduction(0) >= 1)
                {
                    if (!buildingData.IsForgesSpells())
                    {
                        if (buildingData.GetProducesUnitsOfType() == 1)
                        {
                            this.m_barracks.Add(building);
                        }
                        else if (buildingData.GetProducesUnitsOfType() == 2)
                        {
                            this.m_darkBarracks.Add(building);
                        }
                    }
                }

                if (buildingData.IsClockTower())
                {
                    this.m_clockTower = building;
                }

                if (buildingData.IsTownHall() || buildingData.IsTownHallVillage2() || buildingData.IsOutpost())
                {
                    this.SetTownHall(building.GetStage(), building);
                }

                if (buildingData.IsWorkerBuilding() || buildingData.IsTownHallVillage2() || buildingData.IsOutpost())
                {
                    this.m_level.GetWorkerManagerById(this.m_villageType).AddWorker(building);
                }

                if (buildingData.IsLaboratory())
                {
                    this.m_laboratory = building;
                }

                if (buildingData.IsPetShop())
                {
                    this.m_petShop = building;
                }

                if (buildingData.IsBlacksmith())
                {
                    this.m_blacksmith = building;
                }

                if (buildingData.IsSeasonalDefense())
                {
                    this.m_seasonalDefenseBuilding = building;
                }

                if (buildingData.IsHeroTavern())
                {
                    this.m_heroTavern = building;
                }

                if (buildingData.GetUnitProduction(0) >= 1)
                {
                    this.m_unitProductionCount += 1;
                }

                if (buildingData.HasUpgradeTasks() && !building.IsMaxUpgradeLevel())
                {
                    this.m_level.GetUpgradeTaskManager().AddTasks(building, LogicDataTables.GetUpgradeTaskTable());
                }

                if (buildingData.IsForgesSpells())
                {
                    int unitsOfType = buildingData.GetProducesUnitsOfType();

                    if (unitsOfType == 1)
                    {
                        this.m_darkSpellForge = building;
                    }
                    else
                    {
                        this.m_spellForge = building;
                    }
                }
            }
            else if (gameObjectType == LogicGameObjectType.ALLIANCE_PORTAL)
            {
                this.m_alliancePortal = (LogicAlliancePortal) gameObject;
            }
            else if (gameObjectType == LogicGameObjectType.VILLAGE_OBJECT)
            {
                LogicVillageObject villageObject = (LogicVillageObject) gameObject;
                LogicVillageObjectData villageObjectData = villageObject.GetVillageObjectData();

                if (villageObjectData.IsShipyard())
                {
                    this.m_shipyard = villageObject;
                }

                if (villageObjectData.IsRowBoat())
                {
                    this.m_rowBoat = villageObject;
                }

                if (villageObjectData.IsClanGate())
                {
                    this.m_clanGate = villageObject;
                }

                if (villageObjectData.IsLootCart())
                {
                    this.m_lootCart = villageObject;
                }

                if (villageObjectData.IsForge())
                {
                    this.m_forge = villageObject;
                }

                if (villageObjectData.GetGoToStage() >= 1)
                {
                    while (this.m_villageObjectsByStage.Size() <= villageObject.GetStage() + 1)
                    {
                        this.m_villageObjectsByStage.Add(null);
                    }

                    this.m_villageObjectsByStage[villageObject.GetStage()] = villageObject;
                }
            }

            this.m_gameObjects[(int) gameObject.GetGameObjectType()].Add(gameObject);

            if (this.m_level.GetVillageType() == this.m_villageType)
            {
                gameObject.GetTileMap().AddGameObject(gameObject);
                this.m_listener.AddGameObject(gameObject);

                if (gameObject.GetGameObjectType() == LogicGameObjectType.CHARACTER)
                {
                    this.m_level.GetBattleGrid().AddCharacter((LogicCharacter) gameObject);
                }
            }

            return true;
        }

        private bool IsInsideVillage(LogicGameObject gameObject)
        {
            if (this.m_villageType == 1 && this.m_level.IsBeforeBuilderBaseStages())
            {
                return true;
            }

            LogicGameObjectType type = gameObject.GetGameObjectType();

            if (type != LogicGameObjectType.BUILDING && type != LogicGameObjectType.TRAP && type != LogicGameObjectType.OBSTACLE &&
                type != LogicGameObjectType.DECO && type != LogicGameObjectType.COMPOUND_BUILDING && type != LogicGameObjectType.HERO_FLAG)
            {
                return true;
            }

            LogicRect area = this.m_playArea != null && (type == LogicGameObjectType.BUILDING || type == LogicGameObjectType.TRAP)
                ? this.m_playArea
                : new LogicRect(0, 0, this.m_level.GetWidthInTiles(this.m_villageType), this.m_level.GetHeightInTiles(this.m_villageType));

            int x = gameObject.GetTileX();
            int y = gameObject.GetTileY();

            return area.IsInside(x, y) && area.IsInside(x + gameObject.GetWidthInTiles(), y + gameObject.GetHeightInTiles());
        }

        public void RemoveGameObject(LogicGameObject gameObject)
        {
            LogicArrayList<LogicGameObject> gameObjects = this.m_gameObjects[(int) gameObject.GetGameObjectType()];

            for (int i = 0; i < gameObjects.Size(); i++)
            {
                if (gameObjects[i].GetGlobalID() == gameObject.GetGlobalID())
                {
                    LogicGameObject removedGameObject = gameObjects[i];

                    gameObjects.Remove(i);
                    this.DestructGameObject(removedGameObject);

                    break;
                }
            }
        }

        public void DestructGameObject(LogicGameObject gameObject)
        {
            LogicGameObjectType gameObjectType = gameObject.GetGameObjectType();

            if (this.m_level.GetVillageType() == this.m_villageType)
            {
                gameObject.GetTileMap().RemoveGameObject(gameObject);
                this.m_level.GetBattleGrid().RemoveGameObject(gameObject);
            }

            this.m_listener.RemoveGameObject(gameObject);

            for (int i = 0; i < this.m_townHalls.Size(); i++)
            {
                if (this.m_townHalls[i] == gameObject)
                {
                    this.m_townHalls[i] = null;
                }
            }

            if (this.m_clockTower == gameObject)
            {
                this.m_clockTower = null;
            }

            if (gameObjectType == LogicGameObjectType.BUILDING)
            {
                LogicBuildingData buildingData = ((LogicBuilding) gameObject).GetBuildingData();

                if (buildingData.IsWorkerBuilding() || buildingData.IsTownHallVillage2() || buildingData.IsOutpost())
                {
                    this.m_level.GetWorkerManagerById(this.m_villageType).RemoveWorker(gameObject);
                }

                if (buildingData.HasUpgradeTasks())
                {
                    this.m_level.GetUpgradeTaskManager().RemoveTasks(gameObject);
                }

                if (buildingData.GetUnitProduction(0) > 0)
                {
                    this.m_unitProductionCount -= 1;

                    if (!buildingData.IsForgesSpells())
                    {
                        if (buildingData.GetProducesUnitsOfType() == 1)
                        {
                            for (int i = 0; i < this.m_barracks.Size(); i++)
                            {
                                if (this.m_barracks[i] == gameObject)
                                {
                                    this.m_barracks.Remove(i);
                                    break;
                                }
                            }
                        }
                        else if (buildingData.GetProducesUnitsOfType() == 2)
                        {
                            for (int i = 0; i < this.m_darkBarracks.Size(); i++)
                            {
                                if (this.m_darkBarracks[i] == gameObject)
                                {
                                    this.m_darkBarracks.Remove(i);
                                    break;
                                }
                            }
                        }
                    }
                }
            }

            if (this.m_allianceCastle == gameObject)
            {
                this.m_allianceCastle = null;
            }

            if (this.m_petShop == gameObject)
            {
                this.m_petShop = null;
            }

            if (this.m_blacksmith == gameObject)
            {
                this.m_blacksmith = null;
            }

            if (this.m_seasonalDefenseBuilding == gameObject)
            {
                this.m_seasonalDefenseBuilding = null;
            }

            if (this.m_heroTavern == gameObject)
            {
                this.m_heroTavern = null;
            }

            if (this.m_laboratory == gameObject)
            {
                this.m_laboratory = null;
            }

            if (this.m_spellForge == gameObject)
            {
                this.m_spellForge = null;
            }

            if (this.m_darkSpellForge == gameObject)
            {
                this.m_darkSpellForge = null;
            }

            if (gameObjectType == LogicGameObjectType.VILLAGE_OBJECT && ((LogicVillageObject) gameObject).GetVillageObjectData().GetGoToStage() >= 1)
            {
                this.m_villageObjectsByStage[gameObject.GetStage()] = null;
            }

            gameObject.Destruct();

            this.RemoveGameObjectReferences(gameObject);
        }

        public void RefundFlags()
        {
            if (this.m_refundFlags && this.m_level.GetState() == 1)
            {
                LogicArrayList<LogicGameObject> decos = this.m_gameObjects[(int) LogicGameObjectType.DECO];
                LogicClientAvatar homeOwnerAvatar = (LogicClientAvatar) this.m_level.GetHomeOwnerAvatar();

                for (int i = decos.Size() - 1; i >= 0; i--)
                {
                    LogicDecoData data = ((LogicDeco) decos[i]).GetDecoData();

                    if (!data.IsNationalFlag())
                    {
                        continue;
                    }

                    this.RemoveGameObject(decos[i]);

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

            this.m_refundFlags = false;
        }

        public void RemoveExtraBarracks()
        {
            foreach (LogicArrayList<LogicBuilding> barracks in new[] { this.m_barracks, this.m_darkBarracks })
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

                    this.RemoveGameObject(removed);
                }

                this.m_level.GetHomeOwnerAvatar().SetProductionBuildingLevel(best);
            }
        }

        public bool IsWarLayoutValid()
        {
            int warLayout = this.m_level.GetWarLayout();

            return LogicGamePlayUtil.IsValidLayoutWar(this.m_level, this.m_villageType, warLayout) > 4 && this.m_allianceCastle != null &&
                   LogicGamePlayUtil.IsInGameArea(this.m_level, this.m_allianceCastle, this.m_allianceCastle.GetPositionLayout(warLayout, false));
        }

        public bool IsLayoutValidForLegends(int layoutId)
        {
            return LogicGamePlayUtil.IsValidLayoutWar(this.m_level, this.m_villageType, layoutId) >= LogicDataTables.GetGlobals().GetMinBuildingsForValidLegendLayout();
        }

        private void RemoveGameObjectReferences(LogicGameObject gameObject)
        {
            if (gameObject.GetGameObjectType() == LogicGameObjectType.CHARACTER)
            {
                int persistedIndex = this.m_districtDefenders.IndexOf((LogicCharacter) gameObject);

                if (persistedIndex != -1)
                {
                    this.m_districtDefenders.Remove(persistedIndex);
                }

                for (int i = 0; i < 2; i++)
                {
                    LogicArrayList<LogicArrayList<LogicCharacter>> recalledUnitLists = this.GetRecalledUnitLists(i == 1);

                    for (int j = 0; j < recalledUnitLists.Size(); j++)
                    {
                        int index = recalledUnitLists[j].IndexOf((LogicCharacter) gameObject);

                        if (index != -1)
                        {
                            recalledUnitLists[j].Remove(index);
                        }
                    }
                }
            }

            for (int i = 0; i < LogicGameObject.GAMEOBJECT_TYPE_COUNT; i++)
            {
                LogicArrayList<LogicGameObject> gameObjects = this.m_gameObjects[i];

                for (int j = 0; j < gameObjects.Size(); j++)
                {
                    gameObjects[j].RemoveGameObjectReferences(gameObject);
                }
            }

            for (int i = 0; i < 2; i++)
            {
                this.m_level.GetWorkerManagerById(i).RemoveGameObjectReference(gameObject);
            }

            this.m_componentManager.RemoveGameObjectReferences(gameObject);

            if (this.m_lootCart == gameObject)
            {
                this.m_lootCart = null;
            }

            if (this.m_controlledHero == gameObject)
            {
                this.m_controlledHero = null;
            }
        }

        public int GenerateGameObjectGlobalID(LogicGameObject gameObject)
        {
            LogicGameObjectType type = gameObject.GetGameObjectType();

            if ((int) type >= LogicGameObject.GAMEOBJECT_TYPE_COUNT)
            {
                Debugger.Error("LogicGameObjectManager::generateGameObjectGlobalID(). Index is out of bounds.");
            }

            return GlobalID.CreateGlobalID((int) type + 500, this.m_gameObjectIds[(int) type]++);
        }

        public LogicArrayList<LogicGameObject> GetGameObjects(LogicGameObjectType index)
        {
            return this.m_gameObjects[(int) index];
        }

        public LogicGameObject GetGameObjectByID(int globalId)
        {
            int gameObjectType = GlobalID.GetClassID(globalId) - 500;

            if (gameObjectType < 0 || gameObjectType >= this.m_gameObjects.Length)
            {
                return null;
            }

            LogicArrayList<LogicGameObject> gameObjects = this.m_gameObjects[gameObjectType];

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
                LogicArrayList<LogicGameObject> gameObjects = this.m_gameObjects[i];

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
                count += this.m_gameObjects[i].Size();
            }

            return count;
        }

        public LogicGameObject GetFirstGameObjectByData(LogicData data)
        {
            LogicGameObjectType gameObjectType = LogicGameObjectFactory.GetGameObjectType(data.GetDataType());

            if (gameObjectType != (LogicGameObjectType) (-1))
            {
                LogicArrayList<LogicGameObject> gameObjects = this.m_gameObjects[(int) gameObjectType];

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

        public int GetGameObjectIndex(LogicGameObject gameObject)
        {
            LogicArrayList<LogicGameObject> gameObjects = this.m_gameObjects[(int) gameObject.GetGameObjectType()];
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

        public int GetGameObjectCountByData(LogicData data, int stage = -1)
        {
            int cnt = 0;

            for (int i = 0; i < LogicGameObject.GAMEOBJECT_TYPE_COUNT; i++)
            {
                LogicArrayList<LogicGameObject> gameObjects = this.m_gameObjects[i];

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

        public int GetBuildingTypeCountByLayout(LogicData data, int layoutId)
        {
            LogicArrayList<LogicGameObject> buildings = this.m_gameObjects[(int) LogicGameObjectType.BUILDING];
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
            return this.GetGearUpBuildingCount(null);
        }

        public int GetGearUpBuildingCount(LogicBuildingData data)
        {
            LogicArrayList<LogicGameObject> gameObjects = this.m_gameObjects[(int) LogicGameObjectType.BUILDING];
            int cnt = 0;

            for (int i = 0; i < gameObjects.Size(); i++)
            {
                LogicBuilding building = (LogicBuilding) gameObjects[i];

                if ((data == null || building.GetData() == data) && (building.GetGearLevel() > 0 || building.IsGearing()))
                {
                    cnt += 1;
                }
                else
                {
                    LogicMergeRequirement mergeRequirement = building.GetBuildingData().GetMergeRequirements(0);

                    for (int j = 0; mergeRequirement != null && j < mergeRequirement.GetBuildings().Size(); j++)
                    {
                        cnt += (data == null || mergeRequirement.GetBuildings()[j] == data) && mergeRequirement.GetGearUpLevels()[j] != 0 ? 1 : 0;
                    }
                }
            }

            return cnt;
        }

        public int GetTallGrassCount()
        {
            LogicArrayList<LogicGameObject> gameObjects = this.m_gameObjects[(int) LogicGameObjectType.OBSTACLE];
            int count = 0;

            for (int i = 0; i < gameObjects.Size(); i++)
            {
                LogicObstacle obstacle = (LogicObstacle) gameObjects[i];

                if (obstacle.GetObstacleData().IsTallGrass())
                {
                    ++count;
                }
            }

            return count;
        }

        public int GetHighestBuildingLevel(LogicBuildingData data)
        {
            return this.GetHighestBuildingLevel(data, false);
        }

        public int GetBarrackCount()
        {
            if (this.m_barracks != null)
            {
                return this.m_barracks.Size();
            }

            return 0;
        }

        public int GetDarkBarrackCount()
        {
            if (this.m_darkBarracks != null)
            {
                return this.m_darkBarracks.Size();
            }

            return 0;
        }

        public LogicGameObject GetBarrack(int idx)
        {
            return this.m_barracks[idx];
        }

        public LogicGameObject GetDarkBarrack(int idx)
        {
            return this.m_darkBarracks[idx];
        }

        public int GetHighestBuildingLevel(LogicBuildingData data, bool completeProduction)
        {
            LogicArrayList<LogicGameObject> gameObjects = this.m_gameObjects[(int) LogicGameObjectType.BUILDING];
            int maxLevel = -1;

            for (int i = 0; i < gameObjects.Size(); i++)
            {
                if (gameObjects[i].GetData() == data)
                {
                    LogicBuilding building = (LogicBuilding) gameObjects[i];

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
            LogicArrayList<LogicGameObject> gameObjects = this.m_gameObjects[(int) LogicGameObjectType.BUILDING];
            LogicBuilding highestBuilding = null;

            for (int i = 0; i < gameObjects.Size(); i++)
            {
                if (gameObjects[i].GetData() == data)
                {
                    LogicBuilding building = (LogicBuilding) gameObjects[i];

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
            return this.m_componentManager;
        }

        public LogicBuilding GetTownHall(int stage = 0)
        {
            return stage < this.m_townHalls.Size() ? this.m_townHalls[stage] : null;
        }

        private void SetTownHall(int stage, LogicBuilding building)
        {
            while (this.m_townHalls.Size() <= stage)
            {
                this.m_townHalls.Add(null);
            }

            this.m_townHalls[stage] = building;
        }

        public LogicUnitProduction GetUnitProduction(int combatItemType)
        {
            switch (combatItemType)
            {
                case LogicCombatItemData.COMBAT_ITEM_TYPE_CHARACTER:
                    return this.m_unitProduction;
                case LogicCombatItemData.COMBAT_ITEM_TYPE_SPELL:
                    return this.m_spellProduction;
                case LogicCombatItemData.COMBAT_ITEM_TYPE_SIEGE_MACHINE:
                    return this.m_siegeProduction;
                default:
                    return null;
            }
        }

        public bool UnitFinished(LogicUnitProductionComponent component)
        {
            LogicAvatar homeOwnerAvatar = this.m_level.GetHomeOwnerAvatar();
            int productionType = component.GetProductionType();
            int freeHousing = this.m_componentManager.GetTotalMaxHousing(productionType);
            var owned = homeOwnerAvatar.GetCombatItemCount(productionType);
            for (int i = 0; owned != null && i < owned.Size(); i++)
            {
                var item = (LogicCombatItemData) owned[i].GetData();
                int level = homeOwnerAvatar.GetUnitUpgradeLevel(item);
                freeHousing -= item.GetClampedIntegerValue("HousingSpace", LogicMath.Max(0, level)) * owned[i].GetCount();
            }

            LogicUnitProductionComponent finished = component;
            LogicCombatItemData data = component.GetCurrentlyTrainedUnit();

            if (LogicDataTables.GetGlobalByName("UNIT_PRODUCTION_FIND_BIGGEST", null).GetBooleanValue())
            {
                LogicArrayList<LogicComponent> components = this.m_componentManager.GetComponents(LogicComponentType.UNIT_PRODUCTION);
                finished = null;
                int largest = -1;

                for (int i = 0; i < components.Size(); i++)
                {
                    LogicUnitProductionComponent other = (LogicUnitProductionComponent) components[i];
                    LogicCombatItemData unit = other.GetCurrentlyTrainedUnit();
                    if (other.GetProductionType() != productionType || unit == null)
                    {
                        continue;
                    }

                    int housing = unit.GetClampedIntegerValue("HousingSpace", homeOwnerAvatar.GetUnitUpgradeLevel(unit));
                    if (housing <= freeHousing && housing > largest)
                    {
                        finished = other;
                        data = unit;
                        largest = housing;
                    }
                }
            }

            if (finished == null || data == null)
            {
                return false;
            }

            LogicComponentFilter filter = new LogicComponentFilter();
            filter.SetComponentType(LogicComponentType.UNIT_STORAGE);

            LogicGameObject parent = finished.GetParent();

            while (this.m_componentManager.GetClosestComponent(parent.GetX(), parent.GetY(), filter) is LogicUnitStorageComponent storage)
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

        public void UnitFinished(LogicCombatItemData data, LogicBuilding building)
        {
            LogicComponentFilter filter = new LogicComponentFilter();
            filter.SetComponentType(LogicComponentType.UNIT_STORAGE);

            while (this.m_componentManager.GetClosestComponent(building.GetX(), building.GetY(), filter) is LogicUnitStorageComponent storage)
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
            return this.m_spellProduction;
        }

        public LogicUnitProduction GetUnitProduction()
        {
            return this.m_unitProduction;
        }

        public LogicVillageObject GetLootCart()
        {
            return this.m_lootCart;
        }

        public LogicVillageObject GetForge()
        {
            return this.m_forge;
        }

        public void GetChecksum(ChecksumHelper checksum, bool includeGameObjects)
        {
            checksum.StartObject("LogicGameObjectManager");
            checksum.WriteValue("numGameObjects", this.GetNumGameObjects());

            if (includeGameObjects)
            {
                for (int i = 0; i < LogicGameObject.GAMEOBJECT_TYPE_COUNT; i++)
                {
                    checksum.StartArray("type" + i);

                    for (int j = 0; j < this.m_gameObjects[i].Size(); j++)
                    {
                        this.m_gameObjects[i][j].GetChecksum(checksum, true);
                    }

                    checksum.EndArray();
                }
            }
            else
            {
                checksum.StartArray("type0");

                LogicArrayList<LogicGameObject> gameObjects = this.m_gameObjects[(int) LogicGameObjectType.BUILDING];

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
            return this.m_listener;
        }

        public void SetListener(LogicGameObjectManagerListener listener)
        {
            this.m_listener = listener;
        }

        public void Village2TownHallFixed()
        {
            LogicArrayList<LogicGameObject> gameObjects = this.m_gameObjects[(int) LogicGameObjectType.BUILDING];

            for (int i = 0; i < gameObjects.Size(); i++)
            {
                LogicBuilding building = (LogicBuilding) gameObjects[i];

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

        public void AddVillageObjects()
        {
            if (this.m_level.GetCapitalDistrict() != null)
            {
                return;
            }

            LogicDataTable dataTable = LogicDataTables.GetTable(LogicDataType.VILLAGE_OBJECT);

            for (int i = 0; i < dataTable.GetItemCount(); i++)
            {
                LogicVillageObjectData data = (LogicVillageObjectData) dataTable.GetItemAt(i);

                if (!data.IsEnabledInVillageType(this.m_villageType) || data.IsDisabled())
                {
                    continue;
                }

                for (int stage = 0, maxStage = this.m_level.GetMaxUnlockedStage(this.m_villageType); stage <= maxStage; stage++)
                {
                    if (data.IsEnabledOnStage(stage) && this.GetGameObjectCountByData(data, stage) == 0)
                    {
                        LogicGameObject villageObject = LogicGameObjectFactory.CreateGameObject(data, this.m_level, this.m_villageType, stage);
                        villageObject.SetInitialPosition((data.GetTileX100() << 9) / 100, (data.GetTileY100() << 9) / 100);
                        this.AddGameObject(villageObject, -1);
                    }
                }
            }
        }

        public void LoadingFinished()
        {
            this.RespawnObstacles();

            LogicArrayList<LogicGameObject> buildings = this.m_gameObjects[(int) LogicGameObjectType.BUILDING];

            for (int i = 0; i < buildings.Size(); i++)
            {
                buildings[i].LoadingFinished();
            }

            LogicArrayList<LogicGameObject> obstacles = this.m_gameObjects[(int) LogicGameObjectType.OBSTACLE];

            for (int i = 0; i < obstacles.Size(); i++)
            {
                obstacles[i].LoadingFinished();
            }

            LogicArrayList<LogicGameObject> traps = this.m_gameObjects[(int) LogicGameObjectType.TRAP];

            for (int i = 0; i < traps.Size(); i++)
            {
                traps[i].LoadingFinished();
            }

            LogicArrayList<LogicGameObject> decos = this.m_gameObjects[(int) LogicGameObjectType.DECO];

            for (int i = 0; i < decos.Size(); i++)
            {
                decos[i].LoadingFinished();
            }

            LogicArrayList<LogicGameObject> heroFlags = this.m_gameObjects[(int) LogicGameObjectType.HERO_FLAG];

            for (int i = 0; i < heroFlags.Size(); i++)
            {
                heroFlags[i].LoadingFinished();
            }

            LogicArrayList<LogicGameObject> villageObjects = this.m_gameObjects[(int) LogicGameObjectType.VILLAGE_OBJECT];

            for (int i = 0; i < villageObjects.Size(); i++)
            {
                villageObjects[i].LoadingFinished();
            }

            LogicArrayList<LogicGameObject> spells = this.m_gameObjects[(int) LogicGameObjectType.SPELL];

            for (int i = 0; i < spells.Size(); i++)
            {
                spells[i].LoadingFinished();
            }

            this.m_unitProduction.LoadingFinished();
            this.m_spellProduction.LoadingFinished();
            this.m_siegeProduction.LoadingFinished();
        }

        public void FastForwardTime(int secs)
        {
            this.m_secondsFromLastRespawn += secs;
            this.m_secondsFromLastTallGrassRespawn += secs;
            this.m_gemBoxDropSecs -= secs;
            this.m_specialObstacleDropSecs -= secs;

            if (secs > 0)
            {
                int secsSinceLastMaintenance = this.m_level.GetGameMode().GetSecondsSinceLastMaintenance();
                int offlineServerTime = -1;

                if (secsSinceLastMaintenance > 0)
                {
                    offlineServerTime = secs - secsSinceLastMaintenance;
                }

                int idx = 0;
                int passTimestamp = this.m_level.GetGameMode().GetCurrentTime() - secs;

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
                            LogicArrayList<LogicGameObject> gameObjects = this.m_gameObjects[i];

                            for (int j = 0; j < gameObjects.Size(); j++)
                            {
                                int tmp = gameObjects[j].GetMaxFastForwardTime();

                                if (tmp >= 0)
                                {
                                    maxFastForwardTime = LogicMath.Min(maxFastForwardTime, tmp);
                                }
                            }
                        }

                        if (this.m_villageType == 0)
                        {
                            int consumableTime = this.m_level.GetConsumableManager().GetMaxFastForwardTime();

                            if (consumableTime > 0)
                            {
                                maxFastForwardTime = LogicMath.Min(maxFastForwardTime, consumableTime);
                            }

                            if (this.m_level.GetGameMode().IsDebugFastForward())
                            {
                                int treatTime = this.m_level.GetIntermediateStorageManager().GetMaxFastForwardTime(passTimestamp);

                                if (treatTime > 0)
                                {
                                    maxFastForwardTime = LogicMath.Min(maxFastForwardTime, treatTime);
                                }
                            }
                        }

                        int maxEventFastForwardTime = this.m_level.GetCalendar().GetFastForwardHelper().GetMaxFastForwardTime();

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

                    if (this.m_villageType == 0)
                        this.m_level.GetGuardianManager().FastForwardTime(fastForwardTime);

                    if (this.m_villageType == 0 && this.m_level.GetHomeOwnerAvatar().IsClientAvatar())
                    {
                        LogicClientAvatar homeOwnerAvatar = (LogicClientAvatar) this.m_level.GetHomeOwnerAvatar();

                        if (stopBoost)
                        {
                            int threshold = LogicDataTables.GetGlobals().GetPauseBoostsThresholdSeconds();
                            bool pauseMaxArmy = threshold == 0 || homeOwnerAvatar.GetMaxArmyRemainingSeconds() < threshold;
                            bool pauseHeroPotion = threshold == 0 || homeOwnerAvatar.GetHeroPotionRemainingSeconds() < threshold;

                            // On the first pass timers still refer to the previous session.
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

                    if (this.m_villageType == 0)
                    {
                        this.m_level.GetForge().FastForwardTime(fastForwardTime);
                    }

                    for (int i = 0; i < LogicGameObject.GAMEOBJECT_TYPE_COUNT; i++)
                    {
                        LogicArrayList<LogicGameObject> gameObjects = this.m_gameObjects[i];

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

                    LogicArrayList<LogicGameObject> buildings = this.m_gameObjects[(int) LogicGameObjectType.BUILDING];

                    for (int i = 0; i < buildings.Size(); i++)
                    {
                        buildings[i].FastForwardBoost(fastForwardTime);
                    }

                    if (stopBoost)
                    {
                        this.m_unitProduction.StopBoost();
                        this.m_spellProduction.StopBoost();
                        this.m_siegeProduction.StopBoost();
                    }

                    this.m_unitProduction.FastForwardTime(fastForwardTime);
                    this.m_spellProduction.FastForwardTime(fastForwardTime);
                    this.m_siegeProduction.FastForwardTime(fastForwardTime);

                    if (this.m_villageType == 0)
                    {
                        this.m_level.GetVillagerApprenticeManager().FastForwardTime(fastForwardTime);
                        this.m_level.GetConsumableManager().FastForwardTime(fastForwardTime);

                        if (this.m_level.GetGameMode().IsDebugFastForward())
                        {
                            this.m_level.GetIntermediateStorageManager().FastForwardTime(passTimestamp + fastForwardTime);
                            this.m_level.GetConsumableManager().ActivateConsumables();
                        }
                    }

                    this.m_level.GetCalendar().GetFastForwardHelper().FastForwardTime(fastForwardTime);
                    passTimestamp += fastForwardTime;

                    if (idx++ > 998)
                    {
                        break;
                    }

                    secs -= fastForwardTime;
                } while (secs > 0);
            }

            this.RespawnObstacles();
        }

        public int IncreaseObstacleClearCounter(int lootMultiplier)
        {
            this.m_obstacleClearCounter = (this.m_obstacleClearCounter + 1) % this.m_obstacleDiamondsReward.Size();
            int diamondsReward = this.m_obstacleDiamondsReward[this.m_obstacleClearCounter];

            if (lootMultiplier >= 2)
            {
                diamondsReward = this.m_obstacleDiamondsRewardVillage2[this.m_obstacleClearCounter] + lootMultiplier * diamondsReward;
            }

            return diamondsReward;
        }

        public void GenerateNextGemboxDropTime(bool clamp)
        {
            int random = this.m_obstacleRespawnRandom.Rand(this.m_bonusGemboxData.GetAppearancePeriodHours());
            int timeToGemboxDrop = this.m_gemBoxPeriodSecs + 3600 * random;

            if (clamp)
            {
                int minTime = 3600 * this.m_bonusGemboxData.GetMinRespawnTimeHours();

                if (timeToGemboxDrop < minTime)
                {
                    timeToGemboxDrop = minTime;
                }
            }

            this.m_gemBoxDropSecs = timeToGemboxDrop;
            this.m_gemBoxPeriodSecs = 3600 * (this.m_bonusGemboxData.GetAppearancePeriodHours() - random);
        }

        public void RespawnObstacles()
        {
            int villageType = this.m_level.GetVillageType();
            int matchType = this.m_level.GetMatchType();

            if (this.m_level.GetCapitalDistrict() != null || villageType != this.m_villageType || matchType is 3 or 5 or 7 or 10 or 15)
                return;

            if (villageType == 1)
            {
                this.Village2RespawnObstacles();
            }
            else if (villageType == 0 && matchType == 0 && !this.m_level.GetGameMode().GetHideObstacles())
            {
                this.Village1RespawnObstacle();
                if (this.m_bonusGemboxData != null && this.m_gemBoxDropSecs <= 0 && this.m_bonusGemboxData.GetLootCount() > 0)
                {
                    this.CreateSpecialObstacle(this.m_bonusGemboxData, true);
                    this.GenerateNextGemboxDropTime(true);
                }
            }

            if (this.m_specialObstacleData == null)
                return;

            LogicObstacleData special = this.m_specialObstacleData.GetObstacle();
            int maxCount = this.m_specialObstacleData.GetMaxCount();

            if (special.GetVillageType() != villageType || this.m_specialObstacleDropSecs > 0 || special.GetLootCount() < 1)
                return;

            if ((maxCount < 1 || this.GetGameObjectCountByData(special) < maxCount) && this.CreateSpecialObstacle(special, false))
                this.m_level.GetGameListener()?.SpecialObstacleSpawned();

            this.m_specialObstacleData = this.GetRandomSpecialObstacle();
            this.CalculateNextSpecialObstacleSpawnTime(this.m_specialObstacleData);
        }

        public LogicSpecialObstacleSpawnData GetRandomSpecialObstacle()
        {
            if (this.m_level.IsNpcVillage())
            {
                return null;
            }

            LogicArrayList<LogicSpecialObstacleSpawnData> obstacles = this.m_level.GetCalendar().GetSpecialObstacles(this.m_villageType);

            if (obstacles == null || obstacles.Size() == 0)
            {
                return null;
            }

            return obstacles[obstacles.Size() > 1 ? new LogicRandom(this.m_level.GetGameMode().GetCurrentTime()).Rand(obstacles.Size()) : 0];
        }

        public void CalculateNextSpecialObstacleSpawnTime(LogicSpecialObstacleSpawnData spawnData)
        {
            if (spawnData != null)
            {
                int random = this.m_obstacleRespawnRandom.Rand(spawnData.GetAppearancePeriodHours());

                this.m_specialObstacleDropSecs = this.m_specialObstaclePeriodSecs + 3600 * random;
                this.m_specialObstaclePeriodSecs = 3600 * (spawnData.GetAppearancePeriodHours() - random);
            }
        }

        public void Village1RespawnObstacle()
        {
            if (this.m_villageType == 0 && this.m_level.GetVillageType() == 0)
            {
                int obstacleRespawnTime = LogicDataTables.GetGlobals().GetObstacleRespawnSecs();
                int obstacleMaxCount = LogicDataTables.GetGlobals().GetObstacleMaxCount();

                int tombStoneCount = this.m_level.GetTombStoneCnt();
                int tallGrassCount = this.m_level.GetTallgrassCnt();

                if (this.m_secondsFromLastRespawn > obstacleRespawnTime)
                {
                    int ignoreCount = tombStoneCount + tallGrassCount;

                    do
                    {
                        int count = this.m_gameObjects[(int) LogicGameObjectType.OBSTACLE].Size() - ignoreCount;

                        if (count >= obstacleMaxCount)
                        {
                            this.m_secondsFromLastRespawn = 0;
                            break;
                        }

                        this.Village1CreateObstacle();
                        this.m_secondsFromLastRespawn -= obstacleRespawnTime;
                    } while (this.m_secondsFromLastRespawn > obstacleRespawnTime);
                }
            }
        }

        public void Village2RespawnObstacles()
        {
            if (this.m_villageType == 1 && this.m_level.GetVillageType() == 1)
            {
                int respawnObstacleSecs = LogicDataTables.GetGlobals().GetBuilderBaseObstacleRespawnSecs();

                while (this.m_secondsFromLastRespawn > respawnObstacleSecs)
                {
                    this.Village2CreateObstacle();
                    this.m_secondsFromLastRespawn -= respawnObstacleSecs;
                }

                this.RespawnTallGrass();
            }
        }

        public void RespawnTallGrass()
        {
            int oldBarbarianStatueCount = this.GetGameObjectCountByData(LogicDataTables.GetDecoByName("Old Barbarian Statue", null));
            int maxTallGrassCount = oldBarbarianStatueCount > 0 ? 50 : 25;
            int tallGrassRespawnSecs = LogicDataTables.GetGlobals().GetTallGrassRespawnSecs();

            while (this.m_secondsFromLastTallGrassRespawn > tallGrassRespawnSecs)
            {
                if (this.GetTallGrassCount() >= maxTallGrassCount)
                {
                    this.m_secondsFromLastTallGrassRespawn = 0;
                    break;
                }

                this.CreateTallGrass();
                this.m_secondsFromLastTallGrassRespawn -= tallGrassRespawnSecs;
            }
        }

        public bool CreateSpecialObstacle(LogicObstacleData data, bool oneOnly)
        {
            if (oneOnly)
            {
                LogicArrayList<LogicGameObject> gameObjects = this.m_gameObjects[(int) LogicGameObjectType.OBSTACLE];

                for (int i = 0; i < gameObjects.Size(); i++)
                {
                    if (gameObjects[i].GetData() == data)
                    {
                        return false;
                    }
                }
            }

            bool created = this.RandomlyPlaceObstacle(data);

            if (!created)
            {
                created = this.CreateObstacleIfAnyPlaceExists(data, data.GetWidth(), data.GetHeight());
            }

            return created;
        }

        public bool PlaceGameObjectIfAnyFreeSpaceExists(LogicGameObject gameObject, int width, int height)
        {
            int levelWidth = this.m_level.GetWidthInTiles(this.m_villageType);
            int levelHeight = this.m_level.GetHeightInTiles(this.m_villageType);
            int possibility = levelWidth * levelHeight;
            int x = levelWidth / 2;
            int y = levelHeight / 2;

            if (possibility > 0)
            {
                do
                {
                    if (!this.m_level.IsValidPlaceForBuilding(x, y, 0, width, height, null))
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
            if (this.m_villageType != 0)
            {
                Debugger.Warning("invalid village type home!");
            }

            if (this.m_level.GetVillageType() != 0)
            {
                Debugger.Warning("invalid village type home (2)!");
            }

            LogicDataTable table = LogicDataTables.GetTable(LogicDataType.OBSTACLE);
            int respawnWeights = 0;

            for (int i = 0; i < table.GetItemCount(); i++)
            {
                LogicObstacleData obstacleData = (LogicObstacleData) table.GetItemAt(i);

                if (obstacleData.IsEnabledInVillageType(this.m_villageType))
                {
                    respawnWeights += obstacleData.GetRespawnWeight();
                }
            }

            int rnd = this.m_obstacleRespawnRandom.Rand(respawnWeights);
            LogicObstacleData respawnObstacleData = null;

            for (int i = 0, weights = 0; i < table.GetItemCount(); i++)
            {
                LogicObstacleData obstacleData = (LogicObstacleData) table.GetItemAt(i);

                if (obstacleData.IsEnabledInVillageType(this.m_villageType))
                {
                    weights += obstacleData.GetRespawnWeight();

                    if (weights > rnd)
                    {
                        respawnObstacleData = obstacleData;
                        break;
                    }
                }
            }

            if (respawnObstacleData != null && respawnObstacleData.IsEnabledInVillageType(this.m_villageType))
            {
                this.RandomlyPlaceObstacle(respawnObstacleData);
            }
        }

        public void Village2CreateObstacle()
        {
            if (this.m_villageType != 1)
            {
                Debugger.Warning("invalid village type home!");
            }

            if (this.m_level.GetVillageType() != 1)
            {
                Debugger.Warning("invalid village type home (2)!");
            }

            LogicDataTable table = LogicDataTables.GetTable(LogicDataType.OBSTACLE);
            int respawnWeights = 0;

            for (int i = 0; i < table.GetItemCount(); i++)
            {
                LogicObstacleData obstacleData = (LogicObstacleData) table.GetItemAt(i);

                if (obstacleData.IsEnabledInVillageType(this.m_villageType) && this.m_level.IsStageUnlocked(1, obstacleData.GetRespawnStage()) &&
                    obstacleData.GetVillage2RespawnCount() > this.GetGameObjectCountByData(obstacleData))
                {
                    respawnWeights += obstacleData.GetRespawnWeight();
                }
            }

            if (respawnWeights > 0)
            {
                int rnd = this.m_obstacleRespawnRandom.Rand(respawnWeights);
                LogicObstacleData respawnObstacleData = null;

                for (int i = 0, weights = 0; i < table.GetItemCount(); i++)
                {
                    LogicObstacleData obstacleData = (LogicObstacleData) table.GetItemAt(i);

                    if (obstacleData.IsEnabledInVillageType(this.m_villageType) && this.m_level.IsStageUnlocked(1, obstacleData.GetRespawnStage()) &&
                        obstacleData.GetVillage2RespawnCount() > this.GetGameObjectCountByData(obstacleData))
                    {
                        weights += obstacleData.GetRespawnWeight();

                        if (weights > rnd)
                        {
                            respawnObstacleData = obstacleData;
                            break;
                        }
                    }
                }

                if (respawnObstacleData != null && respawnObstacleData.IsEnabledInVillageType(this.m_villageType))
                {
                    this.RandomlyPlaceObstacle(respawnObstacleData, respawnObstacleData.GetRespawnStage());
                }
            }
        }

        public void CreateTallGrass()
        {
            LogicDataTable obstacleTable = LogicDataTables.GetTable(LogicDataType.OBSTACLE);
            int respawnWeights = 0;

            for (int i = 0; i < obstacleTable.GetItemCount(); i++)
            {
                LogicObstacleData obstacleData = (LogicObstacleData) obstacleTable.GetItemAt(i);

                if (obstacleData.IsTallGrass())
                {
                    respawnWeights += obstacleData.GetRespawnWeight();
                }
            }

            int rnd = this.m_obstacleRespawnRandom.Rand(respawnWeights);
            LogicObstacleData tallGrassData = null;

            for (int i = 0, weights = 0; i < obstacleTable.GetItemCount(); i++)
            {
                LogicObstacleData obstacleData = (LogicObstacleData) obstacleTable.GetItemAt(i);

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

            if (this.GetTallGrassCount() == 0 || this.m_tallGrassRespawnRandom.Rand(100) <= 80)
            {
                LogicArrayList<int> validX = new LogicArrayList<int>();
                LogicArrayList<int> validY = new LogicArrayList<int>();
                LogicArrayList<int> validStage = new LogicArrayList<int>();

                LogicDecoData oldBarbarianStatueData = LogicDataTables.GetDecoByName("Old Barbarian Statue", null);

                if (this.GetGameObjectCountByData(oldBarbarianStatueData) > 0)
                {
                    LogicArrayList<LogicGameObject> gameObjects = this.m_gameObjects[(int) LogicGameObjectType.DECO];

                    for (int i = 0; i < gameObjects.Size(); i++)
                    {
                        LogicDeco deco = (LogicDeco) gameObjects[i];

                        if (deco.GetData() == oldBarbarianStatueData && deco.GetTileX() != -1 && deco.GetTileY() != -1)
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

                                    if (this.m_level.IsValidPlaceForObstacle(x, y, deco.GetStage(), 1, 1, false, false))
                                    {
                                        validX.Add(x);
                                        validY.Add(y);
                                        validStage.Add(deco.GetStage());
                                    }

                                    y = tileY + height;

                                    if (this.m_level.IsValidPlaceForObstacle(x, y, deco.GetStage(), 1, 1, false, false))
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

                                    if (this.m_level.IsValidPlaceForObstacle(x, y, deco.GetStage(), 1, 1, false, false))
                                    {
                                        validX.Add(x);
                                        validY.Add(y);
                                        validStage.Add(deco.GetStage());
                                    }

                                    x = tileX + width;

                                    if (this.m_level.IsValidPlaceForObstacle(x, y, deco.GetStage(), 1, 1, false, false))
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

                LogicArrayList<LogicGameObject> obstacles = this.m_gameObjects[(int) LogicGameObjectType.OBSTACLE];

                for (int i = 0; i < obstacles.Size(); i++)
                {
                    LogicObstacle obstacle = (LogicObstacle) obstacles[i];

                    if (obstacle.GetObstacleData().IsTallGrassSpawnPoint() && obstacle.GetTileX() != -1 && obstacle.GetTileY() != -1)
                    {
                        int tileX = obstacle.GetTileX();
                        int tileY = obstacle.GetTileY();
                        int width = obstacle.GetWidthInTiles();
                        int height = obstacle.GetHeightInTiles();

                        for (int j = 0; j < width; j++)
                        {
                            int x = tileX + j;
                            int y = tileY - 1;

                            if (this.m_level.IsValidPlaceForObstacle(x, y, obstacle.GetStage(), 1, 1, false, false))
                            {
                                validX.Add(x);
                                validY.Add(y);
                                validStage.Add(obstacle.GetStage());
                            }

                            y = tileY + height;

                            if (this.m_level.IsValidPlaceForObstacle(x, y, obstacle.GetStage(), 1, 1, false, false))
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

                            if (this.m_level.IsValidPlaceForObstacle(x, y, obstacle.GetStage(), 1, 1, false, false))
                            {
                                validX.Add(x);
                                validY.Add(y);
                                validStage.Add(obstacle.GetStage());
                            }

                            x = tileX + width;

                            if (this.m_level.IsValidPlaceForObstacle(x, y, obstacle.GetStage(), 1, 1, false, false))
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
                    int rndIdx = this.m_tallGrassRespawnRandom.Rand(validX.Size());
                    int x = validX[rndIdx];
                    int y = validY[rndIdx];
                    int stage = validStage[rndIdx];

                    if (!this.m_level.IsValidPlaceForObstacle(x, y, stage, 1, 1, false, true))
                    {
                        Debugger.Warning("Trying to spawn units on non empty area");
                    }

                    LogicObstacle obstacle = (LogicObstacle) LogicGameObjectFactory.CreateGameObject(tallGrassData, this.m_level, this.m_villageType, stage);
                    obstacle.SetInitialPosition(x << 9, y << 9);
                    this.AddGameObject(obstacle, -1);
                }
            }
        }

        public bool RandomlyPlaceObstacle(LogicObstacleData data, int stage = 0)
        {
            if (data.IsEnabledInVillageType(this.m_villageType) && data.IsEnabledOnStage(stage))
            {
                if (this.m_level.GetVillageType() != this.m_villageType)
                {
                    Debugger.Warning("invalid village type for randomlyPlaceObstacle");
                }

                for (int i = 0; i <= 20; i++)
                {
                    int widthInTiles = this.m_level.GetWidthInTiles(this.m_villageType);
                    int heightInTiles = this.m_level.GetHeightInTiles(this.m_villageType);
                    int x = this.m_obstacleRespawnRandom.Rand(widthInTiles - data.GetWidth() + 1);
                    int y = this.m_obstacleRespawnRandom.Rand(heightInTiles - data.GetHeight() + 1);

                    if (this.m_level.IsValidPlaceForObstacle(x, y, stage, data.GetWidth(), data.GetHeight(), true, true))
                    {
                        LogicObstacle obstacle = (LogicObstacle) LogicGameObjectFactory.CreateGameObject(data, this.m_level, this.m_villageType, stage);

                        if (data.GetLootResourceData()?.IsPremiumCurrency() == true && data.GetLootCount() == 0)
                        {
                            obstacle.SetLootMultiplyVersion(2);
                        }

                        obstacle.SetInitialPosition(x << 9, y << 9);

                        this.AddGameObject(obstacle, -1);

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
            int levelWidth = this.m_level.GetWidthInTiles(this.m_villageType);
            int levelHeight = this.m_level.GetHeightInTiles(this.m_villageType);
            int possibility = levelWidth * levelHeight;
            int y = this.m_obstacleRespawnRandom.Rand(levelHeight);
            int x = this.m_obstacleRespawnRandom.Rand(levelWidth);

            while (possibility-- > 0)
            {
                if (!this.m_level.IsValidPlaceForObstacle(x, y, 0, width, height, false, true))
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
                    LogicObstacle obstacle = (LogicObstacle) LogicGameObjectFactory.CreateGameObject(data, this.m_level, this.m_villageType);
                    obstacle.SetInitialPosition(x << 9, y << 9);
                    this.AddGameObject(obstacle, -1);

                    return true;
                }
            }

            return false;
        }

        public void RefreshArmyCampSize()
        {
            LogicArrayList<LogicComponent> components = this.m_componentManager.GetComponents(LogicComponentType.VILLAGE2_UNIT);

            for (int i = 0; i < components.Size(); i++)
            {
                ((LogicVillage2UnitComponent) components[i]).RefreshUnitCount();
            }
        }

        public LogicGameObject GetClosestGameObject(int x, int y, LogicGameObjectFilter filter)
        {
            if (filter.IsComponentFilter())
            {
                return this.m_componentManager.GetClosestComponent(x, y, (LogicComponentFilter) filter)?.GetParent();
            }

            LogicGameObject closestGameObject = null;
            int minDistance = 0x7FFFFFFF;

            for (int i = 0; i < LogicGameObject.GAMEOBJECT_TYPE_COUNT; i++)
            {
                if (filter.ContainsGameObjectType(i))
                {
                    LogicArrayList<LogicGameObject> gameObjects = this.m_gameObjects[i];

                    for (int j = 0; j < gameObjects.Size(); j++)
                    {
                        LogicGameObject gameObject = gameObjects[j];

                        if (filter.TestGameObject(gameObject))
                        {
                            int distance = gameObject.GetEdgeDistanceSquaredTo(x, y);

                            if (distance < minDistance)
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

        // A heap with the farthest object first. Its order is also the order of the output.
        public void GetClosestGameObjects(LogicArrayList<LogicGameObject> output, int x, int y, int count, LogicGameObjectFilter filter)
        {
            output.Clear();

            LogicArrayList<int> distances = new LogicArrayList<int>(count);

            for (int i = 0; i < LogicGameObject.GAMEOBJECT_TYPE_COUNT; i++)
            {
                if (!filter.ContainsGameObjectType(i))
                {
                    continue;
                }

                LogicArrayList<LogicGameObject> gameObjects = this.m_gameObjects[i];

                for (int j = 0; j < gameObjects.Size(); j++)
                {
                    LogicGameObject gameObject = gameObjects[j];

                    if (!filter.TestGameObject(gameObject))
                    {
                        continue;
                    }

                    int distance = gameObject.GetEdgeDistanceSquaredTo(x, y);

                    if (output.Size() < count)
                    {
                        int index = output.Size();

                        output.Add(gameObject);
                        distances.Add(distance);

                        while (index > 0 && distances[index] > distances[(index - 1) / 2])
                        {
                            int parent = (index - 1) / 2;

                            output[index] = output[parent];
                            distances[index] = distances[parent];
                            output[parent] = gameObject;
                            distances[parent] = distance;
                            index = parent;
                        }
                    }
                    else if (count > 0 && distance < distances[0])
                    {
                        int index = 0;

                        for (int child = 1; child < count; child = 2 * index + 1)
                        {
                            if (child + 1 < count && distances[child + 1] > distances[child])
                            {
                                child += 1;
                            }

                            if (distance >= distances[child])
                            {
                                break;
                            }

                            output[index] = output[child];
                            distances[index] = distances[child];
                            index = child;
                        }

                        output[index] = gameObject;
                        distances[index] = distance;
                    }
                }
            }
        }

        public bool IsCharacterInRange(int x, int y, int radius, LogicGameObjectFilter filter)
        {
            LogicArrayList<LogicGameObject> characters = this.m_gameObjects[(int) LogicGameObjectType.CHARACTER];

            for (int i = 0; i < characters.Size(); i++)
            {
                LogicCharacter character = (LogicCharacter) characters[i];

                if (character.GetPosition().GetDistanceSquaredTo(x, y) < radius * radius && (!character.GetRecalled() || character.IsRedeploying()) &&
                    filter.TestGameObject(character))
                {
                    return true;
                }
            }

            return false;
        }

        public void GetGameObjects(LogicArrayList<LogicGameObject> output, LogicGameObjectFilter filter)
        {
            output.Clear();

            if (filter.IsComponentFilter())
            {
                LogicComponentFilter componentFilter = (LogicComponentFilter) filter;
                LogicArrayList<LogicComponent> components = this.m_componentManager.GetComponents(componentFilter.GetComponentType());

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
                    LogicArrayList<LogicGameObject> gameObjects = this.m_gameObjects[i];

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
                    LogicArrayList<LogicGameObject> gameObjects = this.m_gameObjects[(int) LogicGameObjectType.BUILDING];

                    for (int i = 0; i < gameObjects.Size(); i++)
                    {
                        LogicBuilding building = (LogicBuilding) gameObjects[i];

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

        public void SetVillageVisible(bool visible)
        {
            int maxUnlockedStage = this.m_level.GetMaxUnlockedStage(this.m_villageType);

            for (int i = 0; visible && i <= maxUnlockedStage; i++)
            {
                this.m_level.GetTileMap(i).RemoveAllGameObjects();
            }

            for (int i = 0; i < LogicGameObject.GAMEOBJECT_TYPE_COUNT; i++)
            {
                LogicArrayList<LogicGameObject> gameObjects = this.m_gameObjects[i];

                for (int j = 0; j < gameObjects.Size(); j++)
                {
                    if (visible)
                    {
                        gameObjects[j].GetTileMap().AddGameObject(gameObjects[j]);
                        this.m_listener.AddGameObject(gameObjects[j]);
                    }
                    else
                    {
                        this.m_listener.RemoveGameObject(gameObjects[j]);
                    }
                }
            }

            for (int i = 0; visible && i <= maxUnlockedStage; i++)
            {
                this.m_level.GetTileMap(i).UpdateRoomIndices();
            }
        }

        public void DoDestructing()
        {
            bool projectileDestructed = false;

            for (int type = 0; type < LogicGameObject.GAMEOBJECT_TYPE_COUNT; type++)
            {
                LogicArrayList<LogicGameObject> gameObjects = this.m_gameObjects[type];

                for (int i = 0; i < gameObjects.Size(); i++)
                {
                    LogicGameObject gameObject = gameObjects[i];

                    if (gameObject.ShouldDestruct())
                    {
                        gameObjects.Remove(i--);

                        if (this.m_level.GetVillageType() == this.m_villageType)
                        {
                            this.m_level.GetBattleGrid().RemoveGameObject(gameObject);
                        }

                        this.RemoveGameObjectReferences(gameObject);
                        this.m_listener.RemoveGameObject(gameObject);

                        gameObject.Destruct();

                        if (type == 2)
                        {
                            projectileDestructed = true;
                        }
                    }
                }
            }

            if (projectileDestructed && this.m_gameObjects[(int) LogicGameObjectType.PROJECTILE].Size() == 0 && this.m_level.IsInCombatState())
            {
                this.m_level.UpdateBattleStatus();
            }
        }

        // New objects run in the same step.
        public void SubTick()
        {
            this.m_componentManager.SubTick();

            LogicArrayList<LogicGameObject> buildings = this.m_gameObjects[(int) LogicGameObjectType.BUILDING];
            LogicArrayList<LogicGameObject> characters = this.m_gameObjects[(int) LogicGameObjectType.CHARACTER];
            LogicArrayList<LogicGameObject> projectiles = this.m_gameObjects[(int) LogicGameObjectType.PROJECTILE];
            LogicArrayList<LogicGameObject> spells = this.m_gameObjects[(int) LogicGameObjectType.SPELL];
            LogicArrayList<LogicGameObject> vObjects = this.m_gameObjects[(int) LogicGameObjectType.VILLAGE_OBJECT];

            if (this.m_level.GetVillageType() == this.m_villageType)
            {
                this.m_level.GetBattleGrid().SetCharactersOutdated();
            }

            for (int i = 0; i < characters.Size(); i++)
            {
                characters[i].SubTick();
            }

            if (this.m_level.GetVillageType() == this.m_villageType)
            {
                this.m_level.GetBattleGrid().BuildCharacters();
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
            this.DoDestructing();

            this.m_componentManager.Tick();

            for (int i = 0; i < LogicGameObject.GAMEOBJECT_TYPE_COUNT; i++)
            {
                LogicArrayList<LogicGameObject> gameObjects = this.m_gameObjects[i];

                for (int j = 0, size = gameObjects.Size(); j < size; j++)
                {
                    gameObjects[j].Tick();
                }
            }

            if (this.m_districtDefendersPending && !this.m_level.IsCapitalScout())
            {
                this.CreatePersistedUnits();
            }
        }

        private void CreatePersistedUnits()
        {
            for (int i = 0; i + 4 < this.m_savedDistrictDefenders.Size(); i += 5)
            {
                LogicGameObjectData data = (LogicGameObjectData) LogicDataTables.GetDataById(this.m_savedDistrictDefenders[i], this.GetPersistedUnitTable());
                LogicCharacter character = (LogicCharacter) LogicGameObjectFactory.CreateGameObject(data, this.m_level, this.m_villageType);

                character.SetUpgradeLevel(this.m_savedDistrictDefenders[i + 4]);
                character.GetHitpointComponent().SetTeam(1);
                character.SetInitialPosition(this.m_savedDistrictDefenders[i + 1], this.m_savedDistrictDefenders[i + 2]);

                if (character.GetCharacterData().IsJumper())
                {
                    character.GetMovementComponent().EnableJump(3600000);
                }

                character.GetHitpointComponent().SetHitpoints(this.m_savedDistrictDefenders[i + 3]);

                this.AddGameObject(character, -1);
                this.AddPersistedUnit(character);
            }

            this.m_savedDistrictDefenders.Clear();
        }

        private LogicDataType GetPersistedUnitTable()
        {
            return this.m_level.GetCapitalDistrict() != null ? LogicDataType.CAPITAL_CHARACTER : LogicDataType.CHARACTER;
        }

        public void AddPersistedUnit(LogicCharacter character)
        {
            this.m_districtDefenders.Add(character);
        }

        public void Load(LogicJSONObject jsonObject)
        {
            this.Load(jsonObject, false, true);
        }

        public void LoadFromSnapshot(LogicJSONObject jsonObject, bool loadState = false)
        {
            LogicGameMode gameMode = this.m_level.GetGameMode();

            if (loadState)
            {
                this.LoadPersistedUnits(jsonObject.GetJSONArray("persisted_units"));
            }

            if (gameMode.GetVisitType() != 1 &&
                gameMode.GetVisitType() != 4 &&
                gameMode.GetVisitType() != 5)
            {
                this.Load(jsonObject, true, true, loadState);
            }
            else
            {
                this.Load(jsonObject, true, false, loadState);

                int layout = 7;

                if (gameMode.GetVisitType() != 4 && !this.m_level.GetArrangedWar() || !this.m_level.GetArrangedWarBase())
                {
                    int warLayout = this.m_level.GetWarLayout();

                    if (warLayout < 0 || !this.m_level.IsWarBase())
                    {
                        layout = this.m_level.GetActiveLayout(0);
                    }
                    else
                    {
                        layout = warLayout;
                    }
                }

                bool useDraft = false;

                for (int i = 0; i < LogicGameObject.GAMEOBJECT_TYPE_COUNT; i++)
                {
                    LogicArrayList<LogicGameObject> gameObjects = this.m_gameObjects[i];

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
                        LogicArrayList<LogicGameObject> gameObjects = this.m_gameObjects[i];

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
                LogicCharacterData data = (LogicCharacterData) LogicDataTables.GetDataById(LogicJSONHelper.GetInt(unitObject, "id", 0), this.GetPersistedUnitTable());
                LogicJSONNumber xNumber = unitObject.GetJSONNumber("x");
                LogicJSONNumber yNumber = unitObject.GetJSONNumber("y");

                if (data == null || xNumber == null || yNumber == null)
                {
                    continue;
                }

                int upgLevel = LogicJSONHelper.GetInt(unitObject, "lvl", 0);

                this.m_savedDistrictDefenders.Add(data.GetGlobalID());
                this.m_savedDistrictDefenders.Add(xNumber.GetIntValue());
                this.m_savedDistrictDefenders.Add(yNumber.GetIntValue());
                this.m_savedDistrictDefenders.Add(LogicJSONHelper.GetInt(unitObject, "hp", data.GetHitpoints(upgLevel)));
                this.m_savedDistrictDefenders.Add(upgLevel);
            }

            this.m_districtDefendersPending = this.m_savedDistrictDefenders.Size() != 0;
        }

        public void Load(LogicJSONObject jsonObject, bool snapshot, bool loadObstacle, bool loadState = false)
        {
            this.m_specialObstacleData = this.GetRandomSpecialObstacle();

            if (this.GetNumGameObjects() != 0)
            {
                Debugger.Error("LogicGameObjectManager::load - numGameObjects is non zero!");
                return;
            }

            // Resolve builders before other objects reserve them.
            string suffix = this.m_villageType == 1 ? "2" : string.Empty;
            LogicJSONArray buildings = jsonObject.GetJSONArray("buildings" + suffix);
            if (buildings == null && this.m_villageType == 0)
            {
                if (this.m_level.GetMatchType() != 9)
                    Debugger.Error("LogicGameObjectManager::load - Building array is nullptr!");
                return;
            }

            this.LoadGameObjectsJsonArray(buildings, snapshot, loadState);
            this.m_level.GetWorkerManagerById(this.m_villageType).LoadingFinished();
            if (loadObstacle)
                this.LoadGameObjectsJsonArray(jsonObject.GetJSONArray("obstacles" + suffix), snapshot, loadState);
            this.LoadGameObjectsJsonArray(jsonObject.GetJSONArray("traps" + suffix), snapshot, loadState);
            this.LoadGameObjectsJsonArray(jsonObject.GetJSONArray("decos" + suffix), snapshot, loadState);
            this.LoadGameObjectsJsonArray(jsonObject.GetJSONArray("heroFlags" + suffix), snapshot, loadState);
            this.LoadGameObjectsJsonArray(jsonObject.GetJSONArray("compounds" + suffix), snapshot, loadState);
            if (loadObstacle && LogicDataTables.GetGlobals().SaveVillageObjects())
                this.LoadGameObjectsJsonArray(jsonObject.GetJSONArray("vobjs" + suffix), snapshot, loadState);

            if (this.m_villageType == 1)
            {
                if (!snapshot)
                {
                    LogicJSONNumber respawnSecondsObject = jsonObject.GetJSONNumber("v2rs");

                    if (respawnSecondsObject != null)
                    {
                        this.m_secondsFromLastRespawn = respawnSecondsObject.GetIntValue();
                    }

                    LogicJSONNumber respawnSeedObject = jsonObject.GetJSONNumber("v2rseed");

                    if (respawnSeedObject != null)
                    {
                        this.m_obstacleRespawnRandom.SetIteratedRandomSeed(respawnSeedObject.GetIntValue());
                    }
                    else
                    {
                        this.m_obstacleRespawnRandom.SetIteratedRandomSeed(112);
                    }

                    LogicJSONNumber respawnClearCounterObject = jsonObject.GetJSONNumber("v2ccounter");

                    if (respawnClearCounterObject != null)
                    {
                        this.m_obstacleClearCounter = respawnClearCounterObject.GetIntValue();
                    }

                    LogicJSONNumber respawnTallGrassSecondsObject = jsonObject.GetJSONNumber("tgsec");

                    if (respawnTallGrassSecondsObject != null)
                    {
                        this.m_secondsFromLastTallGrassRespawn = respawnTallGrassSecondsObject.GetIntValue();
                    }

                    LogicJSONNumber respawnTallGrassSeedObject = jsonObject.GetJSONNumber("tgseed");

                    if (respawnTallGrassSeedObject != null)
                    {
                        this.m_tallGrassRespawnRandom.SetIteratedRandomSeed(respawnTallGrassSeedObject.GetIntValue());
                    }
                    this.LoadSpecialObstacleSchedule(jsonObject, "v2_time_to_special_drop", "v2_time_to_special_period");
                }
            }
            else
            {
                if (!snapshot)
                {
                    LogicJSONObject respawnVarsObject = jsonObject.GetJSONObject("respawnVars");

                    if (respawnVarsObject != null)
                    {
                        this.m_secondsFromLastRespawn = respawnVarsObject.GetJSONNumber("secondsFromLastRespawn").GetIntValue();
                        this.m_obstacleRespawnRandom.SetIteratedRandomSeed(respawnVarsObject.GetJSONNumber("respawnSeed").GetIntValue());
                        this.m_obstacleClearCounter = LogicJSONHelper.GetInt(respawnVarsObject, "obstacleClearCounter", 0);

                        LogicJSONNumber timeToGemboxDropObject = respawnVarsObject.GetJSONNumber("time_to_gembox_drop");

                        if (timeToGemboxDropObject != null)
                        {
                            this.m_gemBoxDropSecs = timeToGemboxDropObject.GetIntValue();
                        }
                        else
                        {
                            if (this.m_bonusGemboxData != null)
                            {
                                int random = this.m_obstacleRespawnRandom.Rand(this.m_bonusGemboxData.GetAppearancePeriodHours());

                                this.m_gemBoxDropSecs = 3600 * random + this.m_gemBoxPeriodSecs;
                                this.m_gemBoxPeriodSecs = 3600 * (this.m_bonusGemboxData.GetAppearancePeriodHours() - random);
                            }
                        }

                        LogicJSONNumber timeToGemboxPeriodObject = respawnVarsObject.GetJSONNumber("time_in_gembox_period");

                        if (timeToGemboxPeriodObject != null)
                        {
                            this.m_gemBoxPeriodSecs = timeToGemboxPeriodObject.GetIntValue();
                        }

                        if (this.m_gemBoxDropSecs > (this.m_bonusGemboxData != null ? 7200 * this.m_bonusGemboxData.GetAppearancePeriodHours() : 1209600))
                        {
                            this.m_gemBoxDropSecs = 0;
                            this.m_gemBoxPeriodSecs = 0;
                        }

                        this.LoadSpecialObstacleSchedule(respawnVarsObject, "time_to_special_drop", "time_to_special_period");
                    }
                    else
                    {
                        if (this.m_level.GetCapitalDistrict() == null)
                        {
                            Debugger.Warning("Can't find respawn variables");
                        }

                        this.m_obstacleRespawnRandom.SetIteratedRandomSeed(112);
                        this.m_gemBoxDropSecs = 604800;
                        this.m_specialObstacleDropSecs = 604800;
                        this.m_specialObstaclePeriodSecs = 0;

                        if (this.m_bonusGemboxData != null)
                        {
                            this.m_gemBoxDropSecs = 3600 * this.m_bonusGemboxData.GetAppearancePeriodHours();
                        }

                        if (this.m_specialObstacleData != null)
                        {
                            this.m_specialObstacleDropSecs = 3600 * this.m_specialObstacleData.GetAppearancePeriodHours();
                        }
                    }
                }

                LogicJSONObject unitsObject = jsonObject.GetJSONObject("units");
                LogicJSONObject spellsObjects = jsonObject.GetJSONObject("spells");
                LogicJSONObject siegeMachinesObject = jsonObject.GetJSONObject("siege_machines");

                if (unitsObject != null)
                {
                    this.m_unitProduction.Load(unitsObject);
                }

                if (spellsObjects != null)
                {
                    this.m_spellProduction.Load(spellsObjects);
                }

                if (siegeMachinesObject != null)
                {
                    this.m_siegeProduction.Load(siegeMachinesObject);
                }

                LogicJSONArray spellArray = jsonObject.GetJSONArray("spell_state");

                if (loadState && spellArray != null && LogicDataTables.GetGlobals().SaveSpellState())
                {
                    this.LoadGameObjectsJsonArray(spellArray, snapshot, true);
                }
            }

            for (int i = 0; i < LogicLevel.STAGE_COUNT; i++)
            {
                this.m_level.GetTileMap(i).UpdateRoomIndices();
            }
        }

        private void LoadSpecialObstacleSchedule(LogicJSONObject jsonObject, string dropKey, string periodKey)
        {
            if (this.m_specialObstacleData == null)
                return;

            LogicJSONNumber drop = jsonObject.GetJSONNumber(dropKey);
            if (drop != null)
            {
                this.m_specialObstacleDropSecs = drop.GetIntValue();
            }
            else
            {
                this.m_specialObstaclePeriodSecs = 0;
                this.CalculateNextSpecialObstacleSpawnTime(this.m_specialObstacleData);
            }
            this.m_specialObstaclePeriodSecs = LogicJSONHelper.GetInt(jsonObject, periodKey, this.m_specialObstaclePeriodSecs);
        }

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
            if (jsonArray == null)
                return;

            for (int i = 0, size = jsonArray.Size(); i < size; i++)
            {
                LogicJSONObject jsonObject = (LogicJSONObject) jsonArray.Get(i);

                if (jsonObject != null)
                {
                    LogicJSONNumber dataObject = jsonObject.GetJSONNumber("data");

                    if (dataObject != null)
                    {
                        int dataId = dataObject.GetIntValue();
                        LogicGameObjectData data = LogicDataTables.GetDataById(dataId) as LogicGameObjectData;

                        // Reserve instance IDs for unresolved decorations.
                        if (data == null)
                        {
                            var type = LogicGameObjectFactory.GetGameObjectType((LogicDataType) (GlobalID.GetClassID(dataId) - 1));
                            if (type == LogicGameObjectType.VILLAGE_OBJECT || type == LogicGameObjectType.HERO_FLAG)
                                continue;
                            if (type != LogicGameObjectType.DECO)
                            {
                                Debugger.Error("LogicGameObjectManager::load - Data is NULL!");
                                continue;
                            }
                            if (snapshot)
                                continue;

                            this.m_unknownDecorations.Add(LogicJSONParser.CreateJSONString(jsonObject));
                            int id = LogicJSONHelper.GetInt(jsonObject, "id", -1);
                            if (GlobalID.GetClassID(id) == 506)
                            {
                                this.m_gameObjectIds[(int) type] = LogicMath.Max(this.m_gameObjectIds[(int) type], GlobalID.GetInstanceID(id) + 1);
                            }
                            continue;
                        }

                        LogicDataType dataType = data.GetDataType();

                        LogicGameObjectType gameObjectType = LogicGameObjectFactory.GetGameObjectType(dataType);

                        if (gameObjectType == (LogicGameObjectType) (-1) || !LogicGameObjectManager.IsSavedType(gameObjectType, loadState))
                        {
                            continue;
                        }

                        LogicGameObject gameObject = LogicGameObjectFactory.CreateGameObject(data, this.m_level, this.m_villageType);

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
                                int matchType = this.m_level.GetMatchType();

                                if (matchType != 3 && matchType != 5 && matchType != 7 && matchType != 11 && matchType != 13 && this.m_level.GetGameMode().GetVillageType() != 1)
                                {
                                    needDestruct = !this.m_level.GetGameMode().GetCalendar().IsEnabled(data);
                                }
                            }

                            if (dataType == LogicDataType.VILLAGE_OBJECT)
                            {
                                LogicVillageObjectData villageObjectData = (LogicVillageObjectData) data;

                                if (villageObjectData.IsDisabled())
                                {
                                    needDestruct = true;
                                }
                            }

                            if (dataType == LogicDataType.DECO && ((LogicDecoData) data).IsNationalFlag())
                            {
                                gameObject.SetPositionXY(-1 << 9, -1 << 9, 0);
                                this.m_refundFlags = true;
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

                            if (needDestruct || !this.AddGameObject(gameObject, globalId))
                            {
                                gameObject.Destruct();
                            }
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
            if (this.m_villageType == 1)
            {
                jsonObject.Put("buildings2", this.SaveGameObjects(LogicGameObjectType.BUILDING));
                jsonObject.Put("obstacles2", this.SaveObstacles());
                jsonObject.Put("traps2", this.SaveGameObjects(LogicGameObjectType.TRAP));
                jsonObject.Put("decos2", this.SaveGameObjects(LogicGameObjectType.DECO));
                jsonObject.Put("heroFlags2", this.SaveGameObjects(LogicGameObjectType.HERO_FLAG));

                if (this.m_gameObjects[(int) LogicGameObjectType.COMPOUND_BUILDING].Size() > 0)
                {
                    jsonObject.Put("compounds2", this.SaveRuins());
                }

                if (!this.m_level.IsNpcVillage())
                {
                    if (LogicDataTables.GetGlobals().SaveVillageObjects())
                    {
                        jsonObject.Put("vobjs2", this.SaveGameObjects(LogicGameObjectType.VILLAGE_OBJECT));
                    }

                    if (this.m_level.GetCapitalDistrict() != null)
                    {
                        return;
                    }

                    int passedSecs = LogicTime.GetTicksInSeconds(this.m_level.GetLogicTime().GetTick());

                    jsonObject.Put("v2rs", new LogicJSONNumber(passedSecs + this.m_secondsFromLastRespawn));
                    jsonObject.Put("v2rseed", new LogicJSONNumber(this.m_obstacleRespawnRandom.GetIteratedRandomSeed()));
                    jsonObject.Put("v2ccounter", new LogicJSONNumber(this.m_obstacleClearCounter));
                    jsonObject.Put("tgsec", new LogicJSONNumber(this.m_secondsFromLastTallGrassRespawn));
                    jsonObject.Put("tgseed", new LogicJSONNumber(this.m_tallGrassRespawnRandom.GetIteratedRandomSeed()));
                    if (this.m_specialObstacleData != null)
                    {
                        jsonObject.Put("v2_time_to_special_drop", new LogicJSONNumber(this.m_specialObstacleDropSecs - passedSecs));
                        jsonObject.Put("v2_time_to_special_period", new LogicJSONNumber(this.m_specialObstaclePeriodSecs - passedSecs));
                    }
                }
            }
            else
            {
                jsonObject.Put("buildings", this.SaveGameObjects(LogicGameObjectType.BUILDING));
                jsonObject.Put("obstacles", this.SaveObstacles());
                jsonObject.Put("traps", this.SaveGameObjects(LogicGameObjectType.TRAP));
                jsonObject.Put("decos", this.SaveGameObjects(LogicGameObjectType.DECO));
                jsonObject.Put("heroFlags", this.SaveGameObjects(LogicGameObjectType.HERO_FLAG));

                if (this.m_gameObjects[(int) LogicGameObjectType.COMPOUND_BUILDING].Size() > 0)
                {
                    jsonObject.Put("compounds", this.SaveRuins());
                }

                if (!this.m_level.IsNpcVillage())
                {
                    if (LogicDataTables.GetGlobals().SaveVillageObjects())
                    {
                        jsonObject.Put("vobjs", this.SaveGameObjects(LogicGameObjectType.VILLAGE_OBJECT));
                    }

                    if (this.m_level.GetCapitalDistrict() != null)
                    {
                        return;
                    }

                    LogicJSONObject respawnObject = new LogicJSONObject();

                    int passedSecs = LogicTime.GetTicksInSeconds(this.m_level.GetLogicTime().GetTick());

                    respawnObject.Put("secondsFromLastRespawn", new LogicJSONNumber(passedSecs + this.m_secondsFromLastRespawn));
                    respawnObject.Put("respawnSeed", new LogicJSONNumber(this.m_obstacleRespawnRandom.GetIteratedRandomSeed()));
                    respawnObject.Put("obstacleClearCounter", new LogicJSONNumber(this.m_obstacleClearCounter));

                    respawnObject.Put("time_to_gembox_drop", new LogicJSONNumber(this.m_gemBoxDropSecs - passedSecs));
                    respawnObject.Put("time_in_gembox_period", new LogicJSONNumber(this.m_gemBoxPeriodSecs - passedSecs));

                    if (this.m_specialObstacleData != null)
                    {
                        respawnObject.Put("time_to_special_drop", new LogicJSONNumber(this.m_specialObstacleDropSecs - passedSecs));
                        respawnObject.Put("time_to_special_period", new LogicJSONNumber(this.m_specialObstaclePeriodSecs - passedSecs));
                    }

                    jsonObject.Put("respawnVars", respawnObject);

                    LogicJSONObject unitObject = new LogicJSONObject();
                    LogicJSONObject spellObject = new LogicJSONObject();
                    LogicJSONObject siegeMachinesObject = new LogicJSONObject();

                    this.m_unitProduction.Save(unitObject);
                    this.m_spellProduction.Save(spellObject);
                    this.m_siegeProduction.Save(siegeMachinesObject);

                    jsonObject.Put("units", unitObject);
                    jsonObject.Put("spells", spellObject);
                    jsonObject.Put("siege_machines", siegeMachinesObject);
                }
            }
        }

        public void SaveToSnapshot(LogicJSONObject jsonObject, int layoutId)
        {
            if (this.m_villageType == 1)
            {
                jsonObject.Put("buildings2", this.SaveGameObjects(LogicGameObjectType.BUILDING, layoutId));
                jsonObject.Put("obstacles2", this.SaveObstacles(layoutId));
                jsonObject.Put("traps2", this.SaveGameObjects(LogicGameObjectType.TRAP, layoutId));
                jsonObject.Put("decos2", this.SaveGameObjects(LogicGameObjectType.DECO, layoutId));
                jsonObject.Put("heroFlags2", this.SaveGameObjects(LogicGameObjectType.HERO_FLAG, layoutId));

                if (!this.m_level.IsNpcVillage())
                {
                    if (LogicDataTables.GetGlobals().SaveVillageObjects())
                    {
                        jsonObject.Put("vobjs2", this.SaveGameObjects(LogicGameObjectType.VILLAGE_OBJECT, layoutId));
                    }

                    int passedSecs = LogicTime.GetTicksInSeconds(this.m_level.GetLogicTime().GetTick());

                    jsonObject.Put("v2rs", new LogicJSONNumber(passedSecs + this.m_secondsFromLastRespawn));
                    jsonObject.Put("v2rseed", new LogicJSONNumber(this.m_obstacleRespawnRandom.GetIteratedRandomSeed()));
                    jsonObject.Put("v2ccounter", new LogicJSONNumber(this.m_obstacleClearCounter));
                    jsonObject.Put("tgsec", new LogicJSONNumber(this.m_secondsFromLastTallGrassRespawn));
                    jsonObject.Put("tgseed", new LogicJSONNumber(this.m_tallGrassRespawnRandom.GetIteratedRandomSeed()));
                }
            }
            else
            {
                jsonObject.Put("buildings", this.SaveGameObjects(LogicGameObjectType.BUILDING, layoutId));
                jsonObject.Put("obstacles", this.SaveObstacles(layoutId));
                jsonObject.Put("traps", this.SaveGameObjects(LogicGameObjectType.TRAP, layoutId));
                jsonObject.Put("decos", this.SaveGameObjects(LogicGameObjectType.DECO, layoutId));
                jsonObject.Put("heroFlags", this.SaveGameObjects(LogicGameObjectType.HERO_FLAG, layoutId));

                if (!this.m_level.IsNpcVillage())
                {
                    if (LogicDataTables.GetGlobals().SaveVillageObjects())
                    {
                        jsonObject.Put("vobjs", this.SaveGameObjects(LogicGameObjectType.VILLAGE_OBJECT, layoutId));
                    }

                    if (this.m_gameObjects[(int) LogicGameObjectType.COMPOUND_BUILDING].Size() > 0)
                    {
                        jsonObject.Put("compounds", this.SaveGameObjects(LogicGameObjectType.COMPOUND_BUILDING, layoutId));
                    }

                    LogicJSONObject respawnObject = new LogicJSONObject();

                    int passedSecs = LogicTime.GetTicksInSeconds(this.m_level.GetLogicTime().GetTick());

                    respawnObject.Put("secondsFromLastRespawn", new LogicJSONNumber(passedSecs + this.m_secondsFromLastRespawn));
                    respawnObject.Put("respawnSeed", new LogicJSONNumber(this.m_obstacleRespawnRandom.GetIteratedRandomSeed()));
                    respawnObject.Put("obstacleClearCounter", new LogicJSONNumber(this.m_obstacleClearCounter));

                    respawnObject.Put("time_to_gembox_drop", new LogicJSONNumber(this.m_gemBoxDropSecs - passedSecs));
                    respawnObject.Put("time_in_gembox_period", new LogicJSONNumber(this.m_gemBoxPeriodSecs - passedSecs));

                    if (this.m_specialObstacleData != null)
                    {
                        respawnObject.Put("time_to_special_drop", new LogicJSONNumber(this.m_specialObstacleDropSecs - passedSecs));
                        respawnObject.Put("time_to_special_period", new LogicJSONNumber(this.m_specialObstaclePeriodSecs - passedSecs));
                    }

                    jsonObject.Put("respawnVars", respawnObject);
                }
            }
        }

        public void SaveToSnapshot(LogicJSONObject jsonObject, bool saveState, int stage)
        {
            this.SaveToSnapshot(jsonObject, this.m_level.GetActiveLayout(this.m_villageType), this.m_level.GetCapitalDistrict() != null, true, false, saveState, stage, false);
        }

        public void SaveToSnapshot(LogicJSONObject jsonObject, int layoutId, bool saveObstacles, bool value5, bool onlyPlaced, bool saveState, int stage, bool saveTombstones)
        {
            string suffix = this.m_villageType == 1 ? "2" : string.Empty;

            jsonObject.Put("buildings" + suffix, this.SaveGameObjects(LogicGameObjectType.BUILDING, layoutId, onlyPlaced || value5 && layoutId != this.m_level.GetActiveLayout(this.m_villageType), saveState, stage));

            if (saveObstacles)
            {
                LogicArrayList<LogicGameObject> obstacles = this.m_gameObjects[(int) LogicGameObjectType.OBSTACLE];
                LogicJSONArray obstacleArray = new LogicJSONArray(obstacles.Size());

                for (int i = 0; i < obstacles.Size(); i++)
                {
                    LogicObstacle obstacle = (LogicObstacle) obstacles[i];

                    if (!obstacle.IsFadingOut() && (!saveState || !obstacle.IsTombstone() || saveTombstones || this.m_level.GetCapitalDistrict() != null))
                    {
                        this.SaveGameObjectSnapshot(obstacleArray, obstacle, layoutId, saveState, stage);
                    }
                }

                jsonObject.Put("obstacles" + suffix, obstacleArray);
            }

            jsonObject.Put("traps" + suffix, this.SaveGameObjects(LogicGameObjectType.TRAP, layoutId, onlyPlaced, saveState, stage));
            jsonObject.Put("decos" + suffix, this.SaveGameObjects(LogicGameObjectType.DECO, layoutId, onlyPlaced, saveState, stage));
            jsonObject.Put("heroFlags" + suffix, this.SaveGameObjects(LogicGameObjectType.HERO_FLAG, layoutId, onlyPlaced, saveState, stage));

            if (saveObstacles && stage == 0 && LogicDataTables.GetGlobals().SaveVillageObjects())
            {
                LogicArrayList<LogicGameObject> villageObjects = this.m_gameObjects[(int) LogicGameObjectType.VILLAGE_OBJECT];
                LogicJSONArray villageObjectArray = new LogicJSONArray(villageObjects.Size());

                for (int i = 0; i < villageObjects.Size(); i++)
                {
                    this.SaveGameObjectSnapshot(villageObjectArray, villageObjects[i], layoutId, saveState, villageObjects[i].GetStage());
                }

                jsonObject.Put("vobjs" + suffix, villageObjectArray);
            }

            LogicArrayList<LogicGameObject> ruins = this.m_gameObjects[(int) LogicGameObjectType.COMPOUND_BUILDING];

            if (ruins.Size() >= 1)
            {
                LogicJSONArray ruinArray = new LogicJSONArray(ruins.Size());

                for (int i = 0; i < ruins.Size(); i++)
                {
                    if (!ruins[i].ShouldDestruct())
                    {
                        this.SaveGameObjectSnapshot(ruinArray, ruins[i], layoutId, saveState, stage);
                    }
                }

                jsonObject.Put("compounds" + suffix, ruinArray);
            }

            if (saveState && this.m_villageType == 0)
            {
                if (LogicDataTables.GetGlobals().SaveSpellState())
                {
                    LogicArrayList<LogicGameObject> spells = this.m_gameObjects[(int) LogicGameObjectType.SPELL];
                    LogicJSONArray spellArray = new LogicJSONArray(spells.Size());

                    for (int i = 0; i < spells.Size(); i++)
                    {
                        if (((LogicSpell) spells[i]).CanPersist())
                        {
                            this.SaveGameObjectSnapshot(spellArray, spells[i], layoutId, true, stage);
                        }
                    }

                    jsonObject.Put("spell_state", spellArray);
                }

                LogicJSONArray unitArray = this.SavePersistedUnits();

                if (unitArray.Size() != 0)
                {
                    jsonObject.Put("persisted_units", unitArray);
                }
            }
        }

        private LogicJSONArray SavePersistedUnits()
        {
            LogicJSONArray unitArray = new LogicJSONArray();

            if (this.m_savedDistrictDefenders.Size() != 0)
            {
                for (int i = 0; i + 4 < this.m_savedDistrictDefenders.Size(); i += 5)
                {
                    LogicJSONObject unitObject = new LogicJSONObject();

                    unitObject.Put("id", new LogicJSONNumber(this.m_savedDistrictDefenders[i]));
                    unitObject.Put("x", new LogicJSONNumber(this.m_savedDistrictDefenders[i + 1]));
                    unitObject.Put("y", new LogicJSONNumber(this.m_savedDistrictDefenders[i + 2]));
                    unitObject.Put("hp", new LogicJSONNumber(this.m_savedDistrictDefenders[i + 3]));
                    unitObject.Put("lvl", new LogicJSONNumber(this.m_savedDistrictDefenders[i + 4]));
                    unitArray.Add(unitObject);
                }

                return unitArray;
            }

            for (int i = 0; i < this.m_districtDefenders.Size(); i++)
            {
                LogicCharacter character = this.m_districtDefenders[i];

                if (!character.IsAlive())
                {
                    continue;
                }

                LogicTile tile = character.GetTileMap().GetTile(character.GetX() >> 9, character.GetY() >> 9);

                if (tile != null && (character.IsFlying() || !tile.HasWater() && tile.GetWall() == null))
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

        private LogicJSONArray SaveRuins()
        {
            LogicArrayList<LogicGameObject> ruins = this.m_gameObjects[(int) LogicGameObjectType.COMPOUND_BUILDING];
            LogicJSONArray jsonArray = new LogicJSONArray(ruins.Size());

            for (int i = 0; i < ruins.Size(); i++)
            {
                if (!ruins[i].ShouldDestruct())
                {
                    LogicJSONObject jsonObject = new LogicJSONObject();

                    jsonObject.Put("data", new LogicJSONNumber(ruins[i].GetData().GetGlobalID()));
                    jsonObject.Put("id", new LogicJSONNumber(ruins[i].GetGlobalID()));
                    ruins[i].Save(jsonObject, this.m_villageType);

                    jsonArray.Add(jsonObject);
                }
            }

            return jsonArray;
        }

        private LogicJSONArray SaveGameObjects(LogicGameObjectType gameObjectType, int layoutId, bool onlyPlaced, bool saveState, int stage)
        {
            LogicArrayList<LogicGameObject> gameObjects = this.m_gameObjects[(int) gameObjectType];
            LogicJSONArray jsonArray = new LogicJSONArray(gameObjects.Size());

            for (int i = 0; i < gameObjects.Size(); i++)
            {
                LogicVector2 position = gameObjects[i].GetPositionLayout(layoutId, false);

                if (!onlyPlaced || position.m_x != -1 && position.m_y != -1)
                {
                    this.SaveGameObjectSnapshot(jsonArray, gameObjects[i], layoutId, saveState, stage);
                }
            }

            return jsonArray;
        }

        private void SaveGameObjectSnapshot(LogicJSONArray jsonArray, LogicGameObject gameObject, int layoutId, bool saveState, int stage)
        {
            if (this.m_villageType == 1 && gameObject.GetStage() != stage)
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
            LogicArrayList<LogicGameObject> gameObjects = this.m_gameObjects[(int) gameObjectType];
            LogicJSONArray jsonArray = new LogicJSONArray(gameObjects.Size());

            for (int i = 0, cnt = gameObjects.Size(); i < cnt; i++)
            {
                LogicGameObject gameObject = gameObjects[i];
                LogicJSONObject jsonObject = new LogicJSONObject();

                jsonObject.Put("data", new LogicJSONNumber(gameObject.GetData().GetGlobalID()));
                jsonObject.Put("id", new LogicJSONNumber(gameObject.GetGlobalID()));
                gameObject.Save(jsonObject, this.m_villageType);
                jsonArray.Add(jsonObject);
            }

            if (gameObjectType == LogicGameObjectType.DECO)
            {
                for (int i = 0; i < this.m_unknownDecorations.Size(); i++)
                    jsonArray.Add(LogicJSONParser.ParseObject(this.m_unknownDecorations[i]));
            }

            return jsonArray;
        }

        public LogicJSONArray SaveObstacles()
        {
            LogicArrayList<LogicGameObject> gameObjects = this.m_gameObjects[(int) LogicGameObjectType.OBSTACLE];
            LogicJSONArray jsonArray = new LogicJSONArray(gameObjects.Size());

            for (int i = 0, cnt = gameObjects.Size(); i < cnt; i++)
            {
                LogicObstacle gameObject = (LogicObstacle) gameObjects[i];

                if (!gameObject.IsFadingOut())
                {
                    LogicJSONObject jsonObject = new LogicJSONObject();

                    jsonObject.Put("data", new LogicJSONNumber(gameObject.GetData().GetGlobalID()));
                    jsonObject.Put("id", new LogicJSONNumber(gameObject.GetGlobalID()));
                    gameObject.Save(jsonObject, this.m_villageType);
                    jsonArray.Add(jsonObject);
                }
            }

            return jsonArray;
        }

        public LogicJSONArray SaveGameObjects(LogicGameObjectType gameObjectType, int layoutId)
        {
            LogicArrayList<LogicGameObject> gameObjects = this.m_gameObjects[(int) gameObjectType];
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
            LogicArrayList<LogicGameObject> gameObjects = this.m_gameObjects[(int) LogicGameObjectType.OBSTACLE];
            LogicJSONArray jsonArray = new LogicJSONArray(gameObjects.Size());

            for (int i = 0, cnt = gameObjects.Size(); i < cnt; i++)
            {
                LogicObstacle gameObject = (LogicObstacle) gameObjects[i];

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
            return this.m_clockTower;
        }

        public LogicBuilding GetAllianceCastle()
        {
            return this.m_allianceCastle;
        }

        public LogicAlliancePortal GetAlliancePortal()
        {
            return this.m_alliancePortal;
        }

        public LogicVillageObject GetShipyard()
        {
            return this.m_shipyard;
        }

        public LogicBuilding GetLaboratory()
        {
            return this.m_laboratory;
        }

        public LogicBuilding GetSeasonalDefenseBuilding()
        {
            return this.m_seasonalDefenseBuilding;
        }

        // Truncate after adding all three groups.
        internal int GetDefenseStrength()
        {
            LogicAvatar owner = this.m_level.GetHomeOwnerAvatar();
            LogicBuilding tavern = this.GetHeroTavern();
            int count = tavern != null
                ? LogicDataTables.GetGlobals().GetHeroSlotCount(tavern.GetUpgradeLevel())
                : this.GetGameObjects(LogicGameObjectType.HERO_FLAG).Size();

            var weights = new System.Collections.Generic.List<int>();
            LogicDataTable table = LogicDataTables.GetTable(LogicDataType.HERO);
            for (int i = 0; i < table.GetItemCount(); i++)
            {
                var hero = (LogicHeroData) table.GetItemAt(i);
                if (owner.GetHeroState(hero) != 0 && hero.IsProductionEnabled())
                    weights.Add(hero.GetStrengthWeight2(owner.GetUnitUpgradeLevel(hero)));
            }
            weights.Sort();
            float heroes = 0;
            for (int i = 0; i < count && i < weights.Count; i++)
                heroes += weights[weights.Count - i - 1] * 0.1f;

            int guardianStrength = -1;
            var guardians = this.m_level.GetGuardianManager().GetGuardians();
            for (int i = 0; i < guardians.Size(); i++)
                guardianStrength = LogicMath.Max(guardianStrength, guardians[i].GetStrength(this.m_level.GetGuardianManager().GetUpgradeLevel(guardians[i])));

            // The client does not round the weight of a building before it adds it.
            float buildings = 0;
            var placed = this.GetGameObjects(LogicGameObjectType.BUILDING);
            for (int i = 0; i < placed.Size(); i++)
            {
                var building = (LogicBuilding) placed[i];
                if (building.IsLocked())
                    continue;
                LogicBuildingData buildingData = building.GetBuildingData();
                int upgLevel = building.GetUpgradeLevel();
                int strength = buildingData.GetStrengthWeight(upgLevel);
                LogicWeaponComponent weaponComponent = building.GetWeaponComponent();
                if (weaponComponent != null)
                {
                    // The spells of a Spell Tower are no weapon of its level.
                    LogicWeaponData weaponData = buildingData.GetWeaponData(upgLevel);
                    if (weaponData != null)
                        strength = weaponData.GetComponentData(weaponComponent.GetWeaponLevel()).GetStrengthWeight();
                }
                else if (building.GetMiniLevel() >= 0)
                    strength += buildingData.GetMiniLevelData()?.GetStrengthWeight(building.GetMiniLevel()) ?? 0;
                else if (building.GetSeasonalDefenseComponent() != null)
                    strength = building.GetSeasonalDefenseComponent().GetStrengthWeight();
                if (guardianStrength >= 0 && building.GetComponent(LogicComponentType.GUARDIAN) != null &&
                    buildingData.GetHousesGuardians(upgLevel))
                    strength += guardianStrength;
                buildings = System.MathF.FusedMultiplyAdd(strength, 0.1f, buildings);
            }

            var pending = this.m_level.GetUnplacedBuildings();
            for (int i = 0; i < pending.Size(); i++)
            {
                if (pending[i].GetData() is LogicBuildingData data && data.GetVillageType() == this.m_villageType)
                    buildings = System.MathF.FusedMultiplyAdd(data.GetStrengthWeight(LogicMath.Min(pending[i].GetCount(), data.GetUpgradeLevelCount() - 1)), 0.1f, buildings);
            }

            float traps = 0;
            var devices = this.GetGameObjects(LogicGameObjectType.TRAP);
            for (int i = 0; i < devices.Size(); i++)
            {
                var trap = (LogicTrap) devices[i];
                if (!trap.GetTrapData().IsDeprecated())
                    traps += trap.GetTrapData().GetStrengthWeight(trap.GetUpgradeLevel()) * 0.1f;
            }
            return (int) (buildings + heroes + traps);
        }

        public LogicBuilding GetHeroTavern()
        {
            if (this.m_heroTavern != null && this.m_heroTavern.IsConstructing() && !this.m_heroTavern.IsUpgrading())
            {
                return null;
            }

            return this.m_heroTavern;
        }

        public LogicCharacter GetControlledHero()
        {
            return this.m_controlledHero;
        }

        public void SetControlledHero(LogicCharacter character)
        {
            this.m_controlledHero = character;
        }

        public LogicBuilding GetPetShop()
        {
            return this.m_petShop;
        }

        public LogicBuilding GetBlacksmith()
        {
            return this.m_blacksmith;
        }

        public LogicArrayList<LogicVillageObject> GetVillageObjectsByStage()
        {
            return this.m_villageObjectsByStage;
        }

        public void ClearRecalledUnits()
        {
            this.m_recalledUnitLists.Clear();
            this.m_allianceRecalledUnitLists.Clear();
        }

        public LogicArrayList<LogicArrayList<LogicCharacter>> GetRecalledUnitLists(bool allianceSpell)
        {
            return allianceSpell ? this.m_allianceRecalledUnitLists : this.m_recalledUnitLists;
        }

        public void AddRecalledUnits(LogicArrayList<LogicCharacter> units, bool allianceSpell)
        {
            this.GetRecalledUnitLists(allianceSpell).Add(units);
        }

        public LogicGameObject GetFirstWallPiece()
        {
            LogicArrayList<LogicGameObject> buildings = this.m_gameObjects[(int) LogicGameObjectType.BUILDING];

            for (int i = 0; i < buildings.Size(); i++)
            {
                if (buildings[i].IsWall())
                {
                    return buildings[i];
                }
            }

            return null;
        }

        public LogicBuilding GetAltarForHeroData(LogicHeroData data, bool compareBuildingData)
        {
            LogicArrayList<LogicGameObject> buildings = this.m_gameObjects[(int) LogicGameObjectType.BUILDING];

            for (int i = 0; i < buildings.Size(); i++)
            {
                if (buildings[i].GetGameObjectType() == LogicGameObjectType.BUILDING)
                {
                    LogicBuilding building = (LogicBuilding) buildings[i];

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

        public void ReplaceDeadHero()
        {
            if (this.m_villageType != 1)
            {
                return;
            }

            LogicNpcAvatar trainerAvatar = LogicNpcAvatar.GetTrainerAvatar(this.m_level.GetHomeOwnerAvatar());

            if (trainerAvatar != null)
            {
                LogicBuilderBaseUnitSlot slot = trainerAvatar.GetBuilderBaseUnitSlot(LogicDataTables.GetBuilderBaseHeroSlot());
                LogicHeroData hero = trainerAvatar.GetFixedArmyHeroStage(this.m_level.GetStage());

                if (hero != null && hero != slot.Unit)
                {
                    LogicData previous = slot.Unit;
                    slot.Unit = hero;
                    slot.UnitCount = 1;
                    this.m_level.GetGameListener().BuilderBaseUnitsChanged(slot, previous);
                }
            }
            else
            {
                LogicAvatar visitorAvatar = this.m_level.GetVisitorAvatar();
                LogicCalendar calendar = this.m_level.GetCalendar();
                LogicDataTable heroTable = LogicDataTables.GetTable(LogicDataType.HERO);
                LogicBuilderBaseUnitSlot slot = visitorAvatar.GetBuilderBaseUnitSlot(LogicDataTables.GetBuilderBaseHeroSlot());

                if (slot != null && slot.Unit != null && slot.UnitCount == 0 && slot.GetUnits().Size() == 0)
                {
                    for (int i = 0; i < heroTable.GetItemCount(); i++)
                    {
                        LogicHeroData hero = (LogicHeroData) heroTable.GetItemAt(i);

                        if (hero.GetVillageType() == 1 && hero != slot.Unit && visitorAvatar.IsHeroAvailableForAttack(hero, this.m_level.CanDeployUpgradingHeroes()) && calendar.IsProductionEnabled(hero))
                        {
                            slot.Unit = hero;
                            slot.UnitCount = 1;
                            this.m_level.GetGameListener().BuilderBaseUnitsChanged(slot, hero);

                            break;
                        }
                    }
                }
            }
        }

        public void SetNextStageAttack(LogicJSONObject home)
        {
            if (this.m_villageType != 1)
                return;

            this.m_listener.ClearAllObjects();
            LogicNpcAvatar trainer = LogicNpcAvatar.GetTrainerAvatar(this.m_level.GetHomeOwnerAvatar());
            LogicAvatar army = trainer ?? this.m_level.GetVisitorAvatar();
            LogicArrayList<LogicGameObject> survivors = new LogicArrayList<LogicGameObject>(10);
            LogicArrayList<LogicGameObject> characters = this.GetGameObjects(LogicGameObjectType.CHARACTER);

            // Removal order determines component order.
            while (characters.Size() > 0)
            {
                LogicCharacter unit = (LogicCharacter) characters[characters.Size() - 1];
                characters.Remove(characters.Size() - 1);
                if (!unit.CarriesOverToNextStage())
                {
                    army.RemoveUnitFromBuilderBaseUnitSlot(unit);
                    this.DestructGameObject(unit);
                    continue;
                }

                unit.SetRecalled();
                unit.ResetHeroAbilityExtraPower();
                unit.SetStage(this.m_level.GetStage());
                if (!unit.IsHero())
                {
                    LogicHitpointComponent health = unit.GetHitpointComponent();
                    LogicBuildingData recovery = LogicDataTables.GetRecoveryBuildingData();
                    int level = trainer == null ? army.GetRecoveryBuildingLevel() : recovery.GetMaxUpgradeLevelForTownHallLevel(this.GetTownHall().GetUpgradeLevel());
                    health.AddHitpoints(health.GetMaxHitpoints() * recovery.GetHealthRecoveryPercent(level) / 10000);
                    unit.GetListener().Healed();
                }

                LogicSpecialAbilityComponent abilities = unit.GetSpecialAbilityComponent();
                abilities?.DeactivateAbilities();
                abilities?.ResetCooldowns();
                unit.GetCombatComponent().SetWaitIdleTime(0);
                survivors.Add(unit);
            }

            this.m_gameObjects[(int) LogicGameObjectType.CHARACTER] = survivors;
            this.ReplaceDeadHero();
            LogicArrayList<LogicGameObject> projectiles = this.GetGameObjects(LogicGameObjectType.PROJECTILE);
            while (projectiles.Size() > 0)
            {
                LogicGameObject projectile = projectiles[projectiles.Size() - 1];
                projectiles.Remove(projectiles.Size() - 1);
                this.DestructGameObject(projectile);
            }

            LogicGameObjectType[] types = { LogicGameObjectType.BUILDING, LogicGameObjectType.OBSTACLE, LogicGameObjectType.TRAP, LogicGameObjectType.DECO, LogicGameObjectType.HERO_FLAG };
            this.m_previousStageObjects ??= new LogicArrayList<LogicGameObject>();
            foreach (LogicGameObjectType type in types)
            {
                LogicArrayList<LogicGameObject> objects = this.GetGameObjects(type);
                this.m_previousStageObjects.AddAll(objects);
                objects.Clear();
            }

            this.m_componentManager.ClearComponents();
            for (int i = 0; i < survivors.Size(); i++)
            {
                for (int j = 0; j < LogicComponent.COMPONENT_TYPE_COUNT; j++)
                {
                    LogicComponent component = survivors[i].GetComponent((LogicComponentType) j, false);
                    if (component != null)
                        this.m_componentManager.AddComponent(component);
                }
                this.m_listener.AddGameObject(survivors[i].GetListener());
            }

            foreach (string key in new[] { "buildings2", "traps2", "decos2", "heroFlags2", "obstacles2" })
            {
                LogicJSONArray objects = home.GetJSONArray(key);
                if (objects != null)
                    this.LoadGameObjectsJsonArray(objects, true);
            }
            foreach (LogicGameObjectType type in types)
            {
                LogicArrayList<LogicGameObject> objects = this.GetGameObjects(type);
                for (int i = 0, size = objects.Size(); i < size; i++)
                    objects[i].LoadingFinished();
            }
        }

        public void StageCompleted()
        {
            LogicArrayList<LogicGameObject> characters = this.m_gameObjects[(int) LogicGameObjectType.CHARACTER];

            for (int i = 0, size = characters.Size(); i < size; i++)
            {
                ((LogicCharacter) characters[i]).OnStageCompleted();
            }

            if (this.m_level.GetLiveGlobalManager().GetDestroyProjectilesOnStageComplete())
            {
                LogicArrayList<LogicGameObject> projectiles = this.m_gameObjects[(int) LogicGameObjectType.PROJECTILE];

                while (projectiles.Size() > 0)
                {
                    LogicGameObject projectile = projectiles[projectiles.Size() - 1];

                    projectiles.Remove(projectiles.Size() - 1);
                    this.DestructGameObject(projectile);
                }
            }
        }

        public LogicCharacter GetClosestAttackingHero(LogicVector2 position)
        {
            LogicArrayList<LogicGameObject> characters = this.m_gameObjects[(int) LogicGameObjectType.CHARACTER];
            LogicCharacter closestHero = null;
            int closestDistance = 0x7FFFFFFF;

            for (int i = 0; i < characters.Size(); i++)
            {
                LogicCharacter character = (LogicCharacter) characters[i];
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
