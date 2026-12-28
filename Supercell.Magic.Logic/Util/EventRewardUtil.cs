namespace Supercell.Magic.Logic.Util
{
    using Supercell.Magic.Logic.Avatar;
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Titan.Math;

    /// <summary>v17.360.13 EventRewardUtil: the reward of a task or troop event of the calendar.</summary>
    public static class EventRewardUtil
    {
        public static bool CanClaimBoosterReward(LogicClientAvatar playerAvatar, LogicBoosterData boosterData, int count)
        {
            return LogicDataTables.GetGlobals().EventRewardOverflowAllowed() ||
                   LogicMath.Max(boosterData.GetMaxItems() - playerAvatar.GetBoosterCount(boosterData), 0) >= count;
        }

        /// <summary>The boosters that have no room become diamonds.</summary>
        public static void ClaimEventRewards(LogicLevel level, int xp, int diamonds, LogicBoosterData boosterData, int boosterCount)
        {
            LogicClientAvatar playerAvatar = level.GetPlayerAvatar();

            if (boosterData != null && !LogicDataTables.GetGlobals().EventRewardOverflowAllowed())
            {
                int freeCount = LogicMath.Max(boosterData.GetMaxItems() - playerAvatar.GetBoosterCount(boosterData), 0);

                if (boosterCount > freeCount)
                {
                    diamonds += boosterData.GetDiamondValue() * (boosterCount - freeCount);
                    boosterCount = freeCount;
                }
            }

            playerAvatar.XpGainHelper(xp);

            if (diamonds >= 1)
            {
                playerAvatar.SetDiamonds(playerAvatar.GetDiamonds() + diamonds);
                playerAvatar.SetFreeDiamonds(playerAvatar.GetFreeDiamonds() + diamonds);
                playerAvatar.GetChangeListener().FreeDiamondsAdded(diamonds, 9);
            }

            if (boosterData != null && boosterCount >= 1)
            {
                int count = playerAvatar.GetBoosterCount(boosterData) + boosterCount;

                playerAvatar.SetBoosterCount(boosterData, count);
                playerAvatar.GetChangeListener().CommodityCountChanged(0, boosterData, count);
            }
        }
    }
}
