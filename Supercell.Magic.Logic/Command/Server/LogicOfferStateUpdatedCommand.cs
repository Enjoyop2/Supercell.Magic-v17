using Supercell.Magic.Logic.Level;
using Supercell.Magic.Logic.Offer;
using Supercell.Magic.Titan.DataStream;
using Supercell.Magic.Titan.Debug;

namespace Supercell.Magic.Logic.Command.Server
{
	public class LogicOfferStateUpdatedCommand : LogicServerCommand
	{
		private int m_offerState;
		private int m_offerId;

		public void SetOfferId(int value) => m_offerId = value;
		public void SetOfferState(int value) => m_offerState = value;

		public override void Destruct()
		{
			base.Destruct();
		}

		public override void Decode(ByteStream stream)
		{
			base.Decode(stream);
			m_offerState = stream.ReadVInt();
			m_offerId = stream.ReadVInt();
		}

		public override void Encode(ChecksumEncoder encoder)
		{
			base.Encode(encoder);
			encoder.WriteVInt(m_offerState);
			encoder.WriteVInt(m_offerId);
		}

		public override int Execute(LogicLevel level)
		{
			LogicOffer offer = level.GetOfferManager().GetOffer(m_offerId);

			if (offer != null)
			{
				offer.SetState(m_offerState);
				offer.RefreshStatus();
				return 0;
			}

			Debugger.Warning(string.Format("Offer not found when updating offer state for id: {0} to state: {1}", m_offerId, m_offerState));
			return -2;
		}

		public override LogicCommandType GetCommandType()
		{
			return LogicCommandType.OFFER_STATE_UPDATED;
		}
	}
}