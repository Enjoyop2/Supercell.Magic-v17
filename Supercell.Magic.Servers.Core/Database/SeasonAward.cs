namespace Supercell.Magic.Servers.Core.Database
{
    using System.Collections.Generic;
    using Supercell.Magic.Logic.Avatar;
    using Supercell.Magic.Logic.Command.Server;
    using Supercell.Magic.Logic.Mode;
    using Supercell.Magic.Titan.DataStream;

    // Stored with the final standings. Game can catch up a cached player even
    // when Scoring closed the season while the player had a village open.
    public sealed record SeasonAward(long Player, int Season, int Village, int Rank, int Score, int Excess, int Gems)
    {
        public bool Applied(LogicClientAvatar avatar)
        {
            var stats = this.Village == 0 ? avatar.GetAvatarTournamentStats() : avatar.GetAvatarDuelTournamentStats();
            return stats != null && stats.LastId >= this.Season;
        }

        public IEnumerable<LogicServerCommand> Commands()
        {
            // LogicAvatarTournamentResultCommand::encode, 0x100981b74.
            var stream = new ByteStream(48);
            stream.WriteInt(this.Season);
            stream.WriteInt(this.Season % 100);
            stream.WriteInt(this.Season / 100);
            stream.WriteInt(this.Score);
            stream.WriteInt(this.Rank);
            stream.WriteInt(this.Excess);
            stream.WriteInt(this.Village);
            stream.WriteLongLong(0);
            stream.WriteVInt(-1);
            stream.WriteVInt(-1);
            stream.ResetOffset();
            var tournament = new LogicAvatarTournamentResultCommand();
            tournament.Decode(stream);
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
