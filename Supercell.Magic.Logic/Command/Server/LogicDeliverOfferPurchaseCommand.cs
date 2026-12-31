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

            this.m_transactionId = stream.ReadString(1024);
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

            this.m_billingPackageData = (LogicBillingPackageData) ByteStreamHelper.ReadDataReference(stream, LogicDataType.BILLING_PACKAGE);
            this.m_offerId = stream.ReadVInt();
        }

        public override void Encode(ChecksumEncoder encoder)
        {
            base.Encode(encoder);
            encoder.WriteString(this.m_transactionId);
            encoder.WriteBoolean(this.m_deliverableBundle != null);
            this.m_deliverableBundle?.Encode(encoder);
            ByteStreamHelper.WriteDataReference(encoder, this.m_billingPackageData);
            encoder.WriteVInt(this.m_offerId);
        }

        public override int Execute(LogicLevel level)
        {
            if (level == null || level.GetState() != 1)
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

            LogicDeliveryResult result = new LogicDeliveryResult();
            if (this.m_deliverableBundle != null)
            {
                LogicDeliveryHelper.Deliver(level, this.m_deliverableBundle, result);
            }

            result.SetBillingPackage(this.m_billingPackageData);
            LogicOffer offer = level.GetOfferManager().GetOffer(this.m_offerId);

            if (offer != null)
            {
                offer.SetState(4);
            }

            level.GetOfferManager().RefreshStatus();
            if (offer != null)
                level.GetOfferManager().ApplyChainPurchase(offer);
            level.GetGameListener().OfferPurchaseDelivered(this.m_offerId, result, this.m_transactionId);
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