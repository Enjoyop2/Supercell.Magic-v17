using Supercell.Magic.Logic.GameObject;
using Supercell.Magic.Logic.GameObject.Component;
using Supercell.Magic.Logic.Level;
using Supercell.Magic.Titan.DataStream;

namespace Supercell.Magic.Logic.Command.Home
{
	public sealed class LogicToggleHeroSleepCommand : LogicCommand
	{
		private bool m_enabled;
		private int m_gameObjectId;

		public LogicToggleHeroSleepCommand()
		{
			// LogicToggleHeroSleepCommand.
		}

		public override void Decode(ByteStream stream)
		{
			base.Decode(stream);
			m_enabled = stream.ReadBoolean();
			m_gameObjectId = stream.ReadVInt();
		}

		public override void Encode(ChecksumEncoder encoder)
		{
			base.Encode(encoder);
			encoder.WriteBoolean(m_enabled);
			encoder.WriteVInt(m_gameObjectId);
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
			LogicGameObject gameObject = level.GetGameObjectManager().GetGameObjectByID(m_gameObjectId);

			if (gameObject != null && gameObject.GetGameObjectType() == LogicGameObjectType.BUILDING)
			{
				LogicBuilding building = (LogicBuilding)gameObject;
				LogicHeroBaseComponent heroBaseComponent = building.GetHeroBaseComponent();

				if (heroBaseComponent != null)
				{
					if (!heroBaseComponent.GetHeroData().HasNoDefence())
					{
						return heroBaseComponent.SetSleep(m_enabled) ? 0 : -2;
					}

					return -3;
				}

				return -4;
			}

			return -1;
		}
	}
}