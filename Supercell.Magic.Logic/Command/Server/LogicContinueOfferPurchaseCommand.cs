namespace Supercell.Magic.Logic.Command.Server
{
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Logic.Offer;
    using Supercell.Magic.Titan.DataStream;

    public class LogicContinueOfferPurchaseCommand : LogicServerCommand
    {
        private int m_offerId;

        public void SetOfferId(int value) => this.m_offerId = value;

        public override void Destruct()
        {
            base.Destruct();
        }

        public override void Decode(ByteStream stream)
        {
            base.Decode(stream);
            this.m_offerId = stream.ReadVInt();
        }

        public override void Encode(ChecksumEncoder encoder)
        {
            base.Encode(encoder);
            encoder.WriteVInt(this.m_offerId);
        }

        public override int Execute(LogicLevel level)
        {
            if (level != null && level.GetState() == 1)
            {
                LogicOffer offer = level.GetOfferManager().GetOffer(this.m_offerId);

                if (offer == null)
                {
                    return -3;
                }

                if (offer.GetState() == 1)
                {
                    offer.SetState(2);
                    level.GetGameListener().ContinueOfferPurchase(this.m_offerId);
                    return 0;
                }

                return -2;
            }

            return -1;
        }

        public override LogicCommandType GetCommandType()
        {
            return LogicCommandType.CONTINUE_OFFER_PURCHASE;
        }
    }
}