namespace Supercell.Magic.Logic.Offer
{
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.Helper;
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Titan.DataStream;
    using Supercell.Magic.Titan.Json;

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
            this.m_amount = stream.ReadVInt();
            this.m_calendarEventId = stream.ReadVInt();
            this.m_calendarEventVariantId = stream.ReadVInt();
            this.m_boxData = (LogicRandomRewardBoxData) ByteStreamHelper.ReadDataReference(stream, LogicDataType.RANDOM_REWARD_BOX);
            this.m_source = stream.ReadVInt();
            this.m_coi = stream.ReadVInt();
            this.m_boxId = stream.ReadStringReference(1024);
        }

        public override void Encode(ChecksumEncoder encoder)
        {
            base.Encode(encoder);
            encoder.WriteVInt(this.m_amount);
            encoder.WriteVInt(this.m_calendarEventId);
            encoder.WriteVInt(this.m_calendarEventVariantId);
            ByteStreamHelper.WriteDataReference(encoder, this.m_boxData);
            encoder.WriteVInt(this.m_source);
            encoder.WriteVInt(this.m_coi);
            encoder.WriteStringReference(this.m_boxId);
        }

        public override void WriteToJSON(LogicJSONObject jsonObject)
        {
            base.WriteToJSON(jsonObject);

            jsonObject.Put("boxId", new LogicJSONString(this.m_boxId));
            jsonObject.Put("amount", new LogicJSONNumber(this.m_amount));
            jsonObject.Put("ceid", new LogicJSONNumber(this.m_calendarEventId));
            jsonObject.Put("cevid", new LogicJSONNumber(this.m_calendarEventVariantId));
            jsonObject.Put("coi", new LogicJSONNumber(this.m_coi));
            jsonObject.Put("source", new LogicJSONNumber(this.m_source));
        }

        public override void ReadFromJSON(LogicJSONObject jsonObject)
        {
            base.ReadFromJSON(jsonObject);

            this.m_boxId = LogicJSONHelper.GetString(jsonObject, "boxId", "", false);
            if (int.TryParse(this.m_boxId, out int id) && LogicDataTables.GetDataById(id, LogicDataType.RANDOM_REWARD_BOX) is LogicData data)
                this.m_boxId = data.GetName();
            this.m_amount = System.Math.Max(1, LogicJSONHelper.GetInt(jsonObject, "specificChestAmount", LogicJSONHelper.GetInt(jsonObject, "amount", 0)));
            this.m_calendarEventId = LogicJSONHelper.GetInt(jsonObject, "ceid", 0);
            this.m_calendarEventVariantId = LogicJSONHelper.GetInt(jsonObject, "cevid", 0);
            this.m_coi = LogicJSONHelper.GetInt(jsonObject, "coi", 0);
            this.m_source = LogicJSONHelper.GetInt(jsonObject, "source", 0);
            this.m_boxData = this.m_boxId.Length > 0 ? LogicDataTables.GetRandomRewardBoxByName(this.m_boxId, null) : null;
        }

        public override int GetDeliverableType()
        {
            return 21;
        }

        public override bool Deliver(LogicLevel level)
        {
            level.GetRewardBoxManager().GiveSpecificBox(this.m_boxId, this.m_amount, this.m_calendarEventId, this.m_calendarEventVariantId, this.m_coi, this.m_source);
            return true;
        }

        public override LogicData GetData()
        {
            return this.m_boxData;
        }

        public string GetBoxId()
        {
            return this.m_boxId;
        }

        public int GetAmount()
        {
            return this.m_amount;
        }
    }
}
