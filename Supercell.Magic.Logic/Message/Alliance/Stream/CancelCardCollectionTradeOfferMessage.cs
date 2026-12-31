namespace Supercell.Magic.Logic.Message.Alliance.Stream
{
    using Supercell.Magic.Titan.Message;

    public sealed class CancelCardCollectionTradeOfferMessage : PiranhaMessage
    {
        public const int MESSAGE_TYPE = 19381;

        private long m_tradeId;

        public CancelCardCollectionTradeOfferMessage() : base(0) { }

        public override int GetMessageType() => MESSAGE_TYPE;

        public override int GetServiceNodeType() => 11;

        public long GetTradeId() => this.m_tradeId;

        public void SetTradeId(long value) => this.m_tradeId = value;

        public override void Decode()
        {
            base.Decode();
            this.m_tradeId = this.m_stream.ReadVLong();
        }

        public override void Encode()
        {
            base.Encode();
            this.m_stream.WriteVLong(this.m_tradeId);
        }
    }
}
