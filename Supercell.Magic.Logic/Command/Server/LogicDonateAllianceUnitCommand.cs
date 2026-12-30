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

namespace Supercell.Magic.Logic.Command.Server
{
	public class LogicDonateAllianceUnitCommand : LogicServerCommand
	{
		private LogicLong m_streamId;
		private LogicCombatItemData m_unitData;

		private bool b_quickDonate;

		public void SetData(LogicCombatItemData data, LogicLong streamId, bool quickDonate)
		{
			m_unitData = data;
			m_streamId = streamId;
			b_quickDonate = quickDonate;
		}

		public override void Destruct()
		{
			base.Destruct();

			m_streamId = null;
			m_unitData = null;
		}

		public override void Decode(ByteStream stream)
		{
			m_streamId = stream.ReadLong();
			int combatItemType = stream.ReadInt();
			m_unitData = (LogicCombatItemData)ByteStreamHelper.ReadDataReference(
				stream, combatItemType == LogicCombatItemData.COMBAT_ITEM_TYPE_CHARACTER || combatItemType == LogicCombatItemData.COMBAT_ITEM_TYPE_SIEGE_MACHINE
					? LogicDataType.CHARACTER
					: LogicDataType.SPELL);
			b_quickDonate = stream.ReadBoolean();

			base.Decode(stream);
		}

		public override void Encode(ChecksumEncoder encoder)
		{
			encoder.WriteLong(m_streamId);
			encoder.WriteInt(m_unitData.GetCombatItemType());
			ByteStreamHelper.WriteDataReference(encoder, m_unitData);
			encoder.WriteBoolean(b_quickDonate);

			base.Encode(encoder);
		}

		public override int Execute(LogicLevel level)
		{
			if (m_unitData.GetVillageType() != 0)
			{
				return -45;
			}

			LogicClientAvatar playerAvatar = level.GetPlayerAvatar();

			if (playerAvatar == null)
			{
				return 0;
			}

			if (!m_unitData.CanBeDonated())
			{
				return -91;
			}

			LogicGameObjectManager gameObjectManager = level.GetGameObjectManagerAt(0);
			LogicUnitProduction unitProduction = gameObjectManager.GetUnitProduction(m_unitData.GetProductionQueueType());

			int upgLevel = playerAvatar.GetUnitUpgradeLevel(m_unitData);
			int cost = b_quickDonate ? LogicCalendarEventGemDonation.GetDonateCost(level, m_unitData) : m_unitData.GetDonateCost();
			bool armyLoadouts = !b_quickDonate && level.GetLiveGlobalManager().IsArmyLoadoutsEnabled();
			bool inFinishedQueue = !b_quickDonate && !armyLoadouts && unitProduction.GetWaitingForSpaceUnitCount(m_unitData) > 0;
			LogicResourceData donationResource = null;
			bool canDonate = upgLevel >= m_unitData.GetMinDonationLevel();

			if (b_quickDonate)
			{
				canDonate = canDonate && playerAvatar.HasEnoughDiamonds(cost, true, level) &&
							m_unitData.IsUnlockedForProductionHouseLevel(gameObjectManager.GetHighestBuildingLevel(m_unitData.GetProductionHouseData()), level) &&
							level.GetSuperLicencesManager().CouldBeAllowed(m_unitData) &&
							LogicDataTables.GetGlobals().EnableQuickDonate();
			}
			else if (armyLoadouts)
			{
				// The troops of the army stay: a donated unit is paid with the resource that upgrades it.
				donationResource = m_unitData.GetUpgradeResource(upgLevel);
				cost *= donationResource == LogicDataTables.GetDarkElixirData()
					? LogicDataTables.GetGlobals().GetDarkElixirDonationPerGemMultiplier()
					: LogicDataTables.GetGlobals().GetElixirDonationPerGemMultiplier();

				canDonate = canDonate && playerAvatar.GetResourceCount(donationResource) >= cost &&
							m_unitData.IsUnlockedForProductionHouseLevel(gameObjectManager.GetHighestBuildingLevel(m_unitData.GetProductionHouseData()), level) &&
							level.GetSuperLicencesManager().CouldBeAllowed(m_unitData);
			}
			else
			{
				canDonate = canDonate && (inFinishedQueue || playerAvatar.GetUnitCount(m_unitData) > 0);
			}

			if (!canDonate)
			{
				playerAvatar.GetChangeListener().AllianceUnitDonateFailed(m_unitData, upgLevel, m_streamId, b_quickDonate);
				return 0;
			}

			if (m_unitData.GetCombatItemType() == LogicCombatItemData.COMBAT_ITEM_TYPE_CHARACTER || m_unitData.GetCombatItemType() == LogicCombatItemData.COMBAT_ITEM_TYPE_SIEGE_MACHINE)
			{
				playerAvatar.XpGainHelper(((LogicCharacterData)m_unitData).GetDonateXP());
				level.GetActionsTracker().AllianceUnitDonated((LogicCharacterData)m_unitData);
			}
			else
			{
				playerAvatar.XpGainHelper(m_unitData.GetHousingSpace() * LogicDataTables.GetGlobals().GetDarkSpellDonationXP());
				level.GetActionsTracker().AllianceSpellDonated((LogicSpellData)m_unitData);
			}

			playerAvatar.GetChangeListener().AllianceUnitDonateOk(m_unitData, upgLevel, m_streamId, b_quickDonate);

			if (b_quickDonate)
			{
				playerAvatar.UseDiamonds(cost);
				playerAvatar.GetChangeListener().DiamondPurchaseMade(12, m_unitData.GetGlobalID(), 0, cost, level.GetVillageType());

				return 0;
			}

			if (armyLoadouts)
			{
				playerAvatar.CommodityCountChangeHelper(0, donationResource, -cost);
				return 0;
			}

			if (!inFinishedQueue)
			{
				playerAvatar.CommodityCountChangeHelper(0, m_unitData, -1);
			}

			if (level.GetState() == 1 || level.GetState() == 3)
			{
				if (inFinishedQueue)
				{
					unitProduction.RemoveTrainedUnit(m_unitData);
				}
				else
				{
					LogicArrayList<LogicComponent> components = level.GetComponentManagerById(0).GetComponents(LogicComponentType.UNIT_STORAGE);

					for (int i = 0; i < components.Size(); i++)
					{
						LogicUnitStorageComponent unitStorageComponent = (LogicUnitStorageComponent)components[i];
						int idx = unitStorageComponent.GetUnitTypeIndex(m_unitData);

						if (idx != -1 && unitStorageComponent.GetUnitCount(idx) > 0)
						{
							unitStorageComponent.RemoveUnits(m_unitData, 1);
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