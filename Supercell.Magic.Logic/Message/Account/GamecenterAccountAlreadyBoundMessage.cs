namespace Supercell.Magic.Logic.Message.Account
{
    using Supercell.Magic.Logic.Avatar;
    using Supercell.Magic.Titan.Math;
    using Supercell.Magic.Titan.Message;

    public sealed class GamecenterAccountAlreadyBoundMessage : PiranhaMessage
    {
        public const int MESSAGE_TYPE = 22687;

        private string m_gamecenterId;
        private LogicLong m_accountId;
        private string m_passToken;
        private bool m_value184;
        private LogicClientAvatar m_avatar;
        private string m_value176;

        public GamecenterAccountAlreadyBoundMessage() : base(0) { }

        public override int GetMessageType() => MESSAGE_TYPE;

        public override int GetServiceNodeType() => 1;

        public string GetGamecenterId() => this.m_gamecenterId;
        public void SetGamecenterId(string value) => this.m_gamecenterId = value;

        public LogicLong GetAccountId() => this.m_accountId;
        public void SetAccountId(LogicLong value) => this.m_accountId = value;

        public string GetPassToken() => this.m_passToken;
        public void SetPassToken(string value) => this.m_passToken = value;

        public bool GetValue184() => this.m_value184;
        public void SetValue184(bool value) => this.m_value184 = value;

        public LogicClientAvatar GetAvatar() => this.m_avatar;
        public void SetAvatar(LogicClientAvatar value) => this.m_avatar = value;

        public string GetValue176() => this.m_value176;
        public void SetValue176(string value) => this.m_value176 = value;

        public override void Decode()
        {
            base.Decode();
            this.m_gamecenterId = this.m_stream.ReadString(900000);
            this.m_accountId = this.m_stream.ReadBoolean() ? this.m_stream.ReadLong() : null;
            this.m_passToken = this.m_stream.ReadString(900000);
            this.m_value184 = this.m_stream.ReadBoolean();
            this.m_avatar = new LogicClientAvatar();
            this.m_avatar.Decode(this.m_stream);
            this.m_value176 = this.m_stream.ReadString(900000);
        }

        public override void Encode()
        {
            base.Encode();
            this.m_stream.WriteString(this.m_gamecenterId);
            this.m_stream.WriteBoolean(this.m_accountId != null);
            if (this.m_accountId != null)
                this.m_stream.WriteLong(this.m_accountId);
            this.m_stream.WriteString(this.m_passToken);
            this.m_stream.WriteBoolean(this.m_value184);
            this.m_avatar.Encode(this.m_stream);
            this.m_stream.WriteString(this.m_value176);
        }
    }
}
