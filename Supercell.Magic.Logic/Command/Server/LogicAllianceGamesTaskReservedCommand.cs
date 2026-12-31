namespace Supercell.Magic.Logic.Command.Server
{
    using Supercell.Magic.Logic.Avatar;
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Logic.Manager;
    using Supercell.Magic.Titan.DataStream;

    public class LogicAllianceGamesTaskReservedCommand : LogicServerCommand
    {
        private AllianceGamesTaskEntry m_taskEntry;

        public override void Decode(ByteStream stream)
        {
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
                return this.RejectTask(-2);
            }

            if (level.GetGameListener() == null)
            {
                return this.RejectTask(-1);
            }

            if (playerAvatar.GetChangeListener() == null)
            {
                return this.RejectTask(-3);
            }

            return this.m_taskEntry != null ? this.ReserveTask(level, playerAvatar) : this.RemoveTask(level, playerAvatar);
        }

        private int RejectTask(int result)
        {
            this.m_taskEntry = null;
            return result;
        }

        private int ReserveTask(LogicLevel level, LogicClientAvatar playerAvatar)
        {
            LogicTask task = this.m_taskEntry.GetTask();
            LogicTask currentTask = playerAvatar.GetAllianceGamesTask();

            if (task == null)
            {
                return this.RejectTask(-6);
            }

            if (level.GetState() != 1)
            {
                return this.RejectTask(-7);
            }

            if (currentTask != null)
            {
                LogicTaskProgress currentProgress = playerAvatar.GetAllianceGamesTaskProgress();

                if (currentProgress == null)
                {
                    return currentTask.GetInstanceId() != task.GetInstanceId() ? -10 : this.RejectTask(-5);
                }

                if (currentTask.GetInstanceId() != task.GetInstanceId() && currentProgress.GetExpirationTime() > level.GetGameMode().GetCurrentTime())
                {
                    return this.RejectTask(-11);
                }
            }

            playerAvatar.SetAllianceGamesTask(task);
            playerAvatar.GetAllianceGamesTaskProgress().SetExpirationTime(this.m_taskEntry.GetExpirationTime());

            LogicAllianceGamesManager allianceGamesManager = level.GetAllianceGamesManager();

            if (allianceGamesManager.GetJoinedAllianceId() == null)
            {
                allianceGamesManager.SetJoinedAllianceId(playerAvatar.GetAllianceId()?.Clone());
                allianceGamesManager.SetJoinedAllianceName(playerAvatar.GetAllianceName());
            }

            level.GetGameListener().AllianceGamesTaskReservationChanged(task, false, allianceGamesManager.GetLastParticipatedGamesId(), playerAvatar.GetAllianceGamesTaskProgress().GetExpirationTime());
            playerAvatar.GetChangeListener().AllianceGamesTaskChanged(task, playerAvatar.GetAllianceGamesTaskProgress().GetProgress(), -1);
            return 0;
        }

        private int RemoveTask(LogicLevel level, LogicClientAvatar playerAvatar)
        {
            LogicTaskProgress taskProgress = playerAvatar.GetAllianceGamesTaskProgress();

            int expiration = taskProgress?.GetExpirationTime() ?? -1;
            bool expired = taskProgress != null && level.GetGameMode().GetCurrentTime() >= expiration;
            LogicTask previous = expired ? playerAvatar.GetAllianceGamesTask() : null;
            if (taskProgress != null && !expired)
            {
                level.GetAllianceGamesManager().StartPersonalCooldown();
            }

            playerAvatar.SetAllianceGamesTask(null);
            level.GetGameListener().AllianceGamesTaskReservationChanged(previous, expired, level.GetAllianceGamesManager().GetLastParticipatedGamesId(), expiration);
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
