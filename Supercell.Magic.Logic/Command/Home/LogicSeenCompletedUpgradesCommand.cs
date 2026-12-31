namespace Supercell.Magic.Logic.Command.Home
{
    using Supercell.Magic.Logic.Level;

    public sealed class LogicSeenCompletedUpgradesCommand : LogicCommand
    {
        public override LogicCommandType GetCommandType()
        {
            return LogicCommandType.SEEN_COMPLETED_UPGRADES;
        }

        public override int Execute(LogicLevel level)
        {
            level.ClearUpgradesCompletedAway();
            return 0;
        }
    }
}
