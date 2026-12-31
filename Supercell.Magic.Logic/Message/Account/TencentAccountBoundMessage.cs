namespace Supercell.Magic.Logic.Message.Account
{
    using Supercell.Magic.Titan.Message;

    public sealed class TencentAccountBoundMessage : PiranhaMessage
    {
        public const int MESSAGE_TYPE = 21176;

        private int m_resultCode = -1;

        public TencentAccountBoundMessage() : base(0) { }

        public override int GetMessageType() => MESSAGE_TYPE;

        public override int GetServiceNodeType() => 10;

        public int GetResultCode() => this.m_resultCode;

        public void SetResultCode(int value) => this.m_resultCode = value;

        public override void Decode()
        {
            base.Decode();
            this.m_resultCode = this.m_stream.ReadInt();
        }

        public override void Encode()
        {
            base.Encode();
            this.m_stream.WriteInt(this.m_resultCode);
        }
    }
}
