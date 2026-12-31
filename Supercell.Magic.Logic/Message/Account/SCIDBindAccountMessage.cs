namespace Supercell.Magic.Logic.Message.Account
{
    using Supercell.Magic.Titan.Message;

    public sealed class SCIDBindAccountMessage : PiranhaMessage
    {
        public const int MESSAGE_TYPE = 10636;

        private byte[] m_bindToken;
        private byte[] m_supercellIdToken;

        public SCIDBindAccountMessage() : base(0) { }

        public override int GetMessageType() => MESSAGE_TYPE;

        public override int GetServiceNodeType() => 1;

        public byte[] GetBindToken() => this.m_bindToken;

        public void SetBindToken(byte[] value) => this.m_bindToken = value;

        public byte[] GetSupercellIdToken() => this.m_supercellIdToken;

        public void SetSupercellIdToken(byte[] value) => this.m_supercellIdToken = value;

        public override void Decode()
        {
            base.Decode();
            this.m_bindToken = this.m_stream.ReadBytes(this.m_stream.ReadBytesLength(), 900000);
            this.m_supercellIdToken = this.m_stream.ReadBytes(this.m_stream.ReadBytesLength(), 900000);
        }

        public override void Encode()
        {
            base.Encode();
            this.m_stream.WriteBytes(this.m_bindToken, this.m_bindToken?.Length ?? -1);
            this.m_stream.WriteBytes(this.m_supercellIdToken, this.m_supercellIdToken?.Length ?? -1);
        }
    }
}
