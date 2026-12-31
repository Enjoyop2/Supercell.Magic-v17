namespace Supercell.Magic.Logic.Command.Server
{
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Logic.Offer;
    using Supercell.Magic.Titan.DataStream;
    using Supercell.Magic.Titan.Debug;

    public class LogicOfferStateUpdatedCommand : LogicServerCommand
    {
        private int m_offerState;
        private int m_offerId;

        public void SetOfferId(int value) => this.m_offerId = value;
        public void SetOfferState(int value) => this.m_offerState = value;

        public override void Destruct()
        {
            base.Destruct();
        }

        public override void Decode(ByteStream stream)
        {
            base.Decode(stream);
            this.m_offerState = stream.ReadVInt();
            this.m_offerId = stream.ReadVInt();
        }

        public override void Encode(ChecksumEncoder encoder)
        {
            base.Encode(encoder);
            encoder.WriteVInt(this.m_offerState);
            encoder.WriteVInt(this.m_offerId);
        }

        public override int Execute(LogicLevel level)
        {
            LogicOffer offer = level.GetOfferManager().GetOffer(this.m_offerId);

            if (offer != null)
            {
                offer.SetState(this.m_offerState);
                offer.RefreshStatus();
                level.GetGameListener().OfferStateUpdated(offer);
                return 0;
            }

            Debugger.Warning(string.Format("Offer not found when updating offer state for id: {0} to state: {1}", this.m_offerId, this.m_offerState));
            return -2;
        }

        public override LogicCommandType GetCommandType()
        {
            return LogicCommandType.OFFER_STATE_UPDATED;
        }
    }
}