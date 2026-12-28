namespace Supercell.Magic.Servers.War.Logic
{
    using Supercell.Magic.Servers.Core.War;
    using System.Collections.Generic;
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.Util;
    using System.Linq;

    public sealed class WarDocument
    {
        public long Id { get; set; }
        public long LeagueId { get; set; }
        public int Round { get; set; }
        public int[] Multipliers { get; set; }
        public long Version { get; set; }
        public WarPhase Phase { get; set; }
        public bool Friendly { get; set; }
        public long InvitedClan { get; set; }
        public long RequestId { get; set; }
        public int ModifierId { get; set; }
        public int PreparationSeconds { get; set; }
        public int BattleSeconds { get; set; }
        public int AttacksPerMember { get; set; }
        public int BattleTime { get; set; }
        public int EndTime { get; set; }
        public List<WarTeam> Teams { get; set; } = new();
        public List<WarAttack> Attacks { get; set; } = new();

        public bool InPreparation(int now) => this.Phase == WarPhase.Preparation && now < this.BattleTime;

        internal bool CanMarkTarget(long clanId, WarParticipant target, int now)
        {
            return (this.InPreparation(now) || this.Phase == WarPhase.Battle && now < this.EndTime)
                && target != null && target.ClanId != clanId && this.Teams.Any(t => t.ClanId == clanId);
        }

        public WarParticipant Member(long avatarId) => this.Teams.SelectMany(team => team.Members).FirstOrDefault(member => member.AvatarId == avatarId);

        // AllianceWarState::getWarResult (0x10015092c) and getTotalAllianceExp (0x100153374).
        internal void Settle()
        {
            this.Phase = WarPhase.Ended;
            LogicGlobals globals = LogicDataTables.GetGlobals();
            foreach (WarTeam team in this.Teams)
            {
                WarTeam opponent = this.Teams.First(t => t != team);
                var own = this.Score(team.ClanId);
                var enemy = this.Score(opponent.ClanId);
                int tieMode = this.LeagueId != 0 ? 1 : globals.GetWarTieBreakingMode();
                if (tieMode is not (1 or 2))
                    own.Destruction = enemy.Destruction = 0;
                if (own == enemy && tieMode == 2)
                {
                    own.Destruction = -opponent.Members.Sum(m => this.BestAttack(m.AvatarId)?.Duration ?? 0);
                    enemy.Destruction = -team.Members.Sum(m => this.BestAttack(m.AvatarId)?.Duration ?? 0);
                }
                team.Result = own == enemy ? 2 : WarLeagueResultUtil.IsWinner(own.Stars, own.Destruction, enemy.Stars, enemy.Destruction) ? 1 : 0;
                if (this.Friendly)
                    continue;

                foreach (WarParticipant member in team.Members)
                {
                    foreach (WarAttack attack in this.Attacks.Where(a => a.AttackerId == member.AvatarId && a.Stars > 0))
                        member.Reward.AddPrize(this.Member(attack.DefenderId).TownHallLevel, team.Result, team.Level, this.Multipliers);
                }

                if (!globals.GetWarExpAvailable())
                    continue;

                team.Experience = opponent.Members.Where(m => this.BestAttack(m.AvatarId)?.Stars > 0)
                    .Sum(m => LogicDataTables.GetTownHallLevel(m.TownHallLevel).GetWarPrizeAllianceExpCap()) * globals.GetAllianceWarAttackWinExpMultiplier();
                for (int i = 0; i < 2; i++)
                    if (own.Stars >= globals.GetAllianceWarStarsBonusPercent()[i] * 3 * team.Members.Count / 100)
                        team.Experience += globals.GetAllianceWarStarsBonusExp()[i];
                if (team.Result == 1)
                    team.Experience += globals.GetAllianceWarWinBonusExp();
            }
        }

        public WarAttack BestAttack(long defenderId)
        {
            return this.Attacks.Where(a => a.Finished && a.DefenderId == defenderId)
                .OrderByDescending(a => a.Stars).ThenByDescending(a => a.Destruction).ThenBy(a => a.Duration).FirstOrDefault();
        }

        public (int Stars, int Destruction) Score(long clanId)
        {
            var best = this.Teams.Where(team => team.ClanId != clanId).SelectMany(team => team.Members)
                .Select(member => this.BestAttack(member.AvatarId)).Where(a => a != null).ToList();
            return (best.Sum(a => a.Stars), best.Sum(a => a.Destruction));
        }
    }
}
