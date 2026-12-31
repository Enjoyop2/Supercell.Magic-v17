namespace Supercell.Magic.Logic.Message.Account
{
    using Supercell.Magic.Titan.Message;

    public sealed class SCIDLogoutAllDevicesMessage : PiranhaMessage
    {
        public const int MESSAGE_TYPE = 11736;

        private byte[] m_supercellIdToken;

        public SCIDLogoutAllDevicesMessage() : base(0) { }

        public override int GetMessageType() => MESSAGE_TYPE;

        public override int GetServiceNodeType() => 1;

        public byte[] GetSupercellIdToken() => this.m_supercellIdToken;

        public void SetSupercellIdToken(byte[] value) => this.m_supercellIdToken = value;

        public override void Decode()
        {
            base.Decode();
            this.m_supercellIdToken = this.m_stream.ReadBytes(this.m_stream.ReadBytesLength(), 900000);
        }

        public override void Encode()
        {
            base.Encode();
            this.m_stream.WriteBytes(this.m_supercellIdToken, this.m_supercellIdToken?.Length ?? -1);
        }
    }
}
