namespace Supercell.Magic.Logic.Util
{
    using Supercell.Magic.Logic.Avatar;
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.GameObject;
    using Supercell.Magic.Logic.GameObject.Component;
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Logic.Helper;
    using Supercell.Magic.Titan.Debug;
    using Supercell.Magic.Titan.Json;
    using Supercell.Magic.Titan.Math;
    using Supercell.Magic.Titan.Util;

    public static partial class LogicDebugUtil
    {
        // v17.360.13 LogicDebugUtil::loadLevel (0x100AA9BF0).
        public static void LoadDebugJSON(LogicLevel level, string json)
        {
            if (level.GetValue1296() != null)
                return;

            LogicJSONObject root = LogicJSONParser.ParseObject(json);
            if (root == null)
                return;

            var offers = level.GetOfferManager();
            bool enabled = offers.GetOffersForShopFrontPage(0) != null;
            offers.SetEnabled(false);
            level.GetVillagerApprenticeManager().ClearAllJobs();
            level.GetVillagerApprenticeManager().ResetApprentices();
            level.GetVillagerApprenticeManager().StartCooldown(0);
            level.GetMissionManager().DebugCompleteTutorial(0);
            level.GetGameListener().DebugCompleteAllTutorials();
            level.SetActiveLayout(LogicJSONHelper.GetInt(root, "active_layout", level.GetActiveLayout(0)), 0);
            level.SetActiveLayout(LogicJSONHelper.GetInt(root, "act_l2", level.GetActiveLayout(1)), 1);
            level.SetDefensiveLayout(level.GetActiveLayout(1));
            level.SetCurrentStage(0);
            level.SetMaxUnlockedStage(LogicJSONHelper.GetInt(root, "unlocked_stages", 0));
            level.ClearUnplacedBuildings();

            LogicClientAvatar avatar = level.GetPlayerAvatar();
            foreach (LogicDataType type in new[] { LogicDataType.CHARACTER, LogicDataType.SPELL })
            {
                LogicDataTable table = LogicDataTables.GetTable(type);
                for (int i = 0; i < table.GetItemCount(); i++)
                {
                    LogicCombatItemData unit = (LogicCombatItemData) table.GetItemAt(i);
                    int count = avatar.GetUnitCount(unit);
                    if (unit.GetVillageType() == 0 && count != 0)
                        avatar.CommodityCountChangeHelper(0, unit, -count);
                }
            }

            avatar.GetBuilderBaseUnitSlots().Clear();
            avatar.GetBuilderBaseChangedUnitSlots().Clear();
            LogicGameObjectManager manager = level.GetGameObjectManagerAt(0);
            int previousCastle = avatar.GetAllianceCastleLevel();
            int previousTavern = manager.GetHeroTavern()?.GetUpgradeLevel() ?? -1;
            int previousHousing = level.GetComponentManagerById(0).GetTotalMaxHousing(0);
            int previousLaboratory = manager.GetLaboratory()?.GetUpgradeLevel() ?? -1;
            int[,] production = { { -1, -1, -1, -1, -1 }, { -1, -1, -1, -1, -1 } };
            LogicDataTable heroes = LogicDataTables.GetTable(LogicDataType.HERO);

            int petShop = -1;
            int blacksmith = -1;
            int tavernLevel = -1;

            // The client clears both the old components and any units loaded with the new buildings.
            for (int pass = 0; pass < 2; pass++)
            {
                LogicArrayList<LogicGameObject> buildings = manager.GetGameObjects(LogicGameObjectType.BUILDING);
                for (int i = 0; i < buildings.Size(); i++)
                {
                    LogicBuilding building = (LogicBuilding) buildings[i];
                    LogicBuildingData data = building.GetBuildingData();
                    switch (data.GetUnitProductionType())
                    {
                        case LogicCombatItemData.COMBAT_ITEM_TYPE_CHARACTER:
                            production[pass, data.GetProducesUnitsOfType() == 2 ? 1 : 0] = manager.GetHighestBuildingLevel(data, false);
                            break;
                        case LogicCombatItemData.COMBAT_ITEM_TYPE_SPELL:
                            production[pass, data.GetProducesUnitsOfType() == 2 ? 3 : 2] = building.GetUpgradeLevel();
                            break;
                        case LogicCombatItemData.COMBAT_ITEM_TYPE_SIEGE_MACHINE:
                            production[pass, 4] = building.GetUpgradeLevel();
                            break;
                    }
                }

                foreach (LogicComponentType type in new[] { LogicComponentType.UNIT_STORAGE, LogicComponentType.BUNKER })
                {
                    LogicArrayList<LogicComponent> storage = level.GetComponentManagerById(0).GetComponents(type);
                    for (int i = 0; i < storage.Size(); i++)
                        ((LogicUnitStorageComponent) storage[i]).RemoveAllUnits();
                }

                LogicArrayList<LogicComponent> research = level.GetComponentManagerById(0).GetComponents(LogicComponentType.UNIT_UPGRADE);
                for (int i = 0; i < research.Size(); i++)
                {
                    LogicUnitUpgradeComponent upgrade = (LogicUnitUpgradeComponent) research[i];
                    if (upgrade.GetCurrentlyUpgradedUnit() != null)
                        upgrade.FinishUpgrading(false);
                }
                if (pass == 1)
                    break;

                manager.GetUnitProduction(0)?.RemoveAllUnits();
                manager.GetUnitProduction(1)?.RemoveAllUnits();
                manager.GetUnitProduction(3)?.RemoveAllUnits();
                for (int i = 0; i < heroes.GetItemCount(); i++)
                {
                    LogicHeroData hero = (LogicHeroData) heroes.GetItemAt(i);
                    if (avatar.GetHeroState(hero) == 2)
                    {
                        avatar.SetHeroState(hero, 3);
                        avatar.GetChangeListener().CommodityCountChanged(2, hero, 3);
                    }
                    if (avatar.GetHeroRegenerationSecondsLeft(hero, true) > 0)
                    {
                        avatar.SetHeroRegenerationSecondsLeft(hero, 0, true);
                        avatar.GetChangeListener().CommodityCountChanged(0, hero, 0);
                    }
                }

                avatar.SetPetShopLevel(-1);
                avatar.SetRecoveryBuildingLevel(-1);
                avatar.SetBarrackLevel(-1);
                avatar.SetDarkBarrackLevel(-1);
                avatar.SetSpellFactoryLevel(-1);
                avatar.SetDarkSpellFactoryLevel(-1);
                avatar.SetWorkshopLevel(-1);
                avatar.SetBlacksmithLevel(-1);
                avatar.SetVillage2BarrackLevel(-1);
                avatar.SetHeroTavernLevel(-1);
                for (int village = 0; village < 2; village++)
                {
                    string suffix = village == 0 ? string.Empty : "2";
                    LoadDebugJSONArray(level, root.GetJSONArray("buildings" + suffix), LogicGameObjectType.BUILDING, village);
                    LoadDebugJSONArray(level, root.GetJSONArray("obstacles" + suffix), LogicGameObjectType.OBSTACLE, village);
                    LoadDebugJSONArray(level, root.GetJSONArray("traps" + suffix), LogicGameObjectType.TRAP, village);
                    LoadDebugJSONArray(level, root.GetJSONArray("decos" + suffix), LogicGameObjectType.DECO, village);
                    LoadDebugJSONArray(level, root.GetJSONArray("heroFlags" + suffix), LogicGameObjectType.HERO_FLAG, village);
                }

                // loadLevel clears the player's production levels, then restores the four
                // building levels at offsets 376, 380, 404 and 408 on the village owner.
                LogicAvatar owner = level.GetHomeOwnerAvatar();
                petShop = manager.GetPetShop()?.GetUpgradeLevel() ?? -1;
                blacksmith = manager.GetBlacksmith()?.GetUpgradeLevel() ?? -1;
                tavernLevel = manager.GetHeroTavern()?.GetUpgradeLevel() ?? -1;
                owner.SetPetShopLevel(petShop);
                owner.SetRecoveryBuildingLevel((manager.GetFirstGameObjectByData(LogicDataTables.GetRecoveryBuildingData()) as LogicBuilding)?.GetUpgradeLevel() ?? -1);
                owner.SetBlacksmithLevel(blacksmith);
                owner.SetHeroTavernLevel(tavernLevel);

                LogicArrayList<LogicComponent> camps = level.GetComponentManagerById(1).GetComponents(LogicComponentType.VILLAGE2_UNIT);
                for (int i = 0; i < camps.Size(); i++)
                {
                    LogicVillage2UnitComponent camp = (LogicVillage2UnitComponent) camps[i];
                    camp.AssignFirstUnusedSlot(true);
                    camp.SetUnitType(null);
                }
            }

            if (avatar.GetAllianceCastleLevel() >= previousCastle)
                level.GetComponentManagerById(0).AddAvatarAllianceUnitsToCastle();
            else
            {
                avatar.ClearAllianceUnits();
                level.SetFriendlyChallengeClanCastleUnits(null);
                level.SetLegendLeagueClanCastleUnits(null);
            }

            bool clearPreset = level.GetComponentManagerById(0).GetTotalMaxHousing(0) < previousHousing ||
                               (manager.GetLaboratory()?.GetUpgradeLevel() ?? -1) < previousLaboratory;
            for (int i = 0; i < production.GetLength(1); i++)
                clearPreset |= production[1, i] < production[0, i];

            if (clearPreset)
            {
                var preset = avatar.GetPresetUnitList(1);
                for (int i = 0; i < preset.Size(); i++)
                {
                    if (preset[i].GetCount() > 0)
                        avatar.CommodityCountChangeHelper(10, preset[i].GetData(), -preset[i].GetCount());
                }
                avatar.ClearPresetUnitList(1);
            }
            manager.AddVillageObjects();
            level.GetGameObjectManagerAt(1).AddVillageObjects();

            if (tavernLevel < previousTavern)
            {
                for (int i = 0; i < heroes.GetItemCount(); i++)
                {
                    LogicHeroData hero = (LogicHeroData) heroes.GetItemAt(i);
                    if (hero.GetVillageType() != 0)
                        continue;
                    int previous = avatar.GetUnitUpgradeLevel(hero);
                    if (previous != 0)
                        avatar.CommodityCountChangeHelper(1, hero, -previous);
                    avatar.SetHeroState(hero, 0);
                    avatar.GetChangeListener().CommodityCountChanged(2, hero, 0);
                }
            }
            avatar.GetHomeVillageHeroLineUp().Clear();
            avatar.SetNumHeroSlots(0);
            LogicHeroTavernComponent tavern = manager.GetHeroTavern()?.GetHeroTavernComponent();
            if (tavern != null)
            {
                tavern.ClearAttackingLineup();
                tavern.AttemptToUnlockNewHeroes();
            }

            int assignedPets = 0;
            int unlockedHeroes = 0;
            for (int i = 0; i < heroes.GetItemCount(); i++)
            {
                LogicHeroData hero = (LogicHeroData) heroes.GetItemAt(i);
                LogicPetData pet = avatar.GetPet(hero, true);
                if (pet != null)
                {
                    if (petShop >= pet.GetRequiredLaboratoryLevel(0))
                        assignedPets++;
                    else
                    {
                        avatar.SetPet(hero, 0);
                        avatar.GetChangeListener().CommodityCountChanged(112, hero, 0);
                    }
                }

                for (int slot = 0; slot < hero.GetItemSlotCount(); slot++)
                {
                    LogicCharacterItemData equipped = avatar.GetEquippedCharacterItemInSlot(hero, slot);
                    if (equipped == null || blacksmith >= equipped.GetRequiredBlacksmithLevel(0) - 1)
                        continue;

                    avatar.SetCharacterItemEquippedCharacter(equipped, null);
                    avatar.SetCharacterItemEquippedSlot(equipped, -1);
                    avatar.GetChangeListener().CommodityCountChanged(2, equipped, 0);
                    avatar.GetChangeListener().CommodityCountChanged(3, equipped, -1);
                    avatar.GetChangeListener().Slot1168(hero, equipped, slot);
                    for (int j = 0; j < hero.GetDefaultItems().Size(); j++)
                    {
                        LogicCharacterItemData item = (LogicCharacterItemData) hero.GetDefaultItems()[j];
                        if (avatar.IsCharacterItemEquipped(item))
                            continue;

                        avatar.SetCharacterItemEquippedCharacter(item, hero);
                        avatar.SetCharacterItemEquippedSlot(item, slot);
                        avatar.GetChangeListener().CommodityCountChanged(2, item, hero.GetGlobalID());
                        avatar.GetChangeListener().CommodityCountChanged(3, item, slot);
                        avatar.GetChangeListener().Slot1160(hero, item, slot);
                        break;
                    }
                }

                int village = hero.GetVillageType();
                int current = avatar.GetUnitUpgradeLevel(hero);
                int target;
                if (tavern != null && village == 0)
                {
                    if (hero.GetRequiredHeroTavernLevel(0) > tavernLevel)
                        continue;
                    target = hero.GetMaxUpgradeLevelForHeroTavernLevel(tavernLevel);
                }
                else
                {
                    target = hero.GetMaxUpgradeLevelForTownHallLevel(level.GetTownHallLevel(village));
                    LogicArrayList<LogicGameObject> buildings = level.GetGameObjectManagerAt(village).GetGameObjects(LogicGameObjectType.BUILDING);
                    LogicBuilding altar = null;
                    for (int j = 0; j < buildings.Size(); j++)
                    {
                        if (buildings[j].GetHeroBaseComponent()?.GetHeroData() == hero)
                        {
                            altar = (LogicBuilding) buildings[j];
                            break;
                        }
                    }

                    if (altar == null || target < 0)
                    {
                        altar?.Lock();
                        if (current != 0)
                            avatar.CommodityCountChangeHelper(1, hero, -current);
                        avatar.SetHeroState(hero, 0);
                        avatar.GetChangeListener().CommodityCountChanged(2, hero, 0);
                        if (avatar.GetSelectedBuilderBaseHero() == hero)
                            avatar.SetSelectedBuilderBaseHero(null);
                        continue;
                    }
                }
                if (target != current)
                    avatar.CommodityCountChangeHelper(1, hero, target - current);
                if (village == 0 && petShop >= 0)
                    unlockedHeroes++;
            }

            foreach (LogicDataType type in new[] { LogicDataType.CHARACTER, LogicDataType.SPELL })
            {
                LogicDataTable table = LogicDataTables.GetTable(type);
                for (int i = 0; i < table.GetItemCount(); i++)
                {
                    LogicCombatItemData unit = (LogicCombatItemData) table.GetItemAt(i);
                    if (!unit.IsProductionEnabled() || unit is LogicCharacterData character && character.IsSecondaryTroop())
                        continue;

                    LogicGameObjectManager village = level.GetGameObjectManagerAt(unit.GetVillageType());
                    LogicBuilding laboratory = village.GetLaboratory();
                    int target = laboratory == null ? 0 : LogicMath.Max(0, unit.GetMaxUpgradeLevelForLaboratoryLevel(laboratory.GetUpgradeLevel()));
                    LogicBuildingData house = unit.GetProductionHouseData();
                    if (house != null && village.GetHighestBuildingLevel(house, false) < unit.GetRequiredProductionHouseLevel())
                        target = 0;

                    int current = avatar.GetUnitUpgradeLevel(unit);
                    if (current != target)
                        avatar.CommodityCountChangeHelper(1, unit, target - current);
                }
            }

            foreach (int type in new[] { LogicCombatItemData.COMBAT_ITEM_TYPE_CHARACTER, LogicCombatItemData.COMBAT_ITEM_TYPE_SPELL,
                                         LogicCombatItemData.COMBAT_ITEM_TYPE_SIEGE_MACHINE })
                level.GetGameListener().TroopCapacityChanged(level.GetComponentManagerById(0).GetTotalMaxHousing(type), type);

            LogicDataTable pets = LogicDataTables.GetTable(LogicDataType.PET);
            if (unlockedHeroes > assignedPets)
            {
                LogicArrayList<LogicPetData> available = new LogicArrayList<LogicPetData>();
                for (int i = 0; i < pets.GetItemCount(); i++)
                {
                    LogicPetData pet = (LogicPetData) pets.GetItemAt(i);
                    if (!pet.IsDeprecated() && !pet.IsSecondaryTroop() && petShop >= pet.GetRequiredLaboratoryLevel(0) && avatar.GetHeroForPet(pet) == null)
                        available.Add(pet);
                }

                // The client considers attacking heroes first, then the rest of the roster.
                LogicArrayList<LogicData> lineup = avatar.GetHomeVillageHeroLineUp();
                for (int i = 0; i < lineup.Size() + heroes.GetItemCount() && available.Size() > 0; i++)
                {
                    LogicHeroData hero = (LogicHeroData) (i < lineup.Size() ? lineup[i] : heroes.GetItemAt(i - lineup.Size()));
                    if (hero == null || avatar.GetPet(hero, true) != null ||
                        i >= lineup.Size() && (hero.GetVillageType() != 0 || avatar.GetHeroState(hero) == 0))
                        continue;

                    int[] preferred = hero.GetGlobalID() switch
                    {
                        28000000 => new[] { 73000001, 73000003, 73000004, 73000009 },
                        28000001 => new[] { 73000003, 73000004 },
                        28000002 => new[] { 73000007, 73000009, 73000002, 73000004 },
                        28000004 => new[] { 73000010, 73000008 },
                        28000006 => new[] { 73000002, 73000004 },
                        _ => System.Array.Empty<int>()
                    };

                    int chosen = 0;
                    int priority = preferred.Length;
                    for (int j = 0; j < available.Size(); j++)
                    {
                        int rank = System.Array.IndexOf(preferred, available[j].GetGlobalID());
                        if (rank >= 0 && rank < priority)
                        {
                            priority = rank;
                            chosen = j;
                        }
                    }
                    int petId = available[chosen].GetGlobalID();
                    available.Remove(chosen);
                    avatar.SetPet(hero, petId);
                    avatar.GetChangeListener().CommodityCountChanged(112, hero, petId);
                }
            }

            for (int i = 0; i < pets.GetItemCount(); i++)
            {
                LogicPetData pet = (LogicPetData) pets.GetItemAt(i);
                if (pet.IsDeprecated() || pet.IsSecondaryTroop())
                    continue;
                int target = petShop < 0 ? 0 : LogicMath.Max(0, pet.GetMaxUpgradeLevelForLaboratoryLevel(petShop));
                int current = avatar.GetUnitUpgradeLevel(pet);
                if (current != target)
                    avatar.CommodityCountChangeHelper(1, pet, target - current);
            }

            LogicDataTable equipment = LogicDataTables.GetTable(LogicDataType.CHARACTER_ITEM);
            for (int i = 0; i < equipment.GetItemCount(); i++)
            {
                LogicCharacterItemData item = (LogicCharacterItemData) equipment.GetItemAt(i);
                if (item.IsDeprecated())
                    continue;

                bool unlocked = avatar.IsCharacterItemUnlocked(item);
                int target = 0;
                if (unlocked)
                {
                    target = item.GetMaxUpgradeLevelForBlacksmithLevel(blacksmith);
                    LogicArrayList<LogicCharacterData> allowed = item.GetAllowedCharacters();
                    for (int j = 0; j < allowed.Size(); j++)
                    {
                        if (allowed[j] is LogicHeroData hero)
                            target = LogicMath.Min(target, hero.GetMigrationGearLevel(avatar.GetUnitUpgradeLevel(hero)));
                    }
                }

                int current = avatar.GetCharacterItemUpgradeLevel(item);
                if (unlocked || current != 0)
                    avatar.CommodityCountChangeHelper(1, item, target - current);
                int state = avatar.GetCharacterItemInteractionState(item);
                if (unlocked || state != 4)
                    avatar.CommodityCountChangeHelper(4, item, (unlocked ? 4 : 0) - state);
            }

            offers.SetEnabled(enabled);
            offers.RefreshStatus();
            level.GetGameListener().StageUnlocked(0);
            level.LoadingFinished();
        }

