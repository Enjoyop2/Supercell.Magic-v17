namespace Supercell.Magic.Logic.Command.Home
{
    using Supercell.Magic.Logic.Avatar;
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Logic.Manager;

    public class LogicRushStreakCommand : LogicCommand
    {
        public override int Execute(LogicLevel level)
        {
            LogicStreakEventManager streakEventManager = level.GetStreakEventManager();

            if (streakEventManager.GetEvent() == null)
            {
                return -1;
            }

            LogicClientAvatar playerAvatar = level.GetPlayerAvatar();
            int cost = streakEventManager.GetRushGemCost();

            if (!playerAvatar.HasEnoughDiamonds(cost, true, level))
            {
                return -3;
            }

            playerAvatar.UseDiamonds(cost);
            playerAvatar.GetChangeListener().DiamondPurchaseMade(31, streakEventManager.GetEvent().GetId(), streakEventManager.GetCurrentStreakTier(), cost, level.GetVillageType());
            streakEventManager.RushStreak();
            return 0;
        }

        public override LogicCommandType GetCommandType()
        {
            return LogicCommandType.RUSH_STREAK;
        }
    }
}
