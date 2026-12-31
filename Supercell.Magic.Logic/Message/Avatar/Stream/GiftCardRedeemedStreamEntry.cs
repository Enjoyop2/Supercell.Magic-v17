namespace Supercell.Magic.Logic.Message.Avatar.Stream
{
    using Supercell.Magic.Logic.Offer;
    using Supercell.Magic.Titan.DataStream;

    public class GiftCardRedeemedStreamEntry : AvatarStreamEntry
    {
        private int m_value48;
        private LogicDeliverableBundle m_deliverableBundle;

        public GiftCardRedeemedStreamEntry()
        {
            this.m_deliverableBundle = new LogicDeliverableBundle();
        }

        public override void Decode(ByteStream stream)
        {
            this.m_value48 = stream.ReadInt();

            this.m_deliverableBundle = new LogicDeliverableBundle();
            this.m_deliverableBundle.Decode(stream);

            base.Decode(stream);
        }

        public override void Encode(ChecksumEncoder encoder)
        {
            encoder.WriteInt(this.m_value48);
            this.m_deliverableBundle.Encode(encoder);
            base.Encode(encoder);
        }

        public override void Destruct()
        {
            base.Destruct();

            this.m_value48 = 0;
            this.m_deliverableBundle = new LogicDeliverableBundle();
        }

        public override AvatarStreamEntryType GetStreamEntryType()
        {
            return AvatarStreamEntryType.GIFT_CARD_REDEEMED;
        }
    }
}
