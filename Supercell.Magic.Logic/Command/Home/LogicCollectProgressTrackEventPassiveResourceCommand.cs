namespace Supercell.Magic.Logic.Command.Home
{
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Logic.Manager;

    public class LogicCollectProgressTrackEventPassiveResourceCommand : LogicCommand
    {
        public override int Execute(LogicLevel level)
        {
            LogicProgressTrackEventManager progressTrackEventManager = level.GetProgressTrackEventManager();

            if (!progressTrackEventManager.IsEventTrackActive())
            {
                return -1;
            }

            if (!progressTrackEventManager.CanCollectPassiveEventResource())
            {
                return -2;
            }

            progressTrackEventManager.CollectPassiveEventResource();
            return 0;
        }

        public override LogicCommandType GetCommandType()
        {
            return LogicCommandType.COLLECT_PROGRESS_TRACK_EVENT_PASSIVE_RESOURCE;
        }
    }
}
