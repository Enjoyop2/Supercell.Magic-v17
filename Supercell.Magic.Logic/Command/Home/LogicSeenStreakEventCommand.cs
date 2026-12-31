namespace Supercell.Magic.Logic.Command.Home
{
    using Supercell.Magic.Logic.Level;

    public class LogicSeenStreakEventCommand : LogicCommand
    {
        public override int Execute(LogicLevel level)
        {
            if (level.GetStreakEventManager().GetEvent() == null)
            {
                return -1;
            }

            if (level.GetStreakEventManager().HasSeenEventStart())
            {
                return -2;
            }

            level.GetStreakEventManager().SetSeenEventStart(true);
            return 0;
        }

        public override LogicCommandType GetCommandType()
        {
            return LogicCommandType.SEEN_STREAK_EVENT;
        }
    }
}
