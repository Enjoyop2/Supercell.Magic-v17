using Supercell.Magic.Logic.Data;
using Supercell.Magic.Logic.Helper;
using Supercell.Magic.Logic.Level;
using Supercell.Magic.Titan.DataStream;
using Supercell.Magic.Titan.Json;

namespace Supercell.Magic.Logic.Offer
{
	/// <summary>v17.360.13 LogicDeliverableRandomRewardBox: treasure boxes that are drawn from a pool.</summary>
	public class LogicDeliverableRandomRewardBox : LogicDeliverable
	{
		private LogicRandomRewardBoxData m_boxData;
		private string m_poolId = "CommonPool";

		private int i_amount;
		private int i_source;
		private int i_calendarEventId;
		private int i_calendarEventVariantId;
		private int i_coi;

		public override void Decode(ByteStream stream)
		{
			base.Decode(stream);

			i_calendarEventVariantId = stream.ReadVInt();
			i_source = stream.ReadVInt();
			i_coi = stream.ReadVInt();
			i_calendarEventId = stream.ReadVInt();
			m_boxData = (LogicRandomRewardBoxData)ByteStreamHelper.ReadDataReference(stream, LogicDataType.RANDOM_REWARD_BOX);
			i_amount = stream.ReadVInt();
			m_poolId = stream.ReadStringReference(1024);
		}

		public override void Encode(ChecksumEncoder encoder)
		{
			base.Encode(encoder);

			encoder.WriteVInt(i_calendarEventVariantId);
			encoder.WriteVInt(i_source);
			encoder.WriteVInt(i_coi);
			encoder.WriteVInt(i_calendarEventId);
			ByteStreamHelper.WriteDataReference(encoder, m_boxData);
			encoder.WriteVInt(i_amount);
			encoder.WriteStringReference(m_poolId);
		}

		public override void WriteToJSON(LogicJSONObject jsonObject)
		{
			base.WriteToJSON(jsonObject);

			jsonObject.Put("poolId", new LogicJSONString(m_poolId));
			jsonObject.Put("amount", new LogicJSONNumber(i_amount));
			jsonObject.Put("ceid", new LogicJSONNumber(i_calendarEventId));
			jsonObject.Put("cevid", new LogicJSONNumber(i_calendarEventVariantId));
			jsonObject.Put("coi", new LogicJSONNumber(i_coi));
			jsonObject.Put("source", new LogicJSONNumber(i_source));
		}

		public override void ReadFromJSON(LogicJSONObject jsonObject)
		{
			base.ReadFromJSON(jsonObject);

			m_poolId = LogicJSONHelper.GetString(jsonObject, "poolId", "CommonPool", false);
			i_amount = LogicJSONHelper.GetInt(jsonObject, "amount", 0);
			i_calendarEventId = LogicJSONHelper.GetInt(jsonObject, "ceid", 0);
			i_calendarEventVariantId = LogicJSONHelper.GetInt(jsonObject, "cevid", 0);
			i_coi = LogicJSONHelper.GetInt(jsonObject, "coi", 0);
			i_source = LogicJSONHelper.GetInt(jsonObject, "source", 0);
		}

		public override int GetDeliverableType()
		{
			return 20;
		}

		public override bool Deliver(LogicLevel level)
		{
			level.GetRewardBoxManager().GiveBox(m_poolId, i_amount, i_calendarEventId, i_calendarEventVariantId, i_coi, i_source);
			return true;
		}

		public override LogicData GetData()
		{
			return m_boxData;
		}

		public string GetPoolId()
		{
			return m_poolId;
		}

		public int GetAmount()
		{
			return i_amount;
		}
	}
}