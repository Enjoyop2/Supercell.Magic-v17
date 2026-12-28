namespace Supercell.Magic.Servers.Home.Logic.Mode.Listener
{
    using Supercell.Magic.Logic.Command;
    using Supercell.Magic.Logic.Command.Home;
    using Supercell.Magic.Logic.Command.Listener;
    using Supercell.Magic.Logic.Command.Server;
    using Supercell.Magic.Logic.Mode;

    using Supercell.Magic.Titan.Util;

    public class ServerCommandStorage : LogicCommandManagerListener
    {
        private readonly GameMode m_gameMode;
        private readonly LogicGameMode m_logicGameMode;
        private readonly LogicArrayList<LogicServerCommand> m_bufferedServerCommands;
        private readonly LogicArrayList<LogicServerCommand> m_executedServerCommands;
        private readonly LogicArrayList<LogicMessageWrapperCommand> m_executedMessages;

        public ServerCommandStorage(GameMode gameMode, LogicGameMode logicGameMode)
        {
            this.m_gameMode = gameMode;
            this.m_logicGameMode = logicGameMode;
            this.m_bufferedServerCommands = new LogicArrayList<LogicServerCommand>();
            this.m_executedServerCommands = new LogicArrayList<LogicServerCommand>();
            this.m_executedMessages = new LogicArrayList<LogicMessageWrapperCommand>();
        }

        public override void Destruct()
        {
            base.Destruct();
            this.m_bufferedServerCommands.Clear();
        }

        internal System.Collections.Generic.List<int> RejectedDonations { get; private set; } = new();

        internal System.Collections.Generic.List<int> TakeRejectedDonations()
        {
            var rejected = this.RejectedDonations;
            this.RejectedDonations = new();
            return rejected;
        }

        public override void CommandExecuted(LogicCommand command)
        {
            // An echo can already be scheduled later in this same turn. Native score
            // commands re-enable the personal reward, even after a successful claim.
            if (command is LogicClaimGamesPersonalRewardCommand or LogicAllianceGamesParticipateCommand)
            {
                var scheduled = this.m_logicGameMode.GetCommandManager().GetCommandList();
                for (int i = this.m_bufferedServerCommands.Size() - 1; i >= 0; i--)
                {
                    var pending = this.m_bufferedServerCommands[i];
                    if (!IsGamesScore(pending))
                        continue;
                    int index = scheduled.IndexOf(pending);
                    if (index >= 0)
                        scheduled.Remove(index);
                    this.m_bufferedServerCommands.Remove(i);
                    this.m_executedServerCommands.Add(pending);
                }
            }

            if (command.IsServerCommand())
            {
                if (command is LogicDonateAllianceUnitCommand && this.m_gameMode.GetPlayerAvatar().GetChangeListener() is AvatarChangeListener listener)
                    listener.FinishDonation();
                if (command is LogicAllianceUnitReceivedCommand received &&
                    this.m_gameMode.GetPlayerAvatar().GetChangeListener() is AvatarChangeListener { DonationRejected: true } recipient)
                {
                    this.RejectedDonations.Add(received.GetId());
                    recipient.DonationRejected = false;
                }
                this.m_bufferedServerCommands.Remove(this.m_bufferedServerCommands.IndexOf((LogicServerCommand) command));
                this.m_executedServerCommands.Add((LogicServerCommand) command);
            }
            else if (command is LogicMessageWrapperCommand message)
            {
                this.m_executedMessages.Add(message);
            }
        }

        private static bool IsGamesScore(LogicServerCommand command)
        {
            return command is LogicAllianceGamesUpdatePlayerScoreCommand or LogicAllianceGamesUpdateAllianceProgressCommand
                or LogicAllianceGamesTaskCompletedCommand;
        }

        private bool HasReservation(int id)
        {
            if (this.m_logicGameMode.GetLevel().GetPlayerAvatar()?.GetAllianceGamesTask()?.InstanceId == id)
                return true;
            for (int i = 0; i < this.m_bufferedServerCommands.Size(); i++)
                if (this.m_bufferedServerCommands[i] is LogicAllianceGamesTaskReservedCommand pending &&
                    pending.GetTaskEntry()?.GetTask()?.InstanceId == id)
                    return true;
            return false;
        }

        public bool AddServerCommand(LogicServerCommand serverCommand)
        {
            // Stream re-offers the same owned task after reconnect. Reapplying it
            // would reset the native player's current progress to zero.
            if (serverCommand is LogicAllianceGamesTaskReservedCommand pick &&
                pick.GetTaskEntry()?.GetTask() is { } task && this.HasReservation(task.InstanceId))
            {
                this.m_executedServerCommands.Add(serverCommand);
                return false;
            }
            if (IsGamesScore(serverCommand))
            {
                var games = this.m_logicGameMode.GetLevel().GetAllianceGamesManager();
                int current = games.GetLastParticipatedGamesId();
                if (serverCommand is LogicAllianceGamesUpdatePlayerScoreCommand personal && personal.GetGamesId() != current ||
                    serverCommand is LogicAllianceGamesUpdateAllianceProgressCommand progress && progress.GetValue24() != current ||
                    games.Save().GetJSONNumber("personal_reward_threshold").GetIntValue() >= 0)
                {
                    this.m_executedServerCommands.Add(serverCommand);
                    return false;
                }
            }
            if (serverCommand is LogicDonateAllianceWarUnitCommand donation)
            {
                var approved = new ReservedWarDonationCommand(donation, this.m_gameMode.GetPlayerAvatar());
                if (!approved.Valid(this.m_gameMode.GetPlayerAvatar()))
                {
                    this.m_executedServerCommands.Add(serverCommand);
                    return false;
                }
                serverCommand = approved;
            }
            this.m_bufferedServerCommands.Add(serverCommand);
            return true;
        }

        public bool GetAwaitingExecutionOfCommandType(LogicCommandType type)
        {
            for (int i = 0; i < this.m_bufferedServerCommands.Size(); i++)
            {
                if (this.m_bufferedServerCommands[i].GetCommandType() == type)
                    return true;
            }

            return false;
        }

        public LogicArrayList<LogicServerCommand> RemoveExecutedServerCommands()
        {
            LogicArrayList<LogicServerCommand> arrayList = new LogicArrayList<LogicServerCommand>();
            arrayList.AddAll(this.m_executedServerCommands);
            this.m_executedServerCommands.Clear();
            return arrayList;
        }

        public LogicArrayList<LogicMessageWrapperCommand> RemoveExecutedMessages()
        {
            LogicArrayList<LogicMessageWrapperCommand> arrayList = new LogicArrayList<LogicMessageWrapperCommand>();
            arrayList.AddAll(this.m_executedMessages);
            this.m_executedMessages.Clear();
            return arrayList;
        }

        public bool CheckExecutableServerCommands(int endSubTick, LogicArrayList<LogicCommand> commands)
        {
            for (int i = 0; i < commands.Size(); i++)
            {
                LogicCommand command = commands[i];
                
                if (command.IsServerCommand())
                {
                    // The only server command acknowledged during combat is the frozen next stage.
                    // Reject late or future echoes before they can mark the offered command as scheduled.
                    if (this.m_logicGameMode.GetState() != 1 &&
                        (!this.m_gameMode.IsBuilderBaseAttack() || command is not LogicBuilderBaseBattleNextStageCommand ||
                         this.m_logicGameMode.GetValue84() != 0 || command.GetExecuteSubTick() < this.m_logicGameMode.GetLevel().GetLogicTime().GetTick() ||
                         command.GetExecuteSubTick() >= endSubTick))
                    {
                        commands.Remove(i--);
                        continue;
                    }
                    
                    LogicServerCommand serverCommand = (LogicServerCommand) command;
                    LogicServerCommand bufferedServerCommand = null;

                    for (int j = 0; j < this.m_bufferedServerCommands.Size(); j++)
                    {
                        LogicServerCommand tmp = this.m_bufferedServerCommands[j];

                        if (tmp.GetId() == serverCommand.GetId())
                        {
                            bufferedServerCommand = tmp;
                        }
                    }

                    if (bufferedServerCommand == null || bufferedServerCommand.GetCommandType() != serverCommand.GetCommandType() ||
                        bufferedServerCommand.GetExecuteSubTick() != -1 && bufferedServerCommand.GetExecuteSubTick() >= this.m_logicGameMode.GetLevel().GetLogicTime().GetTick())
                    {
                        commands.Remove(i--);
                        continue;
                    }

                    if (bufferedServerCommand is ReservedWarDonationCommand reserved && !reserved.Valid(this.m_gameMode.GetPlayerAvatar()))
                    {
                        this.CommandExecuted(reserved);
                        return false;
                    }

                    bufferedServerCommand.SetExecuteSubTick(serverCommand.GetExecuteSubTick());
                    commands[i] = bufferedServerCommand;
                }
            }
            return true;
        }
    }
}