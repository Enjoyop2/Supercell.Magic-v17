namespace Supercell.Magic.Servers.Game.Logic
{
    using System;
    using System.Collections.Generic;
    using Newtonsoft.Json;
    using Supercell.Magic.Logic.Avatar;
    using Supercell.Magic.Servers.Core;
    using Supercell.Magic.Servers.Core.Database;
    using Supercell.Magic.Servers.Core.Database.Document;
    using Supercell.Magic.Servers.Core.Network;
    using Supercell.Magic.Servers.Core.Util;

    // Game's message thread owns both the player cache and this cursor. The
    // durable cursor for an individual avatar is its native LastId per village.
    internal static class SeasonResults
    {
        private static int s_nextCheck;
        private static string s_lastSeason = "";

        // A final save can arrive after Game has retired the session's command
        // queue. Reapply only missing receipts to retain the last turn as well.
        internal static void RestoreMissing(long id, LogicClientAvatar previous, LogicClientAvatar incoming)
        {
            int home = previous.GetAvatarTournamentStats()?.LastId ?? 0;
            int builder = previous.GetAvatarDuelTournamentStats()?.LastId ?? 0;
            if (home <= (incoming.GetAvatarTournamentStats()?.LastId ?? 0) &&
                builder <= (incoming.GetAvatarDuelTournamentStats()?.LastId ?? 0))
                return;

            using var connection = DatabaseStorage.OpenConnection();
            using var query = connection.CreateCommand();
            var d = DatabaseStorage.Dialect;
            query.CommandText = $@"SELECT CAST(award.value AS TEXT) FROM kv_store AS season, {d.JsonArray("season.value")} AS award
                WHERE season.db_name='season-results' AND season.kv_key IN (@home,@builder)
                  AND {d.JsonNumber("Player", "award.value")}=@id ORDER BY season.kv_key";
            query.Bind("@home", home.ToString());
            query.Bind("@builder", builder.ToString());
            query.Bind("@id", id);
            using var reader = query.ExecuteReader();
            while (reader.Read())
                JsonConvert.DeserializeObject<SeasonAward>(reader.GetString(0)).Apply(incoming);
        }

        internal static void Refresh(bool opening = false)
        {
            int now = TimeUtil.GetTimestamp();
            if (!opening && now < s_nextCheck)
                return;
            s_nextCheck = now + 2;

            try
            {
                var seasons = new List<(string Id, string Results)>();
                using (var connection = DatabaseStorage.OpenConnection())
                using (var query = connection.CreateCommand())
                {
                    query.CommandText = @"SELECT kv_key,value FROM kv_store
                        WHERE db_name='season-results' AND kv_key > @cursor ORDER BY kv_key";
                    query.Bind("@cursor", s_lastSeason);
                    using var reader = query.ExecuteReader();
                    while (reader.Read())
                        seasons.Add((reader.GetString(0), reader.GetString(1)));
                }

                foreach (var season in seasons)
                {
                    foreach (var result in JsonConvert.DeserializeObject<SeasonAward[]>(season.Results))
                    {
                        if (ServerManager.GetDocumentSocket(9, result.Player) != ServerCore.Socket ||
                            !GameAvatarManager.TryGet(result.Player, out var player) || result.Applied(player.LogicClientAvatar))
                            continue;

                        result.Apply(player.LogicClientAvatar);
                        // A save from the old session can have landed between
                        // Scoring's commit and this notification.
                        var saved = ServerGame.GameDatabase.InsertOrUpdate(player.Id, ServerDocument.Save(player)).GetAwaiter().GetResult();
                        if (!saved.Success)
                            throw new InvalidOperationException(saved.Message, saved.Exception);

                        if (player.CurrentSession?.GameState != null)
                            player.TrackSeasonResult(result);
                    }
                    s_lastSeason = season.Id;
                }
            }
            catch (Exception exception)
            {
                Logging.Warning("Season refresh will retry: " + exception);
            }
        }
    }
}
