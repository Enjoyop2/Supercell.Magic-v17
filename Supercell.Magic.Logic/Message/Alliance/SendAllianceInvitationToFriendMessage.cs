namespace Supercell.Magic.Logic.Message.Alliance
{
    using Supercell.Magic.Titan.Math;
    using Supercell.Magic.Titan.Message;

    public sealed class SendAllianceInvitationToFriendMessage : PiranhaMessage
    {
        public const int MESSAGE_TYPE = 19576;

        private LogicLong m_avatarId;
        private string m_facebookId;
        private string m_gameCenterId;
        private string m_openId;

        public SendAllianceInvitationToFriendMessage() : base(0) { }

        public override void Decode()
        {
            base.Decode();
            this.m_avatarId = this.m_stream.ReadLong();
            this.m_facebookId = this.m_stream.ReadString(900000);
            this.m_gameCenterId = this.m_stream.ReadString(900000);
            this.m_openId = this.m_stream.ReadString(900000);
        }

        public override void Encode()
        {
            base.Encode();
            this.m_stream.WriteLong(this.m_avatarId);
            this.m_stream.WriteString(this.m_facebookId);
            this.m_stream.WriteString(this.m_gameCenterId);
            this.m_stream.WriteString(this.m_openId);
        }

        public override short GetMessageType() => MESSAGE_TYPE;

        public override int GetServiceNodeType() => 26;

        public LogicLong GetAvatarId() => this.m_avatarId;
        public void SetAvatarId(LogicLong value) => this.m_avatarId = value;
        public string GetFacebookId() => this.m_facebookId;
        public void SetFacebookId(string value) => this.m_facebookId = value;
        public string GetGameCenterId() => this.m_gameCenterId;
        public void SetGameCenterId(string value) => this.m_gameCenterId = value;
        public string GetOpenId() => this.m_openId;
        public void SetOpenId(string value) => this.m_openId = value;
    }
}
