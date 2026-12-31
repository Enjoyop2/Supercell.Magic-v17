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

    public sealed class LogicUpgradeUnitCommand : LogicCommand
    {
        private LogicCombatItemData m_unitData;
        private int m_costType;
        private int m_gameObjectId;
        private bool m_temporaryResearcher;

        public LogicUpgradeUnitCommand()
        {
            // LogicUpgradeUnitCommand.
        }

        public override void Decode(ByteStream stream)
        {
            base.Decode(stream);

            this.m_unitData = ByteStreamHelper.ReadDataReference(stream) as LogicCombatItemData;
            this.m_gameObjectId = stream.ReadVInt();
            this.m_costType = stream.ReadVInt();
            this.m_temporaryResearcher = stream.ReadBoolean();
        }

        public override void Encode(ChecksumEncoder encoder)
        {
            base.Encode(encoder);

            ByteStreamHelper.WriteDataReference(encoder, this.m_unitData);
            encoder.WriteVInt(this.m_gameObjectId);
            encoder.WriteVInt(this.m_costType);
            encoder.WriteBoolean(this.m_temporaryResearcher);
        }

        public override LogicCommandType GetCommandType()
        {
            return LogicCommandType.UPGRADE_UNIT;
        }

        public override void Destruct()
        {
            base.Destruct();

            this.m_gameObjectId = 0;
            this.m_unitData = null;
        }

        public override int Execute(LogicLevel level)
        {
            if (this.m_unitData == null)
            {
                return -2;
            }

            LogicBuilding building = level.GetGameObjectManagerAt(this.m_unitData.GetVillageType()).GetGameObjectByID(this.m_gameObjectId) as LogicBuilding;

            if (building == null)
            {
                return -1;
            }

            LogicDataType dataType = this.m_unitData.GetDataType();
            switch (this.m_unitData.GetProductionQueueType())
            {
                case LogicCombatItemData.COMBAT_ITEM_TYPE_CHARACTER:
                case LogicCombatItemData.COMBAT_ITEM_TYPE_SIEGE_MACHINE:
                    if (dataType != LogicDataType.CHARACTER)
                        return -3;
                    break;
                case LogicCombatItemData.COMBAT_ITEM_TYPE_SPELL:
                    if (dataType != LogicDataType.SPELL)
                        return -4;
                    break;
                case LogicCombatItemData.COMBAT_ITEM_TYPE_PET:
                    if (dataType != LogicDataType.PET)
                        return -5;
                    break;
                default:
                    return -6;
            }

            LogicUnitUpgradeComponent unitUpgradeComponent = building.GetUnitUpgradeComponent();

            if (unitUpgradeComponent == null)
            {
                return -7;
            }

            if (this.m_temporaryResearcher && !LogicDataTables.GetGlobals().IsTemporaryResearcherAvailable(level))
            {
                return -8;
            }

            LogicUnitUpgradeSlot upgradeSlot = this.m_temporaryResearcher ? unitUpgradeComponent.GetTemporaryUpgradeSlot() : unitUpgradeComponent.GetUpgradeSlot();

            if (upgradeSlot == null)
            {
                return -9;
            }

            if (!upgradeSlot.CanUpgrade(this.m_unitData))
            {
                return -10;
            }

            LogicClientAvatar playerAvatar = level.GetPlayerAvatar();

            int upgradeLevel = playerAvatar.GetUnitUpgradeLevel(this.m_unitData);
            bool useBooster = this.m_costType == 2;
            LogicBoosterData booster = null;
            LogicResourceData resource = null;
            int cost = 0;

            if (useBooster)
            {
                booster = LogicGamePlayUtil.GetUpgradeBoosterIfHasEnough(this.m_unitData, playerAvatar, 1);

                if (booster == null)
                    return -11;
            }
            else
            {
                cost = this.m_unitData.GetUpgradeCost(upgradeLevel, level);
                resource = this.m_unitData.GetUpgradeResource(upgradeLevel);

                if (!playerAvatar.HasEnoughResources(resource, cost, true, this, false))
                    return -16;
            }

            if (this.m_temporaryResearcher)
            {
                int price = LogicDataTables.GetGlobals().GetTemporaryResearcherCost(this.m_unitData, level, this.m_costType);

                if (price < 0)
                    return useBooster ? -12 : -17;
                if (!playerAvatar.HasEnoughDiamonds(price, true, level))
                    return useBooster ? -13 : -18;
                if (upgradeSlot.GetUnit() != null)
                    return useBooster ? -14 : -19;

                unitUpgradeComponent.StartTempUpgrading(this.m_unitData);
                playerAvatar.UseDiamonds(price);
                playerAvatar.GetChangeListener().DiamondPurchaseMade(28, this.m_unitData.GetGlobalID(), upgradeLevel + 1, price, level.GetVillageType());
            }
            else
            {
                if (upgradeSlot.GetUnit() != null)
                    return useBooster ? -15 : -20;

                unitUpgradeComponent.StartUpgrading(this.m_unitData);
            }

            if (useBooster)
            {
                playerAvatar.CommodityCountChangeHelper(0, booster, -1);
                playerAvatar.GetChangeListener().BoosterUsed(booster, 7, this.m_unitData.GetGlobalID(), upgradeLevel + 1, 1, playerAvatar.GetBoosterCount(booster), level.GetVillageType());

                if (booster.IsStartAndFinishUpgrade())
                {
                    if (this.m_temporaryResearcher)
                        unitUpgradeComponent.FinishTempUpgrading(true);
                    else
                        unitUpgradeComponent.FinishUpgrading(true);
                }
            }
            else
            {
                playerAvatar.CommodityCountChangeHelper(0, resource, -cost);
            }

            return 0;
        }
    }
}