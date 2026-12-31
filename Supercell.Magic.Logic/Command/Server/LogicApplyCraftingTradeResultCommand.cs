namespace Supercell.Magic.Logic.Command.Server
{
    using Supercell.Magic.Logic.Avatar;
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Logic.Manager;
    using Supercell.Magic.Titan.DataStream;

    public sealed class LogicApplyCraftingTradeResultCommand : LogicServerCommand
    {
        private string m_traderName = string.Empty;
        private int m_refundedDiamonds;
        private int m_eventId;
        private int m_result;
        private int m_resourceId;
        private int m_resourceCount;

        public override void Decode(ByteStream stream)
        {
            base.Decode(stream);
            this.m_traderName = stream.ReadStringReference(900000);
            this.m_refundedDiamonds = stream.ReadVInt();
            this.m_eventId = stream.ReadVInt();
            this.m_result = stream.ReadVInt();
            this.m_resourceId = stream.ReadInt();
            if (GlobalID.GetClassID(this.m_resourceId) != 3 ||
                LogicDataTables.GetTable(LogicDataType.RESOURCE) != null && LogicDataTables.GetDataById(this.m_resourceId) == null)
                this.m_resourceId = 0;
            this.m_resourceCount = stream.ReadVInt();
        }

        public override void Encode(ChecksumEncoder encoder)
        {
            base.Encode(encoder);
            encoder.WriteStringReference(this.m_traderName);
            encoder.WriteVInt(this.m_refundedDiamonds);
            encoder.WriteVInt(this.m_eventId);
            encoder.WriteVInt(this.m_result);
            encoder.WriteInt(this.m_resourceId);
            encoder.WriteVInt(this.m_resourceCount);
        }

        public override int Execute(LogicLevel level)
        {
            LogicClientAvatar avatar = level.GetPlayerAvatar();
            if (avatar == null)
                return 0;

            LogicResourceData resource = (LogicResourceData) LogicDataTables.GetDataById(this.m_resourceId, LogicDataType.RESOURCE);
            int amount = 0;
            if (this.m_refundedDiamonds > 0)
            {
                avatar.AddFreeDiamonds(this.m_refundedDiamonds, 5, resource);
            }
            else if (resource != null && this.m_resourceCount > 0)
            {
                LogicCraftingManager manager = level.GetCraftingManager();
                if (manager == null || manager.GetEventId() == this.m_eventId)
                {
                    amount = manager?.GetTradeAmount(resource, this.m_resourceCount) ?? this.m_resourceCount;
                    if (amount > 0)
                        avatar.CommodityCountChangeHelper(0, resource, amount);
                }
            }
            level.GetGameListener()?.CraftingTradeResultReceived(this.m_result, this.m_traderName, resource, amount);
            return 0;
        }

        public override LogicCommandType GetCommandType()
        {
            return LogicCommandType.APPLY_CRAFTING_TRADE_RESULT;
        }
    }
}
