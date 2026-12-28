namespace Supercell.Magic.Logic.Command.Home
{
    using Supercell.Magic.Logic.Level;

    /// <summary>The home is saved for the war of the clan.</summary>
    public sealed class LogicTakeAllianceWarSnapShotCommand : LogicCommand
    {
        public override LogicCommandType GetCommandType()
        {
            return LogicCommandType.TAKE_ALLIANCE_WAR_SNAP_SHOT;
        }

        public override int Execute(LogicLevel level)
        {
            // v17.360.13 LogicTakeAllianceWarSnapShotCommand::execute (0x100934054)
            level.GetHomeOwnerAvatarChangeListener().Slot480();
            return 0;
        }
    }
}
