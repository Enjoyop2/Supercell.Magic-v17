namespace Supercell.Magic.Logic.Offer
{
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.Helper;
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Titan.DataStream;
    using Supercell.Magic.Titan.Json;

    public class LogicDeliverableConsumable : LogicDeliverable
    {
        private LogicConsumableData m_consumableData;
        private int m_source;

        private int m_consumableAmount;

        public override void Decode(ByteStream stream)
        {
            base.Decode(stream);
            this.m_source = stream.ReadVInt();
            this.m_consumableData = (LogicConsumableData) ByteStreamHelper.ReadDataReference(stream, LogicDataType.CONSUMABLE);
            this.m_consumableAmount = stream.ReadVInt();
        }

        public override void Encode(ChecksumEncoder encoder)
        {
            base.Encode(encoder);
            encoder.WriteVInt(this.m_source);
            ByteStreamHelper.WriteDataReference(encoder, this.m_consumableData);
            encoder.WriteVInt(this.m_consumableAmount);
        }

        public override void WriteToJSON(LogicJSONObject jsonObject)
        {
            base.WriteToJSON(jsonObject);

            LogicJSONHelper.SetLogicData(jsonObject, "consumable", this.m_consumableData);
            jsonObject.Put("consumableAmount", new LogicJSONNumber(this.m_consumableAmount));
            jsonObject.Put("source", new LogicJSONNumber(this.m_source));
        }

        public override void ReadFromJSON(LogicJSONObject jsonObject)
        {
            base.ReadFromJSON(jsonObject);

            this.m_consumableData = (LogicConsumableData) LogicJSONHelper.GetLogicData(jsonObject, "consumable");
            this.m_source = LogicJSONHelper.GetInt(jsonObject, "source", 0);
            this.m_consumableAmount = System.Math.Max(1, LogicJSONHelper.GetInt(jsonObject, "consumableAmount", LogicJSONHelper.GetInt(jsonObject, "amount", 0)));
        }

        public override int GetDeliverableType()
        {
            return 19;
        }

        public override bool Deliver(LogicLevel level)
        {
            level.GetIntermediateStorageManager().AddToIntermediateStorage(
                this.m_consumableData, this.m_consumableAmount, level.GetGameMode().GetCurrentTime() + 86400, this.m_source);
            level.GetGameListener()?.ConsumablesChanged();
            return true;
        }

        public override LogicData GetData()
        {
            return this.m_consumableData;
        }

        public LogicConsumableData GetConsumableData()
        {
            return this.m_consumableData;
        }

        public int GetConsumableAmount()
        {
            return this.m_consumableAmount;
        }
    }
}
