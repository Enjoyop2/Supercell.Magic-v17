namespace Supercell.Magic.Logic.Command.Home
{
    using Supercell.Magic.Logic.Avatar;
    using Supercell.Magic.Logic.Level;

    /// <summary>A leader ends the question who takes part in the next war.</summary>
    public sealed class LogicRemoveCurrentWarSignupEntryCommand : LogicCommand
    {
        public override LogicCommandType GetCommandType()
        {
            return LogicCommandType.REMOVE_CURRENT_WAR_SIGNUP_ENTRY;
        }

        public override int Execute(LogicLevel level)
        {
            // v17.360.13 LogicRemoveCurrentWarSignupEntryCommand::execute (0x1008AD588)
            if (!level.GetLiveGlobalManager().IsWarSignupChatEntryEnabled())
            {
                return 0;
            }

            LogicClientAvatar playerAvatar = level.GetPlayerAvatar();

            if (!LogicCreateWarSignupEntryCommand.IsAllowedForAvatar(playerAvatar))
            {
                return -2;
            }

            playerAvatar.GetChangeListener()?.Slot752();
            return 0;
        }
    }
}
