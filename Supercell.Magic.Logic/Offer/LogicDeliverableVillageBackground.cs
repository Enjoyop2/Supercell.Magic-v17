namespace Supercell.Magic.Logic.Offer
{
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.Helper;
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Titan.DataStream;
    using Supercell.Magic.Titan.Json;

    /// <summary>v17.360.13 LogicDeliverableVillageBackground: a scenery.</summary>
    public class LogicDeliverableVillageBackground : LogicDeliverable
    {
        private LogicVillageBackgroundData m_villageBackgroundData;

        public override void Decode(ByteStream stream)
        {
            base.Decode(stream);
            this.m_villageBackgroundData = (LogicVillageBackgroundData) ByteStreamHelper.ReadDataReference(stream, LogicDataType.VILLAGE_BACKGROUND);
        }

        public override void Encode(ChecksumEncoder encoder)
        {
            base.Encode(encoder);
            ByteStreamHelper.WriteDataReference(encoder, this.m_villageBackgroundData);
        }

        public override void WriteToJSON(LogicJSONObject jsonObject)
        {
            base.WriteToJSON(jsonObject);
            LogicJSONHelper.SetLogicData(jsonObject, "villageBackground", this.m_villageBackgroundData);
        }

        public override void ReadFromJSON(LogicJSONObject jsonObject)
        {
            base.ReadFromJSON(jsonObject);
            this.m_villageBackgroundData = (LogicVillageBackgroundData) LogicJSONHelper.GetLogicData(jsonObject, "villageBackground");
        }

        public override int GetDeliverableType()
        {
            return 12;
        }

        public override bool Deliver(LogicLevel level)
        {
            if (this.IsRevoke())
            {
                return LogicRevokeHelper.RevokeScenery(level, this.m_villageBackgroundData);
            }

            level.AddVillageBackground(this.m_villageBackgroundData);
            return true;
        }

        public override bool CanBeDeliver(LogicLevel level, bool checkLimits)
        {
            return this.IsAvailable(level, 0);
        }

        public override bool IsAvailable(LogicLevel level, int count)
        {
            return !level.HasVillageBackground(this.m_villageBackgroundData, true);
        }

        public override bool IsRevokable()
        {
            return true;
        }

        public override LogicData GetData()
        {
            return this.m_villageBackgroundData;
        }

        public LogicVillageBackgroundData GetVillageBackgroundData()
        {
            return this.m_villageBackgroundData;
        }

        public void SetVillageBackgroundData(LogicVillageBackgroundData data)
        {
            this.m_villageBackgroundData = data;
        }
    }
}
