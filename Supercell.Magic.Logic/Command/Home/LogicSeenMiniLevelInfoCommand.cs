namespace Supercell.Magic.Logic.Command.Home
{
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Logic.Manager;

    public sealed class LogicSeenMiniLevelInfoCommand : LogicCommand
    {
        public override LogicCommandType GetCommandType()
        {
            return LogicCommandType.SEEN_MINI_LEVEL_INFO;
        }

        public override int Execute(LogicLevel level)
        {
            // v17.360.13 LogicSeenMiniLevelInfoCommand::execute (0x1008C824C)
            LogicMiniLevelManager miniLevelManager = level.GetMiniLevelManager();

            if (miniLevelManager.HasEverSeenInfoScreens())
            {
                return -2;
            }

            miniLevelManager.SetHasEverSeenInfoScreens(true);
            return 0;
        }
    }
}
