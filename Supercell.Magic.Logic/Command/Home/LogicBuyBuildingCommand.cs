namespace Supercell.Magic.Logic.Command.Home
{
    using Supercell.Magic.Logic.Avatar;
    using Supercell.Magic.Logic.Calendar;
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.GameObject;
    using Supercell.Magic.Logic.Helper;
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Logic.Util;
    using Supercell.Magic.Titan.DataStream;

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
            this.m_x = x;
            this.m_y = y;
            this.m_stage = stage;
            this.m_buildingData = buildingData;
        }

        public override void Decode(ByteStream stream)
        {
            base.Decode(stream);
            this.m_stage = stream.ReadVInt();
            this.m_y = stream.ReadVInt();
            this.m_buildingData = (LogicBuildingData) ByteStreamHelper.ReadDataReference(stream, LogicDataType.BUILDING);
            this.m_x = stream.ReadVInt();
        }

        public override void Encode(ChecksumEncoder encoder)
        {
            base.Encode(encoder);
            encoder.WriteVInt(this.m_stage);
            encoder.WriteVInt(this.m_y);
            ByteStreamHelper.WriteDataReference(encoder, this.m_buildingData);
            encoder.WriteVInt(this.m_x);
        }

        public override LogicCommandType GetCommandType()
        {
            return LogicCommandType.BUY_BUILDING;
        }

        public override void Destruct()
        {
            base.Destruct();
            this.m_x = 0;
            this.m_y = 0;
            this.m_buildingData = null;
        }

        public override int Execute(LogicLevel level)
        {
            int villageType = level.GetVillageType();

            if (this.m_buildingData == null || this.m_buildingData.GetVillageType() != -1 && this.m_buildingData.GetVillageType() != villageType ||
                !this.m_buildingData.IsEnabledOnStage(this.m_stage))
            {
                return -32;
            }

            if (!level.IsStageUnlocked(villageType, this.m_stage))
            {
                return -1;
            }

            if (this.m_buildingData.GetMergeRequirements(0) != null)
            {
                return -34;
            }

            if (!this.m_buildingData.GetBuildingClass().CanBuy() ||
                !level.IsValidPlaceForBuilding(this.m_x, this.m_y, this.m_stage, this.m_buildingData.GetWidth(), this.m_buildingData.GetHeight(), null) ||
                level.IsBuildingCapReached(this.m_buildingData, true) && !this.IsSeasonalDefenseAvailable(level) || !level.GetCalendar().IsEnabled(this.m_buildingData))
            {
                return 0;
            }

            if (villageType == 1 && !LogicGamePlayUtil.CanAddToBuilderBaseStage(this.m_buildingData, 1, level, this.m_stage, level.GetActiveLayout(1), false, null))
            {
                return -33;
            }

            LogicClientAvatar playerAvatar = level.GetPlayerAvatar();
            LogicResourceData buildResourceData = level.GetCalendar().GetBuildingResource(this.m_buildingData, 0);

            int buildResourceCost = level.GetCalendar().GetBuildingCost(this.m_buildingData, 0);
            bool workerRequired = !this.m_buildingData.GetBuildingClass().IsWorker() &&
                                  (this.m_buildingData.GetConstructionTime(0, level, 0) > 0 || LogicDataTables.GetGlobals().WorkerForZeroBuilTime());

            if (!playerAvatar.HasEnoughResources(buildResourceData, buildResourceCost, true, this, false) || workerRequired && !level.HasFreeWorkers(this, -1))
            {
                return 0;
            }

            if (buildResourceData.IsPremiumCurrency())
            {
                playerAvatar.UseDiamonds(buildResourceCost);
                playerAvatar.GetChangeListener().DiamondPurchaseMade(1, this.m_buildingData.GetGlobalID(), 0, buildResourceCost, villageType);
            }
            else
            {
                playerAvatar.CommodityCountChangeHelper(0, buildResourceData, -buildResourceCost);
            }

            LogicBuilding building = (LogicBuilding) LogicGameObjectFactory.CreateGameObject(this.m_buildingData, level, villageType, this.m_stage);

            building.SetInitialPosition(this.m_x << 9, this.m_y << 9);
            level.GetGameObjectManager().AddGameObject(building, -1);
            building.StartConstructing(true);
            level.GetMissionManager().OnBuildingBought();
            building.GetVillage2UnitComponent(false)?.AssignFirstUnusedSlot(false);

            if (villageType == 1 || level.GetCapitalDistrict() != null)
            {
                level.SetDefensiveLayout(level.GetActiveLayout(villageType));
            }

            if (this.m_buildingData.IsWall() && level.IsBuildingCapReached(this.m_buildingData, false))
            {
                level.GetGameListener().BuildingCapReached(this.m_buildingData);
            }

            int width = building.GetWidthInTiles();
            int height = building.GetHeightInTiles();

            for (int i = 0; i < width; i++)
            {
                for (int j = 0; j < height; j++)
                {
                    LogicObstacle tallGrass = level.GetTileMap(this.m_stage).GetTile(this.m_x + i, this.m_y + j)?.GetTallGrass();

                    if (tallGrass != null)
                    {
                        level.GetGameObjectManager().RemoveGameObject(tallGrass);
                    }
                }
            }

            if (level.GetState() == 1)
            {
                level.GetChainOfferManager().Refresh();
            }

            return 0;
        }

        // An active season sells the seasonal defense below the Town Hall that unlocks it.
        private bool IsSeasonalDefenseAvailable(LogicLevel level)
        {
            return this.m_buildingData.IsSeasonalDefense() &&
                   level.GetPurchasedBuildingCountPerData(this.m_buildingData, level.GetVillageType()) == 0 &&
                   level.GetCalendar().GetFirstActiveCalendarEventOfType(LogicCalendarEventSeasonalDefense.EVENT_TYPE) is LogicCalendarEventSeasonalDefense seasonalDefense &&
                   seasonalDefense.IsActiveForPlayer(level.GetGameMode().GetCurrentTime(), level.GetTownHallLevel(0));
        }

        public LogicBuildingData GetBuildingData()
        {
            return this.m_buildingData;
        }
    }
}