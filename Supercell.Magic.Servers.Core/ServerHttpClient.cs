namespace Supercell.Magic.Servers.Core
{
    using Supercell.Magic.Titan.Json;
    using System;
    using System.IO;
    using System.Net;
    using Supercell.Magic.Servers.Core.Settings;
    using Supercell.Magic.Servers.Core.Util;

    public static class ServerHttpClient
    {
        private static string m_discoveredWwwDir;

        private static string GetDiscoveredWwwDirectory()
        {
            if (ServerHttpClient.m_discoveredWwwDir != null && Directory.Exists(ServerHttpClient.m_discoveredWwwDir))
                return ServerHttpClient.m_discoveredWwwDir;

            string root = SolutionPathHelper.FindAncestorDirectory(dir =>
            {
                string candidate = Path.Combine(dir, "www");
                return Directory.Exists(candidate) && File.Exists(Path.Combine(candidate, "environment.json"));
            });

            if (root != null)
            {
                ServerHttpClient.m_discoveredWwwDir = Path.Combine(root, "www");
                return ServerHttpClient.m_discoveredWwwDir;
            }

            return null;
        }

        private static string TryCombineSafe(string baseDir, string[] segments, int startIndex)
        {
            if (string.IsNullOrEmpty(baseDir) || segments == null || startIndex >= segments.Length)
                return null;

            string current = baseDir;
            for (int i = startIndex; i < segments.Length; i++)
            {
                current = Path.Combine(current, segments[i]);
            }

            return File.Exists(current) ? current : null;
        }

        private static string TryResolveLocalPath(string path)
        {
            if (string.IsNullOrWhiteSpace(path))
                return null;

            string[] segments = path.Split(new[] { '/', '\\' }, StringSplitOptions.RemoveEmptyEntries);
            if (segments.Length == 0)
                return null;

            for (int i = 0; i < segments.Length; i++)
            {
                if (segments[i] == "..")
                    return null;
            }

            string wwwDir = ServerHttpClient.GetDiscoveredWwwDirectory();
            string envConfigDir = SolutionPathHelper.ResolveExistingEnvDirectory("MAGIC_CONFIG_DIR");

            bool isCustomEnvConfigDir = envConfigDir != null &&
                (wwwDir == null || !SolutionPathHelper.AreSameDirectory(envConfigDir, wwwDir));

            // 1. Explicit custom MAGIC_CONFIG_DIR override takes highest precedence.
            if (isCustomEnvConfigDir)
            {
                string envMatch = ServerHttpClient.TryCombineSafe(envConfigDir, segments, 0);
                if (envMatch != null)
                    return envMatch;
            }

            // 2. Local v17 assets directory (strip leading "data/" prefix if present).
            string localAssetsDir = ResourceManager.GetLocalAssetsDirectory();
            if (localAssetsDir != null)
            {
                int assetStart = segments[0].Equals("data", StringComparison.OrdinalIgnoreCase) ? 1 : 0;
                string assetMatch = ServerHttpClient.TryCombineSafe(localAssetsDir, segments, assetStart);
                if (assetMatch != null)
                    return assetMatch;
            }

            // 3. Repository local www/ directory (configs, data/badwords.txt, fallback data/*).
            if (wwwDir != null)
            {
                string wwwMatch = ServerHttpClient.TryCombineSafe(wwwDir, segments, 0);
                if (wwwMatch != null)
                    return wwwMatch;
            }

            return null;
        }

        private static WebClient CreateWebClient()
        {
            return new WebClient
            {
                Proxy = null
            };
        }

        public static byte[] DownloadBytes(string path)
        {
            string localPath = ServerHttpClient.TryResolveLocalPath(path);
            if (localPath != null)
            {
                return File.ReadAllBytes(localPath);
            }

            try
            {
                using (WebClient client = ServerHttpClient.CreateWebClient())
                {
                    return client.DownloadData(string.Format("{0}/{1}", ServerCore.ConfigurationServer, path));
                }
            }
            catch (Exception)
            {
                Logging.Warning(string.Format("ServerHttpClient: file {0} doesn't exist", path));
            }

            return null;
        }

        public static string DownloadString(string path)
        {
            string localPath = ServerHttpClient.TryResolveLocalPath(path);
            if (localPath != null)
            {
                return File.ReadAllText(localPath);
            }

            try
            {
                using (WebClient client = ServerHttpClient.CreateWebClient())
                {
                    return client.DownloadString(string.Format("{0}/{1}", ServerCore.ConfigurationServer, path));
                }
            }
            catch (Exception)
            {
                Logging.Warning(string.Format("ServerHttpClient: file {0} doesn't exist", path));
            }

            return null;
        }

        public static LogicJSONObject DownloadJSON(string path)
        {
            string localPath = ServerHttpClient.TryResolveLocalPath(path);
            if (localPath != null)
            {
                try
                {
                    return LogicJSONParser.ParseObject(File.ReadAllText(localPath));
                }
                catch (Exception)
                {
                    Logging.Warning(string.Format("ServerHttpClient: failed to parse local JSON {0}", path));
                    return null;
                }
            }

            try
            {
                using (WebClient client = ServerHttpClient.CreateWebClient())
                {
                    return LogicJSONParser.ParseObject(client.DownloadString(string.Format("{0}/{1}", ServerCore.ConfigurationServer, path)));
                }
            }
            catch (Exception)
            {
                Logging.Warning(string.Format("ServerHttpClient: file {0} doesn't exist", path));
            }

            return null;
        }

        public static byte[] DownloadAsset(string resourceSha, string path)
        {
            try
            {
                using (WebClient client = ServerHttpClient.CreateWebClient())
                {
                    return client.DownloadData(string.Format("{0}/{1}/{2}", ResourceSettings.GetContentUrl(), resourceSha, path));
                }
            }
            catch (Exception)
            {
                Logging.Warning(string.Format("ServerHttpClient: file {0} doesn't exist", path));
            }

            return null;
        }
    }
}