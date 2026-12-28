namespace Supercell.Magic.Logic.Command.Home
{
    using Supercell.Magic.Logic.Level;

    public class LogicStreakEventTransitionSeen : LogicCommand
    {
        public override int Execute(LogicLevel level)
        {
            level.GetStreakEventManager().TransitionSeen();
            return 0;
        }

        public override LogicCommandType GetCommandType()
        {
            return LogicCommandType.STREAK_EVENT_TRANSITION_SEEN;
        }
    }
}
