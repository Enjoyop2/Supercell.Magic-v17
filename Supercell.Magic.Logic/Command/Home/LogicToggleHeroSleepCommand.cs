using Supercell.Magic.Logic.GameObject;
using Supercell.Magic.Logic.GameObject.Component;
using Supercell.Magic.Logic.Level;
using Supercell.Magic.Titan.DataStream;

namespace Supercell.Magic.Logic.Command.Home
{
	public sealed class LogicToggleHeroSleepCommand : LogicCommand
	{
		private bool b_enabled;
		private int i_gameObjectId;

		public LogicToggleHeroSleepCommand()
		{
			// LogicToggleHeroSleepCommand.
		}

		public override void Decode(ByteStream stream)
		{
			base.Decode(stream);
			b_enabled = stream.ReadBoolean();
			i_gameObjectId = stream.ReadVInt();
		}

		public override void Encode(ChecksumEncoder encoder)
		{
			base.Encode(encoder);
			encoder.WriteBoolean(b_enabled);
			encoder.WriteVInt(i_gameObjectId);
		}

		public override LogicCommandType GetCommandType()
		{
			return LogicCommandType.TOGGLE_HERO_SLEEP;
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

				if (heroBaseComponent != null)
				{
					if (!heroBaseComponent.GetHeroData().HasNoDefence())
					{
						return heroBaseComponent.SetSleep(b_enabled) ? 0 : -2;
					}

					return -3;
				}

				return -4;
			}

			return -1;
		}
	}
}