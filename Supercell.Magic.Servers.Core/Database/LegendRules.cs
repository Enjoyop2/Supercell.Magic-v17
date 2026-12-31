namespace Supercell.Magic.Servers.Core.Database
{
    using System;
    using Supercell.Magic.Logic;
    using Supercell.Magic.Logic.Command.Server;
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.Helper;
    using Supercell.Magic.Servers.Core.Database.Document;
    using Supercell.Magic.Titan.Json;

    public static class LegendRules
    {
        public const int DaySeconds = 86400;
        private static readonly LogicConfiguration s_configuration = new LogicConfiguration();
        private static readonly int s_offset;

        static LegendRules()
        {
            var globals = LogicJSONParser.ParseObject(ResourceManager.LoadAssetString("globals.json"));
            s_configuration.Load(globals);
            s_offset = LogicJSONHelper.GetInt(globals.GetJSONObject("Globals"), "HvAttackStartOfDayOffset") * 3600;
        }

        public static int DayStart(int timestamp)
        {
            return (int)Math.Floor((timestamp - s_offset) / (double)DaySeconds) * DaySeconds + s_offset;
        }

        public static int DailyLimit(int trophies)
        {
            var rows = s_configuration.GetJson().GetJSONObject("Village1").GetJSONArray("LegendLeagueDailyAttacks");
            int minimum = int.MaxValue;
            for (int i = 0; i < rows.Size(); i++)
            {
                var row = rows.GetJSONObject(i);
                int count = LogicJSONHelper.GetInt(row, "Count");
                if (trophies >= LogicJSONHelper.GetInt(row, "Trophies"))
                    return count;
                minimum = Math.Min(minimum, count);
            }
            return rows.Size() == 0 ? 0 : minimum;
        }

        public static int MaxBattleCount(int tier)
        {
            return LogicDataTables.GetDataById(GlobalID.CreateGlobalID((int)LogicDataType.LEAGUE_TIER + 1, tier), LogicDataType.LEAGUE_TIER) is LogicLeagueTierData data
                ? data.GetMaxBattleCount() : 0;
        }

        public static bool IsShielded(GameDocument player, int timestamp)
        {
            if (player.LogicClientAvatar.GetMatchmakingType() == 1)
                return player.LegendShieldEndTime > timestamp;
            return player.SaveTime >= 0 && (long)player.SaveTime + player.LogicClientHome.GetShieldDurationSeconds() > timestamp;
        }

        public static LogicBuyLegendShieldCommand BuyShield(GameDocument player, LogicShieldData data, int now)
        {
            var purchase = new LogicBuyLegendShieldCommand();
            purchase.SetData(data, Math.Max(now, player.LegendShieldEndTime) + data.GetTimeHours() * 3600);
            return purchase;
        }

        public static int TrophyChange(int stars, int destruction)
        {
            return s_configuration.GetLegendLeagueTrophyChange(stars, destruction);
        }
    }
}
