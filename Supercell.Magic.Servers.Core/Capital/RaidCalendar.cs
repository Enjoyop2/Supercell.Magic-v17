namespace Supercell.Magic.Servers.Core.Capital
{
    using System;
    using System.Globalization;
    using System.Text;
    using System.Text.Json.Nodes;
    using Supercell.Magic.Servers.Core.Helper;
    using Supercell.Magic.Servers.Core.Util;

    public static class RaidCalendar
    {
        private static int s_week;
        private static byte[] s_calendar;
        private static byte[] s_source;

        public static byte[] Current()
        {
            int now = TimeUtil.GetTimestamp();
            int start = CapitalRaid.Friday(now);
            if (now >= start + 3 * 86400) start += 7 * 86400;
            byte[] source = ResourceManager.SERVER_SAVE_FILE_CALENDAR;
            if (s_source == source && s_calendar != null && start == s_week) return s_calendar;

            ZLibHelper.DecompressInMySQLFormat(source, out var data);
            var calendar = JsonNode.Parse(data);
            var events = calendar["events"].AsArray();
            events.Add(new JsonObject
            {
                ["type"] = 28, ["id"] = start, ["attackCount"] = CapitalRaid.ATTACKS,
                ["visibleTime"] = Time(start - 4 * 86400), ["startTime"] = Time(start), ["endTime"] = Time(start + 3 * 86400)
            });
            ZLibHelper.CompressInZLibFormat(Encoding.UTF8.GetBytes(calendar.ToJsonString()), out s_calendar);
            s_source = source;
            s_week = start;
            return s_calendar;
        }

        private static string Time(int seconds) => DateTimeOffset.FromUnixTimeSeconds(seconds)
            .ToString("yyyyMMdd'T'HHmmss'.000Z'", CultureInfo.InvariantCulture);
    }
}
