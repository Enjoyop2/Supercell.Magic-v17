using Supercell.Magic.Logic.Data;
using Supercell.Magic.Logic.GameObject;
using Supercell.Magic.Logic.GameObject.Component;
using Supercell.Magic.Logic.Helper;
using Supercell.Magic.Logic.Level;
using Supercell.Magic.Logic.Util;
using Supercell.Magic.Titan.DataStream;

namespace Supercell.Magic.Logic.Command.Home
{
	public sealed class LogicSpeedUpHeroHealthCommand : LogicCommand
	{
		private int i_villageType;
		private LogicHeroData m_heroData;
		private int i_gameObjectId;

		public LogicSpeedUpHeroHealthCommand()
		{
			// LogicSpeedUpHeroUpgradeCommand.
		}

		public override void Decode(ByteStream stream)
		{
			base.Decode(stream);
			i_villageType = stream.ReadVInt();
			m_heroData = (LogicHeroData)ByteStreamHelper.ReadDataReference(stream, LogicDataType.HERO);
			i_gameObjectId = stream.ReadVInt();
		}

		public override void Encode(ChecksumEncoder encoder)
		{
			base.Encode(encoder);
			encoder.WriteVInt(i_villageType);
			ByteStreamHelper.WriteDataReference(encoder, m_heroData);
			encoder.WriteVInt(i_gameObjectId);
		}

		public override LogicCommandType GetCommandType()
		{
			return LogicCommandType.SPEED_UP_HERO_HEALTH;
		}

		public override void Destruct()
		{
			base.Destruct();
		}

		public override int Execute(LogicLevel level)
		{
			if (m_heroData != null)
			{
				LogicBuilding heroTavern = level.GetGameObjectManager().GetHeroTavern();

				if (heroTavern == null)
				{
					return -4;
				}

				return LogicGamePlayUtil.SpeedUpHealth(heroTavern, m_heroData) ? 0 : -6;
			}

			LogicGameObjectManager gameObjectManager = (uint)i_villageType <= 1 ? level.GetGameObjectManagerAt(i_villageType) : level.GetGameObjectManager();
			LogicGameObject gameObject = gameObjectManager.GetGameObjectByID(i_gameObjectId);

			if (gameObject == null || gameObject.GetGameObjectType() != LogicGameObjectType.BUILDING)
			{
				return -1;
			}

			LogicBuilding building = (LogicBuilding)gameObject;
			LogicHeroBaseComponent heroBaseComponent = building.GetHeroBaseComponent();

			if (heroBaseComponent == null)
			{
				return -2;
			}

			return LogicGamePlayUtil.SpeedUpHealth(building, heroBaseComponent.GetHeroData()) ? 0 : -3;
		}
	}
}