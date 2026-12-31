namespace Supercell.Magic.Logic.Message.Avatar.Stream
{
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Logic.Helper;
    using Supercell.Magic.Logic.Offer;
    using Supercell.Magic.Titan.DataStream;

    public sealed class StarBonusDeliveryEntry : LogicDeliveryEntry
    {
        private StarBonusDeliveryData m_deliveryData;

        public StarBonusDeliveryEntry() : base(9) { }

        public override void Decode(ByteStream stream)
        {
            base.Decode(stream);
            this.m_deliveryData = null;
            if (stream.ReadBoolean())
            {
                this.m_deliveryData = new StarBonusDeliveryData();
                this.m_deliveryData.Decode(stream);
            }
        }

        public override void Encode(ChecksumEncoder encoder)
        {
            base.Encode(encoder);
            encoder.WriteBoolean(this.m_deliveryData != null);
            if (this.m_deliveryData != null)
            {
                this.m_deliveryData.Encode(encoder);
            }
        }

        public StarBonusDeliveryData GetDeliveryData() => this.m_deliveryData;
        public void SetDeliveryData(StarBonusDeliveryData value) => this.m_deliveryData = value;

        public override int GetDeliveryEntryType() => 10;

        public override bool Deliver(LogicLevel level, LogicDeliveryResult result)
        {
            if (this.m_deliveryData != null)
            {
                level.GetPlayerAvatar()?.DeliverStarBonus(this.m_deliveryData);
            }

            return true;
        }
    }
}
