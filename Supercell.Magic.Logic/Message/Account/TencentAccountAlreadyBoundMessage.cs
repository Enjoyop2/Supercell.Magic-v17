namespace Supercell.Magic.Logic.Message.Account
{
    using Supercell.Magic.Logic.Avatar;
    using Supercell.Magic.Titan.Math;
    using Supercell.Magic.Titan.Message;

    public sealed class TencentAccountAlreadyBoundMessage : PiranhaMessage
    {
        public const int MESSAGE_TYPE = 23966;

        private string m_openId;
        private LogicLong m_accountId;
        private string m_passToken;
        private LogicClientAvatar m_avatar;

        public TencentAccountAlreadyBoundMessage() : base(0) { }

        public override int GetMessageType() => MESSAGE_TYPE;

        public override int GetServiceNodeType() => 1;

        public string GetOpenId() => this.m_openId;
        public void SetOpenId(string value) => this.m_openId = value;

        public LogicLong GetAccountId() => this.m_accountId;
        public void SetAccountId(LogicLong value) => this.m_accountId = value;

        public string GetPassToken() => this.m_passToken;
        public void SetPassToken(string value) => this.m_passToken = value;

        public LogicClientAvatar GetAvatar() => this.m_avatar;
        public void SetAvatar(LogicClientAvatar value) => this.m_avatar = value;

        public override void Decode()
        {
            base.Decode();
            this.m_openId = this.m_stream.ReadString(900000);
            this.m_accountId = this.m_stream.ReadBoolean() ? this.m_stream.ReadLong() : null;
            this.m_passToken = this.m_stream.ReadString(900000);
            this.m_avatar = new LogicClientAvatar();
            this.m_avatar.Decode(this.m_stream);
        }

        public override void Encode()
        {
            base.Encode();
            this.m_stream.WriteString(this.m_openId);
            this.m_stream.WriteBoolean(this.m_accountId != null);
            if (this.m_accountId != null)
                this.m_stream.WriteLong(this.m_accountId);
            this.m_stream.WriteString(this.m_passToken);
            this.m_avatar.Encode(this.m_stream);
        }
    }
}
