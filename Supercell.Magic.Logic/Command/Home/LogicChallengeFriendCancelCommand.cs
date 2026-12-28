namespace Supercell.Magic.Logic.Command.Home
{
    using Supercell.Magic.Logic.Avatar;
    using Supercell.Magic.Logic.Level;

    /// <summary>The player withdraws the friendly challenge.</summary>
    public sealed class LogicChallengeFriendCancelCommand : LogicCommand
    {
        public override LogicCommandType GetCommandType()
        {
            return LogicCommandType.CHALLENGE_FRIEND_CANCEL;
        }

        public override int Execute(LogicLevel level)
        {
            // v17.360.13 LogicChallengeFriendCancelCommand::execute (0x10084684C)
            LogicClientAvatar playerAvatar = level.GetPlayerAvatar();

            if (playerAvatar == null)
            {
                return -10;
            }

            level.GetGameListener().CloseChallengeDialog();
            playerAvatar.GetChangeListener().Slot776();
            return 0;
        }
    }
}
