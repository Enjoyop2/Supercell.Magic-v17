namespace Supercell.Magic.Logic.Command.Server
{
    using Supercell.Magic.Logic.Avatar;
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.Helper;
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Logic.Offer;
    using Supercell.Magic.Titan.DataStream;

    public class LogicDeliverOfferPurchaseCommand : LogicServerCommand
    {
        private int m_offerId;
        private string m_transactionId;

        private LogicDeliverableBundle m_deliverableBundle;
        private LogicBillingPackageData m_billingPackageData;

        public string GetTransactionId() => this.m_transactionId;

        public override void Destruct()
        {
            base.Destruct();
        }

        public override void Decode(ByteStream stream)
        {
            base.Decode(stream);

            if (this.m_deliverableBundle != null)
            {
                this.m_deliverableBundle.Destruct();
                this.m_deliverableBundle = null;
            }

            if (stream.ReadBoolean())
            {
                this.m_deliverableBundle = new LogicDeliverableBundle();
                this.m_deliverableBundle.Decode(stream);
            }

            this.m_offerId = stream.ReadVInt();
            this.m_billingPackageData = (LogicBillingPackageData) ByteStreamHelper.ReadDataReference(stream, LogicDataType.BILLING_PACKAGE);
            this.m_transactionId = stream.ReadString(1024);
        }

        public override void Encode(ChecksumEncoder encoder)
        {
            base.Encode(encoder);
            encoder.WriteBoolean(this.m_deliverableBundle != null);
            this.m_deliverableBundle?.Encode(encoder);
            encoder.WriteVInt(this.m_offerId);
            ByteStreamHelper.WriteDataReference(encoder, this.m_billingPackageData);
            encoder.WriteString(this.m_transactionId);
        }

        public override int Execute(LogicLevel level)
        {
            if (level.GetGameMode().GetState() != 1)
            {
                return -1;
            }

            if (level.GetHomeOwnerAvatar() == null)
            {
                return -2;
            }

            if (this.m_billingPackageData == null)
            {
                return -4;
            }

            if (this.m_deliverableBundle != null)
            {
                LogicDeliveryHelper.Deliver(level, this.m_deliverableBundle);
            }

            LogicOffer offer = level.GetOfferManager().GetOffer(this.m_offerId);

            if (offer != null)
            {
                offer.SetState(4);
            }

            level.GetOfferManager().RefreshStatus();
            return 0;
        }

        public override LogicCommandType GetCommandType()
        {
            return LogicCommandType.DELIVER_OFFER_PURCHASE;
        }

        public void SetDatas(int offerId, string transactionId, LogicDeliverableBundle deliverableBundle, LogicBillingPackageData billingPackageData)
        {
            this.m_offerId = offerId;
            this.m_transactionId = transactionId;
            this.m_deliverableBundle = deliverableBundle;
            this.m_billingPackageData = billingPackageData;
        }
    }
}