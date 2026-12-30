using Supercell.Magic.Logic.GameObject;
using Supercell.Magic.Logic.Level;
using Supercell.Magic.Titan.DataStream;

namespace Supercell.Magic.Logic.Command.Home
{
	public sealed class LogicSpeedUpBoostCooldownCommand : LogicCommand
	{
		private int i_gameObjectId;

		public LogicSpeedUpBoostCooldownCommand()
		{
			// LogicSpeedUpBoostCooldownCommand.
		}

		public LogicSpeedUpBoostCooldownCommand(int gameObjectId)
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
			return LogicCommandType.SPEED_UP_BOOST_COOLDOWN;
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

				bool success = building.SpeedUpBoostCooldown();

				if (building.GetBuildingData().IsClockTower())
				{
					building.GetListener().RefreshState();
				}

				return success ? 0 : -2;
			}

			return -1;
		}
	}
}