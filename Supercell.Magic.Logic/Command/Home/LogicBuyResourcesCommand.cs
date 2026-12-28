namespace Supercell.Magic.Logic.Command.Home
{
    using Supercell.Magic.Logic.Avatar;
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.Helper;
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Logic.Util;
    using Supercell.Magic.Titan.DataStream;

    public sealed class LogicBuyResourcesCommand : LogicCommand
    {
        private LogicCommand m_command;
        private LogicResourceData m_resourceData;
        private LogicResourceData m_resource2Data;

        private int m_resourceCount;
        private int m_resource2Count;

        public LogicBuyResourcesCommand()
        {
            // LogicBuyResourcesCommand.
        }

        public override void Decode(ByteStream stream)
        {
            base.Decode(stream);

            this.m_resourceCount = stream.ReadVInt();
            this.m_resource2Count = stream.ReadVInt();
            this.m_resource2Data = (LogicResourceData) ByteStreamHelper.ReadDataReference(stream, LogicDataType.RESOURCE);
            this.m_resourceData = (LogicResourceData) ByteStreamHelper.ReadDataReference(stream, LogicDataType.RESOURCE);

            if (stream.ReadBoolean())
            {
                this.m_command = LogicCommandManager.DecodeCommand(stream);
            }
        }

        public override void Encode(ChecksumEncoder encoder)
        {
            base.Encode(encoder);

            encoder.WriteVInt(this.m_resourceCount);
            encoder.WriteVInt(this.m_resource2Count);
            ByteStreamHelper.WriteDataReference(encoder, this.m_resource2Data);
            ByteStreamHelper.WriteDataReference(encoder, this.m_resourceData);
            encoder.WriteBoolean(this.m_command != null);

            if (this.m_command != null)
            {
                LogicCommandManager.EncodeCommand(encoder, this.m_command);
            }
        }

        public override LogicCommandType GetCommandType()
        {
            return LogicCommandType.BUY_RESOURCES;
        }

        public override void Destruct()
        {
            base.Destruct();

            if (this.m_command != null)
            {
                this.m_command.Destruct();
                this.m_command = null;
            }

            this.m_resourceData = null;
            this.m_resource2Data = null;
        }

        public override int Execute(LogicLevel level)
        {
            // v17.360.13 LogicBuyResourcesCommand::execute
            if (this.m_resourceData != null && !this.m_resourceData.IsNormalResource())
            {
                return -2;
            }

            if (this.m_resource2Data != null && !this.m_resource2Data.IsNormalResource())
            {
                return -3;
            }

            if (this.m_resourceData == null || this.m_resourceCount <= 0)
            {
                return -1;
            }

            LogicClientAvatar playerAvatar = level.GetPlayerAvatar();

            bool buySecondResource = this.m_resource2Data != null && this.m_resource2Count > 0;

            if (playerAvatar.GetUnusedResourceCap(this.m_resourceData) < this.m_resourceCount ||
                buySecondResource && playerAvatar.GetUnusedResourceCap(this.m_resource2Data) < this.m_resource2Count)
            {
                return -1;
            }

            int resourceCost = LogicGamePlayUtil.GetResourceDiamondCost(this.m_resourceCount, this.m_resourceData);
            int resource2Cost = buySecondResource ? LogicGamePlayUtil.GetResourceDiamondCost(this.m_resource2Count, this.m_resource2Data) : 0;

            if (!playerAvatar.HasEnoughDiamonds(resourceCost + resource2Cost, true, level))
            {
                return -1;
            }

            playerAvatar.UseDiamonds(resourceCost + resource2Cost);
            playerAvatar.GetChangeListener().DiamondPurchaseMade(5, this.m_resourceData.GetGlobalID(), this.m_resourceCount, resourceCost, level.GetVillageType());

            if (buySecondResource)
            {
                playerAvatar.GetChangeListener().DiamondPurchaseMade(5, this.m_resource2Data.GetGlobalID(), this.m_resource2Count, resource2Cost, level.GetVillageType());
            }

            playerAvatar.CommodityCountChangeHelper(0, this.m_resourceData, this.m_resourceCount);

            if (buySecondResource)
            {
                playerAvatar.CommodityCountChangeHelper(0, this.m_resource2Data, this.m_resource2Count);
            }

            if (this.m_command != null)
            {
                int commandType = (int) this.m_command.GetCommandType();

                if (commandType >= 5000 && commandType < 7000)
                {
                    this.m_command.Execute(level);
                }
            }

            return 0;
        }
    }
}