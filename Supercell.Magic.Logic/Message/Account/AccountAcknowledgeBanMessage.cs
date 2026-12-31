namespace Supercell.Magic.Logic.Message.Account
{
    using Supercell.Magic.Titan.Message;

    public sealed class AccountAcknowledgeBanMessage : PiranhaMessage
    {
        public const int MESSAGE_TYPE = 18073;

        private int m_banId;

        public AccountAcknowledgeBanMessage() : base(0) { }

        public override int GetMessageType() => MESSAGE_TYPE;

        public override int GetServiceNodeType() => 1;

        public int GetBanId() => this.m_banId;

        public void SetBanId(int value) => this.m_banId = value;

        public override void Decode()
        {
            base.Decode();
            this.m_banId = this.m_stream.ReadInt();
        }

        public override void Encode()
        {
            base.Encode();
            this.m_stream.WriteInt(this.m_banId);
        }
    }
}
