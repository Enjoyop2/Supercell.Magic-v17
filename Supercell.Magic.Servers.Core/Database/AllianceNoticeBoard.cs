namespace Supercell.Magic.Servers.Core.Database
{
    using Supercell.Magic.Logic;
    using Supercell.Magic.Logic.Avatar;
    using Supercell.Magic.Logic.Message.Alliance;
    using Supercell.Magic.Servers.Core.Database.Document;
    using Supercell.Magic.Servers.Core.Util;
    using Supercell.Magic.Titan.Json;
    using Supercell.Magic.Titan.Math;
    using Supercell.Magic.Titan.Util;

    public static class AllianceNoticeBoard
    {
        public static LogicConfiguration Globals { get; } = new LogicConfiguration();

        static AllianceNoticeBoard()
        {
            Globals.Load(LogicJSONParser.ParseObject(ResourceManager.LoadAssetString("globals.json")));
        }

        public static LogicArrayList<AllianceNotice> Search(LogicClientAvatar player, AllianceSearchPreferences filters, int now, string databasePath = null)
        {
            var results = new LogicArrayList<AllianceNotice>();
            if (filters?.GetOnlyJoinable() == true && !player.HasAllianceCastle())
                return results;

            using var connection = DatabaseStorage.OpenConnection(databasePath);
            using var command = connection.CreateCommand();
            // The same row contains the current header and notice, even across Stream shards.
            var d = DatabaseStorage.Dialect;
            command.CommandText = $@"
                SELECT json FROM documents
                WHERE bucket = 'magic-alliances' AND {d.ValidDocument}
                  AND {d.JsonNumber("notice.expires")} > @now
                  AND {d.JsonNumber("member_count")} BETWEEN 1 AND 49
                ORDER BY {d.JsonNumber("notice.expires")} DESC, doc_key";
            command.Bind("@now", now);
            using var rows = command.ExecuteReader();
            while (results.Size() < Globals.GetMaxAllianceNoticeResults() && rows.Read())
            {
                var clan = ServerDocument.Load<AllianceDocument>(rows.GetString(0));
                if (clan.Notice.IsActive(now) && !clan.Id.Equals(player.GetAllianceId()) && !clan.Members.ContainsKey(player.GetId()) &&
                    Matches(clan, filters, player, now))
                    results.Add(clan.Notice.ToEntry(clan, now));
            }
            return results;
        }

        private static bool Matches(AllianceDocument clan, AllianceSearchPreferences filters, LogicClientAvatar player, int now)
        {
            if (filters == null)
                return true;

            var header = clan.Header;
            if (header.GetNumberOfMembers() < filters.GetMinMembers() || header.GetNumberOfMembers() > filters.GetMaxMembers() ||
                header.GetExpLevel() < filters.GetMinLevel() || header.GetRequiredTownHallLevel() < filters.GetMinTownHallLevel() ||
                header.GetScore() < filters.GetMinTrophies() || header.GetDuelScore() < filters.GetMinTrophiesBuilderBase() ||
                filters.GetAllianceWarFreq() != 0 && header.GetAllianceWarFrequency() != filters.GetAllianceWarFreq() ||
                filters.GetAllianceChatLocale() != null && header.GetChatLanguage() != filters.GetAllianceChatLocale() ||
                filters.GetAllianceRegion() != null && header.GetRegion() != filters.GetAllianceRegion() ||
                filters.GetFamilyFriendly() && !header.GetFamilyFriendly())
                return false;

            if (filters.GetOnlyJoinable() &&
                (header.GetRequiredScore() > player.GetScore() || header.GetRequiredDuelScore() > player.GetBuilderBaseTrophies() ||
                 header.GetRequiredTownHallLevel() > player.GetTownHallLevel() ||
                 clan.KickedMembersTimes.TryGetValue(player.GetId(), out var kicked) && kicked.AddDays(1) > TimeUtil.GetDateTimeFromTimestamp(now)))
                return false;

            var tags = filters.GetTags();
            for (int i = 0; i < tags.Size(); i++)
                if (header.GetTagList().IndexOf(tags[i]) == -1)
                    return false;
            return true;
        }

        public static void Report(LogicLong reporter, LogicLong alliance, int now)
        {
            if (alliance == null || alliance.IsZero())
                return;

            using var connection = DatabaseStorage.OpenConnection();
            using var command = connection.CreateCommand();
            // 10846 supplies only a clan. Record the visible text and publication in one statement.
            var d = DatabaseStorage.Dialect;
            command.CommandText = $@"
                INSERT INTO alliance_notice_reports(reporter, alliance, notice_id, reported_at, description, background)
                SELECT @reporter, @clan, {d.JsonText("notice.id")}, @now,
                       CASE WHEN {d.JsonBoolean("notice.custom")} THEN {d.JsonText("notice.text")}
                            ELSE {d.JsonText("description")} END, {d.JsonNumber("notice.background")}
                FROM documents WHERE bucket = 'magic-alliances' AND id_hi = @high AND id_lo = @low
                  AND {d.JsonNumber("notice.expires")} > @now ON CONFLICT DO NOTHING";
            command.Bind("@reporter", (long)reporter);
            command.Bind("@clan", (long)alliance);
            command.Bind("@now", now);
            command.Bind("@high", alliance.GetHigherInt());
            command.Bind("@low", alliance.GetLowerInt());
            command.ExecuteNonQuery();
        }
    }
}
