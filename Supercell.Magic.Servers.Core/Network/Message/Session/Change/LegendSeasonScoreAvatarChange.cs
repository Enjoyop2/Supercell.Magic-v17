namespace Supercell.Magic.Servers.Core.Network.Message.Session.Change
{
    using Supercell.Magic.Logic.Avatar;
    using Supercell.Magic.Logic.Message.Alliance;
    using Supercell.Magic.Titan.DataStream;

    public class LegendSeasonScoreAvatarChange : AvatarChange
    {
        public LogicAvatarTournamentStats Entry { get; set; }

        public int ScoreChange { get; set; }
        public bool BestSeason { get; set; }
        public int VillageType { get; set; }

        public override void Decode(ByteStream stream)
        {
            this.Entry = new LogicAvatarTournamentStats();
            this.Entry.Decode(stream);
            this.ScoreChange = stream.ReadVInt();
            this.BestSeason = stream.ReadBoolean();
            this.VillageType = stream.ReadVInt();
        }

        public override void Encode(ByteStream stream)
        {
            this.Entry.Encode(stream);

            stream.WriteVInt(this.ScoreChange);
            stream.WriteBoolean(this.BestSeason);
            stream.WriteVInt(this.VillageType);
        }

        public override void ApplyAvatarChange(LogicClientAvatar avatar)
        {
            LogicAvatarTournamentStats stats = this.VillageType == 1 ? avatar.GetAvatarDuelTournamentStats() : avatar.GetAvatarTournamentStats();

            if (stats.GetLastAvatarTournamentId() != this.Entry.GetLastAvatarTournamentId())
            {
                if (this.VillageType == 1)
                {
                    avatar.SetBuilderBaseTrophies(avatar.GetBuilderBaseTrophies() - this.ScoreChange);
                    avatar.SetDuelPrestigeScore(avatar.GetDuelPrestigeScore() + this.ScoreChange);
                    avatar.SetAvatarDuelTournamentStats(this.Entry);
                }
                else
                {
                    avatar.SetScore(avatar.GetScore() - this.ScoreChange);
                    avatar.SetPrestigeScore(avatar.GetPrestigeScore() + this.ScoreChange);
                    avatar.SetAvatarTournamentStats(this.Entry);
                }
            }
        }

        public override void ApplyAvatarChange(AllianceMemberEntry memberEntry)
        {
            if (this.VillageType == 1)
                memberEntry.SetDuelScore(memberEntry.GetDuelScore() - this.ScoreChange);
            else
                memberEntry.SetScore(memberEntry.GetScore() - this.ScoreChange);
        }

        public override AvatarChangeType GetAvatarChangeType()
        {
            return AvatarChangeType.LEGEND_SEASON_SCORE;
        }
    }
}