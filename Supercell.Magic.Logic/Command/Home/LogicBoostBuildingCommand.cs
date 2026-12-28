namespace Supercell.Magic.Logic.Command.Home
{
    using Supercell.Magic.Logic.Avatar;
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.GameObject;
    using Supercell.Magic.Logic.GameObject.Component;
    using Supercell.Magic.Logic.Helper;
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Titan.DataStream;
    using Supercell.Magic.Titan.Util;

    public sealed class LogicBoostBuildingCommand : LogicCommand
    {
        private bool m_allOfType;
        private int m_gameObjectId;
        private LogicBoosterData m_boosterData;

        public LogicBoostBuildingCommand()
        {
            // LogicBoostBuildingCommand.
        }

        public override void Decode(ByteStream stream)
        {
            base.Decode(stream);
            this.m_allOfType = stream.ReadBoolean();
            this.m_gameObjectId = stream.ReadVInt();
            this.m_boosterData = (LogicBoosterData) ByteStreamHelper.ReadDataReference(stream, LogicDataType.BOOSTER);
        }

        public override void Encode(ChecksumEncoder encoder)
        {
            base.Encode(encoder);
            encoder.WriteBoolean(this.m_allOfType);
            encoder.WriteVInt(this.m_gameObjectId);
            ByteStreamHelper.WriteDataReference(encoder, this.m_boosterData);
        }

        public override LogicCommandType GetCommandType()
        {
            return LogicCommandType.BOOST_BUILDING;
        }

        public override void Destruct()
        {
            base.Destruct();
            this.m_boosterData = null;
        }

        public override int Execute(LogicLevel level)
        {
            LogicClientAvatar playerAvatar = level.GetPlayerAvatar();
            LogicGameObjectManager gameObjectManager = level.GetGameObjectManager();
            LogicArrayList<LogicBuilding> buildings = new LogicArrayList<LogicBuilding>();

            int villageType = level.GetVillageType();

            if (this.m_boosterData != null)
            {
                if (!playerAvatar.HasEnoughBoosters(this.m_boosterData, 1, false, null))
                {
                    return -60;
                }

                int result = this.GetBuildingsForBooster(gameObjectManager, villageType, buildings);

                if (result != 0)
                {
                    return result;
                }
            }
            else
            {
                if (this.m_gameObjectId < 1)
                {
                    return -6;
                }

                LogicGameObject gameObject = gameObjectManager.GetGameObjectByID(this.m_gameObjectId);

                if (gameObject == null || gameObject.GetGameObjectType() != LogicGameObjectType.BUILDING || gameObject.GetVillageType() != villageType)
                {
                    return -7;
                }

                if (this.m_allOfType)
                {
                    LogicResourceProductionComponent resourceProductionComponent = gameObject.GetResourceProductionComponent();

                    if (resourceProductionComponent == null)
                    {
                        return -8;
                    }

                    if (villageType != 0)
                    {
                        return -9;
                    }

                    this.GetCollectors(gameObjectManager, resourceProductionComponent.GetResourceData(), buildings);
                }
                else
                {
                    buildings.Add((LogicBuilding) gameObject);
                }
            }

            if (buildings.Size() == 0)
            {
                return -10;
            }

            int cost = 0;

            for (int i = 0; i < buildings.Size(); i++)
            {
                LogicBuilding building = buildings[i];

                if (building.GetBuildingData().GetVillageType() != -1 && building.GetBuildingData().GetVillageType() != villageType)
                {
                    return -11;
                }

                if (building.IsLocked())
                {
                    return -12;
                }

                if (building.GetUnitProductionComponent() != null)
                {
                    return -13;
                }

                if (this.m_boosterData != null || building.CanBeBoosted())
                {
                    cost += building.GetBoostCost();
                }
            }

            LogicBuildingData firstBuildingData = buildings[0].GetBuildingData();

            if (this.m_boosterData != null)
            {
                if (cost <= 0 && !firstBuildingData.IsClockTower() && !firstBuildingData.IsLaboratory() && !firstBuildingData.IsPetShop())
                {
                    return -30;
                }

                playerAvatar.CommodityCountChangeHelper(0, this.m_boosterData, -1);
            }
            else if (cost > 0)
            {
                if (!playerAvatar.HasEnoughDiamonds(cost, true, level))
                {
                    return -20;
                }

                playerAvatar.UseDiamonds(cost);
            }
            else if (!firstBuildingData.IsClockTower())
            {
                return -21;
            }

            for (int i = 0; i < buildings.Size(); i++)
            {
                LogicBuilding building = buildings[i];
                int boostSecs;

                if (this.m_boosterData != null)
                {
                    building.SetBoostPause(false);
                    boostSecs = building.GetBuildingData().IsClockTower() ? LogicDataTables.GetClocktowerBoosterData().GetDuration() : building.GetMaxBoostTime();
                }
                else
                {
                    if (!building.CanBeBoosted())
                    {
                        continue;
                    }

                    boostSecs = building.GetMaxBoostTime();
                }

                building.Boost(boostSecs, this.m_boosterData != null);
                building.GetListener().RefreshState();
            }

            if (this.m_boosterData == null && cost > 0)
            {
                playerAvatar.GetChangeListener().DiamondPurchaseMade(8, firstBuildingData.GetGlobalID(), 0, cost, villageType);
            }

            return 0;
        }

        private int GetBuildingsForBooster(LogicGameObjectManager gameObjectManager, int villageType, LogicArrayList<LogicBuilding> buildings)
        {
            if (this.m_boosterData == LogicDataTables.GetBuilderBoosterData())
            {
                if (villageType != 0)
                {
                    return -1;
                }

                LogicArrayList<LogicGameObject> gameObjects = gameObjectManager.GetGameObjects(LogicGameObjectType.BUILDING);

                for (int i = 0; i < gameObjects.Size(); i++)
                {
                    LogicBuilding building = (LogicBuilding) gameObjects[i];

                    if (building.GetBuildingData().IsWorkerBuilding())
                    {
                        buildings.Add(building);
                    }
                }
            }
            else if (this.m_boosterData == LogicDataTables.GetClocktowerBoosterData())
            {
                if (villageType != 1)
                {
                    return -2;
                }

                LogicBuilding clockTower = gameObjectManager.GetClockTower();

                if (clockTower != null && !clockTower.IsConstructing() && !clockTower.IsLocked())
                {
                    buildings.Add(clockTower);
                }
            }
            else if (this.m_boosterData == LogicDataTables.GetLaboratoryBoosterData() || this.m_boosterData == LogicDataTables.GetPetShopBoosterData())
            {
                if (villageType != 0)
                {
                    return -3;
                }

                LogicBuilding building = this.m_boosterData == LogicDataTables.GetLaboratoryBoosterData() ? gameObjectManager.GetLaboratory() : gameObjectManager.GetPetShop();

                if (building != null && (!building.IsConstructing() || building.IsUpgrading()))
                {
                    buildings.Add(building);
                }
            }
            else if (this.m_boosterData == LogicDataTables.GetResourceBoosterData())
            {
                if (villageType != 0)
                {
                    return -4;
                }

                this.GetCollectors(gameObjectManager, null, buildings);
            }

            return 0;
        }

        private void GetCollectors(LogicGameObjectManager gameObjectManager, LogicResourceData resourceData, LogicArrayList<LogicBuilding> buildings)
        {
            LogicArrayList<LogicGameObject> gameObjects = gameObjectManager.GetGameObjects(LogicGameObjectType.BUILDING);

            for (int i = 0; i < gameObjects.Size(); i++)
            {
                LogicBuilding building = (LogicBuilding) gameObjects[i];
                LogicResourceProductionComponent resourceProductionComponent = building.GetResourceProductionComponent();

                if (resourceProductionComponent != null)
                {
                    if (resourceData == null || resourceProductionComponent.GetResourceData() == resourceData && building.CanBeBoosted())
                    {
                        buildings.Add(building);
                    }
                }
            }
        }
    }
}