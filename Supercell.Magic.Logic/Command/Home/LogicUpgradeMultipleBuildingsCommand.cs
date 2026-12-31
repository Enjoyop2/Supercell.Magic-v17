namespace Supercell.Magic.Logic.Command.Home
{
    using Supercell.Magic.Logic.Avatar;
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.GameObject;
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Titan.DataStream;
    using Supercell.Magic.Titan.Util;

    public sealed class LogicUpgradeMultipleBuildingsCommand : LogicCommand
    {
        private readonly LogicArrayList<int> m_gameObjectIds;

        private int m_costType;

        public LogicUpgradeMultipleBuildingsCommand()
        {
            this.m_gameObjectIds = new LogicArrayList<int>();
        }

        public override void Decode(ByteStream stream)
        {
            this.m_costType = stream.ReadInt();

            int count = stream.ReadInt();

            count = System.Math.Min(count, GetMaxWallsCount());

            for (int i = 0; i < count; i++)
            {
                this.m_gameObjectIds.Add(stream.ReadInt());
            }

            base.Decode(stream);
        }

        public override void Encode(ChecksumEncoder encoder)
        {
            encoder.WriteInt(this.m_costType);

            int count = this.m_gameObjectIds.Size();

            count = System.Math.Min(count, GetMaxWallsCount());

            encoder.WriteInt(count);

            for (int i = 0; i < count; i++)
            {
                encoder.WriteInt(this.m_gameObjectIds[i]);
            }

            base.Encode(encoder);
        }

        public override LogicCommandType GetCommandType()
        {
            return LogicCommandType.UPGRADE_MULTIPLE_BUILDINGS;
        }

        public override void Destruct()
        {
            base.Destruct();
        }

        public override int Execute(LogicLevel level)
        {
            int result = this.CheckBuildings(level, out int cost);
            if (result != 0)
                return result;

            bool useRings = this.m_costType == 2;
            if (!(useRings && level.GetLiveGlobalManager().IsDynamicFeatureFlagOn("WallRingUpgradeWithoutBuilder")) &&
                !level.HasFreeWorkers(this, -1))
                return -8;

            LogicData currency = null;
            for (int i = 0; i < this.m_gameObjectIds.Size() && currency == null; i++)
            {
                var building = this.GetUpgradableBuilding(level, i);
                if (building != null)
                    currency = this.GetCostData(building.GetBuildingData(), building.GetUpgradeLevel() + 1);
            }
            if (currency == null)
                return -9;

            for (int i = 0; i < this.m_gameObjectIds.Size(); i++)
            {
                var building = this.GetUpgradableBuilding(level, i);
                if (building == null)
                    continue;
                building.StartUpgrading(true, false);
                level.GetGameListener()?.BuildingUpgradeStarted(building);
                building.GetListener()?.RefreshState();
                if (currency is LogicBoosterData booster && booster.IsStartAndFinishUpgrade())
                    building.FinishConstruction(false, true);
            }
            level.GetPlayerAvatar().CommodityCountChangeHelper(0, currency, -cost);
            level.GetGameListener()?.RefreshRoads();
            return 0;
        }

        public bool CanUpgradeBuildings(LogicLevel level)
        {
            return this.CheckBuildings(level, out _) == 0;
        }

        private int CheckBuildings(LogicLevel level, out int cost)
        {
            var objects = level.GetGameObjectManager();
            LogicData currency = null;
            cost = 0;
            int limited = 0;
            int available = -1;
            bool useRings = this.m_costType == 2;

            for (int i = 0; i < this.m_gameObjectIds.Size(); i++)
            {
                int id = this.m_gameObjectIds[i];
                if (this.m_gameObjectIds.IndexOf(id) != i)
                    return -10;
                if (!(objects.GetGameObjectByID(id) is LogicBuilding building))
                    return -11;
                if (!building.IsWall())
                    return -78;

                LogicBuildingData data = building.GetBuildingData();
                int next = building.GetUpgradeLevel() + 1;
                if (!building.CanUpgrade(false) || next >= data.GetUpgradeLevelCount())
                    continue;
                if (data.GetAmountCanBeUpgraded(next) != 0)
                {
                    limited++;
                    if (available == -1)
                        available = objects.GetAvailableBuildingUpgradeCount(building);
                }

                LogicData item = this.GetCostData(data, next);
                if (currency != null && currency != item)
                    return useRings ? -4 : -3;
                currency = item;
                int charge = useRings ? LogicUpgradeBuildingCommand.GetUpgradeBoosterCost(data, next, level) : data.GetBuildCost(next, level);
                if (charge < 0 || charge > int.MaxValue - cost)
                    return -12;
                cost += charge;
            }

            if (limited > 0 && limited > available)
                return -1;
            if (currency == null || cost == 0)
                return useRings ? -7 : -6;

            LogicClientAvatar player = level.GetPlayerAvatar();
            bool enough = useRings
                ? player.HasEnoughBoosters((LogicBoosterData) currency, cost, false, level)
                : player.HasEnoughResources((LogicResourceData) currency, cost, true, this, false);
            return enough ? 0 : -2;
        }

        public LogicArrayList<int> GetGameObjectIds()
        {
            return this.m_gameObjectIds;
        }

        private static int GetMaxWallsCount()
        {
            if (LogicDataTables.GetTable(LogicDataType.TOWNHALL_LEVEL) == null)
                return 350;
            var wall = LogicDataTables.GetBuildingByName("Wall", null);
            return LogicDataTables.GetTownHallLevel(LogicDataTables.GetTownHallLevelCount() - 1).GetUnlockedBuildingCount(wall);
        }

        private LogicData GetCostData(LogicBuildingData data, int next)
        {
            if (this.m_costType == 2)
                return data.GetStartUpgradeBooster();
            return this.m_costType == 1 ? data.GetAltBuildResource(next) : data.GetBuildResource(next);
        }

        private LogicBuilding GetUpgradableBuilding(LogicLevel level, int index)
        {
            var building = level.GetGameObjectManager().GetGameObjectByID(this.m_gameObjectIds[index]) as LogicBuilding;
            return building != null && building.CanUpgrade(false) && building.GetUpgradeLevel() + 1 < building.GetBuildingData().GetUpgradeLevelCount()
                ? building : null;
        }
    }
}
