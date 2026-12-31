namespace Supercell.Magic.Logic.Command.Server
{
    using Supercell.Magic.Logic.Avatar;
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Logic.Manager;
    using Supercell.Magic.Titan.DataStream;

    public class LogicAllianceGamesTaskEndChangedCommand : LogicServerCommand
    {
        private int m_taskId = -1;
        private int m_expirationTime;

        public override void Decode(ByteStream stream)
        {
            this.m_taskId = stream.ReadInt();
            this.m_expirationTime = stream.ReadInt();
            base.Decode(stream);
        }

        public override void Encode(ChecksumEncoder encoder)
        {
            encoder.WriteInt(this.m_taskId);
            encoder.WriteInt(this.m_expirationTime);
            base.Encode(encoder);
        }

        public override int Execute(LogicLevel level)
        {
            LogicClientAvatar playerAvatar = level.GetPlayerAvatar();

            if (this.m_taskId == -1)
            {
                return -1;
            }

            if (this.m_expirationTime < 1 || playerAvatar == null)
            {
                return -2;
            }

            if (level.GetAllianceGamesManager().GetParticipationStatus() != LogicAllianceGamesManager.STATUS_PARTICIPATING)
            {
                return -3;
            }

            LogicTask task = playerAvatar.GetAllianceGamesTask();
            LogicTaskProgress taskProgress = playerAvatar.GetAllianceGamesTaskProgress();

            if (task == null)
            {
                return -4;
            }

            if (task.GetInstanceId() != this.m_taskId)
            {
                return -5;
            }

            if (taskProgress == null)
            {
                return -6;
            }

            if (playerAvatar.GetChangeListener() == null)
            {
                return -7;
            }

            if (level.GetState() != 1)
            {
                return -8;
            }

            if (taskProgress.GetExpirationTime() > this.m_expirationTime)
            {
                return -9;
            }

            taskProgress.SetExpirationTime(this.m_expirationTime);
            playerAvatar.GetChangeListener().AllianceGamesTaskChanged(task, taskProgress.GetProgress(), this.m_expirationTime);
            return 0;
        }

        public override LogicCommandType GetCommandType()
        {
            return LogicCommandType.ALLIANCE_GAMES_TASK_END_CHANGED;
        }

        public int GetTaskId() => this.m_taskId;

        public void SetTaskId(int value) => this.m_taskId = value;

        public int GetExpirationTime() => this.m_expirationTime;

        public void SetExpirationTime(int value) => this.m_expirationTime = value;
    }
}
