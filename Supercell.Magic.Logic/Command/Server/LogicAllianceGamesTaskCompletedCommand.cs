namespace Supercell.Magic.Logic.Command.Server
{
    using Supercell.Magic.Logic.Avatar;
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Titan.DataStream;

    public class LogicAllianceGamesTaskCompletedCommand : LogicServerCommand
    {
        private LogicTask m_task;

        public override void Decode(ByteStream stream)
        {
            this.m_task = new LogicTask();
            this.m_task.Decode(stream);
            base.Decode(stream);
        }

        public override void Encode(ChecksumEncoder encoder)
        {
            this.m_task.Encode(encoder);
            base.Encode(encoder);
        }

        public override int Execute(LogicLevel level)
        {
            LogicClientAvatar playerAvatar = level.GetPlayerAvatar();

            if (this.m_task == null)
            {
                return -1;
            }

            if (playerAvatar == null)
            {
                return -2;
            }

            level.GetAllianceGamesManager().AddPersonalScore(this.m_task.GetPoints());
            playerAvatar.SetAllianceGamesTask(null);
            level.GetGameListener().FinishCompletingAllianceGamesTask(this.m_task);
            return 0;
        }

        public override LogicCommandType GetCommandType()
        {
            return LogicCommandType.ALLIANCE_GAMES_TASK_COMPLETED;
        }

        public LogicTask GetTask() => this.m_task;

        public void SetTask(LogicTask value) => this.m_task = value;
    }
}
