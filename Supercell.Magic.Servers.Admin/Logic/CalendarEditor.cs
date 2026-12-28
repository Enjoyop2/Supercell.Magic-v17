namespace Supercell.Magic.Servers.Admin.Logic
{
    using System;
    using System.Collections.Generic;
    using System.Globalization;
    using System.IO;
    using System.Linq;
    using System.Text;
    using System.Text.Json;
    using Supercell.Magic.Logic.Calendar;
    using Supercell.Magic.Servers.Core;
    using Supercell.Magic.Servers.Core.Util;
    using Supercell.Magic.Titan.Json;

    internal static class CalendarEditor
    {
        private static string FilePath => Path.Combine(ResourceManager.GetLocalAssetsDirectory(), "calendar.json");

        internal static string Read() => File.ReadAllText(FilePath);
        internal static string Version(string text) => Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(Encoding.UTF8.GetBytes(text)));

        internal static void Save(string text)
        {
            string file = FilePath;
            string temp = file + "." + Guid.NewGuid().ToString("N") + ".tmp";
            try
            {
                File.WriteAllText(temp, text);
                File.Move(temp, file, true);
            }
            finally { File.Delete(temp); }
        }

        private static bool Date(JsonElement entry, string key) =>
            entry.TryGetProperty(key, out var value) && value.ValueKind == JsonValueKind.String &&
            DateTimeOffset.TryParseExact(value.GetString(), "yyyyMMdd'T'HHmmss.fff'Z'", CultureInfo.InvariantCulture,
                DateTimeStyles.AssumeUniversal, out var time) && time.ToUnixTimeSeconds() is >= 0 and <= int.MaxValue;

        internal static List<string> Validate(string text)
        {
            if (string.IsNullOrWhiteSpace(text) || Encoding.UTF8.GetByteCount(text) > 800000)
                return ["Enter a calendar of up to 800,000 UTF-8 bytes."];
            var errors = new List<string>();
            var ids = new HashSet<int>();
            int index = 0;
            try
            {
                using var root = JsonDocument.Parse(text);
                if (root.RootElement.ValueKind != JsonValueKind.Object || !root.RootElement.TryGetProperty("events", out var events)
                    || events.ValueKind != JsonValueKind.Array)
                    return ["The calendar must contain an events array."];

                DebuggerListener.CalendarDiagnostic = message =>
                {
                    if (message.StartsWith("Error in calendar event", StringComparison.Ordinal)) errors.Add(message);
                };
                var handler = new LogicCalendarErrorHandler();
                foreach (var entry in events.EnumerateArray())
                {
                    index++;
                    int before = errors.Count;
                    if (entry.ValueKind != JsonValueKind.Object || !entry.TryGetProperty("id", out var field) ||
                        field.ValueKind != JsonValueKind.Number || !field.TryGetInt32(out int id) || id <= 0)
                        return [$"Calendar entry {index} requires a positive integer id."];
                    if (!ids.Add(id)) return [$"Event {id} has a duplicate id at entry {index}."];
                    if (!entry.TryGetProperty("type", out var type) || type.ValueKind != JsonValueKind.Number || !type.TryGetInt32(out _))
                        return [$"Event {id} requires a numeric type."];
                    foreach (var key in new[] { "startTime", "endTime", "visibleTime", "visibleEndTime" })
                        if ((key is "startTime" or "endTime" || entry.TryGetProperty(key, out _)) && !Date(entry, key))
                            errors.Add($"Event {id}, field {key} must be a v17 UTC time like 20270101T080000.000Z.");
                    if (entry.TryGetProperty("functions", out var functions) && (functions.ValueKind != JsonValueKind.Array ||
                        functions.EnumerateArray().Any(f => f.ValueKind != JsonValueKind.Object ||
                            !f.TryGetProperty("name", out var name) || name.ValueKind != JsonValueKind.String ||
                            f.TryGetProperty("parameters", out var args) && (args.ValueKind != JsonValueKind.Array ||
                                args.EnumerateArray().Any(a => a.ValueKind != JsonValueKind.String)))))
                        errors.Add($"Event {id}, functions require a name and an array of string parameters.");
                    if (errors.Count != before) continue;
                    if (LogicCalendarEventFactory.LoadFromJSON(LogicJSONParser.ParseObject(entry.GetRawText()), handler) == null)
                        errors.Add($"Event {id} has unknown type {type}.");
                }
                if (errors.Count != 0) return errors.Distinct().ToList();
                var calendar = new LogicCalendar();
                calendar.Load(text, TimeUtil.GetTimestamp());
                if (calendar.GetCalendarEvents().Size() != index) errors.Add("The native calendar skipped an event.");
            }
            catch (JsonException e) { errors.Add(e.Message); }
            catch (Exception e)
            {
                if (errors.Count == 0) errors.Add($"Native calendar rejected entry {index}. {e.Message}");
            }
            finally { DebuggerListener.CalendarDiagnostic = null; }
            return errors;
        }
    }
}
