namespace Supercell.Magic.Servers.Search.Logic
{
    using System;
    using System.Text;
    using System.Threading.Tasks;
    using Newtonsoft.Json.Linq;
    using Supercell.Magic.Logic.Avatar;
    using Supercell.Magic.Logic.Message.Alliance;
    using Supercell.Magic.Logic.Util;
    using Supercell.Magic.Servers.Core.Database;
    using Supercell.Magic.Servers.Core.Database.Document;
    using Supercell.Magic.Titan.Json;
    using Supercell.Magic.Titan.Math;
    using Supercell.Magic.Titan.Util;

    public static class SearchManager
    {
        public static SuggestedAllianceMembersListMessage SuggestMembers(LogicLong viewer, AskForSuggestedAllianceMembersMessage request)
        {
            using var connection = DatabaseStorage.OpenConnection();
            return SuggestMembers(viewer, request, connection);
        }

        public static SuggestedAllianceMembersListMessage SuggestMembers(LogicLong viewer, AskForSuggestedAllianceMembersMessage request,
                                                                         System.Data.Common.DbConnection connection)
        {
            var response = new SuggestedAllianceMembersListMessage();
            var members = new LogicArrayList<SuggestedAllianceMemberEntry>();
            response.SetMembers(members);
            using var snapshot = connection.BeginSnapshot();
            using var query = connection.CreateCommand();
            query.Transaction = snapshot;
            var d = DatabaseStorage.Dialect;
            query.CommandText = $"SELECT {d.Now}";
            long cutoff = Convert.ToInt64(query.ExecuteScalar());
            query.CommandText = $@"SELECT json FROM documents WHERE bucket='magic-players' AND doc_key LIKE 'game-%'
                                   AND {d.JsonBoolean("avatar.m_availableForRecruitment")}
                                   AND {d.JsonNumber("avatar.m_allianceId")} IS NULL
                                   AND ({d.JsonNumber("avatar.m_availableInRecruitRecommenderEndTime")} = 0
                                       OR {d.JsonNumber("avatar.m_availableInRecruitRecommenderEndTime")} > @cutoff)
                                   ORDER BY {d.JsonNumber("avatar.m_score")} DESC, id_hi, id_lo LIMIT @size OFFSET @offset";
            const int page = 200;
            for (int offset = 0; members.Size() < 50; offset += page)
            {
                query.Parameters.Clear();
                query.Bind("@cutoff", cutoff);
                query.Bind("@size", page);
                query.Bind("@offset", offset);
                int rows = 0;
                using var reader = query.ExecuteReader();
                while (members.Size() < 50 && reader.Read())
                {
                    rows++;
                    var avatar = ServerDocument.Load<GameDocument>(reader.GetString(0)).LogicClientAvatar;
                    if (LogicLong.Equals(viewer, avatar.GetId()) || !avatar.GetAvailableForRecruitment())
                        continue;
                    var tags = request.GetTags();
                    if (tags?.Size() > 0 && !MatchesTags(avatar, request))
                        continue;

                    var member = new SuggestedAllianceMemberEntry();
                    member.SetAvatarId(avatar.GetId());
                    member.SetHomeId(avatar.GetCurrentHomeId() ?? avatar.GetId());
                    member.SetExpLevel(avatar.GetExpLevel());
                    member.SetScore(avatar.GetScore());
                    member.SetLeagueTier(avatar.GetLeagueTier());
                    member.SetTownHallLevel(avatar.GetTownHallLevel());
                    member.SetName(avatar.GetName());
                    member.SetTags(avatar.GetPlayerTags());
                    members.Add(member);
                }
                if (rows < page)
                    break;
            }
            return response;
        }

        private static bool MatchesTags(LogicClientAvatar avatar, AskForSuggestedAllianceMembersMessage request)
        {
            var tags = avatar.GetPlayerTags();
            for (int i = 0; i < tags.Size(); i++)
                for (int j = 0; j < request.GetTags().Size(); j++)
                    if (tags[i] == request.GetTags()[j])
                        return true;
            return false;
        }

        private const string QUERY_ALLIANCES_LIST_SELECT = ServerDocument.JSON_ATTRIBUTE_ID_HIGH + "," + ServerDocument.JSON_ATTRIBUTE_ID_LOW;

