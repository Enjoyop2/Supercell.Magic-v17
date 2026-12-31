namespace Supercell.Magic.Logic.Command.Home
{
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.Manager;
    using Supercell.Magic.Titan.Math;

    internal static class LogicResourceConversion
    {
        internal static int GetAmountSelected(LogicAlchemistApprentice apprentice, LogicResourceData target)
        {
            LogicResourceData source = apprentice.GetSourceResource();
            int selected = apprentice.GetAmountSelected();
            if (source == null || target == null || source == target)
                return selected;

            LogicVillagerApprenticeData data = apprentice.GetData();
            int limit = LogicMath.Min(data.GetMaxSourceResourceBase(source), data.GetMaxTargetResourceBase(target));
            if (limit < 1)
                return selected;

            int units = (limit * LogicMath.Clamp(selected, 0, 100) + 50) / 100;
            return (100 * units + limit / 2) / limit;
        }
    }
}
