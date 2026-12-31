namespace Supercell.Magic.Logic.Message.Account
{
    using Supercell.Magic.Titan.Message;

    public sealed class TokenMessage : PiranhaMessage
    {
        public const int MESSAGE_TYPE = 22853;

        private int m_value164;
        private string m_token = string.Empty;
        private int m_tokenRefreshSeconds;

        public TokenMessage() : base(0) { }

        public override int GetMessageType() => MESSAGE_TYPE;

        public override int GetServiceNodeType() => 1;

        public int GetValue164() => this.m_value164;

        public void SetValue164(int value) => this.m_value164 = value;

        public string GetToken() => this.m_token;

        public void SetToken(string value) => this.m_token = value;

        public int GetTokenRefreshSeconds() => this.m_tokenRefreshSeconds;

        public void SetTokenRefreshSeconds(int value) => this.m_tokenRefreshSeconds = value;

        public override void Decode()
        {
            base.Decode();
            this.m_value164 = this.m_stream.ReadVInt();
            this.m_token = this.m_stream.ReadString(900000) ?? string.Empty;
            this.m_tokenRefreshSeconds = this.m_stream.ReadVInt();
        }

        public override void Encode()
        {
            base.Encode();
            this.m_stream.WriteVInt(this.m_value164);
            this.m_stream.WriteString(this.m_token);
            this.m_stream.WriteVInt(this.m_tokenRefreshSeconds);
        }
    }
}
