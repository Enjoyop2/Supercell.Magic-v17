namespace Supercell.Magic.Logic.Command.Home
{
    using Supercell.Magic.Logic.Avatar;
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.GameObject;
    using Supercell.Magic.Logic.Helper;
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Logic.Util;
    using Supercell.Magic.Titan.DataStream;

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
            this.m_x = x;
            this.m_y = y;
            this.m_stage = stage;
            this.m_trapData = trapData;
        }

        public override void Decode(ByteStream stream)
        {
            // v17.360.13 LogicBuyTrapCommand::decode (0x100839384)
            base.Decode(stream);
            this.m_stage = stream.ReadVInt();
            this.m_trapData = (LogicTrapData) ByteStreamHelper.ReadDataReference(stream, LogicDataType.TRAP);
            this.m_x = stream.ReadVInt();
            this.m_y = stream.ReadVInt();
        }

        public override void Encode(ChecksumEncoder encoder)
        {
            base.Encode(encoder);
            encoder.WriteVInt(this.m_stage);
            ByteStreamHelper.WriteDataReference(encoder, this.m_trapData);
            encoder.WriteVInt(this.m_x);
            encoder.WriteVInt(this.m_y);
        }

        public override LogicCommandType GetCommandType()
        {
            return LogicCommandType.BUY_TRAP;
        }

        public override void Destruct()
        {
            base.Destruct();

            this.m_x = 0;
            this.m_y = 0;
            this.m_trapData = null;
        }

        public override int Execute(LogicLevel level)
        {
            // v17.360.13 LogicBuyTrapCommand::execute
            int villageType = level.GetVillageType();

            if (this.m_trapData == null)
            {
                return -1;
            }

            if (this.m_trapData.GetVillageType() != villageType || !this.m_trapData.IsEnabledOnStage(this.m_stage))
            {
                return -32;
            }

            if (!level.IsStageUnlocked(villageType, this.m_stage))
            {
                return -2;
            }

            int width = this.m_trapData.GetWidth();
            int height = this.m_trapData.GetHeight();

            LogicClientAvatar playerAvatar = level.GetPlayerAvatar();
            LogicResourceData buildResourceData = this.m_trapData.GetBuildResource();
            int buildCost = this.m_trapData.GetBuildCost(0, level);

            if (!level.IsValidPlaceForBuilding(this.m_x, this.m_y, this.m_stage, width, height, null) ||
                !playerAvatar.HasEnoughResources(buildResourceData, buildCost, true, this, false) || level.IsTrapCapReached(this.m_trapData, true) ||
                !level.GetGameMode().GetCalendar().IsEnabled(this.m_trapData))
            {
                return -1;
            }

            if (villageType == 1 && !LogicGamePlayUtil.CanAddToBuilderBaseStage(this.m_trapData, 1, level, this.m_stage, level.GetActiveLayout(1), false, null))
            {
                return -33;
            }

            if (buildResourceData.IsPremiumCurrency())
            {
                playerAvatar.UseDiamonds(buildCost);
                playerAvatar.GetChangeListener().DiamondPurchaseMade(1, this.m_trapData.GetGlobalID(), 0, buildCost, villageType);
            }
            else
            {
                playerAvatar.CommodityCountChangeHelper(0, buildResourceData, -buildCost);
            }

            LogicTrap trap = (LogicTrap) LogicGameObjectFactory.CreateGameObject(this.m_trapData, level, villageType, this.m_stage);

            if (this.m_trapData.GetConstructionTime(0, level) == 0)
            {
                trap.FinishConstruction(false);
            }

            trap.SetInitialPosition(this.m_x << 9, this.m_y << 9);
            level.GetGameObjectManager().AddGameObject(trap, -1);

            if (villageType == 1 || level.GetValue1296() != null)
            {
                level.SetDefensiveLayout(level.GetActiveLayout(villageType));
            }

            if (level.IsTrapCapReached(this.m_trapData, false))
            {
                level.GetGameListener().TrapCapReached(this.m_trapData);
            }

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

            return 0;
        }
    }
}