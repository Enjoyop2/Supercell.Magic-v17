namespace Supercell.Magic.Logic.Command.Home
{
    using Supercell.Magic.Logic.Calendar;
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.Helper;
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Titan.DataStream;
    using Supercell.Magic.Titan.Util;

    /// <summary>Gives a village another scenery.</summary>
    public sealed class LogicChangeVillageBackgroundCommand : LogicCommand
    {
        private int m_homeType;
        private int m_stage;
        private LogicVillageBackgroundData m_backgroundData;

        public override void Decode(ByteStream stream)
        {
            base.Decode(stream);

            this.m_homeType = stream.ReadVInt();
            this.m_stage = stream.ReadVInt();
            this.m_backgroundData = ByteStreamHelper.ReadDataReference(stream, LogicDataType.VILLAGE_BACKGROUND) as LogicVillageBackgroundData;
        }

        public override void Encode(ChecksumEncoder encoder)
        {
            base.Encode(encoder);

            encoder.WriteVInt(this.m_homeType);
            encoder.WriteVInt(this.m_stage);
            ByteStreamHelper.WriteDataReference(encoder, this.m_backgroundData);
        }

        public override LogicCommandType GetCommandType()
        {
            return LogicCommandType.CHANGE_VILLAGE_BACKGROUND;
        }

        public override int Execute(LogicLevel level)
        {
            // v17.360.13 LogicChangeVillageBackgroundCommand::execute (0x10084BFE4)
            bool isBuilderBase = this.m_homeType == LogicVillageBackgroundData.HOME_TYPE_BUILDER_BASE;

            if (this.m_backgroundData == null)
            {
                return -1;
            }

            if (this.m_homeType < LogicVillageBackgroundData.HOME_TYPE_HOME || this.m_homeType > LogicVillageBackgroundData.HOME_TYPE_CAPITAL ||
                this.m_homeType == LogicVillageBackgroundData.HOME_TYPE_NPC)
            {
                return -2;
            }

            if (this.m_stage != 0 && (!isBuilderBase || !level.IsStageUnlocked(1, this.m_stage)))
            {
                return -8;
            }

            if (level.GetValue1296() != null)
            {
                if (this.m_homeType != LogicVillageBackgroundData.HOME_TYPE_CAPITAL)
                {
                    return -6;
                }
            }
            else if (this.m_homeType > LogicVillageBackgroundData.HOME_TYPE_BUILDER_BASE)
            {
                return -7;
            }

            if (!level.HasVillageBackground(this.m_backgroundData, false))
            {
                return -3;
            }

            LogicVillageBackgroundData currentBackground = level.GetCurrentVillageBackground(this.m_homeType, this.m_stage);

            if (currentBackground == this.m_backgroundData)
            {
                return -4;
            }

            int townHallLevel = isBuilderBase ? level.GetHomeOwnerAvatar().GetVillage2TownHallLevel() : level.GetHomeOwnerAvatar().GetTownHallLevel();

            if (this.m_backgroundData.IsEnableByCalendar())
            {
                LogicCalendarEventVillageBackground calendarEvent = this.GetCalendarEvent(level);

                if (calendarEvent == null)
                {
                    return -13;
                }

                if (calendarEvent.GetHomeType() != this.m_homeType)
                {
                    return -10;
                }

                if (calendarEvent.GetRequiredTownHallLevel() > townHallLevel)
                {
                    return -11;
                }
            }
            else
            {
                if (this.m_backgroundData.GetHomeType() != this.m_homeType)
                {
                    return -5;
                }

                if (this.m_backgroundData.GetRequiredTownHallLevel() > townHallLevel)
                {
                    return -6;
                }
            }

            // Two stages never show the same scenery: they swap.
            for (int i = 0; i <= level.GetMaxUnlockedStage(isBuilderBase ? 1 : 0); i++)
            {
                if (i != this.m_stage && level.GetCurrentVillageBackground(this.m_homeType, i) == this.m_backgroundData)
                {
                    level.SetCurrentVillageBackground(currentBackground, this.m_homeType, i);
                    break;
                }
            }

            level.SetCurrentVillageBackground(this.m_backgroundData, this.m_homeType, this.m_stage);
            return 0;
        }

        private LogicCalendarEventVillageBackground GetCalendarEvent(LogicLevel level)
        {
            LogicArrayList<LogicCalendarEvent> events = level.GetCalendar().GetActiveCalendarEvents();

            for (int i = 0; i < events.Size(); i++)
            {
                if (events[i] is LogicCalendarEventVillageBackground calendarEvent && calendarEvent.GetVillageBackground() == this.m_backgroundData)
                {
                    return calendarEvent;
                }
            }

            return null;
        }
    }
}
