namespace Supercell.Magic.Logic.Command.Home
{
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Logic.Offer;
    using Supercell.Magic.Titan.DataStream;

    /// <summary>The player pressed the buy button. The purchase goes on when the server answers.</summary>
    public sealed class LogicStartOfferPurchaseCommand : LogicCommand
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
            return LogicCommandType.START_OFFER_PURCHASE;
        }

        public override void Destruct()
        {
            base.Destruct();
        }

        public override int Execute(LogicLevel level)
        {
            return LogicStartOfferPurchaseCommand.StartPurchase(level, this.m_offerUid, false);
        }

        /// <param name="scid">The player pays in the web store.</param>
        public static int StartPurchase(LogicLevel level, int offerUid, bool scid)
        {
            // v17.360.13 LogicStartOfferPurchaseCommand::startPurchase (0x100921954)
            if (level == null)
            {
                return -1;
            }

            if (level.GetState() != 1)
            {
                return -2;
            }

            LogicOffer offer = level.GetOfferManager().GetOffer(offerUid);

            if (offer == null || !scid && !offer.IsAvailable() || offer.GetState() != 0 && offer.GetState() != 5)
            {
                return -3;
            }

            // The web store sells these. Only passes are for sale in both places.
            if (scid)
            {
                if (offer.ContainsPass())
                {
                    return -5;
                }
            }
            else if (offer.IsChronosOffer() && offer.IsScidExclusiveOffer() && !offer.ContainsPass())
            {
                return -4;
            }

            offer.SetState(1);
            return 0;
        }
    }
}
