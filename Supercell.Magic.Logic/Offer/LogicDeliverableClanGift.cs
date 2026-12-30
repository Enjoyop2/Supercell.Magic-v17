using Supercell.Magic.Logic.Avatar;
using Supercell.Magic.Logic.Helper;
using Supercell.Magic.Logic.Level;
using Supercell.Magic.Titan.DataStream;
using Supercell.Magic.Titan.Json;

namespace Supercell.Magic.Logic.Offer
{
	public class LogicDeliverableClanGift : LogicDeliverableBundle
	{
		private int i_giftLimit;

		public override void Destruct()
		{
			base.Destruct();
		}

		public override void Decode(ByteStream stream)
		{
			base.Decode(stream);
			i_giftLimit = stream.ReadVInt();
		}

		public override void Encode(ChecksumEncoder encoder)
		{
			base.Encode(encoder);
			encoder.WriteVInt(i_giftLimit);
		}

		public override void WriteToJSON(LogicJSONObject jsonObject)
		{
			base.WriteToJSON(jsonObject);
			jsonObject.Put("giftLimit", new LogicJSONNumber(i_giftLimit));
		}

		public override void ReadFromJSON(LogicJSONObject jsonObject)
		{
			base.ReadFromJSON(jsonObject);
			i_giftLimit = LogicJSONHelper.GetInt(jsonObject, "giftLimit");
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
			clanGift.i_giftLimit = i_giftLimit;
			return clanGift;
		}

		public override LogicDeliverable CloneFinal(LogicClientAvatar avatar)
		{
			LogicDeliverableClanGift clanGift = (LogicDeliverableClanGift)base.CloneFinal(avatar);
			clanGift.i_giftLimit = i_giftLimit;
			return clanGift;
		}

		public int GetGiftLimit()
		{
			return i_giftLimit;
		}

		public void SetGiftLimit(int value)
		{
			i_giftLimit = value;
		}
	}
}