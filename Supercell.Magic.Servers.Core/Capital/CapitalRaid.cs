namespace Supercell.Magic.Servers.Core.Capital
{
    using System;
    using System.Collections.Generic;
    using System.Data.Common;
    using System.Linq;
    using Supercell.Magic.Servers.Core.Database;
    using Supercell.Magic.Servers.Core.Database.Document;
    using Supercell.Magic.Servers.Core.Util;

    // Frozen defenses are independent of edits to the live Capital. Each attack
    // replaces just its district, under the same lock that consumes the replay ID.
    public sealed class CapitalRaid
    {
        public const int ATTACKS = 5;
        public int Season { get; set; }
        public int End { get; set; }
        public long Id { get; set; }
        public string Attacker { get; set; }
        public string Defender { get; set; }
        public CapitalClan Target { get; set; }
        public List<CapitalAttack> Pending { get; set; } = new();
        public List<CapitalAttack> Attacks { get; set; } = new();
        public int Medals { get; set; }
        public int PreviousScore { get; set; }
        public int Points { get; set; }

        public static int Friday(int now)
        {
            var date = DateTimeOffset.FromUnixTimeSeconds(now);
            var start = new DateTimeOffset(date.UtcDateTime.Date.AddHours(7));
            start = start.AddDays(-((int)date.DayOfWeek + 2) % 7);
            if (start > date) start = start.AddDays(-7);
            return (int)start.ToUnixTimeSeconds();
        }

        public void Match(AllianceDocument attacker, AllianceDocument enemy, CapitalClan state, Dictionary<int, string> defenses)
        {
            Id = Random.Shared.NextInt64(1, long.MaxValue);
            Attacker = ServerDocument.Save(attacker);
            Defender = ServerDocument.Save(enemy);
            Target = new CapitalClan { Id = state.Id, Maps = defenses, Parts = new(state.Parts) };
        }

        public int Bonus(long member) => Attacks.Any(a => a.Player == member && a.Destroyed) ? 1 : 0;

        public bool Reserve(int district, long player, string name, long replay)
        {
            int now = TimeUtil.GetTimestamp();
            Pending.RemoveAll(a => a.IsExpired(now));
            if (now >= End || Target == null || !Target.Maps.ContainsKey(district) ||
                Pending.Any(a => a.District == district || a.Player == player) ||
                Attacks.Any(a => a.District == district && a.Destroyed) ||
                // Both native member lists stop at 50 even after clan turnover.
                Attacks.Concat(Pending).Select(a => a.Player).Append(player).Distinct().Count() > 50 ||
                Attacks.Count(a => a.Player == player) >= ATTACKS + Bonus(player))
                return false;
            Pending.Add(new CapitalAttack { Player = player, Name = name, District = district, Replay = replay, Start = now });
            return true;
        }

        public static void Finish(long clan, long replay, string map, byte[] data, int damage, int gold, int stars = 0, int credited = 0)
        {
            CapitalStore.Write(clan, (state, command) =>
            {
                var raid = state.Raid;
                var attack = raid?.Pending.Find(a => a.Replay == replay);
                if (attack == null) return false;
                raid.Pending.Remove(attack);
                if (map == null || attack.IsExpired(TimeUtil.GetTimestamp())) return false;
                attack.Damage = damage;
                attack.Stars = stars;
                attack.Gold = gold;
                attack.Destroyed = damage >= 100;
                attack.ReplayVersion = CapitalAttack.CurrentVersion;
                raid.Target.Maps[attack.District] = map;
                raid.Attacks.Add(attack);
                // The raid log counts all loot. The wallet observes the storage
                // cap and the native three-star bonus for surviving troops.
                if (credited > 0) CapitalBalance.Record(command, attack.Player, 0, 0, credited);
                command.Parameters.Clear();
                command.CommandText = "INSERT INTO capital_replays(id,raid,body) VALUES(@id,@raid,@data)";
                command.Bind("@id", replay);
                command.Bind("@raid", raid.Id);
                command.Bind("@data", data);
                command.ExecuteNonQuery();
                return true;
            });
            CapitalRouting.Notify(clan);
        }

        public static void Settle(CapitalClan clan, DbCommand command, int now)
        {
            var raid = clan.Raid;
            if (raid == null || now < raid.End || raid.Pending.Any(a => !a.IsExpired(now))) return;
            clan.Raid = null;
            raid.Pending.Clear();
            if (raid.Target == null) return;

            // Local season rules. Sum the best destruction in each district once.
            raid.Points = raid.Attacks.GroupBy(a => a.District).Sum(group => group.Max(a => a.Damage));
            raid.Medals = raid.Attacks.Count + raid.Points / 10;
            raid.PreviousScore = clan.Score;
            clan.Score += raid.Points;
            foreach (long player in raid.Attacks.Select(a => a.Player).Distinct())
            {
                CapitalBalance.Record(command, player, 0, raid.Medals);
                command.Parameters.Clear();
                command.CommandText = @"INSERT INTO capital_results(player,clan,season) VALUES(@player,@clan,@season)
                    ON CONFLICT(player) DO UPDATE SET clan=excluded.clan, season=excluded.season
                    WHERE excluded.season >= capital_results.season";
                command.Bind("@player", player);
                command.Bind("@clan", clan.Id);
                command.Bind("@season", raid.Season);
                command.ExecuteNonQuery();
            }
            clan.History.Insert(0, raid);
            if (clan.History.Count > 20)
            {
                // Keep one shared result for returning participants until their
                // next award. The replay blobs still expire after twenty seasons.
                var removed = clan.History[20];
                command.Parameters.Clear();
                command.CommandText = @"INSERT INTO capital_awards(clan,season,body)
                    SELECT @clan,@season,@body WHERE EXISTS
                    (SELECT 1 FROM capital_results WHERE clan=@clan AND season=@season)
                    ON CONFLICT(clan,season) DO UPDATE SET body=excluded.body";
                command.Bind("@clan", clan.Id);
                command.Bind("@season", removed.Season);
                command.Bind("@body", System.Text.Json.JsonSerializer.Serialize(removed));
                command.ExecuteNonQuery();
                command.Parameters.Clear();
                command.CommandText = "DELETE FROM capital_replays WHERE raid=@id";
                command.Bind("@id", removed.Id);
                command.ExecuteNonQuery();
                clan.History.RemoveAt(20);
            }
        }
    }
}
