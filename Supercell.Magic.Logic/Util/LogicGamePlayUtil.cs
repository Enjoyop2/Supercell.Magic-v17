namespace Supercell.Magic.Logic.Util
{
    using Supercell.Magic.Logic.Avatar;
    using Supercell.Magic.Logic.Battle;
    using Supercell.Magic.Logic.Calendar;
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.GameObject;
    using Supercell.Magic.Logic.GameObject.Component;
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Logic.Manager;
    using Supercell.Magic.Logic.Time;
    using Supercell.Magic.Logic.Unit;
    using Supercell.Magic.Titan.Math;
    using Supercell.Magic.Titan.Util;

    public static class LogicGamePlayUtil
    {
        private const int PASS_PERK_TROOP_TRAINING_BOOST = 34;
        private const int PASS_PERK_BUILDING_BOOST = 37;
        private const int PASS_PERK_RESEARCH_BOOST = 74;
        private const int PROGRESS_TRACK_EVENT_TROOP_TRAINING_BOOST = 127;
        private const int PROGRESS_TRACK_EVENT_BUILDING_BOOST = 128;
        private const int PROGRESS_TRACK_EVENT_RESEARCH_BOOST = 129;

        public static bool GetBoostedLevel(LogicAvatar avatar, LogicCombatItemData data, out int upgLevel)
        {
            upgLevel = 0;

            switch (data.GetDataType())
            {
                case LogicDataType.CHARACTER:
                case LogicDataType.SPELL:
                    if (!LogicDataTables.GetGlobals().BoosterMaxOutHeroes() && data.GetProductionQueueType() == LogicCombatItemData.COMBAT_ITEM_TYPE_HERO ||
                        data.IsEnableByCalendar())
                    {
                        return false;
                    }

                    upgLevel = avatar.GetUnitUpgradeLevelForTH(data);
                    return true;

                case LogicDataType.HERO:
                {
                    int townHallLevel = avatar.GetTownHallLevel(data.GetVillageType());
                    upgLevel = avatar.GetUnitUpgradeLevel(data);

                    for (int i = data.GetUpgradeLevelCount() - 1; i > upgLevel; i--)
                    {
                        if (((LogicHeroData) data).GetRequiredTownHallLevel(i) <= townHallLevel)
                        {
                            upgLevel = i;
                            return true;
                        }
                    }

                    return false;
                }

                case LogicDataType.PET:
                    upgLevel = data.GetMaxUpgradeLevelForTownHallLevel(avatar.GetTownHallLevel(data.GetVillageType()));
                    return true;

                default:
                    return false;
            }
        }

        public static void BoostAllProduction(LogicLevel level, int secs)
        {
            LogicGameObjectManager gameObjectManager = level.GetGameObjectManagerAt(0);
            LogicUnitProduction[] productions =
            {
                gameObjectManager.GetUnitProduction(), gameObjectManager.GetSpellProduction(),
                gameObjectManager.GetUnitProduction(LogicCombatItemData.COMBAT_ITEM_TYPE_SIEGE_MACHINE)
            };

            foreach (LogicUnitProduction production in productions)
            {
                production.SetBoostPause(false);
                production.Boost(secs, true);
            }

            LogicGamePlayUtil.RefreshProductionBuildings(level);
        }

        public static void BoostAllHeroes(LogicLevel level, int secs)
        {
            LogicBuilding heroTavern = level.GetGameObjectManagerAt(0).GetHeroTavern();

            if (heroTavern != null)
            {
                heroTavern.SetBoostPause(false);
                heroTavern.Boost(secs > 0 ? secs : heroTavern.GetMaxBoostTime(), true);
                heroTavern.GetListener()?.RefreshState();
            }
        }

        public static LogicTimer StartHeroUpgrade(LogicBuilding building, LogicGameObject workerTarget, LogicHeroData hero, int upgradeTime)
        {
            LogicLevel level = building.GetLevel();
            LogicAvatar homeOwnerAvatar = level.GetHomeOwnerAvatar();
            LogicTimer timer = new LogicTimer();

            level.GetWorkerManagerById(building.GetBuildingData().GetVillageType()).AllocateWorker(workerTarget);
            timer.StartTimer(upgradeTime, level.GetLogicTime(), true, level.GetHomeOwnerAvatarChangeListener().GetCurrentTimestamp());

            if (!level.CanHeroBeUsedWhileUpgrading(hero))
            {
                homeOwnerAvatar.SetHeroState(hero, 1);
                homeOwnerAvatar.GetChangeListener().CommodityCountChanged(2, hero, 1);
                building.GetListener()?.RefreshState();
            }

            level.GetActionsTracker().StartedUpgrade(hero);

            return timer;
        }

        public static void FinishHeroUpgrade(LogicBuilding building, LogicGameObject workerTarget, LogicHeroData hero, int upgradeLevel)
        {
            LogicAvatar homeOwnerAvatar = building.GetLevel().GetHomeOwnerAvatar();
            int currentLevel = homeOwnerAvatar.GetUnitUpgradeLevel(hero);

            if (upgradeLevel == 0 || upgradeLevel > currentLevel)
            {
                homeOwnerAvatar.CommodityCountChangeHelper(1, hero, upgradeLevel - currentLevel);
            }

            LogicGamePlayUtil.StopHeroUpgrade(building, workerTarget, hero);
            building.GetLevel().GetActionsTracker().FinishedUpgrade(hero, upgradeLevel);
            building.GetLevel().UpgradeCompleted(hero, upgradeLevel, false);
        }

        public static void CancelHeroUpgrade(LogicBuilding building, LogicGameObject workerTarget, LogicHeroData hero)
        {
            LogicAvatar homeOwnerAvatar = building.GetLevel().GetHomeOwnerAvatar();
            int upgradeLevel = homeOwnerAvatar.GetUnitUpgradeLevel(hero);

            homeOwnerAvatar.CommodityCountChangeHelper(0, hero.GetUpgradeResource(upgradeLevel),
                                                       LogicDataTables.GetGlobals().GetHeroUpgradeCancelMultiplier() * hero.GetUpgradeCost(upgradeLevel, building.GetLevel()) / 100);
            LogicGamePlayUtil.StopHeroUpgrade(building, workerTarget, hero);
        }

        private static void StopHeroUpgrade(LogicBuilding building, LogicGameObject workerTarget, LogicHeroData hero)
        {
            LogicAvatar homeOwnerAvatar = building.GetLevel().GetHomeOwnerAvatar();

            building.GetLevel().GetWorkerManagerById(building.GetBuildingData().GetVillageType()).DeallocateWorker(workerTarget);
            homeOwnerAvatar.SetHeroState(hero, 3);
            homeOwnerAvatar.GetChangeListener().CommodityCountChanged(2, hero, 3);
            building.GetListener()?.RefreshState();
        }

        public static bool SpeedUpHeroUpgrade(LogicBuilding building, LogicHeroData hero, int costType, int remainingSecs)
        {
            LogicLevel level = building.GetLevel();

            if (!level.GetHomeOwnerAvatar().IsClientAvatar())
            {
                return false;
            }

            LogicClientAvatar clientAvatar = (LogicClientAvatar) level.GetHomeOwnerAvatar();

            if (costType == 1)
            {
                LogicBoosterData boosterData = LogicGamePlayUtil.GetSpeedupBoosterIfHasEnough(hero, clientAvatar, 1);

                if (boosterData == null)
                {
                    return false;
                }

                clientAvatar.CommodityCountChangeHelper(0, boosterData, -1);
                return true;
            }

            int speedUpCost = LogicGamePlayUtil.GetSpeedUpCost(remainingSecs, 0, building.GetVillageType(), level);

            if (!clientAvatar.HasEnoughDiamonds(speedUpCost, true, level))
            {
                return false;
            }

            clientAvatar.UseDiamonds(speedUpCost);
            clientAvatar.GetChangeListener().DiamondPurchaseMade(10, hero.GetGlobalID(), clientAvatar.GetUnitUpgradeLevel(hero) + 1, speedUpCost, level.GetVillageType());
            return true;
        }

        public static bool SpeedUpHealth(LogicBuilding building, LogicHeroData hero)
        {
            LogicLevel level = building.GetLevel();

            if (!level.GetHomeOwnerAvatar().IsClientAvatar())
            {
                return false;
            }

            LogicClientAvatar clientAvatar = (LogicClientAvatar) level.GetHomeOwnerAvatar();

            if (clientAvatar.GetFreeUnitCount(hero) >= 1)
            {
                clientAvatar.SetFreeUnitCount(hero, -1, level);
            }
            else
            {
                int speedUpCost = clientAvatar.GetSpeedUpHealthCost(hero);

                if (!clientAvatar.HasEnoughDiamonds(speedUpCost, true, level))
                {
                    return false;
                }

                clientAvatar.UseDiamonds(speedUpCost);
                clientAvatar.GetChangeListener().DiamondPurchaseMade(9, hero.GetGlobalID(), clientAvatar.GetUnitUpgradeLevel(hero) + 1, speedUpCost, level.GetVillageType());
            }

            clientAvatar.SetHeroToFullHealth(hero, false);
            return true;
        }

        public static void TickHeroVariables(LogicBuilding building, LogicHeroTickDataHelper dataHelper)
        {
            LogicGlobals globals = LogicDataTables.GetGlobals();
            int regenerationInterval = 1000;
            int clockTowerFastForward = 0;

            if (building.GetLevel().GetRemainingClockTowerBoostTime() > 0 && building.GetBuildingData().GetVillageType() == 1)
            {
                regenerationInterval /= globals.GetClockTowerBoostMultiplier();
                clockTowerFastForward = 4 * globals.GetClockTowerBoostMultiplier() - 4;
            }

            dataHelper.Tick(clockTowerFastForward, regenerationInterval);
        }

        public static bool ApplyHeroVariables(LogicBuilding building, LogicTimer upgradeTimer, LogicHeroData hero, LogicHeroTickDataHelper dataHelper)
        {
            if (upgradeTimer != null)
            {
                upgradeTimer.SetFastForward(upgradeTimer.GetFastForward() + dataHelper.GetClockTowerFastForward());
                LogicGamePlayUtil.ApplyBuilderBoostToTimer(upgradeTimer, building.GetLevel(), building.GetVillageType());
                LogicGamePlayUtil.ApplyBuilderApprenticeBoostToTimer(upgradeTimer, building.GetLevel(), hero.GetGlobalID(), hero.GetVillageType(), -1);
            }

            if (dataHelper.GetHealthSecondPassed())
            {
                building.GetLevel().GetHomeOwnerAvatar().FastForwardHeroHealth(hero, 1);
            }

            return upgradeTimer != null && upgradeTimer.GetRemainingSeconds(building.GetLevel().GetLogicTime()) == 0;
        }

        public static LogicHeroFastForwardDataHelper CalcHeroFastForwardVariables(LogicBuilding building, int secs)
        {
            LogicHeroFastForwardDataHelper dataHelper = new LogicHeroFastForwardDataHelper();
            dataHelper.SetSeconds(secs);
            dataHelper.SetHealthSeconds(secs);
            LogicGlobals globals = LogicDataTables.GetGlobals();
            LogicLevel level = building.GetLevel();

            if (level.GetRemainingClockTowerBoostSeconds() > 0 && !level.GetClockTowerBoostPaused() && building.GetVillageType() == 1)
            {
                dataHelper.SetClockTowerSeconds(LogicMath.Min(level.GetRemainingClockTowerBoostSeconds(), secs) * (globals.GetClockTowerBoostMultiplier() - 1));
                dataHelper.SetHealthSeconds(dataHelper.GetHealthSeconds() + dataHelper.GetClockTowerSeconds());
            }

            return dataHelper;
        }

        public static void ApplyHeroFastForwardVariables(LogicBuilding building, LogicTimer upgradeTimer, LogicHeroData hero, LogicHeroFastForwardDataHelper dataHelper)
        {
            LogicLevel level = building.GetLevel();

            level.GetHomeOwnerAvatar().FastForwardHeroHealth(hero, dataHelper.GetHealthSeconds());

            if (upgradeTimer != null)
            {
                if (!upgradeTimer.IsUsingEndTimestamp(level))
                {
                    upgradeTimer.StartTimer(upgradeTimer.GetRemainingSeconds(level.GetLogicTime()) - dataHelper.GetSeconds(), level.GetLogicTime(), false, -1);
                }
                else
                {
                    upgradeTimer.AdjustEndSubtick(level);
                }

                upgradeTimer.AddSpecialFastForwardedSeconds(dataHelper.GetClockTowerSeconds());
                LogicGamePlayUtil.ApplyBuilderBoostToTimerFastForward(upgradeTimer, dataHelper.GetSeconds(), level, building.GetVillageType());
                LogicGamePlayUtil.ApplyBuilderApprenticeBoostToTimerFastForward(upgradeTimer, dataHelper.GetSeconds(), level, hero.GetGlobalID(), hero.GetVillageType(), -1);
            }
        }

        public static void LoadingFinishedForHero(LogicBuilding building, LogicTimer upgradeTimer, LogicHeroData hero, int upgradeTime, bool unlocked)
        {
            LogicLevel level = building.GetLevel();
            LogicAvatar homeOwnerAvatar = level.GetHomeOwnerAvatar();

            homeOwnerAvatar.RefreshHeroState(hero, upgradeTimer, unlocked);

            if (upgradeTimer != null)
            {
                if (upgradeTimer.GetRemainingSeconds(level.GetLogicTime()) > upgradeTime)
                {
                    upgradeTimer.StartTimer(upgradeTime, level.GetLogicTime(), true, level.GetHomeOwnerAvatarChangeListener().GetCurrentTimestamp());
                }
            }

            LogicGamePlayUtil.LimitHeroRegeneration(level, homeOwnerAvatar, hero);
        }

        private static void LimitHeroRegeneration(LogicLevel level, LogicAvatar avatar, LogicHeroData hero)
        {
            int fullRegenerationTime = hero.GetFullRegenerationTimeSec(avatar.GetUnitUpgradeLevel(hero));

            if (fullRegenerationTime == 1)
            {
                fullRegenerationTime = 0;
            }

            int attackSecs = LogicMath.Min(avatar.GetHeroRegenerationSecondsLeft(hero, true), fullRegenerationTime);
            int defenceSecs = LogicMath.Min(avatar.GetHeroRegenerationSecondsLeft(hero, false), fullRegenerationTime);

            if (level.GetState() == 1)
            {
                int movedSecs = LogicMath.Min(fullRegenerationTime - defenceSecs, attackSecs);

                attackSecs -= movedSecs;
                defenceSecs += movedSecs;
            }

            if (attackSecs != avatar.GetHeroRegenerationSecondsLeft(hero, true))
            {
                avatar.SetHeroRegenerationSecondsLeft(hero, attackSecs, true);
                avatar.GetChangeListener().CommodityCountChanged(0, hero, attackSecs);
            }

            if (defenceSecs != avatar.GetHeroRegenerationSecondsLeft(hero, false))
            {
                avatar.SetHeroRegenerationSecondsLeft(hero, defenceSecs, false);
                avatar.GetChangeListener().CommodityCountChanged(4, hero, defenceSecs);
            }
        }

        public static void RefreshProductionBuildings(LogicLevel level)
        {
            LogicArrayList<LogicGameObject> buildings = level.GetGameObjectManager().GetGameObjects(LogicGameObjectType.BUILDING);

            for (int i = 0; i < buildings.Size(); i++)
            {
                LogicBuilding building = (LogicBuilding) buildings[i];

                if (building.GetBuildingData().GetUnitProduction(0) > 0)
                {
                    building.GetListener()?.RefreshState();
                }
            }
        }

        public static int GetMaxAllowedStageByBuilderHall(LogicLevel level)
        {
            LogicBuilding builderHall = level.GetGameObjectManagerAt(1).GetTownHall();
            return builderHall != null ? LogicGamePlayUtil.GetMaxAllowedStageByBuilderHall(builderHall.GetUpgradeLevel()) : 0;
        }

        public static int GetMaxAllowedStageByBuilderHall(int builderHallLevel)
        {
            return LogicDataTables.GetTownHallLevel(builderHallLevel)?.GetUnlockStage() ?? 0;
        }

        public static bool CanAddToBuilderBaseStage(LogicGameObjectData data, int count, LogicLevel level, int stage, int layoutId, bool editMode,
                                                    LogicGameObject ignoreObject)
        {
            if (count < 1 || data.GetVillageType() != 1)
            {
                return false;
            }

            if (data.GetStage() != -1)
            {
                return data.GetStage() == stage;
            }

            if (data.GetDataType() != LogicDataType.BUILDING && data.GetDataType() != LogicDataType.TRAP)
            {
                return true;
            }

            return count <= GetRemainingBuilderBaseBuildCount(data, level, stage, layoutId, editMode, ignoreObject);
        }

        public static int GetRemainingBuilderBaseBuildCount(LogicGameObjectData data, LogicLevel level, int stage, int layoutId, bool editMode,
                                                           LogicGameObject ignoreObject)
        {
            LogicBBStageData stageData = LogicDataTables.GetBuilderBaseStageData(stage);
            int maxCount = stageData != null ? stageData.GetMaxBuildingCount(data, level.GetTownHallLevel(1)) : 0;
            return LogicMath.Max(0, maxCount - GetBuilderBaseBuildCount(data, level, stage, layoutId, editMode, ignoreObject));
        }

        public static int GetBuilderBaseBuildCount(LogicGameObjectData data, LogicLevel level, int stage, int layoutId, bool editMode, LogicGameObject ignoreObject)
        {
            if (data.GetDataType() != LogicDataType.BUILDING && data.GetDataType() != LogicDataType.TRAP)
                return 0;

            bool savedLayout = editMode || layoutId != level.GetActiveLayout(1);
            bool isDefense = data is LogicBuildingData buildingData && buildingData.IsDefenseForBuildingLimits();
            LogicArrayList<LogicGameObject> gameObjects = level.GetGameObjectManagerAt(1).GetGameObjects(LogicGameObjectFactory.GetGameObjectType(data.GetDataType()));
            int count = 0;

            for (int i = 0; i < gameObjects.Size(); i++)
            {
                LogicGameObject gameObject = gameObjects[i];
                if (gameObject == ignoreObject)
                    continue;

                if (savedLayout)
                {
                    LogicVector2 position = gameObject.GetPositionLayout(layoutId, editMode);
                    if (position.m_x == -1 || position.m_y == -1 || gameObject.GetStageLayout(layoutId, editMode) != stage)
                        continue;
                }
                else if (gameObject.GetStage() != stage)
                    continue;

                if (data.GetDataType() == LogicDataType.TRAP || gameObject.GetData() == data ||
                    isDefense && ((LogicBuildingData) gameObject.GetData()).IsDefenseForBuildingLimits())
                {
                    count += 1;
                }
            }

            return count;
        }

        public static bool TriggersCooldown(LogicGameObject gameObject)
        {
            return LogicGamePlayUtil.TriggersCooldown(gameObject.GetData());
        }

        public static bool TriggersCooldown(LogicData data)
        {
            return LogicGameObjectFactory.GetGameObjectType(data.GetDataType()) == LogicGameObjectType.BUILDING && data != LogicDataTables.GetClashoweenBuildingData() &&
                   !((LogicBuildingData) data).IsHidden();
        }

        public static bool IsValidLayout(LogicLevel level, int villageType, int layoutId, bool checkObstacles)
        {
            LogicGameObjectManager gameObjectManager = level.GetGameObjectManagerAt(villageType);
            int maxStage = level.GetMaxUnlockedStage(villageType);

            for (int stage = 0; stage <= maxStage; stage++)
            {
                LogicBuilding townHall = gameObjectManager.GetTownHall(stage);

                if (townHall == null || !LogicGamePlayUtil.IsInGameArea(level, townHall, townHall.GetPositionLayout(layoutId, false)))
                {
                    return false;
                }
            }

            for (int stage = 0; stage <= maxStage; stage++)
            {
                if (!LogicGamePlayUtil.IsValidStageLayout(level, villageType, layoutId, stage, checkObstacles))
                {
                    return false;
                }
            }

            return true;
        }

        private static bool IsValidStageLayout(LogicLevel level, int villageType, int layoutId, int stage, bool checkObstacles)
        {
            LogicGameObjectType[] types =
            {
                LogicGameObjectType.BUILDING, LogicGameObjectType.TRAP, LogicGameObjectType.HERO_FLAG, LogicGameObjectType.DECO, LogicGameObjectType.OBSTACLE
            };

            LogicTileMap tileMap = new LogicTileMap(LogicLevel.TILEMAP_SIZE_X, LogicLevel.TILEMAP_SIZE_Y);
            LogicArrayList<LogicGameObject> layoutObjects = new LogicArrayList<LogicGameObject>();
            LogicBBStageLimitsHelper limits = villageType == 1
                ? new LogicBBStageLimitsHelper(LogicDataTables.GetBuilderBaseStageData(stage), level.GetHomeOwnerAvatar().GetVillage2TownHallLevel())
                : null;

            for (int i = 0; i < (checkObstacles ? types.Length : types.Length - 1); i++)
            {
                LogicArrayList<LogicGameObject> gameObjects = level.GetGameObjectManagerAt(villageType).GetGameObjects(types[i]);

                for (int j = 0; j < gameObjects.Size(); j++)
                {
                    LogicGameObject gameObject = gameObjects[j];

                    if (gameObject.GetLayoutComponent() == null)
                    {
                        if (gameObject.GetStage() == stage)
                        {
                            tileMap.AddGameObject(gameObject);
                        }

                        continue;
                    }

                    LogicVector2 position = gameObject.GetPositionLayout(layoutId, false);
                    bool canBeUnplaced = types[i] == LogicGameObjectType.DECO || types[i] == LogicGameObjectType.OBSTACLE;

                    if (gameObject.GetStageLayout(layoutId, false) != stage || canBeUnplaced && position.m_x == -1 && position.m_y == -1)
                    {
                        continue;
                    }

                    if (!LogicGamePlayUtil.IsInGameArea(level, gameObject, position) || !canBeUnplaced && limits != null && !limits.AddBuilding(gameObject.GetData()))
                    {
                        return false;
                    }

                    if (tileMap.GetTile(position.m_x + gameObject.GetWidthInTiles() - 1, position.m_y + gameObject.GetHeightInTiles() - 1) == null)
                    {
                        return false;
                    }

                    tileMap.AddGameObject(gameObject, position.m_x, position.m_y);
                    layoutObjects.Add(gameObject);
                }
            }

            for (int i = 0; i < layoutObjects.Size(); i++)
            {
                if (LogicGamePlayUtil.IsLayoutOverlapping(tileMap, layoutObjects[i], layoutId))
                {
                    return false;
                }
            }

            return true;
        }

        public static int IsValidLayoutWar(LogicLevel level, int villageType, int layoutId)
        {
            LogicGameObjectType[] types = { LogicGameObjectType.BUILDING, LogicGameObjectType.TRAP, LogicGameObjectType.HERO_FLAG };
            LogicGameObjectManager gameObjectManager = level.GetGameObjectManagerAt(villageType);
            LogicBuilding townHall = gameObjectManager.GetTownHall();

            if (townHall == null || !LogicGamePlayUtil.IsInGameArea(level, townHall, townHall.GetPositionLayout(layoutId, false)))
            {
                return 0;
            }

            LogicTileMap tileMap = new LogicTileMap(level.GetWidthInTiles(villageType), level.GetHeightInTiles(villageType));
            LogicArrayList<LogicGameObject> layoutObjects = new LogicArrayList<LogicGameObject>();
            int buildingCount = 0;

            for (int i = 0; i < types.Length; i++)
            {
                LogicArrayList<LogicGameObject> gameObjects = gameObjectManager.GetGameObjects(types[i]);

                for (int j = 0; j < gameObjects.Size(); j++)
                {
                    LogicGameObject gameObject = gameObjects[j];
                    LogicVector2 position = gameObject.GetPositionLayout(layoutId, false);

                    if (position.m_x == -1 && position.m_y == -1 || gameObject.GetStageLayout(layoutId, false) != 0)
                    {
                        continue;
                    }

                    if (!LogicGamePlayUtil.IsInGameArea(level, gameObject, position))
                    {
                        return 0;
                    }

                    tileMap.AddGameObject(gameObject, position.m_x, position.m_y);
                    layoutObjects.Add(gameObject);
                }

                if (types[i] == LogicGameObjectType.BUILDING)
                {
                    buildingCount = layoutObjects.Size();
                }
            }

            for (int i = 0; i < layoutObjects.Size(); i++)
            {
                if (LogicGamePlayUtil.IsLayoutOverlapping(tileMap, layoutObjects[i], layoutId))
                {
                    return 0;
                }
            }

            return buildingCount;
        }

        private static bool IsLayoutOverlapping(LogicTileMap tileMap, LogicGameObject gameObject, int layoutId)
        {
            LogicVector2 position = gameObject.GetPositionLayout(layoutId, false);

            for (int i = 0; i < gameObject.GetWidthInTiles(); i++)
            {
                for (int j = 0; j < gameObject.GetHeightInTiles(); j++)
                {
                    if (!tileMap.GetTile(position.m_x + i, position.m_y + j).IsBuildable(gameObject))
                    {
                        return true;
                    }
                }
            }

            return false;
        }

        public static bool IsInGameArea(LogicLevel level, LogicGameObject gameObject, LogicVector2 position)
        {
            LogicGameObjectType type = gameObject.GetGameObjectType();

            int villageType = gameObject.GetVillageType();
            int x = position.m_x;
            int y = position.m_y;
            long endX = (long) x + gameObject.GetWidthInTiles();
            long endY = (long) y + gameObject.GetHeightInTiles();

            if (type == LogicGameObjectType.DECO || type == LogicGameObjectType.OBSTACLE)
            {
                return x >= 0 && y >= 0 && endX <= level.GetWidthInTiles(villageType) && endY <= level.GetHeightInTiles(villageType);
            }

            if (level.BlocksCapitalDeployArea(x, y, gameObject.GetWidthInTiles(), gameObject.GetHeightInTiles()))
            {
                return false;
            }

            int minX = level.GetPlayAreaMinX(villageType);
            int minY = level.GetPlayAreaMinY(villageType);

            return x >= minX && y >= minY && endX <= level.GetPlayAreaWidth(villageType) + minX && endY <= level.GetPlayAreaHeight(villageType) + minY;
        }

        public static bool ObjectsOverlap(int x, int y, int width, int height, LogicGameObject gameObject, int objectX, int objectY)
        {
            int endX = LogicMath.Min(x + width - objectX, gameObject.GetWidthInTiles());
            int endY = LogicMath.Min(y + height - objectY, gameObject.GetHeightInTiles());
            int startX = LogicMath.Max(x - objectX, 0);
            int startY = LogicMath.Max(y - objectY, 0);

            if (gameObject.GetGameObjectType() != LogicGameObjectType.COMPOUND_BUILDING)
            {
                return startX < endX && startY < endY;
            }

            LogicCompoundBuildingData ruinData = (LogicCompoundBuildingData) gameObject.GetData();

            for (int i = startX; i < endX; i++)
            {
                for (int j = startY; j < endY; j++)
                {
                    if (ruinData.GetObject(i, j) != null)
                    {
                        return true;
                    }
                }
            }

            return false;
        }

        public static LogicBoosterData GetUpgradeBoosterData(LogicData data)
        {
            return LogicGamePlayUtil.GetBoosterFor(data, LogicDataTables.GetUpgradeBoosters());
        }

        public static LogicBoosterData GetUpgradeBoosterIfHasEnough(LogicData data, LogicClientAvatar avatar, int count)
        {
            LogicBoosterData boosterData = LogicGamePlayUtil.GetUpgradeBoosterData(data);
            return boosterData != null && avatar.HasEnoughBoosters(boosterData, count, false, null) ? boosterData : null;
        }

        public static LogicBoosterData GetSpeedupBoosterData(LogicData data)
        {
            return LogicGamePlayUtil.GetBoosterFor(data, LogicDataTables.GetSpeedUpBoosters());
        }

        public static LogicBoosterData GetSpeedupBoosterIfHasEnough(LogicData data, LogicClientAvatar avatar, int count)
        {
            LogicBoosterData boosterData = LogicGamePlayUtil.GetSpeedupBoosterData(data);

            if (boosterData != null && avatar.HasEnoughBoosters(boosterData, count, false, null))
            {
                return boosterData;
            }

            LogicArrayList<LogicBoosterData> boosters = LogicDataTables.GetSpeedUpBoosters();

            for (int i = 0; i < boosters.Size(); i++)
            {
                LogicBoosterData booster = boosters[i];

                if (booster.IsEnabled() && booster.IsTroop() && booster.IsBuilding() && booster.IsSpell() && booster.IsHero())
                {
                    return avatar.HasEnoughBoosters(booster, count, false, null) ? booster : null;
                }
            }

            return null;
        }

        private static LogicBoosterData GetBoosterFor(LogicData data, LogicArrayList<LogicBoosterData> boosters)
        {
            for (int i = 0; i < boosters.Size(); i++)
            {
                LogicBoosterData booster = boosters[i];
                bool matches;

                switch (data.GetDataType())
                {
                    case LogicDataType.CHARACTER:
                    case LogicDataType.GUARDIAN:
                        matches = booster.IsTroop();
                        break;
                    case LogicDataType.SPELL:
                        matches = booster.IsSpell();
                        break;
                    case LogicDataType.HERO:
                    case LogicDataType.PET:
                        matches = booster.IsHero();
                        break;
                    case LogicDataType.BUILDING:
                    case LogicDataType.TRAP:
                    case LogicDataType.VILLAGE_OBJECT:
                    case LogicDataType.WEAPON:
                    case LogicDataType.MINI_LEVEL:
                        matches = booster.IsBuilding();
                        break;
                    default:
                        matches = false;
                        break;
                }

                if (booster.IsEnabled() && matches)
                {
                    return booster;
                }
            }

            return null;
        }

        public static int GetBoosterCostForTraining(LogicLevel level)
        {
            LogicGlobals globals = LogicDataTables.GetGlobals();
            LogicComponentManager componentManager = level.GetComponentManager();
            int diamonds = 0;

            if (componentManager.GetTotalMaxHousing(LogicCombatItemData.COMBAT_ITEM_TYPE_CHARACTER) > 0)
            {
                diamonds += globals.GetNewTrainingBoostBarracksCost();
            }

            if (componentManager.GetTotalMaxHousing(LogicCombatItemData.COMBAT_ITEM_TYPE_SPELL) > 0)
            {
                diamonds += globals.GetNewTrainingBoostLaboratoryCost();
            }

            return LogicMath.Max(diamonds / globals.GetBoosterDiamondDivider(), 1);
        }

        public static int TimeToExp(int time)
        {
            return LogicMath.Sqrt(time);
        }

        public static int CalcTroopTrainingTimeWithDiscounts(int time, LogicLevel level, LogicGameObjectData data, int upgLevel)
        {
            return LogicGamePlayUtil.ApplyDiscounts(time, LogicGamePlayUtil.GetGameObjectDiscountConf(level, data, upgLevel)?.GetDiscountPercentageTime() ?? 0,
                                                    LogicGamePlayUtil.PASS_PERK_TROOP_TRAINING_BOOST, LogicGamePlayUtil.PROGRESS_TRACK_EVENT_TROOP_TRAINING_BOOST, level, true);
        }

        public static int CalcResearchTimeWithDiscounts(int time, LogicLevel level, LogicGameObjectData data, int upgLevel)
        {
            int discount = LogicGamePlayUtil.CompoundDiscount(level?.GetCalendar().GetLabResearchTimeDiscount() ?? 0,
                                                              LogicGamePlayUtil.GetGameObjectDiscountConf(level, data, upgLevel + 1)?.GetDiscountPercentageTime() ?? 0);

            return LogicGamePlayUtil.ApplyDiscounts(time, discount, LogicGamePlayUtil.PASS_PERK_RESEARCH_BOOST, LogicGamePlayUtil.PROGRESS_TRACK_EVENT_RESEARCH_BOOST, level, true);
        }

        public static int CalcResearchCostWithDiscounts(int cost, LogicLevel level, LogicGameObjectData data, int upgLevel)
        {
            if (LogicGamePlayUtil.IsUpgradePaidWithPremiumCurrency(data, upgLevel))
            {
                return cost;
            }

            return LogicGamePlayUtil.ApplyDiscounts(cost, LogicGamePlayUtil.GetGameObjectDiscountConf(level, data, upgLevel + 1)?.GetDiscountPercentageCost() ?? 0,
                                                    LogicGamePlayUtil.PASS_PERK_RESEARCH_BOOST, LogicGamePlayUtil.PROGRESS_TRACK_EVENT_RESEARCH_BOOST, level, false);
        }

        public static int CalcBuildingTimeWithDiscounts(int time, LogicLevel level, LogicGameObjectData data, int upgLevel)
        {
            int discount = LogicGamePlayUtil.CompoundDiscount(level?.GetCalendar().GetBuilderUpgradeTimeDiscount() ?? 0,
                                                              LogicGamePlayUtil.GetGameObjectDiscountConf(level, data, upgLevel)?.GetDiscountPercentageTime() ?? 0);

            return LogicGamePlayUtil.ApplyDiscounts(time, discount, LogicGamePlayUtil.PASS_PERK_BUILDING_BOOST, LogicGamePlayUtil.PROGRESS_TRACK_EVENT_BUILDING_BOOST, level, true);
        }

        public static int CalcBuildingCostWithDiscounts(int cost, LogicLevel level, LogicGameObjectData data, int upgLevel)
        {
            if (LogicGamePlayUtil.IsUpgradePaidWithPremiumCurrency(data, upgLevel))
            {
                return cost;
            }

            return LogicGamePlayUtil.ApplyDiscounts(cost, LogicGamePlayUtil.GetGameObjectDiscountConf(level, data, upgLevel)?.GetDiscountPercentageCost() ?? 0,
                                                    LogicGamePlayUtil.PASS_PERK_BUILDING_BOOST, LogicGamePlayUtil.PROGRESS_TRACK_EVENT_BUILDING_BOOST, level, false);
        }

        public static int CalcForgeTimeWithDiscounts(int time, LogicLevel level, int tier)
        {
            int discount = LogicGamePlayUtil.CompoundDiscount(level?.GetCalendar().GetBuilderUpgradeTimeDiscount() ?? 0,
                                                              level?.GetCalendar().GetForgeDiscountConf(tier)?.GetDiscountPercentageTime() ?? 0);

            return LogicGamePlayUtil.ApplyDiscounts(time, discount, LogicGamePlayUtil.PASS_PERK_BUILDING_BOOST, LogicGamePlayUtil.PROGRESS_TRACK_EVENT_BUILDING_BOOST, level, true);
        }

        public static int CalcForgeCostWithDiscounts(int cost, LogicLevel level, int tier)
        {
            return LogicGamePlayUtil.ApplyDiscounts(cost, level?.GetCalendar().GetForgeDiscountConf(tier)?.GetDiscountPercentageCost() ?? 0,
                                                    LogicGamePlayUtil.PASS_PERK_BUILDING_BOOST, LogicGamePlayUtil.PROGRESS_TRACK_EVENT_BUILDING_BOOST, level, false);
        }

        private static LogicDiscountConf GetGameObjectDiscountConf(LogicLevel level, LogicGameObjectData data, int upgLevel)
        {
            return data != null ? level?.GetCalendar().GetGameObjectDiscountConf(data, upgLevel) : null;
        }

        private static bool IsUpgradePaidWithPremiumCurrency(LogicGameObjectData data, int upgLevel)
        {
            return data != null && LogicCalendarEventGameObjectDiscount.GetUpgradeResource(data, upgLevel, false)?.IsPremiumCurrency() == true;
        }

        // The next discount is taken off what the first one leaves, rounded to a whole percent.
        internal static int CompoundDiscount(int discount, int nextDiscount)
        {
            int percentage = (nextDiscount - 100) * (100 - discount) + 10000;

            return (percentage + (percentage < 0 ? -50 : 50)) / 100;
        }

        private static int ApplyDiscounts(int value, int discount, int passPerkVariable, int progressTrackEventVariable, LogicLevel level, bool isTime)
        {
            LogicAvatar homeOwnerAvatar = level?.GetHomeOwnerAvatar();

            if (homeOwnerAvatar == null)
            {
                return value;
            }

            discount = LogicGamePlayUtil.CompoundDiscount(discount, homeOwnerAvatar.GetVariableById(passPerkVariable));
            discount = LogicGamePlayUtil.CompoundDiscount(discount, homeOwnerAvatar.GetVariableById(progressTrackEventVariable));

            if (discount < 1)
            {
                return value;
            }

            value -= (int) ((long) LogicMath.Min(discount, 100) * value / 100);

            if (isTime && value > 1200)
            {
                return value > 86400 ? value / 3600 * 3600 : value / 600 * 600;
            }

            return value;
        }

        public static int CalcPerkReduction(int cost, int perkVariable, LogicLevel level)
        {
            int percentage = LogicMath.Clamp(level.GetHomeOwnerAvatar().GetVariableById(perkVariable), 0, 100);

            return cost - percentage * cost / 100;
        }

        public static int GetSpeedUpCost(int time, int speedUpType, int villageType, LogicLevel level = null)
        {
            int multiplier = 100;

            switch (speedUpType)
            {
                case 1:
                    multiplier = LogicDataTables.GetGlobals().GetSpellTrainingCostMultiplier();
                    break;
                case 2:
                    multiplier = LogicDataTables.GetGlobals().GetHeroHealthSpeedUpCostMultipler();
                    break;
                case 3:
                    multiplier = LogicDataTables.GetGlobals().GetTroopRequestSpeedUpCostMultiplier();
                    break;
                case 4:
                    multiplier = LogicDataTables.GetGlobals().GetTroopTrainingCostMultiplier();
                    break;
                case 5:
                    multiplier = LogicDataTables.GetGlobals().GetSpeedUpBoostCooldownCostMultiplier();
                    break;
                case 6:
                    multiplier = LogicDataTables.GetGlobals().GetClockTowerSpeedUpMultiplier();
                    break;
                case 7:
                    multiplier = LogicDataTables.GetGlobals().GetCardCollectionRequestSpeedUpCostMultiplier();
                    break;
            }

            return LogicDataTables.GetGlobals().GetSpeedUpCost(time, multiplier, villageType, level);
        }

        public static int GetResourceDiamondCost(int count, LogicResourceData data, LogicLevel level = null)
        {
            return LogicDataTables.GetGlobals().GetResourceDiamondCost(count, data, level);
        }

        public static int GetBuilderBaseTrophyGain(int builderHallLevel, int stars, int destructionPercentage)
        {
            return LogicDataTables.GetBuilderBaseTrophiesByBHLevel(builderHallLevel).GetTrophyDelta(stars, destructionPercentage);
        }

        public static int GetBuilderBaseAttackRewardGold(int trophies, int stars)
        {
            return LogicGamePlayUtil.GetLeagueVillage2(trophies).GetAttackGoldReward(stars);
        }

        public static LogicLeagueVillage2Data GetLeagueVillage2(int score)
        {
            LogicDataTable table = LogicDataTables.GetTable(LogicDataType.LEAGUE_VILLAGE2);

            for (int i = 0; i < table.GetItemCount(); i++)
            {
                LogicLeagueVillage2Data data = (LogicLeagueVillage2Data) table.GetItemAt(i);

                if (data.GetTrophyLimitHigh() > score && data.GetTrophyLimitLow() <= score)
                {
                    return data;
                }
            }

            return (LogicLeagueVillage2Data) table.GetItemAt(0);
        }

        public static int CalculateCombatScore(LogicClientAvatar attacker, LogicClientAvatar defender, int stars, bool preview, int destructionPercentage,
                                               int matchType, int battleTime, bool townHallDestroyed, int state, bool suppressTrophies)
        {
            int attackScore = attacker.GetScore();
            int defenseScore = defender.GetScore();
            (int attackGain, int defenseGain) = CalculateTrophyChanges(attacker, attackScore, defenseScore, stars, destructionPercentage, matchType);
            if (suppressTrophies)
                attackGain = defenseGain = 0;
            if (preview)
                return attackGain;

            attacker.SetScore(attackScore + attackGain);
            defender.SetScore(defenseScore + defenseGain);
            bool won = stars > 0;
            if (matchType == 10 || matchType == 15)
            {
                if (won)
                {
                    attacker.SetAttackWinCount(attacker.GetAttackWinCount() + 1);
                    defender.SetDefenseLoseCount(defender.GetDefenseLoseCount() + 1);
                }
                else
                {
                    attacker.SetAttackLoseCount(attacker.GetAttackLoseCount() + 1);
                    defender.SetDefenseWinCount(defender.GetDefenseWinCount() + 1);
                }
            }

            LogicGlobals globals = LogicDataTables.GetGlobals();
            if (won && matchType != 8 && matchType != 9 && globals.EnableLeagues() && (matchType != 4 || globals.RevengeGiveLeagueBonus()))
                GiveLeagueTierBonus(attacker, globals.GetLeagueBonusPercentage(destructionPercentage));

            attacker.GetChangeListener().ScoreChanged(attacker.GetAllianceId(), attackGain, won ? 1 : -1, true, attacker.GetLeagueTier(),
                                                      battleTime, destructionPercentage, townHallDestroyed, state);
            defender.GetChangeListener().ScoreChanged(defender.GetAllianceId(), defenseGain, won ? -1 : 1, false, defender.GetLeagueTier(),
                                                      battleTime, destructionPercentage, townHallDestroyed, state);
            return attackGain;
        }

        private static void GiveLeagueTierBonus(LogicClientAvatar avatar, int percentage)
        {
            LogicDataTable table = LogicDataTables.GetTable(LogicDataType.LEAGUE_TIER);
            int tier = avatar.GetLeagueTier();
            int gold = 0;
            int elixir = 0;
            int darkElixir = 0;
            if (tier >= 0 && tier < table.GetItemCount())
            {
                LogicLeagueTierData data = (LogicLeagueTierData) table.GetItemAt(tier);
                for (int i = 1; i < data.GetArraySize("TH"); i++)
                {
                    if (data.GetIntegerValue("TH", i) - 1 == avatar.GetTownHallLevel())
                    {
                        gold = data.GetIntegerValue("GoldReward", i);
                        elixir = data.GetIntegerValue("ElixirReward", i);
                        darkElixir = data.GetIntegerValue("DarkElixirReward", i);
                    }
                }
            }

            int streak = avatar.GetVariableById(LogicStreakEventManager.LEAGUE_BONUS_VARIABLE);
            IncreaseStreakBankAmounts(avatar, gold * streak / 100, elixir * streak / 100, darkElixir * streak / 100);
            GiveResource(LogicDataTables.GetGoldData(), gold);
            GiveResource(LogicDataTables.GetElixirData(), elixir);
            if (avatar.IsDarkElixirUnlocked())
                GiveResource(LogicDataTables.GetDarkElixirData(), darkElixir);

            void GiveResource(LogicResourceData data, int reward)
            {
                int amount = reward * percentage / 100 + reward * streak / 100;
                avatar.CommodityCountChangeHelper(0, data, amount);
                LogicClanProgressEventUtil.ResourcesCollected(avatar.GetLevel(), avatar, data, amount, 3, null);
            }
        }

        public static void CalculateCombatScore(LogicClientAvatar attacker, LogicClientAvatar defender, int stars, bool ignoreLeague, bool revenge, int destructionPercentage,
                                                int starBonusMultiplier, bool duelMatch, bool legendLeague)
        {
            if (LogicDataTables.GetTable(LogicDataType.LEAGUE_TIER)?.GetItemCount() > 0)
            {
                LogicLevel level = attacker.GetLevel();
                LogicBattleLog log = level.GetBattleLog();
                int matchType = legendLeague ? 10 : revenge ? 4 : duelMatch ? 8 : level.GetMatchType();
                CalculateCombatScore(attacker, defender, stars, ignoreLeague, destructionPercentage, matchType, log.GetBattleTime(),
                                     log.GetTownHallDestroyed(), level.GetState(), matchType == 1 || matchType == 4);
                return;
            }

            LogicGlobals globals = LogicDataTables.GetGlobals();

            int attackerScore = attacker.GetScore();
            int defenderScore = defender.GetScore();

            LogicLeagueData attackerLeagueData = attacker.GetLeagueTypeData();
            LogicLeagueData defenderLeagueData = defender.GetLeagueTypeData();

            (int attackerGainCount, int defenderGainCount) = CalculateTrophyChanges(attacker, attackerScore, defenderScore, stars, destructionPercentage, legendLeague ? 10 : 0);
            int newAttackerScore = LogicMath.Max(attackerScore + attackerGainCount, 0);
            int newDefenderScore = LogicMath.Max(defenderScore + defenderGainCount, 0);

            if (!ignoreLeague)
            {
                attacker.SetScore(newAttackerScore);
                defender.SetScore(newDefenderScore);

                if (globals.EnableLeagues())
                {
                    if (!duelMatch)
                    {
                        if (attacker.GetLeagueType() != 0)
                        {
                            if (stars <= 0)
                            {
                                attacker.SetAttackLoseCount(attacker.GetAttackLoseCount() + 1);
                            }
                            else
                            {
                                attacker.SetAttackWinCount(attacker.GetAttackWinCount() + 1);
                            }
                        }

                        if (defender.GetLeagueType() != 0)
                        {
                            if (stars > 0)
                            {
                                defender.SetDefenseLoseCount(defender.GetDefenseLoseCount() + 1);
                            }
                            else
                            {
                                defender.SetDefenseWinCount(defender.GetDefenseWinCount() + 1);
                            }
                        }

                        if (stars > 0)
                        {
                            if (!revenge || globals.RevengeGiveLeagueBonus())
                            {
                                LogicGamePlayUtil.GiveLeagueBonus(attacker, attackerLeagueData, globals.GetLeagueBonusPercentage(destructionPercentage));
                            }
                        }

                        LogicGamePlayUtil.UpdateLeagueRank(attacker, newAttackerScore, false);
                        LogicGamePlayUtil.UpdateLeagueRank(defender, newDefenderScore, true);
                    }
                }
            }

            attacker.GetChangeListener().ScoreChanged(attacker.GetCurrentHomeId(), newAttackerScore - attackerScore, stars > 0 ? 1 : -1, true, attacker.GetLeagueTypeData(), attackerLeagueData,
                                                      destructionPercentage);
            defender.GetChangeListener().ScoreChanged(defender.GetCurrentHomeId(), newDefenderScore - defenderScore, stars > 0 ? -1 : 1, false, defender.GetLeagueTypeData(), defenderLeagueData,
                                                      destructionPercentage);

            if (stars > 0 && !ignoreLeague && !duelMatch && (!revenge || LogicDataTables.GetGlobals().RevengeGiveStarBonus()) &&
                attacker.GetLeagueTypeData().IsUseStarBonus() && attacker.GetHasUnlockedStarBonus() && !attacker.IsStarBonusCooldownActive())
            {
                int totalStars = stars + attacker.GetStarBonusStarCount();

                if (totalStars >= LogicDataTables.GetGlobals().GetStarBonusStarCount())
                {
                    LogicArrayList<LogicDataSlot> resources = new LogicArrayList<LogicDataSlot>();

                    attacker.GetLeagueTypeData().GetStarBonusRewardResources(resources, starBonusMultiplier);
                    attacker.DeliverStarBonus(resources);

                    if (LogicDataTables.GetGlobals().AllowStarsOverflowInStarBonus() && !attacker.IsStarBonusCooldownActive())
                    {
                        totalStars %= LogicDataTables.GetGlobals().GetStarBonusStarCount();
                    }
                    else
                    {
                        totalStars = 0;
                    }
                }

                attacker.SetStarBonusStarCount(totalStars);
            }
        }

        private static (int, int) CalculateTrophyChanges(LogicClientAvatar attacker, int attackerScore, int defenderScore, int stars, int destructionPercentage, int matchType)
        {
            LogicGlobals globals = LogicDataTables.GetGlobals();
            int attackerGainCount;
            int defenderGainCount;

            if (matchType == 10 || matchType == 15)
            {
                attackerGainCount = attacker.GetLevel().GetGameMode().GetConfiguration().GetLegendLeagueTrophyChange(stars, destructionPercentage);
                defenderGainCount = stars > 0 ? -attackerGainCount : 0;
                if (matchType == 15)
                    defenderGainCount += attacker.GetLevel().GetGameMode().GetConfiguration().GetLegendLeagueTrophyChange(3, 100);
                if (attackerGainCount < 0 && attackerScore < 1000)
                    attackerGainCount = attackerGainCount * attackerScore / 1000;
            }
            else
            {
                int scoreStars = stars > 0 ? stars : globals.GetScoreMultiplierOnAttackLose();

                attackerGainCount = LogicGamePlayUtil.CalculateScoreGain(stars > 0, attackerScore, defenderScore, globals.GetAttackerScaledKFactor(scoreStars));
                defenderGainCount = LogicGamePlayUtil.CalculateScoreGain(stars <= 0, defenderScore, attackerScore, globals.GetDefenderScaledKFactor(scoreStars));

                if (LogicELOMath.CalculateNewRating(true, attackerScore, defenderScore, globals.GetUnscaledKFactor()) > attackerScore)
                {
                    if (stars > 0)
                    {
                        attackerGainCount = LogicMath.Max(attackerGainCount, 1);
                        defenderGainCount = LogicMath.Min(defenderGainCount, -1);
                    }
                    else
                    {
                        attackerGainCount = LogicMath.Min(attackerGainCount, -1);
                    }
                }

                if (globals.LimitTrophiesOutsideLegends())
                {
                    LogicDataTable leagueTable = LogicDataTables.GetTable(LogicDataType.LEAGUE);
                    int maxScore = ((LogicLeagueData) leagueTable.GetItemAt(leagueTable.GetItemCount() - 1)).GetPlacementLimitLow() +
                                   attacker.GetLevel().GetGameMode().GetConfiguration().GetLegendLeagueTrophyChange(3, 100);

                    attackerGainCount = LogicGamePlayUtil.LimitScoreGain(attackerGainCount, attackerScore, maxScore);
                    defenderGainCount = LogicGamePlayUtil.LimitScoreGain(defenderGainCount, defenderScore, maxScore);
                }
            }

            return (attackerGainCount, defenderGainCount);
        }

        private static int CalculateScoreGain(bool gain, int score, int enemyScore, int kFactor)
        {
            LogicGlobals globals = LogicDataTables.GetGlobals();

            int newScore = globals.EloOffsetDampeningEnabled()
                ? LogicELOMath.CalculateNewRating(gain, score, enemyScore, kFactor, globals.GetEloDampeningFactor(), globals.GetEloDampeningLimit(), globals.GetEloDampeningScoreLimit())
                : LogicELOMath.CalculateNewRating(gain, score, enemyScore, kFactor);
            int gainCount = newScore - score;

            return gainCount < 0 && score < 1000 ? gainCount * score / 1000 : gainCount;
        }

        private static int LimitScoreGain(int gainCount, int score, int maxScore)
        {
            return gainCount >= 1 ? LogicMath.Max(LogicMath.Min(gainCount, maxScore - score), 1) : gainCount;
        }

        private static void GiveLeagueBonus(LogicClientAvatar avatar, LogicLeagueData leagueData, int percentage)
        {
            int streakPercentage = avatar.GetVariableById(LogicStreakEventManager.LEAGUE_BONUS_VARIABLE);

            int streakGold = leagueData.GetGoldReward() * streakPercentage / 100;
            int streakElixir = leagueData.GetElixirReward() * streakPercentage / 100;
            int streakDarkElixir = leagueData.GetDarkElixirReward() * streakPercentage / 100;

            LogicGamePlayUtil.IncreaseStreakBankAmounts(avatar, streakGold, streakElixir, streakDarkElixir);

            avatar.CommodityCountChangeHelper(0, LogicDataTables.GetGoldData(), leagueData.GetGoldReward() * percentage / 100 + streakGold);
            avatar.CommodityCountChangeHelper(0, LogicDataTables.GetElixirData(), leagueData.GetElixirReward() * percentage / 100 + streakElixir);

            if (avatar.IsDarkElixirUnlocked())
            {
                avatar.CommodityCountChangeHelper(0, LogicDataTables.GetDarkElixirData(), leagueData.GetDarkElixirReward() * percentage / 100 + streakDarkElixir);
            }
        }

        public static void IncreaseStreakBankAmounts(LogicClientAvatar avatar, int gold, int elixir, int darkElixir)
        {
            LogicGamePlayUtil.IncreaseStreakBankAmount(avatar, LogicDataTables.GetGoldData(), LogicStreakEventManager.GOLD_BANK_VARIABLE, gold);
            LogicGamePlayUtil.IncreaseStreakBankAmount(avatar, LogicDataTables.GetElixirData(), LogicStreakEventManager.ELIXIR_BANK_VARIABLE, elixir);

            if (avatar.IsDarkElixirUnlocked())
            {
                LogicGamePlayUtil.IncreaseStreakBankAmount(avatar, LogicDataTables.GetDarkElixirData(), LogicStreakEventManager.DARK_ELIXIR_BANK_VARIABLE, darkElixir);
            }
        }

        private static void IncreaseStreakBankAmount(LogicClientAvatar avatar, LogicResourceData data, int bankVariable, int count)
        {
            if (avatar.GetUnusedResourceCap(data) >= 1)
            {
                avatar.SetVariableById(bankVariable, avatar.GetVariableById(bankVariable) + avatar.GetVariableById(LogicStreakEventManager.BANK_MULTIPLIER_VARIABLE) * count / 100);
            }
        }

        public static void UpdateLeagueRank(LogicClientAvatar clientAvatar, int score, bool defender)
        {
            // Trophies do not move anyone between the ranked tiers.
            if (LogicDataTables.GetTable(LogicDataType.LEAGUE_TIER)?.GetItemCount() > 0)
            {
                return;
            }

            if (LogicDataTables.GetGlobals().EnableLeagues())
            {
                LogicDataTable leagueTable = LogicDataTables.GetTable(LogicDataType.LEAGUE);
                LogicLeagueData data = clientAvatar.GetLeagueTypeData();

                int leagueType = clientAvatar.GetLeagueType();

                if (leagueType != 0)
                {
                    int leagueItemCount = leagueTable.GetItemCount();

                    if (data.GetPromoteLimit() <= score)
                    {
                        if (data.IsPromoteEnabled())
                        {
                            while (leagueType + 1 < leagueItemCount)
                            {
                                LogicLeagueData leagueData = (LogicLeagueData) leagueTable.GetItemAt(++leagueType);

                                if (leagueData.GetPromoteLimit() > score || !leagueData.IsPromoteEnabled())
                                {
                                    break;
                                }
                            }

                            if (leagueType != clientAvatar.GetLeagueType())
                            {
                                clientAvatar.SetLeagueType(leagueType);
                            }
                        }
                    }
                    else if (data.GetDemoteLimit() >= score)
                    {
                        if (data.IsDemoteEnabled())
                        {
                            while (leagueType > 0)
                            {
                                LogicLeagueData leagueData = (LogicLeagueData) leagueTable.GetItemAt(--leagueType);

                                if (leagueData.GetDemoteLimit() < score || !leagueData.IsDemoteEnabled())
                                {
                                    break;
                                }
                            }

                            if (leagueType != clientAvatar.GetLeagueType())
                            {
                                clientAvatar.SetLeagueType(leagueType);
                            }
                        }
                    }
                }
                else if (!defender)
                {
                    for (int i = 0; i < leagueTable.GetItemCount(); i++)
                    {
                        LogicLeagueData leagueData = (LogicLeagueData) leagueTable.GetItemAt(i);

                        if (leagueData.GetPlacementLimitLow() <= score && leagueData.GetPlacementLimitHigh() >= score)
                        {
                            if (i != 0)
                            {
                                clientAvatar.SetLeagueType(i);
                            }

                            break;
                        }
                    }
                }
            }
        }

        public static int DPSToSingleHit(int dps, int ms)
        {
            return dps * ms / 10;
        }

        public static int SingleHitToDPS(int damage, int ms)
        {
            if (ms != 0)
            {
                return 1000 * damage / (100 * ms);
            }

            return 0;
        }

        public static int GetDPSFromBurstAttack(int damage, int burstCount, int burstDelay, int attackSpeed)
        {
            int time = LogicGamePlayUtil.GetBurstTime(burstCount, burstDelay, attackSpeed);

            if (time != 0)
            {
                return 1000 * damage * burstCount / (100 * time);
            }

            return 0;
        }

        public static int DPSToBurstHit(int dps, int burstCount, int burstDelay, int attackSpeed)
        {
            return 100 * dps * LogicGamePlayUtil.GetBurstTime(burstCount, burstDelay, attackSpeed) / (1000 * burstCount);
        }

        // Rounded to ticks of 64 ms: the attack up, the burst down.
        private static int GetBurstTime(int burstCount, int burstDelay, int attackSpeed)
        {
            int remainder = attackSpeed % 64;

            if (remainder > 0)
            {
                attackSpeed += 64 - remainder;
            }

            int burstTime = burstDelay * (burstCount - 1);

            return attackSpeed + burstTime - burstTime % 64;
        }

        public static int GetMinDistanceSq(LogicGameObject gameObject1, LogicGameObject gameObject2)
        {
            int x1 = gameObject1.GetMidX();
            int y1 = gameObject1.GetMidY();
            int x2 = gameObject2.GetMidX();
            int y2 = gameObject2.GetMidY();

            if (gameObject1.GetGameObjectType() != LogicGameObjectType.CHARACTER)
            {
                int edge = gameObject1.PassableSubtilesAtEdge() << 8;
                int minX = gameObject1.GetX() + edge;
                int minY = gameObject1.GetY() + edge;

                x1 = x2 <= minX ? minX : LogicMath.Min(x2, gameObject1.GetX() - edge - 1 + (gameObject1.GetWidthInTiles() << 9));
                y1 = y2 <= minY ? minY : LogicMath.Min(y2, gameObject1.GetY() - edge - 1 + (gameObject1.GetHeightInTiles() << 9));
            }

            if (gameObject2.GetGameObjectType() != LogicGameObjectType.CHARACTER)
            {
                int edge = gameObject2.PassableSubtilesAtEdge() << 8;
                int minX = gameObject2.GetX() + edge;
                int minY = gameObject2.GetY() + edge;

                x2 = x1 <= minX ? minX : LogicMath.Min(x1, gameObject2.GetX() - edge - 1 + (gameObject2.GetWidthInTiles() << 9));
                y2 = y1 <= minY ? minY : LogicMath.Min(y1, gameObject2.GetY() - edge - 1 + (gameObject2.GetHeightInTiles() << 9));
            }

            int distanceX = LogicMath.Clamp(x2 - x1, -0x7FFF, 0x7FFF);
            int distanceY = LogicMath.Clamp(y2 - y1, -0x7FFF, 0x7FFF);

            return distanceX * distanceX + distanceY * distanceY;
        }

        public static bool GetNearestValidAttackPos(LogicLevel level, int x, int y, out int outputX, out int outputY)
        {
            if ((uint) x > 0xFFFFF600)
            {
                x = 0;
            }

            if ((uint) y > 0xFFFFF600)
            {
                y = 0;
            }

            int width = level.GetWidth();
            int height = level.GetHeight();

            if (level.IsNpcVillage())
            {
                if (x <= 0)
                {
                    x = 512;
                }

                if (y <= 0)
                {
                    y = 512;
                }

                if (x - 2048 > width || y - 2048 > height)
                {
                    outputX = 0;
                    outputY = 0;

                    return false;
                }

                width -= 512;
                height -= 512;
            }

            int startX = x;
            int startY = y;

            if (x < width + 2560)
            {
                startX = x <= width ? x : width;
            }

            if (y < height + 2560)
            {
                startY = y <= height ? y : height;
            }

            int tileX = startX / 512 - 1;
            int tileY = startY / 512 - 1;

            for (int i = 0; i < 9; i++)
            {
                int randomPos = (i + 4) % 9;
                int randomX = tileX + randomPos % 3;
                int randomY = tileY + randomPos / 3;

                LogicTile tile = level.GetTileMap().GetTile(randomX, randomY);

                if (tile != null && level.GetTileMap().IsValidAttackPos(randomX, randomY))
                {
                    if (tile.GetPassableFlag() != 0)
                    {
                        if (i == 0)
                        {
                            outputX = startX;
                            outputY = startY;

                            return true;
                        }

                        outputX = randomX << 9;
                        outputY = randomY << 9;

                        return true;
                    }

                    for (int j = 0; j < 4; j++)
                    {
                        if (tile.IsPassablePathFinder(j & 1, j >> 1))
                        {
                            outputX = (randomX << 9) | ((j & 1) << 8);
                            outputY = (randomY << 9) + ((j >> 1) << 8);

                            return true;
                        }
                    }
                }
            }

            outputX = 0;
            outputY = 0;

            return false;
        }

        public static bool FindGoodDuplicatePosAround(LogicLevel level, int x, int y, out int outputX, out int outputY, int radiusInTiles)
        {
            int width = level.GetWidth();
            int height = level.GetHeight();
            int radius = radiusInTiles << 9;

            if (-512 * radiusInTiles < x)
            {
                x = x >= 0 ? x : 0;
            }

            if (-512 * radiusInTiles < y)
            {
                y = y >= 0 ? y : 0;
            }

            if (level.IsNpcVillage())
            {
                if (x <= 0)
                {
                    x = 512;
                }

                if (y <= 0)
                {
                    y = 512;
                }

                width -= 512;
                height -= 512;

                if (x - radius > width || y - radius > height)
                {
                    outputX = 0;
                    outputY = 0;

                    return false;
                }
            }

            int startX = x;
            int startY = y;

            if (x < width + radius)
            {
                startX = x <= width ? x : width;
            }

            if (y < height + radius)
            {
                startY = y <= height ? y : height;
            }

            int tileX = startX / 512 - 1;
            int tileY = startY / 512 - 1;

            for (int i = 0; i < 9; i++)
            {
                int randomPos = (i + 4) % 9;
                int randomX = tileX + randomPos % 3;
                int randomY = tileY + randomPos / 3;

                LogicTile tile = level.GetTileMap().GetTile(randomX, randomY);

                if (tile != null)
                {
                    if (tile.GetPassableFlag() != 0)
                    {
                        if (i == 0)
                        {
                            outputX = startX;
                            outputY = startY;

                            return true;
                        }

                        outputX = randomX << 9;
                        outputY = randomY << 9;

                        return true;
                    }

                    for (int j = 0; j < 4; j++)
                    {
                        if (tile.IsPassablePathFinder(j & 1, j >> 1))
                        {
                            outputX = (randomX << 9) | ((j & 1) << 8);
                            outputY = (randomY << 9) + ((j >> 1) << 8);

                            return true;
                        }
                    }
                }
            }

            outputX = 0;
            outputY = 0;

            return false;
        }

        internal static int GetHousingSpace(LogicCombatItemData data, int level)
        {
            return data.GetClampedIntegerValue("HousingSpace", LogicMath.Max(0, level));
        }

        private static int GetCapitalArmyCapacity(LogicAvatar avatar, LogicArrayList<LogicDataSlot> slots, bool troopsOnly)
        {
            int capacity = 0;
            for (int i = 0; slots != null && i < slots.Size(); i++)
            {
                LogicCombatItemData data = (LogicCombatItemData) slots[i].GetData();
                if (!troopsOnly || data.GetProductionQueueType() == LogicCombatItemData.COMBAT_ITEM_TYPE_CHARACTER)
                    capacity += slots[i].GetCount() * GetHousingSpace(data, avatar.GetUnitUpgradeLevel(data));
            }

            return capacity;
        }

        public static int GetCapitalAttackBonus(LogicLevel level)
        {
            LogicGlobals globals = LogicDataTables.GetGlobals();
            LogicBattleLog battleLog = level.GetBattleLog();
            LogicAvatar visitorAvatar = level.GetVisitorAvatar();

            if (globals.GetCapitalAttackBonusMultiplier() < 1 || level.GetMatchType() != 13 || battleLog.GetStars() != 3 || visitorAvatar == null || !visitorAvatar.IsClientAvatar())
            {
                return 0;
            }

            LogicArrayList<LogicGameObject> characters = level.GetGameObjectManagerAt(level.GetVillageType()).GetGameObjects(LogicGameObjectType.CHARACTER);
            int defenseBonus = 0;

            for (int i = 0; i < characters.Size(); i++)
            {
                LogicCharacter character = (LogicCharacter) characters[i];
                LogicHitpointComponent hitpointComponent = character.GetHitpointComponent();

                if (character.IsAlive() && hitpointComponent.GetTeam() == 0)
                {
                    LogicCharacterData data = character.GetCharacterData();
                    int upgLevel = character.GetUpgradeLevel();
                    int bonus = data.GetDefenseBonus(upgLevel);

                    if (globals.GetCapitalAttackBonusScaleByRemainingHitpoints())
                    {
                        bonus = (int) ((long) hitpointComponent.GetHitpoints() * bonus / hitpointComponent.GetMaxHitpoints());
                    }

                    LogicCharacterData secondaryTroop = data.GetSecondaryTroop();

                    if (secondaryTroop != null)
                    {
                        bonus += data.GetSecondaryTroopCount(upgLevel) * secondaryTroop.GetDefenseBonus(LogicMath.Min(upgLevel, secondaryTroop.GetUpgradeLevelCount() - 1));
                    }

                    defenseBonus += bonus;
                }
            }

            int unusedCapacity = GetCapitalArmyCapacity(visitorAvatar, visitorAvatar.GetUnits(), false);
            int maxCapacity = unusedCapacity + GetCapitalArmyCapacity(visitorAvatar, battleLog.GetCastedUnits(), false);

            if (level.GetState() == 2)
            {
                maxCapacity = LogicMath.Min(GetCapitalArmyCapacity(visitorAvatar, visitorAvatar.GetPresetUnitList(2), true), maxCapacity);
            }

            return LogicMath.Min(LogicMath.Min(unusedCapacity + defenseBonus / 100, maxCapacity), 500) * globals.GetCapitalAttackBonusMultiplier();
        }

        public static int GetCapitalEstateLevel(LogicAvatar avatar)
        {
            return 0;
        }

        public static void ApplyClockTowerBoostToTimer(LogicTimer timer, LogicLevel level, int villageType)
        {
            if (villageType == 1 && level.GetRemainingClockTowerBoostTime() >= 1)
            {
                timer.SetFastForward(timer.GetFastForward() + 4 * LogicDataTables.GetGlobals().GetClockTowerBoostMultiplier() - 4);
            }
        }

        public static void ApplyClockTowerBoostToTimerFastForward(LogicTimer timer, int secs, LogicLevel level, int villageType)
        {
            if (villageType == 1)
            {
                int boostSeconds = level.GetRemainingClockTowerBoostSeconds();

                if (boostSeconds >= 1 && !level.GetClockTowerBoostPaused())
                {
                    timer.AddSpecialFastForwardedSeconds(LogicMath.Min(secs, boostSeconds) * (LogicDataTables.GetGlobals().GetClockTowerBoostMultiplier() - 1));
                }
            }
        }

        public static void ApplyBuilderBoostToTimer(LogicTimer timer, LogicLevel level, int villageType)
        {
            if (villageType == 0)
            {
                if (level.GetRemainingBuilderBoostTime() >= 1)
                {
                    timer.SetFastForward(timer.GetFastForward() + 4 * LogicDataTables.GetGlobals().GetBuildersBoosterSpeedUp() - 4);
                }

                if (level.GetConsumableManager().GetRemainingBoostUpgradeSeconds() >= 1)
                {
                    timer.SetFastForward(timer.GetFastForward() + 4 * level.GetConsumableManager().GetBoostUpgradeMultiplier() - 4);
                }
            }
        }

        public static void ApplyBuilderBoostToTimerFastForward(LogicTimer timer, int secs, LogicLevel level, int villageType)
        {
            if (villageType == 0)
            {
                int boostSeconds = level.GetRemainingBuilderBoostSeconds();

                if (boostSeconds >= 1)
                {
                    timer.AddSpecialFastForwardedSeconds(LogicMath.Min(secs, boostSeconds) * (LogicDataTables.GetGlobals().GetBuildersBoosterSpeedUp() - 1));
                }

                LogicConsumableManager consumableManager = level.GetConsumableManager();

                timer.AddSpecialFastForwardedSeconds(LogicMath.Min(secs, consumableManager.GetRemainingBoostUpgradeSeconds()) * (consumableManager.GetBoostUpgradeMultiplier() - 1));
            }
        }

        public static void ApplyBuilderApprenticeBoostToTimer(LogicTimer timer, LogicLevel level, int targetId, int villageType, int forgeSlot)
        {
            if (villageType == 0)
            {
                LogicBuilderApprentice apprentice = (LogicBuilderApprentice) level.GetVillagerApprenticeManager().GetApprentice(LogicVillagerApprenticeData.TYPE_BUILDER);

                if (apprentice.IsAllocatedJob(targetId, forgeSlot) && apprentice.GetJobTimeRemaining(level) >= 1)
                {
                    timer.SetFastForward(timer.GetFastForward() + 4 * apprentice.GetBoostMultiplier());
                }
            }
        }

        public static void ApplyBuilderApprenticeBoostToTimerFastForward(LogicTimer timer, int secs, LogicLevel level, int targetId, int villageType, int forgeSlot)
        {
            if (villageType == 0)
            {
                LogicBuilderApprentice apprentice = (LogicBuilderApprentice) level.GetVillagerApprenticeManager().GetApprentice(LogicVillagerApprenticeData.TYPE_BUILDER);

                if (apprentice.IsAllocatedJob(targetId, forgeSlot))
                {
                    timer.AddSpecialFastForwardedSeconds(LogicMath.Min(secs, apprentice.GetJobTimeRemaining(level)) * apprentice.GetBoostMultiplier());
                }
            }
        }

        public static void ApplyResearchBoostToTimer(LogicTimer timer, LogicLevel level, int villageType)
        {
            if (timer != null && villageType == 0 && level.GetConsumableManager().GetRemainingBoostResearchSeconds() >= 1)
            {
                timer.SetFastForward(timer.GetFastForward() + 4 * level.GetConsumableManager().GetBoostResearchMultiplier() - 4);
            }
        }

        public static void ApplyResearchBoostToTimerFastForward(LogicTimer timer, int secs, LogicLevel level, int villageType)
        {
            if (timer != null && villageType == 0)
            {
                LogicConsumableManager consumableManager = level.GetConsumableManager();

                timer.AddSpecialFastForwardedSeconds(LogicMath.Min(secs, consumableManager.GetRemainingBoostResearchSeconds()) * (consumableManager.GetBoostResearchMultiplier() - 1));
            }
        }

        public static void ApplyResearcherApprenticeBoostToTimer(LogicTimer timer, LogicLevel level, int targetId, int villageType)
        {
            if (villageType == 0)
            {
                LogicResearcherApprentice apprentice = (LogicResearcherApprentice) level.GetVillagerApprenticeManager().GetApprentice(LogicVillagerApprenticeData.TYPE_RESEARCHER);

                if (apprentice.IsAllocatedJob(targetId) && apprentice.GetJobTimeRemaining(level) >= 1)
                {
                    timer.SetFastForward(timer.GetFastForward() + 4 * apprentice.GetBoostMultiplier());
                }
            }
        }

        public static void ApplyResearcherApprenticeBoostToTimerFastForward(LogicTimer timer, int secs, LogicLevel level, int targetId, int villageType)
        {
            if (villageType == 0)
            {
                LogicResearcherApprentice apprentice = (LogicResearcherApprentice) level.GetVillagerApprenticeManager().GetApprentice(LogicVillagerApprenticeData.TYPE_RESEARCHER);

                if (apprentice.IsAllocatedJob(targetId))
                {
                    timer.AddSpecialFastForwardedSeconds(LogicMath.Min(secs, apprentice.GetJobTimeRemaining(level)) * apprentice.GetBoostMultiplier());
                }
            }
        }

        public static int GetWorkTimeRemaining(LogicLevel level, int targetId, int forgeSlot)
        {
            if (targetId < 1)
            {
                return 0;
            }

            LogicGameObject gameObject = level.GetGameObjectManagerAt(0).GetGameObjectByID(targetId);

            if (gameObject != null)
            {
                return LogicGamePlayUtil.GetWorkTimeRemaining(level, gameObject);
            }

            LogicData data = LogicDataTables.GetDataById(targetId);

            switch (data)
            {
                case LogicHeroData heroData:
                    return level.GetGameObjectManagerAt(0).GetHeroTavern()?.GetHeroTavernComponent().GetRemainingUpgradeSecondsForHero(heroData) ?? 0;
                case LogicSeasonalDefenseModuleData moduleData:
                    return level.GetGameObjectManagerAt(0).GetSeasonalDefenseBuilding()?.GetSeasonalDefenseComponent().GetLogicModule(moduleData)?.GetRemainingUpgradeSeconds() ?? 0;
                case LogicGuardianData guardianData:
                    return level.GetGuardianManager().GetRemainingUpgradeSeconds(guardianData);
                case LogicForgeData _:
                    return forgeSlot >= 0 && forgeSlot < LogicForge.SLOT_COUNT ? level.GetForge().GetCraftTimeRemaining(forgeSlot) : 0;
                default:
                    return LogicGamePlayUtil.GetWorkTimeRemaining(level, data as LogicCombatItemData);
            }
        }

        public static int GetWorkTimeRemaining(LogicLevel level, LogicGameObject gameObject)
        {
            switch (gameObject.GetGameObjectType())
            {
                case LogicGameObjectType.BUILDING:
                    LogicBuilding building = (LogicBuilding) gameObject;

                    if (building.IsConstructing())
                    {
                        return building.GetRemainingConstructionTime();
                    }

                    if (building.GetHeroBaseComponent() != null)
                    {
                        return building.GetHeroBaseComponent().GetRemainingUpgradeSeconds();
                    }

                    return building.GetWeaponComponent()?.GetRemainingUpgradeTime() ?? 0;
                case LogicGameObjectType.TRAP:
                    return ((LogicTrap) gameObject).IsConstructing() ? ((LogicTrap) gameObject).GetRemainingConstructionTime() : 0;
                case LogicGameObjectType.OBSTACLE:
                    return ((LogicObstacle) gameObject).IsClearingOnGoing() ? ((LogicObstacle) gameObject).GetRemainingClearingTime() : 0;
                case LogicGameObjectType.VILLAGE_OBJECT:
                    LogicVillageObject villageObject = (LogicVillageObject) gameObject;

                    if (villageObject.IsConstructing())
                    {
                        return villageObject.GetRemainingConstructionTime();
                    }

                    if (villageObject.GetVillageObjectData().IsForge())
                    {
                        return level.GetForge().GetCraftTimeRemaining(villageObject);
                    }

                    if (villageObject.GetVillageObjectData().IsHeroTavern())
                    {
                        LogicHeroTavernComponent heroTavernComponent = level.GetGameObjectManagerAt(villageObject.GetVillageType()).GetHeroTavern()?.GetHeroTavernComponent();
                        return heroTavernComponent?.GetRemainingUpgradeSecondsForHero(heroTavernComponent.GetHeroFromWorkerTarget(villageObject)) ?? 0;
                    }

                    if (villageObject.GetVillageObjectData().IsSeasonalDefenseUpgradeObject())
                    {
                        return level.GetGameObjectManager().GetSeasonalDefenseBuilding()?.GetSeasonalDefenseComponent().GetLogicModule(villageObject)?.GetRemainingUpgradeSeconds() ?? 0;
                    }

                    if (villageObject.GetVillageObjectData().IsGuardianUpgradeObject())
                    {
                        LogicGuardianManager guardianManager = level.GetGuardianManager();
                        return guardianManager.GetRemainingUpgradeSeconds(guardianManager.GetGuardianFromWorkerTarget(villageObject));
                    }

                    return 0;
                default:
                    return 0;
            }
        }

        public static int GetWorkTimeRemaining(LogicLevel level, LogicCombatItemData data)
        {
            if (data == null)
            {
                return 0;
            }

            LogicUnitUpgradeComponent unitUpgradeComponent = level.GetGameObjectManagerAt(data.GetVillageType()).GetLaboratory()?.GetUnitUpgradeComponent();

            if (unitUpgradeComponent?.GetUpgradeSlot().GetUnit() == data)
            {
                return unitUpgradeComponent.GetUpgradeSlot().GetRemainingSeconds();
            }

            if (unitUpgradeComponent?.GetTemporaryUpgradeSlot()?.GetUnit() == data)
            {
                return unitUpgradeComponent.GetTemporaryUpgradeSlot().GetRemainingSeconds();
            }

            return 0;
        }

        private static int GetHallLevel(LogicLevel level, int villageType, UsedHallLevel usedHallLevel)
        {
            if (usedHallLevel == UsedHallLevel.HOME)
            {
                return level.GetTownHallLevel(villageType);
            }

            return (villageType == 1 ? LogicDataTables.GetTownHallVillage2Data() : LogicDataTables.GetTownHallData()).GetUpgradeLevelCount() - 1;
        }

        public static int GetRemainingBuilderUpgrades(LogicLevel level, int villageType, UsedHallLevel usedHallLevel)
        {
            return LogicGamePlayUtil.GetRemainingBuildingUpgrades(level, villageType, usedHallLevel) +
                   LogicGamePlayUtil.GetRemainingHeroUpgrades(level, villageType, usedHallLevel) +
                   LogicGamePlayUtil.GetRemainingTrapUpgrades(level, villageType, usedHallLevel) +
                   LogicGamePlayUtil.GetRemainingGuardianUpgrades(level, villageType, usedHallLevel);
        }

        public static int GetRemainingGuardianUpgrades(LogicLevel level, int villageType, UsedHallLevel usedHallLevel)
        {
            LogicDataTable table = LogicDataTables.GetTable(LogicDataType.GUARDIAN);
            int count = 0;

            if (villageType != 0 || level.GetCapitalDistrict() != null || table == null)
            {
                return count;
            }

            int townHallLevel = LogicGamePlayUtil.GetHallLevel(level, villageType, usedHallLevel);

            for (int i = 0; i < table.GetItemCount(); i++)
            {
                LogicGuardianData data = (LogicGuardianData) table.GetItemAt(i);

                if (!data.IsDeprecated())
                {
                    int maxUpgradeLevel = data.GetMaxUpgradeLevelForTownHallLevel(townHallLevel);
                    int upgradeLevel = LogicMath.Max(level.GetGuardianManager().GetUpgradeLevel(data), 0);

                    count += LogicMath.Max(maxUpgradeLevel - upgradeLevel, 0);
                }
            }

            return count;
        }

        public static int GetRemainingBuildingUpgrades(LogicLevel level, int villageType, UsedHallLevel usedHallLevel)
        {
            int townHallLevel = LogicGamePlayUtil.GetHallLevel(level, villageType, usedHallLevel);
            LogicGameObjectManager gameObjectManager = level.GetGameObjectManagerAt(villageType);
            LogicArrayList<LogicGameObject> buildings = gameObjectManager.GetGameObjects(LogicGameObjectType.BUILDING);
            int count = 0;

            for (int i = 0; i < buildings.Size(); i++)
            {
                LogicBuilding building = (LogicBuilding) buildings[i];

                if (!building.IsWall())
                {
                    count += LogicGamePlayUtil.GetRemainingUpgrades(level, building, townHallLevel);
                }
            }

            LogicTownhallLevelData townHallLevelData = LogicDataTables.GetTownHallLevel(townHallLevel);
            LogicArrayList<LogicDataSlot> unplacedObjects = level.GetUnplacedBuildings();
            LogicDataTable table = LogicDataTables.GetTable(LogicDataType.BUILDING);

            for (int i = 0; i < table.GetItemCount(); i++)
            {
                LogicBuildingData data = (LogicBuildingData) table.GetItemAt(i);

                if (data.GetVillageType() != villageType || data.IsWall())
                {
                    continue;
                }

                int unlockedCount = townHallLevelData.GetUnlockedBuildingCount(data);
                int buildingCount = gameObjectManager.GetGameObjectCountByData(data) + level.GetMergedBuildingsCountPerData(data, villageType);

                if (buildingCount >= unlockedCount)
                {
                    continue;
                }

                int maxUpgradeLevel = data.GetMaxUpgradeLevelForTownHallLevel(townHallLevel);

                for (int j = 0; j < unplacedObjects.Size(); j++)
                {
                    if (unplacedObjects[j].GetData() == data)
                    {
                        int upgradeLevel = unplacedObjects[j].GetCount();

                        if (maxUpgradeLevel >= upgradeLevel)
                        {
                            int remaining = maxUpgradeLevel - upgradeLevel;

                            count += LogicGamePlayUtil.GetWeaponUpgrades(data, upgradeLevel, maxUpgradeLevel);

                            if (data.IsSeasonalDefense())
                            {
                                count += LogicSeasonalDefenseComponent.GetRemainingUpgradeCountForAllArchetypes(upgradeLevel, level, townHallLevel);
                            }

                            if (remaining == data.GetUpgradeLevelCount())
                            {
                                remaining += LogicGamePlayUtil.GetMiniLevels(data, townHallLevel);
                            }

                            count += remaining;
                        }

                        buildingCount += 1;
                    }
                }

                if (unlockedCount > buildingCount)
                {
                    count += LogicGamePlayUtil.GetWeaponUpgrades(data, 0, maxUpgradeLevel);

                    if (data.IsSeasonalDefense())
                    {
                        count += LogicSeasonalDefenseComponent.GetRemainingUpgradeCountForAllArchetypes(0, level, townHallLevel);
                    }

                    if (maxUpgradeLevel == data.GetUpgradeLevelCount())
                    {
                        maxUpgradeLevel += LogicGamePlayUtil.GetMiniLevels(data, townHallLevel);
                    }

                    count += maxUpgradeLevel * (unlockedCount - buildingCount);
                }
            }

            return count;
        }

        private static int GetRemainingUpgrades(LogicLevel level, LogicBuilding building, int townHallLevel)
        {
            LogicBuildingData data = building.GetBuildingData();
            LogicWeaponComponent weaponComponent = building.GetWeaponComponent();

            int maxUpgradeLevel = data.GetMaxUpgradeLevelForTownHallLevel(townHallLevel);
            int nextUpgradeLevel = building.GetUpgradeLevel() + building.GetMiniLevel() + 1;
            int count = 0;

            if (weaponComponent != null && weaponComponent.IsEnabled() && !weaponComponent.GetWeaponData().CopyOwnerUpgradeLevel())
            {
                count += weaponComponent.GetWeaponData().GetUpgradeLevelCount() - 1 - weaponComponent.GetWeaponLevel() - (weaponComponent.IsUpgrading() ? 1 : 0);
            }

            count += LogicGamePlayUtil.GetWeaponUpgrades(data, nextUpgradeLevel + 1, maxUpgradeLevel);

            if (data.IsSeasonalDefense())
            {
                count += LogicSeasonalDefenseComponent.GetRemainingUpgradeCountForAllArchetypes(
                    building.GetSeasonalDefenseComponent().GetTotalLevelForAllArchetypes(), level, townHallLevel);
            }

            if (building.IsUpgrading())
            {
                nextUpgradeLevel += 1;
            }

            if (maxUpgradeLevel == data.GetUpgradeLevelCount() - 1)
            {
                maxUpgradeLevel += LogicGamePlayUtil.GetMiniLevels(data, townHallLevel);
            }

            return count - nextUpgradeLevel + maxUpgradeLevel;
        }

        private static int GetWeaponUpgrades(LogicBuildingData data, int fromUpgradeLevel, int toUpgradeLevel)
        {
            int count = 0;

            for (int i = fromUpgradeLevel; i <= toUpgradeLevel; i++)
            {
                if (data.GetWeaponData(i) != null)
                {
                    count += data.GetWeaponData(i).GetUpgradeLevelCount() - 1;
                }
            }

            return count;
        }

        private static int GetMiniLevels(LogicBuildingData data, int townHallLevel)
        {
            LogicMiniLevelData miniLevelData = data.GetMiniLevelData();
            return miniLevelData != null && townHallLevel >= miniLevelData.GetRequiredTownHallLevel() ? miniLevelData.GetLevelCount() : 0;
        }

        public static int GetRemainingHeroUpgrades(LogicLevel level, int villageType, UsedHallLevel usedHallLevel)
        {
            int townHallLevel = LogicGamePlayUtil.GetHallLevel(level, villageType, usedHallLevel);

            return villageType == 0
                ? LogicGamePlayUtil.GetRemainingHeroTavernUpgrades(level, townHallLevel)
                : LogicGamePlayUtil.GetRemainingHeroBaseUpgrades(level, villageType, townHallLevel);
        }

        private static int GetRemainingHeroTavernUpgrades(LogicLevel level, int townHallLevel)
        {
            LogicBuilding heroTavern = level.GetGameObjectManagerAt(0).GetHeroTavern();
            LogicArrayList<LogicDataSlot> unplacedObjects = level.GetUnplacedBuildings();
            LogicDataTable table = LogicDataTables.GetTable(LogicDataType.HERO);
            int unplacedTavernLevel = -1;
            int count = 0;

            if (heroTavern != null && heroTavern.IsConstructing() && !heroTavern.IsUpgrading())
            {
                heroTavern = null;
            }

            for (int i = 0; i < unplacedObjects.Size() && heroTavern == null; i++)
            {
                if (unplacedObjects[i].GetData() == LogicDataTables.GetHeroTavernData())
                {
                    unplacedTavernLevel = unplacedObjects[i].GetCount();
                    break;
                }
            }

            for (int i = 0; i < table.GetItemCount(); i++)
            {
                LogicHeroData data = (LogicHeroData) table.GetItemAt(i);

                if (data.GetVillageType() != 0 || data.GetRequiredTownHallLevel(0) > townHallLevel || data.UseUpgradeLevelByTownHall())
                {
                    continue;
                }

                int maxUpgradeLevel = data.GetMaxUpgradeLevelForTownHallLevel(townHallLevel);
                int upgradeLevel = level.GetHomeOwnerAvatar().GetUnitUpgradeLevel(data);

                if (unplacedTavernLevel >= 0)
                {
                    while (upgradeLevel < maxUpgradeLevel && data.GetLevelGrantedByTavernLevel(upgradeLevel) < unplacedTavernLevel)
                    {
                        upgradeLevel += 1;
                    }
                }
                else if (heroTavern?.GetHeroTavernComponent() != null && heroTavern.GetHeroTavernComponent().IsHeroUpgrading(data))
                {
                    upgradeLevel += 1;
                }

                count += LogicMath.Max(maxUpgradeLevel - upgradeLevel, 0);
            }

            return count;
        }

        private static int GetRemainingHeroBaseUpgrades(LogicLevel level, int villageType, int townHallLevel)
        {
            LogicGameObjectManager gameObjectManager = level.GetGameObjectManagerAt(villageType);
            LogicArrayList<LogicGameObject> buildings = gameObjectManager.GetGameObjects(LogicGameObjectType.BUILDING);
            LogicArrayList<LogicDataSlot> unplacedObjects = level.GetUnplacedBuildings();
            LogicTownhallLevelData townHallLevelData = LogicDataTables.GetTownHallLevel(townHallLevel);
            LogicDataTable table = LogicDataTables.GetTable(LogicDataType.BUILDING);
            int count = 0;

            for (int i = 0; i < buildings.Size(); i++)
            {
                LogicHeroBaseComponent heroBaseComponent = ((LogicBuilding) buildings[i]).GetHeroBaseComponent();

                if (heroBaseComponent != null)
                {
                    count += heroBaseComponent.GetHeroData().GetMaxUpgradeLevelForTownHallLevel(townHallLevel) - heroBaseComponent.GetUpgradeLevel() -
                             (heroBaseComponent.IsUpgrading() ? 1 : 0);
                }
            }

            for (int i = 0; i < table.GetItemCount(); i++)
            {
                LogicBuildingData data = (LogicBuildingData) table.GetItemAt(i);

                if (data.GetVillageType() != villageType || data.GetHeroData() == null)
                {
                    continue;
                }

                int unlockedCount = townHallLevelData.GetUnlockedBuildingCount(data);
                int buildingCount = gameObjectManager.GetGameObjectCountByData(data);

                if (buildingCount < unlockedCount)
                {
                    int maxUpgradeLevel = data.GetHeroData().GetMaxUpgradeLevelForTownHallLevel(townHallLevel);

                    for (int j = 0; j < unplacedObjects.Size(); j++)
                    {
                        if (unplacedObjects[j].GetData() == data)
                        {
                            count += LogicMath.Max(maxUpgradeLevel - unplacedObjects[j].GetCount(), 0);
                            buildingCount += 1;
                        }
                    }

                    count += maxUpgradeLevel * LogicMath.Max(unlockedCount - buildingCount, 0);
                }
            }

            return count;
        }

        public static int GetRemainingTrapUpgrades(LogicLevel level, int villageType, UsedHallLevel usedHallLevel)
        {
            int townHallLevel = LogicGamePlayUtil.GetHallLevel(level, villageType, usedHallLevel);
            LogicGameObjectManager gameObjectManager = level.GetGameObjectManagerAt(villageType);
            LogicArrayList<LogicGameObject> traps = gameObjectManager.GetGameObjects(LogicGameObjectType.TRAP);
            LogicArrayList<LogicDataSlot> unplacedObjects = level.GetUnplacedBuildings();
            LogicTownhallLevelData townHallLevelData = LogicDataTables.GetTownHallLevel(townHallLevel);
            LogicDataTable table = LogicDataTables.GetTable(LogicDataType.TRAP);
            int count = 0;

            for (int i = 0; i < traps.Size(); i++)
            {
                LogicTrap trap = (LogicTrap) traps[i];
                count += trap.GetTrapData().GetMaxUpgradeLevelForTownHallLevel(townHallLevel) - trap.GetUpgradeLevel() - (trap.IsUpgrading() ? 1 : 0);
            }

            for (int i = 0; i < table.GetItemCount(); i++)
            {
                LogicTrapData data = (LogicTrapData) table.GetItemAt(i);

                if (data.GetVillageType() != villageType)
                {
                    continue;
                }

                int unlockedCount = townHallLevelData.GetUnlockedTrapCount(data);
                int trapCount = gameObjectManager.GetGameObjectCountByData(data);

                if (trapCount < unlockedCount)
                {
                    int maxUpgradeLevel = data.GetMaxUpgradeLevelForTownHallLevel(townHallLevel);

                    for (int j = 0; j < unplacedObjects.Size(); j++)
                    {
                        if (unplacedObjects[j].GetData() == data)
                        {
                            count += LogicMath.Max(maxUpgradeLevel - unplacedObjects[j].GetCount(), 0);
                            trapCount += 1;
                        }
                    }

                    count += maxUpgradeLevel * LogicMath.Max(unlockedCount - trapCount, 0);
                }
            }

            return count;
        }

        public static int GetRemainingWallUpgrades(LogicLevel level, int villageType, UsedHallLevel usedHallLevel)
        {
            int townHallLevel = LogicGamePlayUtil.GetHallLevel(level, villageType, usedHallLevel);
            LogicArrayList<LogicGameObject> buildings = level.GetGameObjectManagerAt(villageType).GetGameObjects(LogicGameObjectType.BUILDING);
            LogicDataTable table = LogicDataTables.GetTable(LogicDataType.BUILDING);
            LogicBuildingData wallData = null;
            int wallCount = 0;
            int count = 0;

            for (int i = 0; i < table.GetItemCount() && wallData == null; i++)
            {
                LogicBuildingData data = (LogicBuildingData) table.GetItemAt(i);

                if (data.GetVillageType() == villageType && data.IsWall())
                {
                    wallData = data;
                }
            }

            for (int i = 0; i < buildings.Size(); i++)
            {
                LogicBuilding building = (LogicBuilding) buildings[i];

                if (building.IsWall())
                {
                    count += building.GetBuildingData().GetMaxUpgradeLevelForTownHallLevel(townHallLevel) - building.GetUpgradeLevel();
                    wallCount += 1;
                }
            }

            if (wallData == null)
            {
                return count;
            }

            int unlockedCount = LogicDataTables.GetTownHallLevel(townHallLevel).GetUnlockedBuildingCount(wallData);
            int lastUpgradeLevel = wallData.GetUpgradeLevelCount() - 1;

            // Unbuilt walls count all levels.
            if (unlockedCount > wallCount)
            {
                count += lastUpgradeLevel * (unlockedCount - wallCount);
            }

            if (wallData.GetMaxUpgradeLevelForTownHallLevel(townHallLevel) == lastUpgradeLevel && wallData.GetAmountCanBeUpgraded(lastUpgradeLevel) != 0)
            {
                count += wallData.GetAmountCanBeUpgraded(lastUpgradeLevel) - unlockedCount;
            }

            return count;
        }

        public static int GetRemainingLabUpgrades(LogicLevel level, int villageType, UsedHallLevel usedHallLevel)
        {
            int townHallLevel = LogicGamePlayUtil.GetHallLevel(level, villageType, usedHallLevel);
            LogicUnitUpgradeComponent unitUpgradeComponent = level.GetGameObjectManagerAt(villageType).GetLaboratory()?.GetUnitUpgradeComponent();

            return LogicGamePlayUtil.GetRemainingLabUpgrades(level, LogicDataTables.GetTable(LogicDataType.CHARACTER), villageType, townHallLevel, unitUpgradeComponent) +
                   LogicGamePlayUtil.GetRemainingLabUpgrades(level, LogicDataTables.GetTable(LogicDataType.SPELL), villageType, townHallLevel, unitUpgradeComponent);
        }

        private static int GetRemainingLabUpgrades(LogicLevel level, LogicDataTable table, int villageType, int townHallLevel, LogicUnitUpgradeComponent unitUpgradeComponent)
        {
            int count = 0;

            for (int i = 0; i < table.GetItemCount(); i++)
            {
                LogicCombatItemData data = (LogicCombatItemData) table.GetItemAt(i);

                if (data.GetVillageType() != villageType || data.UseUpgradeLevelByTownHall() || data.IsEnabledBySuperLicence() || data.IsEnableByCalendar() ||
                    !data.IsProductionEnabled() || data.GetProductionHouseData() == null ||
                    data.GetProductionHouseData().GetMaxUpgradeLevelForTownHallLevel(townHallLevel) < data.GetRequiredProductionHouseLevel())
                {
                    continue;
                }

                count += data.GetMaxUpgradeLevelForTownHallLevel(townHallLevel) - level.GetHomeOwnerAvatar().GetUnitUpgradeLevel(data);

                if (unitUpgradeComponent != null && unitUpgradeComponent.GetCurrentlyUpgradedUnit() == data)
                {
                    count -= 1;
                }
            }

            return count;
        }

        public static LogicCombatItemData GetOwnedSiegeMachineFromAllianceDeploymentMethod(LogicClientAvatar avatar, int method)
        {
            if (method < 0 || method > 1)
            {
                LogicCombatItemData data = LogicDataTables.GetDataById(method, LogicDataType.CHARACTER) as LogicCombatItemData;

                if (data != null && data.GetProductionQueueType() == LogicCombatItemData.COMBAT_ITEM_TYPE_SIEGE_MACHINE && avatar.GetUnitCount(data) > 0)
                {
                    return data;
                }
            }

            return null;
        }

        public static void GetClosestPointInObject(int x, int y, LogicGameObject gameObject, LogicVector2 point)
        {
            if (gameObject.GetGameObjectType() == LogicGameObjectType.CHARACTER)
            {
                point.Set(gameObject.GetMidX(), gameObject.GetMidY());
                return;
            }

            int edge = gameObject.PassableSubtilesAtEdge() << 8;

            int minX = gameObject.GetX() + edge;
            int minY = gameObject.GetY() + edge;
            int maxX = gameObject.GetX() - edge - 1 + (gameObject.GetWidthInTiles() << 9);
            int maxY = gameObject.GetY() - edge - 1 + (gameObject.GetHeightInTiles() << 9);

            point.Set(minX >= x ? minX : LogicMath.Min(x, maxX), minY >= y ? minY : LogicMath.Min(y, maxY));
        }

        public static void SortCharactersByDistance(LogicArrayList<LogicCharacter> characters, int x, int y)
        {
            for (int i = 1; i < characters.Size(); i++)
            {
                LogicCharacter character = characters[i];
                int distance = character.GetPosition().GetDistanceSquaredTo(x, y);
                int idx = i;

                while (idx > 0)
                {
                    LogicCharacter previous = characters[idx - 1];
                    int previousDistance = previous.GetPosition().GetDistanceSquaredTo(x, y);

                    if (previousDistance < distance || previousDistance == distance && previous.GetGlobalID() < character.GetGlobalID())
                    {
                        break;
                    }

                    characters[idx--] = previous;
                }

                characters[idx] = character;
            }
        }

        public static int CheckRequiredUnits(LogicLevel level, LogicArrayList<LogicDataSlot> units, int maxUnits)
        {
            LogicAvatar homeOwnerAvatar = level.GetHomeOwnerAvatar();

            if (homeOwnerAvatar == null)
            {
                return -14;
            }

            if (units.Size() > maxUnits)
            {
                return -15;
            }

            LogicBuilding allianceCastle = level.GetGameObjectManagerAt(0).GetAllianceCastle();
            int allianceCastleLevel = -1;
            int freeTroopSpace = 0;
            int freeSpellSpace = 0;
            int freeSiegeMachineSpace = 0;

            if (allianceCastle != null && !allianceCastle.IsLocked())
            {
                allianceCastleLevel = homeOwnerAvatar.GetAllianceCastleLevel();
                freeTroopSpace = LogicMath.Max(homeOwnerAvatar.GetAllianceCastleFreeCapacity(LogicCombatItemData.COMBAT_ITEM_TYPE_CHARACTER), 0);
                freeSpellSpace = LogicMath.Max(homeOwnerAvatar.GetAllianceCastleFreeCapacity(LogicCombatItemData.COMBAT_ITEM_TYPE_SPELL), 0);
                freeSiegeMachineSpace = LogicMath.Max(homeOwnerAvatar.GetAllianceCastleFreeCapacity(LogicCombatItemData.COMBAT_ITEM_TYPE_SIEGE_MACHINE), 0);
            }

            for (int i = 0; i < units.Size(); i++)
            {
                if (units[i] == null)
                {
                    return -10;
                }

                if (!(units[i].GetData() is LogicCombatItemData data))
                {
                    return -3;
                }

                if (!LogicArmySlotType.IsCombatItemAllowed(LogicArmySlotType.CLAN_CASTLE, data))
                {
                    return -4;
                }

                if (data.DisallowDonation(0, allianceCastleLevel))
                {
                    return -7;
                }

                if (data.IsEnabledBySuperLicence() && LogicSuperLicenceData.FindLicenceGivingItem(data)?.IsEnabled(level.GetCalendar()) != true)
                {
                    return -16;
                }

                int housingSpace = data.GetHousingSpace();

                if (housingSpace < 1)
                {
                    return -17;
                }

                int queueType = data.GetProductionQueueType();
                int count = units[i].GetCount();

                if (count < 1 || count > homeOwnerAvatar.GetAllianceCastleTotalCapacity(queueType))
                {
                    return -6;
                }

                switch (queueType)
                {
                    case LogicCombatItemData.COMBAT_ITEM_TYPE_CHARACTER:
                        if (count > freeTroopSpace / housingSpace)
                        {
                            return -5;
                        }

                        freeTroopSpace -= housingSpace * count;
                        break;
                    case LogicCombatItemData.COMBAT_ITEM_TYPE_SPELL:
                        if (count > freeSpellSpace / housingSpace)
                        {
                            return -5;
                        }

                        freeSpellSpace -= housingSpace * count;
                        break;
                    case LogicCombatItemData.COMBAT_ITEM_TYPE_SIEGE_MACHINE:
                        if (count > freeSiegeMachineSpace / housingSpace)
                        {
                            return -5;
                        }

                        freeSiegeMachineSpace -= housingSpace * count;
                        break;
                    default:
                        return -4;
                }
            }

            return 0;
        }

        public static int GetSpawnPattern(string name)
        {
            return name.ToUpperInvariant() switch
            {
                "CIRCLE" => 1,
                "SEMICIRCLEBEHIND" => 2,
                "SEMICIRCLEINFRONT" => 3,
                "INFRONT" => 4,
                "BEHIND" => 5,
                "ARCINFRONT" => 6,
                "ARCBEHIND" => 7,
                "LINEALONG" => 8,
                "LINEACROSS" => 9,
                _ => 0
            };
        }

        public static int GetSpawnAngle(int index, int count, int globalId)
        {
            int angle = 59 * globalId % 360;
            return count >= 1 ? 360 * index / count + angle : angle;
        }

        public static int GetSpawnPatternAngle(int pattern, int index, int count, int direction, int angle)
        {
            if (count < 1)
            {
                return angle;
            }

            int angleStep = 36000 / (100 * count);

            switch (pattern)
            {
                case 1:
                    return (direction + angleStep + angleStep * index + 180) % 360;
                case 2:
                case 3:
                    int halfCount = count == 1 ? 1 : count >> 1;
                    int offset = 90 * (100 * (halfCount - (index >> 1)) / halfCount) / 100;
                    return direction + (pattern == 2 ? 180 : 0) + ((index & 1) != 0 ? -offset : offset);
                case 4:
                case 5:
                    return direction + (pattern == 5 ? 180 : 0) + (angleStep + angleStep * index) % 30;
                case 6:
                case 7:
                    direction += pattern == 7 ? 180 : 0;
                    return count != 1 ? direction + 90 * index / (count - 1) - 45 : direction;
                case 8:
                case 9:
                    direction += pattern == 9 ? 90 : 0;
                    return 2 * index - count + 1 >= 0 ? direction : direction + 180;
                default:
                    return angle;
            }
        }

        public static int GetSpawnPatternOffset(int pattern, int index, int count, int offset)
        {
            return (pattern == 8 || pattern == 9) && count >= 1 ? LogicMath.Abs(2 * index - count + 1) * offset / 2 : offset;
        }

        public static int GetDistSqFromMaster(bool flying, LogicGameObject gameObject, LogicGameObject master)
        {
            int masterX = master.GetMidX();
            int masterY = master.GetMidY();

            LogicVector2 position = new LogicVector2(gameObject.GetMidX(), gameObject.GetMidY());

            if (!flying)
            {
                LogicGamePlayUtil.GetClosestPointInObject(masterX, masterY, gameObject, position);
            }

            return position.GetDistanceSquaredTo(masterX, masterY);
        }
    }
}