namespace Supercell.Magic.Logic.Command.Home
{
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Logic.Manager;

    public class LogicClaimProgressTrackEventExtraTokensCommand : LogicCommand
    {
        public override int Execute(LogicLevel level)
        {
            LogicProgressTrackEventManager progressTrackEventManager = level.GetProgressTrackEventManager();

            if (!progressTrackEventManager.IsEventShopActive())
            {
                return -1;
            }

            if (progressTrackEventManager.HasClaimedAllExtraTokens())
            {
                return -2;
            }

            if (!progressTrackEventManager.HasCompletedEvent() || !progressTrackEventManager.CanClaimExtraTokens())
            {
                return -3;
            }

            progressTrackEventManager.ClaimExtraTokens();
            return 0;
        }

        public override LogicCommandType GetCommandType()
        {
            return LogicCommandType.CLAIM_PROGRESS_TRACK_EVENT_EXTRA_TOKENS;
        }
    }
}
