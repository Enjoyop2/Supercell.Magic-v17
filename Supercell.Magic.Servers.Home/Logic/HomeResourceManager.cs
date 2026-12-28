namespace Supercell.Magic.Servers.Home.Logic
{
    using System.Collections.Generic;

    using Supercell.Magic.Logic.Helper;

    using Supercell.Magic.Servers.Core;
    using Supercell.Magic.Servers.Core.Helper;

    using Supercell.Magic.Titan.Json;
    using Supercell.Magic.Titan.Util;

    public static class HomeResourceManager
    {
        /// <summary>
        ///     The second stage as LogicLayoutMigrator of the client opens it for old villages: an outpost, a reinforcement camp, the third
        ///     archer tower and the walls 101 to 110, all of them on their first level.
        /// </summary>
        private static readonly Dictionary<int, int> SECOND_STAGE_BUILDINGS = new Dictionary<int, int>
        {
            [1000078] = 1,
            [1000049] = 1,
            [1000048] = 1,
            [1000033] = 10
        };

        public static byte[] CompressedSecondStageJSON { get; private set; }

        public static void Init()
        {
            // The client has no level file of its own for the new stage. This one has a village with Builder Hall 6 for tests.
            LogicJSONObject level = ServerHttpClient.DownloadJSON("data/level/townhall6.json");
            LogicJSONObject stage = new LogicJSONObject();

            stage.Put("buildings2", HomeResourceManager.CreateBuildings(level.GetJSONArray("buildings2")));
            stage.Put("obstacles2", level.GetJSONArray("obstacles2"));

            ZLibHelper.CompressInZLibFormat(LogicStringUtil.GetBytes(LogicJSONParser.CreateJSONString(stage, 1536)), out byte[] output);
            HomeResourceManager.CompressedSecondStageJSON = output;
        }

        private static LogicJSONArray CreateBuildings(LogicJSONArray levelBuildings)
        {
            Dictionary<int, int> missing = new Dictionary<int, int>(HomeResourceManager.SECOND_STAGE_BUILDINGS);
            LogicJSONArray buildings = new LogicJSONArray();

            for (int i = 0; i < levelBuildings.Size(); i++)
            {
                LogicJSONObject levelBuilding = levelBuildings.GetJSONObject(i);
                int data = LogicJSONHelper.GetInt(levelBuilding, "data", 0);

                if (LogicJSONHelper.GetInt(levelBuilding, "s", 0) == 1 && missing.TryGetValue(data, out int count) && count > 0)
                {
                    missing[data] = count - 1;

                    LogicJSONObject building = new LogicJSONObject();

                    building.Put("data", new LogicJSONNumber(data));
                    building.Put("lvl", new LogicJSONNumber(0));
                    building.Put("x", new LogicJSONNumber(LogicJSONHelper.GetInt(levelBuilding, "x", 0)));
                    building.Put("y", new LogicJSONNumber(LogicJSONHelper.GetInt(levelBuilding, "y", 0)));
                    building.Put("s", new LogicJSONNumber(1));
                    buildings.Add(building);
                }
            }

            return buildings;
        }
    }
}
