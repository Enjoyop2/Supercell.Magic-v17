namespace Supercell.Magic.Servers.Battle.Logic.Mode.Listener
{
    using Supercell.Magic.Logic.Command;
    using Supercell.Magic.Logic.Command.Listener;
    using Supercell.Magic.Logic.Mode;

    using Supercell.Magic.Titan.Util;

    public class ServerCommandStorage : LogicCommandManagerListener
    {
        private readonly GameMode m_gameMode;
        private readonly LogicGameMode m_logicGameMode;
        private LogicArrayList<LogicCommand> m_executed;

        public ServerCommandStorage(GameMode gameMode, LogicGameMode logicGameMode)
        {
            this.m_gameMode = gameMode;
            this.m_logicGameMode = logicGameMode;
        }

        public override void Destruct()
        {
            base.Destruct();
        }

        public override void CommandExecuted(LogicCommand command)
        {
            // LogicCommandManager notifies this listener at the same point that it records the replay.
            (this.m_executed ??= new LogicArrayList<LogicCommand>()).Add(command);
        }

        public LogicArrayList<LogicCommand> RemoveExecutedCommands()
        {
            var executed = this.m_executed;
            this.m_executed = null;
            return executed;
        }
        
        public void CheckExecutableServerCommands(int endSubTick, LogicArrayList<LogicCommand> commands)
        {
            for (int i = 0; i < commands.Size(); i++)
            {
                LogicCommand command = commands[i];
                
                if (command.IsServerCommand())
                    commands.Remove(i--);
            }
        }
    }
}