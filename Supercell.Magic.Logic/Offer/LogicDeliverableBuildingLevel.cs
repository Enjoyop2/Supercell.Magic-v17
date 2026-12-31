namespace Supercell.Magic.Logic.Offer
{
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.GameObject;
    using Supercell.Magic.Logic.Helper;
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Titan.DataStream;
    using Supercell.Magic.Titan.Json;

    public sealed class LogicDeliverableBuildingLevel : LogicDeliverable
    {
        private LogicBuildingData m_building;
        private int m_level;

        public override int GetDeliverableType() => 24;
        public override LogicData GetData() => this.m_building;

        public override void Decode(ByteStream stream)
        {
            base.Decode(stream);
            this.m_level = stream.ReadVInt();
            this.m_building = (LogicBuildingData) ByteStreamHelper.ReadDataReference(stream, LogicDataType.BUILDING);
        }

        public override void Encode(ChecksumEncoder encoder)
        {
            base.Encode(encoder);
            encoder.WriteVInt(this.m_level);
            ByteStreamHelper.WriteDataReference(encoder, this.m_building);
        }

        public override void ReadFromJSON(LogicJSONObject jsonObject)
        {
            this.m_building = LogicJSONHelper.GetLogicData(jsonObject, "building", null) as LogicBuildingData;
            int level = LogicJSONHelper.GetInt(jsonObject, "level", 0);
            this.m_level = System.Math.Max(0, System.Math.Min(level, (this.m_building?.GetUpgradeLevelCount() ?? 1) - 1));
        }

        public override void WriteToJSON(LogicJSONObject jsonObject)
        {
            base.WriteToJSON(jsonObject);
            LogicJSONHelper.SetLogicData(jsonObject, "building", this.m_building);
            jsonObject.Put("level", new LogicJSONNumber(this.m_level));
        }

        private static int GetEffectiveLevel(LogicBuilding building)
        {
            return building.GetUpgradeLevel() + (building.IsUpgrading() && !building.m_upgradingMiniLevel ? 1 : 0);
        }

        private LogicBuilding FindBuilding(LogicLevel level)
        {
            var objects = level.GetGameObjectManagerAt(this.m_building.GetVillageType()).GetGameObjects(LogicGameObjectType.BUILDING);
            int lowest = this.m_level;
            LogicBuilding result = null;
            for (int i = 0; i < objects.Size(); i++)
            {
                var building = (LogicBuilding) objects[i];
                if (building.GetBuildingData() != this.m_building || building.IsLocked() ||
                    building.IsConstructingAnything() && !level.IsInHomeState())
                    continue;
                int effective = LogicDeliverableBuildingLevel.GetEffectiveLevel(building);
                if (effective < lowest)
                {
                    lowest = effective;
                    result = building;
                }
            }
            return result;
        }

        public override bool IsAvailable(LogicLevel level, int count)
        {
            if (this.m_building == null || this.m_building.IsTownHall() || this.m_building.IsTownHallVillage2() || level.GetHomeOwnerAvatar() == null)
                return false;
            int hall = level.GetHomeOwnerAvatar().GetTownHallLevel(this.m_building.GetVillageType());
            int max = this.m_building.IsHeroBarrack() ? this.m_building.GetHeroData().GetMaxUpgradeLevelForTownHallLevel(hall)
                                                       : this.m_building.GetMaxUpgradeLevelForTownHallLevel(hall);
            return this.m_level <= max && this.FindBuilding(level) != null;
        }

        public override bool CanBeDeliver(LogicLevel level, bool checkLimits) => this.IsAvailable(level, 0);

        public override bool Deliver(LogicLevel level)
        {
            if (this.IsRevoke())
                return true;
            if (!this.IsAvailable(level, 0))
                return false;
            var building = this.FindBuilding(level);
            if (building.IsConstructingAnything())
            {
                building.FinishConstruction(false, true, true);
                if (building.IsConstructingAnything())
                    return false;
            }
            building.SetUpgradeLevel(this.m_level);
            building.GetListener()?.RefreshState();
            return true;
        }

        public override LogicDeliverableBundle Compensate(LogicLevel level)
        {
            var bundle = new LogicDeliverableBundle();
            if (this.m_building == null)
                return bundle;
            var building = this.FindBuilding(level);
            int first = building == null ? this.m_level : LogicDeliverableBuildingLevel.GetEffectiveLevel(building) + 1;
            for (int i = first; i <= this.m_level; i++)
                LogicDeliverableBuilding.AddCost(bundle, this.m_building.GetBuildResource(i), this.m_building.GetBuildCost(i, level));
            return bundle;
        }
    }
}