        // v17.360.13 LogicDebugUtil::loadLevelArray (0x100AA926C).
        public static void LoadDebugJSONArray(LogicLevel level, LogicJSONArray jsonArray, LogicGameObjectType gameObjectType, int villageType)
        {
            if (jsonArray == null)
                return;

            LogicGameObjectManager manager = level.GetGameObjectManagerAt(villageType);
            LogicArrayList<LogicGameObject> previous = new LogicArrayList<LogicGameObject>();
            if (gameObjectType == LogicGameObjectType.BUILDING && villageType == 0)
                previous.AddAll(manager.GetGameObjects(LogicGameObjectType.HERO_FLAG));
            previous.AddAll(manager.GetGameObjects(gameObjectType));
            for (int i = 0; i < previous.Size(); i++)
                manager.RemoveGameObject(previous[i]);

            for (int i = 0; i < jsonArray.Size(); i++)
            {
                LogicJSONObject entry = jsonArray.GetJSONObject(i);
                LogicJSONNumber dataId = entry?.GetJSONNumber("data");
                if (dataId == null || entry.GetJSONNumber("x") == null || entry.GetJSONNumber("y") == null ||
                    !(LogicDataTables.GetDataById(dataId.GetIntValue()) is LogicGameObjectData data))
                    continue;

                LogicGameObject gameObject = LogicGameObjectFactory.CreateGameObject(data, level, villageType);
                LogicBuilding building = gameObject as LogicBuilding;
                bool locked = building != null && entry.GetJSONBoolean("locked")?.IsTrue() == true &&
                              (!building.GetBuildingData().IsAllianceCastle() || !level.GetHomeOwnerAvatar().IsInAlliance());
                if (locked)
                    building.Lock();
                gameObject.Load(entry);
                if (!manager.AddGameObject(gameObject, -1))
                {
                    gameObject.Destruct();
                    continue;
                }

                LogicJSONNumber upgradeLevel = entry.GetJSONNumber("lvl");
                if (upgradeLevel != null && !locked)
                    SetBuildingUpgradeLevel(level, gameObject.GetGlobalID(), upgradeLevel.GetIntValue(), villageType);

                int weaponLevel = LogicJSONHelper.GetInt(entry, "wp_lvl", 0);
                if (!locked && weaponLevel > 0 && building?.GetComponent(LogicComponentType.WEAPON, true) is LogicWeaponComponent weapon)
                {
                    weapon.SetWeaponLevel(weaponLevel);
                    building.OnWeaponUpgradeFinished();
                    building.GetListener()?.RefreshState();
                }
            }
        }

