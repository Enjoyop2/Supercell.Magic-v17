namespace Supercell.Magic.Logic.Command.Home
{
    using Supercell.Magic.Logic.Level;

    public sealed class LogicTakeAllianceWarSnapShotCommand : LogicCommand
    {
        public override LogicCommandType GetCommandType()
        {
            return LogicCommandType.TAKE_ALLIANCE_WAR_SNAP_SHOT;
        }

        public override int Execute(LogicLevel level)
        {
            level.GetHomeOwnerAvatarChangeListener().TakeAllianceWarSnapshot();
            return 0;
        }
    }
}
