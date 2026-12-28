namespace Supercell.Magic.Logic.Command.Home
{
    using Supercell.Magic.Logic.Avatar;
    using Supercell.Magic.Logic.Calendar;
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Logic.Manager;

    public class LogicPurchaseProgressTrackEventTierCommand : LogicCommand
    {
        public override int Execute(LogicLevel level)
        {
            LogicClientAvatar playerAvatar = level.GetPlayerAvatar();
            LogicProgressTrackEventManager progressTrackEventManager = level.GetProgressTrackEventManager();
            LogicCalendarEventProgressTrack calendarEvent = progressTrackEventManager.GetActiveEvent();

            if (calendarEvent == null)
            {
                return -1;
            }

            int nextTierScore = progressTrackEventManager.GetNextTierScore();

            if (nextTierScore == -1)
            {
                return -2;
            }

            int cost = calendarEvent.GetCostForTierUnlock();

            if (!playerAvatar.HasEnoughDiamonds(cost, true, level))
            {
                return -3;
            }

            playerAvatar.UseDiamonds(cost);
            playerAvatar.GetChangeListener().DiamondPurchaseMade(29, calendarEvent.GetId(), nextTierScore, cost, level.GetVillageType());
            playerAvatar.CommodityCountChangeHelper(0, LogicDataTables.GetSourElixirData(), nextTierScore - progressTrackEventManager.GetScore());

            return 0;
        }

        public override LogicCommandType GetCommandType()
        {
            return LogicCommandType.PURCHASE_PROGRESS_TRACK_EVENT_TIER;
        }
    }
}
