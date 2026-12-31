namespace Supercell.Magic.Logic.Command.Home
{
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Titan.DataStream;

    public sealed class LogicPurchaseEventPassTierCommand : LogicCommand
    {
        private int m_tier = -1;
        private int m_eventId = -1;

        public override void Decode(ByteStream stream)
        {
            base.Decode(stream);
            this.m_tier = stream.ReadVInt();
            this.m_eventId = stream.ReadVInt();
        }

        public override void Encode(ChecksumEncoder encoder)
        {
            base.Encode(encoder);
            encoder.WriteVInt(this.m_tier);
            encoder.WriteVInt(this.m_eventId);
        }

        public override int Execute(LogicLevel level)
        {
            var active = level?.GetCalendar()?.GetCalendarEventById(this.m_eventId);
            if (active == null)
                return 10;
            if (active.GetCalendarEventType() != 56)
                return 2;
            if (!active.IsCurrentPass(level) ||
                level.GetGameMode() == null || !active.IsActive(level.GetGameMode().GetCurrentTime()))
                return 1;
            return active.PurchaseTier(this.m_eventId, this.m_tier);
        }

        public override LogicCommandType GetCommandType()
        {
            return LogicCommandType.PURCHASE_EVENT_PASS_TIER;
        }
    }
}
