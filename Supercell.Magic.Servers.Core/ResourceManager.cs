namespace Supercell.Magic.Servers.Core
{
    using System;
    using System.IO;
    using System.Text;
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.Helper;
    using Supercell.Magic.Servers.Core.Helper;
    using Supercell.Magic.Servers.Core.Settings;
    using Supercell.Magic.Servers.Core.Util;
    using Supercell.Magic.Titan.CSV;
    using Supercell.Magic.Titan.Json;
    using Supercell.Magic.Titan.Util;
    using Decoder = SevenZip.Compression.LZMA.Decoder;

    public static class ResourceManager
    {
        public static byte[] SERVER_SAVE_FILE_CALENDAR;
        public static byte[] SERVER_SAVE_FILE_GLOBAL;

        public static byte[] COMPRESSED_FINGERPRINT_DATA;
        public static string FINGERPRINT_VERSION;
        public static string FINGERPRINT_JSON;
        public static string FINGERPRINT_SHA;
        
        private static int[] m_version;
        private static string m_localAssetsDir;

        public static string GetLocalAssetsDirectory()
        {
            if (ResourceManager.m_localAssetsDir != null)
                return ResourceManager.m_localAssetsDir;

            string resolved = ResourceManager.ResolveLocalAssetsDirectory();
            if (resolved != null)
                ResourceManager.m_localAssetsDir = resolved;

            return resolved;
        }

        public static string ResolveLocalAssetsDirectory()
        {
            string resolvedEnvDir = SolutionPathHelper.ResolveExistingEnvDirectory(
                "MAGIC_ASSETS_DIR",
                dir => File.Exists(Path.Combine(dir, "fingerprint.json")));
            if (resolvedEnvDir != null)
            {
                return resolvedEnvDir;
            }

            string root = SolutionPathHelper.FindAncestorDirectory(
                dir => File.Exists(Path.Combine(dir, "assets", "fingerprint.json")));

            if (root != null)
            {
                return Path.Combine(root, "assets");
            }

            return null;
        }

        public static void Init()
        {
            ResourceManager.Load();
        }

        private static void Load()
        {
            ResourceManager.LoadFingerprint();
            ResourceManager.LoadResources();
        }

        public static byte[] DecompressAsset(string fileName, byte[] content)
        {
            if (content != null)
            {
                switch (Path.GetExtension(fileName))
                {
                    case ".csv":
                        int offset = 0;

                        // v17+ signed CSV assets (e.g. csv/client_globals.csv) prepend "Sig:" + 64-byte signature
                        if (content.Length > 68 &&
                            content[0] == (byte) 'S' &&
                            content[1] == (byte) 'i' &&
                            content[2] == (byte) 'g' &&
                            content[3] == (byte) ':')
                        {
                            offset = 68;
                        }

                        // Pass through if already uncompressed UTF-8 CSV
                        if (content.Length > offset &&
                            (content[offset] == (byte) '"' ||
                             (content.Length > offset + 3 && content[offset] == (byte) 'N' && content[offset + 1] == (byte) 'a' && content[offset + 2] == (byte) 'm' && content[offset + 3] == (byte) 'e') ||
                             (content.Length > offset + 2 && content[offset] == 0xEF && content[offset + 1] == 0xBB && content[offset + 2] == 0xBF)))
                        {
                            if (offset == 0)
                                return content;
                            byte[] plain = new byte[content.Length - offset];
                            Buffer.BlockCopy(content, offset, plain, 0, plain.Length);
                            return plain;
                        }

                        using (MemoryStream inputStream = new MemoryStream(content, offset, content.Length - offset))
                        {
                            using (MemoryStream outputStream = new MemoryStream())
                            {
                                Decoder decoder = new Decoder();

                                byte[] properties = new byte[5];
                                byte[] fileLengthBytes = new byte[4];

                                inputStream.Read(properties, 0, 5);
                                inputStream.Read(fileLengthBytes, 0, 4);

                                int fileLength = fileLengthBytes[0] | (fileLengthBytes[1] << 8) | (fileLengthBytes[2] << 16) | (fileLengthBytes[3] << 24);

                                decoder.SetDecoderProperties(properties);
                                decoder.Code(inputStream, outputStream, inputStream.Length - 9, fileLength, null);

                                content = outputStream.ToArray();
                            }
                        }

                        break;
                }

                return content;
            }

            return null;
        }

        private static void LoadFingerprint()
        {
            ResourceManager.FINGERPRINT_JSON = ResourceManager.LoadAssetString("fingerprint.json");

            if (ResourceManager.FINGERPRINT_JSON != null)
            {
                LogicJSONObject jsonObject = (LogicJSONObject) LogicJSONParser.Parse(ResourceManager.FINGERPRINT_JSON);

                ResourceManager.FINGERPRINT_SHA = LogicJSONHelper.GetString(jsonObject, "sha");
                ResourceManager.FINGERPRINT_VERSION = LogicJSONHelper.GetString(jsonObject, "version");

                string[] version = ResourceManager.FINGERPRINT_VERSION.Split('.');

                if (version.Length == 3)
                {
                    ResourceManager.m_version = new int[3];

                    for (int i = 0; i < 3; i++)
                    {
                        ResourceManager.m_version[i] = int.Parse(version[i]);
                    }
                }
                else
                {
                    Logging.Error("ResourceManager.loadFingerprint: invalid fingerprint version: " + ResourceManager.FINGERPRINT_VERSION);
                }

                ZLibHelper.CompressInZLibFormat(LogicStringUtil.GetBytes(ResourceManager.FINGERPRINT_JSON), out ResourceManager.COMPRESSED_FINGERPRINT_DATA);
            }
            else
            {
                Logging.Error("ResourceManager.loadFingerprint: fingerprint.json not exist");
            }
        }

        public static void ReloadCalendar()
        {
            string calendarJson = ResourceManager.LoadAssetString("calendar.json") ?? ServerHttpClient.DownloadString("/data/calendar.json");
            if (calendarJson != null)
            {
                ZLibHelper.CompressInZLibFormat(LogicStringUtil.GetBytes(calendarJson), out ResourceManager.SERVER_SAVE_FILE_CALENDAR);
            }
        }

        private static void LoadResources()
        {
            ReloadCalendar();
            string globalsJson = ResourceManager.LoadAssetString("globals.json");
            if (globalsJson != null)
            {
                ZLibHelper.CompressInZLibFormat(LogicStringUtil.GetBytes(globalsJson), out ResourceManager.SERVER_SAVE_FILE_GLOBAL);
            }

            LogicDataTables.Init();
            LogicArrayList<LogicDataTableResource> resources = LogicResources.CreateDataTableResourcesArray();

            for (int i = 0; i < resources.Size(); i++)
            {
                string fileName = resources[i].GetFileName();
                string content = ResourceManager.LoadAssetString(fileName);

                if (content != null)
                {
                    LogicResources.Load(resources, i, new CSVNode(content.Split(new[] {"\r\n", "\n"}, StringSplitOptions.None), fileName));
                }
                else
                {
                    Logging.Error(string.Format("ResourceManager.loadResources: file {0} not exist.", fileName));
                }
            }
        }

        public static string LoadAssetString(string file)
        {
            byte[] bytes = ResourceManager.LoadAsset(file);

            if (bytes != null)
            {
                return Encoding.UTF8.GetString(bytes);
            }

            return null;
        }

        public static byte[] LoadAsset(string file)
        {
            string localDir = ResourceManager.GetLocalAssetsDirectory();
            if (localDir != null)
            {
                string normalized = file.TrimStart('/').Replace('/', Path.DirectorySeparatorChar);
                string fullPath = Path.Combine(localDir, normalized);
                if (File.Exists(fullPath))
                {
                    return ResourceManager.DecompressAsset(file, File.ReadAllBytes(fullPath));
                }
            }

            return ResourceManager.DecompressAsset(file, ServerHttpClient.DownloadAsset(ResourceSettings.ResourceSHA, file));
        }

        public static int GetContentVersion()
        {
            return ResourceManager.m_version[2];
        }
    }
}