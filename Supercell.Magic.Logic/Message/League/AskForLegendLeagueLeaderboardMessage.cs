namespace Supercell.Magic.Logic.Message.League
{
    using Supercell.Magic.Titan.Math;
    using Supercell.Magic.Titan.Message;

    public sealed class AskForLegendLeagueLeaderboardMessage : PiranhaMessage
    {
        public const int MESSAGE_TYPE = 17543;

        private LogicLong m_avatarId;

        public AskForLegendLeagueLeaderboardMessage() : base(0) { }

        public override int GetMessageType() => MESSAGE_TYPE;

        public override int GetServiceNodeType() => 77;

        public LogicLong GetAvatarId() => this.m_avatarId;

        public void SetAvatarId(LogicLong value) => this.m_avatarId = value;

        public override void Decode()
        {
            base.Decode();
            this.m_avatarId = this.m_stream.ReadBoolean() ? this.m_stream.ReadLong() : null;
        }

        public override void Encode()
        {
            base.Encode();
            this.m_stream.WriteBoolean(this.m_avatarId != null);
            if (this.m_avatarId != null)
                this.m_stream.WriteLong(this.m_avatarId);
        }
    }
}
