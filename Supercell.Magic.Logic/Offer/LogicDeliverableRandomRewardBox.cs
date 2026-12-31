namespace Supercell.Magic.Logic.Offer
{
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.Helper;
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Titan.DataStream;
    using Supercell.Magic.Titan.Json;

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
            this.m_calendarEventId = stream.ReadVInt();
            this.m_source = stream.ReadVInt();
            this.m_poolId = stream.ReadStringReference(1024);
            this.m_coi = stream.ReadVInt();
            this.m_calendarEventVariantId = stream.ReadVInt();
            this.m_amount = stream.ReadVInt();
            this.m_boxData = (LogicRandomRewardBoxData) ByteStreamHelper.ReadDataReference(stream, LogicDataType.RANDOM_REWARD_BOX);
        }

        public override void Encode(ChecksumEncoder encoder)
        {
            base.Encode(encoder);
            encoder.WriteVInt(this.m_calendarEventId);
            encoder.WriteVInt(this.m_source);
            encoder.WriteStringReference(this.m_poolId);
            encoder.WriteVInt(this.m_coi);
            encoder.WriteVInt(this.m_calendarEventVariantId);
            encoder.WriteVInt(this.m_amount);
            ByteStreamHelper.WriteDataReference(encoder, this.m_boxData);
        }

        public override void WriteToJSON(LogicJSONObject jsonObject)
        {
            base.WriteToJSON(jsonObject);

            jsonObject.Put("poolId", new LogicJSONString(this.m_poolId));
            jsonObject.Put("amount", new LogicJSONNumber(this.m_amount));
            jsonObject.Put("ceid", new LogicJSONNumber(this.m_calendarEventId));
            jsonObject.Put("cevid", new LogicJSONNumber(this.m_calendarEventVariantId));
            jsonObject.Put("coi", new LogicJSONNumber(this.m_coi));
            jsonObject.Put("source", new LogicJSONNumber(this.m_source));
        }

        public override void ReadFromJSON(LogicJSONObject jsonObject)
        {
            base.ReadFromJSON(jsonObject);

            this.m_poolId = LogicJSONHelper.GetString(jsonObject, "poolId", "CommonPool", false);
            if (int.TryParse(this.m_poolId, out int id) && LogicDataTables.GetDataById(id, LogicDataType.RANDOM_REWARD_POOL) is LogicData data)
                this.m_poolId = data.GetName();
            this.m_amount = System.Math.Max(1, LogicJSONHelper.GetInt(jsonObject, "upgradableChestAmount", LogicJSONHelper.GetInt(jsonObject, "amount", 0)));
            this.m_calendarEventId = LogicJSONHelper.GetInt(jsonObject, "ceid", 0);
            this.m_calendarEventVariantId = LogicJSONHelper.GetInt(jsonObject, "cevid", 0);
            this.m_coi = LogicJSONHelper.GetInt(jsonObject, "coi", 0);
            this.m_source = LogicJSONHelper.GetInt(jsonObject, "source", 0);
        }

        public override int GetDeliverableType()
        {
            return 20;
        }

        public override bool Deliver(LogicLevel level)
        {
            level.GetRewardBoxManager().GiveBox(this.m_poolId, this.m_amount, this.m_calendarEventId, this.m_calendarEventVariantId, this.m_coi, this.m_source);
            return true;
        }

        public override LogicData GetData()
        {
            return this.m_boxData;
        }

        public string GetPoolId()
        {
            return this.m_poolId;
        }

        public int GetAmount()
        {
            return this.m_amount;
        }
    }
}
