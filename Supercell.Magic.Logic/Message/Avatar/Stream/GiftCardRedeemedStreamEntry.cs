using Supercell.Magic.Logic.Offer;
using Supercell.Magic.Titan.DataStream;

namespace Supercell.Magic.Logic.Message.Avatar.Stream
{
	public class GiftCardRedeemedStreamEntry : AvatarStreamEntry
	{
		private int i_value48;
		private LogicDeliverableBundle m_value56;

		public GiftCardRedeemedStreamEntry()
		{
			m_value56 = new LogicDeliverableBundle();
		}

		public override void Decode(ByteStream stream)
		{
			i_value48 = stream.ReadInt();

			m_value56 = new LogicDeliverableBundle();
			m_value56.Decode(stream);

			base.Decode(stream);
		}

		public override void Encode(ChecksumEncoder encoder)
		{
			encoder.WriteInt(i_value48);
			m_value56.Encode(encoder);
			base.Encode(encoder);
		}

		public override void Destruct()
		{
			base.Destruct();

			i_value48 = 0;
			m_value56 = new LogicDeliverableBundle();
		}

		public override AvatarStreamEntryType GetStreamEntryType()
		{
			return AvatarStreamEntryType.GIFT_CARD_REDEEMED;
		}
	}
}