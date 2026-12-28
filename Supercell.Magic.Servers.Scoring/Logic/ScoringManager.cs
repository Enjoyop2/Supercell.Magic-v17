namespace Supercell.Magic.Servers.Scoring.Logic
{
    using System;
    using System.Linq;
    using System.Threading;
    using Newtonsoft.Json.Linq;
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.Message.League;
    using Supercell.Magic.Logic.Message.Scoring;
    using Supercell.Magic.Servers.Core;
    using Supercell.Magic.Servers.Core.Database;
    using Supercell.Magic.Servers.Core.Database.Document;
    using Supercell.Magic.Servers.Core.Network;
    using Supercell.Magic.Servers.Core.Network.Message;
    using Supercell.Magic.Servers.Core.Network.Message.Core;
    using Supercell.Magic.Titan.DataStream;
    using Supercell.Magic.Titan.Math;
    using Supercell.Magic.Titan.Util;

    public static class ScoringManager
    {
        private const int CLIENT_RANKING_LIST_SIZE = 200;
        private const int SCORING = 28;
        private static readonly object s_publication = new object();
        private static volatile SeasonDocument m_currentSeason;
        private static volatile SeasonDocument m_lastSeason;

        // Only the primary update thread touches this. A failed settlement or new-season
        // write must retry the same final standings, even if some scores have been reset.
        private static SeasonDocument m_closingSeason;

        public static void Init()
        {
            if (ServerCore.Id == 0)
                TryRefresh(DateTime.UtcNow);
        }

        /// <summary>The primary builds the global rankings and sends each complete snapshot to its peers.</summary>
        public static void StartUpdates()
        {
            if (ServerCore.Id == 0)
                new Thread(Update).Start();
        }

        private static void Update()
        {
            while (true)
            {
                try
                {
                    if (m_currentSeason != null)
                    {
                        for (int i = 1, count = ServerManager.GetServerCount(SCORING); i < count; i++)
                        {
                            ServerMessageManager.SendMessage(new ScoringSyncMessage
                            {
                                CurrentSeasonDocument = m_currentSeason,
                                LastSeasonDocument = m_lastSeason
                            }, SCORING, i);
                        }
                    }
                }
                catch (Exception exception)
                {
                    Logging.Warning("Scoring sync failed: " + exception);
                }

                Thread.Sleep(2000);
                TryRefresh(DateTime.UtcNow);
            }
        }

        private static void TryRefresh(DateTime now)
        {
            try
            {
                DateTime end = now.AddMonths(1);
                var id = new LogicLong(end.Year, end.Month);
                SeasonDocument current = m_currentSeason;
                SeasonDocument last = m_lastSeason;
                if (current == null || current.EndTime <= now)
                {
                    if (current == null)
                    {
                        last = LoadLastSeason(now);
                        current = LoadSeason(id);
                    }
                    else
                    {
                        last = m_closingSeason ??= ScoringSeason.Capture(current.Id, now, current);
                        current = null;
                    }

                    if (last != null)
                        SeasonSettlement.Close(last, GetDiamondPrizes());
                }

                SeasonDocument next = ScoringSeason.Capture(id, now, current);
                Publish(next, last);
                m_closingSeason = null;
            }
            catch (Exception exception)
            {
                Logging.Warning("Scoring refresh failed, retaining the previous rankings: " + exception);
            }
        }

        private static SeasonDocument LoadSeason(LogicLong id)
        {
            var result = ServerScoring.SeasonDatabase.Get(id).GetAwaiter().GetResult();
            if (result.Status == ResponseStatus.KeyNotFound)
                return null;
            if (!result.Success)
                throw new InvalidOperationException("Cannot read season " + id + ": " + result.Message, result.Exception);

            return ServerDocument.Load<SeasonDocument>(result.Value);
        }

        private static SeasonDocument LoadLastSeason(DateTime now)
        {
            // A server may have been offline for more than one month.
            const string query = @"SELECT json AS snapshot FROM `%BUCKET%` WHERE meta().id LIKE '%KEY_PREFIX%%'
                                  AND (id_hi < @year OR (id_hi = @year AND id_lo <= @month))
                                  ORDER BY id_hi DESC, id_lo DESC LIMIT 1";
            var result = ServerScoring.SeasonDatabase.ExecuteCommand<JObject>(query, ("@year", now.Year), ("@month", now.Month)).GetAwaiter().GetResult();
            if (!result.Success)
                throw new InvalidOperationException("Cannot read final rankings: " + result.Message);

            return result.Rows.Count == 0 ? null : ServerDocument.Load<SeasonDocument>((string)result.Rows[0]["snapshot"]);
        }

        private static void Publish(SeasonDocument current, SeasonDocument last)
        {
            lock (s_publication)
            {
                m_currentSeason = current;
                m_lastSeason = last;
            }
        }

        /// <summary>Keep season numbers, countdown and both lists from the same publication in one reply.</summary>
        public static void ReadSnapshot(Action read)
        {
            lock (s_publication)
                read();
        }

        public static void OnScoringSyncMessageReceived(ScoringSyncMessage message)
        {
            if (ServerCore.Id != 0 && message.CurrentSeasonDocument != null)
                Publish(message.CurrentSeasonDocument, message.LastSeasonDocument);
        }

        public static LogicArrayList<int> GetDiamondPrizes()
        {
            var prizes = new LogicArrayList<int>(3);
            prizes.Add(50000);
            prizes.Add(30000);
            prizes.Add(15000);
            return prizes;
        }

        public static int GetNextEndTimeSeconds()
        {
            var season = m_currentSeason;
            return season == null ? 0 : LogicMath.Max((int)Math.Ceiling((season.EndTime - DateTime.UtcNow).TotalSeconds), 0);
        }

        public static int GetSeasonYear() => m_currentSeason?.Year ?? 0;
        public static int GetSeasonMonth() => m_currentSeason?.Month ?? 0;
        public static int GetLastSeasonYear() => m_lastSeason?.Year ?? 0;
        public static int GetLastSeasonMonth() => m_lastSeason?.Month ?? 0;

        public static LogicArrayList<AllianceRankingEntry> GetCapitalRankings(LogicLong account, LogicLong clan, bool local)
        {
            var rows = new LogicArrayList<AllianceRankingEntry>();
            var region = local ? LogicDataTables.GetRegionByName(GetPlayerCountry(account), null) : null;
            if (local && region == null) return rows;
            using var db = DatabaseStorage.OpenConnection();
            using var command = db.CreateCommand();
            var d = DatabaseStorage.Dialect;
            command.CommandText = $@"SELECT d.json, {d.JsonNumber("Score", "c.body")} AS points
                FROM capitals c JOIN documents d ON d.bucket='magic-alliances' AND d.doc_key LIKE 'data-%'
                AND d.id_hi=(c.clan >> 32) AND d.id_lo=(c.clan & 4294967295)
                ORDER BY points DESC,c.clan";
            using var reader = command.ExecuteReader();
            while (reader.Read())
            {
                var alliance = ServerDocument.Load<AllianceDocument>(reader.GetString(0));
                var header = alliance.Header;
                if (local && header.GetRegion() != region || alliance.Members.Count == 0) continue;
                var entry = new AllianceRankingEntry();
                entry.SetId(alliance.Id);
                entry.SetName(header.GetAllianceName());
                entry.SetOrder(rows.Size() + 1);
                entry.SetScore(reader.GetInt32(1));
                entry.SetNumberOfMembers(alliance.Members.Count);
                entry.SetAllianceBadgeData(header.GetAllianceBadgeInfo());
                entry.SetExpLevel(header.GetExpLevel());
                entry.SetRegion(header.GetRegion());
                rows.Add(entry);
            }
            return GetRankingList(rows, clan);
        }

        public static LogicArrayList<AllianceRankingEntry> GetAllianceRankingList(int villageType, LogicLong allianceId)
        {
            return GetRankingList((uint)villageType < 2 ? m_currentSeason?.AllianceRankingList[villageType] : null, allianceId);
        }

        public static LogicArrayList<AllianceRankingEntry> GetLastSeasonAllianceRankingList(int villageType, LogicLong allianceId)
        {
            return GetRankingList((uint)villageType < 2 ? m_lastSeason?.AllianceRankingList[villageType] : null, allianceId);
        }

        private static JObject GetViewer(LogicLong accountId)
        {
            if (accountId == null)
                return null;
            var query = new ViewQuery { PlayerId = (long)accountId }.From("players", "leaderboard_0");
            return ScoringSeason.ReadRows(query).FirstOrDefault();
        }

        private static string GetPlayerCountry(LogicLong accountId)
        {
            return ((string)GetViewer(accountId)?["country"])?.Trim().ToUpperInvariant();
        }

        public static LogicArrayList<AvatarRankingEntry> GetLocalAvatarRankingList(LogicLong accountId)
        {
            string country = GetPlayerCountry(accountId);
            if (string.IsNullOrEmpty(country))
                return new LogicArrayList<AvatarRankingEntry>();

            var query = new ViewQuery { Country = country }.From("players", "leaderboard_0");
            return GetRankingList(ScoringSeason.ReadLocal(query, ScoringSeason.CreateAvatar), accountId);
        }

        public static LogicArrayList<AvatarDuelRankingEntry> GetLocalAvatarDuelRankingList(LogicLong accountId)
        {
            string country = GetPlayerCountry(accountId);
            if (string.IsNullOrEmpty(country))
                return new LogicArrayList<AvatarDuelRankingEntry>();

            var query = new ViewQuery { Country = country }.From("players", "leaderboard_1");
            return GetRankingList(ScoringSeason.ReadLocal(query, ScoringSeason.CreateDuelAvatar), accountId);
        }

        public static LogicArrayList<AllianceRankingEntry> GetLocalAllianceRankingList(int villageType, LogicLong accountId, LogicLong allianceId)
        {
            if ((uint)villageType >= 2)
                return new LogicArrayList<AllianceRankingEntry>();

            LogicRegionData region = LogicDataTables.GetRegionByName(GetPlayerCountry(accountId), null);
            if (region == null)
                return new LogicArrayList<AllianceRankingEntry>();

            var query = new ViewQuery { RegionId = region.GetGlobalID() }.From("alliances", "leaderboard_" + villageType);
            return GetRankingList(ScoringSeason.ReadLocal(query, ScoringSeason.CreateAlliance), allianceId);
        }

        public static LogicArrayList<LeagueMemberEntry> GetLeagueMemberList(LogicLong accountId, LogicLong leagueInstanceId)
        {
            var members = new LogicArrayList<LeagueMemberEntry>();
            if (leagueInstanceId == null)
            {
                JObject viewer = GetViewer(accountId);
                if (viewer?["leagueId"] != null)
                    leagueInstanceId = (long)viewer["leagueId"];
                else if ((int?)viewer?["matchmaking"] != 1)
                    return members;
            }

            var query = new ViewQuery
            {
                LeagueInstanceId = leagueInstanceId == null ? null : (long)leagueInstanceId,
                LegendsOnly = leagueInstanceId == null
            }.From("players", "leaderboard_0");

            var players = GetRankingList(ScoringSeason.ReadLocal(query, ScoringSeason.CreateAvatar), accountId);
            for (int i = 0; i < players.Size(); i++)
                members.Add(CreateLeagueMember(players[i]));
            return members;
        }

        private static LeagueMemberEntry CreateLeagueMember(AvatarRankingEntry player)
        {
            // Game.i64 0x100DB1FF4. Three mandatory fields have no native setters. Keep
            // their zero defaults in the wire payload and use the native entry decoder.
            var stream = new ByteStream(128);
            stream.WriteLong(player.GetId());
            stream.WriteString(player.GetName());
            stream.WriteInt(player.GetOrder());
            stream.WriteInt(player.GetScore());
            stream.WriteInt(player.GetPreviousOrder());
            stream.WriteInt(0);
            stream.WriteInt(player.GetAttackWinCount());
            stream.WriteInt(player.GetAttackLoseCount());
            stream.WriteInt(player.GetDefenseWinCount());
            stream.WriteInt(player.GetDefenseLoseCount());
            stream.WriteLong(player.GetHomeId());
            stream.WriteLongLong(0);
            stream.WriteBoolean(player.GetAllianceId() != null);
            if (player.GetAllianceId() != null)
            {
                stream.WriteLong(player.GetAllianceId());
                stream.WriteString(player.GetAllianceName());
                stream.WriteInt(player.GetAllianceBadgeData());
            }
            stream.WriteLongLong(0);
            stream.ResetOffset();

            var entry = new LeagueMemberEntry();
            entry.Decode(stream);
            return entry;
        }

        public static LogicArrayList<AvatarRankingEntry> GetAvatarRankingList(LogicLong avatarId)
        {
            return ScoringManager.GetRankingList<AvatarRankingEntry>(ScoringManager.m_currentSeason?.AvatarRankingList, avatarId);
        }

        public static LogicArrayList<AvatarTournamentResultEntry> GetLastSeasonAvatarRankingList(LogicLong avatarId)
        {
            LogicArrayList<AvatarRankingEntry> rankingList = ScoringManager.GetRankingList<AvatarRankingEntry>(ScoringManager.m_lastSeason?.AvatarRankingList, avatarId);
            LogicArrayList<AvatarTournamentResultEntry> resultList = new LogicArrayList<AvatarTournamentResultEntry>(rankingList.Size());

            for (int i = 0; i < rankingList.Size(); i++)
            {
                AvatarRankingEntry rankingEntry = rankingList[i];
                AvatarTournamentResultEntry resultEntry = new AvatarTournamentResultEntry();

                resultEntry.SetId(rankingEntry.GetId());
                resultEntry.SetName(rankingEntry.GetName());
                resultEntry.SetRank(rankingEntry.GetOrder());
                resultEntry.SetScore(rankingEntry.GetScore());
                resultEntry.SetExpLevel(rankingEntry.GetExpLevel());
                resultEntry.SetAttackWinCount(rankingEntry.GetAttackWinCount());
                resultEntry.SetAttackLoseCount(rankingEntry.GetAttackLoseCount());
                resultEntry.SetDefenseWinCount(rankingEntry.GetDefenseWinCount());
                resultEntry.SetDefenseLoseCount(rankingEntry.GetDefenseLoseCount());
                resultEntry.SetLeagueType(rankingEntry.GetLeagueType());
                resultEntry.SetCountry(rankingEntry.GetCountry());
                resultEntry.SetHomeId(rankingEntry.GetHomeId());
                resultEntry.SetAllianceId(rankingEntry.GetAllianceId());
                resultEntry.SetAllianceName(rankingEntry.GetAllianceName());
                resultEntry.SetAllianceBadgeData(rankingEntry.GetAllianceBadgeData());
                resultList.Add(resultEntry);
            }

            return resultList;
        }

        public static LogicArrayList<AvatarDuelRankingEntry> GetAvatarDuelRankingList(LogicLong avatarId)
        {
            return ScoringManager.GetRankingList<AvatarDuelRankingEntry>(ScoringManager.m_currentSeason?.AvatarDuelRankingList, avatarId);
        }

        public static LogicArrayList<AvatarDuelTournamentResultEntry> GetLastSeasonAvatarDuelRankingList(LogicLong avatarId)
        {
            LogicArrayList<AvatarDuelRankingEntry> rankingList = ScoringManager.GetRankingList<AvatarDuelRankingEntry>(ScoringManager.m_lastSeason?.AvatarDuelRankingList, avatarId);
            LogicArrayList<AvatarDuelTournamentResultEntry> resultList = new LogicArrayList<AvatarDuelTournamentResultEntry>(rankingList.Size());

            for (int i = 0; i < rankingList.Size(); i++)
            {
                AvatarDuelRankingEntry rankingEntry = rankingList[i];
                AvatarDuelTournamentResultEntry resultEntry = new AvatarDuelTournamentResultEntry();

                resultEntry.SetId(rankingEntry.GetId());
                resultEntry.SetName(rankingEntry.GetName());
                resultEntry.SetRank(rankingEntry.GetOrder());
                resultEntry.SetScore(rankingEntry.GetScore());
                resultEntry.SetExpLevel(rankingEntry.GetExpLevel());
                resultEntry.SetDuelWinCount(rankingEntry.GetDuelWinCount());
                resultEntry.SetDuelDrawCount(rankingEntry.GetDuelDrawCount());
                resultEntry.SetDuelLoseCount(rankingEntry.GetDuelLoseCount());
                resultEntry.SetCountry(rankingEntry.GetCountry());
                resultEntry.SetHomeId(rankingEntry.GetHomeId());
                resultEntry.SetAllianceId(rankingEntry.GetAllianceId());
                resultEntry.SetAllianceName(rankingEntry.GetAllianceName());
                resultEntry.SetAllianceBadgeData(rankingEntry.GetAllianceBadgeData());
                resultList.Add(resultEntry);
            }

            return resultList;
        }

        private static LogicArrayList<T> GetRankingList<T>(LogicArrayList<T> fullContent, LogicLong clientId) where T : RankingEntry
        {
            LogicArrayList<T> rankingList = new LogicArrayList<T>(ScoringManager.CLIENT_RANKING_LIST_SIZE);

            if (fullContent != null)
            {
                for (int i = 0, c = LogicMath.Min(fullContent.Size(), ScoringManager.CLIENT_RANKING_LIST_SIZE); i < c; i++)
                {
                    rankingList.Add((T)fullContent[i].Clone());
                }

                for (int i = ScoringManager.CLIENT_RANKING_LIST_SIZE; i < fullContent.Size(); i++)
                {
                    if (fullContent[i].GetId().Equals(clientId))
                    {
                        if (i > CLIENT_RANKING_LIST_SIZE)
                            rankingList.Add((T)fullContent[i - 1].Clone());
                        rankingList.Add((T)fullContent[i].Clone());
                        if (i + 1 < fullContent.Size())
                            rankingList.Add((T)fullContent[i + 1].Clone());

                        break;
                    }
                }
            }

            return rankingList;
        }
    }
}