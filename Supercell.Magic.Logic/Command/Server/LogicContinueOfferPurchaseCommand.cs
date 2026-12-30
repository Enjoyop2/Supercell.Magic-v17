using Supercell.Magic.Logic.Level;
using Supercell.Magic.Logic.Offer;
using Supercell.Magic.Titan.DataStream;

namespace Supercell.Magic.Logic.Command.Server
{
	public class LogicContinueOfferPurchaseCommand : LogicServerCommand
	{
		private int i_offerId;

		public void SetOfferId(int value) => i_offerId = value;

		public override void Destruct()
		{
			base.Destruct();
		}

		public override void Decode(ByteStream stream)
		{
			base.Decode(stream);
			i_offerId = stream.ReadVInt();
		}

		public override void Encode(ChecksumEncoder encoder)
		{
			base.Encode(encoder);
			encoder.WriteVInt(i_offerId);
		}

		public override int Execute(LogicLevel level)
		{
			if (level.GetState() == 1)
			{
				LogicOffer offer = level.GetOfferManager().GetOffer(i_offerId);

				if (offer == null)
				{
					return -3;
				}

				if (offer.GetState() == 1)
				{
					offer.SetState(2);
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