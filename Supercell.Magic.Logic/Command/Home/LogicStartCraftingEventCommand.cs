namespace Supercell.Magic.Logic.Command.Home
{
    using Supercell.Magic.Logic.Level;

    public sealed class LogicStartCraftingEventCommand : LogicCommand
    {
        public override int Execute(LogicLevel level)
        {
            if (level == null)
                return -3;
            return (level?.GetPlayerAvatar() != null ? level.GetCraftingEventManager() : null)?.StartEvent() ?? -1;
        }

        public override LogicCommandType GetCommandType()
        {
            return LogicCommandType.START_CRAFTING_EVENT;
        }
    }
}