        // v17.360.13 LogicDebugUtil::setLevel (0x100AA94E8).
        public static void SetBuildingUpgradeLevel(LogicLevel level, int gameObjectId, int upgLevel, int villageType)
        {
            LogicGameObject gameObject = level.GetGameObjectManagerAt(villageType).GetGameObjectByID(gameObjectId);
            LogicAvatar owner = level.GetHomeOwnerAvatar();
            if (gameObject is LogicTrap trap)
            {
                LogicTrapData data = trap.GetTrapData();
                upgLevel = LogicMath.Clamp(upgLevel, 0, data.GetUpgradeLevelCount() - 1);
                if (trap.IsConstructing())
                    trap.CancelConstruction();
                trap.SetUpgradeLevel(upgLevel);
                trap.RepairTrap();
                owner.XpGainHelper(LogicGamePlayUtil.TimeToExp(data.GetConstructionTime(upgLevel, level)));
                level.UpgradeCompleted(data, upgLevel, false);
                trap.GetListener()?.RefreshState();
            }
            else if (gameObject is LogicVillageObject villageObject)
            {
                villageObject.SetUpgradeLevel(LogicMath.Max(upgLevel - 1, 0));
                villageObject.SetUpgradeLevel(upgLevel);
                villageObject.GetListener()?.RefreshState();
            }
            else if (gameObject is LogicBuilding building)
            {
                LogicBuildingData data = building.GetBuildingData();
                if (building.GetGearLevel() > 0 || building.IsGearing())
                    upgLevel = LogicMath.Max(data.GetMinUpgradeLevelForGearUp(), upgLevel);
                upgLevel = LogicMath.Clamp(upgLevel, 0, data.GetUpgradeLevelCount() - 1);

                if (building.IsConstructing())
                    building.FinishConstruction(false, false);
                if (building.IsConstructingAnything())
                    building.CancelConstruction();

                building.SetMiniLevel(-1);
                int previous = building.GetUpgradeLevel();
                building.SetUpgradeLevel(upgLevel);
                level.UpgradeCompleted(data, upgLevel, false);
                owner.XpGainHelper(LogicGamePlayUtil.TimeToExp(data.GetConstructionTime(upgLevel, level, 0)));

                if (building.GetComponent(LogicComponentType.WEAPON, true) != null && data.GetDefaultWeaponMode() != null)
                {
                    for (int layout = 0; layout < LogicLevel.LAYOUT_COUNT; layout++)
                    {
                        for (int draft = 0; draft < 2; draft++)
                        {
                            int weaponId = building.GetWeaponMode(layout, draft != 0);
                            LogicWeaponData weapon = LogicDataTables.GetDataById(weaponId) as LogicWeaponData;
                            if (weapon == null)
                                continue;

                            for (int i = 0; i < data.GetUpgradeLevelCount(); i++)
                            {
                                if (data.GetUnlockedWeaponMode(i) != weapon)
                                    continue;
                                if (i > upgLevel)
                                    building.SetWeaponModeWithID(data.GetDefaultWeaponMode().GetGlobalID(), layout, draft != 0);
                                break;
                            }
                        }
                    }
                }

                LogicHeroTavernComponent tavern = building.GetHeroTavernComponent();
                if (tavern != null && previous > upgLevel)
                {
                    LogicDataTable heroes = LogicDataTables.GetTable(LogicDataType.HERO);
                    int[] levels = new int[heroes.GetItemCount()];
                    for (int i = 0; i < heroes.GetItemCount(); i++)
                    {
                        LogicHeroData hero = (LogicHeroData) heroes.GetItemAt(i);
                        if (!tavern.IsHeroUnlocked(hero))
                            continue;

                        if (tavern.IsHeroUpgrading(hero))
                            tavern.FinishUpgradingHero(hero);
                        levels[i] = tavern.GetAvatarLevelForHero(hero);
                        owner.RefreshHeroState(hero, null, false);
                        owner.CommodityCountChangeHelper(1, hero, -999);
                    }

                    building.RemoveComponent(LogicComponentType.HERO_TAVERN);
                    tavern = new LogicHeroTavernComponent(building);
                    building.AddComponent(tavern);
                    owner.GetHomeVillageHeroLineUp().Clear();
                    owner.SetNumHeroSlots(0);
                    tavern.AttemptToUnlockNewHeroes();
                    for (int i = 0; i < heroes.GetItemCount(); i++)
                    {
                        LogicHeroData hero = (LogicHeroData) heroes.GetItemAt(i);
                        if (!tavern.IsHeroUnlocked(hero))
                            continue;
                        while (tavern.GetAvatarLevelForHero(hero) < levels[i] && tavern.CanStartUpgradingHero(hero))
                        {
                            tavern.StartUpgradingHero(hero);
                            tavern.FinishUpgradingHero(hero);
                        }
                    }
                }

                building.GetListener()?.RefreshState();
                if (data.IsTownHall() || data.IsTownHallVillage2())
                    level.RefreshNewShopUnlocksTH(data.GetVillageType());
                if (data.IsTownHall())
                    level.SetNextTownHallBoostLevel(upgLevel + 1);
            }
        }

