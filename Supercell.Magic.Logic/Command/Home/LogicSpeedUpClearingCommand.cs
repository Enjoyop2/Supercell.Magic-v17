using Supercell.Magic.Logic.GameObject;
using Supercell.Magic.Logic.Level;
using Supercell.Magic.Titan.DataStream;

namespace Supercell.Magic.Logic.Command.Home
{
	public sealed class LogicSpeedUpClearingCommand : LogicCommand
	{
		private int i_gameObjectId;

		public LogicSpeedUpClearingCommand()
		{
			// LogicSpeedUpClearingCommand.
		}

		public LogicSpeedUpClearingCommand(int gameObjectId)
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
			return LogicCommandType.SPEED_UP_CLEARING;
		}

		public override void Destruct()
		{
			base.Destruct();
		}

		public override int Execute(LogicLevel level)
		{
			LogicGameObject gameObject = level.GetGameObjectManager().GetGameObjectByID(i_gameObjectId);

			if (gameObject != null && gameObject.GetGameObjectType() == LogicGameObjectType.OBSTACLE)
			{
				return ((LogicObstacle)gameObject).SpeedUpClearing() ? 0 : -2;
			}

			return -1;
		}
	}
}