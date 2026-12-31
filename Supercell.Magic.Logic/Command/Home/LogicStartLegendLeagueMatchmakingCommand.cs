namespace Supercell.Magic.Logic.Command.Home
{
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.Level;

    public sealed class LogicStartLegendLeagueMatchmakingCommand : LogicCommand
    {
        public override int Execute(LogicLevel level)
        {
            if (level.GetCapitalDistrict() != null)
                return -11;
            if (level.GetVillageType() != 0)
                return -32;
            if (level.GetState() != 1)
                return -3;

            var player = level.GetPlayerAvatar();
            int tier = player.GetLeagueTier();
            if (tier != LogicDataTables.GetTable(LogicDataType.LEAGUE_TIER).GetItemCount() - 1)
                return -42;

            level?.StartLegendLeagueMatchmaking();
            level.GetGameListener().MatchmakingCommandExecuted();
            level.SetReadyForAttack(false);
            return 0;
        }

        public override LogicCommandType GetCommandType()
        {
            return LogicCommandType.START_LEGEND_LEAGUE_MATCHMAKING;
        }
    }
}
