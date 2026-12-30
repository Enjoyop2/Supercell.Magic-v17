using Supercell.Magic.Logic.Data;
using Supercell.Magic.Logic.GameObject;
using Supercell.Magic.Logic.GameObject.Component;
using Supercell.Magic.Logic.Helper;
using Supercell.Magic.Logic.Level;
using Supercell.Magic.Titan.DataStream;

namespace Supercell.Magic.Logic.Command.Home
{
	public sealed class LogicSpeedUpHeroUpgradeCommand : LogicCommand
	{
		private int m_villageType;
		private int m_costType;
		private LogicHeroData m_heroData;
		private int m_gameObjectId;

		public LogicSpeedUpHeroUpgradeCommand()
		{
			// LogicSpeedUpHeroUpgradeCommand.
		}

		public override void Decode(ByteStream stream)
		{
			base.Decode(stream);
			m_villageType = stream.ReadVInt();
			m_costType = stream.ReadVInt();
			m_heroData = (LogicHeroData)ByteStreamHelper.ReadDataReference(stream, LogicDataType.HERO);
			m_gameObjectId = stream.ReadVInt();
		}

		public override void Encode(ChecksumEncoder encoder)
		{
			base.Encode(encoder);
			encoder.WriteVInt(m_villageType);
			encoder.WriteVInt(m_costType);
			ByteStreamHelper.WriteDataReference(encoder, m_heroData);
			encoder.WriteVInt(m_gameObjectId);
		}

		public override LogicCommandType GetCommandType()
		{
			return LogicCommandType.SPEED_UP_HERO_UPGRADE;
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

				return heroTavern.GetHeroTavernComponent().SpeedUpHeroUpgrade(m_heroData, m_costType) ? 0 : -7;
			}

			LogicGameObjectManager gameObjectManager = (uint)m_villageType <= 1 ? level.GetGameObjectManagerAt(m_villageType) : level.GetGameObjectManager();
			LogicGameObject gameObject = gameObjectManager.GetGameObjectByID(m_gameObjectId);

			if (gameObject == null || gameObject.GetGameObjectType() != LogicGameObjectType.BUILDING)
			{
				return -1;
			}

			LogicHeroBaseComponent heroBaseComponent = ((LogicBuilding)gameObject).GetHeroBaseComponent();

			if (heroBaseComponent == null)
			{
				return -2;
			}

			return heroBaseComponent.SpeedUpUpgrade(m_costType) ? 0 : -3;
		}
	}
}