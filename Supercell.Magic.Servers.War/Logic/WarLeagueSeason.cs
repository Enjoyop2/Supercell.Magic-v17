namespace Supercell.Magic.Servers.War.Logic
{
    using System;
    using System.Linq;
    using System.Collections.Generic;
    using Supercell.Magic.Servers.Core.War;

    internal sealed class WarLeagueSeason
    {
        public long Id { get; set; }
        public int Event { get; set; }
        public int EventStart { get; set; }
        public int Tier { get; set; }
        public int Size { get; set; }
        public int Capacity { get; set; }
        public int Due { get; set; }
        public int Start { get; set; }
        public int Day { get; set; }
        public int RoundsCreated { get; set; }
        public bool Settled { get; set; }
        public int[] Multipliers { get; set; }
        public List<WarTeam> Teams { get; set; } = new();
        public HashSet<long> Distributed { get; set; } = new();

        // Seasons saved before EventStart was recorded only have the bracket start.
        internal int SeasonStart => this.EventStart != 0 ? this.EventStart : this.Start;
        internal int Rounds => this.Teams.Count - 1 + this.Teams.Count % 2;
        internal int End => this.Start + (this.Rounds + 1) * this.Day;

        // Rotate all but the fixed team. A null opponent gives an odd-sized bracket a bye.
        internal IEnumerable<(WarTeam First, WarTeam Second)> Matches(int round)
        {
            var teams = new List<WarTeam>(this.Teams);
            if (teams.Count % 2 == 1)
                teams.Add(null);
            for (int i = 0; i < round; i++)
            {
                teams.Insert(1, teams[^1]);
                teams.RemoveAt(teams.Count - 1);
            }
            for (int i = 0; i < teams.Count / 2; i++)
                if (teams[i] != null && teams[^(i + 1)] != null)
                    yield return (teams[i], teams[^(i + 1)]);
        }

        internal WarDocument Prepare(WarTeam first, WarTeam second, int round)
        {
            var war = new WarDocument
            {
                Phase = WarPhase.Preparation, LeagueId = this.Id, Round = round,
                PreparationSeconds = this.Day, BattleSeconds = this.Day, AttacksPerMember = 1,
                BattleTime = this.Start + (round + 1) * this.Day, EndTime = this.Start + (round + 2) * this.Day,
                Multipliers = this.Multipliers
            };
            foreach (var team in new[] { first, second })
            {
                war.Teams.Add(new WarTeam
                {
                    ClanId = team.ClanId, Name = team.Name, Level = team.Level, Badge = team.Badge,
                    LeagueRoster = team.Members.Select(m => m.AvatarId).ToHashSet(),
                    Members = team.Members.Take(this.Size).ToList()
                });
            }
            return war;
        }

        internal List<WarLeagueStanding> Standings(List<WarDocument> wars)
        {
            var rows = this.Teams.Select(t => new WarLeagueStanding(t, wars, this.Tier))
                .OrderByDescending(r => r.Stars).ThenByDescending(r => r.Destruction).ThenBy(r => r.Team.ClanId).ToList();
            for (int i = 0; i < rows.Count; i++)
                rows[i].Rank = i + 1;
            return rows;
        }
    }
}
