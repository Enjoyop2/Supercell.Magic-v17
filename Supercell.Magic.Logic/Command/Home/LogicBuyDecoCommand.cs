namespace Supercell.Magic.Logic.Command.Home
{
    using Supercell.Magic.Logic.Avatar;
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.GameObject;
    using Supercell.Magic.Logic.Helper;
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Titan.DataStream;

    public sealed class LogicBuyDecoCommand : LogicCommand
    {
        private int m_x;
        private int m_y;
        private int m_stage;
        private LogicDecoData m_decoData;

        public LogicBuyDecoCommand()
        {
            // LogicBuyDecoCommand.
        }

        public LogicBuyDecoCommand(int x, int y, LogicDecoData decoData, int stage = 0)
        {
            this.m_x = x;
            this.m_y = y;
            this.m_stage = stage;
            this.m_decoData = decoData;
        }

        public override void Decode(ByteStream stream)
        {
            base.Decode(stream);
            this.m_y = stream.ReadVInt();
            this.m_stage = stream.ReadVInt();
            this.m_x = stream.ReadVInt();
            this.m_decoData = (LogicDecoData) ByteStreamHelper.ReadDataReference(stream, LogicDataType.DECO);
        }

        public override void Encode(ChecksumEncoder encoder)
        {
            base.Encode(encoder);
            encoder.WriteVInt(this.m_y);
            encoder.WriteVInt(this.m_stage);
            encoder.WriteVInt(this.m_x);
            ByteStreamHelper.WriteDataReference(encoder, this.m_decoData);
        }

        public override LogicCommandType GetCommandType()
        {
            return LogicCommandType.BUY_DECO;
        }

        public override void Destruct()
        {
            base.Destruct();

            this.m_x = 0;
            this.m_y = 0;
            this.m_decoData = null;
        }

        public override int Execute(LogicLevel level)
        {
            int villageType = level.GetVillageType();

            if (this.m_decoData == null)
            {
                return -1;
            }

            if (!this.m_decoData.IsEnabledInVillageType(villageType) || !this.m_decoData.IsEnabledOnStage(this.m_stage))
            {
                return -32;
            }

            if (!level.IsStageUnlocked(villageType, this.m_stage))
            {
                return -2;
            }

            int width = this.m_decoData.GetWidth();
            int height = this.m_decoData.GetHeight();

            LogicClientAvatar playerAvatar = level.GetPlayerAvatar();
            LogicResourceData buildResourceData = this.m_decoData.GetBuildResource();
            int buildCost = this.m_decoData.GetBuildCost();

            if (!this.m_decoData.IsInShop() || !level.IsValidPlaceForDecoration(this.m_x, this.m_y, this.m_stage, width, height, null) ||
                !playerAvatar.HasEnoughResources(buildResourceData, buildCost, true, this, false) || level.IsDecoCapReached(this.m_decoData, true))
            {
                return -1;
            }

            if (buildResourceData.IsPremiumCurrency())
            {
                playerAvatar.UseDiamonds(buildCost);
                playerAvatar.GetChangeListener().DiamondPurchaseMade(1, this.m_decoData.GetGlobalID(), 0, buildCost, villageType);
            }
            else
            {
                playerAvatar.CommodityCountChangeHelper(0, buildResourceData, -buildCost);
            }

            LogicDeco deco = (LogicDeco) LogicGameObjectFactory.CreateGameObject(this.m_decoData, level, villageType, this.m_stage);

            deco.SetInitialPosition(this.m_x << 9, this.m_y << 9);
            level.GetGameObjectManager().AddGameObject(deco, -1);
            deco.OnDecoPlaced();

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
    }
}