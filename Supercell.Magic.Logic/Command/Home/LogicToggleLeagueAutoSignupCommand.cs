namespace Supercell.Magic.Logic.Command.Home
{
    using Supercell.Magic.Logic.Level;

    public sealed class LogicToggleLeagueAutoSignupCommand : LogicCommand
    {
        public override int Execute(LogicLevel level)
        {
            if (level.GetVillageType() != 0 || level.GetPlayerAvatar() == null)
                return -1;

            var player = level.GetPlayerAvatar();
            bool enabled = !player.GetVariableFlag(0x40);
            player.SetVariableFlag(0x40, enabled);
            level?.LeagueAutoSignupChanged(enabled);
            return 0;
        }

        public override LogicCommandType GetCommandType()
        {
            return LogicCommandType.TOGGLE_LEAGUE_AUTO_SIGNUP;
        }
    }
}
