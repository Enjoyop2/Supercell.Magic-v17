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
		private int i_villageType;
		private int i_costType;
		private LogicHeroData m_heroData;
		private int i_gameObjectId;

		public LogicSpeedUpHeroUpgradeCommand()
		{
			// LogicSpeedUpHeroUpgradeCommand.
		}

		public override void Decode(ByteStream stream)
		{
			base.Decode(stream);
			i_villageType = stream.ReadVInt();
			i_costType = stream.ReadVInt();
			m_heroData = (LogicHeroData)ByteStreamHelper.ReadDataReference(stream, LogicDataType.HERO);
			i_gameObjectId = stream.ReadVInt();
		}

		public override void Encode(ChecksumEncoder encoder)
		{
			base.Encode(encoder);
			encoder.WriteVInt(i_villageType);
			encoder.WriteVInt(i_costType);
			ByteStreamHelper.WriteDataReference(encoder, m_heroData);
			encoder.WriteVInt(i_gameObjectId);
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

				return heroTavern.GetHeroTavernComponent().SpeedUpHeroUpgrade(m_heroData, i_costType) ? 0 : -7;
			}

			LogicGameObjectManager gameObjectManager = (uint)i_villageType <= 1 ? level.GetGameObjectManagerAt(i_villageType) : level.GetGameObjectManager();
			LogicGameObject gameObject = gameObjectManager.GetGameObjectByID(i_gameObjectId);

			if (gameObject == null || gameObject.GetGameObjectType() != LogicGameObjectType.BUILDING)
			{
				return -1;
			}

			LogicHeroBaseComponent heroBaseComponent = ((LogicBuilding)gameObject).GetHeroBaseComponent();

			if (heroBaseComponent == null)
			{
				return -2;
			}

			return heroBaseComponent.SpeedUpUpgrade(i_costType) ? 0 : -3;
		}
	}
}