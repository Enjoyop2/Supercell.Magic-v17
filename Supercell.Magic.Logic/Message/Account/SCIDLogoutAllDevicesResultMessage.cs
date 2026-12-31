namespace Supercell.Magic.Logic.Message.Account
{
    using Supercell.Magic.Titan.Message;

    public sealed class SCIDLogoutAllDevicesResultMessage : PiranhaMessage
    {
        public const int MESSAGE_TYPE = 23067;

        private int m_resultCode = -1;

        public SCIDLogoutAllDevicesResultMessage() : base(0) { }

        public override int GetMessageType() => MESSAGE_TYPE;

        public override int GetServiceNodeType() => 1;

        public int GetResultCode() => this.m_resultCode;

        public void SetResultCode(int value) => this.m_resultCode = value;

        public override void Decode()
        {
            base.Decode();
            this.m_resultCode = this.m_stream.ReadVInt();
        }

        public override void Encode()
        {
            base.Encode();
            this.m_stream.WriteVInt(this.m_resultCode);
        }
    }
}
