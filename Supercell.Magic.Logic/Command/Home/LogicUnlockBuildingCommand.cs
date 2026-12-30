using Supercell.Magic.Logic.Avatar;
using Supercell.Magic.Logic.Data;
using Supercell.Magic.Logic.GameObject;
using Supercell.Magic.Logic.Level;
using Supercell.Magic.Titan.DataStream;

namespace Supercell.Magic.Logic.Command.Home
{
	public sealed class LogicUnlockBuildingCommand : LogicCommand
	{
		private int i_gameObjectId;

		public LogicUnlockBuildingCommand()
		{
			// LogicUnlockBuildingCommand.
		}

		public LogicUnlockBuildingCommand(int gameObjectId)
		{
			i_gameObjectId = gameObjectId;
		}

		public override void Decode(ByteStream stream)
		{
			i_gameObjectId = stream.ReadInt();
			base.Decode(stream);
		}

		public override void Encode(ChecksumEncoder encoder)
		{
			encoder.WriteInt(i_gameObjectId);
			base.Encode(encoder);
		}

		public override LogicCommandType GetCommandType()
		{
			return LogicCommandType.UNLOCK_BUILDING;
		}

		public override void Destruct()
		{
			base.Destruct();
		}

		public override int Execute(LogicLevel level)
		{
			LogicGameObject gameObject = level.GetGameObjectManager().GetGameObjectByID(i_gameObjectId);

			if (gameObject != null && gameObject.GetGameObjectType() == LogicGameObjectType.BUILDING)
			{
				LogicBuilding building = (LogicBuilding)gameObject;

				if (building.IsLocked() && !building.IsCapitalObject())
				{
					if (building.GetUpgradeLevel() == 0 && building.CanUnlock(true))
					{
						LogicBuildingData buildingData = building.GetBuildingData();

						if (buildingData.GetConstructionTime(0, level, 0) == 0 || level.HasFreeWorkers(this, -1))
						{
							LogicClientAvatar playerAvatar = level.GetPlayerAvatar();
							LogicResourceData buildResource = level.GetCalendar().GetBuildingResource(buildingData, 0);
							int buildCost = level.GetCalendar().GetBuildingCost(buildingData, 0);

							if (playerAvatar.HasEnoughResources(buildResource, buildCost, true, this, false))
							{
								playerAvatar.CommodityCountChangeHelper(0, buildResource, -buildCost);
								building.StartConstructing(true);
								building.GetListener().RefreshState();
								level.GetActionsTracker().RefreshStatus();

								if (buildingData.IsAllianceCastle())
								{
									building.GetBunkerComponent().SetMode(1);
								}

								return 0;
							}
						}
					}
				}
			}

			return -1;
		}

		public int GetGameObjectId()
		{
			return i_gameObjectId;
		}
	}
}