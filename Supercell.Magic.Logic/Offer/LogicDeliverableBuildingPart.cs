namespace Supercell.Magic.Logic.Offer
{
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.Helper;
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Titan.DataStream;
    using Supercell.Magic.Titan.Json;

    /// <summary>v17.360.13 LogicDeliverableBuildingPart: a part of the player house in the clan capital.</summary>
    public class LogicDeliverableBuildingPart : LogicDeliverable
    {
        private LogicBuildingPartData m_buildingPartData;

        public override void Decode(ByteStream stream)
        {
            base.Decode(stream);
            this.m_buildingPartData = (LogicBuildingPartData) ByteStreamHelper.ReadDataReference(stream, LogicDataType.BUILDING_PART);
        }

        public override void Encode(ChecksumEncoder encoder)
        {
            base.Encode(encoder);
            ByteStreamHelper.WriteDataReference(encoder, this.m_buildingPartData);
        }

        public override void WriteToJSON(LogicJSONObject jsonObject)
        {
            base.WriteToJSON(jsonObject);
            LogicJSONHelper.SetLogicData(jsonObject, "buildingPart", this.m_buildingPartData);
        }

        public override void ReadFromJSON(LogicJSONObject jsonObject)
        {
            base.ReadFromJSON(jsonObject);
            this.m_buildingPartData = (LogicBuildingPartData) LogicJSONHelper.GetLogicData(jsonObject, "buildingPart");
        }

        public override int GetDeliverableType()
        {
            return 13;
        }

        public override bool Deliver(LogicLevel level)
        {
            if (this.IsRevoke())
            {
                return LogicRevokeHelper.RevokeBuildingPart(level, this.m_buildingPartData);
            }

            level.GetPlayerAvatar().SetBuildingPartOwned(this.m_buildingPartData, true);
            level.GetHomeOwnerAvatar().GetChangeListener().CommodityCountChanged(0, this.m_buildingPartData, 1);
            return true;
        }

        public override bool CanBeDeliver(LogicLevel level, bool checkLimits)
        {
            return this.IsAvailable(level, 0);
        }

        public override bool IsAvailable(LogicLevel level, int count)
        {
            return !level.GetPlayerAvatar().IsBuildingPartOwned(this.m_buildingPartData);
        }

        public override LogicData GetData()
        {
            return this.m_buildingPartData;
        }

        public LogicBuildingPartData GetBuildingPartData()
        {
            return this.m_buildingPartData;
        }

        public void SetBuildingPartData(LogicBuildingPartData data)
        {
            this.m_buildingPartData = data;
        }
    }
}
