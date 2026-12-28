namespace Supercell.Magic.Logic.Command.Server
{
    using Supercell.Magic.Logic.Avatar;
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Logic.Manager;
    using Supercell.Magic.Titan.DataStream;

    /// <summary>The clan gave the player a task, or took the one that he had.</summary>
    public class LogicAllianceGamesTaskReservedCommand : LogicServerCommand
    {
        private AllianceGamesTaskEntry m_taskEntry;

        public override void Decode(ByteStream stream)
        {
            this.m_taskEntry = null;

            if (stream.ReadBoolean())
            {
                this.m_taskEntry = new AllianceGamesTaskEntry();
                this.m_taskEntry.Decode(stream);
            }

            base.Decode(stream);
        }

        public override void Encode(ChecksumEncoder encoder)
        {
            encoder.WriteBoolean(this.m_taskEntry != null);
            this.m_taskEntry?.Encode(encoder);
            base.Encode(encoder);
        }

        public override int Execute(LogicLevel level)
        {
            LogicClientAvatar playerAvatar = level.GetPlayerAvatar();

            if (playerAvatar == null)
            {
                return -2;
            }

            if (level.GetGameListener() == null)
            {
                return -1;
            }

            if (playerAvatar.GetChangeListener() == null)
            {
                return -3;
            }

            return this.m_taskEntry != null ? this.ReserveTask(level, playerAvatar) : this.RemoveTask(level, playerAvatar);
        }

        private int ReserveTask(LogicLevel level, LogicClientAvatar playerAvatar)
        {
            LogicTask task = this.m_taskEntry.GetTask();
            LogicTask currentTask = playerAvatar.GetAllianceGamesTask();

            if (task == null)
            {
                return -6;
            }

            if (level.GetState() != 1)
            {
                return -7;
            }

            if (currentTask != null)
            {
                LogicTaskProgress currentProgress = playerAvatar.GetAllianceGamesTaskProgress();

                if (currentProgress == null)
                {
                    return currentTask.InstanceId != task.InstanceId ? -10 : -5;
                }

                if (currentTask.InstanceId != task.InstanceId && currentProgress.GetExpirationTime() > level.GetGameMode().GetCurrentTime())
                {
                    return -11;
                }
            }

            playerAvatar.SetAllianceGamesTask(task);
            playerAvatar.GetAllianceGamesTaskProgress().SetExpirationTime(this.m_taskEntry.GetExpirationTime());

            LogicAllianceGamesManager allianceGamesManager = level.GetAllianceGamesManager();

            // The first task ties the player to the clan until the games are over.
            if (allianceGamesManager.GetJoinedAllianceId() == null)
            {
                allianceGamesManager.SetJoinedAllianceId(playerAvatar.GetAllianceId()?.Clone());
                allianceGamesManager.SetJoinedAllianceName(playerAvatar.GetAllianceName());
            }

            playerAvatar.GetChangeListener().AllianceGamesTaskChanged(task, playerAvatar.GetAllianceGamesTaskProgress().GetProgress(), -1);
            return 0;
        }

        private int RemoveTask(LogicLevel level, LogicClientAvatar playerAvatar)
        {
            LogicTaskProgress taskProgress = playerAvatar.GetAllianceGamesTaskProgress();

            if (taskProgress != null && level.GetGameMode().GetCurrentTime() < taskProgress.GetExpirationTime())
            {
                level.GetAllianceGamesManager().StartPersonalCooldown();
            }

            playerAvatar.SetAllianceGamesTask(null);
            playerAvatar.GetChangeListener().AllianceGamesTaskChanged(null, 0, -1);
            return 0;
        }

        public override LogicCommandType GetCommandType()
        {
            return LogicCommandType.ALLIANCE_GAMES_TASK_RESERVED;
        }

        public AllianceGamesTaskEntry GetTaskEntry() => this.m_taskEntry;

        public void SetTaskEntry(AllianceGamesTaskEntry value) => this.m_taskEntry = value;
    }
}
