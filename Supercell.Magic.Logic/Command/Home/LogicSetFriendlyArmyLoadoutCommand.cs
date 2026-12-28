namespace Supercell.Magic.Logic.Command.Home
{
    using Supercell.Magic.Logic.Avatar;
    using Supercell.Magic.Logic.Calendar;
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Logic.Unit;
    using Supercell.Magic.Titan.DataStream;
    using Supercell.Magic.Titan.Util;
    using LogicArmySlotType = Supercell.Magic.Logic.Unit.LogicArmySlotType;

    /// <summary>Makes a saved army the one for friendly challenges.</summary>
    public sealed class LogicSetFriendlyArmyLoadoutCommand : LogicCommand
    {
        private const int SOURCE_SAVED = 0;
        private const int SOURCE_COOKBOOK = 1;
        private const int SOURCE_CALENDAR_EVENT = 2;

        private int m_loadoutIndex;
        private int m_calendarEventId;
        private int m_source;

        public override void Decode(ByteStream stream)
        {
            base.Decode(stream);

            this.m_loadoutIndex = stream.ReadVInt();
            this.m_calendarEventId = stream.ReadVInt();
            this.m_source = stream.ReadVInt();
        }

        public override void Encode(ChecksumEncoder encoder)
        {
            base.Encode(encoder);

            encoder.WriteVInt(this.m_loadoutIndex);
            encoder.WriteVInt(this.m_calendarEventId);
            encoder.WriteVInt(this.m_source);
        }

        public override LogicCommandType GetCommandType()
        {
            return LogicCommandType.SET_FRIENDLY_ARMY_LOADOUT;
        }

        public override int Execute(LogicLevel level)
        {
            // v17.360.13 LogicSetFriendlyArmyLoadoutCommand::execute (0x1008ED7FC)
            if (!level.GetLiveGlobalManager().IsArmyLoadoutsEnabled())
            {
                return -1;
            }

            if (this.m_loadoutIndex < 0)
            {
                return -3;
            }

            LogicCalendar calendar = level.GetCalendar();
            LogicArmyLoadout loadout;

            switch (this.m_source)
            {
                case LogicSetFriendlyArmyLoadoutCommand.SOURCE_SAVED:
                    if (this.m_loadoutIndex >= LogicLevel.SAVED_ARMY_LOADOUT_COUNT)
                    {
                        return -4;
                    }

                    loadout = new LogicArmyLoadout(level.GetSavedArmyLoadouts()[this.m_loadoutIndex]);
                    break;
                case LogicSetFriendlyArmyLoadoutCommand.SOURCE_COOKBOOK:
                    LogicDataTable table = LogicDataTables.GetTable(LogicDataType.COOKBOOK_ARMY);

                    if (this.m_loadoutIndex >= table.GetItemCount())
                    {
                        return -8;
                    }

                    LogicCookbookArmyData cookbookData = (LogicCookbookArmyData) table.GetItemAt(this.m_loadoutIndex);

                    if (cookbookData.IsEnableByCalendar())
                    {
                        LogicArrayList<LogicCalendarEvent> events = new LogicArrayList<LogicCalendarEvent>();
                        bool enabled = false;

                        calendar.GetActiveCalendarEventsOfType(LogicCalendarEventEnableArmyCookbookRecipe.EVENT_TYPE, events);

                        for (int i = 0; i < events.Size(); i++)
                        {
                            enabled |= ((LogicCalendarEventEnableArmyCookbookRecipe) events[i]).GetCookbookData() == cookbookData;
                        }

                        if (!enabled)
                        {
                            return -11;
                        }
                    }

                    loadout = LogicArmyLoadout.CreateFrom(cookbookData);
                    break;
                case LogicSetFriendlyArmyLoadoutCommand.SOURCE_CALENDAR_EVENT:
                    LogicCalendarEvent calendarEvent = calendar.GetCalendarEventById(this.m_calendarEventId);

                    if (calendarEvent == null)
                    {
                        return -13;
                    }

                    if (!calendarEvent.IsActive(level.GetGameMode().GetCurrentTime()))
                    {
                        return -14;
                    }

                    if (!(calendarEvent is LogicCalendarEventArmyCookbookRecipe recipeEvent))
                    {
                        return -15;
                    }

                    if (!recipeEvent.IsAvailableForTownHallLevel(level.GetTownHallLevel(0)))
                    {
                        return -16;
                    }

                    loadout = LogicArmyLoadout.CreateFrom(recipeEvent.GetCookbookData());
                    break;
                default:
                    return -17;
            }

            if (loadout == null)
            {
                return -12;
            }

            level.ValidateArmyHeroesLoadout(loadout, 0);
            level.ValidateArmyUnitsLoadout(loadout, 0);

            int result = loadout.IsEmpty() ? -5 : 0;

            for (int i = 0; i < loadout.GetSlotsCount(LogicArmySlotType.CLAN_CASTLE); i++)
            {
                if (!LogicArmySlotType.IsCombatItemAllowed(LogicArmySlotType.CLAN_CASTLE, loadout.GetClanCastleSlotAt(i).GetCombatItemData()))
                {
                    result = -7;
                }
            }

            if (result != 0)
            {
                return result;
            }

            LogicAvatar homeOwnerAvatar = level.GetHomeOwnerAvatar();

            for (int i = 0; i < loadout.GetSlotsCount(LogicArmySlotType.CLAN_CASTLE); i++)
            {
                LogicClanCastleArmySlot slot = loadout.GetClanCastleSlotAt(i);
                slot.TrySetLevel(slot.GetCombatItemData().GetMaxDonationLevel(homeOwnerAvatar.GetAllianceCastleLevel()));
            }

            level.SetFriendlyArmyLoadout(loadout);
            level.ApplyFriendlyArmyLoadoutToHeroes();
            level.ApplyFriendlyArmyLoadoutToUnits();
            homeOwnerAvatar.SetFriendlyAllianceUnits(level.GetFriendlyArmyLoadout());
            homeOwnerAvatar.SetFriendlyArmyLoadoutType(loadout.GetLoadoutType());

            return 0;
        }
    }
}
