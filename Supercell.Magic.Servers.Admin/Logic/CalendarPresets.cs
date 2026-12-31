namespace Supercell.Magic.Servers.Admin.Logic
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using Supercell.Magic.Logic.Data;

    internal static class CalendarPresets
    {
        internal static Dictionary<string, object> All()
        {
            var resources = NativeDelivery.Rows(LogicDataType.RESOURCE);
            var troops = NativeDelivery.Rows(LogicDataType.CHARACTER);
            var backgrounds = NativeDelivery.Rows(LogicDataType.VILLAGE_BACKGROUND).Cast<LogicVillageBackgroundData>();
            var boosters = NativeDelivery.Rows(LogicDataType.BOOSTER).ToList();
            var book = boosters.FirstOrDefault(b => b.GetName() == "Book of Building")
                ?? boosters.First(b => b.GetName() == "FinishBuildingUpgrade");
            var presets = new Dictionary<string, object>
            {
                ["Hammer Jam"] = new
                {
                    type = 55,
                    resourceTypeDiscounts = resources.Where(r => r.GetName() is "Gold" or "Elixir" or "DarkElixir")
                        .Select(r => new { resource = r.GetGlobalID().ToString(), discountPercentageTime = 50, discountPercentageCost = 50 })
                },
                ["Unlimited Heroes"] = new { type = 42, notificationFrequencySeconds = 86400, enableAllHeros = true },
                ["4× Star Bonus"] = new { type = 0, functions = new[] { new { name = "StarBonusMultiplier", parameters = new[] { "4" } } } },
                ["2× Clan War Ores"] = new { type = 0, functions = new[] { new { name = "ClanWarLootMultiplierOre", parameters = new[] { "2", "2", "2" } } } },
                ["Temporary Troops · WWE"] = new
                {
                    type = 0, functions = troops.Where(t => t.GetName().StartsWith("April25_", StringComparison.Ordinal)
                        && !t.GetName().EndsWith("_DEF", StringComparison.Ordinal))
                        .Select(t => new { name = "EnableTroop", parameters = new[] { t.GetGlobalID().ToString() } })
                },
                ["Trader"] = new
                {
                    type = 7, personallyTargeted = false,
                    offer = new[] { new { item = book.GetGlobalID().ToString(), amount = 1, maxBuys = 1, cost = 925 } }
                }
            };
            foreach (var b in backgrounds.Where(b => b.GetName() is "SnowDay" or "Clashmas2024" or "EpicWinter"))
                presets["Winter Scenery · " + b.GetName()] = new
                {
                    type = 18, villageBackground = b.GetGlobalID().ToString(), backgroundExportName = "scenery_bg",
                    isFree = true, homeType = b.GetHomeType(), update = !b.IsEnableByCalendar()
                };
            return presets;
        }
    }
}
