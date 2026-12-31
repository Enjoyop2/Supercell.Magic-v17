namespace Supercell.Magic.Logic.Command.Home
{
    using Supercell.Magic.Logic.Avatar;
    using Supercell.Magic.Logic.Level;

    public sealed class LogicRemoveCurrentWarSignupEntryCommand : LogicCommand
    {
        public override LogicCommandType GetCommandType()
        {
            return LogicCommandType.REMOVE_CURRENT_WAR_SIGNUP_ENTRY;
        }

        public override int Execute(LogicLevel level)
        {
            if (!level.GetLiveGlobalManager().IsWarSignupChatEntryEnabled())
            {
                return 0;
            }

            LogicClientAvatar playerAvatar = level.GetPlayerAvatar();

            if (!LogicCreateWarSignupEntryCommand.IsAllowedForAvatar(playerAvatar))
            {
                return -2;
            }

            playerAvatar.GetChangeListener()?.RemoveCurrentWarSignupEntry();
            return 0;
        }
    }
}
