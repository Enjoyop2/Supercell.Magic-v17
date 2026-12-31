namespace Supercell.Magic.Logic.Command.Home
{
    using Supercell.Magic.Logic.Avatar;
    using Supercell.Magic.Logic.Level;

    public sealed class LogicChallengeFriendCancelCommand : LogicCommand
    {
        public override LogicCommandType GetCommandType()
        {
            return LogicCommandType.CHALLENGE_FRIEND_CANCEL;
        }

        public override int Execute(LogicLevel level)
        {
            LogicClientAvatar playerAvatar = level.GetPlayerAvatar();

            if (playerAvatar == null)
            {
                return -10;
            }

            level.GetGameListener().CloseChallengeDialog();
            playerAvatar.GetChangeListener().CancelFriendChallenge();
            return 0;
        }
    }
}
