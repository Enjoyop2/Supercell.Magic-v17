namespace Supercell.Magic.Logic.Command.Home
{
    using Supercell.Magic.Logic.Level;

    public sealed class LogicFriendsListOpenedCommand : LogicCommand
    {
        public override LogicCommandType GetCommandType()
        {
            return LogicCommandType.FRIENDS_LIST_OPENED;
        }

        public override void Destruct()
        {
            base.Destruct();
        }

        public override int Execute(LogicLevel level)
        {
            level.GetPlayerAvatar().SetFriendListOpenedTime();
            return 0;
        }
    }
}