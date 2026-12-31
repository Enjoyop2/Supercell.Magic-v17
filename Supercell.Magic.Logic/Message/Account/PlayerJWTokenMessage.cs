namespace Supercell.Magic.Logic.Message.Account
{
    using Supercell.Magic.Titan.Message;

    public sealed class PlayerJWTokenMessage : PiranhaMessage
    {
        public const int MESSAGE_TYPE = 25142;

        private string m_token = string.Empty;
        private long m_expireTime;

        public PlayerJWTokenMessage() : base(0) { }

        public override int GetMessageType() => MESSAGE_TYPE;

        public override int GetServiceNodeType() => 9;

        public string GetToken() => this.m_token;

        public void SetToken(string value) => this.m_token = value;

        public long GetExpireTime() => this.m_expireTime;

        public void SetExpireTime(long value) => this.m_expireTime = value;

        public override void Decode()
        {
            base.Decode();
            this.m_token = this.m_stream.ReadString(900000) ?? string.Empty;
            this.m_expireTime = this.m_stream.ReadLongLong();
        }

        public override void Encode()
        {
            base.Encode();
            this.m_stream.WriteString(this.m_token);
            this.m_stream.WriteLongLong(this.m_expireTime);
        }
    }
}
