namespace Supercell.Magic.Servers.Core.Capital
{
    using System.Collections.Generic;
    using System.Linq;
    using System.Text.Json.Nodes;
    using Supercell.Magic.Logic.Avatar;
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.Home;
    using Supercell.Magic.Logic.Message.Alliance;
    using Supercell.Magic.Logic.Util;
    using Supercell.Magic.Servers.Core.Database.Document;
    using Supercell.Magic.Servers.Core.Helper;
    using Supercell.Magic.Titan.Util;

    public sealed class CapitalClan
    {
        public long Id { get; set; }
        public Dictionary<int, string> Maps { get; set; } = new();
        public Dictionary<int, List<int>> Priorities { get; set; } = new();
        public Dictionary<long, int[]> Parts { get; set; } = new();
        public Dictionary<long, Dictionary<int, int>> Armies { get; set; } = new();
        public CapitalRaid Raid { get; set; }
        public List<CapitalRaid> History { get; set; } = new();
        public int Score { get; set; }

        public void ApplyArmy(LogicClientAvatar player)
        {
            if (!Armies.TryGetValue(player.GetId(), out var army)) return;
            player.GetPresetUnitList(2).Clear();
            foreach (var (id, count) in army)
                player.SetPresetUnitCount((LogicCombatItemData)LogicDataTables.GetDataById(id), 2, count);
        }

        public void UnlockDistricts()
        {
            int level = Maps.Count == 0 ? 0 : Info().GetValue16();
            var table = LogicDataTables.GetTable(LogicDataType.CAPITAL_DISTRICT);
            for (int i = 0; i < table.GetItemCount(); i++)
            {
                var data = (LogicCapitalDistrictData)table.GetItemAt(i);
                if (data.GetUnlockLevel() <= level && !Maps.ContainsKey(data.GetGlobalID()))
                    Maps.Add(data.GetGlobalID(), StartingMap(data));
            }
        }

        private static string StartingMap(LogicCapitalDistrictData data)
        {
            string assetPath = data.GetJson();
            if (!string.IsNullOrEmpty(assetPath))
            {
                string official = ResourceManager.LoadAssetString(assetPath);
                if (!string.IsNullOrEmpty(official))
                    return official;
            }

            // Fallback when the starting_*.json files named in capital_districts.csv are absent.
            var buildings = new JsonArray();
            void Add(string name, int x, int y)
            {
                buildings.Add(new JsonObject
                {
                    ["data"] = LogicDataTables.GetCapitalBuildingByName(name, null).GetGlobalID(),
                    ["id"] = 500000000 + buildings.Count, ["lvl"] = 0, ["x"] = x, ["y"] = y
                });
            }

            bool peak = data.GetInstanceID() == 0;
            Add(peak ? "Capital Hall" : "District Hall", 22, 22);
            Add("Cannon", 20, 19);
            // The client derives each troop and spell level from its production
            // building. Repeating one in another district overwrites that level.
            if (peak) Add("Super Barbarian Barracks", 30, 22);
            Add("Army Camp", 14, 24);
            Add("Spell Storage", 22, 30);
            if (peak) Add("Heal Spell Factory", 28, 30);
            Add("Cannon", 28, 18);
            for (int i = 0; i < 8; i++)
                Add(i % 2 == 0 ? "Cannon" : "Spear Thrower", 6 + i * 5, 13);
            for (int x = 18; x < 32; x++)
                Add("Wall", x, 16);
            if (peak)
                for (int i = 0; i < 50; i++)
                    Add("Player House", 5 + i % 10 * 4, i < 30 ? 4 + i / 10 * 3 : 34 + (i - 30) / 10 * 4);

            return new JsonObject
            {
                ["buildings"] = buildings, ["active_layout"] = 0, ["exp_ver"] = 2,
                ["obstacles"] = new JsonArray(), ["traps"] = new JsonArray(), ["decos"] = new JsonArray()
            }.ToJsonString();
        }