        public const string QUERY_JOINABLE_ALLIANCES_LIST_FILTER =
            "meta().id LIKE '%KEY_PREFIX%%' AND type == 1 AND member_count BETWEEN 1 AND 49 AND required_score <= %AVATAR_SCORE% AND required_duel_score <= %AVATAR_DUEL_SCORE% AND " +
            "COALESCE(required_town_hall_level, 1) <= %AVATAR_TOWN_HALL_LEVEL%";

        public const string QUERY_JOINABLE_ALLIANCES_LIST = "SELECT " + SearchManager.QUERY_ALLIANCES_LIST_SELECT + " FROM `%BUCKET%` WHERE " +
                                                            SearchManager.QUERY_JOINABLE_ALLIANCES_LIST_FILTER + " ORDER BY score DESC LIMIT 200";

        public static Task<LogicArrayList<AllianceHeaderEntry>> GetJoinableAlliancesList(int score, int duelScore, int townHallLevel)
        {
            return SearchManager.FindAlliances(SearchManager.QUERY_JOINABLE_ALLIANCES_LIST.Replace("%AVATAR_SCORE%", score.ToString())
                                                            .Replace("%AVATAR_DUEL_SCORE%", duelScore.ToString())
                                                            .Replace("%AVATAR_TOWN_HALL_LEVEL%", townHallLevel.ToString()));
        }

        private static async Task<LogicArrayList<AllianceHeaderEntry>> FindAlliances(string query, params (string Name, object Value)[] parameters)
        {
            LogicArrayList<LogicLong> ids = new LogicArrayList<LogicLong>();
            IQueryResult<JObject> result = await ServerSearch.AllianceDatabase.ExecuteCommand<JObject>(query, parameters);

            if (result.Success)
            {
                result.Rows.ForEach(row => ids.Add(new LogicLong((int) row[ServerDocument.JSON_ATTRIBUTE_ID_HIGH], (int) row[ServerDocument.JSON_ATTRIBUTE_ID_LOW])));
            }

            return await SearchManager.GetAllianceHeaderList(ids);
        }

        public static async Task<LogicArrayList<AllianceHeaderEntry>> GetAllianceHeaderList(LogicArrayList<LogicLong> ids)
        {
            LogicArrayList<AllianceHeaderEntry> allianceList = new LogicArrayList<AllianceHeaderEntry>(ids.Size());
            Task<IOperationResult<string>>[] results = new Task<IOperationResult<string>>[ids.Size()];

            for (int i = 0; i < ids.Size(); i++)
            {
                results[i] = ServerSearch.AllianceDatabase.Get(ids[i]);
            }

            for (int i = 0; i < ids.Size(); i++)
            {
                IOperationResult<string> result = await results[i];

                if (result.Success)
                {
                    LogicJSONObject jsonObject = LogicJSONParser.ParseObject(result.Value);
                    AllianceHeaderEntry allianceHeaderEntry = new AllianceHeaderEntry();

                    allianceHeaderEntry.Load(jsonObject);
                    allianceHeaderEntry.SetAllianceId(new LogicLong(jsonObject.GetJSONNumber(ServerDocument.JSON_ATTRIBUTE_ID_HIGH).GetIntValue(),
                                                                    jsonObject.GetJSONNumber(ServerDocument.JSON_ATTRIBUTE_ID_LOW).GetIntValue()));
                    allianceList.Add(allianceHeaderEntry);
                }
            }

            return allianceList;
        }
        
