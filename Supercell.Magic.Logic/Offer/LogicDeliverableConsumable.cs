namespace Supercell.Magic.Logic.Offer
{
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.Helper;
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Titan.DataStream;
    using Supercell.Magic.Titan.Json;

    /// <summary>v17.360.13 LogicDeliverableConsumable: a snack. It waits one day in the intermediate storage.</summary>
    public class LogicDeliverableConsumable : LogicDeliverable
    {
        private LogicConsumableData m_consumableData;
        private int m_source;

        public override void Decode(ByteStream stream)
        {
            base.Decode(stream);

            this.m_source = stream.ReadVInt();
            this.m_consumableData = (LogicConsumableData) ByteStreamHelper.ReadDataReference(stream, LogicDataType.CONSUMABLE);
        }

        public override void Encode(ChecksumEncoder encoder)
        {
            base.Encode(encoder);

            encoder.WriteVInt(this.m_source);
            ByteStreamHelper.WriteDataReference(encoder, this.m_consumableData);
        }

        public override void WriteToJSON(LogicJSONObject jsonObject)
        {
            base.WriteToJSON(jsonObject);

            LogicJSONHelper.SetLogicData(jsonObject, "consumable", this.m_consumableData);
            jsonObject.Put("source", new LogicJSONNumber(this.m_source));
        }

        public override void ReadFromJSON(LogicJSONObject jsonObject)
        {
            base.ReadFromJSON(jsonObject);

            this.m_consumableData = (LogicConsumableData) LogicJSONHelper.GetLogicData(jsonObject, "consumable");
            this.m_source = LogicJSONHelper.GetInt(jsonObject, "source", 0);
        }

        public override int GetDeliverableType()
        {
            return 19;
        }

        public override bool Deliver(LogicLevel level)
        {
            level.GetIntermediateStorageManager().AddToIntermediateStorage(
                this.m_consumableData, 1, level.GetGameMode().GetCurrentTime() + 86400, this.m_source);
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
    }
}
