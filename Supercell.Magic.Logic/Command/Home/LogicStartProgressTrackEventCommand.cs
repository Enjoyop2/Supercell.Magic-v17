namespace Supercell.Magic.Logic.Command.Home
{
    using Supercell.Magic.Logic.Calendar;
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Logic.Manager;
    using Supercell.Magic.Titan.DataStream;

    public class LogicStartProgressTrackEventCommand : LogicCommand
    {
        private int m_eventId;

        public override void Decode(ByteStream stream)
        {
            base.Decode(stream);
            this.m_eventId = stream.ReadVInt();
        }

        public override void Encode(ChecksumEncoder encoder)
        {
            base.Encode(encoder);
            encoder.WriteVInt(this.m_eventId);
        }

        public override int Execute(LogicLevel level)
        {
            LogicCalendarEventProgressTrack calendarEvent = LogicProgressTrackEventManager.FindEventById(level.GetCalendar(), this.m_eventId);

            if (calendarEvent == null)
            {
                return -1;
            }

            int currentTime = level.GetGameMode().GetCurrentTime();

            if (!calendarEvent.IsActive(currentTime))
            {
                return -2;
            }

            LogicProgressTrackEventManager progressTrackEventManager = level.GetProgressTrackEventManager();

            if (!progressTrackEventManager.CanStartEvent(calendarEvent))
            {
                return -3;
            }

            progressTrackEventManager.StartEvent(calendarEvent, currentTime);
            return 0;
        }

        public override LogicCommandType GetCommandType()
        {
            return LogicCommandType.START_PROGRESS_TRACK_EVENT;
        }
    }
}
