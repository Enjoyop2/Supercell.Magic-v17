namespace Supercell.Magic.Logic.Command.Home
{
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Titan.DataStream;

    public sealed class LogicEventSeenCommand : LogicCommand
    {
        private int m_timestamp;

        public override void Decode(ByteStream stream)
        {
            base.Decode(stream);
            this.m_timestamp = stream.ReadVInt();
        }

        public override void Encode(ChecksumEncoder encoder)
        {
            base.Encode(encoder);
            encoder.WriteVInt(this.m_timestamp);
        }

        public override LogicCommandType GetCommandType()
        {
            return LogicCommandType.EVENT_SEEN;
        }

        public override void Destruct()
        {
            base.Destruct();
        }

        public override int Execute(LogicLevel level)
        {
            level.GetGameMode().GetCalendar().SetLastSeenTime(this.m_timestamp);
            return 0;
        }
    }
}