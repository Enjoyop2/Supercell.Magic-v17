namespace Supercell.Magic.Logic.Command.Home
{
    using Supercell.Magic.Logic.Level;

    public class LogicCollectStreakBankCommand : LogicCommand
    {
        public override int Execute(LogicLevel level)
        {
            if (level.GetStreakEventManager().GetEvent() == null)
            {
                return -1;
            }

            return level.GetStreakEventManager().CollectStreakBank() ? 0 : -2;
        }

        public override LogicCommandType GetCommandType()
        {
            return LogicCommandType.COLLECT_STREAK_BANK;
        }
    }
}
