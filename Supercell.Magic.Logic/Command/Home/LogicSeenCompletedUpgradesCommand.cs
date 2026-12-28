namespace Supercell.Magic.Logic.Command.Home
{
    using Supercell.Magic.Logic.Level;

    /// <summary>The player has seen the upgrades that finished while away.</summary>
    public sealed class LogicSeenCompletedUpgradesCommand : LogicCommand
    {
        public override LogicCommandType GetCommandType()
        {
            return LogicCommandType.SEEN_COMPLETED_UPGRADES;
        }

        public override int Execute(LogicLevel level)
        {
            // v17.360.13 LogicSeenCompletedUpgradesCommand::execute (0x1008C735C)
            level.ClearUpgradesCompletedAway();
            return 0;
        }
    }
}
