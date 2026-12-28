namespace Supercell.Magic.Logic.Command.Server
{
    using Supercell.Magic.Logic.Avatar;
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Titan.DataStream;

    public class LogicAvatarTournamentResultCommand : LogicServerCommand
    {
        private int m_seasonId;
        private int m_seasonMonth;
        private int m_seasonYear;
        private int m_rank;
        private int m_score;
        private int m_scoreChange;
        private int m_villageType;

        // On the wire at offset 56, never read by Game.i64.
        private long m_unused56;

        public override void Destruct()
        {
            base.Destruct();
        }

        public override void Decode(ByteStream stream)
        {
            this.m_seasonId = stream.ReadInt();
            this.m_seasonMonth = stream.ReadInt();
            this.m_seasonYear = stream.ReadInt();
            this.m_score = stream.ReadInt();
            this.m_rank = stream.ReadInt();
            this.m_scoreChange = stream.ReadInt();
            this.m_villageType = stream.ReadInt();
            this.m_unused56 = stream.ReadLongLong();
            base.Decode(stream);
        }

        public override void Encode(ChecksumEncoder encoder)
        {
            encoder.WriteInt(this.m_seasonId);
            encoder.WriteInt(this.m_seasonMonth);
            encoder.WriteInt(this.m_seasonYear);
            encoder.WriteInt(this.m_score);
            encoder.WriteInt(this.m_rank);
            encoder.WriteInt(this.m_scoreChange);
            encoder.WriteInt(this.m_villageType);
            encoder.WriteLongLong(this.m_unused56);
            base.Encode(encoder);
        }

        public override int Execute(LogicLevel level)
        {
            LogicClientAvatar playerAvatar = level.GetPlayerAvatar();
            LogicAvatarTournamentStats stats;

            if (this.m_villageType == 1)
            {
                stats = playerAvatar.GetAvatarDuelTournamentStats();

                if (stats.LastId == this.m_seasonId)
                {
                    return -1;
                }

                playerAvatar.SetBuilderBaseTrophies(playerAvatar.GetBuilderBaseTrophies() - this.m_scoreChange);
                playerAvatar.SetDuelPrestigeScore(playerAvatar.GetDuelPrestigeScore() + this.m_scoreChange);
            }
            else
            {
                if (this.m_villageType != 0)
                {
                    return -2;
                }

                stats = playerAvatar.GetAvatarTournamentStats();

                if (stats.LastId == this.m_seasonId)
                {
                    return -1;
                }

                playerAvatar.SetScore(playerAvatar.GetScore() - this.m_scoreChange);
                playerAvatar.SetPrestigeScore(playerAvatar.GetPrestigeScore() + this.m_scoreChange);
            }

            stats.LastId = this.m_seasonId;
            stats.LastMonth = this.m_seasonMonth;
            stats.LastYear = this.m_seasonYear;
            stats.LastRank = this.m_rank;
            stats.LastScore = this.m_score;

            bool bestSeason = stats.BestId == 0 || this.m_rank < stats.BestRank || this.m_rank == stats.BestRank && this.m_score > stats.BestScore;

            if (bestSeason)
            {
                stats.BestId = this.m_seasonId;
                stats.BestMonth = this.m_seasonMonth;
                stats.BestYear = this.m_seasonYear;
                stats.BestRank = this.m_rank;
                stats.BestScore = this.m_score;
            }

            playerAvatar.GetChangeListener().LegendSeasonScoreChanged(this.m_seasonId, this.m_score, this.m_scoreChange, bestSeason, this.m_villageType);
            level.GetGameListener().LegendSeasonScoreChanged(this.m_seasonId, this.m_score, this.m_scoreChange, bestSeason, this.m_villageType);

            return 0;
        }

        public override LogicCommandType GetCommandType()
        {
            return LogicCommandType.AVATAR_TOURNAMENT_RESULT;
        }
    }
}