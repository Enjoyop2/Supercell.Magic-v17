namespace Supercell.Magic.Servers.Core.Settings
{
    using System;
    using Supercell.Magic.Titan.Json;
    using Supercell.Magic.Titan.Math;
    using Supercell.Magic.Titan.Util;

    public static class EnvironmentSettings
    {
        internal const int RETIRED_CHAT = 6;
        public const int SERVER_TYPE_COUNT = ServerCore.CAPITAL + 1;

        public static ServerConnectionEntry[][] Servers { get; private set; }
        public static ServerSettings Settings { get; private set; }
        public static string DatabaseProvider { get; private set; } = "sqlite";
        public static string PostgresConnection { get; private set; }
        public static string SqlitePath { get; private set; }

        public static string Environment { get; private set; }
        public static int HigherIdCounterSize { get; private set; }
        public static string[] SupportedAppVersions { get; private set; }
        public static string[] SupportedCountries { get; private set; }
        public static string[] DeveloperIPs { get; private set; }

        public static void Init()
        {
            EnvironmentSettings.Servers = new ServerConnectionEntry[SERVER_TYPE_COUNT][];
            EnvironmentSettings.SupportedAppVersions = new string[0];
            EnvironmentSettings.SupportedCountries = new string[0];
            EnvironmentSettings.DeveloperIPs = new string[0];

            for (int i = 0; i < EnvironmentSettings.SERVER_TYPE_COUNT; i++)
            {
                EnvironmentSettings.Servers[i] = new ServerConnectionEntry[0];
            }

            EnvironmentSettings.Load(ServerHttpClient.DownloadJSON("environment.json"));
        }

        public static bool IsSupportedAppVersion(string appVersion)
        {
            if (EnvironmentSettings.SupportedAppVersions.Length > 0)
                return Array.IndexOf(EnvironmentSettings.SupportedAppVersions, appVersion) != -1;
            return true;
        }

        public static bool IsSupportedCountry(string country)
        {
            if (EnvironmentSettings.SupportedCountries.Length > 0)
                return Array.IndexOf(EnvironmentSettings.SupportedCountries, country) != -1;
            return true;
        }

        public static bool IsDeveloperIP(string ip)
        {
            return Array.IndexOf(EnvironmentSettings.DeveloperIPs, ip) != -1;
        }

        public static bool IsStageServer()
        {
            return EnvironmentSettings.Environment.StartsWith("stage");
        }

        public static bool IsIntegrationServer()
        {
            return EnvironmentSettings.Environment.StartsWith("integration");
        }

        public static bool IsProductionServer()
        {
            return EnvironmentSettings.Environment.Equals("prod");
        }

        public static void Load(LogicJSONObject jsonObject)
        {
            EnvironmentSettings.Environment = jsonObject.GetJSONString("environment").GetStringValue();

            LogicJSONObject serverObject = jsonObject.GetJSONObject("servers");

            if (serverObject != null)
            {
                EnvironmentSettings.Settings = new ServerSettings(serverObject.GetJSONObject("settings"));

                EnvironmentSettings.LoadServerArray(serverObject.GetJSONArray("admin"), 0);
                EnvironmentSettings.LoadServerArray(serverObject.GetJSONArray("proxy"), 1);
                EnvironmentSettings.LoadServerArray(serverObject.GetJSONArray("account"), 2);
                EnvironmentSettings.LoadServerArray(serverObject.GetJSONArray("friend"), 3);
                EnvironmentSettings.LoadServerArray(serverObject.GetJSONArray("chat"), RETIRED_CHAT);
                EnvironmentSettings.LoadServerArray(serverObject.GetJSONArray("game"), 9);
                EnvironmentSettings.LoadServerArray(serverObject.GetJSONArray("home"), 10);
                EnvironmentSettings.LoadServerArray(serverObject.GetJSONArray("stream"), 11);
                EnvironmentSettings.LoadServerArray(serverObject.GetJSONArray("league"), 13);
                EnvironmentSettings.LoadServerArray(serverObject.GetJSONArray("war"), ServerCore.WAR);
                EnvironmentSettings.LoadServerArray(serverObject.GetJSONArray("capital"), ServerCore.CAPITAL);
                EnvironmentSettings.LoadServerArray(serverObject.GetJSONArray("battle"), 27);
                EnvironmentSettings.LoadServerArray(serverObject.GetJSONArray("scoring"), 28);
                EnvironmentSettings.LoadServerArray(serverObject.GetJSONArray("search"), 29);
            }

            LogicJSONObject databaseObject = jsonObject.GetJSONObject("database");

            EnvironmentSettings.HigherIdCounterSize = databaseObject?.GetJSONNumber("higher_id_counter_size")?.GetIntValue() ?? 256;
            EnvironmentSettings.DatabaseProvider = databaseObject?.GetJSONString("provider")?.GetStringValue() ?? "sqlite";
            EnvironmentSettings.SqlitePath = databaseObject?.GetJSONString("sqlite")?.GetStringValue();
            EnvironmentSettings.PostgresConnection = databaseObject?.GetJSONString("postgresql")?.GetStringValue();

            EnvironmentSettings.SupportedAppVersions = EnvironmentSettings.LoadStringArray(jsonObject.GetJSONArray("supported_app_versions"));
            EnvironmentSettings.SupportedCountries = EnvironmentSettings.LoadStringArray(jsonObject.GetJSONArray("supported_countries"));
            EnvironmentSettings.DeveloperIPs = EnvironmentSettings.LoadStringArray(jsonObject.GetJSONArray("developer_ips"));
        }

        private static void LoadServerArray(LogicJSONArray jsonArray, int type)
        {
            ServerConnectionEntry[] entries;

            if (jsonArray != null)
            {
                entries = new ServerConnectionEntry[jsonArray.Size()];

                for (int i = 0; i < jsonArray.Size(); i++)
                {
                    entries[i] = new ServerConnectionEntry(jsonArray.GetJSONString(i));
                }
            }
            else
            {
                entries = new ServerConnectionEntry[0];
            }

            EnvironmentSettings.Servers[type] = entries;
        }

        private static string[] LoadStringArray(LogicJSONArray jsonArray)
        {
            string[] stringArray;

            if (jsonArray != null)
            {
                stringArray = new string[jsonArray.Size()];

                for (int i = 0; i < jsonArray.Size(); i++)
                {
                    stringArray[i] = jsonArray.GetJSONString(i).GetStringValue();
                }
            }
            else
            {
                stringArray = new string[0];
            }

            return stringArray;
        }
        
        public static LogicJSONObject Save()
        {
            LogicJSONObject jsonObject = new LogicJSONObject();

            jsonObject.Put("environment", new LogicJSONString(EnvironmentSettings.Environment));

            LogicJSONObject serverObject = new LogicJSONObject();

            serverObject.Put("settings", EnvironmentSettings.Settings.Save());
            serverObject.Put("admin", EnvironmentSettings.SaveServerArray(0));
            serverObject.Put("proxy", EnvironmentSettings.SaveServerArray(1));
            serverObject.Put("account", EnvironmentSettings.SaveServerArray(2));
            serverObject.Put("friend", EnvironmentSettings.SaveServerArray(3));
            serverObject.Put("chat", EnvironmentSettings.SaveServerArray(RETIRED_CHAT));
            serverObject.Put("game", EnvironmentSettings.SaveServerArray(9));
            serverObject.Put("home", EnvironmentSettings.SaveServerArray(10));
            serverObject.Put("stream", EnvironmentSettings.SaveServerArray(11));
            serverObject.Put("league", EnvironmentSettings.SaveServerArray(13));
            serverObject.Put("war", EnvironmentSettings.SaveServerArray(ServerCore.WAR));
            serverObject.Put("capital", EnvironmentSettings.SaveServerArray(ServerCore.CAPITAL));
            serverObject.Put("battle", EnvironmentSettings.SaveServerArray(27));
            serverObject.Put("scoring", EnvironmentSettings.SaveServerArray(28));
            serverObject.Put("search", EnvironmentSettings.SaveServerArray(29));

            jsonObject.Put("servers", serverObject);
            
            LogicJSONObject databaseObject = new LogicJSONObject();

            databaseObject.Put("higher_id_counter_size", new LogicJSONNumber(EnvironmentSettings.HigherIdCounterSize));
            databaseObject.Put("provider", new LogicJSONString(EnvironmentSettings.DatabaseProvider));
            if (!string.IsNullOrWhiteSpace(EnvironmentSettings.PostgresConnection))
                databaseObject.Put("postgresql", new LogicJSONString(EnvironmentSettings.PostgresConnection));

            if (!string.IsNullOrWhiteSpace(EnvironmentSettings.SqlitePath))
            {
                databaseObject.Put("sqlite", new LogicJSONString(EnvironmentSettings.SqlitePath));
            }

            jsonObject.Put("database", databaseObject);

            jsonObject.Put("supported_app_versions", EnvironmentSettings.SaveStringArray(EnvironmentSettings.SupportedAppVersions));
            jsonObject.Put("supported_countries", EnvironmentSettings.SaveStringArray(EnvironmentSettings.SupportedCountries));
            jsonObject.Put("developer_ips", EnvironmentSettings.SaveStringArray(EnvironmentSettings.DeveloperIPs));

            return jsonObject;
        }
        
        private static LogicJSONArray SaveServerArray(int type)
        {
            LogicJSONArray jsonArray = new LogicJSONArray();

            if (EnvironmentSettings.Servers[type] != null)
            {
                ServerConnectionEntry[] connectionEntryArray = EnvironmentSettings.Servers[type];

                for (int i = 0; i < connectionEntryArray.Length; i++)
                {
                    jsonArray.Add(connectionEntryArray[i].Save());
                }
            }

            return jsonArray;
        }

        private static LogicJSONArray SaveStringArray(string[] stringArray)
        {
            LogicJSONArray jsonArray = new LogicJSONArray();

            if (stringArray != null)
            {
                for (int i = 0; i < stringArray.Length; i++)
                {
                    jsonArray.Add(new LogicJSONString(stringArray[i]));
                }
            }

            return jsonArray;
        }
        
        public struct ServerSettings
        {
            public ProxySettings Proxy { get; }
            public AdminSettings Admin { get; }

            public bool ContentValidationModeEnabled { get; }

            public ServerSettings(LogicJSONObject jsonObject)
            {
                this.ContentValidationModeEnabled = jsonObject.GetJSONBoolean("contentValidationModeEnabled").IsTrue();
                this.Proxy = new ProxySettings(jsonObject.GetJSONObject("proxy"));
                this.Admin = new AdminSettings(jsonObject.GetJSONObject("admin"));
            }

            public LogicJSONObject Save()
            {
                LogicJSONObject jsonObject = new LogicJSONObject();

                jsonObject.Put("contentValidationModeEnabled", new LogicJSONBoolean(this.ContentValidationModeEnabled));
                jsonObject.Put("proxy", this.Proxy.Save());
                jsonObject.Put("admin", this.Admin.Save());

                return jsonObject;
            }

            public struct ProxySettings
            {
                public int SessionCapacity { get; }

                public ProxySettings(LogicJSONObject jsonObject)
                {
                    this.SessionCapacity = LogicMath.Clamp(jsonObject.GetJSONNumber("sessionCapacity").GetIntValue(), 0, 16000);
                }

                public LogicJSONObject Save()
                {
                    LogicJSONObject jsonObject = new LogicJSONObject();
                    jsonObject.Put("sessionCapacity", new LogicJSONNumber(this.SessionCapacity));
                    return jsonObject;
                }
            }

            public struct AdminSettings
            {
                public LogicArrayList<string> PresetLevelFiles { get; }

                public AdminSettings(LogicJSONObject jsonObject)
                {
                    LogicJSONArray presetLevelFileArray = jsonObject.GetJSONArray("presetLevelFiles");

                    if (presetLevelFileArray != null)
                    {
                        this.PresetLevelFiles = new LogicArrayList<string>(presetLevelFileArray.Size());

                        for (int i = 0; i < presetLevelFileArray.Size(); i++)
                        {
                            this.PresetLevelFiles.Add(presetLevelFileArray.GetJSONString(i).GetStringValue());
                        }
                    }
                    else
                    {
                        this.PresetLevelFiles = null;
                    }
                }

                public LogicJSONObject Save()
                {
                    LogicJSONObject jsonObject = new LogicJSONObject();

                    if (this.PresetLevelFiles != null)
                    {
                        LogicJSONArray presetLevelFileArray = new LogicJSONArray();

                        for (int i = 0; i < this.PresetLevelFiles.Size(); i++)
                        {
                            presetLevelFileArray.Add(new LogicJSONString(this.PresetLevelFiles[i]));
                        }

                        jsonObject.Put("presetLevelFiles", presetLevelFileArray);
                    }

                    return jsonObject;
                }
            }
        }
        
        public struct ServerConnectionEntry
        {
            public string ServerIP { get; }
            public int ServerPort { get; }
            
            public ServerConnectionEntry(LogicJSONString jsonString)
            {
                string[] connectionString = jsonString.GetStringValue().Split(':');
                Logging.Assert(connectionString.Length == 2, "Malformed connection string!");
                this.ServerIP = connectionString[0];
                this.ServerPort = int.Parse(connectionString[1]);
            }

            public ServerConnectionEntry(string ip, int port)
            {
                this.ServerIP = ip;
                this.ServerPort = port;
            }

            public LogicJSONString Save()
            {
                return new LogicJSONString(string.Format("{0}:{1}", this.ServerIP, this.ServerPort));
            }
        }
    }
}
