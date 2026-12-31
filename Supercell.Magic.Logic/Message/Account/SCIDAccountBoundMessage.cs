namespace Supercell.Magic.Logic.Message.Account
{
    using Supercell.Magic.Titan.Message;

    public sealed class SCIDAccountBoundMessage : PiranhaMessage
    {
        public const int MESSAGE_TYPE = 25165;

        private int m_resultCode = -1;
        private byte[] m_supercellIdToken;

        public SCIDAccountBoundMessage() : base(0) { }

        public override int GetMessageType() => MESSAGE_TYPE;

        public override int GetServiceNodeType() => 10;

        public int GetResultCode() => this.m_resultCode;

        public void SetResultCode(int value) => this.m_resultCode = value;

        public byte[] GetSupercellIdToken() => this.m_supercellIdToken;

        public void SetSupercellIdToken(byte[] value) => this.m_supercellIdToken = value;

        public override void Decode()
        {
            base.Decode();
            this.m_resultCode = this.m_stream.ReadInt();
            this.m_supercellIdToken = this.m_stream.ReadBytes(this.m_stream.ReadBytesLength(), 900000);
        }

        public override void Encode()
        {
            base.Encode();
            this.m_stream.WriteInt(this.m_resultCode);
            this.m_stream.WriteBytes(this.m_supercellIdToken, this.m_supercellIdToken?.Length ?? -1);
        }
    }
}
