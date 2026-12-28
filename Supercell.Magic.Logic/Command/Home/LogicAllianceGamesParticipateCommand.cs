namespace Supercell.Magic.Logic.Command.Home
{
    using Supercell.Magic.Logic.Avatar;
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Logic.Manager;

    public class LogicAllianceGamesParticipateCommand : LogicCommand
    {
        public override int Execute(LogicLevel level)
        {
            LogicClientAvatar playerAvatar = level.GetPlayerAvatar();
            LogicAllianceGamesManager allianceGamesManager = level.GetAllianceGamesManager();

            if (level.GetGameListener() == null)
            {
                return -1;
            }

            if (playerAvatar == null)
            {
                return -2;
            }

            if (level.GetState() != 1)
            {
                return -3;
            }

            if (allianceGamesManager.GetParticipationStatus() != LogicAllianceGamesManager.STATUS_CAN_PARTICIPATE)
            {
                return -4;
            }

            allianceGamesManager.StartParticipatingInCurrentGames();
            playerAvatar.SetAllianceGamesTask(null);
            return 0;
        }

        public override LogicCommandType GetCommandType()
        {
            return LogicCommandType.ALLIANCE_GAMES_PARTICIPATE;
        }
    }
}
