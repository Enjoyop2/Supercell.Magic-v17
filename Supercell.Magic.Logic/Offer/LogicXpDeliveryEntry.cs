using Supercell.Magic.Logic.Helper;
using Supercell.Magic.Logic.Level;
using Supercell.Magic.Titan.DataStream;

namespace Supercell.Magic.Logic.Offer
{
	public sealed class LogicXpDeliveryEntry : LogicDeliveryEntry
	{
		private int m_amount;

		public override void Encode(ChecksumEncoder encoder)
		{
			base.Encode(encoder);
			encoder.WriteVInt(m_amount);
		}

		public override void Decode(ByteStream stream)
		{
			base.Decode(stream);
			m_amount = stream.ReadVInt();
		}

		public override int GetDeliveryEntryType()
		{
			return 4;
		}

		public override bool Deliver(LogicLevel level, LogicDeliveryResult result)
		{
			level.GetPlayerAvatar()?.XpGainHelper(m_amount);
			return true;
		}
	}
}