namespace Supercell.Magic.Logic.Command.Home
{
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Logic.Manager;

    /// <summary>The player has seen the practice levels.</summary>
    public sealed class LogicSeenPracticeLevelsCommand : LogicCommand
    {
        public override LogicCommandType GetCommandType()
        {
            return LogicCommandType.SEEN_PRACTICE_LEVELS;
        }

        public override int Execute(LogicLevel level)
        {
            // v17.360.13 LogicSeenPracticeLevelsCommand::execute (0x1008CA0F4)
            // Game.i64 returns -1 when the reengagement flow is off (LogicReengagementManager +112), but it is always on.
            level.GetReengagementManager().SetValue116(true);
            return 0;
        }
    }
}
