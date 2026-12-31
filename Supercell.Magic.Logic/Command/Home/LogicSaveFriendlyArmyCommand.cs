namespace Supercell.Magic.Logic.Command.Home
{
    using Supercell.Magic.Logic.Avatar;
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Logic.Unit;
    using Supercell.Magic.Logic.Util;
    using Supercell.Magic.Titan.DataStream;
    using Supercell.Magic.Titan.Util;

    public sealed class LogicSaveFriendlyArmyCommand : LogicCommand
    {
        private const int MAX_UNITS = 200;

        private readonly LogicArrayList<LogicDataSlot> m_units = new LogicArrayList<LogicDataSlot>();

        // Empty slots also have a presence bit.
        public override void Decode(ByteStream stream)
        {
            base.Decode(stream);

            this.m_units.Clear();
            for (int count = stream.ReadVInt(); count > 0; count--)
            {
                LogicDataSlot slot = null;
                if (stream.ReadBoolean())
                {
                    slot = new LogicDataSlot(null, 0);
                    slot.Decode(stream);
                }
                this.m_units.Add(slot);
            }
        }

        public override void Encode(ChecksumEncoder encoder)
        {
            base.Encode(encoder);

            encoder.WriteVInt(this.m_units.Size());

            for (int i = 0; i < this.m_units.Size(); i++)
            {
                encoder.WriteBoolean(this.m_units[i] != null);
                this.m_units[i]?.Encode(encoder);
            }
        }

        public override LogicCommandType GetCommandType()
        {
            return LogicCommandType.SAVE_FRIENDLY_ARMY;
        }

        public override int Execute(LogicLevel level)
        {
            int result = LogicSaveFriendlyArmyCommand.CheckValidity(level, this.m_units);

            if (result == 0)
            {
                LogicAvatar homeOwnerAvatar = level.GetHomeOwnerAvatar();
                LogicArrayList<LogicDataSlot> units = homeOwnerAvatar.GetPresetUnitList(1);

                for (int i = 0; i < units.Size(); i++)
                {
                    if (units[i].GetCount() > 0)
                    {
                        homeOwnerAvatar.CommodityCountChangeHelper(10, units[i].GetData(), -units[i].GetCount());
                    }
                }

                homeOwnerAvatar.ClearPresetUnitList(1);

                for (int i = 0; i < this.m_units.Size(); i++)
                {
                    homeOwnerAvatar.CommodityCountChangeHelper(10, this.m_units[i].GetData(), this.m_units[i].GetCount());
                }
            }

            return result;
        }

        private static int CheckValidity(LogicLevel level, LogicArrayList<LogicDataSlot> units)
        {
            if (level.GetState() != 1)
            {
                return -1;
            }

            if (units.Size() > MAX_UNITS)
                return -12;

            LogicAvatar homeOwnerAvatar = level.GetHomeOwnerAvatar();
            int maxTroopHousing = level.GetComponentManagerById(0).GetTotalMaxHousing(LogicCombatItemData.COMBAT_ITEM_TYPE_CHARACTER);
            int maxSpellHousing = level.GetComponentManagerById(0).GetTotalMaxHousing(LogicCombatItemData.COMBAT_ITEM_TYPE_SPELL);
            int maxSiegeHousing = level.GetComponentManagerById(0).GetTotalMaxHousing(LogicCombatItemData.COMBAT_ITEM_TYPE_SIEGE_MACHINE);
            int troopHousing = 0;
            int spellHousing = 0;
            int siegeHousing = 0;

            for (int i = 0; i < units.Size(); i++)
            {
                LogicCombatItemData data = units[i]?.GetData() as LogicCombatItemData;
                int count = units[i]?.GetCount() ?? 0;

                if (count < 1)
                {
                    return -13;
                }

                if (data != null && data.GetDataType() == LogicDataType.CHARACTER)
                {
                    if (data.IsCapitalObject())
                    {
                        return -16;
                    }

                    if (!level.GetCalendar().IsProductionEnabled(data) || ((LogicCharacterData) data).IsSecondaryTroop() ||
                        !LogicSaveFriendlyArmyCommand.IsUnlocked(level, data))
                    {
                        return -3;
                    }

                    bool siege = data.GetProductionQueueType() == LogicCombatItemData.COMBAT_ITEM_TYPE_SIEGE_MACHINE;

                    if (count > (siege ? maxSiegeHousing : maxTroopHousing))
                    {
                        return -14;
                    }

                    if (siege)
                    {
                        siegeHousing += LogicGamePlayUtil.GetHousingSpace(data, homeOwnerAvatar.GetUnitUpgradeLevel(data)) * count;
                    }
                    else
                    {
                        troopHousing += LogicGamePlayUtil.GetHousingSpace(data, homeOwnerAvatar.GetUnitUpgradeLevel(data)) * count;
                    }
                }
                else if (data != null && data.GetDataType() == LogicDataType.SPELL)
                {
                    if (data.IsCapitalObject())
                    {
                        return -16;
                    }

                    if (!level.GetCalendar().IsProductionEnabled(data) || !LogicSaveFriendlyArmyCommand.IsUnlocked(level, data))
                    {
                        return -4;
                    }

                    if (count > maxSpellHousing)
                    {
                        return -14;
                    }

                    spellHousing += LogicGamePlayUtil.GetHousingSpace(data, homeOwnerAvatar.GetUnitUpgradeLevel(data)) * count;
                }
                else
                {
                    return -2;
                }
            }

            if (troopHousing > maxTroopHousing)
            {
                return -5;
            }

            if (spellHousing > maxSpellHousing)
            {
                return -6;
            }

            if (siegeHousing > maxSiegeHousing)
            {
                return -7;
            }

            LogicDataTable licenceTable = LogicDataTables.GetTable(LogicDataType.SUPER_LICENCE);
            int licenceCount = 0;

            for (int i = 0; i < licenceTable.GetItemCount(); i++)
            {
                LogicSuperLicenceData licence = (LogicSuperLicenceData) licenceTable.GetItemAt(i);

                if (LogicDataSlot.GetCount(units, licence.GetReplacement()) < 1 || licence.GetReplacement().IsEnabledByEvent(homeOwnerAvatar))
                {
                    continue;
                }

                if (homeOwnerAvatar.GetTownHallLevel() < LogicDataTables.GetGlobals().GetMinTownHallLevelForSuperLicences())
                {
                    return -8;
                }

                if (!licence.IsEnabled(level.GetCalendar()))
                {
                    return -15;
                }

                if (homeOwnerAvatar.GetUnitUpgradeLevel(licence.GetOriginal()) < licence.GetMinOriginalLevel())
                {
                    return -9;
                }

                licenceCount += 1;
            }

            return licenceCount > LogicSuperLicencesManager.GetMaxActiveLicences(homeOwnerAvatar.GetTownHallLevel()) ? -11 : 0;
        }

        public static bool IsUnlocked(LogicLevel level, LogicCombatItemData data)
        {
            return data.IsUnlockedForProductionHouseLevel(level.GetGameObjectManagerAt(0).GetHighestBuildingLevel(data.GetProductionHouseData(), false), level);
        }
    }
}
