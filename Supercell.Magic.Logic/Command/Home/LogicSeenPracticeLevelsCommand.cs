namespace Supercell.Magic.Logic.Command.Home
{
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Logic.Manager;

    public sealed class LogicSeenPracticeLevelsCommand : LogicCommand
    {
        public override LogicCommandType GetCommandType()
        {
            return LogicCommandType.SEEN_PRACTICE_LEVELS;
        }

        public override int Execute(LogicLevel level)
        {
            level.GetReengagementManager().SetPracticeLevelsSeen(true);
            return 0;
        }
    }
}
