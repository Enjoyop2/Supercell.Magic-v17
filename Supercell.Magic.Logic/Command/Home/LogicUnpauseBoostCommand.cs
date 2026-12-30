using Supercell.Magic.Logic.Avatar;
using Supercell.Magic.Logic.Data;
using Supercell.Magic.Logic.GameObject;
using Supercell.Magic.Logic.Level;
using Supercell.Magic.Logic.Unit;
using Supercell.Magic.Logic.Util;
using Supercell.Magic.Titan.DataStream;
using Supercell.Magic.Titan.Util;

namespace Supercell.Magic.Logic.Command.Home
{
	public sealed class LogicUnpauseBoostCommand : LogicCommand
	{
		private int m_gameObjectId;
		private int m_productionType;
		private bool m_maxArmy;
		private bool m_heroPotion;

		public LogicUnpauseBoostCommand()
		{
			// LogicUnpauseBoostCommand.
		}

		public override void Decode(ByteStream stream)
		{
			m_gameObjectId = stream.ReadInt();
			m_productionType = stream.ReadInt();
			m_maxArmy = stream.ReadBoolean();
			m_heroPotion = stream.ReadBoolean();
			base.Decode(stream);
		}

		public override void Encode(ChecksumEncoder encoder)
		{
			encoder.WriteInt(m_gameObjectId);
			encoder.WriteInt(m_productionType);
			encoder.WriteBoolean(m_maxArmy);
			encoder.WriteBoolean(m_heroPotion);
			base.Encode(encoder);
		}

		public override LogicCommandType GetCommandType()
		{
			return LogicCommandType.UNPAUSE_BOOST;
		}

		public override void Destruct()
		{
			base.Destruct();
		}

		public override int Execute(LogicLevel level)
		{
			if (m_productionType != -1)
			{
				LogicUnitProduction production = level.GetGameObjectManager().GetUnitProduction(m_productionType);

				if (production == null || !production.IsBoostPaused())
				{
					return -3;
				}

				production.SetBoostPause(false);
				LogicGamePlayUtil.RefreshProductionBuildings(level);
				return 0;
			}

			LogicClientAvatar playerAvatar = level.GetPlayerAvatar();

			if (m_maxArmy)
			{
				if (playerAvatar == null || playerAvatar.GetMaxArmyRemainingPausedSeconds() < 1)
				{
					return -2;
				}

				playerAvatar.ResumeMaxArmyTimer();
				return 0;
			}

			if (m_heroPotion)
			{
				if (playerAvatar == null || playerAvatar.GetHeroPotionRemainingPausedSeconds() < 1)
				{
					return -4;
				}

				playerAvatar.ResumeHeroPotionTimer();
				return 0;
			}

			if (!(level.GetGameObjectManager().GetGameObjectByID(m_gameObjectId) is LogicBuilding building) || !building.IsBoostPaused())
			{
				return -1;
			}

			building.SetBoostPause(false);
			building.GetListener()?.RefreshState();
			return 0;
		}
	}
}