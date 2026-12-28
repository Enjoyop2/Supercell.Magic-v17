namespace Supercell.Magic.Logic.Command.Home
{
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Titan.DataStream;

    public sealed class LogicSetNewsStorySeenCommand : LogicCommand
    {
        private int m_lastNewsStorySeen;

        public override void Decode(ByteStream stream)
        {
            base.Decode(stream);
            this.m_lastNewsStorySeen = stream.ReadVInt();
        }

        public override void Encode(ChecksumEncoder encoder)
        {
            base.Encode(encoder);
            encoder.WriteVInt(this.m_lastNewsStorySeen);
        }

        public override LogicCommandType GetCommandType()
        {
            return LogicCommandType.SET_NEWS_STORY_SEEN;
        }

        public override int Execute(LogicLevel level)
        {
            if (level.GetState() != 1)
            {
                return -1;
            }

            if (level.GetLastNewsStorySeen() >= this.m_lastNewsStorySeen)
            {
                return -2;
            }

            level.SetLastNewsStorySeen(this.m_lastNewsStorySeen);
            return 0;
        }
    }
}