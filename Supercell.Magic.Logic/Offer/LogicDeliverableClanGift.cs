using Supercell.Magic.Logic.Avatar;
using Supercell.Magic.Logic.Helper;
using Supercell.Magic.Logic.Level;
using Supercell.Magic.Titan.DataStream;
using Supercell.Magic.Titan.Json;

namespace Supercell.Magic.Logic.Offer
{
	public class LogicDeliverableClanGift : LogicDeliverableBundle
	{
		private int m_giftLimit;

		public override void Destruct()
		{
			base.Destruct();
		}

		public override void Decode(ByteStream stream)
		{
			base.Decode(stream);
			m_giftLimit = stream.ReadVInt();
		}

		public override void Encode(ChecksumEncoder encoder)
		{
			base.Encode(encoder);
			encoder.WriteVInt(m_giftLimit);
		}

		public override void WriteToJSON(LogicJSONObject jsonObject)
		{
			base.WriteToJSON(jsonObject);
			jsonObject.Put("giftLimit", new LogicJSONNumber(m_giftLimit));
		}

		public override void ReadFromJSON(LogicJSONObject jsonObject)
		{
			base.ReadFromJSON(jsonObject);
			m_giftLimit = LogicJSONHelper.GetInt(jsonObject, "giftLimit");
		}

		public override int GetDeliverableType()
		{
			return 6;
		}

		public override bool Deliver(LogicLevel level)
		{
			if (!IsRevoke())
			{
				level.GetHomeOwnerAvatar().GetChangeListener().DeliverableAllianceGift(this);
			}

			return true;
		}

		public override bool IsAvailable(LogicLevel level, int count)
		{
			return level.GetHomeOwnerAvatar().IsInAlliance();
		}

		public override LogicDeliverable Clone()
		{
			LogicDeliverableClanGift clanGift = (LogicDeliverableClanGift)base.Clone();
			clanGift.m_giftLimit = m_giftLimit;
			return clanGift;
		}

		public override LogicDeliverable CloneFinal(LogicClientAvatar avatar)
		{
			LogicDeliverableClanGift clanGift = (LogicDeliverableClanGift)base.CloneFinal(avatar);
			clanGift.m_giftLimit = m_giftLimit;
			return clanGift;
		}

		public int GetGiftLimit()
		{
			return m_giftLimit;
		}

		public void SetGiftLimit(int value)
		{
			m_giftLimit = value;
		}
	}
}