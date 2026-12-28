namespace Supercell.Magic.Servers.Core.Settings
{
    using Supercell.Magic.Titan.Json;

    public static class GamePlaySettings
    {
        public static bool FriendlyChallengeEnabled { get; private set; }
        public static bool OpAttackEnabled { get; private set; }
        public static bool OpRankingEnabled { get; private set; }

        /// <summary>Whether the Home service stops a game when the client has another checksum. Otherwise it logs a warning and plays on.</summary>
        public static bool StrictChecksum { get; private set; }
        public static bool CapitalRaidDebug { get; private set; }

        public static void Init()
        {
            GamePlaySettings.Load(ServerHttpClient.DownloadJSON("gameplay.json"));
        }

        public static void Load(LogicJSONObject jsonObject)
        {
            GamePlaySettings.FriendlyChallengeEnabled = jsonObject.GetJSONBoolean("friendlyChallengeEnabled").IsTrue();
            GamePlaySettings.OpAttackEnabled = jsonObject.GetJSONBoolean("opAttackEnabled").IsTrue();
            GamePlaySettings.OpRankingEnabled = jsonObject.GetJSONBoolean("opRankingEnabled").IsTrue();
            CapitalRaidDebug = jsonObject.GetJSONBoolean("capitalRaidDebug")?.IsTrue() ?? false;
            GamePlaySettings.StrictChecksum = jsonObject.GetJSONBoolean("strictChecksum")?.IsTrue() ?? true;
        }

        public static LogicJSONObject Save()
        {
            LogicJSONObject jsonObject = new LogicJSONObject();
            
            jsonObject.Put("friendlyChallengeEnabled", new LogicJSONBoolean(GamePlaySettings.FriendlyChallengeEnabled));
            jsonObject.Put("opAttackEnabled", new LogicJSONBoolean(GamePlaySettings.OpAttackEnabled));
            jsonObject.Put("opRankingEnabled", new LogicJSONBoolean(GamePlaySettings.OpRankingEnabled));
            jsonObject.Put("strictChecksum", new LogicJSONBoolean(GamePlaySettings.StrictChecksum));

            if (CapitalRaidDebug) jsonObject.Put("capitalRaidDebug", new LogicJSONBoolean(true));
            return jsonObject;
        }
    }
}