using Supercell.Magic.Logic.GameObject;
using Supercell.Magic.Logic.GameObject.Component;
using Supercell.Magic.Logic.Level;
using Supercell.Magic.Titan.DataStream;

namespace Supercell.Magic.Logic.Command.Home
{
	public sealed class LogicToggleHeroModeCommand : LogicCommand
	{
		private int i_gameObjectId;
		private int i_mode;

		public LogicToggleHeroModeCommand()
		{
			// LogicToggleHeroModeCommand.
		}

		public LogicToggleHeroModeCommand(int gameObjectId, int mode)
		{
			i_gameObjectId = gameObjectId;
			i_mode = mode;
		}

		public override void Decode(ByteStream stream)
		{
			i_gameObjectId = stream.ReadInt();
			i_mode = stream.ReadInt();

			base.Decode(stream);
		}

		public override void Encode(ChecksumEncoder encoder)
		{
			encoder.WriteInt(i_gameObjectId);
			encoder.WriteInt(i_mode);

			base.Encode(encoder);
		}

		public override LogicCommandType GetCommandType()
		{
			return LogicCommandType.TOGGLE_HERO_MODE;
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
				LogicHeroBaseComponent heroBaseComponent = building.GetHeroBaseComponent();

				if (heroBaseComponent != null && (uint)i_mode <= 1)
				{
					return heroBaseComponent.SetHeroMode(i_mode) ? 0 : -2;
				}
			}

			return -1;
		}
	}
}