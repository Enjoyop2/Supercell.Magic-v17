using Supercell.Magic.Logic.Data;
using Supercell.Magic.Logic.GameObject;
using Supercell.Magic.Logic.GameObject.Component;
using Supercell.Magic.Logic.Helper;
using Supercell.Magic.Logic.Level;
using Supercell.Magic.Titan.DataStream;

namespace Supercell.Magic.Logic.Command.Home
{
	public sealed class LogicCancelHeroUpgradeCommand : LogicCommand
	{
		private LogicHeroData m_heroData;
		private int i_gameObjectId;

		public LogicCancelHeroUpgradeCommand()
		{
			// LogicCancelHeroUpgradeCommand.
		}

		public override void Decode(ByteStream stream)
		{
			base.Decode(stream);
			m_heroData = (LogicHeroData)ByteStreamHelper.ReadDataReference(stream, LogicDataType.HERO);
			i_gameObjectId = stream.ReadVInt();
		}

		public override void Encode(ChecksumEncoder encoder)
		{
			base.Encode(encoder);
			ByteStreamHelper.WriteDataReference(encoder, m_heroData);
			encoder.WriteVInt(i_gameObjectId);
		}

		public override LogicCommandType GetCommandType()
		{
			return LogicCommandType.CANCEL_HERO_UPGRADE;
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
					return -5;
				}

				if (!heroTavern.GetHeroTavernComponent().IsHeroUpgrading(m_heroData))
				{
					return -7;
				}

				heroTavern.GetHeroTavernComponent().CancelHeroUpgrade(m_heroData);
				return 0;
			}

			LogicGameObject gameObject = level.GetGameObjectManager().GetGameObjectByID(i_gameObjectId);

			if (gameObject == null)
			{
				return -1;
			}

			if (gameObject.GetGameObjectType() != LogicGameObjectType.BUILDING)
			{
				return -2;
			}

			LogicHeroBaseComponent heroBaseComponent = ((LogicBuilding)gameObject).GetHeroBaseComponent();

			if (heroBaseComponent == null)
			{
				return -4;
			}

			heroBaseComponent.CancelUpgrade();
			return 0;
		}
	}
}