namespace Supercell.Magic.Logic.Command.Home
{
    using Supercell.Magic.Logic.Avatar;
    using Supercell.Magic.Logic.Level;

    /// <summary>The player goes to the Clan Capital.</summary>
    public sealed class LogicEnterCapitalCommand : LogicCommand
    {
        public override LogicCommandType GetCommandType()
        {
            return LogicCommandType.ENTER_CAPITAL;
        }

        public override int Execute(LogicLevel level)
        {
            // v17.360.13 LogicEnterCapitalCommand::execute (0x1008782F0)
            LogicClientAvatar playerAvatar = level.GetPlayerAvatar();

            if (playerAvatar == null)
            {
                return -1;
            }

            if (level.GetGameListener() == null)
            {
                return -2;
            }

            if (!playerAvatar.CanPlayCapital())
            {
                return -3;
            }

            level.GetGameListener().EnterCapital();
            return 0;
        }
    }
}