        public static Task<LogicArrayList<AllianceHeaderEntry>> SearchAlliances(SearchAlliancesMessage searchAlliancesMessage, LogicClientAvatar playerAvatar)
        {
            StringBuilder builder = new StringBuilder();

            builder.Append("SELECT ");
            builder.Append(SearchManager.QUERY_ALLIANCES_LIST_SELECT);
            builder.Append(" FROM `%BUCKET%` WHERE meta().id LIKE '%KEY_PREFIX%%' AND (");

            string searchString = searchAlliancesMessage.GetSearchString();
            (string, object)[] parameters = Array.Empty<(string, object)>();

            if (!string.IsNullOrEmpty(searchString))
            {
                if (searchString.Length >= 16)
                    searchString = searchString.Substring(0, 15);

                if (searchString.StartsWith(HashTagCodeGenerator.CONVERSION_TAG))
                {
                    LogicLong allianceId = HashTagCodeGenerator.m_instance.ToId(searchString.Trim().ToUpperInvariant());

                    if (allianceId != null)
                    {
                        builder.Append(ServerDocument.JSON_ATTRIBUTE_ID_HIGH);
                        builder.Append(" == ");
                        builder.Append(allianceId.GetHigherInt().ToString());
                        builder.Append(" AND ");
                        builder.Append(ServerDocument.JSON_ATTRIBUTE_ID_LOW);
                        builder.Append(" == ");
                        builder.Append(allianceId.GetLowerInt().ToString());
                        builder.Append(" OR ");
                    }
                }

                builder.Append("LOWER(alliance_name) LIKE @search ESCAPE '\\' AND ");
                parameters = new (string, object)[] { ("@search", "%" + SearchManager.EscapeLike(searchString.ToLowerInvariant()) + "%") };
            }

            builder.Append("member_count BETWEEN ");
            builder.Append(searchAlliancesMessage.GetMinMembers().ToString());
            builder.Append(" AND ");
            builder.Append(searchAlliancesMessage.GetMaxMembers().ToString());

            if (searchAlliancesMessage.GetDesiredWarFrequencyType() != 0)
            {
                builder.Append(" AND war_freq == ");
                builder.Append(searchAlliancesMessage.GetDesiredWarFrequencyType().ToString());
            }

            if (searchAlliancesMessage.GetDesiredRegion() != null)
            {
                builder.Append(" AND origin == ");
                builder.Append(searchAlliancesMessage.GetDesiredRegion().GetGlobalID().ToString());
            }

            if (searchAlliancesMessage.GetMinTrophies() != 0)
            {
                builder.Append(" AND score >= ");
                builder.Append(searchAlliancesMessage.GetMinTrophies().ToString());
            }

            if (searchAlliancesMessage.GetMinTrophiesV2() != 0)
            {
                builder.Append(" AND duel_score >= ");
                builder.Append(searchAlliancesMessage.GetMinTrophiesV2().ToString());
            }

            if (searchAlliancesMessage.GetMinLevel() != 0)
            {
                builder.Append(" AND xp_level >= ");
                builder.Append(searchAlliancesMessage.GetMinLevel().ToString());
            }

            if (searchAlliancesMessage.GetFindOnlyJoinableClans())
            {
                builder.Append(" AND type == 1 AND member_count BETWEEN 1 AND 49 AND required_score <= ");
                builder.Append((playerAvatar?.GetScore() ?? 0).ToString());
                builder.Append(" AND required_duel_score <= ");
                builder.Append((playerAvatar?.GetBuilderBaseTrophies() ?? 0).ToString());
                builder.Append(" AND COALESCE(required_town_hall_level, 1) <= ");
                builder.Append((playerAvatar?.GetTownHallLevel() ?? 1).ToString());
            }

            if (searchAlliancesMessage.GetMinTownHallLevel() != 0)
            {
                builder.Append(" AND COALESCE(required_town_hall_level, 1) >= ");
                builder.Append(searchAlliancesMessage.GetMinTownHallLevel().ToString());
            }

            if (searchAlliancesMessage.GetFindOnlyFamilyFriendlyClans())
            {
                builder.Append(" AND family_friendly == true");
            }

            for (int i = 0; i < searchAlliancesMessage.GetTagList().Size(); i++)
            {
                builder.Append(" AND ARRAY_CONTAINS(tags, ");
                builder.Append(searchAlliancesMessage.GetTagList()[i].GetGlobalID().ToString());
                builder.Append(")");
            }

            builder.AppendLine(") ORDER BY score DESC LIMIT 200");

            return SearchManager.FindAlliances(builder.ToString(), parameters);
        }

        private static string EscapeLike(string text)
        {
            return text.Replace("\\", "\\\\").Replace("%", "\\%").Replace("_", "\\_");
        }
    }
}