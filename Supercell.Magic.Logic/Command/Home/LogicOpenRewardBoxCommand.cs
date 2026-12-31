namespace Supercell.Magic.Logic.Command.Home
{
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Titan.DataStream;

    public sealed class LogicOpenRewardBoxCommand : LogicCommand
    {
        private int m_index;

        public override void Decode(ByteStream stream)
        {
            base.Decode(stream);
            this.m_index = stream.ReadVInt();
        }

        public override void Encode(ChecksumEncoder encoder)
        {
            base.Encode(encoder);
            encoder.WriteVInt(this.m_index);
        }

        public override LogicCommandType GetCommandType()
        {
            return LogicCommandType.OPEN_REWARD_BOX;
        }

        public override int Execute(LogicLevel level)
        {
            if (level.GetRewardBoxManager() == null)
                return -1;
            if (level.GetRewardBoxManager().GetUnopenedBoxCount() < 1)
            {
                return -2;
            }

            if ((uint) this.m_index >= level.GetRewardBoxManager().GetUnopenedBoxCount())
                return -3;

            level.GetRewardBoxManager().OpenBox(this.m_index, level.GetPlayerAvatar());
            return 0;
        }
    }
}
