namespace Supercell.Magic.Servers.Admin.Logic
{
    using System.Collections.Generic;
    using System.Linq;
    using Newtonsoft.Json.Linq;
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.Util;
    using Supercell.Magic.Servers.Core.Capital;
    using Supercell.Magic.Servers.Core.Database;
    using Supercell.Magic.Servers.Core.Database.Document;

    internal static class DirectoryStore
    {
        internal static long Count(string bucket, string prefix)
        {
            using var db = DatabaseStorage.OpenConnection();
            using var sql = db.CreateCommand();
            sql.CommandText = "SELECT count(*) FROM documents WHERE bucket=@bucket AND doc_key LIKE @prefix";
            sql.Bind("@bucket", bucket);
            sql.Bind("@prefix", prefix + "-%");
            return (long)sql.ExecuteScalar();
        }

        internal static IEnumerable<T> Search<T>(string query, int offset, long? id = null) where T : ServerDocument, new()
        {
            bool clan = typeof(T) == typeof(AllianceDocument);
            string prefix = clan ? "data-" : "game-";
            query = query?.Trim() ?? "";
            if (query.StartsWith('#'))
            {
                var tag = HashTagCodeGenerator.m_instance.ToId(query);
                if (tag == null) yield break;
                id = tag;
            }
            using var db = DatabaseStorage.OpenConnection();
            using var sql = db.CreateCommand();
            var dialect = DatabaseStorage.Dialect;
            string name = dialect.JsonText(clan ? "alliance_name" : "avatar.m_pName");
            string matches = dialect.ContainsName($"coalesce({name},{dialect.JsonText("name")})");
            sql.CommandText = $"""
                SELECT json FROM documents WHERE bucket=@bucket AND doc_key LIKE @prefix
                AND (@query='' OR {matches} OR doc_key=@key)
                ORDER BY id_hi DESC,id_lo DESC LIMIT 51 OFFSET @offset
                """;
            sql.Bind("@bucket", clan ? "magic-alliances" : "magic-players");
            sql.Bind("@prefix", prefix + (id?.ToString() ?? "%"));
            sql.Bind("@query", id.HasValue ? "" : query);
            sql.Bind("@key", prefix + query);
            sql.Bind("@offset", offset);
            using var reader = sql.ExecuteReader();
            while (reader.Read()) yield return ServerDocument.Load<T>(reader.GetString(0));
        }

        internal static object Player(GameDocument doc, HashSet<long> online, bool detail = false)
        {
            var a = doc.LogicClientAvatar;
            return new
            {
                id = ((long)doc.Id).ToString(), tag = HashTagCodeGenerator.m_instance.ToCode(doc.Id),
                name = a.GetName() ?? "Chief", online = online?.Contains(doc.Id), th = a.GetTownHallLevel() + 1,
                bh = a.GetVillage2TownHallLevel() + 1, level = a.GetExpLevel(), xp = a.GetExpPoints(),
                trophies = a.GetScore(), gems = a.GetDiamonds(), clan = a.GetAllianceName(),
                role = a.IsInAlliance() ? a.GetAllianceRole().ToString() : null,
                clanLevel = a.GetAllianceExpLevel(), queued = doc.ServerCommands.Size(),
                resources = detail ? NativeDelivery.Rows(LogicDataType.RESOURCE).Cast<LogicResourceData>()
                    .ToDictionary(d => d.GetName(), d => d.IsPremiumCurrency() ? a.GetDiamonds() : a.GetResourceCount(d)) : null
            };
        }

        private static int CapitalLevel(long id)
        {
            int hall = LogicDataTables.GetCapitalHallData().GetGlobalID();
            foreach (string map in CapitalStore.Read(id).Maps.Values)
                foreach (var building in JObject.Parse(map)["buildings"])
                    if ((int)building["data"] == hall) return ((int?)building["lvl"] ?? 0) + 1;
            return 0;
        }

        internal static object Clan(AllianceDocument doc, bool detail = false)
        {
            var h = doc.Header;
            return new
            {
                id = ((long)doc.Id).ToString(), name = h.GetAllianceName(), tag = HashTagCodeGenerator.m_instance.ToCode(doc.Id),
                level = h.GetExpLevel(), xp = h.GetExpPoints(), maxLevel = LogicDataTables.GetAllianceLevelCount(),
                members = doc.Members.Count, capital = CapitalLevel(doc.Id), wins = h.GetWarWinCount(),
                losses = h.GetWarLostCount(), ties = h.GetWarTieCount(),
                roster = detail ? doc.Members.Select(pair => new
                {
                    id = pair.Key.ToString(), name = pair.Value.GetName(), role = pair.Value.GetRole().ToString(),
                    tag = HashTagCodeGenerator.m_instance.ToCode(pair.Key)
                }) : null
            };
        }
    }
}
