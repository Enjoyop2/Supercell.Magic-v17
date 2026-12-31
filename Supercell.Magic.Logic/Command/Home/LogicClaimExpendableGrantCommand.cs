namespace Supercell.Magic.Logic.Command.Home
{
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Titan.DataStream;

    public sealed class LogicClaimExpendableGrantCommand : LogicCommand
    {
        private int m_eventId;
        private int m_expendableId;

        public override void Decode(ByteStream stream)
        {
            base.Decode(stream);
            this.m_eventId = stream.ReadInt();
            this.m_expendableId = stream.ReadInt();
        }

        public override void Encode(ChecksumEncoder encoder)
        {
            base.Encode(encoder);
            encoder.WriteInt(this.m_eventId);
            encoder.WriteInt(this.m_expendableId);
        }

        public override int Execute(LogicLevel level)
        {
            var active = level.GetCalendar().GetCalendarEventById(this.m_eventId);
            if (active == null)
                return -1;
            if (!active.HasExpendable(this.m_expendableId))
                return -2;
            return active.ActivateExpendable(level, this.m_expendableId) < 0 ? -3 : 0;
        }

        public override LogicCommandType GetCommandType()
        {
            return LogicCommandType.CLAIM_EXPENDABLE_GRANT;
        }
    }
}
