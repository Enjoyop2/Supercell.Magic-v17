namespace Supercell.Magic.Logic.Command.Debug
{
    using Supercell.Magic.Logic.Avatar;
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Titan.Math;

    public sealed partial class LogicDebugCommand
    {
        // addAllResources (0x10096c47c) uses basis points and changes just the selected village.
        private static void AddAllResources(LogicLevel level, int percent)
        {
            if (level.GetVillageType() != 0)
            {
                SetResourcePercent(level, LogicDataTables.GetGold2Data(), percent);
                SetResourcePercent(level, LogicDataTables.GetElixir2Data(), percent);
                return;
            }

            LogicClientAvatar avatar = level.GetPlayerAvatar();
            SetResourcePercent(level, LogicDataTables.GetGoldData(), percent);
            SetResourcePercent(level, LogicDataTables.GetElixirData(), percent);
            if (avatar.IsDarkElixirUnlocked())
                SetResourcePercent(level, LogicDataTables.GetDarkElixirData(), percent);

            if (avatar.GetBlacksmithLevel() >= 1)
            {
                SetResourcePercent(level, LogicDataTables.GetCommonOreData(), percent);
                SetResourcePercent(level, LogicDataTables.GetRareOreData(), percent);
                SetResourcePercent(level, LogicDataTables.GetEpicOreData(), percent);
            }
        }

        private static void SetResourcePercent(LogicLevel level, LogicResourceData data, int percent)
        {
            // Game.i64 setResourcePercent (0x10096e2c8). Large storages require a 64-bit product.
            long cap = level.GetPlayerAvatar().GetResourceCap(data);
            SetResourceValue(level, data, (int) (cap * LogicMath.Clamp(percent, 0, 10000) / 10000));
        }

        private static void SetResourceValue(LogicLevel level, LogicResourceData data, int value)
        {
            LogicClientAvatar avatar = level.GetPlayerAvatar();
            avatar.CommodityCountChangeHelper(0, data, value - avatar.GetResourceCount(data));
        }
    }
}
