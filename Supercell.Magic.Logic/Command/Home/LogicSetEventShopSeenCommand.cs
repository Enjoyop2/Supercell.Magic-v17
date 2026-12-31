namespace Supercell.Magic.Logic.Command.Home
{
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Titan.DataStream;

    public sealed class LogicSetEventShopSeenCommand : LogicCommand
    {
        private int m_lastSeen;
        private int m_eventId;

        public override void Decode(ByteStream stream)
        {
            base.Decode(stream);
            this.m_lastSeen = stream.ReadVInt();
            this.m_eventId = stream.ReadVInt();
        }

        public override void Encode(ChecksumEncoder encoder)
        {
            base.Encode(encoder);
            encoder.WriteVInt(this.m_lastSeen);
            encoder.WriteVInt(this.m_eventId);
        }

        public override int Execute(LogicLevel level)
        {
            if (level.GetCalendar()?.GetCalendarEventById(this.m_eventId) == null)
                return -1;
            level.GetLastSeenManager().SetEventShopSeen(this.m_eventId, this.m_lastSeen);
            return 0;
        }

        public override LogicCommandType GetCommandType()
        {
            return LogicCommandType.SET_EVENT_SHOP_SEEN;
        }
    }
}
