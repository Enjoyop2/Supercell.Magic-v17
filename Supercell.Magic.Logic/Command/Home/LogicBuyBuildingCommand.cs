using Supercell.Magic.Logic.Avatar;
using Supercell.Magic.Logic.Data;
using Supercell.Magic.Logic.GameObject;
using Supercell.Magic.Logic.Helper;
using Supercell.Magic.Logic.Level;
using Supercell.Magic.Logic.Util;
using Supercell.Magic.Titan.DataStream;

namespace Supercell.Magic.Logic.Command.Home
{
	public sealed class LogicBuyBuildingCommand : LogicCommand
	{
		private int m_x;
		private int m_y;
		private int m_stage;
		private LogicBuildingData m_buildingData;

		public LogicBuyBuildingCommand()
		{
			// LogicBuyBuildingCommand.
		}

		public LogicBuyBuildingCommand(int x, int y, LogicBuildingData buildingData, int stage = 0)
		{
			m_x = x;
			m_y = y;
			m_stage = stage;
			m_buildingData = buildingData;
		}

		public override void Decode(ByteStream stream)
		{
			// v17.360.13 LogicBuyBuildingCommand::decode (0x10082d1d4)
			base.Decode(stream);
			m_stage = stream.ReadVInt();
			m_y = stream.ReadVInt();
			m_buildingData = (LogicBuildingData)ByteStreamHelper.ReadDataReference(stream, LogicDataType.BUILDING);
			m_x = stream.ReadVInt();
		}

		public override void Encode(ChecksumEncoder encoder)
		{
			base.Encode(encoder);
			encoder.WriteVInt(m_stage);
			encoder.WriteVInt(m_y);
			ByteStreamHelper.WriteDataReference(encoder, m_buildingData);
			encoder.WriteVInt(m_x);
		}

		public override LogicCommandType GetCommandType()
		{
			return LogicCommandType.BUY_BUILDING;
		}

		public override void Destruct()
		{
			base.Destruct();
			m_x = 0;
			m_y = 0;
			m_buildingData = null;
		}

		public override int Execute(LogicLevel level)
		{
			// v17.360.13 LogicBuyBuildingCommand::execute
			int villageType = level.GetVillageType();

			if (m_buildingData == null || m_buildingData.GetVillageType() != villageType ||
				!m_buildingData.IsEnabledOnStage(m_stage))
			{
				return -32;
			}

			if (!level.IsStageUnlocked(villageType, m_stage))
			{
				return -1;
			}

			if (m_buildingData.GetMergeRequirements(0) != null)
			{
				return -34;
			}

			if (!m_buildingData.GetBuildingClass().CanBuy() ||
				!level.IsValidPlaceForBuilding(m_x, m_y, m_stage, m_buildingData.GetWidth(), m_buildingData.GetHeight(), null) ||
				level.IsBuildingCapReached(m_buildingData, true) || !level.GetCalendar().IsEnabled(m_buildingData))
			{
				return 0;
			}

			if (villageType == 1 && !LogicGamePlayUtil.CanAddToBuilderBaseStage(m_buildingData, 1, level, m_stage, level.GetActiveLayout(1), false, null))
			{
				return -33;
			}

			LogicClientAvatar playerAvatar = level.GetPlayerAvatar();
			LogicResourceData buildResourceData = level.GetCalendar().GetBuildingResource(m_buildingData, 0);

			int buildResourceCost = level.GetCalendar().GetBuildingCost(m_buildingData, 0);
			bool workerRequired = !(m_buildingData.IsWorkerBuilding() && villageType == 0) &&
								  (m_buildingData.GetConstructionTime(0, level, 0) > 0 || LogicDataTables.GetGlobals().WorkerForZeroBuilTime());

			if (!playerAvatar.HasEnoughResources(buildResourceData, buildResourceCost, true, this, false) || workerRequired && !level.HasFreeWorkers(this, -1))
			{
				return 0;
			}

			if (buildResourceData.IsPremiumCurrency())
			{
				playerAvatar.UseDiamonds(buildResourceCost);
				playerAvatar.GetChangeListener().DiamondPurchaseMade(1, m_buildingData.GetGlobalID(), 0, buildResourceCost, villageType);
			}
			else
			{
				playerAvatar.CommodityCountChangeHelper(0, buildResourceData, -buildResourceCost);
			}

			LogicBuilding building = (LogicBuilding)LogicGameObjectFactory.CreateGameObject(m_buildingData, level, villageType, m_stage);

			building.SetInitialPosition(m_x << 9, m_y << 9);
			level.GetGameObjectManager().AddGameObject(building, -1);
			building.StartConstructing(true);
			building.GetVillage2UnitComponent(false)?.AssignFirstUnusedSlot(false);

			if (villageType == 1 || level.GetValue1296() != null)
			{
				level.SetDefensiveLayout(level.GetActiveLayout(villageType));
			}

			if (m_buildingData.IsWall() && level.IsBuildingCapReached(m_buildingData, false))
			{
				level.GetGameListener().BuildingCapReached(m_buildingData);
			}

			int width = building.GetWidthInTiles();
			int height = building.GetHeightInTiles();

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

		public LogicBuildingData GetBuildingData()
		{
			return m_buildingData;
		}
	}
}