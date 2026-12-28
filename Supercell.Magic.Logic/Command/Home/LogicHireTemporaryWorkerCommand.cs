namespace Supercell.Magic.Logic.Command.Home
{
    using Supercell.Magic.Logic.Avatar;
    using Supercell.Magic.Logic.Calendar;
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.GameObject;
    using Supercell.Magic.Logic.GameObject.Component;
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Logic.Util;
    using Supercell.Magic.Logic.Worker;
    using Supercell.Magic.Titan.DataStream;
    using Supercell.Magic.Titan.Debug;
    using Supercell.Magic.Titan.Util;

    /// <summary>The player hires a goblin builder for one job, which starts at once.</summary>
    public sealed class LogicHireTemporaryWorkerCommand : LogicCommand
    {
        private LogicCommand m_command;

        public override void Decode(ByteStream stream)
        {
            base.Decode(stream);

            this.m_command = stream.ReadBoolean() ? LogicCommandManager.DecodeCommand(stream) : null;
        }

        public override void Encode(ChecksumEncoder encoder)
        {
            base.Encode(encoder);

            encoder.WriteBoolean(this.m_command != null);

            if (this.m_command != null)
            {
                LogicCommandManager.EncodeCommand(encoder, this.m_command);
            }
        }

        public override LogicCommandType GetCommandType()
        {
            return LogicCommandType.HIRE_TEMPORARY_WORKER;
        }

        public override int Execute(LogicLevel level)
        {
            // v17.360.13 LogicHireTemporaryWorkerCommand::execute (0x100881794)
            if (this.m_command == null)
            {
                return -1;
            }

            LogicWorkerManager workerManager = level.GetWorkerManagerById(level.GetVillageType());

            if (workerManager == null)
            {
                return -2;
            }

            if (workerManager.GetTemporaryWorkers() >= workerManager.GetTemporaryWorkersUnlocked())
            {
                return -3;
            }

            if (workerManager.IsWorkerFreeByType(-1))
            {
                return -4;
            }

            LogicArrayList<int> targets = new LogicArrayList<int>();
            LogicArrayList<int> costs = new LogicArrayList<int>();
            LogicArrayList<int> levels = new LogicArrayList<int>();

            LogicHireTemporaryWorkerCommand.PopulatePurchaseDataFromCommand(this.m_command, level, targets, costs, levels);

            if (targets.Size() == 0)
            {
                return -5;
            }

            if (targets.Size() != costs.Size() || targets.Size() != levels.Size())
            {
                return -6;
            }

            int totalCost = 0;

            for (int i = 0; i < costs.Size(); i++)
            {
                totalCost += costs[i];
            }

            if (totalCost < 1)
            {
                return -7;
            }

            LogicClientAvatar playerAvatar = level.GetPlayerAvatar();

            if (!playerAvatar.HasEnoughDiamonds(totalCost, true, level))
            {
                return -8;
            }

            workerManager.AddTemporaryWorker();

            int result = this.m_command.Execute(level);

            if (result != 0)
            {
                workerManager.RemoveTemporaryWorker();
                Debugger.Warning($"Chained command failed. CommandType:{(int) this.m_command.GetCommandType()} ErrorCode:{result}");
                return -9;
            }

            playerAvatar.UseDiamonds(totalCost);

            for (int i = 0; i < targets.Size(); i++)
            {
                playerAvatar.GetChangeListener().DiamondPurchaseMade(28, targets[i], levels[i], costs[i], level.GetVillageType());
            }

            return 0;
        }

        /// <summary>What the goblin builder will work at, for how many gems and to which level. A job without a price adds nothing.</summary>
        private static void PopulatePurchaseDataFromCommand(LogicCommand command, LogicLevel level, LogicArrayList<int> targets, LogicArrayList<int> costs, LogicArrayList<int> levels)
        {
            // v17.360.13 LogicHireTemporaryWorkerCommand::populatePurchaseDataFromCommand (0x100881AA0)
            LogicGameObjectManager gameObjectManager = level.GetGameObjectManager();
            LogicData target = null;
            int time = 0;
            int targetLevel = 0;

            switch (command)
            {
                case LogicClearObstacleCommand clearObstacleCommand:
                    if (gameObjectManager.GetGameObjectByID(clearObstacleCommand.GetGameObjectId()) is LogicObstacle obstacle)
                    {
                        target = obstacle.GetObstacleData();
                        time = obstacle.GetTotalClearingTime();
                    }

                    break;

                case LogicUpgradeHeroCommand upgradeHeroCommand:
                    if (upgradeHeroCommand.GetHeroData() != null)
                    {
                        LogicHeroTavernComponent heroTavernComponent = gameObjectManager.GetHeroTavern()?.GetHeroTavernComponent();

                        if (heroTavernComponent != null)
                        {
                            target = upgradeHeroCommand.GetHeroData();
                            time = upgradeHeroCommand.GetCostType() == 2 ? 0 : heroTavernComponent.GetTotalSecondsForNextHeroUpgrade(upgradeHeroCommand.GetHeroData());
                            targetLevel = heroTavernComponent.GetAvatarLevelForHero(upgradeHeroCommand.GetHeroData()) + 1;
                        }
                    }
                    else if (gameObjectManager.GetGameObjectByID(upgradeHeroCommand.GetGameObjectId()) is LogicBuilding heroBase && heroBase.GetHeroBaseComponent() != null)
                    {
                        target = heroBase.GetBuildingData();
                        time = upgradeHeroCommand.GetCostType() == 2 ? 0 : heroBase.GetHeroBaseComponent().GetTotalSeconds();
                        targetLevel = heroBase.GetUpgradeLevel() + 1;
                    }

                    break;

                case LogicUnlockBuildingCommand unlockBuildingCommand:
                    if (gameObjectManager.GetGameObjectByID(unlockBuildingCommand.GetGameObjectId()) is LogicBuilding lockedBuilding)
                    {
                        target = lockedBuilding.GetBuildingData();
                        time = lockedBuilding.GetBuildingData().GetConstructionTime(0, level, 0);
                    }

                    break;

                case LogicUpgradeSeasonalDefenseModuleCommand upgradeModuleCommand:
                    LogicGameObject seasonalDefense = gameObjectManager.GetGameObjectByID(upgradeModuleCommand.GetGameObjectId());
                    LogicSeasonalDefenseModuleData moduleData = upgradeModuleCommand.GetModuleData();
                    int nextModuleLevel = moduleData != null ? seasonalDefense?.GetSeasonalDefenseComponent()?.GetModuleNextLevel(moduleData) ?? -1 : -1;

                    if (nextModuleLevel != -1)
                    {
                        target = moduleData;
                        time = upgradeModuleCommand.GetCostType() == 2
                            ? 0
                            : LogicGamePlayUtil.CalcBuildingTimeWithDiscounts(moduleData.GetBuildTime(nextModuleLevel), level, seasonalDefense.GetData(), nextModuleLevel);
                        targetLevel = nextModuleLevel;
                    }

                    break;

                case LogicUpgradeMiniLevelCommand upgradeMiniLevelCommand:
                    if (gameObjectManager.GetGameObjectByID(upgradeMiniLevelCommand.GetGameObjectId()) is LogicBuilding miniLevelBuilding && miniLevelBuilding.HasVisibleMiniLevelUpgrades())
                    {
                        target = miniLevelBuilding.GetBuildingData().GetMiniLevelData();
                        time = upgradeMiniLevelCommand.GetCostType() == 2 ? 0 : miniLevelBuilding.GetTotalConstructionTime(true);
                        targetLevel = miniLevelBuilding.GetMiniLevel() + 1;
                    }

                    break;

                case LogicUpgradeBuildingCommand upgradeBuildingCommand:
                    LogicGameObject gameObject = gameObjectManager.GetGameObjectByID(upgradeBuildingCommand.GetGameObjectId());

                    if (gameObject is LogicBuilding building)
                    {
                        target = building.GetBuildingData();
                        time = upgradeBuildingCommand.GetCostType() == 2 ? 0 : building.GetTotalConstructionTime(true);
                        targetLevel = building.GetUpgradeLevel() + 1;
                    }
                    else if (gameObject is LogicTrap trap && !trap.IsMaxUpgradeLevel())
                    {
                        target = trap.GetTrapData();
                        time = upgradeBuildingCommand.GetCostType() == 2 ? 0 : trap.GetTrapData().GetConstructionTime(trap.GetUpgradeLevel() + 1, level);
                        targetLevel = trap.GetUpgradeLevel() + 1;
                    }
                    else if (gameObject is LogicVillageObject villageObject && villageObject.GetUpgradeLevel() + 1 < villageObject.GetVillageObjectData().GetUpgradeLevelCount())
                    {
                        target = villageObject.GetVillageObjectData();
                        time = villageObject.GetVillageObjectData().GetBuildTime(villageObject.GetUpgradeLevel() + 1);
                        targetLevel = villageObject.GetUpgradeLevel() + 1;
                    }

                    break;

                case LogicUpgradeMultipleBuildingsCommand upgradeMultipleBuildingsCommand:
                    LogicArrayList<int> gameObjectIds = upgradeMultipleBuildingsCommand.GetGameObjectIds();

                    for (int i = 0; i < gameObjectIds.Size(); i++)
                    {
                        if (gameObjectManager.GetGameObjectByID(gameObjectIds[i]) is LogicBuilding wall && wall.CanUpgrade(false))
                        {
                            int nextLevel = wall.GetUpgradeLevel() + 1;

                            // Only a limited number of buildings can have some levels. Those are never upgraded together.
                            if (nextLevel < wall.GetBuildingData().GetUpgradeLevelCount() && wall.GetBuildingData().GetAmountCanBeUpgraded(nextLevel) == 0)
                            {
                                targets.Add(wall.GetBuildingData().GetGlobalID());
                                costs.Add(LogicHireTemporaryWorkerCommand.GetCostFromTime(wall.GetTotalConstructionTime(true), level));
                                levels.Add(nextLevel);
                            }
                        }
                    }

                    break;

                case LogicUpgradeBuildingWithUpgradeTasksCommand upgradeWithTasksCommand:
                    if (gameObjectManager.GetGameObjectByID(upgradeWithTasksCommand.GetGameObjectId()) is LogicBuilding taskBuilding)
                    {
                        target = taskBuilding.GetBuildingData();
                        time = taskBuilding.GetTotalConstructionTime(true);
                        targetLevel = taskBuilding.GetUpgradeLevel() + 1;
                    }

                    break;

                case LogicStartForgeCommand startForgeCommand:
                    LogicForgeData forgeData = startForgeCommand.GetForgeData();

                    if (forgeData != null)
                    {
                        target = forgeData;
                        time = forgeData.GetCraftingTime(forgeData.GetTier(level), level);
                    }

                    break;

                case LogicUpgradeWeaponCommand upgradeWeaponCommand:
                    LogicWeaponComponent weaponComponent = (gameObjectManager.GetGameObjectByID(upgradeWeaponCommand.GetGameObjectId()) as LogicBuilding)?.GetWeaponComponent();

                    if (weaponComponent != null && weaponComponent.GetWeaponLevel() + 1 < weaponComponent.GetWeaponData().GetUpgradeLevelCount())
                    {
                        LogicWeaponData weaponData = weaponComponent.GetWeaponData();

                        target = weaponData;
                        targetLevel = weaponComponent.GetWeaponLevel() + 1;
                        time = upgradeWeaponCommand.GetCostType() == 2 ? 0 : weaponData.GetComponentData(targetLevel).GetUpgradeTime(level, weaponData, targetLevel);
                    }

                    break;

                case LogicBuyBuildingCommand buyBuildingCommand:
                    target = buyBuildingCommand.GetBuildingData();
                    time = buyBuildingCommand.GetBuildingData()?.GetConstructionTime(0, level, 0) ?? 0;
                    break;

                case LogicMergeBuildingCommand mergeBuildingCommand:
                    target = mergeBuildingCommand.GetBuildingData();
                    time = mergeBuildingCommand.GetBuildingData()?.GetConstructionTime(0, level, 0) ?? 0;
                    break;
            }

            if (target != null)
            {
                targets.Add(target.GetGlobalID());
                costs.Add(LogicHireTemporaryWorkerCommand.GetCostFromTime(time, level));
                levels.Add(targetLevel);
            }
        }

        private static int GetCostFromTime(int time, LogicLevel level)
        {
            // v17.360.13 LogicHireTemporaryWorkerCommand::getCostFromTime (0x1008839DC)
            LogicCalendarEventTemporaryWorker calendarEvent =
                (LogicCalendarEventTemporaryWorker) level.GetCalendar().GetFirstActiveCalendarEventOfType(LogicCalendarEventTemporaryWorker.EVENT_TYPE);

            return calendarEvent != null ? calendarEvent.GetCost(time) : 0;
        }
    }
}
