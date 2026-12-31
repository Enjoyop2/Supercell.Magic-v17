namespace Supercell.Magic.Logic.Command.Server
{
    using Supercell.Magic.Logic.Avatar;
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Titan.DataStream;

    public sealed class LogicUpdateLeagueScoreCommand : LogicServerCommand
    {
        private int m_score;

        public override void Decode(ByteStream stream)
        {
            base.Decode(stream);
            this.m_score = stream.ReadVInt();
        }

        public override void Encode(ChecksumEncoder encoder)
        {
            base.Encode(encoder);
            encoder.WriteVInt(this.m_score);
        }

        public override int Execute(LogicLevel level)
        {
            if (level == null)
                return -1;
            if (level.GetState() != 1)
                return -6;

            LogicClientAvatar avatar = level.GetPlayerAvatar();
            if (avatar == null)
                return -2;

            int previousScore = avatar.GetScore();
            avatar.SetScore(this.m_score);
            avatar.GetChangeListener()?.ScoreChanged(avatar.GetAllianceId(), avatar.GetScore() - previousScore, 0, true,
                                                     avatar.GetLeagueTier(), 0, 0, false, level.GetState());
            return 0;
        }

        public override LogicCommandType GetCommandType()
        {
            return LogicCommandType.UPDATE_LEAGUE_SCORE;
        }
    }
}
