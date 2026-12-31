namespace Supercell.Magic.Logic.Command.Home
{
    using Supercell.Magic.Logic.Avatar;
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.GameObject.Component;
    using Supercell.Magic.Logic.GameObject;
    using Supercell.Magic.Logic.Helper;
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Logic.Util;
    using Supercell.Magic.Titan.DataStream;

    public sealed class LogicUpgradeHeroCommand : LogicCommand
    {
        private int m_costType;
        private int m_gameObjectId;
        private LogicHeroData m_heroData;

        public LogicUpgradeHeroCommand()
        {
            // LogicUpgradeHeroCommand.
        }

        public override void Decode(ByteStream stream)
        {
            base.Decode(stream);
            this.m_heroData = (LogicHeroData) ByteStreamHelper.ReadDataReference(stream, LogicDataType.HERO);
            this.m_costType = stream.ReadVInt();
            this.m_gameObjectId = stream.ReadVInt();
        }

        public override void Encode(ChecksumEncoder encoder)
        {
            base.Encode(encoder);
            ByteStreamHelper.WriteDataReference(encoder, this.m_heroData);
            encoder.WriteVInt(this.m_costType);
            encoder.WriteVInt(this.m_gameObjectId);
        }

        public override LogicCommandType GetCommandType()
        {
            return LogicCommandType.UPGRADE_HERO;
        }

        public override void Destruct()
        {
            base.Destruct();
        }

        public override int Execute(LogicLevel level)
        {
            LogicBuilding heroTavern = null;
            LogicHeroBaseComponent heroBaseComponent = null;
            LogicHeroData heroData = this.m_heroData;

            if (heroData != null)
            {
                if (level.GetVillageType() != 0)
                {
                    return -9;
                }

                heroTavern = level.GetGameObjectManagerAt(0).GetHeroTavern();

                if (heroTavern == null)
                {
                    return -11;
                }

                if (heroTavern.IsLocked())
                {
                    return -12;
                }

                int village = heroTavern.GetBuildingData().GetVillageType();
                if (village != -1 && village != level.GetVillageType())
                    return -13;
                var tavern = heroTavern.GetHeroTavernComponent();
                if (tavern == null)
                    return -14;
                if (!tavern.CanStartUpgradingHero(heroData))
                {
                    return -15;
                }
            }
            else
            {
                LogicGameObject gameObject = level.GetGameObjectManager().GetGameObjectByID(this.m_gameObjectId);

                if (gameObject == null || gameObject.GetGameObjectType() != LogicGameObjectType.BUILDING)
                {
                    return -4;
                }

                LogicBuilding building = (LogicBuilding) gameObject;

                if (building.IsLocked())
                {
                    return -5;
                }

                int village = building.GetBuildingData().GetVillageType();
                if (village != -1 && village != level.GetVillageType())
                    return -6;

                heroBaseComponent = building.GetHeroBaseComponent();

                if (heroBaseComponent == null)
                {
                    return -7;
                }

                if (!heroBaseComponent.CanStartUpgrading(true))
                {
                    return -8;
                }

                heroData = heroBaseComponent.GetHeroData();
            }

            LogicClientAvatar playerAvatar = level.GetPlayerAvatar();
            LogicBoosterData boosterData = null;

            if (this.m_costType == 2)
            {
                boosterData = LogicGamePlayUtil.GetUpgradeBoosterIfHasEnough(heroData, playerAvatar, 1);

                if (boosterData == null)
                {
                    return -1;
                }

                if (!level.HasFreeWorkers(this, -1))
                {
                    return -2;
                }

                playerAvatar.CommodityCountChangeHelper(0, boosterData, -1);
            }
            else
            {
                int upgradeLevel = playerAvatar.GetUnitUpgradeLevel(heroData);
                int upgradeCost = heroData.GetUpgradeCost(upgradeLevel, level);
                LogicResourceData upgradeResourceData = heroData.GetUpgradeResource(upgradeLevel);

                if (!playerAvatar.HasEnoughResources(upgradeResourceData, upgradeCost, true, this, false))
                {
                    return -3;
                }

                if (!level.HasFreeWorkers(this, -1))
                {
                    return -2;
                }

                playerAvatar.CommodityCountChangeHelper(0, upgradeResourceData, -upgradeCost);
            }

            bool finish = boosterData != null && boosterData.IsStartAndFinishUpgrade();

            if (heroTavern != null)
            {
                heroTavern.GetHeroTavernComponent().StartUpgradingHero(heroData);

                if (finish)
                {
                    heroTavern.GetHeroTavernComponent().FinishUpgradingHero(heroData);
                }
            }
            else
            {
                heroBaseComponent.StartUpgrading();

                if (finish)
                {
                    heroBaseComponent.FinishUpgrading();
                }
            }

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

        public LogicHeroData GetHeroData()
        {
            return this.m_heroData;
        }
    }
}