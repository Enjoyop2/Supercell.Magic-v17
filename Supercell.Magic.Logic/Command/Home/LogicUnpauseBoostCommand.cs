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
		private int i_gameObjectId;
		private int i_productionType;
		private bool b_maxArmy;
		private bool b_heroPotion;

		public LogicUnpauseBoostCommand()
		{
			// LogicUnpauseBoostCommand.
		}

		public override void Decode(ByteStream stream)
		{
			i_gameObjectId = stream.ReadInt();
			i_productionType = stream.ReadInt();
			b_maxArmy = stream.ReadBoolean();
			b_heroPotion = stream.ReadBoolean();
			base.Decode(stream);
		}

		public override void Encode(ChecksumEncoder encoder)
		{
			encoder.WriteInt(i_gameObjectId);
			encoder.WriteInt(i_productionType);
			encoder.WriteBoolean(b_maxArmy);
			encoder.WriteBoolean(b_heroPotion);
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
			if (i_productionType != -1)
			{
				LogicUnitProduction production = level.GetGameObjectManager().GetUnitProduction(i_productionType);

				if (production == null || !production.IsBoostPaused())
				{
					return -3;
				}

				production.SetBoostPause(false);
				LogicGamePlayUtil.RefreshProductionBuildings(level);
				return 0;
			}

			LogicClientAvatar playerAvatar = level.GetPlayerAvatar();

			if (b_maxArmy)
			{
				if (playerAvatar == null || playerAvatar.GetMaxArmyRemainingPausedSeconds() < 1)
				{
					return -2;
				}

				playerAvatar.ResumeMaxArmyTimer();
				return 0;
			}

			if (b_heroPotion)
			{
				if (playerAvatar == null || playerAvatar.GetHeroPotionRemainingPausedSeconds() < 1)
				{
					return -4;
				}

				playerAvatar.ResumeHeroPotionTimer();
				return 0;
			}

			if (!(level.GetGameObjectManager().GetGameObjectByID(i_gameObjectId) is LogicBuilding building) || !building.IsBoostPaused())
			{
				return -1;
			}

			building.SetBoostPause(false);
			building.GetListener()?.RefreshState();
			return 0;
		}
	}
}