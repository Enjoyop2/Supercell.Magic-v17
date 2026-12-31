namespace Supercell.Magic.Logic.Command.Server
{
    using Supercell.Magic.Logic.Avatar;
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Titan.DataStream;

    public sealed class LogicUpdateLeagueGroupScoreCommand : LogicServerCommand
    {
        private int m_score;
        private long m_leagueSeasonId;

        public override void Decode(ByteStream stream)
        {
            base.Decode(stream);
            this.m_score = stream.ReadVInt();
            this.m_leagueSeasonId = stream.ReadVLong();
        }

        public override void Encode(ChecksumEncoder encoder)
        {
            base.Encode(encoder);
            encoder.WriteVInt(this.m_score);
            encoder.WriteVLong(this.m_leagueSeasonId);
        }

        public override int Execute(LogicLevel level)
        {
            if (level == null)
                return -1;
            if (level.GetState() != 1)
                return -3;

            LogicClientAvatar avatar = level.GetPlayerAvatar();
            if (avatar == null)
                return -2;

            avatar.SetLeagueSeasonId(this.m_leagueSeasonId);
            if (this.m_leagueSeasonId > avatar.GetLeagueSignUp())
                avatar.SetLeagueSignUp(this.m_leagueSeasonId);

            int previousScore = avatar.GetScore();
            avatar.SetScore(this.m_score);
            level.GetGameListener().LeagueGroupScoreUpdated();
            avatar.GetChangeListener()?.ScoreChanged(avatar.GetAllianceId(), avatar.GetScore() - previousScore, 0, true,
                                                     avatar.GetLeagueTier(), 0, 0, false, level.GetState());
            return 0;
        }

        public override LogicCommandType GetCommandType()
        {
            return LogicCommandType.UPDATE_LEAGUE_GROUP_SCORE;
        }
    }
}
