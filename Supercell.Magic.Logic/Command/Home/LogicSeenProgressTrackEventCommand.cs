namespace Supercell.Magic.Logic.Command.Home
{
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Logic.Manager;

    public class LogicSeenProgressTrackEventCommand : LogicCommand
    {
        public override int Execute(LogicLevel level)
        {
            LogicProgressTrackEventManager progressTrackEventManager = level.GetProgressTrackEventManager();

            if (progressTrackEventManager.GetActiveEvent() == null)
            {
                return -1;
            }

            if (progressTrackEventManager.HasSeenEventStart())
            {
                return -2;
            }

            progressTrackEventManager.SetSeenEventStart(true);
            return 0;
        }

        public override LogicCommandType GetCommandType()
        {
            return LogicCommandType.SEEN_PROGRESS_TRACK_EVENT;
        }
    }
}
