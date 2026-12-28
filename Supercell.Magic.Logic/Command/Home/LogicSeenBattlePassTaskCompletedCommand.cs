namespace Supercell.Magic.Logic.Command.Home
{
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Logic.Manager;
    using Supercell.Magic.Titan.DataStream;

    public class LogicSeenBattlePassTaskCompletedCommand : LogicCommand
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
            LogicBattlePassManager battlePassManager = level.GetBattlePassManager();

            if (battlePassManager.GetSeason() == null)
            {
                return -1;
            }

            LogicTaskInfo taskInfo = battlePassManager.GetTaskWithId(this.m_taskId);

            if (taskInfo == null)
            {
                return -2;
            }

            if (!battlePassManager.IsTaskCompletionUnseen(taskInfo))
            {
                return -3;
            }

            battlePassManager.MarkTaskCompletionSeen(taskInfo);
            return 0;
        }

        public override LogicCommandType GetCommandType()
        {
            return LogicCommandType.SEEN_BATTLE_PASS_TASK_COMPLETED;
        }
    }
}
