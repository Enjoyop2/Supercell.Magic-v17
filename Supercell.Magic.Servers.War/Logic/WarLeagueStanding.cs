namespace Supercell.Magic.Servers.War.Logic
{
    using System.Collections.Generic;
    using System.Linq;
    using Supercell.Magic.Logic.Util;
    using Supercell.Magic.Servers.Core.War;

    internal sealed class WarLeagueStanding
    {
        internal WarTeam Team { get; }
        internal int Wins { get; }
        internal int BonusStars { get; }
        internal int AttackStars { get; }
        internal int Destruction { get; }
        internal int Stars => this.AttackStars + this.BonusStars;
        internal int Rank { get; set; }
        internal List<WarDocument> Wars { get; }

        internal WarLeagueStanding(WarTeam team, IEnumerable<WarDocument> wars, int tier)
        {
            this.Team = team;
            this.Wars = wars.Where(w => w.Teams.Any(t => t.ClanId == team.ClanId)).ToList();
            this.Wins = this.Wars.Count(w => w.Phase == WarPhase.Ended && w.Teams.Any(t => t.ClanId == team.ClanId && t.Result == 1));
            this.BonusStars = this.Wins * WarLeagueResultUtil.GetWarLeagueDataByType(tier).GetWarWinBonusStars();
            this.AttackStars = this.Wars.Sum(w => w.Score(team.ClanId).Stars);
            this.Destruction = this.Wars.Sum(w => w.Score(team.ClanId).Destruction);
        }

        internal int Medals(int tier, long player)
        {
            int stars = this.Wars.SelectMany(w => w.Attacks).Where(a => a.AttackerId == player && a.Finished).Sum(a => a.NewStars);
            return WarLeagueResultUtil.GetMedalsReward(tier, this.Rank, stars);
        }
    }
}
