namespace Supercell.Magic.Logic.Command.Home
{
    using Supercell.Magic.Logic.Avatar;
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.Level;

    public sealed class LogicSignUpLegendaryMatchmakingCommand : LogicCommand
    {
        public override LogicCommandType GetCommandType()
        {
            return LogicCommandType.SIGN_UP_LEGENDARY_MATCHMAKING;
        }

        public override int Execute(LogicLevel level)
        {
            if (level == null)
                return -1;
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
            int tier = avatar.GetLeagueTier();
            var tiers = LogicDataTables.GetTable(LogicDataType.LEAGUE_TIER);
            if (tier != tiers.GetItemCount() - 1)
                return -20;
            return tiers.GetItemAt(tier) == null ? -21 : 0;
        }
    }
}
