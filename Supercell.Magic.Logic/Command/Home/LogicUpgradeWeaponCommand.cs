using Supercell.Magic.Logic.Avatar;
using Supercell.Magic.Logic.Data;
using Supercell.Magic.Logic.GameObject;
using Supercell.Magic.Logic.GameObject.Component;
using Supercell.Magic.Logic.Level;
using Supercell.Magic.Titan.DataStream;

namespace Supercell.Magic.Logic.Command.Home
{
	public sealed class LogicUpgradeWeaponCommand : LogicCommand
	{
		private int i_costType;
		private int i_gameObjectId;

		public override void Decode(ByteStream stream)
		{
			// v17.360.13 LogicUpgradeWeaponCommand::decode
			base.Decode(stream);
			i_costType = stream.ReadVInt();
			i_gameObjectId = stream.ReadVInt();
		}

		public override void Encode(ChecksumEncoder encoder)
		{
			base.Encode(encoder);
			encoder.WriteVInt(i_costType);
			encoder.WriteVInt(i_gameObjectId);
		}

		public override LogicCommandType GetCommandType()
		{
			return LogicCommandType.UPGRADE_WEAPON;
		}

		public override int Execute(LogicLevel level)
		{
			// v17.360.13 LogicUpgradeWeaponCommand::execute (0x10095B074)
			LogicGameObject gameObject = level.GetGameObjectManager().GetGameObjectByID(i_gameObjectId);

			if (gameObject != null && gameObject.GetGameObjectType() == LogicGameObjectType.BUILDING && gameObject.IsCapitalObject())
			{
				return -2;
			}

			LogicWeaponComponent weaponComponent = gameObject?.GetWeaponComponent();

			if (weaponComponent == null || !weaponComponent.CanUpgrade())
			{
				return -1;
			}

			LogicClientAvatar playerAvatar = level.GetPlayerAvatar();
			LogicWeaponData weaponData = weaponComponent.GetWeaponData();
			int nextLevel = weaponComponent.GetWeaponLevel() + 1;
			LogicWeaponComponentData componentData = weaponData.GetComponentData(nextLevel);
			LogicBoosterData boosterData = null;
			LogicResourceData upgradeResource = null;
			int cost;

			if (i_costType == 2)
			{
				boosterData = weaponData.GetStartUpgradeBooster();
				cost = weaponData.GetStartUpgradeBoosterCost();

				if (boosterData == null || !playerAvatar.HasEnoughBoosters(boosterData, cost, false, level))
				{
					return -1;
				}
			}
			else
			{
				upgradeResource = componentData.GetUpgradeResource();
				cost = componentData.GetUpgradeCost(level, weaponData, nextLevel);

				if (upgradeResource == null || !playerAvatar.HasEnoughResources(upgradeResource, cost, true, this, false))
				{
					return -1;
				}
			}

			if ((componentData.GetUpgradeTime(level, weaponData, nextLevel) != 0 || LogicDataTables.GetGlobals().WorkerForZeroBuilTime()) && !level.HasFreeWorkers(this, -1))
			{
				return -1;
			}

			playerAvatar.CommodityCountChangeHelper(0, (LogicData)boosterData ?? upgradeResource, -cost);
			weaponComponent.StartUpgrade(true);

			if (boosterData != null && boosterData.IsStartAndFinishUpgrade())
			{
				weaponComponent.FinishUpgrade(false, true);
			}

			return 0;
		}

		public int GetGameObjectId()
		{
			return i_gameObjectId;
		}

		public int GetCostType()
		{
			return i_costType;
		}
	}
}