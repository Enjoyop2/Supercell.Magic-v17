namespace Supercell.Magic.Logic.Offer
{
    using Supercell.Magic.Logic.Avatar;
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.Helper;
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Titan.DataStream;
    using Supercell.Magic.Titan.Json;
    using Supercell.Magic.Titan.Math;

    public class LogicDeliverableResource : LogicDeliverable
    {
        private LogicResourceData m_resourceData;
        private int m_resourceAmount;

        public override void Decode(ByteStream stream)
        {
            base.Decode(stream);
            this.m_resourceAmount = stream.ReadVInt();
            this.m_resourceData = (LogicResourceData) ByteStreamHelper.ReadDataReference(stream, LogicDataType.RESOURCE);
        }

        public override void Encode(ChecksumEncoder encoder)
        {
            base.Encode(encoder);
            encoder.WriteVInt(this.m_resourceAmount);
            ByteStreamHelper.WriteDataReference(encoder, this.m_resourceData);
        }

        public override void WriteToJSON(LogicJSONObject jsonObject)
        {
            base.WriteToJSON(jsonObject);

            LogicJSONHelper.SetLogicData(jsonObject, "resource", this.m_resourceData);
            jsonObject.Put("resourceAmount", new LogicJSONNumber(this.m_resourceAmount));
        }

        public override void ReadFromJSON(LogicJSONObject jsonObject)
        {
            base.ReadFromJSON(jsonObject);

            this.m_resourceData = (LogicResourceData) LogicJSONHelper.GetLogicData(jsonObject, "resource");
            this.m_resourceAmount = LogicJSONHelper.GetInt(jsonObject, "resourceAmount");
        }

        public override int GetDeliverableType()
        {
            return 1;
        }

        public override bool Deliver(LogicLevel level)
        {
            if (this.IsRevoke())
            {
                return LogicRevokeHelper.RevokeResources(level, this.m_resourceData, this.m_resourceAmount);
            }

            if (this.m_resourceData.IsPremiumCurrency())
            {
                return false;
            }

            LogicClientAvatar avatar = (LogicClientAvatar) level.GetHomeOwnerAvatar();

            if (this.m_resourceData == LogicDataTables.GetCapitalResourceData())
            {
                avatar.AddCapitalResource(this.m_resourceAmount);
            }
            else if (this.m_resourceData.IsUncapped())
            {
                if (this.GetMaxDeliverableResourceAmount(level) < this.m_resourceAmount)
                {
                    return false;
                }

                avatar.CommodityCountChangeHelper(0, this.m_resourceData, this.m_resourceAmount);
            }
            else
            {
                int count = avatar.GetResourceCount(this.m_resourceData) + this.m_resourceAmount;

                avatar.SetResourceCount(this.m_resourceData, count);
                avatar.GetChangeListener().CommodityCountChanged(0, this.m_resourceData, count);
            }

            return true;
        }

        public override bool CanBeDeliver(LogicLevel level, bool checkLimits)
        {
            if (this.m_resourceData.IsPremiumCurrency())
            {
                return false;
            }

            return this.IsRevoke() || !checkLimits && !this.m_resourceData.IsUncapped() || this.GetMaxDeliverableResourceAmount(level) >= this.m_resourceAmount;
        }

        public int GetMaxDeliverableResourceAmount(LogicLevel level)
        {
            LogicAvatar avatar = level.GetHomeOwnerAvatar();
            int count = avatar.GetResourceCount(this.m_resourceData);
            int maxCount = this.GetUncappedResourceLimit(avatar);

            if (maxCount != 0)
            {
                return LogicMath.Clamp(maxCount - count, 0, this.m_resourceAmount);
            }

            return LogicMath.Min(avatar.GetResourceCap(this.m_resourceData) - count, this.m_resourceAmount);
        }

        private int GetUncappedResourceLimit(LogicAvatar avatar)
        {
            LogicGlobals globals = LogicDataTables.GetGlobals();

            if (!this.m_resourceData.IsUncapped())
                return 0;
            if (this.m_resourceData == LogicDataTables.GetMedalsData())
                return globals.GetMaxMedals();
            if (this.m_resourceData == LogicDataTables.GetCapitalRewardData())
                return globals.GetMaxCapitalReward();
            if (this.m_resourceData == LogicDataTables.GetEventTokenData())
                return globals.GetProgressTrackEventTokenMaxAmount();
            if (this.m_resourceData == LogicDataTables.GetSourElixirData())
                return globals.GetProgressTrackEventResourceMaxAmount();
            if (this.m_resourceData == LogicDataTables.GetSparkyStoneData())
                return globals.GetMaxPrestigeResourceAmount();
            if (this.m_resourceData.GetName() == "RankedPrestige")
                return LogicDataTables.GetTownHallLevel(avatar.GetTownHallLevel()).GetRankedPrestigeCap();

            return 0;
        }

        public override LogicDeliverableBundle Compensate(LogicLevel level)
        {
            if (!this.m_resourceData.IsUncapped())
            {
                return null;
            }

            LogicDeliverableBundle bundle = new LogicDeliverableBundle();
            int amount = this.GetMaxDeliverableResourceAmount(level);
            int overflow = this.m_resourceAmount - amount;

            bundle.AddResources(this.m_resourceData, amount);

            if (overflow >= 1)
            {
                LogicDeliverableDiamonds diamonds = new LogicDeliverableDiamonds();

                diamonds.SetResourceData(LogicDataTables.GetDiamondsData());
                diamonds.SetSource(0);

                if (this.m_resourceData == LogicDataTables.GetMedalsData())
                {
                    diamonds.SetResourceAmount(LogicDataTables.GetGlobals().GetMedalsConvertedToGems(overflow));
                    diamonds.SetSource(12);
                }
                else if (this.m_resourceData == LogicDataTables.GetCapitalRewardData())
                {
                    diamonds.SetResourceAmount(LogicDataTables.GetGlobals().GetCapitalRewardConvertedToGems(overflow));
                    diamonds.SetSource(16);
                }

                bundle.AddDeliverable(diamonds);
            }

            return bundle;
        }

        public override bool IsRevokable()
        {
            return true;
        }

        public override LogicData GetData()
        {
            return this.m_resourceData;
        }

        public LogicResourceData GetResourceData()
        {
            return this.m_resourceData;
        }

        public void SetResourceData(LogicResourceData data)
        {
            this.m_resourceData = data;
        }

        public int GetResourceAmount()
        {
            return this.m_resourceAmount;
        }

        public void SetResourceAmount(int value)
        {
            this.m_resourceAmount = value;
        }
    }
}