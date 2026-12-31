namespace Supercell.Magic.Logic.Command.Home
{
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.Level;

    public sealed class LogicSignUpForLeagueGroupCommand : LogicCommand
    {
        public override int Execute(LogicLevel level)
        {
            if (level == null)
                return -1;
            var avatar = level.GetPlayerAvatar();
            if (avatar == null)
                return -2;
            if (level.GetGameListener() == null)
                return -3;
            if (level.GetVillageType() != 0)
                return -6;
            if (!level.GetGameObjectManagerAt(0).IsLayoutValidForLegends(12))
                return -5;

            if (avatar.GetTownHallLevel() < LogicDataTables.GetGlobalByName("RANKED_MIN_TH", null).GetNumberValue() - 1)
                return -22;
            level?.SignUpForLeagueGroup();
            return 0;
        }

        public override LogicCommandType GetCommandType()
        {
            return LogicCommandType.SIGN_UP_FOR_LEAGUE_GROUP;
        }
    }
}
