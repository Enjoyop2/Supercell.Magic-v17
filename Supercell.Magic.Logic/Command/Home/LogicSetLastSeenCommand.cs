namespace Supercell.Magic.Logic.Command.Home
{
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Titan.DataStream;

    public class LogicSetLastSeenCommand : LogicCommand
    {
        private int m_value;
        private int m_seenType;

        public override void Decode(ByteStream stream)
        {
            base.Decode(stream);
            this.m_value = stream.ReadVInt();
            this.m_seenType = stream.ReadVInt();
        }

        public override void Encode(ChecksumEncoder encoder)
        {
            base.Encode(encoder);
            encoder.WriteVInt(this.m_value);
            encoder.WriteVInt(this.m_seenType);
        }

        public override int Execute(LogicLevel level)
        {
            return level.GetLastSeenManager().SetLastSeen(this.m_seenType, this.m_value) ? 0 : -1;
        }

        public override LogicCommandType GetCommandType()
        {
            return LogicCommandType.SET_LAST_SEEN;
        }
    }
}
