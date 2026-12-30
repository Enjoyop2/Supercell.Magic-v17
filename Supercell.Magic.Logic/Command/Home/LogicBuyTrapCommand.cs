using Supercell.Magic.Logic.Avatar;
using Supercell.Magic.Logic.Data;
using Supercell.Magic.Logic.GameObject;
using Supercell.Magic.Logic.Helper;
using Supercell.Magic.Logic.Level;
using Supercell.Magic.Logic.Util;
using Supercell.Magic.Titan.DataStream;

namespace Supercell.Magic.Logic.Command.Home
{
	public sealed class LogicBuyTrapCommand : LogicCommand
	{
		private int m_x;
		private int m_y;
		private int m_stage;
		private LogicTrapData m_trapData;

		public LogicBuyTrapCommand()
		{
			// LogicBuyTrapCommand.
		}

		public LogicBuyTrapCommand(int x, int y, LogicTrapData trapData, int stage = 0)
		{
			m_x = x;
			m_y = y;
			m_stage = stage;
			m_trapData = trapData;
		}

		public override void Decode(ByteStream stream)
		{
			// v17.360.13 LogicBuyTrapCommand::decode (0x100839384)
			base.Decode(stream);
			m_stage = stream.ReadVInt();
			m_trapData = (LogicTrapData)ByteStreamHelper.ReadDataReference(stream, LogicDataType.TRAP);
			m_x = stream.ReadVInt();
			m_y = stream.ReadVInt();
		}

		public override void Encode(ChecksumEncoder encoder)
		{
			base.Encode(encoder);
			encoder.WriteVInt(m_stage);
			ByteStreamHelper.WriteDataReference(encoder, m_trapData);
			encoder.WriteVInt(m_x);
			encoder.WriteVInt(m_y);
		}

		public override LogicCommandType GetCommandType()
		{
			return LogicCommandType.BUY_TRAP;
		}

		public override void Destruct()
		{
			base.Destruct();

			m_x = 0;
			m_y = 0;
			m_trapData = null;
		}

		public override int Execute(LogicLevel level)
		{
			// v17.360.13 LogicBuyTrapCommand::execute
			int villageType = level.GetVillageType();

			if (m_trapData == null)
			{
				return -1;
			}

			if (m_trapData.GetVillageType() != villageType || !m_trapData.IsEnabledOnStage(m_stage))
			{
				return -32;
			}

			if (!level.IsStageUnlocked(villageType, m_stage))
			{
				return -2;
			}

			int width = m_trapData.GetWidth();
			int height = m_trapData.GetHeight();

			LogicClientAvatar playerAvatar = level.GetPlayerAvatar();
			LogicResourceData buildResourceData = m_trapData.GetBuildResource();
			int buildCost = m_trapData.GetBuildCost(0, level);

			if (!level.IsValidPlaceForBuilding(m_x, m_y, m_stage, width, height, null) ||
				!playerAvatar.HasEnoughResources(buildResourceData, buildCost, true, this, false) || level.IsTrapCapReached(m_trapData, true) ||
				!level.GetGameMode().GetCalendar().IsEnabled(m_trapData))
			{
				return -1;
			}

			if (villageType == 1 && !LogicGamePlayUtil.CanAddToBuilderBaseStage(m_trapData, 1, level, m_stage, level.GetActiveLayout(1), false, null))
			{
				return -33;
			}

			if (buildResourceData.IsPremiumCurrency())
			{
				playerAvatar.UseDiamonds(buildCost);
				playerAvatar.GetChangeListener().DiamondPurchaseMade(1, m_trapData.GetGlobalID(), 0, buildCost, villageType);
			}
			else
			{
				playerAvatar.CommodityCountChangeHelper(0, buildResourceData, -buildCost);
			}

			LogicTrap trap = (LogicTrap)LogicGameObjectFactory.CreateGameObject(m_trapData, level, villageType, m_stage);

			if (m_trapData.GetConstructionTime(0, level) == 0)
			{
				trap.FinishConstruction(false);
			}

			trap.SetInitialPosition(m_x << 9, m_y << 9);
			level.GetGameObjectManager().AddGameObject(trap, -1);

			if (villageType == 1 || level.GetValue1296() != null)
			{
				level.SetDefensiveLayout(level.GetActiveLayout(villageType));
			}

			if (level.IsTrapCapReached(m_trapData, false))
			{
				level.GetGameListener().TrapCapReached(m_trapData);
			}

			for (int i = 0; i < width; i++)
			{
				for (int j = 0; j < height; j++)
				{
					LogicObstacle tallGrass = level.GetTileMap(m_stage).GetTile(m_x + i, m_y + j)?.GetTallGrass();

					if (tallGrass != null)
					{
						level.GetGameObjectManager().RemoveGameObject(tallGrass);
					}
				}
			}

			return 0;
		}
	}
}