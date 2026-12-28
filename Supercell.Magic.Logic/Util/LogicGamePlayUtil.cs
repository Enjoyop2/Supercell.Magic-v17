namespace Supercell.Magic.Logic.Util
{
    using Supercell.Magic.Logic.Avatar;
    using Supercell.Magic.Logic.Battle;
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
        // Rows of variables.csv.
        private const int PASS_PERK_TROOP_TRAINING_BOOST = 34;
        private const int PASS_PERK_BUILDING_BOOST = 37;
        private const int PASS_PERK_RESEARCH_BOOST = 74;
        private const int PROGRESS_TRACK_EVENT_TROOP_TRAINING_BOOST = 127;
        private const int PROGRESS_TRACK_EVENT_BUILDING_BOOST = 128;
        private const int PROGRESS_TRACK_EVENT_RESEARCH_BOOST = 129;

        /// <summary>The highest level that the town hall of the avatar allows. False for units that no booster raises.</summary>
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

        /// <summary>Extends the boost of every training queue. Without a time it lasts as long as a training potion.</summary>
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

        /// <summary>Extends the recovery boost of the Hero Hall. Without a time it lasts as long as a training potion.</summary>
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

        /// <summary>Puts a builder to work on the hero and returns the running upgrade timer.</summary>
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

            if (upgradeLevel > currentLevel)
            {
                homeOwnerAvatar.CommodityCountChangeHelper(1, hero, upgradeLevel - currentLevel);
            }

            LogicGamePlayUtil.StopHeroUpgrade(building, workerTarget, hero);
            homeOwnerAvatar.SetHeroToFullHealth(hero, true);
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

        /// <summary>Pays for finishing a hero upgrade: cost type 1 takes a book, anything else gems.</summary>
        public static bool SpeedUpHeroUpgrade(LogicBuilding building, LogicHeroData hero, int costType, int remainingSecs)
        {
            LogicLevel level = building.GetLevel();

            if (!level.GetHomeOwnerAvatar().IsClientAvatar())
            {
                return false;
            }

            LogicClientAvatar clientAvatar = (LogicClientAvatar) level.GetHomeOwnerAvatar();
            int speedUpCost = LogicGamePlayUtil.GetSpeedUpCost(remainingSecs, 0, building.GetVillageType());

            if (costType == 1)
            {
                int boosterCount = LogicMath.Max(1, speedUpCost / LogicDataTables.GetGlobals().GetBoosterDiamondDivider());
                LogicBoosterData boosterData = LogicGamePlayUtil.GetSpeedupBoosterIfHasEnough(hero, clientAvatar, boosterCount);

                if (boosterData == null)
                {
                    return false;
                }

                clientAvatar.CommodityCountChangeHelper(0, boosterData, -boosterCount);
                return true;
            }

            if (!clientAvatar.HasEnoughDiamonds(speedUpCost, true, level))
            {
                return false;
            }

            clientAvatar.UseDiamonds(speedUpCost);
            clientAvatar.GetChangeListener().DiamondPurchaseMade(10, hero.GetGlobalID(), clientAvatar.GetUnitUpgradeLevel(hero) + 1, speedUpCost, level.GetVillageType());
            return true;
        }

        /// <summary>Heals a hero with a free heal, or with gems when none is left.</summary>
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

            if (building.GetRemainingBoostTime() > 0 && !building.IsBoostPaused())
            {
                regenerationInterval /= globals.GetHeroRestBoostMultiplier();
            }

            if (building.GetLevel().GetRemainingClockTowerBoostTime() > 0 && building.GetBuildingData().GetVillageType() == 1)
            {
                regenerationInterval /= globals.GetClockTowerBoostMultiplier();
                clockTowerFastForward = 4 * globals.GetClockTowerBoostMultiplier() - 4;
            }

            dataHelper.Tick(building.GetLevel(), clockTowerFastForward, regenerationInterval);
        }

        /// <summary>Applies one tick to a hero. Returns true when its upgrade is done.</summary>
        public static bool ApplyHeroVariables(LogicBuilding building, LogicTimer upgradeTimer, LogicHeroData hero, LogicHeroTickDataHelper dataHelper)
        {
            if (upgradeTimer != null)
            {
                upgradeTimer.SetFastForward(upgradeTimer.GetFastForward() + dataHelper.ClockTowerFastForward);
                LogicGamePlayUtil.ApplyBuilderBoostToTimer(upgradeTimer, building.GetLevel(), building.GetVillageType());
                LogicGamePlayUtil.ApplyBuilderApprenticeBoostToTimer(upgradeTimer, building.GetLevel(), hero.GetGlobalID(), hero.GetVillageType(), -1);
            }

            if (dataHelper.HealthSecondPassed)
            {
                building.GetLevel().GetHomeOwnerAvatar().FastForwardHeroHealth(hero, 1);
            }

            return upgradeTimer != null && upgradeTimer.GetRemainingSeconds(building.GetLevel().GetLogicTime()) == 0;
        }

        public static LogicHeroFastForwardDataHelper CalcHeroFastForwardVariables(LogicBuilding building, int secs)
        {
            LogicHeroFastForwardDataHelper dataHelper = new LogicHeroFastForwardDataHelper { Seconds = secs, HealthSeconds = secs };
            LogicGlobals globals = LogicDataTables.GetGlobals();
            LogicLevel level = building.GetLevel();

            if (building.GetRemainingBoostTime() > 0 && !building.IsBoostPaused())
            {
                dataHelper.HealthSeconds += LogicMath.Min(building.GetRemainingBoostTime(), secs) * (globals.GetHeroRestBoostMultiplier() - 1);
            }

            if (level.GetRemainingClockTowerBoostSeconds() > 0 && !level.GetClockTowerBoostPaused() && building.GetVillageType() == 1)
            {
                dataHelper.ClockTowerSeconds = LogicMath.Min(level.GetRemainingClockTowerBoostSeconds(), secs) * (globals.GetClockTowerBoostMultiplier() - 1);
                dataHelper.HealthSeconds += dataHelper.ClockTowerSeconds;
            }

            dataHelper.HealthSeconds = 100 * dataHelper.HealthSeconds / level.GetCalendar().GetFastForwardHelper().GetHeroHealTimePercent();

            return dataHelper;
        }

        public static void ApplyHeroFastForwardVariables(LogicBuilding building, LogicTimer upgradeTimer, LogicHeroData hero, LogicHeroFastForwardDataHelper dataHelper)
        {
            LogicLevel level = building.GetLevel();

            level.GetHomeOwnerAvatar().FastForwardHeroHealth(hero, dataHelper.HealthSeconds);

            if (upgradeTimer != null)
            {
                if (upgradeTimer.GetEndTimestamp() == -1)
                {
                    upgradeTimer.StartTimer(upgradeTimer.GetRemainingSeconds(level.GetLogicTime()) - dataHelper.Seconds, level.GetLogicTime(), false, -1);
                }
                else
                {
                    upgradeTimer.AdjustEndSubtick(level);
                }

                upgradeTimer.AddSpecialFastForwardedSeconds(dataHelper.ClockTowerSeconds);
                LogicGamePlayUtil.ApplyBuilderBoostToTimerFastForward(upgradeTimer, dataHelper.Seconds, level, building.GetVillageType());
                LogicGamePlayUtil.ApplyBuilderApprenticeBoostToTimerFastForward(upgradeTimer, dataHelper.Seconds, level, hero.GetGlobalID(), hero.GetVillageType(), -1);
            }
        }

        public static void LoadingFinishedForHero(LogicBuilding building, LogicTimer upgradeTimer, LogicHeroData hero, int upgradeTime, bool unlocked)
        {
            LogicLevel level = building.GetLevel();
            LogicAvatar homeOwnerAvatar = level.GetHomeOwnerAvatar();

            homeOwnerAvatar.RefreshHeroState(hero, upgradeTimer, unlocked);

            if (upgradeTimer != null)
            {
                int remainingSecs = upgradeTimer.GetRemainingSeconds(level.GetLogicTime());

                if (!LogicDataTables.GetGlobals().ClampUpgradeTimes())
                {
                    upgradeTimer.StartTimer(LogicMath.Min(remainingSecs, upgradeTime), level.GetLogicTime(), false, -1);
                }
                else if (remainingSecs > upgradeTime)
                {
                    upgradeTimer.StartTimer(upgradeTime, level.GetLogicTime(), true, level.GetHomeOwnerAvatarChangeListener().GetCurrentTimestamp());
                }
            }

            LogicGamePlayUtil.LimitHeroRegeneration(level, homeOwnerAvatar, hero);
        }

        /// <summary>At home the recovery after an attack is moved into the defence recovery, up to one full regeneration.</summary>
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

        /// <summary>The last Builder Base stage that the Builder Hall of this level opens.</summary>
        public static int GetMaxAllowedStageByBuilderHall(LogicLevel level)
        {
            LogicBuilding builderHall = level.GetGameObjectManagerAt(1).GetTownHall();
            return builderHall != null ? LogicGamePlayUtil.GetMaxAllowedStageByBuilderHall(builderHall.GetUpgradeLevel()) : 0;
        }

        public static int GetMaxAllowedStageByBuilderHall(int builderHallLevel)
        {
            return LogicDataTables.GetTownHallLevel(builderHallLevel).GetUnlockStage();
        }

        /// <summary>
        ///     Whether this many more objects fit on the Builder Base stage. Counts the draft or a saved layout instead of the village itself
        ///     when it is not the active one.
        /// </summary>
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

            LogicBBStageData stageData = LogicDataTables.GetBuilderBaseStageData(stage);
            int maxCount = stageData != null ? stageData.GetMaxBuildingCount(data, level.GetTownHallLevel(1)) : 0;

            return LogicGamePlayUtil.GetBuilderBaseBuildCount(data, level, stage, layoutId, editMode, ignoreObject) + count <= maxCount;
        }

        /// <summary>The placed objects on the stage that share the limit of this building or trap.</summary>
        private static int GetBuilderBaseBuildCount(LogicGameObjectData data, LogicLevel level, int stage, int layoutId, bool editMode, LogicGameObject ignoreObject)
        {
            bool savedLayout = editMode || layoutId != level.GetActiveLayout(1);
            bool isDefense = data is LogicBuildingData buildingData && buildingData.IsDefenseForBuildingLimits();
            LogicArrayList<LogicGameObject> gameObjects = level.GetGameObjectManagerAt(1).GetGameObjects(LogicGameObjectFactory.GetGameObjectType(data.GetDataType()));
            int count = 0;

            for (int i = 0; i < gameObjects.Size(); i++)
            {
                LogicGameObject gameObject = gameObjects[i];
                LogicVector2 position = savedLayout ? gameObject.GetPositionLayout(layoutId, editMode) : new LogicVector2(gameObject.GetTileX(), gameObject.GetTileY());

                if (gameObject == ignoreObject || position.m_x == -1 || position.m_y == -1 ||
                    (savedLayout ? gameObject.GetStageLayout(layoutId, editMode) : gameObject.GetStage()) != stage)
                {
                    continue;
                }

                if (data.GetDataType() == LogicDataType.TRAP || gameObject.GetData() == data ||
                    isDefense && ((LogicBuildingData) gameObject.GetData()).IsDefenseForBuildingLimits())
                {
                    count += 1;
                }
            }

            return count;
        }

        /// <summary>Only visible buildings count as a layout change for the challenge cooldown, and not the one of the Clashoween event.</summary>
        public static bool TriggersCooldown(LogicGameObject gameObject)
        {
            return LogicGamePlayUtil.TriggersCooldown(gameObject.GetData());
        }

        public static bool TriggersCooldown(LogicData data)
        {
            return LogicGameObjectFactory.GetGameObjectType(data.GetDataType()) == LogicGameObjectType.BUILDING && data != LogicDataTables.GetClashoweenBuildingData() &&
                   !((LogicBuildingData) data).IsHidden();
        }

        /// <summary>
        ///     Every building, trap and hero flag has its own place inside the play area of an open stage that has room for it, and
        ///     decorations only overlap nothing. Home layouts also have to leave the obstacles free.
        /// </summary>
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

                    // The play area of a district lets an object stick out of the map by one tile. There is no tile to build on.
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

        /// <summary>
        ///     How many buildings a war layout has, or 0 when the Town Hall is missing, an object is outside of the village or two are in the same place.
        ///     Objects that are not placed do not matter. v17.360.13 LogicGamePlayUtil::isValidLayoutWar (0x100E5D9E4).
        /// </summary>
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

        /// <summary>Buildings and traps stand inside the play area and, in a district, not where the attackers enter; decorations and obstacles anywhere on the map.</summary>
        public static bool IsInGameArea(LogicLevel level, LogicGameObject gameObject, LogicVector2 position)
        {
            // v17.360.13 LogicGamePlayUtil::isInGameArea (0x100E5CF5C)
            LogicGameObjectType type = gameObject.GetGameObjectType();

            int villageType = gameObject.GetVillageType();
            int x = position.m_x;
            int y = position.m_y;
            int endX = x + gameObject.GetWidthInTiles();
            int endY = y + gameObject.GetHeightInTiles();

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

        /// <summary>Whether an area covers a part of the object at this place. The tiles between the objects of a ruin are free.</summary>
        public static bool ObjectsOverlap(int x, int y, int width, int height, LogicGameObject gameObject, int objectX, int objectY)
        {
            // v17.360.13 LogicGamePlayUtil::objectsOverlap (0x100E601E8)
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

        /// <summary>The hammer that upgrades this kind of data at once.</summary>
        public static LogicBoosterData GetUpgradeBoosterData(LogicData data)
        {
            return LogicGamePlayUtil.GetBoosterFor(data, LogicDataTables.GetUpgradeBoosters());
        }

        /// <summary>The book that finishes a running upgrade of this kind of data.</summary>
        public static LogicBoosterData GetUpgradeBoosterIfHasEnough(LogicData data, LogicClientAvatar avatar, int count)
        {
            LogicBoosterData boosterData = LogicGamePlayUtil.GetUpgradeBoosterData(data);
            return boosterData != null && avatar.HasEnoughBoosters(boosterData, count, false, null) ? boosterData : null;
        }

        public static LogicBoosterData GetSpeedupBoosterData(LogicData data)
        {
            return LogicGamePlayUtil.GetBoosterFor(data, LogicDataTables.GetSpeedUpBoosters());
        }

        /// <summary>The matching book, else the book that works for everything, else null.</summary>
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

        /// <summary>The training time with the discounts of the calendar and the perks of the player.</summary>
        public static int CalcTroopTrainingTimeWithDiscounts(int time, LogicLevel level, LogicGameObjectData data, int upgLevel)
        {
            // v17.360.13 LogicGamePlayUtil::calcTroopTrainingTimeWithDiscounts (0x100E5C5FC)
            int discount = LogicGamePlayUtil.GetGameObjectTimeDiscount(level, data, upgLevel);

            return LogicGamePlayUtil.RoundDownDiscountedTime(time, LogicGamePlayUtil.GetDiscountPercentage(
                level, discount, LogicGamePlayUtil.PASS_PERK_TROOP_TRAINING_BOOST, LogicGamePlayUtil.PROGRESS_TRACK_EVENT_TROOP_TRAINING_BOOST));
        }

        /// <param name="upgLevel">The level of the unit after the research, from 0.</param>
        public static int CalcResearchTimeWithDiscounts(int time, LogicLevel level, LogicGameObjectData data, int upgLevel)
        {
            // v17.360.13 inlined in LogicCombatItemData::getUpgradeTime (0x100A0C7D4)
            int discount = (level?.GetCalendar().GetLabResearchTimeDiscount() ?? 0) + LogicGamePlayUtil.GetGameObjectTimeDiscount(level, data, upgLevel + 1);

            return LogicGamePlayUtil.RoundDownDiscountedTime(time, LogicGamePlayUtil.GetDiscountPercentage(
                level, discount, LogicGamePlayUtil.PASS_PERK_RESEARCH_BOOST, LogicGamePlayUtil.PROGRESS_TRACK_EVENT_RESEARCH_BOOST));
        }

        /// <param name="upgLevel">The level of the unit after the research, from 0.</param>
        public static int CalcResearchCostWithDiscounts(int cost, LogicLevel level, LogicGameObjectData data, int upgLevel)
        {
            // v17.360.13 LogicGamePlayUtil::calcResearchCostWithDiscounts (0x100E5C8D4)
            int discount = LogicGamePlayUtil.GetGameObjectCostDiscount(level, data, upgLevel + 1);

            return cost - LogicGamePlayUtil.GetDiscountPercentage(
                level, discount, LogicGamePlayUtil.PASS_PERK_RESEARCH_BOOST, LogicGamePlayUtil.PROGRESS_TRACK_EVENT_RESEARCH_BOOST) * cost / 100;
        }

        public static int CalcBuildingTimeWithDiscounts(int time, LogicLevel level, LogicGameObjectData data, int upgLevel)
        {
            // v17.360.13 LogicGamePlayUtil::calcBuildingTimeWithDiscounts (0x100E5C9F0)
            int discount = (level?.GetCalendar().GetBuilderUpgradeTimeDiscount() ?? 0) + LogicGamePlayUtil.GetGameObjectTimeDiscount(level, data, upgLevel);

            return LogicGamePlayUtil.RoundDownDiscountedTime(time, LogicGamePlayUtil.GetDiscountPercentage(
                level, discount, LogicGamePlayUtil.PASS_PERK_BUILDING_BOOST, LogicGamePlayUtil.PROGRESS_TRACK_EVENT_BUILDING_BOOST));
        }

        public static int CalcBuildingCostWithDiscounts(int cost, LogicLevel level, LogicGameObjectData data, int upgLevel)
        {
            // v17.360.13 LogicGamePlayUtil::calcBuildingCostWithDiscounts (0x100E5CB50)
            int discount = LogicGamePlayUtil.GetGameObjectCostDiscount(level, data, upgLevel);

            return cost - LogicGamePlayUtil.GetDiscountPercentage(
                level, discount, LogicGamePlayUtil.PASS_PERK_BUILDING_BOOST, LogicGamePlayUtil.PROGRESS_TRACK_EVENT_BUILDING_BOOST) * cost / 100;
        }

        private static int GetGameObjectTimeDiscount(LogicLevel level, LogicGameObjectData data, int upgLevel)
        {
            return data != null ? LogicMath.Max(level?.GetCalendar().GetGameObjectDiscountConf(data, upgLevel)?.GetDiscountPercentageTime() ?? 0, 0) : 0;
        }

        private static int GetGameObjectCostDiscount(LogicLevel level, LogicGameObjectData data, int upgLevel)
        {
            return data != null ? LogicMath.Max(level?.GetCalendar().GetGameObjectDiscountConf(data, upgLevel)?.GetDiscountPercentageCost() ?? 0, 0) : 0;
        }

        /// <summary>The discount of the calendar applies to what the perks leave.</summary>
        private static int GetDiscountPercentage(LogicLevel level, int discount, int passPerkVariable, int progressTrackEventVariable)
        {
            LogicAvatar homeOwnerAvatar = level?.GetHomeOwnerAvatar();

            if (homeOwnerAvatar == null)
            {
                return 0;
            }

            int perks = homeOwnerAvatar.GetVariableById(passPerkVariable) + homeOwnerAvatar.GetVariableById(progressTrackEventVariable);

            return LogicMath.Clamp(((100 - perks) * (discount - 100) + 10000) / 100, 0, 100);
        }

        /// <summary>A price with the percentage that a perk of the player takes off.</summary>
        public static int CalcPerkReduction(int cost, int perkVariable, LogicLevel level)
        {
            // v17.360.13 LogicGamePlayUtil::calcPerkReduction (0x100E5C510)
            int percentage = LogicMath.Clamp(level.GetHomeOwnerAvatar().GetVariableById(perkVariable), 0, 100);

            return cost - percentage * cost / 100;
        }

        private static int RoundDownDiscountedTime(int time, int discountPercentage)
        {
            if (discountPercentage < 1)
            {
                return time;
            }

            time -= discountPercentage * time / 100;

            if (time > 86400)
            {
                return time / 3600 * 3600;
            }

            return time > 1200 ? time / 600 * 600 : time;
        }

        public static int GetSpeedUpCost(int time, int speedUpType, int villageType)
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
            }

            return LogicDataTables.GetGlobals().GetSpeedUpCost(time, multiplier, villageType);
        }

        public static int GetResourceDiamondCost(int count, LogicResourceData data)
        {
            return LogicDataTables.GetGlobals().GetResourceDiamondCost(count, data);
        }

        // LogicGamePlayUtil::getBuilderBaseTrophyGain (0x100E5A870).
        public static int GetBuilderBaseTrophyGain(int builderHallLevel, int stars, int destructionPercentage)
        {
            return LogicDataTables.GetBuilderBaseTrophiesByBHLevel(builderHallLevel).GetTrophyDelta(stars, destructionPercentage);
        }

        // LogicGamePlayUtil::getBuilderBaseAttackRewardGold (0x100E5A89C).
        public static int GetBuilderBaseAttackRewardGold(int trophies, int stars)
        {
            return LogicGamePlayUtil.GetLeagueVillage2(trophies).GetAttackGoldReward(stars);
        }

        public static LogicLeagueVillage2Data GetLeagueVillage2(int score)
        {
            LogicDataTable table = LogicDataTables.GetTable(LogicDataType.LEAGUE_VILLAGE2);

            for (int i = table.GetItemCount() - 1; i >= 0; i--)
            {
                LogicLeagueVillage2Data data = (LogicLeagueVillage2Data) table.GetItemAt(i);

                if (data.GetTrophyLimitHigh() > score && data.GetTrophyLimitLow() <= score)
                {
                    return data;
                }
            }

            return (LogicLeagueVillage2Data) table.GetItemAt(0);
        }

        /// <summary>Moves the trophies after a battle, counts it for the season and pays the league bonus. A Legend League attack has fixed trophies.</summary>
        public static void CalculateCombatScore(LogicClientAvatar attacker, LogicClientAvatar defender, int stars, bool ignoreLeague, bool revenge, int destructionPercentage,
                                                int starBonusMultiplier, bool duelMatch, bool legendLeague)
        {
            LogicGlobals globals = LogicDataTables.GetGlobals();

            int attackerScore = attacker.GetScore();
            int defenderScore = defender.GetScore();

            LogicLeagueData attackerLeagueData = attacker.GetLeagueTypeData();
            LogicLeagueData defenderLeagueData = defender.GetLeagueTypeData();

            int attackerGainCount;
            int defenderGainCount;

            if (legendLeague)
            {
                attackerGainCount = attacker.GetLevel().GetGameMode().GetConfiguration().GetLegendLeagueTrophyChange(stars, destructionPercentage);
                defenderGainCount = stars > 0 ? -attackerGainCount : 0;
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
                attacker.GetHasUnlockedStarBonus() && !attacker.IsStarBonusCooldownActive())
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

        /// <summary>The streak event raises the bonus. Part of the raise goes to its bank too.</summary>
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

        public static int GetDPSFromBurstAttack(int damage, int burstCount, int burstDelay, int attackSpeed, bool targetGroups)
        {
            int remainder = attackSpeed % 64;

            if (remainder > 0)
            {
                attackSpeed += 64 - remainder;
            }

            int time = (targetGroups ? 0 : burstDelay) + (burstCount - 1) * burstDelay + attackSpeed;

            if (time != 0)
            {
                return 1000 * damage * burstCount / (100 * time);
            }

            return 0;
        }

        /// <summary>The squared distance between the nearest points of two objects. A character is only its middle.</summary>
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

        /// <summary>The cost of a forge job with the discounts of the home. Without a level it is the cost from the data.</summary>
        public static int CalcForgeCostWithDiscounts(int cost, LogicLevel level, int tier)
        {
            LogicAvatar homeOwnerAvatar = level?.GetHomeOwnerAvatar();

            if (homeOwnerAvatar == null)
            {
                return cost;
            }

            int discount = level.GetCalendar().GetForgeDiscountConf(tier)?.GetDiscountPercentageCost() ?? 0;
            int perks = homeOwnerAvatar.GetVariableByName("PassPerkBuildingBoost") + homeOwnerAvatar.GetVariableByName("ProgressTrackEventBuildingBoost");
            int percent = LogicMath.Min((10000 - (100 - perks) * (100 - discount)) / 100, 100);

            return percent < 1 ? cost : cost - percent * cost / 100;
        }

        /// <summary>The Capital Gold for the troops that are left when the last building of a district falls.</summary>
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

            int unusedCapacity = visitorAvatar.GetUnitsTotalCapacity();
            int maxCapacity = unusedCapacity;

            for (int i = 0; i < battleLog.GetCastedUnits().Size(); i++)
            {
                maxCapacity += battleLog.GetCastedUnits()[i].GetCount() * ((LogicCombatItemData) battleLog.GetCastedUnits()[i].GetData()).GetHousingSpace();
            }

            if (level.GetState() == 2)
            {
                maxCapacity = LogicMath.Min(visitorAvatar.GetCapitalFriendlyArmyTotalCapacity(LogicCombatItemData.COMBAT_ITEM_TYPE_CHARACTER), maxCapacity);
            }

            return LogicMath.Min(LogicMath.Min(unusedCapacity + defenseBonus / 100, maxCapacity), 500) * globals.GetCapitalAttackBonusMultiplier();
        }

        /// <summary>The upgrade level of the capital has no part in the limits of its resources in this version.</summary>
        public static int GetCapitalEstateLevel(LogicAvatar avatar)
        {
            return 0;
        }

        /// <summary>A running clock tower makes the timers of the Builder Base faster.</summary>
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

        /// <summary>A builder potion and a builder consumable make the timers of the home village faster.</summary>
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

        /// <summary>The builder apprentice makes the work that he helps with faster.</summary>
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

        /// <summary>A research consumable makes the upgrades of the Laboratory faster.</summary>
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

        /// <summary>The researcher apprentice makes the upgrade that he helps with faster.</summary>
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

        /// <summary>Seconds left for the object or the data that a helper of the village works on. Crafts of the forge also need their slot.</summary>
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

                    return 0;
                default:
                    return 0;
            }
        }

        /// <summary>Seconds left for an upgrade in the Laboratory.</summary>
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

        /// <summary>The town hall level that counts the upgrades: the one of the home, or the last one of the game.</summary>
        private static int GetHallLevel(LogicLevel level, int villageType, UsedHallLevel usedHallLevel)
        {
            if (usedHallLevel == UsedHallLevel.HOME)
            {
                return level.GetTownHallLevel(villageType);
            }

            return (villageType == 1 ? LogicDataTables.GetTownHallVillage2Data() : LogicDataTables.GetTownHallData()).GetUpgradeLevelCount() - 1;
        }

        /// <summary>The upgrades that builders can still start in a village.</summary>
        public static int GetRemainingBuilderUpgrades(LogicLevel level, int villageType, UsedHallLevel usedHallLevel)
        {
            return LogicGamePlayUtil.GetRemainingBuildingUpgrades(level, villageType, usedHallLevel) +
                   LogicGamePlayUtil.GetRemainingHeroUpgrades(level, villageType, usedHallLevel) +
                   LogicGamePlayUtil.GetRemainingTrapUpgrades(level, villageType, usedHallLevel);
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
                                count += LogicSeasonalDefenseComponent.GetRemainingUpgradeCountForAllArchetypes(upgradeLevel, level);
                            }

                            // Native compares with the number of levels, which no level reaches, so the mini levels never count here.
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
                        count += LogicSeasonalDefenseComponent.GetRemainingUpgradeCountForAllArchetypes(0, level);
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
                    building.GetSeasonalDefenseComponent().GetTotalLevelForAllArchetypes(), level);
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

        /// <summary>The upgrades of the weapons that a building gets from one level to another.</summary>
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

            // Native counts all levels for a wall that is not built yet, also those that this town hall does not allow.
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

        /// <summary>v17.360.13 LogicGamePlayUtil::getOwnedSiegeMachineFromAllianceDeploymentMethod (0x100E5C494)</summary>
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