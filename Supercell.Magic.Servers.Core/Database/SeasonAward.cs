namespace Supercell.Magic.Servers.Core.Database
{
    using System.Collections.Generic;
    using Supercell.Magic.Logic.Avatar;
    using Supercell.Magic.Logic.Command.Server;
    using Supercell.Magic.Logic.Mode;

    public sealed record SeasonAward(long Player, int Season, int Village, int Rank, int Score, int Excess, int Gems)
    {
        public bool Applied(LogicClientAvatar avatar)
        {
            var stats = this.Village == 0 ? avatar.GetAvatarTournamentStats() : avatar.GetAvatarDuelTournamentStats();
            return stats != null && stats.GetLastAvatarTournamentId() >= this.Season;
        }

        public IEnumerable<LogicServerCommand> Commands()
        {
            var tournament = new LogicAvatarTournamentResultCommand();
            tournament.SetData(this.Season, this.Season % 100, this.Season / 100, 0, this.Score, this.Rank, this.Excess, this.Village);
            yield return tournament;

            if (this.Gems > 0)
            {
                var prize = new LogicDiamondsAddedCommand();
                prize.SetData(true, this.Gems, 0, false, 0, $"season-{this.Season}-{this.Player}");
                yield return prize;
            }
        }

        public void Apply(LogicClientAvatar avatar)
        {
            if (this.Applied(avatar))
                return;

            if (avatar.GetAvatarTournamentStats() == null)
                avatar.SetAvatarTournamentStats(new LogicAvatarTournamentStats());
            if (avatar.GetAvatarDuelTournamentStats() == null)
                avatar.SetAvatarDuelTournamentStats(new LogicAvatarTournamentStats());

            var previous = avatar.GetLevel();
            try
            {
                var level = new LogicGameMode().GetLevel();
                level.SetVisitorAvatar(avatar);
                foreach (var command in this.Commands())
                    if (command.Execute(level) != 0)
                        throw new System.InvalidOperationException("Could not apply season result to player " + this.Player);
            }
            finally
            {
                avatar.SetLevel(previous);
            }
        }
    }
}
