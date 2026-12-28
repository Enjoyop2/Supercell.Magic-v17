namespace Supercell.Magic.Logic.Command.Debug
{
    using Supercell.Magic.Logic.Avatar;
    using Supercell.Magic.Logic.Calendar;
    using Supercell.Magic.Logic.Command.Battle;
    using Supercell.Magic.Logic.Command.Home;
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.GameObject;
    using Supercell.Magic.Logic.GameObject.Component;
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Logic.Mode;
    using Supercell.Magic.Logic.Unit;
    using LogicArmySlotType = Supercell.Magic.Logic.Unit.LogicArmySlotType;
    using Supercell.Magic.Logic.Util;
    using Supercell.Magic.Titan.DataStream;
    using Supercell.Magic.Titan.Debug;
    using Supercell.Magic.Titan.Json;
    using Supercell.Magic.Titan.Math;
    using Supercell.Magic.Titan.Util;

    public sealed partial class LogicDebugCommand
    {
        // LogicDebugCommand::addUnits (0x10096967c). Builder Base camps store the unit in a slot, not a count.
        public static void AddUnits(LogicLevel level, int unitCount, int spellCount, bool requireDonation)
        {
            LogicClientAvatar avatar = level.GetPlayerAvatar();
            LogicCalendar calendar = level.GetCalendar();
            bool capital = level.GetValue1296() != null;
            LogicDataTable characters = LogicDataTables.GetTable(capital ? LogicDataType.CAPITAL_CHARACTER : LogicDataType.CHARACTER);

            if (level.GetVillageType() == 1)
            {
                LogicRandom random = new LogicRandom(avatar.GetId().GetLowerInt());
                avatar.SetupBuilderBaseHeroSlot(calendar);
                LogicArrayList<LogicCharacterData> unlocked = new LogicArrayList<LogicCharacterData>();
                for (int i = 0; i < characters.GetItemCount(); i++)
                {
                    LogicCharacterData data = (LogicCharacterData) characters.GetItemAt(i);
                    if (data.GetVillageType() == 1 && !data.IsSecondaryTroop() && calendar.IsProductionEnabled(data) &&
                        data.IsUnlockedForProductionHouseLevel(level.GetGameObjectManager().GetHighestBuildingLevel(data.GetProductionHouseData()), level))
                    {
                        unlocked.Add(data);
                    }
                }

                if (unlocked.Size() > 0)
                {
                    LogicArrayList<LogicComponent> camps = level.GetComponentManagerById(1).GetComponents(LogicComponentType.VILLAGE2_UNIT);
                    for (int i = 0; i < camps.Size(); i++)
                    {
                        if (camps[i] is LogicVillage2UnitComponent camp)
                            camp.SetUnitType(unlocked[random.Rand(unlocked.Size())]);
                    }
                    level.GetGameListener()?.BuilderBaseUnitsChanged();
                }
                return;
            }

            for (int i = 0; i < characters.GetItemCount(); i++)
            {
                LogicCharacterData data = (LogicCharacterData) characters.GetItemAt(i);
                if (data.IsSecondaryTroop() || !calendar.IsProductionEnabled(data) || data.GetVillageType() != level.GetVillageType() ||
                    requireDonation && (!data.CanBeDonated() || level.GetVillageType() != 0) ||
                    data.IsEnabledBySuperLicence() && LogicSuperLicenceData.FindLicenceGivingItem(data)?.IsEnabled(calendar) != true)
                    continue;

                avatar.SetCommodityCount(0, data, unitCount);
                avatar.GetChangeListener().CommodityCountChanged(0, data, unitCount);
                level.GetGameListener().DebugUnitsAdded();
            }

            LogicDataTable spells = LogicDataTables.GetTable(capital ? LogicDataType.CAPITAL_SPELL : LogicDataType.SPELL);
            for (int i = 0; i < spells.GetItemCount(); i++)
            {
                LogicSpellData data = (LogicSpellData) spells.GetItemAt(i);
                if (calendar.IsProductionEnabled(data) && level.GetVillageType() == 0)
                {
                    int count = data.GetRecallHousing(0) > 0 ? 10 : spellCount;
                    avatar.SetCommodityCount(0, data, count);
                    avatar.GetChangeListener().CommodityCountChanged(0, data, count);
                    level.GetGameListener().DebugUnitsAdded();
                }
            }
        }

        // LogicDebugCommand::removeUnits (0x10096ce40)
        private static void RemoveUnits(LogicLevel level)
        {
            LogicClientAvatar avatar = level.GetPlayerAvatar();
            if (level.GetVillageType() == 1)
            {
                avatar.GetBuilderBaseUnitSlots().Clear();
                LogicArrayList<LogicComponent> camps = level.GetComponentManagerById(1).GetComponents(LogicComponentType.VILLAGE2_UNIT);
                for (int i = 0; i < camps.Size(); i++)
                {
                    if (camps[i] is LogicVillage2UnitComponent camp)
                    {
                        camp.SetUnitType(null);
                        camp.GetParentListener()?.ExtraCharacterRemoveAll();
                    }
                }
                level.GetGameListener().BuilderBaseUnitsChanged();
                return;
            }

            foreach (int type in new[] { LogicCombatItemData.COMBAT_ITEM_TYPE_CHARACTER, LogicCombatItemData.COMBAT_ITEM_TYPE_SPELL,
                                        LogicCombatItemData.COMBAT_ITEM_TYPE_SIEGE_MACHINE })
            {
                LogicArrayList<LogicDataSlot> slots = avatar.GetCombatItemCount(type);
                for (int i = 0; i < slots.Size(); i++)
                {
                    LogicCombatItemData data = (LogicCombatItemData) slots[i].GetData();
                    if (data.GetVillageType() == level.GetVillageType())
                        avatar.CommodityCountChangeHelper(0, data, -slots[i].GetCount());
                }
                level.GetGameObjectManager().GetUnitProduction(type)?.RemoveAllUnits();
            }

            level.GetComponentManager().DivideAvatarUnitsToStorages(level.GetVillageType());
            level.GetGameListener().DebugUnitsAdded();
        }

        // LogicDebugCommand::setUnitLevels (0x10096d0c0). This action includes both villages.
        private static void SetUnitLevels(LogicLevel level, bool max)
        {
            LogicClientAvatar avatar = level.GetPlayerAvatar();
            foreach (LogicDataType type in new[] { LogicDataType.CHARACTER, LogicDataType.SPELL, LogicDataType.PET })
            {
                LogicDataTable table = LogicDataTables.GetTable(type);
                for (int i = 0; i < table.GetItemCount(); i++)
                {
                    LogicCombatItemData data = (LogicCombatItemData) table.GetItemAt(i);
                    if (data is LogicCharacterData character && character.IsSecondaryTroop() ||
                        data is LogicSpellData && !data.IsProductionEnabled() ||
                        data is LogicPetData && (data.IsDeprecated() || data.IsEnableByCalendar()))
                        continue;

                    int target = 0;
                    if (max)
                    {
                        int village = data.GetVillageType();
                        if (data is LogicPetData)
                            target = data.GetMaxUpgradeLevelForTownHallLevel(level.GetTownHallLevel(village));
                        else if (level.GetGameObjectManagerAt(village).GetLaboratory() is LogicBuilding lab)
                            target = data.GetMaxUpgradeLevelForLaboratoryLevel(lab.GetUpgradeLevel());
                    }

                    int delta = target - avatar.GetUnitUpgradeLevel(data);
                    if (delta != 0)
                        avatar.CommodityCountChangeHelper(1, data, delta);
                }
            }
        }

        private static void ChangeAllTroopsLevels(LogicLevel level, int delta)
        {
            LogicDataTable table = LogicDataTables.GetTable(LogicDataType.CHARACTER);
            for (int i = 0; i < table.GetItemCount(); i++)
            {
                LogicCharacterData troop = (LogicCharacterData) table.GetItemAt(i);
                if (troop.GetVillageType() == level.GetVillageType() && !troop.IsSecondaryTroop() && !troop.UseUpgradeLevelByTownHall())
                    level.GetPlayerAvatar().CommodityCountChangeHelper(1, troop, delta);
            }
        }

        private static void ChangeAllSpellLevels(LogicLevel level, int delta)
        {
            LogicDataTable table = LogicDataTables.GetTable(LogicDataType.SPELL);
            for (int i = 0; i < table.GetItemCount(); i++)
            {
                LogicSpellData spell = (LogicSpellData) table.GetItemAt(i);
                if (spell.GetVillageType() == level.GetVillageType() && !spell.UseUpgradeLevelByTownHall())
                    level.GetPlayerAvatar().CommodityCountChangeHelper(1, spell, delta);
            }
        }

        private static void ChangeAllPetLevels(LogicLevel level, int delta)
        {
            LogicUnitUpgradeComponent shop = level.GetGameObjectManager().GetPetShop()?.GetUnitUpgradeComponent();
            if (shop == null)
                return;
            if (shop.GetCurrentlyUpgradedUnit() != null)
                shop.CancelUpgrade();

            LogicDataTable table = LogicDataTables.GetTable(LogicDataType.PET);
            for (int i = 0; i < table.GetItemCount(); i++)
            {
                LogicPetData pet = (LogicPetData) table.GetItemAt(i);
                if (pet.GetVillageType() == level.GetVillageType() && !pet.IsSecondaryTroop() && !pet.IsDeprecated() && !pet.IsEnableByCalendar())
                    level.GetPlayerAvatar().CommodityCountChangeHelper(1, pet, delta);
            }
        }

        private static void MaxFreeUnits(LogicLevel level, LogicClientAvatar playerAvatar)
        {
            foreach (LogicDataType type in new[] { LogicDataType.CHARACTER, LogicDataType.SPELL, LogicDataType.HERO })
            {
                LogicDataTable table = LogicDataTables.GetTable(type);
                for (int i = 0; i < table.GetItemCount(); i++)
                {
                    LogicCombatItemData data = (LogicCombatItemData) table.GetItemAt(i);
                    if (data.IsProductionEnabled() && data.GetVillageType() == level.GetVillageType())
                        playerAvatar.SetFreeUnitCount(data, 1000000, level);
                }
            }
        }

        // LogicDebugCommand::addTroopsHelper (0x100969af0). The seed advances on a rejected draw as well.
        private static void AddTroopsHelper(LogicLevel level, int troopType)
        {
            LogicClientAvatar avatar = level.GetPlayerAvatar();
            LogicRandom random = new LogicRandom(level.GetLogicTime().GetTick());
            int hallLevel = avatar.GetTownHallLevel();
            LogicTownhallLevelData hall = LogicDataTables.GetTownHallLevel(hallLevel);
            LogicBuildingData camp = LogicDataTables.GetBuildingByName("Troop Housing", null);
            LogicBuildingData workshop = LogicDataTables.GetBuildingByName("SiegeWorkshop", null);
            int campLevel = camp.GetMaxUpgradeLevelForTownHallLevel(hallLevel);
            int workshopLevel = workshop.GetMaxUpgradeLevelForTownHallLevel(hallLevel);
            int capacity = campLevel < 0 ? 0 : hall.GetUnlockedBuildingCount(camp) * camp.GetUnitStorageCapacity(campLevel);
            int siegeCapacity = workshopLevel < 0 ? 0 : hall.GetUnlockedBuildingCount(workshop) *
                workshop.GetCombatStorageCapacity(workshopLevel, LogicCombatItemData.COMBAT_ITEM_TYPE_SIEGE_MACHINE);

            LogicArrayList<LogicCharacterData> troops = new LogicArrayList<LogicCharacterData>();
            LogicArrayList<LogicCharacterData> machines = new LogicArrayList<LogicCharacterData>();
            LogicDataTable table = LogicDataTables.GetTable(LogicDataType.CHARACTER);
            LogicGameObjectManager manager = level.GetGameObjectManager();
            int lab = manager.GetHighestBuildingLevel(LogicDataTables.GetLaboratoryData());
            for (int i = 0; i < table.GetItemCount(); i++)
            {
                LogicCharacterData data = (LogicCharacterData) table.GetItemAt(i);
                avatar.SetUnitCount(data, 0);
                if (!level.GetCalendar().IsProductionEnabled(data) || data.GetVillageType() != level.GetVillageType())
                    continue;

                if (troopType == 2 && (data.IsFlying() || data.GetHousingSpace() != 1 || data.GetAttackerItemData(0).GetAttackRange(false) < 1500) ||
                    troopType == 3 && (data.GetHousingSpace() != 2 || !(data.GetAttackerItemData(0).GetPreferredTargetData() is LogicBuildingClassData target && target.IsWall())) ||
                    troopType == 4 && data.GetName() != "Warlock")
                    continue;

                if (data.IsSecondaryTroop() || !data.IsUnlockedForProductionHouseLevel(manager.GetHighestBuildingLevel(data.GetProductionHouseData()), level) ||
                    !level.GetSuperLicencesManager().CouldBeAllowed(data))
                    continue;

                int upgrade = data.GetUpgradeLevelCount() - 1;
                while (upgrade > 0 && data.GetRequiredLaboratoryLevel(upgrade) > lab)
                    upgrade--;
                avatar.SetUnitUpgradeLevel(data, upgrade);
                int type = data.GetUnitOfType();
                if (type == 1 || type == 2)
                    troops.Add(data);
                else if (type == 3)
                    machines.Add(data);
            }

            if (troops.Size() == 0)
                troops.Add((LogicCharacterData) table.GetItemAt(0));

            int min = int.MaxValue;
            for (int i = 0; i < troops.Size(); i++)
                min = LogicMath.Min(min, troops[i].GetHousingSpace());

            int licences = level.GetSuperLicencesManager().GetMaxActiveLicences();
            int free = capacity;
            while (free > 0)
            {
                LogicCharacterData troop = troops[random.Rand(troops.Size())];
                if (troop.IsEnabledBySuperLicence() && licences <= 0)
                    continue;
                int space = troop.GetHousingSpace();
                if (free < space)
                {
                    if (free < min)
                        break;
                    continue;
                }

                LogicAttackerItemData attack = troop.GetAttackerItemData(0);
                int count = attack.GetDamage(0) < 0 ? random.Rand(3) + 1 :
                    attack.GetPreferredTargetData() is LogicBuildingClassData target && target.IsWall() ? random.Rand(16) + 4 :
                    capacity / space / 4 + 1;

                for (int i = 0; i < count && free >= space; i++)
                {
                    avatar.SetUnitCount(troop, avatar.GetUnitCount(troop) + 1);
                    free -= space;
                }
                if (troop.IsEnabledBySuperLicence())
                    licences--;
            }

            if (siegeCapacity > 0 && machines.Size() > 0)
            {
                int minSiege = int.MaxValue;
                for (int i = 0; i < machines.Size(); i++)
                    minSiege = LogicMath.Min(minSiege, machines[i].GetHousingSpace());
                if (minSiege <= siegeCapacity)
                {
                    LogicCharacterData machine;
                    do
                        machine = machines[random.Rand(machines.Size())];
                    while (machine.GetHousingSpace() > siegeCapacity);
                    avatar.SetUnitCount(machine, avatar.GetUnitCount(machine) + 1);
                }
            }
        }

        private static void GenerateArmyLoadouts(LogicLevel level)
        {
            LogicRandom random = new LogicRandom(level.GetLogicTime().GetTick());
            LogicDebugCommand.GenerateArmyLoadout(level, level.GetActiveArmyLoadout(), random.Rand(1000));
            for (int i = 0; i < 8; i++)
                LogicDebugCommand.GenerateArmyLoadout(level, level.GetSavedArmyLoadouts()[i], random.Rand(1000));
            level.ApplyActiveArmyLoadout(false);
        }

        private static void RandomizeActiveArmyLoadout(LogicLevel level)
        {
            LogicRandom random = new LogicRandom(level.GetLogicTime().GetTick());
            level.SetActiveArmyLoadout(level.GetSavedArmyLoadouts()[random.Rand(8)], false);
            level.ApplyActiveArmyLoadout(false);
        }

        private static void GenerateArmyLoadout(LogicLevel level, LogicArmyLoadout loadout, int seed)
        {
            LogicAvatar avatar = level.GetHomeOwnerAvatar();
            LogicGameObjectManager manager = level.GetGameObjectManagerAt(0);
            LogicRandom random = new LogicRandom(seed);
            LogicArrayList<LogicArmySlot> castle = new LogicArrayList<LogicArmySlot>();
            for (int type = LogicArmySlotType.TROOP; type <= LogicArmySlotType.SPELL; type++)
            {
                int free = manager.GetUnitProduction(type)?.GetMaxArmyCapacity() ?? 0;
                int castleFree = avatar.GetAllianceCastleTotalCapacity(type);
                LogicDataTable table = LogicDataTables.GetTable(type == LogicArmySlotType.TROOP ? LogicDataType.CHARACTER : LogicDataType.SPELL);
                LogicArrayList<LogicArmySlot> slots = new LogicArrayList<LogicArmySlot>();
                for (int i = 0; i < table.GetItemCount(); i++)
                {
                    if (random.Rand(2) == 0)
                        continue;

                    LogicCombatItemData data = (LogicCombatItemData) table.GetItemAt(i);
                    if (data is LogicCharacterData character && (character.GetProductionQueueType() == 3 || character.IsSecondaryTroop()) ||
                        !level.GetCalendar().IsProductionEnabled(data) || !level.GetSuperLicencesManager().IsAllowed(data) ||
                        data.GetVillageType() != 0 || level.GetVillageType() != 0)
                        continue;

                    LogicBuilding house = manager.GetHighestBuilding(data.GetProductionHouseData());
                    if (house == null || !data.IsUnlockedForProductionHouseLevel(house.GetUpgradeLevel(), level))
                        continue;

                    // The client draws troop counts before donations and spell counts after them.
                    int space = data.GetHousingSpace();
                    int count = type == LogicArmySlotType.TROOP ? random.Rand(free / space) : 0;
                    if (data.CanBeDonated() && !data.DisallowDonation(0, avatar.GetAllianceCastleLevel()))
                    {
                        int donations = random.Rand(castleFree / space);
                        if (donations > 0)
                        {
                            castle.Add(new LogicClanCastleArmySlot(data, donations, avatar.GetUnitUpgradeLevel(data)));
                            castleFree -= donations * space;
                        }
                    }
                    if (type == LogicArmySlotType.SPELL)
                        count = random.Rand(free / space);
                    if (count > 0 && free >= count * space)
                    {
                        slots.Add(LogicArmySlot.TryCreate(type, data, count, 0));
                        free -= count * space;
                        if (free == 0)
                            break;
                    }
                }
                loadout.SetSlots(type, slots);
            }
            loadout.SetSlots(LogicArmySlotType.CLAN_CASTLE, castle);

            LogicArrayList<LogicData> lineUp = avatar.GetHomeVillageHeroLineUp();
            LogicArrayList<LogicArmySlot> heroes = new LogicArrayList<LogicArmySlot>();
            for (int i = 0; i < lineUp.Size(); i++)
            {
                if (lineUp[i] is not LogicHeroData hero || hero.GetVillageType() != 0)
                    continue;

                LogicArrayList<LogicData> items = new LogicArrayList<LogicData>();
                for (int slot = 0; slot < hero.GetItemSlotCount(); slot++)
                {
                    LogicCharacterItemData item = avatar.GetEquippedCharacterItemInSlot(hero, slot);
                    if (item != null)
                        items.Add(item);
                }
                heroes.Add(new LogicHeroArmySlot(hero, avatar.GetPet(hero, false), items, avatar.GetHeroMode(hero)));
            }
            if (heroes.Size() > 0)
                loadout.SetSlots(LogicArmySlotType.HERO, heroes);
        }

        private static void RandomizeSelectedOffensiveHeroes(LogicLevel level, int seed)
        {
            if (level.GetVillageType() != 0)
                return;

            LogicHeroTavernComponent hall = level.GetGameObjectManagerAt(0).GetHeroTavern()?.GetHeroTavernComponent();
            if (hall == null || hall.GetNumHeroSlots() == 0 || hall.m_heroes.Size() == 0)
                return;

            int slots = hall.GetNumHeroSlots();
            LogicRandom random = new LogicRandom(seed);
            int start = LogicMath.Clamp(random.Rand(hall.m_heroes.Size() - slots + 1), 0, 1000);
            hall.ClearAttackingLineup();
            for (int i = 0; i < slots && start + i < hall.m_heroes.Size(); i++)
                new LogicSwapOffensiveHeroCommand(hall.m_heroes[start + i], i).Execute(level);
        }

        private static int LoadtestSetupHeroTavern(LogicLevel level, int seed)
        {
            if (level.GetVillageType() != 0)
                return -1;

            LogicArrayList<LogicDataSlot> pending = level.GetUnplacedBuildings();
            LogicBuildingData hall = null;
            int upgrade = -1;
            for (int i = 0; i < pending.Size(); i++)
            {
                if (pending[i].GetData() is LogicBuildingData building && building.IsHeroTavern())
                {
                    hall = building;
                    upgrade = pending[i].GetCount();
                }
            }
            if (hall == null)
                return -2;

            int width = hall.GetWidth();
            int height = hall.GetHeight();
            int stage = level.GetCurrentStage();
            for (int x = 0; x <= level.GetWidthInTiles(0) - width; x++)
            {
                for (int y = 0; y <= level.GetHeightInTiles(0) - height; y++)
                {
                    if (!level.IsValidPlaceForBuilding(x, y, stage, width, height, null))
                        continue;

                    if (new LogicPlacePendingBuildingCommand(hall, upgrade, x, y, stage).Execute(level) != 0)
                        return -4;
                    if (new LogicVisitHeroTavernCommand().Execute(level) != 0)
                        return -5;

                    LogicDebugCommand.RandomizeSelectedOffensiveHeroes(level, seed);
                    return 0;
                }
            }
            return -3;
        }
    }
}
