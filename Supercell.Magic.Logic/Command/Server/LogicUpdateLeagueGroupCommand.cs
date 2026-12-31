namespace Supercell.Magic.Logic.Command.Server
{
    using Supercell.Magic.Logic.Avatar;
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Titan.DataStream;
    using Supercell.Magic.Titan.Math;

    public sealed class LogicUpdateLeagueGroupCommand : LogicServerCommand
    {
        private int m_score;
        private long m_leagueSeasonId;
        private LogicLong m_leagueGroupId;

        public override void Decode(ByteStream stream)
        {
            base.Decode(stream);
            this.m_score = stream.ReadVInt();
            this.m_leagueSeasonId = stream.ReadVLong();
            this.m_leagueGroupId = stream.ReadBoolean() ? stream.ReadLong() : null;
        }

        public override void Encode(ChecksumEncoder encoder)
        {
            base.Encode(encoder);
            encoder.WriteVInt(this.m_score);
            encoder.WriteVLong(this.m_leagueSeasonId);
            encoder.WriteBoolean(this.m_leagueGroupId != null);
            if (this.m_leagueGroupId != null)
                encoder.WriteLong(this.m_leagueGroupId);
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
            avatar.SetLeagueGroupId(this.m_leagueGroupId?.Clone());

            int previousScore = avatar.GetScore();
            avatar.SetScore(this.m_score);
            level.GetGameListener().LeagueGroupUpdated();
            avatar.GetChangeListener()?.ScoreChanged(avatar.GetAllianceId(), avatar.GetScore() - previousScore, 0, true,
                                                     avatar.GetLeagueTier(), 0, 0, false, level.GetState());
            return 0;
        }

        public override LogicCommandType GetCommandType()
        {
            return LogicCommandType.UPDATE_LEAGUE_GROUP;
        }
    }
}
