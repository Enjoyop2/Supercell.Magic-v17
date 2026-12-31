namespace Supercell.Magic.Logic.Command.Home
{
    using Supercell.Magic.Logic.Calendar;
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Titan.DataStream;
    using Supercell.Magic.Titan.Util;

    public sealed class LogicConfirmCalendarEventCommand : LogicCommand
    {
        private string m_gameEvent = string.Empty;

        public override void Decode(ByteStream stream)
        {
            base.Decode(stream);
            this.m_gameEvent = stream.ReadStringReference(900000);
        }

        public override void Encode(ChecksumEncoder encoder)
        {
            base.Encode(encoder);
            encoder.WriteStringReference(this.m_gameEvent);
        }

        public override int Execute(LogicLevel level)
        {
            if (level == null || level.GetState() != 1 &&
                (level.GetCapitalDistrict() != null || level.GetMissionManager().IsTutorialCompleted()))
                return -1;
            var events = new LogicArrayList<LogicCalendarEvent>();
            level.GetCalendar().GetActiveCalendarEventsOfType(59, events);
            if (events.Size() == 0)
                return -4;
            for (int i = 0; i < events.Size(); i++)
            {
                if (events[i] != null && events[i].GetGameEvent() == this.m_gameEvent)
                {
                    var player = level.GetPlayerAvatar();
                    if (player.GetVariableById(166) == events[i].GetId())
                        return -2;
                    player.SetVariableById(166, events[i].GetId());
                    return 0;
                }
            }
            return -5;
        }

        public override LogicCommandType GetCommandType()
        {
            return LogicCommandType.CONFIRM_CALENDAR_EVENT;
        }
    }
}