        public AllianceCapitalInfo Info()
        {
            var entries = new LogicArrayList<AllianceDistrictEntry>();
            foreach (var (id, map) in Maps)
            {
                var json = JsonNode.Parse(map);
                var entry = new AllianceDistrictEntry();
                entry.SetValue8(LogicDataTables.GetDataById(id));
                var slots = new LogicArrayList<LogicDataSlot>();
                int upgrades = 0, loot = 0;
                bool wall = false;
                foreach (var item in json["buildings"].AsArray())
                {
                    var building = (LogicBuildingData)LogicDataTables.GetDataById((int)item["data"]);
                    int level = (int?)item["lvl"] ?? 0;
                    if (building == LogicDataTables.GetCapitalHallData() || building.GetName() == "District Hall")
                        entry.SetValue16(level);
                    if (!building.GetBuildingClass().IsNonFunctional() && (!building.IsWall() || !wall))
                    {
                        slots.Add(new LogicDataSlot(building, level));
                        upgrades += level + 1;
                    }
                    wall |= building.IsWall();
                    loot += building.GetLoot(level);
                }
                entry.SetValue24((int?)json["num_capital_upgrades"] ?? upgrades);
                entry.SetValue28((int?)json["total_capital_loot"] ?? loot);
                entry.SetValue32(slots);
                var priorities = new LogicArrayList<int>();
                if (Priorities.TryGetValue(id, out var ids))
                    foreach (int value in ids)
                        priorities.Add(value);
                entry.SetValue40(priorities);
                entries.Add(entry);
            }
            return new AllianceCapitalInfo(entries);
        }

        public CapitalLoadingContext Context(LogicCapitalDistrictData district, AllianceDocument clan)
        {
            var context = new CapitalLoadingContext(district, Info());
            if (district.GetInstanceID() == 0 && clan != null)
            {
                var houses = new AllianceCapitalHouseInfo();
                foreach (var member in clan.Members.Values.OrderBy(m => (long)m.GetAvatarId()))
                    houses.GetValue0().Add(House(member));
                context.SetCapitalHouseInfo(houses);
            }
            return context;
        }

        public AllianceDistrictCapitalHouseData House(AllianceMemberEntry member)
        {
            var house = new AllianceDistrictCapitalHouseData();
            house.SetValue32(member.GetAvatarId());
            house.SetValue24(member.GetName());
            if (Parts.TryGetValue(member.GetAvatarId(), out var parts))
                foreach (int id in parts)
                    house.GetValue8().Add(LogicDataTables.GetDataById(id));
            return house;
        }

        public static LogicClientHome Home(long clan, string json, bool compress = true)
        {
            var home = new LogicClientHome();
            home.SetHomeId(clan);
            home.SetUncompressedHomeJSON(json);
            if (compress)
            {
                CompressibleStringHelper.Compress(home.GetCompressibleHomeJSON());
                home.GetEventsJSON().Set(RaidCalendar.Current());
                home.GetGlobalsJSON().Set(ResourceManager.SERVER_SAVE_FILE_GLOBAL);
            }
            else
            {
                home.GetEventsJSON().Set(RaidCalendar.Current());
                CompressibleStringHelper.Uncompress(home.GetEventsJSON());
                home.SetGlobalsJSON(ResourceManager.LoadAssetString("globals.json"));
            }
            return home;
        }

        public static LogicClientAvatar Owner(AllianceDocument clan)
        {
            var avatar = LogicClientAvatar.GetDefaultAvatar();
            avatar.SetId(clan.Id);
            avatar.SetCurrentHomeId(clan.Id);
            avatar.SetName(clan.Header.GetAllianceName());
            avatar.SetAllianceId(clan.Id);
            avatar.SetAllianceName(clan.Header.GetAllianceName());
            avatar.SetAllianceBadgeInfo(clan.Header.GetAllianceBadgeInfo());
            avatar.SetAllianceExpLevel(clan.Header.GetExpLevel());
            return avatar;
        }
    }
}
