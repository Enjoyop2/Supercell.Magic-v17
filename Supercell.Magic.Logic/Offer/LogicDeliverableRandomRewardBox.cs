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

		private int m_amount;
		private int m_source;
		private int m_calendarEventId;
		private int m_calendarEventVariantId;
		private int m_coi;

		public override void Decode(ByteStream stream)
		{
			base.Decode(stream);

			m_calendarEventVariantId = stream.ReadVInt();
			m_source = stream.ReadVInt();
			m_coi = stream.ReadVInt();
			m_calendarEventId = stream.ReadVInt();
			m_boxData = (LogicRandomRewardBoxData)ByteStreamHelper.ReadDataReference(stream, LogicDataType.RANDOM_REWARD_BOX);
			m_amount = stream.ReadVInt();
			m_poolId = stream.ReadStringReference(1024);
		}

		public override void Encode(ChecksumEncoder encoder)
		{
			base.Encode(encoder);

			encoder.WriteVInt(m_calendarEventVariantId);
			encoder.WriteVInt(m_source);
			encoder.WriteVInt(m_coi);
			encoder.WriteVInt(m_calendarEventId);
			ByteStreamHelper.WriteDataReference(encoder, m_boxData);
			encoder.WriteVInt(m_amount);
			encoder.WriteStringReference(m_poolId);
		}

		public override void WriteToJSON(LogicJSONObject jsonObject)
		{
			base.WriteToJSON(jsonObject);

			jsonObject.Put("poolId", new LogicJSONString(m_poolId));
			jsonObject.Put("amount", new LogicJSONNumber(m_amount));
			jsonObject.Put("ceid", new LogicJSONNumber(m_calendarEventId));
			jsonObject.Put("cevid", new LogicJSONNumber(m_calendarEventVariantId));
			jsonObject.Put("coi", new LogicJSONNumber(m_coi));
			jsonObject.Put("source", new LogicJSONNumber(m_source));
		}

		public override void ReadFromJSON(LogicJSONObject jsonObject)
		{
			base.ReadFromJSON(jsonObject);

			m_poolId = LogicJSONHelper.GetString(jsonObject, "poolId", "CommonPool", false);
			m_amount = LogicJSONHelper.GetInt(jsonObject, "amount", 0);
			m_calendarEventId = LogicJSONHelper.GetInt(jsonObject, "ceid", 0);
			m_calendarEventVariantId = LogicJSONHelper.GetInt(jsonObject, "cevid", 0);
			m_coi = LogicJSONHelper.GetInt(jsonObject, "coi", 0);
			m_source = LogicJSONHelper.GetInt(jsonObject, "source", 0);
		}

		public override int GetDeliverableType()
		{
			return 20;
		}

		public override bool Deliver(LogicLevel level)
		{
			level.GetRewardBoxManager().GiveBox(m_poolId, m_amount, m_calendarEventId, m_calendarEventVariantId, m_coi, m_source);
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
			return m_amount;
		}
	}
}