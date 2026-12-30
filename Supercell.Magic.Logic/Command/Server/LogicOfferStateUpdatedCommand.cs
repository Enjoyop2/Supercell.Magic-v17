using Supercell.Magic.Logic.Level;
using Supercell.Magic.Logic.Offer;
using Supercell.Magic.Titan.DataStream;
using Supercell.Magic.Titan.Debug;

namespace Supercell.Magic.Logic.Command.Server
{
	public class LogicOfferStateUpdatedCommand : LogicServerCommand
	{
		private int i_offerState;
		private int i_offerId;

		public void SetOfferId(int value) => i_offerId = value;
		public void SetOfferState(int value) => i_offerState = value;

		public override void Destruct()
		{
			base.Destruct();
		}

		public override void Decode(ByteStream stream)
		{
			base.Decode(stream);
			i_offerState = stream.ReadVInt();
			i_offerId = stream.ReadVInt();
		}

		public override void Encode(ChecksumEncoder encoder)
		{
			base.Encode(encoder);
			encoder.WriteVInt(i_offerState);
			encoder.WriteVInt(i_offerId);
		}

		public override int Execute(LogicLevel level)
		{
			LogicOffer offer = level.GetOfferManager().GetOffer(i_offerId);

			if (offer != null)
			{
				offer.SetState(i_offerState);
				offer.RefreshStatus();
				return 0;
			}

			Debugger.Warning(string.Format("Offer not found when updating offer state for id: {0} to state: {1}", i_offerId, i_offerState));
			return -2;
		}

		public override LogicCommandType GetCommandType()
		{
			return LogicCommandType.OFFER_STATE_UPDATED;
		}
	}
}