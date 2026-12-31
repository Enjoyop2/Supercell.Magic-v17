namespace Supercell.Magic.Logic.Command.Home
{
    using Supercell.Magic.Logic.Avatar;
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Logic.Manager;

    public class LogicPurchaseBattlePassTierCommand : LogicCommand
    {
        public override int Execute(LogicLevel level)
        {
            LogicClientAvatar playerAvatar = level.GetPlayerAvatar();
            LogicBattlePassManager battlePassManager = level.GetBattlePassManager();

            if (battlePassManager.GetSeason() == null)
            {
                return -1;
            }

            int nextTierScore = battlePassManager.GetNextTierScore();

            if (nextTierScore == -1)
            {
                return -2;
            }

            int cost = LogicDataTables.GetGlobals().GetBattlePassTierSkipCost();

            if (!playerAvatar.HasEnoughDiamonds(cost, true, level))
            {
                return -3;
            }

            playerAvatar.UseDiamonds(cost);
            playerAvatar.GetChangeListener().DiamondPurchaseMade(23, battlePassManager.GetSeason().GetId(), nextTierScore, cost, level.GetVillageType());
            battlePassManager.AddScore(nextTierScore - battlePassManager.GetScore());
            return 0;
        }

        public override LogicCommandType GetCommandType()
        {
            return LogicCommandType.PURCHASE_BATTLE_PASS_TIER;
        }
    }
}
