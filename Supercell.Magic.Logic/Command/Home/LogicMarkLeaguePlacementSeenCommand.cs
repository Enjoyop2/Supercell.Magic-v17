namespace Supercell.Magic.Logic.Command.Home
{
    using Supercell.Magic.Logic.Level;

    public sealed class LogicMarkLeaguePlacementSeenCommand : LogicCommand
    {
        public override int Execute(LogicLevel level)
        {
            var player = level?.GetPlayerAvatar();
            if (player == null)
                return -1;

            level.SetLastSeenSeason(player.GetAvatarTournamentStats().GetLastAvatarTournamentId());
            player.SetVariableFlag(0x80, false);
            return 0;
        }

        public override LogicCommandType GetCommandType()
        {
            return LogicCommandType.MARK_LEAGUE_PLACEMENT_SEEN;
        }
    }
}
