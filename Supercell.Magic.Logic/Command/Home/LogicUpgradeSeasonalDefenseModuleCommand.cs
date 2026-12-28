namespace Supercell.Magic.Logic.Command.Home
{
    using Supercell.Magic.Logic.Avatar;
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.GameObject;
    using Supercell.Magic.Logic.GameObject.Component;
    using Supercell.Magic.Logic.Helper;
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Logic.Util;
    using Supercell.Magic.Titan.DataStream;

    /// <summary>Starts the next level of one module of a seasonal defense, for a resource or with a hammer.</summary>
    public sealed class LogicUpgradeSeasonalDefenseModuleCommand : LogicCommand
    {
        private int m_costType;
        private int m_gameObjectId;
        private LogicSeasonalDefenseModuleData m_moduleData;

        public override void Decode(ByteStream stream)
        {
            // v17.360.13 LogicUpgradeSeasonalDefenseModuleCommand::decode (0x100957A18)
            base.Decode(stream);
            this.m_costType = stream.ReadVInt();
            this.m_gameObjectId = stream.ReadVInt();
            this.m_moduleData = (LogicSeasonalDefenseModuleData) ByteStreamHelper.ReadDataReference(stream, LogicDataType.SEASONAL_DEFENSE_MODULE);
        }

        public override void Encode(ChecksumEncoder encoder)
        {
            base.Encode(encoder);
            encoder.WriteVInt(this.m_costType);
            encoder.WriteVInt(this.m_gameObjectId);
            ByteStreamHelper.WriteDataReference(encoder, this.m_moduleData);
        }

        public override LogicCommandType GetCommandType()
        {
            return LogicCommandType.UPGRADE_SEASONAL_DEFENSE_MODULE;
        }

        public override int Execute(LogicLevel level)
        {
            // v17.360.13 LogicUpgradeSeasonalDefenseModuleCommand::execute (0x1009576DC)
            LogicGameObject gameObject = level.GetGameObjectManager().GetGameObjectByID(this.m_gameObjectId);
            LogicSeasonalDefenseComponent seasonalDefenseComponent = gameObject?.GetSeasonalDefenseComponent();

            if (seasonalDefenseComponent == null)
            {
                return -5;
            }

            if (this.m_moduleData == null)
            {
                return -4;
            }

            LogicClientAvatar playerAvatar = level.GetPlayerAvatar();
            LogicSeasonalDefenseModule module = seasonalDefenseComponent.GetLogicModule(this.m_moduleData);

            if (module == null)
            {
                return -9;
            }

            if (module.IsAtMaxLevel())
            {
                return -6;
            }

            if (!seasonalDefenseComponent.CanStartUpgradingModule(this.m_moduleData))
            {
                return -8;
            }

            if (this.m_costType == 2)
            {
                LogicBoosterData boosterData = LogicGamePlayUtil.GetUpgradeBoosterIfHasEnough(gameObject.GetData(), playerAvatar, 1);

                if (boosterData == null)
                {
                    return -1;
                }

                if (!level.HasFreeWorkers(this, -1))
                {
                    return -2;
                }

                playerAvatar.CommodityCountChangeHelper(0, boosterData, -1);
                seasonalDefenseComponent.StartUpgrading(this.m_moduleData);

                if (boosterData.IsStartAndFinishUpgrade())
                {
                    seasonalDefenseComponent.FinishUpgrading(this.m_moduleData, true);
                }

                return 0;
            }

            int nextLevel = module.GetNextLevel();
            int upgradeCost = LogicGamePlayUtil.CalcBuildingCostWithDiscounts(this.m_moduleData.GetBuildCost(nextLevel), level, gameObject.GetData(), nextLevel);

            if (!playerAvatar.HasEnoughResources(this.m_moduleData.GetBuildResource(), upgradeCost, true, this, false))
            {
                return -3;
            }

            if (!level.HasFreeWorkers(this, -1))
            {
                return -2;
            }

            playerAvatar.CommodityCountChangeHelper(0, this.m_moduleData.GetBuildResource(), -upgradeCost);
            seasonalDefenseComponent.StartUpgrading(this.m_moduleData);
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

        public LogicSeasonalDefenseModuleData GetModuleData()
        {
            return this.m_moduleData;
        }
    }
}
