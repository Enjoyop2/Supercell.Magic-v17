namespace Supercell.Magic.Logic.Util
{
    using System.Globalization;
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.Unit;
    using Supercell.Magic.Titan.Util;
    using System;
    using System.Text;
    using LogicArmySlotType = Supercell.Magic.Logic.Unit.LogicArmySlotType;

    /// <summary>
    ///     v17.360.13 ArmyShareUtil: the text form of an army, "h0m0p1e8_11-1u10x0-5x1s2x0i4x0d1x5". The sections are heroes,
    ///     troops, spells, and the troops and spells of the clan castle.
    /// </summary>
    public static class ArmyShareUtil
    {
        private const string ALL_POSSIBLE_SECTION_PREFIXES = "ushid";

        /// <summary>False when the text is not an army. Units that the slots do not take make the whole text wrong.</summary>
        public static bool ParseArmyCode(string armyCode, LogicArmyLoadout loadout)
        {
            // v17.360.13 ArmyShareUtil::parseArmyCode (0x100E456D0)
            armyCode = armyCode.ToLowerInvariant();

            return ArmyShareUtil.ParseItemType(armyCode, LogicDataType.HERO, false, 'h', loadout) &&
                   ArmyShareUtil.ParseItemType(armyCode, LogicDataType.CHARACTER, false, 'u', loadout) &&
                   ArmyShareUtil.ParseItemType(armyCode, LogicDataType.SPELL, false, 's', loadout) &&
                   ArmyShareUtil.ParseItemType(armyCode, LogicDataType.CHARACTER, true, 'i', loadout) &&
                   ArmyShareUtil.ParseItemType(armyCode, LogicDataType.SPELL, true, 'd', loadout) &&
                   !loadout.IsEmpty();
        }

        public static string CreateArmyCode(LogicArmyLoadout loadout)
        {
            // v17.360.13 ArmyShareUtil::createArmyCode (0x100E44D54)
            StringBuilder builder = new StringBuilder();
            LogicArrayList<LogicArmySlot> heroSlots = loadout.GetSlots(LogicArmySlotType.HERO);
            LogicArrayList<LogicArmySlot> troopSlots = loadout.GetSlots(LogicArmySlotType.TROOP);
            LogicArrayList<LogicArmySlot> siegeSlots = loadout.GetSlots(LogicArmySlotType.SIEGE);
            LogicArrayList<LogicArmySlot> spellSlots = loadout.GetSlots(LogicArmySlotType.SPELL);
            string clanCastleTroops = JoinSlots(loadout.GetSlots(LogicArmySlotType.CLAN_CASTLE),
                                                type => type != LogicCombatItemData.COMBAT_ITEM_TYPE_HERO && type != LogicCombatItemData.COMBAT_ITEM_TYPE_SPELL);
            string clanCastleSpells = JoinSlots(loadout.GetSlots(LogicArmySlotType.CLAN_CASTLE), type => type == LogicCombatItemData.COMBAT_ITEM_TYPE_SPELL);

            for (int i = 0; i < heroSlots.Size(); i++)
            {
                if (heroSlots[i].GetCombatItemData() != null)
                {
                    builder.Append('h').Append(JoinSlots(heroSlots, type => true));
                    break;
                }
            }

            if (clanCastleTroops.Length != 0)
            {
                builder.Append('i').Append(clanCastleTroops);
            }

            if (clanCastleSpells.Length != 0)
            {
                builder.Append('d').Append(clanCastleSpells);
            }

            if (troopSlots.Size() != 0 || siegeSlots.Size() != 0)
            {
                builder.Append('u').Append(JoinSlots(troopSlots, type => true));

                if (troopSlots.Size() != 0 && siegeSlots.Size() != 0)
                {
                    builder.Append('-');
                }

                builder.Append(JoinSlots(siegeSlots, type => true));
            }

            if (spellSlots.Size() != 0)
            {
                builder.Append('s').Append(JoinSlots(spellSlots, type => true));
            }

            return builder.ToString();

            // Without what the game does not have now and what belongs to the other village.
            string JoinSlots(LogicArrayList<LogicArmySlot> slots, Predicate<int> isInSection)
            {
                StringBuilder section = new StringBuilder();

                for (int i = 0; i < slots.Size(); i++)
                {
                    LogicCombatItemData data = slots[i].GetCombatItemData();

                    if (data != null && data.GetProductionQueueType() <= LogicCombatItemData.COMBAT_ITEM_TYPE_SIEGE_MACHINE && isInSection(data.GetProductionQueueType()) &&
                        data.IsProductionEnabled() && data.GetVillageType() == 0)
                    {
                        if (section.Length != 0)
                        {
                            section.Append('-');
                        }

                        ArmyShareUtil.AppendLoadout(section, slots[i]);
                    }
                }

                return section.ToString();
            }
        }

        private static void AppendLoadout(StringBuilder builder, LogicArmySlot slot)
        {
            // v17.360.13 ArmyShareUtil::appendLoadout (0x100E452B0)
            if (!(slot is LogicHeroArmySlot heroSlot))
            {
                builder.Append(slot.GetCount()).Append('x').Append(slot.GetCombatItemData().GetInstanceID());
                return;
            }

            builder.Append(heroSlot.GetHeroData().GetInstanceID());

            if (heroSlot.GetHeroMode() != 0)
            {
                builder.Append('m').Append(heroSlot.GetHeroMode());
            }

            if (heroSlot.GetPetData() != null)
            {
                builder.Append('p').Append(heroSlot.GetPetData().GetInstanceID());
            }

            LogicArrayList<LogicData> itemDatas = heroSlot.GetItemDatas();

            bool first = true;

            for (int i = 0; i < itemDatas.Size(); i++)
            {
                // The game does not expect a place without an item here.
                if (itemDatas[i] != null)
                {
                    builder.Append(first ? 'e' : '_').Append(itemDatas[i].GetInstanceID());
                    first = false;
                }
            }
        }

        private static bool ParseItemType(string armyCode, LogicDataType dataType, bool donation, char prefix, LogicArmyLoadout loadout)
        {
            int startIndex = armyCode.IndexOf(prefix) + 1;

            if (startIndex == 0)
            {
                return true;
            }

            int endIndex = armyCode.IndexOfAny(ArmyShareUtil.ALL_POSSIBLE_SECTION_PREFIXES.ToCharArray(), startIndex);

            return ArmyShareUtil.ParseItemList(armyCode.Substring(startIndex, (endIndex != -1 ? endIndex : armyCode.Length) - startIndex), dataType, donation, loadout);
        }

        private static bool ParseItemList(string itemList, LogicDataType dataType, bool donation, LogicArmyLoadout loadout)
        {
            foreach (string item in itemList.Split('-'))
            {
                if (!(dataType == LogicDataType.HERO ? ArmyShareUtil.ParseHero(item, loadout) : ArmyShareUtil.ParseUnit(item, dataType, donation, loadout)))
                {
                    return false;
                }
            }

            return true;
        }

        private static bool ParseUnit(string item, LogicDataType dataType, bool donation, LogicArmyLoadout loadout)
        {
            int separatorIndex = item.IndexOf('x');

            if (separatorIndex == -1 ||
                !ArmyShareUtil.ParseNumber(item, 0, separatorIndex, out int count) || count < 1 ||
                !ArmyShareUtil.ParseNumber(item, separatorIndex + 1, item.Length, out int id) ||
                !(ArmyShareUtil.GetEnabledItem(dataType, id) is LogicCombatItemData data))
            {
                return false;
            }

            LogicArmySlot slot = LogicArmySlot.TryCreate(donation ? LogicArmySlotType.CLAN_CASTLE : LogicArmySlotType.GetUnitSlotType(data.GetProductionQueueType()),
                                                         data, count, 0);

            if (slot == null)
            {
                return false;
            }

            loadout.TryAddSlot(slot);
            return true;
        }

        /// <summary>The number of a hero, then m and its mode, p and its pet, e and its items. The parts may be missing.</summary>
        private static bool ParseHero(string item, LogicArmyLoadout loadout)
        {
            if (!ArmyShareUtil.ParseNumber(item, 0, ArmyShareUtil.GetEndIndex(item, "mpe", 0), out int heroId) ||
                !(ArmyShareUtil.GetEnabledItem(LogicDataType.HERO, heroId) is LogicHeroData hero))
            {
                return false;
            }

            int mode = 0;
            int modeIndex = item.IndexOf('m');

            if (modeIndex != -1 && (!hero.HasHasAltMode() || !ArmyShareUtil.ParseNumber(item, modeIndex + 1, ArmyShareUtil.GetEndIndex(item, "pe", 0), out mode)))
            {
                return false;
            }

            LogicPetData pet = null;
            int petIndex = item.IndexOf('p');

            if (petIndex != -1)
            {
                if (!ArmyShareUtil.ParseNumber(item, petIndex + 1, ArmyShareUtil.GetEndIndex(item, "e", petIndex), out int petId))
                {
                    return false;
                }

                pet = ArmyShareUtil.GetItem(LogicDataType.PET, petId) as LogicPetData;

                if (pet == null)
                {
                    return false;
                }
            }

            LogicArrayList<LogicData> items = new LogicArrayList<LogicData>();
            int itemsIndex = item.IndexOf('e');

            if (itemsIndex != -1)
            {
                int endIndex = ArmyShareUtil.GetEndIndex(item, "p", itemsIndex);

                foreach (string itemId in item.Substring(itemsIndex + 1, endIndex - itemsIndex - 1).Split('_'))
                {
                    if (!ArmyShareUtil.ParseNumber(itemId, 0, itemId.Length, out int id) ||
                        !(ArmyShareUtil.GetItem(LogicDataType.CHARACTER_ITEM, id) is LogicCharacterItemData itemData))
                    {
                        return false;
                    }

                    items.Add(itemData);
                }
            }

            LogicHeroArmySlot slot = new LogicHeroArmySlot();

            if (!slot.TrySetHeroData(hero, pet, items, mode))
            {
                return false;
            }

            loadout.TryAddSlot(slot);
            return true;
        }

        private static LogicCombatItemData GetEnabledItem(LogicDataType dataType, int id)
        {
            return ArmyShareUtil.GetItem(dataType, id) is LogicCombatItemData data && data.IsProductionEnabled() ? data : null;
        }

        private static LogicData GetItem(LogicDataType dataType, int id)
        {
            LogicDataTable table = LogicDataTables.GetTable(dataType);
            return id >= 0 && id < table.GetItemCount() ? table.GetItemAt(id) : null;
        }

        private static int GetEndIndex(string text, string characters, int startIndex)
        {
            int index = text.IndexOfAny(characters.ToCharArray(), startIndex);
            return index != -1 ? index : text.Length;
        }

        private static bool ParseNumber(string text, int startIndex, int endIndex, out int value)
        {
            value = 0;
            return endIndex > startIndex &&
                   int.TryParse(text.Substring(startIndex, endIndex - startIndex), NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture, out value);
        }
    }
}
