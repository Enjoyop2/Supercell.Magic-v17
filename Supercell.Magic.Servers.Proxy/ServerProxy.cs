namespace Supercell.Magic.Servers.Proxy
{
    using System;
    using System.IO;
    using MaxMind.Db;
    using MaxMind.GeoIP2;

    using Supercell.Magic.Servers.Core;
    using Supercell.Magic.Servers.Core.Database;
    using Supercell.Magic.Servers.Core.Network;
    using Supercell.Magic.Servers.Core.Settings;
    using Supercell.Magic.Servers.Core.Util;
    using Supercell.Magic.Servers.Proxy.Network;
    using Supercell.Magic.Servers.Proxy.Network.Message;
    using Supercell.Magic.Servers.Proxy.Session;
    using Supercell.Magic.Titan.Math;

    public static class ServerProxy
    {
        public static DatabaseReader MaxMind { get; private set; }
        public static TcpServerSocket ServerSocket { get; private set; }
        public static DocumentDatabase AccountDatabase { get; private set; }
        public static KeyValueDatabase SessionDatabase { get; private set; }
        public static bool EncryptionEnabled { get; private set; }

        public static void Init()
        {
            int proxyPort = 9339;
            string envProxyPort = Environment.GetEnvironmentVariable("MAGIC_PROXY_PORT");
            if (!string.IsNullOrWhiteSpace(envProxyPort) && int.TryParse(envProxyPort, out int parsedPort) && parsedPort > 0 && parsedPort <= 65535)
                proxyPort = parsedPort;

            // A phone reaches the proxy over the network. The other services stay on the address of environment.json.
            string proxyHost = Environment.GetEnvironmentVariable("MAGIC_PROXY_HOST");
            if (string.IsNullOrWhiteSpace(proxyHost))
                proxyHost = EnvironmentSettings.Servers[ServerCore.Type][ServerCore.Id].ServerIP;

            ServerProxy.EncryptionEnabled = Environment.GetEnvironmentVariable("MAGIC_PROXY_ENCRYPTION") != "0";

            if (!ServerProxy.EncryptionEnabled)
                Logging.Warning("ServerProxy.init: MAGIC_PROXY_ENCRYPTION=0, the clients must talk in plaintext (ADR-0003)");

            const string geoIp = "Assets/GeoIP-Country.mmdb";
            ServerProxy.MaxMind = File.Exists(geoIp) ? new DatabaseReader(geoIp, FileAccessMode.Memory) : null;
            ServerProxy.ServerSocket = new TcpServerSocket(proxyHost, proxyPort);
            ServerProxy.AccountDatabase = new DocumentDatabase("magic-players", "account");
            ServerProxy.SessionDatabase = new KeyValueDatabase("magic-session");

            ServerStatus.OnServerStatusChanged = ServerProxy.OnServerStatusChanged;

            ClientConnectionManager.Init();
            ProxySessionManager.Init();
            MessageHandler.Init();
        }

        private static void OnServerStatusChanged(ServerStatusType type, int time, int args)
        {
            switch (type)
            {
                case ServerStatusType.SHUTDOWN_STARTED:
                    ClientConnectionManager.SendShutdownStartedMessageToConnections(LogicMath.Max(time - TimeUtil.GetTimestamp(), 0));
                    break;
                case ServerStatusType.MAINTENANCE:
                    ClientConnectionManager.DisconnectConnections();
                    break;
            }
        }

        public static int GetStartupCooldownSeconds()
        {
            if (ServerStatus.Status == ServerStatusType.COOLDOWN_AFTER_MAINTENANCE)
                return LogicMath.Max(ServerStatus.Time - TimeUtil.GetTimestamp(), 0);
            return 0;
        }
    }
}