namespace Supercell.Magic.Servers.Game.Logic
{
    using System.Collections.Generic;
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.Home;
    using Supercell.Magic.Servers.Core;
    using Supercell.Magic.Servers.Core.Helper;

    public static class GameResourceManager
    {
        public static byte[] CompressedStartingHomeJSON { get; private set; }
        public static LogicClientHome[] NpcHomes { get; private set; }
        
        public static void Init()
        {
            GameResourceManager.CompressedStartingHomeJSON = GameResourceManager.Compress(ServerHttpClient.DownloadBytes("data/level/starting_home.json"));
            GameResourceManager.NpcHomes = new LogicClientHome[LogicDataTables.GetTable(LogicDataType.NPC).GetItemCount()];

            LogicDataTable table = LogicDataTables.GetTable(LogicDataType.NPC);

            for (int i = 0; i < table.GetItemCount(); i++)
            {
                LogicNpcData data = (LogicNpcData)table.GetItemAt(i);
                if (data.GetName() == "CAPITAL_TUTORIAL")
                {
                    var practice = new LogicClientHome();
                    practice.GetCompressibleHomeJSON().Set(Compress(System.Text.Encoding.UTF8.GetBytes(ResourceManager.LoadAssetString(data.GetLevelFile()))));
                    NpcHomes[i] = practice;
                    continue;
                }

                string levelFile = data.GetLevelFile();

                if (string.IsNullOrWhiteSpace(levelFile))
                    continue;

                byte[] levelBytes = ServerHttpClient.DownloadBytes("data/" + levelFile);

                if (levelBytes == null)
                    continue;

                LogicClientHome logicClientHome = new LogicClientHome();

                logicClientHome.GetCompressibleHomeJSON().Set(GameResourceManager.Compress(levelBytes));

                GameResourceManager.NpcHomes[i] = logicClientHome;
            }
        }

        public static bool TryGetNpcHome(int npcInstanceId, out LogicClientHome home)
        {
            if (GameResourceManager.NpcHomes != null &&
                npcInstanceId >= 0 &&
                npcInstanceId < GameResourceManager.NpcHomes.Length &&
                GameResourceManager.NpcHomes[npcInstanceId] != null)
            {
                home = GameResourceManager.NpcHomes[npcInstanceId];
                return true;
            }

            home = null;
            return false;
        }
        
        private static byte[] Compress(byte[] json)
        {
            ZLibHelper.CompressInZLibFormat(json, out byte[] output);
            return output;
        }
    }
}