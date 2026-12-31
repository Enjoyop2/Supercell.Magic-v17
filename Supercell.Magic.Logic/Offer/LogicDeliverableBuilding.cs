namespace Supercell.Magic.Logic.Offer
{
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.Helper;
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Logic.Util;
    using Supercell.Magic.Titan.DataStream;
    using Supercell.Magic.Titan.Json;
    using Supercell.Magic.Titan.Math;

    public class LogicDeliverableBuilding : LogicDeliverable
    {
        private LogicBuildingData m_buildingData;

        private int m_buildingLevel;
        private int m_buildingCount;

        public override void Destruct()
        {
            base.Destruct();

            this.m_buildingData = null;
            this.m_buildingCount = 0;
            this.m_buildingLevel = 0;
        }

        public override void Decode(ByteStream stream)
        {
            base.Decode(stream);
            this.m_buildingLevel = stream.ReadVInt();
            this.m_buildingData = (LogicBuildingData) ByteStreamHelper.ReadDataReference(stream, LogicDataType.BUILDING);
            this.m_buildingCount = stream.ReadVInt();
        }

        public override void Encode(ChecksumEncoder encoder)
        {
            base.Encode(encoder);
            encoder.WriteVInt(this.m_buildingLevel);
            ByteStreamHelper.WriteDataReference(encoder, this.m_buildingData);
            encoder.WriteVInt(this.m_buildingCount);
        }

        public override void WriteToJSON(LogicJSONObject jsonObject)
        {
            base.WriteToJSON(jsonObject);

            LogicJSONHelper.SetLogicData(jsonObject, "building", this.m_buildingData);

            jsonObject.Put("buildingNumber", new LogicJSONNumber(this.m_buildingCount));
            jsonObject.Put("buildingLevel", new LogicJSONNumber(this.m_buildingLevel));
        }

        public override void ReadFromJSON(LogicJSONObject jsonObject)
        {
            base.ReadFromJSON(jsonObject);

            this.m_buildingData = (LogicBuildingData) LogicJSONHelper.GetLogicData(jsonObject, "building");
            this.m_buildingCount = LogicJSONHelper.GetInt(jsonObject, "buildingNumber", 0);
            this.m_buildingLevel = LogicJSONHelper.GetInt(jsonObject, "buildingLevel", 0);

            if (this.m_buildingData == null)
            {
                this.m_buildingLevel = LogicMath.Max(this.m_buildingLevel, 0);
            }
            else if (this.m_buildingData.IsHeroBarrack())
            {
                this.m_buildingLevel = LogicMath.Clamp(this.m_buildingLevel, 0, this.m_buildingData.GetHeroData().GetUpgradeLevelCount() - 1);
            }
            else
            {
                this.m_buildingLevel = LogicMath.Clamp(this.m_buildingLevel, 0, this.m_buildingData.GetUpgradeLevelCount() - 1);
            }
        }

        public override int GetDeliverableType()
        {
            return 2;
        }

        public override bool Deliver(LogicLevel level)
        {
            if (this.IsRevoke())
            {
                return LogicRevokeHelper.RevokeBuilding(level, this.m_buildingData, this.m_buildingLevel);
            }

            if (this.IsAvailable(level, 0))
            {
                level.AddUnplacedBuilding(new LogicDataSlot(this.m_buildingData, this.m_buildingLevel));
                return true;
            }

            return false;
        }

        public override bool CanBeDeliver(LogicLevel level, bool checkLimits)
        {
            return this.IsAvailable(level, 0);
        }

        public override bool IsAvailable(LogicLevel level, int count)
        {
            if (this.m_buildingData == null || this.m_buildingData.IsTownHall() || this.m_buildingData.IsTownHallVillage2())
            {
                return false;
            }

            int placedBuildingCount = level.GetPurchasedBuildingCountPerData(this.m_buildingData, this.m_buildingData.GetVillageType()) + count;
            int townHallLevel = this.m_buildingData.GetVillageType() == 1
                ? level.GetHomeOwnerAvatar().GetVillage2TownHallLevel()
                : level.GetHomeOwnerAvatar().GetTownHallLevel();
            int unlockedBuildingCount = LogicDataTables.GetTownHallLevel(townHallLevel).GetUnlockedBuildingCount(this.m_buildingData);

            if ((placedBuildingCount >= unlockedBuildingCount || this.m_buildingCount != 0) &&
                (this.m_buildingCount != placedBuildingCount + 1 || this.m_buildingCount > unlockedBuildingCount))
            {
                return false;
            }

            return this.m_buildingLevel <= (this.m_buildingData.IsHeroBarrack()
                ? this.m_buildingData.GetHeroData().GetMaxUpgradeLevelForTownHallLevel(townHallLevel)
                : this.m_buildingData.GetMaxUpgradeLevelForTownHallLevel(townHallLevel));
        }

        public override LogicDeliverableBundle Compensate(LogicLevel level)
        {
            LogicDeliverableBundle logicDeliverableBundle = new LogicDeliverableBundle();

            if (this.m_buildingData.IsWorkerBuilding() && this.m_buildingData.GetVillageType() == 0)
            {
                LogicDeliverableBuilding.AddCost(logicDeliverableBundle, this.m_buildingData.GetBuildResource(0),
                                                 LogicDataTables.GetGlobals().GetWorkerCostForWorkerCount(this.m_buildingCount - 1));
            }
            else if (this.m_buildingData.IsHeroBarrack())
            {
                LogicHeroData heroData = this.m_buildingData.GetHeroData();

                LogicDeliverableBuilding.AddCost(logicDeliverableBundle, this.m_buildingData.GetBuildResource(0), this.m_buildingData.GetBuildCost(0, level));

                for (int i = 1; heroData != null && i <= this.m_buildingLevel; i++)
                {
                    LogicDeliverableBuilding.AddCost(logicDeliverableBundle, heroData.GetUpgradeResource(i), heroData.GetUpgradeCost(i, level));
                }
            }
            else
            {
                for (int i = 0; i <= this.m_buildingLevel; i++)
                {
                    LogicDeliverableBuilding.AddCost(logicDeliverableBundle, this.m_buildingData.GetBuildResource(i), this.m_buildingData.GetBuildCost(i, level));
                }
            }

            return logicDeliverableBundle;
        }

        internal static void AddCost(LogicDeliverableBundle bundle, LogicResourceData resourceData, int cost)
        {
            if (resourceData.IsPremiumCurrency())
            {
                LogicDeliverableDiamonds diamonds = new LogicDeliverableDiamonds();

                diamonds.SetResourceData(resourceData);
                diamonds.SetResourceAmount(cost);
                diamonds.SetSource(8);
                bundle.AddDeliverable(diamonds);
            }
            else
            {
                bundle.AddResources(resourceData, cost);
            }
        }

        public override LogicData GetData()
        {
            return this.m_buildingData;
        }

        public LogicBuildingData GetBuildingData()
        {
            return this.m_buildingData;
        }

        public void SetBuildingData(LogicBuildingData data)
        {
            this.m_buildingData = data;
        }

        public int GetBuildingLevel()
        {
            return this.m_buildingLevel;
        }

        public void SetBuildingLevel(int value)
        {
            this.m_buildingLevel = value;
        }

        public int GetBuildingCount()
        {
            return this.m_buildingCount;
        }

        public void SetBuildingCount(int value)
        {
            this.m_buildingCount = value;
        }
    }
}