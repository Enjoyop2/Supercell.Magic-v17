namespace Supercell.Magic.Logic.Command.Home
{
    using Supercell.Magic.Logic.Avatar;
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.Level;

    /// <summary>The player takes part in the next season of the Legend League.</summary>
    public sealed class LogicSignUpLegendaryMatchmakingCommand : LogicCommand
    {
        public override LogicCommandType GetCommandType()
        {
            return LogicCommandType.SIGN_UP_LEGENDARY_MATCHMAKING;
        }

        public override int Execute(LogicLevel level)
        {
            // v17.360.13 LogicSignUpLegendaryMatchmakingCommand::execute (0x10090D8C0)
            LogicClientAvatar playerAvatar = level.GetPlayerAvatar();

            if (playerAvatar == null)
            {
                return -2;
            }

            if (level.GetGameListener() == null)
            {
                return -3;
            }

            if (level.GetVillageType() != 0)
            {
                return -6;
            }

            if (!level.GetGameObjectManager().IsLayoutValidForLegends(12))
            {
                return -5;
            }

            int result = LogicSignUpLegendaryMatchmakingCommand.CanSignUp(playerAvatar);

            if (result != 0)
            {
                return result;
            }

            level.GetGameListener().SignUpLegendaryMatchmaking();
            return 0;
        }

        public static int CanSignUp(LogicClientAvatar avatar)
        {
            // v17.360.13 LogicSignUpLegendaryMatchmakingCommand::canSignUp (0x10090D9F0)
            int leagueType = avatar.GetLeagueType();

            if (leagueType < 22)
            {
                return -20;
            }

            LogicLeagueData leagueData = LogicDataTables.GetLeagueDataById(leagueType);

            if (leagueData == null)
            {
                return -21;
            }

            return avatar.GetScore() >= leagueData.GetPlacementLimitLow() ? 0 : -22;
        }
    }
}
