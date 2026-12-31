namespace Supercell.Magic.Logic.Command.Home
{
    using Supercell.Magic.Logic.Avatar;
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.GameObject;
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Logic.Util;
    using Supercell.Magic.Titan.DataStream;
    using Supercell.Magic.Titan.Util;

    public sealed class LogicUpgradeBuildingCommand : LogicCommand
    {
        private int m_gameObjectId;
        private int m_costType;
        private int m_mergeTargetId;

        public LogicUpgradeBuildingCommand()
        {
            // LogicUpgradeBuildingCommand.
        }

        public LogicUpgradeBuildingCommand(int gameObjectId, int costType, int mergeTargetId = 0)
        {
            this.m_gameObjectId = gameObjectId;
            this.m_costType = costType;
            this.m_mergeTargetId = mergeTargetId;
        }

        public override void Decode(ByteStream stream)
        {
            base.Decode(stream);
            this.m_mergeTargetId = stream.ReadVInt();
            this.m_gameObjectId = stream.ReadVInt();
            this.m_costType = stream.ReadVInt();
        }

        public override void Encode(ChecksumEncoder encoder)
        {
            base.Encode(encoder);
            encoder.WriteVInt(this.m_mergeTargetId);
            encoder.WriteVInt(this.m_gameObjectId);
            encoder.WriteVInt(this.m_costType);
        }

        public override LogicCommandType GetCommandType()
        {
            return LogicCommandType.UPGRADE_BUILDING;
        }

        public override void Destruct()
        {
            base.Destruct();
        }

        public override int Execute(LogicLevel level)
        {
            LogicGameObject gameObject = level.GetGameObjectManager().GetGameObjectByID(this.m_gameObjectId);

            if (gameObject == null)
            {
                return -1;
            }

            LogicClientAvatar playerAvatar = level.GetPlayerAvatar();
            bool workerForZeroBuildTime = LogicDataTables.GetGlobals().WorkerForZeroBuilTime();

            if (gameObject.GetGameObjectType() == LogicGameObjectType.BUILDING)
            {
                LogicBuilding building = (LogicBuilding) gameObject;
                LogicBuildingData buildingData = building.GetBuildingData();
                int nextUpgradeLevel = building.GetUpgradeLevel() + 1;

                if (building.IsCapitalObject())
                {
                    return -100;
                }

                if (buildingData.IsTownHallVillage2() && !LogicUpgradeBuildingCommand.CanUpgradeVillage2TH(level))
                {
                    return -76;
                }

                if (buildingData.IsTownHall() && !LogicUpgradeBuildingCommand.CanUpgradeVillageTH(level))
                {
                    return -77;
                }

                if (this.m_mergeTargetId != 0)
                {
                    int result = LogicUpgradeBuildingCommand.IsBuildingMergeable(level.GetGameObjectManager().GetGameObjectByID(this.m_mergeTargetId), buildingData, level, nextUpgradeLevel);

                    if (result < 0)
                    {
                        return result;
                    }
                }
                else if (buildingData.GetMergeRequirements(nextUpgradeLevel) != null)
                {
                    return -30;
                }

                if (buildingData.GetVillageType() != level.GetVillageType())
                {
                    return -32;
                }

                if (level.GetGameObjectManager().GetAvailableBuildingUpgradeCount(building) < 1)
                {
                    return -34;
                }

                if (!building.CanUpgrade(true))
                {
                    return -1;
                }

                LogicBoosterData boosterData = null;
                LogicResourceData buildResourceData = null;
                int cost;

                if (this.m_costType == 2)
                {
                    boosterData = buildingData.GetStartUpgradeBooster();
                    cost = GetUpgradeBoosterCost(buildingData, nextUpgradeLevel, level);

                    if (boosterData == null || !playerAvatar.HasEnoughBoosters(boosterData, cost, false, level))
                    {
                        return -1;
                    }
                }
                else
                {
                    buildResourceData = this.m_costType == 1 ? buildingData.GetAltBuildResource(nextUpgradeLevel) : buildingData.GetBuildResource(nextUpgradeLevel);
                    cost = buildingData.GetBuildCost(nextUpgradeLevel, level);

                    if (buildResourceData == null || !playerAvatar.HasEnoughResources(buildResourceData, cost, true, this, false))
                    {
                        return -1;
                    }
                }

                if (!(boosterData != null && building.IsWall() && level.GetLiveGlobalManager().IsDynamicFeatureFlagOn("WallRingUpgradeWithoutBuilder")) &&
                    (buildingData.GetConstructionTime(nextUpgradeLevel, level, 0) != 0 || workerForZeroBuildTime) && !level.HasFreeWorkers(this, -1))
                {
                    return -1;
                }

                playerAvatar.CommodityCountChangeHelper(0, (LogicData) boosterData ?? buildResourceData, -cost);
                building.SetMergeParameters(this.m_mergeTargetId, 0);
                building.StartUpgrading(true, false);

                if (boosterData != null && boosterData.IsStartAndFinishUpgrade())
                {
                    building.FinishConstruction(false, true);
                }

                return 0;
            }

            if (gameObject.GetGameObjectType() == LogicGameObjectType.TRAP)
            {
                LogicTrap trap = (LogicTrap) gameObject;
                LogicTrapData data = trap.GetTrapData();
                int nextUpgradeLevel = trap.GetUpgradeLevel() + 1;

                if (trap.IsCapitalObject())
                {
                    return -101;
                }

                if (!trap.CanUpgrade(true))
                {
                    return -1;
                }

                LogicBoosterData boosterData = null;
                int cost = 1;

                if (this.m_costType == 2)
                {
                    boosterData = LogicGamePlayUtil.GetUpgradeBoosterData(data);

                    if (boosterData == null || !playerAvatar.HasEnoughBoosters(boosterData, cost, false, level))
                    {
                        return -1;
                    }
                }
                else
                {
                    cost = data.GetBuildCost(nextUpgradeLevel, level);

                    if (!playerAvatar.HasEnoughResources(data.GetBuildResource(), cost, true, this, false))
                    {
                        return -1;
                    }
                }

                if ((data.GetConstructionTime(nextUpgradeLevel, level) != 0 || workerForZeroBuildTime) && !level.HasFreeWorkers(this, -1))
                {
                    return -1;
                }

                playerAvatar.CommodityCountChangeHelper(0, (LogicData) boosterData ?? data.GetBuildResource(), -cost);
                trap.StartUpgrading();

                if (boosterData != null && boosterData.IsStartAndFinishUpgrade())
                {
                    trap.FinishConstruction(false);
                }

                return 0;
            }

            if (gameObject.GetGameObjectType() == LogicGameObjectType.VILLAGE_OBJECT)
            {
                if (this.m_costType != 0)
                {
                    return -31;
                }

                LogicVillageObject villageObject = (LogicVillageObject) gameObject;

                if (!villageObject.CanUpgrade(true))
                {
                    return -1;
                }

                LogicVillageObjectData data = villageObject.GetVillageObjectData();
                LogicResourceData buildResourceData = data.GetBuildResource();
                int nextUpgradeLevel = villageObject.GetUpgradeLevel() + 1;
                int buildCost = data.GetBuildCost(nextUpgradeLevel);

                if (buildResourceData == null || !playerAvatar.HasEnoughResources(buildResourceData, buildCost, true, this, false))
                {
                    return -1;
                }

                if (data.IsRequiresBuilder() && (data.GetBuildTime(nextUpgradeLevel) != 0 || workerForZeroBuildTime) && !level.HasFreeWorkers(this, -1))
                {
                    return -1;
                }

                playerAvatar.CommodityCountChangeHelper(0, buildResourceData, -buildCost);
                villageObject.StartUpgrading(true);
                return 0;
            }

            return -1;
        }

        private static int IsBuildingMergeable(LogicGameObject source, LogicBuildingData data, LogicLevel level, int upgradeLevel)
        {
            LogicMergeRequirement requirement = data.GetMergeRequirements(upgradeLevel);

            if (source == null)
            {
                return -31;
            }

            if (source.GetGameObjectType() != LogicGameObjectType.BUILDING)
            {
                return -32;
            }

            LogicBuilding building = (LogicBuilding) source;

            if (building.GetBuildingData().GetVillageType() != level.GetVillageType())
            {
                return -34;
            }

            if (building.IsConstructing())
            {
                return -35;
            }

            if (building.IsCapitalObject())
            {
                return -36;
            }

            if (building.GetGearLevel() > 0)
            {
                return -37;
            }

            for (int i = 0; requirement != null && i < requirement.GetBuildings().Size(); i++)
            {
                if (building.GetBuildingData() == requirement.GetBuildings()[i] && building.GetUpgradeLevel() == requirement.GetBuildingLevels()[i] &&
                    building.GetGearLevel() == requirement.GetGearUpLevels()[i])
                {
                    return 1;
                }
            }

            return -38;
        }

        private static bool CanUpgradeVillage2TH(LogicLevel level)
        {
            return level.GetVillageType() == 1 && LogicUpgradeBuildingCommand.HasPlacedAllBuildingsInVillageType(level, 1);
        }

        private static bool CanUpgradeVillageTH(LogicLevel level)
        {
            if (level.GetVillageType() != 0)
            {
                return false;
            }

            int townHallLevel = level.GetTownHallLevel(0);

            if (townHallLevel == 0 || !LogicDataTables.GetGlobals().RequireAllBuildingsPlacedForTownHallUpgrade())
            {
                return true;
            }

            LogicBuilding heroTavern = level.GetGameObjectManagerAt(0).GetHeroTavern();

            if (heroTavern != null)
            {
                LogicDataTable heroTable = LogicDataTables.GetTable(LogicDataType.HERO);

                for (int i = 0; i < heroTable.GetItemCount(); i++)
                {
                    LogicHeroData heroData = (LogicHeroData) heroTable.GetItemAt(i);
                    int requiredLevel = heroData.GetRequiredHeroTavernLevel(0);

                    if (heroData.GetVillageType() == 0 && heroTavern.GetUpgradeLevel() < requiredLevel &&
                        heroTavern.GetBuildingData().GetMaxUpgradeLevelForTownHallLevel(townHallLevel) >= requiredLevel)
                    {
                        return false;
                    }
                }

                if (heroTavern.GetHeroTavernComponent().IsMissingPlacedFlags())
                {
                    return false;
                }
            }

            return LogicUpgradeBuildingCommand.HasPlacedAllBuildingsInVillageType(level, 0);
        }

        private static bool HasPlacedAllBuildingsInVillageType(LogicLevel level, int villageType)
        {
            if (LogicUpgradeBuildingCommand.GetUnplacedTrapsAndBuildings(level, villageType).Size() != 0)
            {
                return false;
            }

            LogicArrayList<LogicDataSlot> unplacedObjects = level.GetUnplacedBuildings();

            for (int i = 0; i < unplacedObjects.Size(); i++)
            {
                LogicData data = unplacedObjects[i].GetData();

                if ((data.GetDataType() == LogicDataType.BUILDING || data.GetDataType() == LogicDataType.TRAP) &&
                    ((LogicGameObjectData) data).GetVillageType() == villageType)
                {
                    return false;
                }
            }

            return true;
        }

        private static LogicArrayList<LogicGameObjectData> GetUnplacedTrapsAndBuildings(LogicLevel level, int villageType)
        {
            LogicArrayList<LogicGameObjectData> unplaced = new LogicArrayList<LogicGameObjectData>();
            LogicDataTable buildingTable = LogicDataTables.GetTable(LogicDataType.BUILDING);

            for (int i = 0; i < buildingTable.GetItemCount(); i++)
            {
                LogicBuildingData buildingData = (LogicBuildingData) buildingTable.GetItemAt(i);

                if (buildingData.GetVillageType() == villageType && !buildingData.IsEnableByCalendar() && !buildingData.IsWorkerBuilding() &&
                    !level.IsBuildingCapReached(buildingData, false))
                {
                    unplaced.Add(buildingData);
                }
            }

            LogicDataTable trapTable = LogicDataTables.GetTable(LogicDataType.TRAP);

            for (int i = 0; i < trapTable.GetItemCount(); i++)
            {
                LogicTrapData trapData = (LogicTrapData) trapTable.GetItemAt(i);

                if (trapData.GetVillageType() == villageType && !trapData.IsEnableByCalendar() && !level.IsTrapCapReached(trapData, false))
                {
                    unplaced.Add(trapData);
                }
            }

            return unplaced;
        }

        public int GetGameObjectId()
        {
            return this.m_gameObjectId;
        }

        public int GetCostType()
        {
            return this.m_costType;
        }

        internal static int GetUpgradeBoosterCost(LogicBuildingData building, int nextLevel, LogicLevel level)
        {
            int cost = building.GetBuildCost(nextLevel, level);
            int divisor = building.GetStartUpgradeBoosterCostDivisor(nextLevel);
            return cost > 0 && divisor > 0 ? 1 + (cost - 1) / divisor : 1;
        }
    }
}
