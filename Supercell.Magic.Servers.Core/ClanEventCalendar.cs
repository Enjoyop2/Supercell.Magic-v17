namespace Supercell.Magic.Servers.Core
{
    using System;
    using System.Globalization;
    using System.Linq;
    using System.Text;
    using System.Text.Json.Nodes;
    using Supercell.Magic.Logic.Calendar;
    using Supercell.Magic.Servers.Core.Helper;
    using Supercell.Magic.Titan.Json;

    // The bundled calendar ends in 2021. Keep configured months intact, and supply local
    // monthly events from the same source to Game, War and Stream.
    public static class ClanEventCalendar
    {
        private const string Format = "yyyyMMdd'T'HHmmss'.000Z'";
        private static readonly object s_lock = new();
        private static byte[] s_source;
        private static byte[] s_calendar;
        private static int s_month;

        public static byte[] Current(byte[] source, int now)
        {
            var date = DateTimeOffset.FromUnixTimeSeconds(now);
            var month = new DateTimeOffset(date.Year, date.Month, 1, 8, 0, 0, TimeSpan.Zero);
            lock (s_lock)
            {
                if (source == s_source && s_month == month.ToUnixTimeSeconds() && s_calendar != null)
                    return s_calendar;

                ZLibHelper.DecompressInMySQLFormat(source, out var data);
                var calendar = JsonNode.Parse(data);
                var events = calendar["events"].AsArray();
                foreach (int type in new[] { 5, 8 })
                {
                    var configured = events.Where(e => (int)e["type"] == type).ToList();
                    if (configured.Any(e => DateTimeOffset.TryParseExact((string)e["startTime"], Format, CultureInfo.InvariantCulture,
                            DateTimeStyles.AssumeUniversal, out var start) && start < month.AddMonths(1) &&
                        DateTimeOffset.TryParseExact((string)e["endTime"], Format, CultureInfo.InvariantCulture,
                            DateTimeStyles.AssumeUniversal, out var end) && end > month.AddHours(-8)))
                        continue;

                    var begin = type == 8 ? month : month.AddDays(21);
                    var item = type == 8 ? configured.LastOrDefault()?.DeepClone() : Games();
                    if (item == null)
                        continue;
                    item["id"] = (int)begin.ToUnixTimeSeconds();
                    item["startTime"] = begin.ToString(Format, CultureInfo.InvariantCulture);
                    item["visibleTime"] = begin.AddDays(-1).ToString(Format, CultureInfo.InvariantCulture);
                    item["endTime"] = begin.AddDays(type == 8 ? 10 : 6).ToString(Format, CultureInfo.InvariantCulture);
                    events.Add(item);
                }
                ZLibHelper.CompressInZLibFormat(Encoding.UTF8.GetBytes(calendar.ToJsonString()), out s_calendar);
                s_source = source;
                s_month = (int)month.ToUnixTimeSeconds();
                return s_calendar;
            }
        }

        private static JsonObject Games()
        {
            var thresholds = new JsonArray();
            int tier = 0;
            foreach (int points in new[] { 3000, 7500, 12000, 18000, 30000, 50000 })
            {
                tier++;
                thresholds.Add(new JsonObject
                {
                    ["points"] = points, ["clanXP"] = tier * 10,
                    ["rewards"] = new JsonArray(
                        new JsonObject { ["type"] = "3000000", ["amount"] = tier * 5 },
                        new JsonObject { ["type"] = "3000001", ["amount"] = tier * 5 },
                        new JsonObject { ["type"] = "3000002", ["amount"] = tier * 5 })
                });
            }
            return new JsonObject
            {
                ["type"] = 5, ["pointsPerPlayer"] = 4000, ["personalRewardPoints"] = 4000,
                ["maxVisibleTasks"] = 12, ["thresholds"] = thresholds
            };
        }

        public static LogicCalendarEvent Active(int type, int now)
        {
            ZLibHelper.DecompressInMySQLFormat(Current(ResourceManager.SERVER_SAVE_FILE_CALENDAR, now), out var data);
            var events = JsonNode.Parse(data)["events"].AsArray();
            foreach (var item in events.Where(e => (int)e["type"] == type))
            {
                var entry = LogicCalendarEventFactory.LoadFromJSON((LogicJSONObject)LogicJSONParser.Parse(item.ToJsonString()), null);
                if (entry.GetStartTime() <= now && now < entry.GetEndTime())
                    return entry;
            }
            return null;
        }
    }
}
