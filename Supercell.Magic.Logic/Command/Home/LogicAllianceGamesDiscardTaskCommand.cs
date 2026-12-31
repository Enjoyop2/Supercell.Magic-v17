namespace Supercell.Magic.Logic.Command.Home
{
    using Supercell.Magic.Logic.Avatar;
    using Supercell.Magic.Logic.Level;

    public class LogicAllianceGamesDiscardTaskCommand : LogicCommand
    {
        public override int Execute(LogicLevel level)
        {
            LogicClientAvatar playerAvatar = level.GetPlayerAvatar();

            if (level.GetGameListener() == null)
            {
                return -1;
            }

            if (playerAvatar == null)
            {
                return -2;
            }

            if (playerAvatar.GetAllianceGamesTask() == null)
            {
                return -3;
            }

            level.GetGameListener().DiscardAllianceGamesTask(playerAvatar.GetAllianceGamesTask());
            return 0;
        }

        public override LogicCommandType GetCommandType()
        {
            return LogicCommandType.ALLIANCE_GAMES_DISCARD_TASK;
        }
    }
}
