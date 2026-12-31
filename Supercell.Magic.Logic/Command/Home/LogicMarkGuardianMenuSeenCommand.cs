namespace Supercell.Magic.Logic.Command.Home
{
    using Supercell.Magic.Logic.Level;

    public sealed class LogicMarkGuardianMenuSeenCommand : LogicCommand
    {
        public override int Execute(LogicLevel level)
        {
            if (level == null)
                return -1;
            var manager = level?.GetGuardianManager();
            if (manager == null)
                return -2;
            manager.SetMenuSeen(true);
            return 0;
        }

        public override LogicCommandType GetCommandType()
        {
            return LogicCommandType.MARK_GUARDIAN_MENU_SEEN;
        }
    }
}
