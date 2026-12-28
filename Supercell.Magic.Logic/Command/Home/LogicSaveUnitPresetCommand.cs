namespace Supercell.Magic.Logic.Command.Home
{
    using Supercell.Magic.Logic.Avatar;
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Logic.Util;
    using Supercell.Magic.Titan.DataStream;
    using Supercell.Magic.Titan.Math;
    using Supercell.Magic.Titan.Util;

    public sealed class LogicSaveUnitPresetCommand : LogicCommand
    {
        private const int MAX_SLOTS = 200;

        private int m_presetId;
        private readonly LogicArrayList<LogicDataSlot> m_slots;

        public LogicSaveUnitPresetCommand()
        {
            this.m_slots = new LogicArrayList<LogicDataSlot>();
        }

        public override void Decode(ByteStream stream)
        {
            this.m_presetId = stream.ReadInt();

            for (int i = 0, size = LogicMath.Min(stream.ReadInt(), LogicSaveUnitPresetCommand.MAX_SLOTS); i < size; i++)
            {
                LogicDataSlot slot = new LogicDataSlot(null, 0);
                slot.Decode(stream);
                this.m_slots.Add(slot);
            }

            base.Decode(stream);
        }

        public override void Encode(ChecksumEncoder encoder)
        {
            encoder.WriteInt(this.m_presetId);
            encoder.WriteInt(this.m_slots.Size());

            for (int i = 0; i < this.m_slots.Size(); i++)
            {
                this.m_slots[i].Encode(encoder);
            }

            base.Encode(encoder);
        }

        public override LogicCommandType GetCommandType()
        {
            return LogicCommandType.SAVE_UNIT_PRESET;
        }

        public override void Destruct()
        {
            base.Destruct();

            while (this.m_slots.Size() > 0)
            {
                this.m_slots[0].Destruct();
                this.m_slots.Remove(0);
            }
        }

        public override int Execute(LogicLevel level)
        {
            // v17.360.13 LogicSaveUnitPresetCommand::execute (0x1008C2114)
            LogicGlobals globals = LogicDataTables.GetGlobals();

            if (!globals.EnablePresets() || level.GetHomeOwnerAvatar().GetTownHallLevel() < globals.GetEnablePresetsTownHallLevel())
            {
                return -1;
            }

            if (this.m_presetId < 0 || this.m_presetId >= LogicLevel.ARMY_PRESET_COUNT)
            {
                return -2;
            }

            int result = LogicSaveUnitPresetCommand.CheckArmyValid(level, this.m_slots);

            if (result == 0)
            {
                level.SetArmyPreset(this.m_presetId, this.m_slots);
            }

            return result;
        }

        private static int CheckArmyValid(LogicLevel level, LogicArrayList<LogicDataSlot> slots)
        {
            // v17.360.13 LogicSaveUnitPresetCommand::checkArmyValid (0x1008C2200)
            LogicClientAvatar playerAvatar = level.GetPlayerAvatar();
            int maxTroopHousing = level.GetComponentManager().GetTotalMaxHousing(LogicCombatItemData.COMBAT_ITEM_TYPE_CHARACTER);
            int maxSpellHousing = level.GetComponentManager().GetTotalMaxHousing(LogicCombatItemData.COMBAT_ITEM_TYPE_SPELL);
            int troopHousing = 0;
            int spellHousing = 0;
            int siegeMachineHousing = 0;
            int superLicenceCount = 0;

            for (int i = 0; i < slots.Size(); i++)
            {
                int count = slots[i].GetCount();

                // Not in Game.i64: a slot without a unit is refused even when it is empty, as loading the home would fail on it.
                if (!(slots[i].GetData() is LogicCombatItemData data))
                {
                    return -10;
                }

                if (count == 0)
                {
                    continue;
                }

                if (count < 0)
                {
                    return -4;
                }

                bool enabledByEvent = data.IsEnabledByEvent(playerAvatar);

                switch (data.GetDataType())
                {
                    case LogicDataType.CHARACTER:
                    {
                        // Game.i64 also refuses secondary troops here, but none of them can be trained in the first place.
                        if (!LogicSaveUnitPresetCommand.IsAvailable(level, data, enabledByEvent))
                        {
                            return -7;
                        }

                        if (data.GetProductionQueueType() == LogicCombatItemData.COMBAT_ITEM_TYPE_SIEGE_MACHINE)
                        {
                            if (count > 1)
                            {
                                return -5;
                            }

                            siegeMachineHousing += data.GetHousingSpace() * count;
                        }
                        else
                        {
                            if (count > maxTroopHousing)
                            {
                                return -6;
                            }

                            troopHousing += data.GetHousingSpace() * count;
                        }

                        break;
                    }

                    case LogicDataType.SPELL:
                    {
                        if (count > maxSpellHousing)
                        {
                            return -8;
                        }

                        if (!LogicSaveUnitPresetCommand.IsAvailable(level, data, enabledByEvent))
                        {
                            return -9;
                        }

                        spellHousing += data.GetHousingSpace() * count;
                        break;
                    }

                    default:
                        return -10;
                }

                if (data.IsEnabledBySuperLicence() && !enabledByEvent)
                {
                    superLicenceCount += 1;
                }
            }

            if (troopHousing > maxTroopHousing)
            {
                return -11;
            }

            if (spellHousing > maxSpellHousing)
            {
                return -12;
            }

            if (siegeMachineHousing > 1)
            {
                return -13;
            }

            return superLicenceCount > LogicDataTables.GetGlobals().GetMaxActiveSuperLicences() ? -14 : 0;
        }

        /// <summary>A unit counts as unlocked as soon as its production building is being upgraded to the level it needs.</summary>
        private static bool IsAvailable(LogicLevel level, LogicCombatItemData data, bool enabledByEvent)
        {
            if (!level.GetCalendar().IsProductionEnabled(data))
            {
                return false;
            }

            int productionHouseLevel = level.GetGameObjectManager().GetHighestBuildingLevel(data.GetProductionHouseData());

            return enabledByEvent ||
                   data.IsUnlockedForProductionHouseLevel(productionHouseLevel, level) && level.GetSuperLicencesManager().CouldBeAllowed(data);
        }
    }
}
