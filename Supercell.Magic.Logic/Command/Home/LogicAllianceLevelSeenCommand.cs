namespace Supercell.Magic.Logic.Command.Home
{
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Titan.DataStream;

    public sealed class LogicAllianceLevelSeenCommand : LogicCommand
    {
        private int m_allianceLevel;

        public override void Decode(ByteStream stream)
        {
            base.Decode(stream);
            this.m_allianceLevel = stream.ReadVInt();
        }

        public override void Encode(ChecksumEncoder encoder)
        {
            base.Encode(encoder);
            encoder.WriteVInt(this.m_allianceLevel);
        }

        public override LogicCommandType GetCommandType()
        {
            return LogicCommandType.ALLIANCE_LEVEL_SEEN;
        }

        public override void Destruct()
        {
            base.Destruct();
        }

        public override int Execute(LogicLevel level)
        {
            level.SetLastSeenAllianceLevel(this.m_allianceLevel);
            return 0;
        }
    }
}