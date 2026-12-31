namespace Supercell.Magic.Logic.Command.Home
{
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.Level;

    public sealed class LogicCollectCraftingEventResourcesCommand : LogicCommand
    {
        public override int Execute(LogicLevel level)
        {
            if (level == null)
                return -3;
            var manager = level?.GetPlayerAvatar() != null ? level.GetCraftingEventManager() : null;
            if (manager == null)
                return -1;

            var resource = LogicDataTables.GetDataById(manager.GetResourceId()) as LogicResourceData;
            int amount = manager.GetCollectibleAmount(resource, manager.GetResourceAmount(level.GetGameMode().GetCurrentTime()));
            int result = manager.CollectResources();
            if (result == 0 && resource != null && amount > 0)
                manager.ResourcesCollected(resource, amount);
            return result;
        }

        public override LogicCommandType GetCommandType()
        {
            return LogicCommandType.COLLECT_CRAFTING_EVENT_RESOURCES;
        }
    }
}
