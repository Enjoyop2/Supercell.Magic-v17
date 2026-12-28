namespace Supercell.Magic.Servers.Scoring.Logic
{
    using System;
    using System.Collections.Generic;
    using Newtonsoft.Json;
    using Newtonsoft.Json.Linq;
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.Message.Scoring;
    using Supercell.Magic.Servers.Core.Database;
    using Supercell.Magic.Servers.Core.Database.Document;
    using Supercell.Magic.Titan.Math;
    using Supercell.Magic.Titan.Util;

    /// <summary>Build a new season snapshot off the reader path. No entry in a published snapshot is edited.</summary>
    public sealed class ScoringSeason : SeasonDocument
    {
        private ScoringSeason(LogicLong id) : base(id)
        {
        }

        internal static SeasonDocument Capture(LogicLong id, DateTime now, SeasonDocument previous)
        {
            bool checkpoint = previous == null || previous.NextCheckTime <= now;
            var next = new ScoringSeason(id)
            {
                NextCheckTime = checkpoint ? now.Date.AddDays(1) : previous.NextCheckTime,
                AvatarRankingList = ReadRankings(new ViewQuery().From("players", "leaderboard_0"), CreateAvatar, previous?.AvatarRankingList, checkpoint),
                AvatarDuelRankingList = ReadRankings(new ViewQuery().From("players", "leaderboard_1"), CreateDuelAvatar, previous?.AvatarDuelRankingList, checkpoint)
            };

            for (int village = 0; village < next.AllianceRankingList.Length; village++)
            {
                var query = new ViewQuery().From("alliances", "leaderboard_" + village);
                next.AllianceRankingList[village] = ReadRankings(query, CreateAlliance, previous?.AllianceRankingList[village], checkpoint);
            }

            IOperationResult<string> result = ServerScoring.SeasonDatabase.InsertOrUpdate(id, ServerDocument.Save(next)).GetAwaiter().GetResult();
            if (!result.Success)
                throw new InvalidOperationException("Cannot save season " + id + ": " + result.Message, result.Exception);

            return next;
        }

        internal static IEnumerable<JObject> ReadRows(ViewQuery query)
        {
            var database = query.DesignDoc == "players" ? ServerScoring.GameDatabase : ServerScoring.AllianceDatabase;
            var result = database.ExecuteCommand<JObject>(query.Desc().Limit(RANKING_LIST_SIZE)).GetAwaiter().GetResult();
            if (!result.Success)
                throw new InvalidOperationException("Scoring view " + query.DesignDoc + ": " + result.Error);

            return result.Values;
        }

        // Country and league boards include players outside the published global snapshot.
        // Persist just their positions, in the order the client saw them.
        internal static LogicArrayList<T> ReadLocal<T>(ViewQuery query, Func<JObject, T> create) where T : RankingEntry, new()
        {
            var now = DateTime.UtcNow;
            string board = query.LegendsOnly ? "legends" :
                           query.LeagueInstanceId.HasValue ? "league/" + query.LeagueInstanceId :
                           query.Country ?? query.RegionId.ToString();
            string key = $"{query.DesignDoc}/{query.ViewName}/{board}";
            using var connection = DatabaseStorage.OpenConnection();
            using var transaction = connection.BeginWrite("local-orders:" + key);
            using var command = connection.CreateCommand();
            command.Transaction = transaction;
            command.CommandText = "SELECT value FROM kv_store WHERE db_name='local-orders' AND kv_key=@key";
            command.Bind("@key", key);
            string saved = command.ExecuteScalar() as string;
            var snapshot = saved == null ? null : JObject.Parse(saved);
            var previous = new LogicArrayList<T>();
            int month = now.Year * 100 + now.Month;
            if ((int?)snapshot?["month"] == month)
            {
                foreach (JArray position in snapshot["positions"])
                {
                    var prior = new T();
                    prior.SetId((long)position[0]);
                    prior.SetOrder(previous.Size() + 1);
                    prior.SetPreviousOrder((int)position[1]);
                    previous.Add(prior);
                }
            }

            var entries = ReadRankings(query, create, previous, (int?)snapshot?["day"] != now.Day);
            var positions = new JArray();
            for (int i = 0; i < entries.Size(); i++)
                positions.Add(new JArray((long)entries[i].GetId(), entries[i].GetPreviousOrder()));
            string current = new JObject { ["month"] = month, ["day"] = now.Day, ["positions"] = positions }.ToString(Formatting.None);
            if (saved != current)
            {
                command.CommandText = "INSERT INTO kv_store VALUES ('local-orders', @key, @value) ON CONFLICT(db_name,kv_key) DO UPDATE SET value=excluded.value";
                command.Bind("@value", current);
                command.ExecuteNonQuery();
            }
            transaction.Commit();
            return entries;
        }

        internal static LogicArrayList<T> ReadRankings<T>(ViewQuery query, Func<JObject, T> create, LogicArrayList<T> previous = null, bool checkpoint = false) where T : RankingEntry
        {
            var previousById = new Dictionary<long, T>();
            for (int i = 0; i < (previous?.Size() ?? 0); i++)
                previousById.Add(previous[i].GetId(), previous[i]);

            var entries = new LogicArrayList<T>();
            foreach (JObject value in ReadRows(query))
            {
                T entry = create(value);
                entry.SetOrder(entries.Size() + 1);
                if (previousById.TryGetValue(entry.GetId(), out T prior))
                {
                    // A move compares against the actual previous position. Idle refreshes, including
                    // a restart, retain that change until the next UTC checkpoint.
                    bool moved = prior.GetOrder() != entry.GetOrder();
                    entry.SetPreviousOrder(moved || checkpoint ? prior.GetOrder() : prior.GetPreviousOrder());
                }
                entries.Add(entry);
            }
            return entries;
        }

        internal static AllianceRankingEntry CreateAlliance(JObject value)
        {
            var entry = new AllianceRankingEntry();
            entry.SetId(new LogicLong((int)value["id_hi"], (int)value["id_lo"]));
            entry.SetName((string)value["name"]);
            entry.SetScore((int)value["score"]);
            entry.SetAllianceBadgeData((int)value["badge_id"]);
            entry.SetExpLevel((int)value["xp_level"]);
            entry.SetNumberOfMembers((int)value["member_count"]);
            if (value.TryGetValue("origin", out JToken origin))
                entry.SetRegion(LogicDataTables.GetDataById((int)origin));
            return entry;
        }

        internal static AvatarRankingEntry CreateAvatar(JObject value)
        {
            var entry = new AvatarRankingEntry();
            entry.SetId(new LogicLong((int)value["id_hi"], (int)value["id_lo"]));
            entry.SetName((string)value["name"]);
            entry.SetScore((int)value["score"]);
            entry.SetExpLevel((int)value["xp_level"]);
            entry.SetAttackWinCount((int)value["attackWin"]);
            entry.SetAttackLoseCount((int)value["attackLose"]);
            entry.SetDefenseWinCount((int)value["defenseWin"]);
            entry.SetDefenseLoseCount((int)value["defenseLose"]);
            entry.SetLeagueType((int)value["leagueType"]);
            entry.SetCountry((string)value["country"]);
            entry.SetHomeId(entry.GetId());

            if (value.TryGetValue("allianceId_High", out JToken allianceIdHigh))
            {
                entry.SetAllianceId(new LogicLong((int)allianceIdHigh, (int)value["allianceId_Low"]));
                entry.SetAllianceName((string)value["allianceName"]);
                entry.SetAllianceBadgeData((int)value["badgeId"]);
            }
            return entry;
        }

        internal static AvatarDuelRankingEntry CreateDuelAvatar(JObject value)
        {
            var entry = new AvatarDuelRankingEntry();
            entry.SetId(new LogicLong((int)value["id_hi"], (int)value["id_lo"]));
            entry.SetName((string)value["name"]);
            entry.SetScore((int)value["score"]);
            entry.SetExpLevel((int)value["xp_level"]);
            entry.SetDuelWinCount((int)value["duelWin"]);
            entry.SetDuelDrawCount((int)value["duelDraw"]);
            entry.SetDuelLoseCount((int)value["duelLose"]);
            entry.SetCountry((string)value["country"]);
            entry.SetHomeId(entry.GetId());

            if (value.TryGetValue("allianceId_High", out JToken allianceIdHigh))
            {
                entry.SetAllianceId(new LogicLong((int)allianceIdHigh, (int)value["allianceId_Low"]));
                entry.SetAllianceName((string)value["allianceName"]);
                entry.SetAllianceBadgeData((int)value["badgeId"]);
            }
            return entry;
        }
    }
}
