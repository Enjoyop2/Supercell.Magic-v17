using Supercell.Magic.Logic.Data;
using Supercell.Magic.Logic.Helper;
using Supercell.Magic.Logic.Level;
using Supercell.Magic.Titan.DataStream;
using Supercell.Magic.Titan.Json;

namespace Supercell.Magic.Logic.Offer
{
	/// <summary>v17.360.13 LogicDeliverableRewardBox: treasure boxes of one kind.</summary>
	public class LogicDeliverableRewardBox : LogicDeliverable
	{
		private LogicRandomRewardBoxData m_boxData;
		private string m_boxId = "";

		private int m_amount;
		private int m_source;
		private int m_calendarEventId;
		private int m_calendarEventVariantId;
		private int m_coi;

		public override void Decode(ByteStream stream)
		{
			base.Decode(stream);

			m_calendarEventId = stream.ReadVInt();
			m_source = stream.ReadVInt();
			m_coi = stream.ReadVInt();
			m_amount = stream.ReadVInt();
			m_boxId = stream.ReadStringReference(1024);
			m_boxData = (LogicRandomRewardBoxData)ByteStreamHelper.ReadDataReference(stream, LogicDataType.RANDOM_REWARD_BOX);
			m_calendarEventVariantId = stream.ReadVInt();
		}

		public override void Encode(ChecksumEncoder encoder)
		{
			base.Encode(encoder);

			encoder.WriteVInt(m_calendarEventId);
			encoder.WriteVInt(m_source);
			encoder.WriteVInt(m_coi);
			encoder.WriteVInt(m_amount);
			encoder.WriteStringReference(m_boxId);
			ByteStreamHelper.WriteDataReference(encoder, m_boxData);
			encoder.WriteVInt(m_calendarEventVariantId);
		}

		public override void WriteToJSON(LogicJSONObject jsonObject)
		{
			base.WriteToJSON(jsonObject);

			jsonObject.Put("boxId", new LogicJSONString(m_boxId));
			jsonObject.Put("amount", new LogicJSONNumber(m_amount));
			jsonObject.Put("ceid", new LogicJSONNumber(m_calendarEventId));
			jsonObject.Put("cevid", new LogicJSONNumber(m_calendarEventVariantId));
			jsonObject.Put("coi", new LogicJSONNumber(m_coi));
			jsonObject.Put("source", new LogicJSONNumber(m_source));
		}

		public override void ReadFromJSON(LogicJSONObject jsonObject)
		{
			base.ReadFromJSON(jsonObject);

			m_boxId = LogicJSONHelper.GetString(jsonObject, "boxId", "", false);
			m_amount = LogicJSONHelper.GetInt(jsonObject, "amount", 0);
			m_calendarEventId = LogicJSONHelper.GetInt(jsonObject, "ceid", 0);
			m_calendarEventVariantId = LogicJSONHelper.GetInt(jsonObject, "cevid", 0);
			m_coi = LogicJSONHelper.GetInt(jsonObject, "coi", 0);
			m_source = LogicJSONHelper.GetInt(jsonObject, "source", 0);
		}

		public override int GetDeliverableType()
		{
			return 21;
		}

		public override bool Deliver(LogicLevel level)
		{
			level.GetRewardBoxManager().GiveSpecificBox(m_boxId, m_amount, m_calendarEventId, m_calendarEventVariantId, m_coi, m_source);
			return true;
		}

		public override LogicData GetData()
		{
			return m_boxData;
		}

		public string GetBoxId()
		{
			return m_boxId;
		}

		public int GetAmount()
		{
			return m_amount;
		}
	}
}