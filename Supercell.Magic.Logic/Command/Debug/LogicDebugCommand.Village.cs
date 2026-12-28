namespace Supercell.Magic.Logic.Command.Debug
{
    using Supercell.Magic.Logic.Avatar;
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.GameObject;
    using Supercell.Magic.Logic.GameObject.Component;
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Logic.Util;
    using Supercell.Magic.Titan.Math;
    using Supercell.Magic.Titan.Util;

    public sealed partial class LogicDebugCommand
    {
        // v17.360.13 LogicDebugCommand::addTombstones (0x10096E4DC).
        private static void AddTombstones(LogicLevel level, LogicObstacleData data, int count)
        {
            if (count < 1 || !data.IsTombstone() || level.GetValue1296() != null || level.GetVillageType() != 0 || data.GetVillageType() != 0)
                return;

            LogicRandom random = new LogicRandom(level.GetLogicTime().GetTick());
            int[] tiles = new int[50 * 50];
            for (int i = 0; i < tiles.Length; i++)
                tiles[i] = i;

            for (int i = tiles.Length - 1; i > 0; i--)
            {
                int j = random.Rand(i + 1);
                (tiles[i], tiles[j]) = (tiles[j], tiles[i]);
            }

            foreach (int index in tiles)
            {
                int x = index % 50;
                int y = index / 50;
                LogicTile tile = level.GetTileMap(0).GetTile(x, y);
                if (!LogicCharacter.TileOkForTombstone(tile))
                    continue;

                LogicObstacle obstacle = LogicCharacter.GetTombstoneFromTile(tile);
                if (obstacle != null)
                {
                    obstacle.SetValue312(obstacle.GetValue312() + 1);
                    obstacle.GetListener()?.RefreshState();
                }
                else
                {
                    if (!level.CanAddTombstone(false))
                        continue;
                    obstacle = (LogicObstacle) LogicGameObjectFactory.CreateGameObject(data, level, 0);
                    obstacle.SetInitialPosition(x << 9, y << 9);
                    obstacle.SetValue312(obstacle.GetValue312() + 1);
                    level.GetGameObjectManager().AddGameObject(obstacle, -1);
                }
                if (--count == 0)
                    break;
            }
        }

        // v17.360.13 LogicDebugCommand::debugSetWallsLevel (0x10096DBB8).
        private static void DebugSetWallsLevel(LogicLevel level, int delta)
        {
            LogicArrayList<LogicGameObject> buildings = level.GetGameObjectManager().GetGameObjects(LogicGameObjectType.BUILDING);
            for (int i = 0; i < buildings.Size(); i++)
            {
                LogicBuilding building = (LogicBuilding) buildings[i];
                if (building.IsWall())
                {
                    int target = LogicMath.Clamp(building.GetUpgradeLevel() + delta, 0, building.GetBuildingData().GetUpgradeLevelCount() - 1);
                    LogicDebugUtil.SetBuildingUpgradeLevel(level, building.GetGlobalID(), target, level.GetVillageType());
                }
            }
        }

        private static void MaxUpgradeLevelsForTH(LogicLevel level)
        {
            // v17.360.13 LogicDebugCommand::maxUpgradeLevelsForTH (0x10096D384)
            LogicGameObjectManager gameObjectManager = level.GetGameObjectManager();
            LogicArrayList<LogicGameObject> buildings = gameObjectManager.GetGameObjects(LogicGameObjectType.BUILDING);
            LogicArrayList<LogicGameObject> traps = gameObjectManager.GetGameObjects(LogicGameObjectType.TRAP);
            LogicArrayList<LogicGameObject> ruins = gameObjectManager.GetGameObjects(LogicGameObjectType.COMPOUND_BUILDING);

            int townHallLevel = gameObjectManager.GetTownHall()?.GetUpgradeLevel() ?? 1;

            for (int i = 0; i < ruins.Size(); i++)
            {
                LogicCompoundBuilding ruin = (LogicCompoundBuilding) ruins[i];

                if (ruin.GetCompoundBuildingData().GetRequiredHallLevel() <= townHallLevel)
                {
                    ruin.FinishRepair();
                }
            }

            for (int i = 0; i < buildings.Size(); i++)
            {
                LogicBuilding building = (LogicBuilding) buildings[i];
                LogicBuildingData data = building.GetBuildingData();

                bool changed = false;
                if (!data.IsTownHall() && (!data.IsTownHallVillage2() || data.IsOutpost()) && !data.HasUpgradeTasks())
                {
                    if (building.IsLocked())
                    {
                        if (!building.CanUnlock(false))
                        {
                            continue;
                        }

                        building.StartConstructing(false);
                    }

                    int maxLevel = LogicMath.Max(data.GetMaxUpgradeLevelForTownHallLevel(townHallLevel), 0);
                    if (level.GetValue1296()?.GetInstanceID() == 0 && data is LogicCapitalBuildingData capitalBuilding)
                    {
                        maxLevel = 0;
                        while (maxLevel + 1 < data.GetUpgradeLevelCount() && townHallLevel >= capitalBuilding.GetRequiredCapitalHallLevel(maxLevel + 1))
                            maxLevel++;
                    }
                    changed = LogicDebugCommand.MaxBuildingLevel(gameObjectManager, building, maxLevel);
                }

                changed |= LogicDebugCommand.MaxComponentLevels(building);
                if (changed)
                    building.GetListener()?.RefreshState();
            }

            for (int i = 0; i < traps.Size(); i++)
            {
                LogicTrap trap = (LogicTrap) traps[i];

                if (trap.IsConstructing())
                {
                    trap.FinishConstruction(false);
                }

                LogicTrapData data = trap.GetTrapData();
                int maxLevel = LogicMath.Max(data.GetMaxUpgradeLevelForTownHallLevel(townHallLevel), 0);
                if (level.GetValue1296()?.GetInstanceID() == 0 && data is LogicCapitalTrapData capitalTrap)
                {
                    maxLevel = 0;
                    while (maxLevel + 1 < data.GetUpgradeLevelCount() && townHallLevel >= capitalTrap.GetRequiredCapitalHallLevel(maxLevel + 1))
                        maxLevel++;
                }

                trap.SetUpgradeLevel(maxLevel);
                trap.RepairTrap();
                trap.GetListener()?.RefreshState();
            }

            UpgradeAll(level, level.GetPlayerAvatar());
            if (level.GetVillageType() == 1)
                gameObjectManager.RefreshArmyCampSize();
            LogicDebugCommand.SetAllCharacterItemLevels(level, true);
            level.GetUpgradeTaskManager().RefreshProgress(null);
        }

        private static void SetAllCharacterItemLevels(LogicLevel level, bool max)
        {
            // v17.360.13 LogicDebugCommand::setAllCharacterItemLevels (0x10096E0EC).
            LogicClientAvatar playerAvatar = level.GetPlayerAvatar();
            LogicDataTable itemTable = LogicDataTables.GetTable(LogicDataType.CHARACTER_ITEM);

            for (int i = 0; i < itemTable.GetItemCount(); i++)
            {
                LogicCharacterItemData itemData = (LogicCharacterItemData) itemTable.GetItemAt(i);
                int upgradeLevel = max ? itemData.GetMaxUpgradeLevelForBlacksmithLevel(playerAvatar.GetBlacksmithLevel()) : 0;

                playerAvatar.CommodityCountChangeHelper(1, itemData, upgradeLevel - playerAvatar.GetCharacterItemUpgradeLevel(itemData));
            }
        }

        private static void ChangeAllCharacterItemLevels(LogicLevel level, int delta)
        {
            LogicDataTable table = LogicDataTables.GetTable(LogicDataType.CHARACTER_ITEM);
            for (int i = 0; i < table.GetItemCount(); i++)
                level.GetPlayerAvatar().CommodityCountChangeHelper(1, table.GetItemAt(i), delta);
        }

        private static void SetAllCharacterItemInteractionStates(LogicLevel level, int state)
        {
            LogicClientAvatar avatar = level.GetPlayerAvatar();
            LogicDataTable table = LogicDataTables.GetTable(LogicDataType.CHARACTER_ITEM);
            for (int i = 0; i < table.GetItemCount(); i++)
            {
                LogicCharacterItemData item = (LogicCharacterItemData) table.GetItemAt(i);
                int current = avatar.GetCharacterItemInteractionState(item);
                if (current != state)
                    avatar.CommodityCountChangeHelper(4, item, state - current);
            }
        }

        private static bool MaxBuildingLevel(LogicGameObjectManager gameObjectManager, LogicBuilding building, int maxLevel)
        {
            if (building.IsConstructing())
            {
                building.FinishConstruction(false, true);
            }

            if (maxLevel > 0 && building.GetBuildingData().GetAmountCanBeUpgraded(maxLevel) != 0)
            {
                building.SetUpgradeLevel(maxLevel - 1);

                if (gameObjectManager.GetAvailableBuildingUpgradeCount(building) < 1)
                {
                    maxLevel -= 1;
                }
            }

            bool changed = maxLevel > building.GetUpgradeLevel();
            if (changed)
            {
                building.SetUpgradeLevel(maxLevel);
            }

            int oldMiniLevel = building.GetMiniLevel();
            while (building.CanUpgradeMiniLevel())
                building.SetMiniLevel(building.GetMiniLevel() + 1);
            if (building.GetMiniLevel() != oldMiniLevel)
            {
                building.SetUpgradeLevel(building.GetUpgradeLevel());
                changed = true;
            }
            return changed;
        }

        private static bool MaxComponentLevels(LogicBuilding building)
        {
            bool changed = false;
            LogicWeaponComponent weaponComponent = building.GetWeaponComponent();
            LogicSeasonalDefenseComponent seasonalDefenseComponent = building.GetSeasonalDefenseComponent();
            LogicHeroTavernComponent heroTavernComponent = building.GetHeroTavernComponent();

            if (weaponComponent != null)
            {
                if (weaponComponent.IsUpgrading())
                    weaponComponent.FinishUpgrade(false, true);

                if (!weaponComponent.IsMaxUpgradeLevel())
                {
                    weaponComponent.SetWeaponLevel(weaponComponent.GetWeaponData().GetUpgradeLevelCount() - 1);
                    building.OnWeaponUpgradeFinished();
                    changed = true;
                }
            }

            if (seasonalDefenseComponent != null)
            {
                changed |= LogicDebugCommand.MaxModuleLevels(seasonalDefenseComponent);
            }

            if (heroTavernComponent != null)
            {
                heroTavernComponent.AttemptToUnlockNewHeroes();
                LogicDebugCommand.MaxHeroLevels(heroTavernComponent);
            }
            return changed;
        }

        private static bool MaxModuleLevels(LogicSeasonalDefenseComponent seasonalDefenseComponent)
        {
            bool changed = false;
            // Finish the active upgrade before starting another on the same defense.
            LogicArrayList<LogicSeasonalDefenseArchetype> archetypes = seasonalDefenseComponent.m_archetypes;
            for (int group = 0; group < archetypes.Size(); group++)
            {
                LogicArrayList<LogicSeasonalDefenseModule> modules = archetypes[group].GetModules();
                for (int i = 0; i < modules.Size(); i++)
                {
                    if (modules[i].IsUpgrading())
                    {
                        seasonalDefenseComponent.FinishUpgrading(modules[i].GetData(), false);
                        changed = true;
                    }
                }

                for (int i = 0; i < modules.Size(); i++)
                {
                    LogicSeasonalDefenseModuleData data = modules[i].GetData();
                    while (seasonalDefenseComponent.CanStartUpgradingModule(data))
                    {
                        seasonalDefenseComponent.StartUpgrading(data);
                        seasonalDefenseComponent.FinishUpgrading(data, false);
                        changed = true;
                    }
                }
            }
            return changed;
        }

        private static void MaxHeroLevels(LogicHeroTavernComponent heroTavernComponent)
        {
            for (int i = 0; i < heroTavernComponent.m_heroes.Size(); i++)
            {
                LogicHeroData hero = heroTavernComponent.m_heroes[i];
                if (heroTavernComponent.IsHeroUpgrading(hero))
                    heroTavernComponent.FinishUpgradingHero(hero);

                while (heroTavernComponent.CanStartUpgradingHero(hero))
                {
                    heroTavernComponent.StartUpgradingHero(hero);
                    heroTavernComponent.FinishUpgradingHero(hero);
                }
            }
        }

        // v17.360.13 LogicDebugCommand::upgradeAll (0x10096F2A0).
        private static void UpgradeAll(LogicLevel level, LogicClientAvatar avatar)
        {
            int village = level.GetVillageType();
            LogicGameObjectManager manager = level.GetGameObjectManager();
            LogicUnitUpgradeComponent laboratory = manager.GetLaboratory()?.GetUnitUpgradeComponent();
            LogicUnitUpgradeComponent petShop = manager.GetPetShop()?.GetUnitUpgradeComponent();
            if (laboratory != null)
            {
                if (laboratory.GetCurrentlyUpgradedUnit() != null)
                    laboratory.CancelUpgrade();

                foreach (LogicDataType type in new[] { LogicDataType.CHARACTER, LogicDataType.SPELL })
                {
                    LogicDataTable table = LogicDataTables.GetTable(type);
                    for (int i = 0; i < table.GetItemCount(); i++)
                    {
                        LogicCombatItemData unit = (LogicCombatItemData) table.GetItemAt(i);
                        if (unit.GetVillageType() != village || unit is LogicCharacterData character && character.IsSecondaryTroop() || unit.UseUpgradeLevelByTownHall())
                            continue;

                        while (laboratory.GetUpgradeSlot().CanUpgrade(unit))
                        {
                            if (avatar.CommodityCountChangeHelper(1, unit, 1) == 0)
                                break;
                        }
                    }
                }
            }

            if (village == 0)
            {
                LogicArrayList<LogicComponent> altars = level.GetComponentManager().GetComponents(LogicComponentType.HERO_BASE);
                for (int i = 0; i < altars.Size(); i++)
                {
                    LogicHeroBaseComponent altar = (LogicHeroBaseComponent) altars[i];
                    if (altar.IsUpgrading())
                        altar.CancelUpgrade();
                    while (altar.CanStartUpgrading(false))
                    {
                        if (avatar.CommodityCountChangeHelper(1, altar.GetHeroData(), 1) == 0)
                            break;
                    }
                }
            }
            else
            {
                LogicArrayList<LogicComponent> taverns = level.GetComponentManager().GetComponents(LogicComponentType.HERO_TAVERN);
                LogicDataTable heroes = LogicDataTables.GetTable(LogicDataType.HERO);
                for (int i = 0; i < taverns.Size(); i++)
                {
                    LogicHeroTavernComponent tavern = (LogicHeroTavernComponent) taverns[i];
                    for (int j = 0; j < heroes.GetItemCount(); j++)
                    {
                        LogicHeroData hero = (LogicHeroData) heroes.GetItemAt(j);
                        if (tavern.IsHeroUpgrading(hero))
                            tavern.CancelHeroUpgrade(hero);
                        while (tavern.CanStartUpgradingHero(hero))
                        {
                            if (avatar.CommodityCountChangeHelper(1, hero, 1) == 0)
                                break;
                        }
                    }
                }
            }

            if (petShop != null)
            {
                if (petShop.GetCurrentlyUpgradedUnit() != null)
                    petShop.CancelUpgrade();

                LogicDataTable pets = LogicDataTables.GetTable(LogicDataType.PET);
                for (int i = 0; i < pets.GetItemCount(); i++)
                {
                    LogicPetData pet = (LogicPetData) pets.GetItemAt(i);
                    if (pet.IsSecondaryTroop() || pet.IsDeprecated() || pet.IsEnableByCalendar() || pet.GetVillageType() != village)
                        continue;

                    while (petShop.GetUpgradeSlot().CanUpgrade(pet))
                    {
                        if (avatar.CommodityCountChangeHelper(1, pet, 1) == 0)
                            break;
                    }
                }
            }
        }
    }
}
