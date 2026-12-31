namespace Supercell.Magic.Servers.Scoring.Logic
{
    using System;
    using System.Collections.Generic;
    using System.Data.Common;
    using System.Linq;
    using Newtonsoft.Json;
    using Newtonsoft.Json.Linq;
    using Supercell.Magic.Logic.Avatar;
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.Util;
    using Supercell.Magic.Servers.Core.Database;
    using Supercell.Magic.Servers.Core.Database.Document;
    using Supercell.Magic.Titan.Json;
    using Supercell.Magic.Titan.Util;

    public static class SeasonSettlement
    {
        // Save the receipt and awards together.
        public static void Close(SeasonDocument last, LogicArrayList<int> prizes, string path = null)
        {
            int season = last.Year * 100 + last.Month;
            using var connection = DatabaseStorage.OpenConnection(path);
            using var transaction = connection.BeginWrite();
            using var command = connection.CreateCommand();
            command.Transaction = transaction;
            command.CommandText = "INSERT INTO kv_store VALUES ('season-results', @season, '[]') ON CONFLICT DO NOTHING";
            command.Bind("@season", season.ToString());
            if (command.ExecuteNonQuery() == 0)
                return;

            var tiers = LogicDataTables.GetTable(LogicDataType.LEAGUE_TIER);
            int legend = (tiers?.GetItemCount() ?? 0) - 1;
            int trophyFloor = legend > 0 ? ((LogicLeagueTierData)tiers.GetItemAt(legend)).GetTrophyFloor()
                                         : LogicDataTables.GetLeagueDataById(22).GetPlacementLimitLow();
            var awards = new List<SeasonAward>();
            for (int village = 0; village < 2; village++)
            {
                var standings = Standings(command, last, village, legend);
                var gems = new Dictionary<long, int>();
                if (village == 0)
                {
                    // Split the clan prize among the top 20 in rank order.
                    var clans = last.AllianceRankingList[0];
                    for (int i = 0; i < Math.Min(prizes.Size(), clans.Size()); i++)
                    {
                        long clan = clans[i].GetId();
                        var members = standings.Where(p => p.Clan == clan).Take(20).ToArray();
                        for (int j = 0; j < members.Length; j++)
                            gems[members[j].Player] = prizes[i] / members.Length + (j < prizes[i] % members.Length ? 1 : 0);
                    }
                }

                foreach (var row in standings)
                {
                    int cap = village == 0 ? trophyFloor
                                           : LogicGamePlayUtil.GetLeagueVillage2(row.Score).GetSeasonTrophyReset();
                    int excess = cap > 0 ? Math.Max(row.Score - cap, 0) : 0;
                    int prize = gems.GetValueOrDefault(row.Player);
                    if (row.Score <= 0 && prize == 0)
                        continue;
                    var award = new SeasonAward(row.Player, season, village, row.Rank, row.Score, excess, prize);
                    if (Apply(command, award))
                        awards.Add(award);
                }
            }

            command.CommandText = "UPDATE kv_store SET value = @awards WHERE db_name = 'season-results' AND kv_key = @season";
            command.Bind("@awards", JsonConvert.SerializeObject(awards));
            command.ExecuteNonQuery();
            transaction.Commit();
        }

        private static List<(long Player, long? Clan, int Score, int Rank)> Standings(DbCommand command, SeasonDocument last, int village, int legend)
        {
            var rows = new List<(long Player, long? Clan, int Score, int Rank)>();
            var d = DatabaseStorage.Dialect;
            string eligible = village == 0 && legend > 0
                ? $" AND {d.JsonNumber("avatar.m_leagueTier")} = {legend} AND {d.JsonNumber("avatar.m_matchmakingType")} = 1" : "";
            if (village == 0)
            {
                var enrolled = new HashSet<long>();
                if (legend > 0)
                {
                    command.CommandText = $@"SELECT (id_hi << 32) | (id_lo & 4294967295) FROM documents
                        WHERE bucket='magic-players' AND doc_key LIKE 'game-%'{eligible}";
                    using var enrollment = command.ExecuteReader();
                    while (enrollment.Read())
                        enrolled.Add(enrollment.GetInt64(0));
                }
                for (int i = 0; i < last.AvatarRankingList.Size(); i++)
                {
                    var entry = last.AvatarRankingList[i];
                    // Weekly scores do not consume Legend positions.
                    if (legend <= 0 || entry.GetLeagueType() == legend && enrolled.Contains(entry.GetId()))
                        rows.Add((entry.GetId(), entry.GetAllianceId() == null ? null : (long)entry.GetAllianceId(),
                                  entry.GetScore(), legend > 0 ? rows.Count + 1 : entry.GetOrder()));
                }
            }
            else
            {
                for (int i = 0; i < last.AvatarDuelRankingList.Size(); i++)
                {
                    var entry = last.AvatarDuelRankingList[i];
                    rows.Add((entry.GetId(), null, entry.GetScore(), entry.GetOrder()));
                }
            }

            if (rows.Count == 0 && (village != 0 || legend <= 0 || last.AvatarRankingList.Size() == 0))
                return rows;
            var ranked = rows.Select(r => r.Player).ToHashSet();
            string score = village == 0 ? "m_score" : "m_duelScore";
            string legacyScore = village == 0 ? "score" : "duel_score";
            command.CommandText = $@"SELECT player,clan,score FROM (SELECT substr(doc_key,6) AS player,id_hi,id_lo, COALESCE({d.JsonNumber("avatar.m_allianceId")},
                CASE WHEN {d.JsonNumber("badge_id")} <> -1 THEN
                  ({d.JsonNumber("alliance_id_high")} << 32) | ({d.JsonNumber("alliance_id_low")} & 4294967295) END) AS clan,
                COALESCE({d.JsonNumber("avatar." + score)},{d.JsonNumber(legacyScore)}) AS score FROM documents
                WHERE bucket='magic-players' AND doc_key LIKE 'game-%'{eligible}) standings WHERE score > 0 ORDER BY score DESC, id_hi, id_lo";
            using var reader = command.ExecuteReader();
            while (reader.Read())
            {
                long player = long.Parse(reader.GetString(0));
                if (!ranked.Contains(player))
                    rows.Add((player, reader.IsDBNull(1) ? null : reader.GetInt64(1), reader.GetInt32(2), rows.Count + 1));
            }
            return rows;
        }

        private static bool Apply(DbCommand command, SeasonAward award)
        {
            command.CommandText = "SELECT json FROM documents WHERE bucket='magic-players' AND doc_key=@player" + DatabaseStorage.Dialect.ForUpdate;
            command.Bind("@player", "game-" + award.Player);
            string saved = (string)command.ExecuteScalar();
            bool applied = false;
            if (saved != null)
            {
                var document = JObject.Parse(saved);
                if (document["avatar"] == null)
                {
                    var legacy = ServerDocument.Load<GameDocument>(saved);
                    document["avatar"] = JObject.Parse(LogicJSONParser.CreateJSONString(legacy.LogicClientAvatar.CreateJson()));
                }
                if (document["avatar"] is JObject data)
                {
                    var avatar = new LogicClientAvatar();
                    avatar.ParseJson(LogicJSONParser.ParseObject(data.ToString(Formatting.None)));
                    if (!award.Applied(avatar))
                    {
                        award.Apply(avatar);
                        var result = JObject.Parse(LogicJSONParser.CreateJSONString(avatar.CreateJson()));
                        foreach (string field in new[] { "m_score", "m_duelScore", "m_prestigeScore", "m_duelPrestigeScore",
                                   "m_diamonds", "m_freeDiamonds", "m_pAvatarTournamentStats", "m_pAvatarDuelTournamentStats",
                                   "m_attackWinCount", "m_attackLoseCount", "m_defenseWinCount", "m_defenseLoseCount", "m_pVariables" })
                            data[field] = result[field];
                        command.CommandText = "UPDATE documents SET json=@json, cas=cas+1 WHERE bucket='magic-players' AND doc_key=@player";
                        command.Bind("@json", document.ToString(Formatting.None));
                        applied = command.ExecuteNonQuery() == 1;
                        command.Parameters.RemoveAt("@json");
                    }
                }
            }
            command.Parameters.RemoveAt("@player");
            return applied;
        }
    }
}
