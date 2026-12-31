namespace Supercell.Magic.Servers.Game.Logic
{
    using System.Linq;
    using System.Runtime.CompilerServices;
    using System.Text;
    using System.Text.Json.Nodes;
    using Supercell.Magic.Logic.Calendar;
    using Supercell.Magic.Servers.Core.Helper;

    internal static class ReengagementCalendar
    {
        private static readonly ConditionalWeakTable<byte[], byte[]> s_calendars = new();

        internal static byte[] Current(byte[] source) => s_calendars.GetValue(source, AddDefaults);

        private static byte[] AddDefaults(byte[] source)
        {
            ZLibHelper.DecompressInMySQLFormat(source, out var data);
            var root = JsonNode.Parse(data);
            var events = root["events"].AsArray();

            if (events.Any(item => (int)item["type"] is LogicCalendarEventReengagement.EVENT_TYPE or LogicCalendarEventReengagementHub.EVENT_TYPE ||
                                   (int)item["type"] == LogicCalendarEventDailyLogin.EVENT_TYPE &&
                                   item["reengagement"] is JsonValue flag && flag.TryGetValue<bool>(out bool enabled) && enabled))
                return source;

            using var stream = typeof(ReengagementCalendar).Assembly.GetManifestResourceStream(typeof(ReengagementCalendar), "reengagement-v17.json");
            var defaults = JsonNode.Parse(stream)["events"].AsArray();
            if (events.Any(item => int.TryParse(item["id"]?.ToString(), out int id) && defaults.Any(entry => (int)entry["id"] == id)))
                return source;

            foreach (var entry in defaults)
                events.Add(entry.DeepClone());
            ZLibHelper.CompressInZLibFormat(Encoding.UTF8.GetBytes(root.ToJsonString()), out var calendar);
            return calendar;
        }
    }
}
