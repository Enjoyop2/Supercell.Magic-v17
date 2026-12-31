namespace Supercell.Magic.Logic.Command.Home
{
    using Supercell.Magic.Logic.Level;

    public sealed class LogicSetIntroSeenCommand : LogicCommand
    {
        public override int Execute(LogicLevel level)
        {
            if (level == null)
                return -1;
            var avatar = level.GetPlayerAvatar();
            if (avatar == null)
                return -2;
            avatar.SetVariableFlag(0x2000, true);
            return 0;
        }

        public override LogicCommandType GetCommandType()
        {
            return LogicCommandType.SET_INTRO_SEEN;
        }
    }
}
