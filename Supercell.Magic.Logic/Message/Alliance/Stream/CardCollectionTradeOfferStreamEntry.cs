namespace Supercell.Magic.Logic.Message.Alliance.Stream
{
    using Supercell.Magic.Titan.DataStream;

    public sealed class CardCollectionTradeOfferStreamEntry : StreamEntry
    {
        private int m_sourceResourceId = -1;
        private int m_sourceCount;
        private int m_targetResourceId = -1;
        private int m_requestedCount;

        public override void Decode(ByteStream stream)
        {
            base.Decode(stream);
            this.m_sourceResourceId = stream.ReadVInt();
            this.m_sourceCount = stream.ReadVInt();
            this.m_targetResourceId = stream.ReadVInt();
            this.m_requestedCount = stream.ReadVInt();
        }

        public override void Encode(ChecksumEncoder encoder)
        {
            base.Encode(encoder);
            encoder.WriteVInt(this.m_sourceResourceId);
            encoder.WriteVInt(this.m_sourceCount);
            encoder.WriteVInt(this.m_targetResourceId);
            encoder.WriteVInt(this.m_requestedCount);
        }

        public int GetSourceResourceId() => this.m_sourceResourceId;
        public void SetSourceResourceId(int value) => this.m_sourceResourceId = value;
        public int GetSourceCount() => this.m_sourceCount;
        public void SetSourceCount(int value) => this.m_sourceCount = value;
        public int GetTargetResourceId() => this.m_targetResourceId;
        public void SetTargetResourceId(int value) => this.m_targetResourceId = value;
        public int GetRequestedCount() => this.m_requestedCount;
        public void SetRequestedCount(int value) => this.m_requestedCount = value;

        public override StreamEntryType GetStreamEntryType() => StreamEntryType.CARD_COLLECTION_TRADE_OFFER;
    }
}
