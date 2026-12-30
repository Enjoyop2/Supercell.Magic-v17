using Supercell.Magic.Logic.Avatar;
using Supercell.Magic.Logic.Data;
using Supercell.Magic.Logic.GameObject;
using Supercell.Magic.Logic.GameObject.Component;
using Supercell.Magic.Logic.Helper;
using Supercell.Magic.Logic.Level;
using Supercell.Magic.Logic.Util;
using Supercell.Magic.Titan.DataStream;

namespace Supercell.Magic.Logic.Command.Home
{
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

			m_costType = stream.ReadVInt();
			m_temporaryResearcher = stream.ReadBoolean();
			m_unitData = ByteStreamHelper.ReadDataReference(stream) as LogicCombatItemData;
			m_gameObjectId = stream.ReadVInt();
		}

		public override void Encode(ChecksumEncoder encoder)
		{
			base.Encode(encoder);

			encoder.WriteVInt(m_costType);
			encoder.WriteBoolean(m_temporaryResearcher);
			ByteStreamHelper.WriteDataReference(encoder, m_unitData);
			encoder.WriteVInt(m_gameObjectId);
		}

		public override LogicCommandType GetCommandType()
		{
			return LogicCommandType.UPGRADE_UNIT;
		}

		public override void Destruct()
		{
			base.Destruct();

			m_gameObjectId = 0;
			m_unitData = null;
		}

		public override int Execute(LogicLevel level)
		{
			// v17.360.13 LogicUpgradeUnitCommand::execute
			if (m_unitData == null)
			{
				return -2;
			}

			LogicBuilding building = level.GetGameObjectManagerAt(m_unitData.GetVillageType()).GetGameObjectByID(m_gameObjectId) as LogicBuilding;

			if (building == null)
			{
				return -1;
			}

			LogicUnitUpgradeComponent unitUpgradeComponent = building.GetUnitUpgradeComponent();

			if (unitUpgradeComponent == null)
			{
				return -7;
			}

			if (m_temporaryResearcher && !LogicDataTables.GetGlobals().IsTemporaryResearcherAvailable(level))
			{
				return -8;
			}

			LogicUnitUpgradeSlot upgradeSlot = m_temporaryResearcher ? unitUpgradeComponent.GetTemporaryUpgradeSlot() : unitUpgradeComponent.GetUpgradeSlot();

			if (upgradeSlot == null)
			{
				return -9;
			}

			if (!upgradeSlot.CanUpgrade(m_unitData))
			{
				return -10;
			}

			LogicClientAvatar playerAvatar = level.GetPlayerAvatar();

			int upgradeLevel = playerAvatar.GetUnitUpgradeLevel(m_unitData);
			bool useBooster = m_costType == 2;
			LogicBoosterData booster = null;
			LogicResourceData resource = null;
			int cost = 0;

			if (useBooster)
			{
				booster = LogicGamePlayUtil.GetUpgradeBoosterIfHasEnough(m_unitData, playerAvatar, 1);

				if (booster == null)
					return -11;
			}
			else
			{
				cost = m_unitData.GetUpgradeCost(upgradeLevel, level);
				resource = m_unitData.GetUpgradeResource(upgradeLevel);

				if (!playerAvatar.HasEnoughResources(resource, cost, true, this, false))
					return -16;
			}

			if (m_temporaryResearcher)
			{
				int price = LogicDataTables.GetGlobals().GetTemporaryResearcherCost(m_unitData, level);

				if (price < 0)
					return useBooster ? -12 : -17;
				if (!playerAvatar.HasEnoughDiamonds(price, true, level))
					return useBooster ? -13 : -18;
				if (upgradeSlot.GetUnit() != null)
					return useBooster ? -14 : -19;

				unitUpgradeComponent.StartTempUpgrading(m_unitData);
				playerAvatar.UseDiamonds(price);
				playerAvatar.GetChangeListener().DiamondPurchaseMade(28, m_unitData.GetGlobalID(), upgradeLevel + 1, price, level.GetVillageType());
			}
			else
			{
				if (upgradeSlot.GetUnit() != null)
					return useBooster ? -15 : -20;

				unitUpgradeComponent.StartUpgrading(m_unitData);
			}

			if (useBooster)
			{
				playerAvatar.CommodityCountChangeHelper(0, booster, -1);
				playerAvatar.GetChangeListener().Slot864(booster, 7, m_unitData.GetGlobalID(), upgradeLevel + 1, 1, playerAvatar.GetBoosterCount(booster), level.GetVillageType());

				if (booster.IsStartAndFinishUpgrade())
				{
					if (m_temporaryResearcher)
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