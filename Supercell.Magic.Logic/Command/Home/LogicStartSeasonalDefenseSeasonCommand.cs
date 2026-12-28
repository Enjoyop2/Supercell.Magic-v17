namespace Supercell.Magic.Logic.Command.Home
{
    using Supercell.Magic.Logic.Calendar;
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Logic.Manager;
    using Supercell.Magic.Titan.DataStream;

    /// <summary>A season of the seasonal defense began while the player plays.</summary>
    public sealed class LogicStartSeasonalDefenseSeasonCommand : LogicCommand
    {
        private int m_eventId;
        private bool m_eligible;

        public override void Decode(ByteStream stream)
        {
            // v17.360.13 LogicStartSeasonalDefenseSeasonCommand::decode (0x100926DB4)
            base.Decode(stream);
            this.m_eligible = stream.ReadBoolean();
            this.m_eventId = stream.ReadVInt();
        }

        public override void Encode(ChecksumEncoder encoder)
        {
            base.Encode(encoder);
            encoder.WriteBoolean(this.m_eligible);
            encoder.WriteVInt(this.m_eventId);
        }

        public override LogicCommandType GetCommandType()
        {
            return LogicCommandType.START_SEASONAL_DEFENSE_SEASON;
        }

        public override int Execute(LogicLevel level)
        {
            // v17.360.13 LogicStartSeasonalDefenseSeasonCommand::execute (0x100926C40)
            LogicSeasonalDefenseManager seasonalDefenseManager = level.GetSeasonalDefenseManager();
            LogicCalendarEventSeasonalDefense calendarEvent = seasonalDefenseManager.FindSeasonById(this.m_eventId);

            if (calendarEvent == null)
            {
                return -1;
            }

            if (!calendarEvent.IsActive(level.GetGameMode().GetCurrentTime()))
            {
                return -2;
            }

            if (this.m_eligible)
            {
                if (!seasonalDefenseManager.CanStartSeason(calendarEvent, false))
                {
                    return -3;
                }

                seasonalDefenseManager.StartSeason(calendarEvent);
            }
            else
            {
                if (!seasonalDefenseManager.CanHandleIneligibleSeasonStarted(calendarEvent, false))
                {
                    return -4;
                }

                seasonalDefenseManager.IneligibleSeasonStarted(calendarEvent);
            }

            return 0;
        }
    }
}
