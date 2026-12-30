using Supercell.Magic.Logic.Avatar;
using Supercell.Magic.Logic.Data;
using Supercell.Magic.Logic.Helper;
using Supercell.Magic.Logic.Level;
using Supercell.Magic.Logic.Offer;
using Supercell.Magic.Titan.DataStream;

namespace Supercell.Magic.Logic.Command.Server
{
	public class LogicDeliverOfferPurchaseCommand : LogicServerCommand
	{
		private int i_offerId;
		private string s_transactionId;

		private LogicDeliverableBundle m_deliverableBundle;
		private LogicBillingPackageData m_billingPackageData;

		public string GetTransactionId() => s_transactionId;

		public override void Destruct()
		{
			base.Destruct();
		}

		public override void Decode(ByteStream stream)
		{
			base.Decode(stream);

			if (m_deliverableBundle != null)
			{
				m_deliverableBundle.Destruct();
				m_deliverableBundle = null;
			}

			if (stream.ReadBoolean())
			{
				m_deliverableBundle = new LogicDeliverableBundle();
				m_deliverableBundle.Decode(stream);
			}

			i_offerId = stream.ReadVInt();
			m_billingPackageData = (LogicBillingPackageData)ByteStreamHelper.ReadDataReference(stream, LogicDataType.BILLING_PACKAGE);
			s_transactionId = stream.ReadString(1024);
		}

		public override void Encode(ChecksumEncoder encoder)
		{
			base.Encode(encoder);
			encoder.WriteBoolean(m_deliverableBundle != null);
			m_deliverableBundle?.Encode(encoder);
			encoder.WriteVInt(i_offerId);
			ByteStreamHelper.WriteDataReference(encoder, m_billingPackageData);
			encoder.WriteString(s_transactionId);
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

			if (m_billingPackageData == null)
			{
				return -4;
			}

			if (m_deliverableBundle != null)
			{
				LogicDeliveryHelper.Deliver(level, m_deliverableBundle);
			}

			LogicOffer offer = level.GetOfferManager().GetOffer(i_offerId);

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
			i_offerId = offerId;
			s_transactionId = transactionId;
			m_deliverableBundle = deliverableBundle;
			m_billingPackageData = billingPackageData;
		}
	}
}