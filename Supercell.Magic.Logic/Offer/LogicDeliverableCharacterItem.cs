using Supercell.Magic.Logic.Data;
using Supercell.Magic.Logic.Helper;
using Supercell.Magic.Logic.Level;
using Supercell.Magic.Titan.DataStream;
using Supercell.Magic.Titan.Json;

namespace Supercell.Magic.Logic.Offer
{
	/// <summary>v17.360.13 LogicDeliverableCharacterItem: a piece of hero equipment.</summary>
	public class LogicDeliverableCharacterItem : LogicDeliverable
	{
		private LogicCharacterItemData m_characterItemData;

		public override void Decode(ByteStream stream)
		{
			base.Decode(stream);
			m_characterItemData = (LogicCharacterItemData)ByteStreamHelper.ReadDataReference(stream, LogicDataType.CHARACTER_ITEM);
		}

		public override void Encode(ChecksumEncoder encoder)
		{
			base.Encode(encoder);
			ByteStreamHelper.WriteDataReference(encoder, m_characterItemData);
		}

		public override void WriteToJSON(LogicJSONObject jsonObject)
		{
			base.WriteToJSON(jsonObject);
			LogicJSONHelper.SetLogicData(jsonObject, "characterItem", m_characterItemData);
		}

		public override void ReadFromJSON(LogicJSONObject jsonObject)
		{
			base.ReadFromJSON(jsonObject);
			m_characterItemData = (LogicCharacterItemData)LogicJSONHelper.GetLogicData(jsonObject, "characterItem");
		}

		public override int GetDeliverableType()
		{
			return 15;
		}

		public override bool Deliver(LogicLevel level)
		{
			if (IsRevoke())
			{
				return LogicRevokeHelper.RevokeCharacterItem(level, m_characterItemData);
			}

			return level.GetHomeOwnerAvatar().CommodityCountChangeHelper(0, m_characterItemData, 1) > 0;
		}

		public override bool CanBeDeliver(LogicLevel level, bool checkLimits)
		{
			return IsAvailable(level, 0);
		}

		public override bool IsAvailable(LogicLevel level, int count)
		{
			return m_characterItemData.IsClaimable() && !level.GetPlayerAvatar().IsCharacterItemClaimed(m_characterItemData);
		}

		public override LogicData GetData()
		{
			return m_characterItemData;
		}

		public LogicCharacterItemData GetCharacterItemData()
		{
			return m_characterItemData;
		}

		public void SetCharacterItemData(LogicCharacterItemData data)
		{
			m_characterItemData = data;
		}
	}
}