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

        private int m_seasonDay;

        public void SetData(int seasonId, int month, int year, int value36, int score, int rank, int scoreChange, int villageType)
        {
            this.m_seasonId = seasonId;
            this.m_seasonMonth = month;
            this.m_seasonYear = year;
            this.m_seasonDay = value36;
            this.m_score = score;
            this.m_rank = rank;
            this.m_scoreChange = scoreChange;
            this.m_villageType = villageType;
        }

        public override void Decode(ByteStream stream)
        {
            this.m_seasonId = stream.ReadInt();
            this.m_seasonMonth = stream.ReadInt();
            this.m_seasonYear = stream.ReadInt();
            this.m_seasonDay = stream.ReadInt();
            this.m_score = stream.ReadInt();
            this.m_rank = stream.ReadInt();
            this.m_scoreChange = stream.ReadInt();
            this.m_villageType = stream.ReadInt();
            base.Decode(stream);
        }

        public override void Encode(ChecksumEncoder encoder)
        {
            encoder.WriteInt(this.m_seasonId);
            encoder.WriteInt(this.m_seasonMonth);
            encoder.WriteInt(this.m_seasonYear);
            encoder.WriteInt(this.m_seasonDay);
            encoder.WriteInt(this.m_score);
            encoder.WriteInt(this.m_rank);
            encoder.WriteInt(this.m_scoreChange);
            encoder.WriteInt(this.m_villageType);
            base.Encode(encoder);
        }

        public override int Execute(LogicLevel level)
        {
            LogicClientAvatar playerAvatar = level.GetPlayerAvatar();
            LogicAvatarTournamentStats stats;

            if (this.m_villageType == 1)
            {
                stats = playerAvatar.GetAvatarDuelTournamentStats();

                if (stats.GetLastAvatarTournamentId() == this.m_seasonId)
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

                if (stats.GetLastAvatarTournamentId() == this.m_seasonId)
                {
                    return -1;
                }

                playerAvatar.SetScore(playerAvatar.GetScore() - this.m_scoreChange);
                playerAvatar.SetPrestigeScore(playerAvatar.GetPrestigeScore() + this.m_scoreChange);
                playerAvatar.SetAttackWinCount(0);
                playerAvatar.SetAttackLoseCount(0);
                playerAvatar.SetDefenseWinCount(0);
                playerAvatar.SetDefenseLoseCount(0);
            }

            stats.SetLastAvatarTournamentId(this.m_seasonId);
            stats.SetLastAvatarTournamentMonth(this.m_seasonMonth);
            stats.SetLastAvatarTournamentYear(this.m_seasonYear);
            stats.SetLastAvatarTournamentDay(this.m_seasonDay);
            playerAvatar.SetVariableFlag(128, true);
            stats.SetLastAvatarTournamentRank(this.m_rank);
            stats.SetLastAvatarTournamentScore(this.m_score);

            bool bestSeason = stats.GetBestAvatarTournamentId() == 0 || this.m_rank < stats.GetBestAvatarTournamentRank() || this.m_rank == stats.GetBestAvatarTournamentRank() && this.m_score > stats.GetBestAvatarTournamentScore();

            if (bestSeason)
            {
                stats.SetBestAvatarTournamentId(this.m_seasonId);
                stats.SetBestAvatarTournamentMonth(this.m_seasonMonth);
                stats.SetBestAvatarTournamentYear(this.m_seasonYear);
                stats.SetBestAvatarTournamentDay(this.m_seasonDay);
                stats.SetBestAvatarTournamentRank(this.m_rank);
                stats.SetBestAvatarTournamentScore(this.m_score);
            }

            playerAvatar.GetChangeListener().AvatarTournamentResultReceived(this.m_seasonId);
            level.GetGameListener().LegendSeasonScoreChanged(this.m_seasonId, this.m_score, this.m_rank, this.m_scoreChange, bestSeason, this.m_villageType);

            return 0;
        }

        public override LogicCommandType GetCommandType()
        {
            return LogicCommandType.AVATAR_TOURNAMENT_RESULT;
        }
    }
}