        public static void AddDebugTroopsPreset(LogicLevel level, int townHallLevel, LogicClientAvatar playerAvatar)
        {
            if (playerAvatar != null)
            {
                LogicDataTable characterTable = LogicDataTables.GetTable(LogicDataType.CHARACTER);
                LogicDataTable spellTable = LogicDataTables.GetTable(LogicDataType.SPELL);
                LogicBuildingData laboratoryData = LogicDataTables.GetBuildingByName("Laboratory", null);

                int laboratoryLevel = laboratoryData.GetMaxUpgradeLevelForTownHallLevel(townHallLevel);
                int totalHousing = LogicDebugUtil.GetTotalCharacterMaxHousing(townHallLevel, true) / 5;

                for (int i = 0; i < characterTable.GetItemCount(); i++)
                {
                    playerAvatar.SetUnitCount((LogicCharacterData) characterTable.GetItemAt(i), 0);
                }

                for (int i = 0; i < spellTable.GetItemCount(); i++)
                {
                    playerAvatar.SetUnitCount((LogicSpellData) spellTable.GetItemAt(i), 0);
                }

                for (int i = 0; i < 7; i++)
                {
                    if (i != 2 && i != 5)
                    {
                        LogicCharacterData characterData = (LogicCharacterData) characterTable.GetItemAt(i);

                        if (characterData.GetVillageType() == 0)
                        {
                            int upgradeLevel = 0;

                            for (int j = characterData.GetUpgradeLevelCount(); j >= 2; j--)
                            {
                                int requiredLaboratoryLevel = characterData.GetRequiredLaboratoryLevel(j - 1);

                                if (laboratoryLevel >= requiredLaboratoryLevel)
                                {
                                    upgradeLevel = j - 1;
                                    break;
                                }
                            }

                            playerAvatar.SetUnitCount(characterData, totalHousing / characterData.GetHousingSpace());
                            playerAvatar.SetUnitUpgradeLevel(characterData, upgradeLevel);
                        }
                    }
                }
            }
            else
            {
                Debugger.Warning("addDebugTroopsPreset: pAvatar is NULL");
            }
        }

        public static int GetTotalCharacterMaxHousing(int townHallLevel, bool includeAllianceCastle)
        {
            LogicTownhallLevelData townhallLevelData = LogicDataTables.GetTownHallLevel(townHallLevel);
            LogicDataTable table = LogicDataTables.GetTable(LogicDataType.BUILDING);

            int housingSpace = 0;

            for (int i = 0; i < table.GetItemCount(); i++)
            {
                LogicBuildingData buildingData = (LogicBuildingData) table.GetItemAt(i);

                if (includeAllianceCastle || buildingData != LogicDataTables.GetAllianceCastleData())
                {
                    int unlockedBuildingCount = townhallLevelData.GetUnlockedBuildingCount(buildingData);

                    if (unlockedBuildingCount > 0 && !buildingData.IsForgesSpells())
                        housingSpace += unlockedBuildingCount * buildingData.GetCombatStorageCapacity(
                            buildingData.GetMaxUpgradeLevelForTownHallLevel(townHallLevel), buildingData.GetName() == "SiegeWorkshop" ? 3 : 0);
                }
            }

            return housingSpace;
        }
    }
}