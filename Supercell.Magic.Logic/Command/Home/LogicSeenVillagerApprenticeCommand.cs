namespace Supercell.Magic.Logic.Command.Home
{
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Titan.DataStream;

    public sealed class LogicSeenVillagerApprenticeCommand : LogicCommand
    {
        private int m_type;

        public override void Decode(ByteStream stream)
        {
            base.Decode(stream);
            this.m_type = stream.ReadVInt();
        }

        public override void Encode(ChecksumEncoder encoder)
        {
            base.Encode(encoder);
            encoder.WriteVInt(this.m_type);
        }

        public override LogicCommandType GetCommandType()
        {
            return LogicCommandType.SEEN_VILLAGER_APPRENTICE;
        }

        public override void Destruct()
        {
            base.Destruct();
        }

        public override int Execute(LogicLevel level)
        {
            if (level.GetVillagerApprenticeManager().GetHasSeenVillagerApprentice(this.m_type))
            {
                return -2;
            }

            level.GetVillagerApprenticeManager().SetHasSeenVillagerApprentice(this.m_type, true);
            return 0;
        }
    }
}
