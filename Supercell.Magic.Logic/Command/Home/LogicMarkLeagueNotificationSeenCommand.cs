namespace Supercell.Magic.Logic.Command.Home
{
    using Supercell.Magic.Logic.Level;

    public sealed class LogicMarkLeagueNotificationSeenCommand : LogicCommand
    {
        public override int Execute(LogicLevel level)
        {
            if (level == null)
                return -1;
            var player = level.GetPlayerAvatar();
            if (player == null)
                return -2;
            level.GetLastSeenManager().SetLastSeen(5, player.GetLeagueTier());
            player.SetVariableFlag(0x20, false);
            level?.SetLeagueNotification(0);
            return 0;
        }

        public override LogicCommandType GetCommandType()
        {
            return LogicCommandType.MARK_LEAGUE_NOTIFICATION_SEEN;
        }
    }
}
