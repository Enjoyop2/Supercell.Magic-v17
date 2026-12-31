namespace Supercell.Magic.Logic.Command.Server
{
    using Supercell.Magic.Logic.Avatar;
    using Supercell.Magic.Logic.Calendar;
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.GameObject;
    using Supercell.Magic.Logic.GameObject.Component;
    using Supercell.Magic.Logic.Helper;
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Logic.Unit;
    using Supercell.Magic.Titan.DataStream;
    using Supercell.Magic.Titan.Math;
    using Supercell.Magic.Titan.Util;

    public class LogicDonateAllianceUnitCommand : LogicServerCommand
    {
        private LogicLong m_streamId;
        private LogicCombatItemData m_unitData;

        private bool m_quickDonate;

        public void SetData(LogicCombatItemData data, LogicLong streamId, bool quickDonate)
        {
            this.m_unitData = data;
            this.m_streamId = streamId;
            this.m_quickDonate = quickDonate;
        }

        public override void Destruct()
        {
            base.Destruct();

            this.m_streamId = null;
            this.m_unitData = null;
        }

        public override void Decode(ByteStream stream)
        {
            this.m_streamId = stream.ReadLong();
            int combatItemType = stream.ReadInt();
            this.m_unitData = (LogicCombatItemData) ByteStreamHelper.ReadDataReference(
                stream, combatItemType == LogicCombatItemData.COMBAT_ITEM_TYPE_CHARACTER || combatItemType == LogicCombatItemData.COMBAT_ITEM_TYPE_SIEGE_MACHINE
                    ? LogicDataType.CHARACTER
                    : LogicDataType.SPELL);
            this.m_quickDonate = stream.ReadBoolean();

            base.Decode(stream);
        }

        public override void Encode(ChecksumEncoder encoder)
        {
            encoder.WriteLong(this.m_streamId);
            encoder.WriteInt(this.m_unitData.GetCombatItemType());
            ByteStreamHelper.WriteDataReference(encoder, this.m_unitData);
            encoder.WriteBoolean(this.m_quickDonate);

            base.Encode(encoder);
        }

        public override int Execute(LogicLevel level)
        {
            if (this.m_unitData.GetVillageType() != 0)
            {
                return -45;
            }

            LogicClientAvatar playerAvatar = level.GetPlayerAvatar();

            if (playerAvatar == null)
            {
                return 0;
            }

            if (!this.m_unitData.CanBeDonated())
            {
                return -91;
            }

            LogicGameObjectManager gameObjectManager = level.GetGameObjectManagerAt(0);
            LogicUnitProduction unitProduction = gameObjectManager.GetUnitProduction(this.m_unitData.GetProductionQueueType());

            int upgLevel = playerAvatar.GetUnitUpgradeLevel(this.m_unitData);
            int cost = this.m_quickDonate ? LogicCalendarEventGemDonation.GetDonateCost(level, this.m_unitData) : this.m_unitData.GetDonateCost();
            bool armyLoadouts = !this.m_quickDonate && level.GetLiveGlobalManager().IsArmyLoadoutsEnabled();
            bool inFinishedQueue = !this.m_quickDonate && !armyLoadouts && unitProduction != null && unitProduction.GetWaitingForSpaceUnitCount(this.m_unitData) > 0;
            LogicResourceData donationResource = null;
            bool canDonate = upgLevel >= this.m_unitData.GetMinDonationLevel();

            if (this.m_quickDonate)
            {
                canDonate = canDonate && playerAvatar.HasEnoughDiamonds(cost, true, level) &&
                            this.m_unitData.IsUnlockedForProductionHouseLevel(gameObjectManager.GetHighestBuildingLevel(this.m_unitData.GetProductionHouseData()), level) &&
                            level.GetSuperLicencesManager().CouldBeAllowed(this.m_unitData) &&
                            LogicDataTables.GetGlobals().EnableQuickDonate();
            }
            else if (armyLoadouts)
            {
                donationResource = this.m_unitData.GetUpgradeResource(upgLevel);
                cost *= donationResource == LogicDataTables.GetDarkElixirData()
                    ? LogicDataTables.GetGlobals().GetDarkElixirDonationPerGemMultiplier()
                    : LogicDataTables.GetGlobals().GetElixirDonationPerGemMultiplier();

                canDonate = canDonate && donationResource != null && playerAvatar.GetResourceCount(donationResource) >= cost &&
                            this.m_unitData.IsUnlockedForProductionHouseLevel(gameObjectManager.GetHighestBuildingLevel(this.m_unitData.GetProductionHouseData()), level) &&
                            level.GetSuperLicencesManager().CouldBeAllowed(this.m_unitData);
            }
            else
            {
                canDonate = canDonate && (inFinishedQueue || playerAvatar.GetUnitCount(this.m_unitData) > 0);
            }

            if (!canDonate)
            {
                playerAvatar.GetChangeListener().AllianceUnitDonateFailed(this.m_unitData, upgLevel, this.m_streamId, this.m_quickDonate);
                return 0;
            }

            playerAvatar.XpGainHelper(this.m_unitData.GetDonateXP());

            if (this.m_unitData.GetCombatItemType() == LogicCombatItemData.COMBAT_ITEM_TYPE_CHARACTER || this.m_unitData.GetCombatItemType() == LogicCombatItemData.COMBAT_ITEM_TYPE_SIEGE_MACHINE)
            {
                level.GetActionsTracker().AllianceUnitDonated((LogicCharacterData) this.m_unitData, this.m_streamId);
                level.GetGameListener().AllianceUnitDonated(this.m_streamId, this.m_unitData);
            }
            else
            {
                level.GetActionsTracker().AllianceSpellDonated((LogicSpellData) this.m_unitData);
            }

            playerAvatar.GetChangeListener().AllianceUnitDonateOk(this.m_unitData, upgLevel, this.m_streamId, this.m_quickDonate);

            if (this.m_quickDonate)
            {
                playerAvatar.UseDiamonds(cost);
                playerAvatar.GetChangeListener().DiamondPurchaseMade(12, this.m_unitData.GetGlobalID(), 0, cost, level.GetVillageType(), -1, -1);
            }
            else if (armyLoadouts)
            {
                playerAvatar.CommodityCountChangeHelper(0, donationResource, -cost);
            }

            if (!this.m_quickDonate && !armyLoadouts && !inFinishedQueue)
            {
                playerAvatar.CommodityCountChangeHelper(0, this.m_unitData, -1);
            }

            if (level.GetState() == 1 || level.GetState() == 3)
            {
                int queue = this.m_unitData.GetProductionQueueType();
                if (this.m_quickDonate || armyLoadouts)
                {
                    if (queue == 0 || queue == 3)
                        gameObjectManager.GetHighestBuilding(this.m_unitData.GetProductionHouseData())?.GetListener()?.UnitDonated(this.m_unitData, upgLevel);
                }
                else if (inFinishedQueue)
                {
                    unitProduction.RemoveTrainedUnit(this.m_unitData);

                    if ((queue == 0 || queue == 3) && LogicDataTables.GetGlobals().UseTroopWalksOutFromTraining())
                    {
                        LogicBuilding selected = null;
                        var components = gameObjectManager.GetComponentManager().GetComponents(LogicComponentType.UNIT_PRODUCTION);
                        for (int i = 0; i < components.Size(); i++)
                        {
                            var production = (LogicUnitProductionComponent) components[i];
                            if (production.GetParent() is not LogicBuilding building || building.IsLocked() || production.GetProductionType() != 0 ||
                                building.GetBuildingData().GetProducesUnitsOfType() != this.m_unitData.GetUnitOfType() || building.IsConstructing() ||
                                !this.m_unitData.IsUnlockedForProductionHouseLevel(building.GetUpgradeLevel(), level))
                                continue;

                            if (selected == null || building.Rand(playerAvatar.GetExpPoints()) % 1000 > 750)
                                selected = building;
                        }
                        selected?.GetListener()?.UnitDonated(this.m_unitData, upgLevel);
                    }
                }
                else
                {
                    LogicArrayList<LogicComponent> components = level.GetComponentManagerById(0).GetComponents(LogicComponentType.UNIT_STORAGE);

                    for (int i = 0; i < components.Size(); i++)
                    {
                        LogicUnitStorageComponent unitStorageComponent = (LogicUnitStorageComponent) components[i];
                        int idx = unitStorageComponent.GetUnitTypeIndex(this.m_unitData);

                        if (idx != -1 && unitStorageComponent.GetUnitCount(idx) > 0)
                        {
                            if (queue == 0 || queue == 3)
                                unitStorageComponent.GetParent().GetListener()?.UnitRemoved(this.m_unitData);
                            unitStorageComponent.RemoveUnits(this.m_unitData, 1);
                            unitProduction.MergeSlots();
                            unitProduction.UnitRemoved();

                            break;
                        }
                    }
                }
            }

            return 0;
        }

        public override LogicCommandType GetCommandType()
        {
            return LogicCommandType.DONATE_ALLIANCE_UNIT;
        }
    }
}