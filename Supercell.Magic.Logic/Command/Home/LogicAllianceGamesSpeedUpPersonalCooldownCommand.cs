namespace Supercell.Magic.Logic.Command.Home
{
    using Supercell.Magic.Logic.Avatar;
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Logic.Manager;

    public class LogicAllianceGamesSpeedUpPersonalCooldownCommand : LogicCommand
    {
        public override int Execute(LogicLevel level)
        {
            if (level.GetState() != 1)
            {
                return -1;
            }

            LogicClientAvatar playerAvatar = level.GetPlayerAvatar();
            LogicAllianceGamesManager allianceGamesManager = level.GetAllianceGamesManager();
            int cost = allianceGamesManager.GetGemCostToSkipPersonalCooldown();

            if (!playerAvatar.HasEnoughDiamonds(cost, true, level))
            {
                return -2;
            }

            allianceGamesManager.SkipPersonalCooldown();
            playerAvatar.UseDiamonds(cost);
            playerAvatar.GetChangeListener().DiamondPurchaseMade(19, 0, 0, cost, 0);
            return 0;
        }

        public override LogicCommandType GetCommandType()
        {
            return LogicCommandType.ALLIANCE_GAMES_SPEED_UP_PERSONAL_COOLDOWN;
        }
    }
}
