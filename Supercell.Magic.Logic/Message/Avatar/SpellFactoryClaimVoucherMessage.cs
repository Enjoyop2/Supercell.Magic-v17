namespace Supercell.Magic.Logic.Message.Avatar
{
    using Supercell.Magic.Titan.Message;

    public sealed class SpellFactoryClaimVoucherMessage : PiranhaMessage
    {
        public const int MESSAGE_TYPE = 18338;

        private string m_voucher = string.Empty;

        public SpellFactoryClaimVoucherMessage() : base(0) { }

        public override int GetMessageType() => MESSAGE_TYPE;

        public override int GetServiceNodeType() => 9;

        public string GetVoucher() => this.m_voucher;

        public void SetVoucher(string value) => this.m_voucher = value;

        public override void Decode()
        {
            base.Decode();
            this.m_voucher = this.m_stream.ReadStringReference(2048) ?? string.Empty;
        }

        public override void Encode()
        {
            base.Encode();
            this.m_stream.WriteStringReference(this.m_voucher);
        }
    }
}
