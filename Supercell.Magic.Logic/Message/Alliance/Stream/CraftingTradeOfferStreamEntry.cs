namespace Supercell.Magic.Logic.Message.Alliance.Stream
{
    using Supercell.Magic.Titan.DataStream;

    public sealed class CraftingTradeOfferStreamEntry : StreamEntry
    {
        private int m_sourceItemId = -1;
        private int m_targetItemId = -1;
        private long m_value104;

        public override void Decode(ByteStream stream)
        {
            base.Decode(stream);
            this.m_sourceItemId = stream.ReadVInt();
            this.m_targetItemId = stream.ReadVInt();
            this.m_value104 = stream.ReadLongLong();
        }

        public override void Encode(ChecksumEncoder encoder)
        {
            base.Encode(encoder);
            encoder.WriteVInt(this.m_sourceItemId);
            encoder.WriteVInt(this.m_targetItemId);
            encoder.WriteLongLong(this.m_value104);
        }

        public int GetSourceItemId() => this.m_sourceItemId;
        public void SetSourceItemId(int value) => this.m_sourceItemId = value;
        public int GetTargetItemId() => this.m_targetItemId;
        public void SetTargetItemId(int value) => this.m_targetItemId = value;
        public long GetValue104() => this.m_value104;
        public void SetValue104(long value) => this.m_value104 = value;

        public override StreamEntryType GetStreamEntryType() => StreamEntryType.CRAFTING_TRADE_OFFER;
    }
}
