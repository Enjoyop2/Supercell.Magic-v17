namespace Supercell.Magic.Servers.Admin.Logic
{
    using System;
    using System.Collections.Generic;
    using System.IO;
    using System.Linq;
    using Supercell.Magic.Servers.Core.Util;

    internal static class ServiceLogs
    {
        private static readonly string[] ErrorTerms = ["error", "fail", "exception", "critical", "fatal"];

        private static string Severity(string line)
        {
            if (ErrorTerms.Any(s => line.Contains(s, StringComparison.OrdinalIgnoreCase)))
                return "Error";
            return line.Contains("warn", StringComparison.OrdinalIgnoreCase) ? "Warning" : "Info";
        }

        internal static IEnumerable<object> Tail(string service, string severity, string query)
        {
            string folder = Environment.GetEnvironmentVariable("MAGIC_LOG_DIR") ??
                Path.Combine(SolutionPathHelper.FindSolutionRoot() ?? AppContext.BaseDirectory, "logs");
            if (!Directory.Exists(folder)) yield break;
            int remaining = 300;
            foreach (var file in new DirectoryInfo(folder).EnumerateFiles("*.log").OrderByDescending(f => f.LastWriteTimeUtc))
            {
                var name = Path.GetFileNameWithoutExtension(file.Name).Split('.').Last();
                if (file.LinkTarget != null || service.Length > 0 && !service.Equals(name, StringComparison.OrdinalIgnoreCase)) continue;
                using var stream = file.Open(FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete);
                stream.Position = Math.Max(0, stream.Length - 65536);
                using var reader = new StreamReader(stream);
                if (stream.Position > 0) reader.ReadLine();
                foreach (string line in reader.ReadToEnd().Split('\n').Reverse())
                {
                    if (string.IsNullOrWhiteSpace(line) || !line.Contains(query, StringComparison.OrdinalIgnoreCase)) continue;
                    var level = Severity(line);
                    if (severity.Length > 0 && !severity.Equals(level, StringComparison.OrdinalIgnoreCase)) continue;
                    yield return new { service = name, severity = level, text = line.TrimEnd() };
                    if (--remaining == 0) yield break;
                }
            }
        }
    }
}
