namespace Supercell.Magic.Logic.Command.Home
{
    using Supercell.Magic.Logic.Avatar;
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Logic.Manager;

    public class LogicAllianceGamesCompleteTaskCommand : LogicCommand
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

            LogicTask task = playerAvatar.GetAllianceGamesTask();

            if (task == null)
            {
                return -4;
            }

            if (playerAvatar.GetAllianceGamesTaskProgress() == null)
            {
                return -5;
            }

            if (!playerAvatar.GetAllianceGamesTaskProgress().IsTaskComplete(task))
            {
                return -6;
            }

            if (allianceGamesManager.GetParticipationStatus() != LogicAllianceGamesManager.STATUS_PARTICIPATING)
            {
                return -7;
            }

            level.GetGameListener().CompleteAllianceGamesTask(task, allianceGamesManager.GetLastParticipatedGamesId());
            return 0;
        }

        public override LogicCommandType GetCommandType()
        {
            return LogicCommandType.ALLIANCE_GAMES_COMPLETE_TASK;
        }
    }
}
