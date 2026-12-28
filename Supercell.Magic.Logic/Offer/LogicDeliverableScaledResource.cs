namespace Supercell.Magic.Logic.Offer
{
    using Supercell.Magic.Logic.Avatar;
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.Helper;
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Titan.DataStream;
    using Supercell.Magic.Titan.Debug;
    using Supercell.Magic.Titan.Json;

    public class LogicDeliverableScaledResource : LogicDeliverable
    {
        private LogicResourceData m_scaledResourceData;
        private int m_scaledResourceMultiplier;

        public override void Destruct()
        {
            base.Destruct();
        }

        public override void Decode(ByteStream stream)
        {
            base.Decode(stream);
            this.m_scaledResourceMultiplier = stream.ReadVInt();
            this.m_scaledResourceData = (LogicResourceData) ByteStreamHelper.ReadDataReference(stream, LogicDataType.RESOURCE);
        }

        public override void Encode(ChecksumEncoder encoder)
        {
            base.Encode(encoder);
            encoder.WriteVInt(this.m_scaledResourceMultiplier);
            ByteStreamHelper.WriteDataReference(encoder, this.m_scaledResourceData);
        }

        public override void WriteToJSON(LogicJSONObject jsonObject)
        {
            base.WriteToJSON(jsonObject);

            LogicJSONHelper.SetLogicData(jsonObject, "scaledResource", this.m_scaledResourceData);
            jsonObject.Put("scaledResourceMultiplier", new LogicJSONNumber(this.m_scaledResourceMultiplier));
        }

        public override void ReadFromJSON(LogicJSONObject jsonObject)
        {
            base.ReadFromJSON(jsonObject);

            this.m_scaledResourceData = (LogicResourceData) LogicJSONHelper.GetLogicData(jsonObject, "scaledResource");
            this.m_scaledResourceMultiplier = LogicJSONHelper.GetInt(jsonObject, "scaledResourceMultiplier");
        }

        public override int GetDeliverableType()
        {
            return 7;
        }

        public override bool Deliver(LogicLevel level)
        {
            if (this.IsRevoke())
            {
                return true;
            }

            LogicAvatar avatar = level.GetHomeOwnerAvatar();
            int count = avatar.GetResourceCount(this.m_scaledResourceData) + this.m_scaledResourceMultiplier;

            avatar.SetResourceCount(this.m_scaledResourceData, count);
            avatar.GetChangeListener().CommodityCountChanged(0, this.m_scaledResourceData, count);

            return true;
        }

        public override bool CanBeDeliver(LogicLevel level, bool checkLimits)
        {
            LogicAvatar avatar = level.GetHomeOwnerAvatar();
            return !checkLimits || avatar.GetResourceCount(this.m_scaledResourceData) + this.m_scaledResourceMultiplier <= avatar.GetResourceCap(this.m_scaledResourceData);
        }

        public override LogicDeliverable CloneFinal(LogicClientAvatar avatar)
        {
            LogicTownhallLevelData townHallLevelData = LogicDataTables.GetTownHallLevel(avatar.GetTownHallLevel());
            LogicTownhallLevelData builderHallLevelData = LogicDataTables.GetTownHallLevel(avatar.GetVillage2TownHallLevel());
            LogicDeliverableResource resource = new LogicDeliverableResource();
            int packAmount = 0;

            if (this.m_scaledResourceData == LogicDataTables.GetGoldData())
                packAmount = townHallLevelData.GetPackGold();
            else if (this.m_scaledResourceData == LogicDataTables.GetElixirData())
                packAmount = townHallLevelData.GetPackElixir();
            else if (this.m_scaledResourceData == LogicDataTables.GetDarkElixirData())
                packAmount = townHallLevelData.GetPackDarkElixir();
            else if (this.m_scaledResourceData == LogicDataTables.GetGold2Data())
                packAmount = builderHallLevelData.GetPackGold2();
            else if (this.m_scaledResourceData == LogicDataTables.GetElixir2Data())
                packAmount = builderHallLevelData.GetPackElixir2();
            else
                Debugger.Error("Resource cannot be scaled!");

            resource.SetResourceData(this.m_scaledResourceData);
            resource.SetResourceAmount(this.m_scaledResourceMultiplier * packAmount / 100);
            resource.SetRevoke(this.IsRevoke());

            return resource;
        }

        public override LogicData GetData()
        {
            return this.m_scaledResourceData;
        }

        public LogicResourceData GetScaledResourceData()
        {
            return this.m_scaledResourceData;
        }

        public void SetScaledResourceData(LogicResourceData data)
        {
            this.m_scaledResourceData = data;
        }

        public int GetScaledResourceMultiplier()
        {
            return this.m_scaledResourceMultiplier;
        }

        public void SetScaledResourceMultiplier(int value)
        {
            this.m_scaledResourceMultiplier = value;
        }
    }
}