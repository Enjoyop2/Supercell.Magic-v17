namespace Supercell.Magic.Logic.Command.Home
{
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Titan.DataStream;

    public class LogicSetLastSeenFinishedTaskCommand : LogicCommand
    {
        private int m_taskId;

        public override void Decode(ByteStream stream)
        {
            base.Decode(stream);
            this.m_taskId = stream.ReadInt();
        }

        public override void Encode(ChecksumEncoder encoder)
        {
            base.Encode(encoder);
            encoder.WriteInt(this.m_taskId);
        }

        public override int Execute(LogicLevel level)
        {
            if (level.GetState() != 1)
            {
                return -1;
            }

            level.GetAllianceGamesManager().SetLastSeenFinishedTaskId(this.m_taskId);
            return 0;
        }

        public override LogicCommandType GetCommandType()
        {
            return LogicCommandType.SET_LAST_SEEN_FINISHED_TASK;
        }
    }
}
