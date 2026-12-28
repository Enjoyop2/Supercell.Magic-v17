namespace Supercell.Magic.Logic.Command.Home
{
    using Supercell.Magic.Logic.Avatar;
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.GameObject;
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Logic.Util;
    using Supercell.Magic.Titan.DataStream;

    public sealed class LogicUpgradeMiniLevelCommand : LogicCommand
    {
        private int m_costType;
        private int m_gameObjectId;

        public override void Decode(ByteStream stream)
        {
            // v17.360.13 LogicUpgradeMiniLevelCommand::decode
            base.Decode(stream);
            this.m_costType = stream.ReadVInt();
            this.m_gameObjectId = stream.ReadVInt();
        }

        public override void Encode(ChecksumEncoder encoder)
        {
            base.Encode(encoder);
            encoder.WriteVInt(this.m_costType);
            encoder.WriteVInt(this.m_gameObjectId);
        }

        public override LogicCommandType GetCommandType()
        {
            return LogicCommandType.UPGRADE_MINI_LEVEL;
        }

        public override int Execute(LogicLevel level)
        {
            // v17.360.13 LogicUpgradeMiniLevelCommand::execute (0x100954B14)
            LogicGameObject gameObject = level.GetGameObjectManager().GetGameObjectByID(this.m_gameObjectId);

            if (gameObject == null)
            {
                return -9;
            }

            if (gameObject.GetGameObjectType() != LogicGameObjectType.BUILDING)
            {
                return -8;
            }

            LogicBuilding building = (LogicBuilding) gameObject;

            if (!building.CanUpgradeMiniLevel())
            {
                return -4;
            }

            LogicMiniLevelData miniLevelData = building.GetBuildingData().GetMiniLevelData();
            LogicClientAvatar playerAvatar = level.GetPlayerAvatar();
            int nextLevel = building.GetMiniLevel() + 1;
            bool needsWorker = miniLevelData.GetUpgradeTime(nextLevel, level) != 0 || LogicDataTables.GetGlobals().WorkerForZeroBuilTime();

            if (this.m_costType == 2)
            {
                LogicBoosterData boosterData = LogicGamePlayUtil.GetUpgradeBoosterData(miniLevelData);

                if (boosterData == null)
                {
                    return -5;
                }

                if (!playerAvatar.HasEnoughBoosters(boosterData, 1, false, level))
                {
                    return -6;
                }

                if (needsWorker && !level.HasFreeWorkers(this, -1))
                {
                    return -7;
                }

                playerAvatar.CommodityCountChangeHelper(0, boosterData, -1);
                building.StartUpgrading(true, false, true);

                if (boosterData.IsStartAndFinishUpgrade())
                {
                    building.FinishConstruction(false, true);
                    return 0;
                }
            }
            else if (this.m_costType == 0)
            {
                LogicResourceData buildResource = miniLevelData.GetBuildResource();

                if (buildResource == null)
                {
                    return -11;
                }

                int upgradeCost = miniLevelData.GetUpgradeCost(nextLevel, level);

                if (!playerAvatar.HasEnoughResources(buildResource, upgradeCost, true, this, false))
                {
                    return -12;
                }

                if (needsWorker && !level.HasFreeWorkers(this, -1))
                {
                    return -13;
                }

                playerAvatar.CommodityCountChangeHelper(0, buildResource, -upgradeCost);
                building.StartUpgrading(true, false, true);
            }
            else
            {
                return -14;
            }

            building.GetListener().RefreshState();
            return 0;
        }

        public int GetGameObjectId()
        {
            return this.m_gameObjectId;
        }

        public int GetCostType()
        {
            return this.m_costType;
        }
    }
}
