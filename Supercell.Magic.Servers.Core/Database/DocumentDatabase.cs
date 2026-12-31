namespace Supercell.Magic.Servers.Core.Database
{
    using System;
    using System.Collections.Generic;
    using System.Data.Common;
    using System.Runtime.CompilerServices;
    using System.Text.RegularExpressions;
    using System.Threading;
    using System.Threading.Tasks;
    using Newtonsoft.Json;
    using Newtonsoft.Json.Linq;
    using Supercell.Magic.Servers.Core.Database.Document;
    using Supercell.Magic.Servers.Core.Settings;
    using Supercell.Magic.Titan.Json;
    using Supercell.Magic.Titan.Math;
    using Supercell.Magic.Titan.Util;

    public class DocumentDatabase
    {
        public const string QUERY_HIGHER_ID = "SELECT MAX(" + ServerDocument.JSON_ATTRIBUTE_ID_LOW + ") FROM `%BUCKET%` WHERE meta().id LIKE '%KEY_PREFIX%%' AND " + ServerDocument.JSON_ATTRIBUTE_ID_HIGH + " == %ID_HIGH%";

        private static readonly string[] s_knownJsonFields =
        {
            "alliance_name", "required_duel_score", "required_score", "lastSessionTime",
            "member_count", "createTime", "duel_score", "badge_id", "war_freq",
            "xp_level", "origin", "score", "type", "name", "id_hi", "id_lo",
            "required_town_hall_level", "family_friendly"
        };

        private static readonly Dictionary<string, string> s_avatarJsonFields = new Dictionary<string, string>
        {
            { "name", "m_pName" },
            { "xp_level", "m_expLevel" },
            { "score", "m_score" },
            { "duel_score", "m_duelScore" },
            { "badge_id", "m_allianceBadgeInfo" },
            { "alliance_name", "m_allianceName" }
        };

        private readonly string m_bucketName;
        private readonly string m_keyPrefix;
        private readonly string m_databasePath;

        private int m_seedCounter;

        public DocumentDatabase(string type, string keyPrefix, string databasePath = null)
        {
            this.m_bucketName = string.IsNullOrWhiteSpace(type) ? "default" : type;
            this.m_keyPrefix = keyPrefix + "-";
            this.m_databasePath = databasePath;

            using (DbConnection conn = DatabaseStorage.OpenConnection(this.m_databasePath))
            {
            }
        }

        public void CreateIndex(string indexName, params string[] args)
        {
        }

        public void CreateIndexWithFilter(string indexName, string filter, params string[] args)
        {
        }

        public int[] GetCounterHigherIDs()
        {
            int[] highIds = new int[EnvironmentSettings.HigherIdCounterSize];
            using var connection = DatabaseStorage.OpenConnection(this.m_databasePath);
            using var command = connection.CreateCommand();
            command.CommandText = "SELECT name, value FROM counters WHERE bucket=@bucket";
            command.Bind("@bucket", this.m_bucketName);
            using var rows = command.ExecuteReader();
            var values = new Dictionary<string, int>();
            while (rows.Read())
                values[rows.GetString(0)] = (int)rows.GetInt64(1);
            for (int i = 0; i < highIds.Length; i++)
                values.TryGetValue("counter_" + i, out highIds[i]);
            return highIds;
        }

        public int[] GetDocumentHigherIDs()
        {
            int[] highIds = new int[EnvironmentSettings.HigherIdCounterSize];
            using var connection = DatabaseStorage.OpenConnection(this.m_databasePath);
            using var command = connection.CreateCommand();
            command.CommandText = @"SELECT id_hi, MAX(id_lo) FROM documents
                WHERE bucket=@bucket AND doc_key LIKE @prefix AND id_hi>=0 AND id_hi<@size
                GROUP BY id_hi";
            command.Bind("@bucket", this.m_bucketName);
            command.Bind("@prefix", this.m_keyPrefix + "%");
            command.Bind("@size", highIds.Length);
            using var rows = command.ExecuteReader();
            while (rows.Read())
                if (!rows.IsDBNull(1))
                    highIds[rows.GetInt32(0)] = rows.GetInt32(1);
            return highIds;
        }

        public void Destruct()
        {
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public string BuildKeyName(long id)
        {
            return this.m_keyPrefix + id;
        }

        // Bind client values as parameters.
        public Task<IQueryResult<T>> ExecuteCommand<T>(string query, params (string Name, object Value)[] parameters)
        {
            try
            {
                string sql = this.TranslateQuery(query);
                List<T> rows = new List<T>();

                using (DbConnection conn = DatabaseStorage.OpenConnection(this.m_databasePath))
                using (DbCommand cmd = conn.CreateCommand())
                {
                    cmd.CommandText = sql;
                    cmd.Bind("@documentBucket", this.m_bucketName);

                    foreach ((string name, object value) in parameters)
                        cmd.Bind(name, value);

                    using (DbDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            JObject obj = new JObject();

                            for (int i = 0; i < reader.FieldCount; i++)
                            {
                                string colName = reader.GetName(i);
                                object raw = reader.IsDBNull(i) ? null : reader.GetValue(i);
                                obj[colName] = raw == null ? JValue.CreateNull() : JToken.FromObject(raw);
                            }

                            if (typeof(T) == typeof(JObject))
                                rows.Add((T) (object) obj);
                            else if (typeof(T) == typeof(JToken))
                                rows.Add((T) (object) obj);
                            else
                                rows.Add(obj.ToObject<T>());
                        }
                    }
                }

                return Task.FromResult<IQueryResult<T>>(new QueryResult<T>
                {
                    Success = true,
                    Status = QueryStatus.Success,
                    Rows = rows
                });
            }
            catch (Exception ex)
            {
                Logging.Error("DocumentDatabase::executeCommand: " + ex.Message + " | query: " + query);
                return Task.FromResult<IQueryResult<T>>(new QueryResult<T>
                {
                    Success = false,
                    Status = QueryStatus.Failure,
                    Message = ex.Message
                });
            }
        }

        public Task<IViewResult<T>> ExecuteCommand<T>(ViewQuery query)
        {
            try
            {
                List<T> values = new List<T>();
                string order = query.IsDescending ? "DESC" : "ASC";
                int limit = query.LimitCount > 0 ? query.LimitCount : 200;

                string scoreField = query.ViewName == "leaderboard_1" ? "duel_score" : "score";
                var d = DatabaseStorage.Dialect;
                string playerCountry = $@"COALESCE(
                    NULLIF(TRIM({d.JsonText("avatar.m_pCreateCountry")}), ''),
                    NULLIF(TRIM({d.JsonText("avatar_v17.avatarMetadata944")}), ''),
                    (SELECT TRIM({d.JsonText("country", "a.json")}) FROM documents AS a
                     WHERE a.bucket = documents.bucket AND a.id_hi = documents.id_hi AND a.id_lo = documents.id_lo
                       AND a.doc_key LIKE 'account-%' LIMIT 1), '')";
                string country = query.DesignDoc == "players" ? playerCountry : "NULL";
                string filter = query.PlayerId.HasValue ? " AND doc_key = @player" : "";
                if (query.Country != null)
                    filter += " AND LOWER(ranking_country) = LOWER(@country)";
                if (query.RegionId.HasValue)
                    filter += $" AND {d.JsonNumber("origin")} = @region";
                if (query.LeagueInstanceId.HasValue)
                    filter += $@" AND COALESCE({d.JsonNumber("avatar.m_leagueGroupId")},
                                    {d.JsonNumber("avatar.m_leagueInstanceId")},
                                    ({d.JsonNumber("league_id_high")} << 32) | ({d.JsonNumber("league_id_low")} & 4294967295)) = @league";
                if (query.LeagueSeason.HasValue)
                    filter += $" AND {d.JsonNumber("avatar.m_leagueSeasonId")} = @season";
                if (query.TownHallLevel.HasValue)
                    filter += $" AND {d.JsonNumber("avatar.m_townHallLevel")} = @townHall";
                if (query.LegendsOnly)
                    filter += $" AND COALESCE({d.JsonNumber("avatar.m_matchmakingType")}, {d.JsonNumber("avatar_v17.legendLeagueState")}) = 1";

                string ordering = $"COALESCE(CAST({GetJsonFieldExpression(scoreField)} AS BIGINT), 0) {order}, id_hi, id_lo";
                if (query.ByLeagueTier)
                    ordering = $"COALESCE({d.JsonNumber("avatar.m_leagueTier")}, 0) {order}, {ordering}";
                string candidates = $@"FROM (
                        SELECT json, doc_key, id_hi, id_lo, {country} AS ranking_country FROM documents
                        WHERE bucket = @bucket AND doc_key LIKE @prefix
                    ) candidates WHERE TRUE {filter}";
                // Read the viewer and the top 200 in one snapshot.
                string sql = query.IncludeRankOf.HasValue
                    ? $@"SELECT json, ranking_country, position_no, total FROM (
                            SELECT json, ranking_country, doc_key, ROW_NUMBER() OVER (ORDER BY {ordering}) AS position_no,
                                   COUNT(*) OVER () AS total {candidates}
                         ) standings WHERE position_no <= 200 OR doc_key = @viewer ORDER BY position_no"
                    : $"SELECT json, ranking_country {candidates} ORDER BY {ordering} LIMIT {limit}";

                using (DbConnection conn = DatabaseStorage.OpenConnection(this.m_databasePath))
                using (DbCommand cmd = conn.CreateCommand())
                {
                    cmd.CommandText = sql;
                    cmd.Bind("@bucket", this.m_bucketName);
                    cmd.Bind("@prefix", this.m_keyPrefix + "%");

                    if (query.PlayerId.HasValue)
                        cmd.Bind("@player", this.BuildKeyName(query.PlayerId.Value));
                    if (query.Country != null)
                        cmd.Bind("@country", query.Country);
                    if (query.RegionId.HasValue)
                        cmd.Bind("@region", query.RegionId.Value);
                    if (query.LeagueInstanceId.HasValue)
                        cmd.Bind("@league", query.LeagueInstanceId.Value);

                    if (query.IncludeRankOf.HasValue)
                        cmd.Bind("@viewer", this.BuildKeyName(query.IncludeRankOf.Value));
                    if (query.LeagueSeason.HasValue)
                        cmd.Bind("@season", query.LeagueSeason.Value);
                    if (query.TownHallLevel.HasValue)
                        cmd.Bind("@townHall", query.TownHallLevel.Value);

                    using (DbDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            JObject doc = JObject.Parse(reader.GetString(0));
                            JObject row = this.ProjectLeaderboardRow(query.DesignDoc, query.ViewName, doc);
                            if (query.DesignDoc == "players")
                                row["country"] = reader.GetString(1);
                            if (query.IncludeRankOf.HasValue)
                            {
                                row["position"] = reader.GetInt32(2);
                                row["total"] = reader.GetInt32(3);
                            }

                            if (typeof(T) == typeof(JObject))
                                values.Add((T) (object) row);
                            else if (typeof(T) == typeof(JToken))
                                values.Add((T) (object) row);
                            else
                                values.Add(row.ToObject<T>());
                        }
                    }
                }

                return Task.FromResult<IViewResult<T>>(new ViewResult<T>
                {
                    Success = true,
                    Values = values
                });
            }
            catch (Exception ex)
            {
                return Task.FromResult<IViewResult<T>>(new ViewResult<T>
                {
                    Success = false,
                    Error = ex.Message
                });
            }
        }

        public Task<IOperationResult<string>> Get(long key)
        {
            string docKey = this.BuildKeyName(key);

            try
            {
                using (DbConnection conn = DatabaseStorage.OpenConnection(this.m_databasePath))
                using (DbCommand cmd = conn.CreateCommand())
                {
                    cmd.CommandText = "SELECT json, cas FROM documents WHERE bucket = @bucket AND doc_key = @key;";
                    cmd.Bind("@bucket", this.m_bucketName);
                    cmd.Bind("@key", docKey);

                    using (DbDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            return Task.FromResult<IOperationResult<string>>(new OperationResult<string>
                            {
                                Success = true,
                                Status = ResponseStatus.Success,
                                Value = reader.GetString(0),
                                Cas = (ulong) reader.GetInt64(1)
                            });
                        }
                    }
                }

                return Task.FromResult<IOperationResult<string>>(new OperationResult<string>
                {
                    Success = false,
                    Status = ResponseStatus.KeyNotFound
                });
            }
            catch (Exception ex)
            {
                return Task.FromResult<IOperationResult<string>>(new OperationResult<string>
                {
                    Success = false,
                    Status = ResponseStatus.Failure,
                    Message = ex.Message
                });
            }
        }

        public Task<IDocumentResult<string>[]> Get(IEnumerable<string> ids)
        {
            List<IDocumentResult<string>> list = new List<IDocumentResult<string>>();

            using (DbConnection conn = DatabaseStorage.OpenConnection(this.m_databasePath))
            {
                foreach (string id in ids)
                {
                    using (DbCommand cmd = conn.CreateCommand())
                    {
                        cmd.CommandText = "SELECT json, cas FROM documents WHERE bucket = @bucket AND doc_key = @key;";
                        cmd.Bind("@bucket", this.m_bucketName);
                        cmd.Bind("@key", id);

                        using (DbDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                list.Add(new DocumentResult<string>
                                {
                                    Success = true,
                                    Status = ResponseStatus.Success,
                                    Id = id,
                                    Content = reader.GetString(0),
                                    Cas = (ulong) reader.GetInt64(1)
                                });
                            }
                            else
                            {
                                list.Add(new DocumentResult<string>
                                {
                                    Success = false,
                                    Status = ResponseStatus.KeyNotFound,
                                    Id = id
                                });
                            }
                        }
                    }
                }
            }

            return Task.FromResult(list.ToArray());
        }

        public Task<IDocumentResult<string>[]> Get(LogicArrayList<LogicLong> ids)
        {
            string[] keys = new string[ids.Size()];
            for (int i = 0; i < keys.Length; i++)
                keys[i] = this.BuildKeyName(ids[i]);
            return this.Get(keys);
        }

        public Task<IOperationResult<string>> Insert(long key, string json)
        {
            string docKey = this.BuildKeyName(key);
            DocumentDatabase.ExtractIds(json, out int? idHi, out int? idLo);

            try
            {
                using (DbConnection conn = DatabaseStorage.OpenConnection(this.m_databasePath))
                using (DbCommand cmd = conn.CreateCommand())
                {
                    cmd.CommandText = @"
                        INSERT INTO documents (bucket, doc_key, id_hi, id_lo, json, cas)
                        VALUES (@bucket, @key, @idHi, @idLo, @json, 1) ON CONFLICT(bucket,doc_key) DO NOTHING;";
                    cmd.Bind("@bucket", this.m_bucketName);
                    cmd.Bind("@key", docKey);
                    cmd.Bind("@idHi", (object) idHi ?? DBNull.Value);
                    cmd.Bind("@idLo", (object) idLo ?? DBNull.Value);
                    cmd.Bind("@json", json);
                    if (cmd.ExecuteNonQuery() == 0)
                        return Task.FromResult<IOperationResult<string>>(new OperationResult<string> { Status = ResponseStatus.KeyExists });
                }

                return Task.FromResult<IOperationResult<string>>(new OperationResult<string>
                {
                    Success = true,
                    Status = ResponseStatus.Success,
                    Value = json,
                    Cas = 1
                });
            }
            catch (Exception ex)
            {
                return Task.FromResult<IOperationResult<string>>(new OperationResult<string>
                {
                    Success = false,
                    Status = ResponseStatus.Failure,
                    Message = ex.Message
                });
            }
        }

        public Task<IOperationResult<string>> InsertOrUpdate(long key, string json)
        {
            string docKey = this.BuildKeyName(key);
            DocumentDatabase.ExtractIds(json, out int? idHi, out int? idLo);

            try
            {
                ulong newCas = 1;

                using (DbConnection conn = DatabaseStorage.OpenConnection(this.m_databasePath))
                using (DbCommand cmd = conn.CreateCommand())
                {
                    cmd.CommandText = @"
                        INSERT INTO documents (bucket, doc_key, id_hi, id_lo, json, cas)
                        VALUES (@bucket, @key, @idHi, @idLo, @json, 1)
                        ON CONFLICT(bucket, doc_key) DO UPDATE SET
                            id_hi = excluded.id_hi,
                            id_lo = excluded.id_lo,
                            json = excluded.json,
                            cas = documents.cas + 1
                        RETURNING cas;";
                    cmd.Bind("@bucket", this.m_bucketName);
                    cmd.Bind("@key", docKey);
                    cmd.Bind("@idHi", (object) idHi ?? DBNull.Value);
                    cmd.Bind("@idLo", (object) idLo ?? DBNull.Value);
                    cmd.Bind("@json", json);

                    object res = cmd.ExecuteScalar();
                    if (res != null && res != DBNull.Value)
                        newCas = (ulong) Convert.ToInt64(res);
                }

                return Task.FromResult<IOperationResult<string>>(new OperationResult<string>
                {
                    Success = true,
                    Status = ResponseStatus.Success,
                    Value = json,
                    Cas = newCas
                });
            }
            catch (Exception ex)
            {
                return Task.FromResult<IOperationResult<string>>(new OperationResult<string>
                {
                    Success = false,
                    Status = ResponseStatus.Failure,
                    Message = ex.Message
                });
            }
        }

        public Task<IOperationResult<string>> Update(long key, string json)
        {
            string docKey = this.BuildKeyName(key);
            DocumentDatabase.ExtractIds(json, out int? idHi, out int? idLo);

            try
            {
                using (DbConnection conn = DatabaseStorage.OpenConnection(this.m_databasePath))
                using (DbCommand cmd = conn.CreateCommand())
                {
                    cmd.CommandText = @"
                        UPDATE documents
                        SET id_hi = @idHi, id_lo = @idLo, json = @json, cas = cas + 1
                        WHERE bucket = @bucket AND doc_key = @key
                        RETURNING cas;";
                    cmd.Bind("@bucket", this.m_bucketName);
                    cmd.Bind("@key", docKey);
                    cmd.Bind("@idHi", (object) idHi ?? DBNull.Value);
                    cmd.Bind("@idLo", (object) idLo ?? DBNull.Value);
                    cmd.Bind("@json", json);

                    object res = cmd.ExecuteScalar();

                    if (res == null || res == DBNull.Value)
                    {
                        return Task.FromResult<IOperationResult<string>>(new OperationResult<string>
                        {
                            Success = false,
                            Status = ResponseStatus.KeyNotFound
                        });
                    }

                    return Task.FromResult<IOperationResult<string>>(new OperationResult<string>
                    {
                        Success = true,
                        Status = ResponseStatus.Success,
                        Value = json,
                        Cas = (ulong) Convert.ToInt64(res)
                    });
                }
            }
            catch (Exception ex)
            {
                return Task.FromResult<IOperationResult<string>>(new OperationResult<string>
                {
                    Success = false,
                    Status = ResponseStatus.Failure,
                    Message = ex.Message
                });
            }
        }

        public Task<IOperationResult<string>> Update(long key, string json, ulong cas)
        {
            string docKey = this.BuildKeyName(key);
            DocumentDatabase.ExtractIds(json, out int? idHi, out int? idLo);

            try
            {
                using (DbConnection conn = DatabaseStorage.OpenConnection(this.m_databasePath))
                using (DbCommand cmd = conn.CreateCommand())
                {
                    cmd.CommandText = @"
                        UPDATE documents
                        SET id_hi = @idHi, id_lo = @idLo, json = @json, cas = cas + 1
                        WHERE bucket = @bucket AND doc_key = @key AND cas = @cas
                        RETURNING cas;";
                    cmd.Bind("@bucket", this.m_bucketName);
                    cmd.Bind("@key", docKey);
                    cmd.Bind("@idHi", (object) idHi ?? DBNull.Value);
                    cmd.Bind("@idLo", (object) idLo ?? DBNull.Value);
                    cmd.Bind("@json", json);
                    cmd.Bind("@cas", (long) cas);

                    object res = cmd.ExecuteScalar();

                    if (res == null || res == DBNull.Value)
                    {
                        return Task.FromResult<IOperationResult<string>>(new OperationResult<string>
                        {
                            Success = false,
                            Status = ResponseStatus.KeyExists
                        });
                    }

                    return Task.FromResult<IOperationResult<string>>(new OperationResult<string>
                    {
                        Success = true,
                        Status = ResponseStatus.Success,
                        Value = json,
                        Cas = (ulong) Convert.ToInt64(res)
                    });
                }
            }
            catch (Exception ex)
            {
                return Task.FromResult<IOperationResult<string>>(new OperationResult<string>
                {
                    Success = false,
                    Status = ResponseStatus.Failure,
                    Message = ex.Message
                });
            }
        }

        public Task<IOperationResult> Remove(long key)
        {
            string docKey = this.BuildKeyName(key);

            try
            {
                using (DbConnection conn = DatabaseStorage.OpenConnection(this.m_databasePath))
                using (DbCommand cmd = conn.CreateCommand())
                {
                    cmd.CommandText = "DELETE FROM documents WHERE bucket = @bucket AND doc_key = @key;";
                    cmd.Bind("@bucket", this.m_bucketName);
                    cmd.Bind("@key", docKey);

                    int affected = cmd.ExecuteNonQuery();
                    return Task.FromResult<IOperationResult>(new OperationResult
                    {
                        Success = affected > 0,
                        Status = affected > 0 ? ResponseStatus.Success : ResponseStatus.KeyNotFound
                    });
                }
            }
            catch (Exception ex)
            {
                return Task.FromResult<IOperationResult>(new OperationResult
                {
                    Success = false,
                    Status = ResponseStatus.Failure,
                    Message = ex.Message
                });
            }
        }

        public Task<IOperationResult<ulong>> IncrementSeed()
        {
            int counterSize = EnvironmentSettings.HigherIdCounterSize > 0 ? EnvironmentSettings.HigherIdCounterSize : 1;
            int seedCounter = (Interlocked.Increment(ref this.m_seedCounter) - 1) % counterSize;
            ulong initialValue = ((ulong) seedCounter << 32) | 1u;

            try
            {
                ulong value;

                using (DbConnection conn = DatabaseStorage.OpenConnection(this.m_databasePath))
                using (DbCommand cmd = conn.CreateCommand())
                {
                    cmd.CommandText = @"
                        INSERT INTO counters (bucket, name, value)
                        VALUES (@bucket, @name, @initial)
                        ON CONFLICT(bucket, name) DO UPDATE SET value = counters.value + 1
                        RETURNING value;";
                    cmd.Bind("@bucket", this.m_bucketName);
                    cmd.Bind("@name", "counter_" + seedCounter);
                    cmd.Bind("@initial", (long) initialValue);

                    value = (ulong) Convert.ToInt64(cmd.ExecuteScalar());
                }

                return Task.FromResult<IOperationResult<ulong>>(new OperationResult<ulong>
                {
                    Success = true,
                    Status = ResponseStatus.Success,
                    Value = value
                });
            }
            catch (Exception ex)
            {
                return Task.FromResult<IOperationResult<ulong>>(new OperationResult<ulong>
                {
                    Success = false,
                    Status = ResponseStatus.Failure,
                    Message = ex.Message
                });
            }
        }

        private static void ExtractIds(string json, out int? idHi, out int? idLo)
        {
            idHi = null;
            idLo = null;

            if (string.IsNullOrEmpty(json))
                return;

            try
            {
                JObject obj = JObject.Parse(json);

                if (obj.TryGetValue(ServerDocument.JSON_ATTRIBUTE_ID_HIGH, out JToken hiTok) && hiTok.Type == JTokenType.Integer)
                    idHi = (int) hiTok;
                if (obj.TryGetValue(ServerDocument.JSON_ATTRIBUTE_ID_LOW, out JToken loTok) && loTok.Type == JTokenType.Integer)
                    idLo = (int) loTok;
            }
            catch
            {
            }
        }

        private JObject ProjectLeaderboardRow(string designDoc, string viewName, JObject doc)
        {
            JObject row = new JObject();
            row["id_hi"] = doc["id_hi"] ?? 0;
            row["id_lo"] = doc["id_lo"] ?? 0;

            if (designDoc == "alliances")
            {
                row["name"] = doc["alliance_name"] ?? doc["name"] ?? string.Empty;
                row["score"] = (viewName == "leaderboard_1" ? doc["duel_score"] : doc["score"]) ?? 0;
                row["badge_id"] = doc["badge_id"] ?? 0;
                row["xp_level"] = doc["xp_level"] ?? 1;
                row["member_count"] = doc["member_count"] ?? 0;
                if (doc["origin"] != null)
                    row["origin"] = doc["origin"];
            }
            else
            {
                JObject avatar = doc["avatar"] as JObject ??
                                 JObject.Parse(LogicJSONParser.CreateJSONString(LegacyAvatarDocument.ToNativeJson(LogicJSONParser.ParseObject(doc.ToString(Formatting.None)))));

                row["name"] = avatar["m_pName"] ?? string.Empty;
                row["score"] = avatar[viewName == "leaderboard_1" ? "m_duelScore" : "m_score"];
                row["xp_level"] = avatar["m_expLevel"];
                row["attackWin"] = avatar["m_attackWinCount"];
                row["attackLose"] = avatar["m_attackLoseCount"];
                row["defenseWin"] = avatar["m_defenseWinCount"];
                row["defenseLose"] = avatar["m_defenseLoseCount"];
                row["duelWin"] = avatar["m_duelWinCount"];
                row["duelDraw"] = avatar["m_duelDrawCount"];
                row["duelLose"] = avatar["m_duelLoseCount"];
                row["leagueType"] = avatar["m_leagueType"];
                row["leagueTier"] = avatar["m_leagueTier"] ?? avatar["m_leagueType"];
                row["townHall"] = avatar["m_townHallLevel"] ?? 0;
                row["leagueSeason"] = avatar["m_leagueSeasonId"] ?? 0;
                row["matchmaking"] = avatar["m_matchmakingType"];
                long? leagueId = avatar.Value<long?>("m_leagueGroupId") ?? avatar.Value<long?>("m_leagueInstanceId");
                if (leagueId.HasValue)
                    row["leagueId"] = leagueId.Value;

                if (avatar["m_allianceId"] != null)
                {
                    LogicLong allianceId = (long) avatar["m_allianceId"];

                    row["allianceId_High"] = allianceId.GetHigherInt();
                    row["allianceId_Low"] = allianceId.GetLowerInt();
                    row["allianceName"] = avatar["m_allianceName"] ?? string.Empty;
                    row["badgeId"] = avatar["m_allianceBadgeInfo"];
                }
            }

            return row;
        }

        private static string GetJsonFieldExpression(string field)
        {
            var d = DatabaseStorage.Dialect;
            if (field == "family_friendly")
                return d.JsonBoolean(field);

            string Read(string path) => field is "name" or "alliance_name" ? d.JsonText(path) : d.JsonNumber(path);
            return s_avatarJsonFields.TryGetValue(field, out string avatarField)
                ? $"COALESCE({Read("avatar." + avatarField)}, {Read(field)})"
                : Read(field);
        }

        private string TranslateQuery(string query)
        {
            string sql = query
                .Replace("`%BUCKET%`", "documents")
                .Replace("%BUCKET%", "documents")
                .Replace("%KEY_PREFIX%", this.m_keyPrefix.Replace("'", "''"))
                .Replace("meta().id", "doc_key")
                .Replace("==", "=");

            sql = Regex.Replace(sql, @"LIKE\s+""([^""]*)""", "LIKE '$1'", RegexOptions.IgnoreCase);
            sql = Regex.Replace(sql, @"SELECT\s+COUNT\(\*\)\s+FROM", "SELECT COUNT(*) AS \"$1\" FROM", RegexOptions.IgnoreCase);
            sql = Regex.Replace(sql, @"SELECT\s+MAX\((\w+)\)\s+FROM",
                m => $"SELECT MAX({GetJsonFieldExpression(m.Groups[1].Value)}) AS \"$1\" FROM", RegexOptions.IgnoreCase);

            Match selectMatch = Regex.Match(sql, @"^(\s*SELECT\s+)(.+?)(\s+FROM\s+documents\s+WHERE\s+)(.+)$", RegexOptions.IgnoreCase | RegexOptions.Singleline);

            if (selectMatch.Success)
            {
                string selectPrefix = selectMatch.Groups[1].Value;
                string selectList = selectMatch.Groups[2].Value;
                string fromWhere = selectMatch.Groups[3].Value;
                string rest = selectMatch.Groups[4].Value;

                if (!selectList.Contains(" AS ", StringComparison.OrdinalIgnoreCase))
                {
                    string[] cols = selectList.Split(',');
                    for (int i = 0; i < cols.Length; i++)
                    {
                        string c = cols[i].Trim();
                        if (Regex.IsMatch(c, @"^[A-Za-z_][A-Za-z0-9_]*$"))
                            cols[i] = $"{DocumentDatabase.GetJsonFieldExpression(c)} AS \"{c}\"";
                    }
                    selectList = string.Join(", ", cols);
                }

                // Expand once to preserve generated paths and parameters.
                rest = Regex.Replace(rest, @"(?<!@)\b(" + string.Join("|", s_knownJsonFields) + @")\b",
                    m => GetJsonFieldExpression(m.Value));
                rest = Regex.Replace(rest, @"ARRAY_CONTAINS\((\w+), (\d+)\)", m =>
                    $"EXISTS (SELECT 1 FROM {DatabaseStorage.Dialect.JsonArray("documents.json", m.Groups[1].Value)} item " +
                    $"WHERE CAST(item.value AS TEXT) = '{m.Groups[2].Value}')");

                sql = $"{selectPrefix}{selectList}{fromWhere}bucket = @documentBucket AND ({rest})";
                Match tailMatch = Regex.Match(rest, @"\s+(ORDER\s+BY\b.+|LIMIT\b.+)$", RegexOptions.IgnoreCase | RegexOptions.Singleline);
                if (tailMatch.Success)
                {
                    string wherePart = rest.Substring(0, tailMatch.Index);
                    string tailPart = tailMatch.Value;
                    sql = $"{selectPrefix}{selectList}{fromWhere}bucket = @documentBucket AND ({wherePart}){tailPart}";
                }
            }

            return sql;
        }
    }
}
