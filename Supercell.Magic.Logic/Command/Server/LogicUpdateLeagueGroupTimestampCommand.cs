namespace Supercell.Magic.Logic.Command.Server
{
    using Supercell.Magic.Logic.Avatar;
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Titan.DataStream;

    public sealed class LogicUpdateLeagueGroupTimestampCommand : LogicServerCommand
    {
        private long m_leagueSignUp;

        public override void Decode(ByteStream stream)
        {
            base.Decode(stream);
            this.m_leagueSignUp = stream.ReadVLong();
        }

        public override void Encode(ChecksumEncoder encoder)
        {
            base.Encode(encoder);
            encoder.WriteVLong(this.m_leagueSignUp);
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

            if (level.GetGameListener() == null)
                return -4;

            avatar.SetLeagueSignUp(this.m_leagueSignUp);
            level.GetGameListener().LeagueGroupTimestampUpdated();
            level.SetLastLeagueSignupTimestamp(level.GetGameMode().GetCurrentTime());
            return 0;
        }

        public override LogicCommandType GetCommandType()
        {
            return LogicCommandType.UPDATE_LEAGUE_GROUP_TIMESTAMP;
        }
    }
}
