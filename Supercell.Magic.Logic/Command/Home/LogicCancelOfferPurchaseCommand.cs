namespace Supercell.Magic.Logic.Command.Home
{
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Logic.Offer;
    using Supercell.Magic.Titan.DataStream;

    public sealed class LogicCancelOfferPurchaseCommand : LogicCommand
    {
        private int m_offerUid;

        public override void Decode(ByteStream stream)
        {
            base.Decode(stream);
            this.m_offerUid = stream.ReadVInt();
        }

        public override void Encode(ChecksumEncoder encoder)
        {
            base.Encode(encoder);
            encoder.WriteVInt(this.m_offerUid);
        }

        public override LogicCommandType GetCommandType()
        {
            return LogicCommandType.CANCEL_OFFER_PURCHASE;
        }

        public override void Destruct()
        {
            base.Destruct();
        }

        public override int Execute(LogicLevel level)
        {
            if (level.GetState() != 1)
            {
                return -2;
            }

            LogicOffer offer = level.GetOfferManager().GetOffer(this.m_offerUid);

            if (offer == null)
            {
                return -3;
            }

            offer.SetState(0);
            return 0;
        }
    }
}
