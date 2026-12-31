namespace Supercell.Magic.Logic.Command.Server
{
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Titan.DataStream;

    public sealed class LogicApplyCollectionItemTradeResultCommand : LogicServerCommand
    {
        private int m_collectionItemId;
        private int m_refundedDiamonds;
        private string m_traderName = string.Empty;
        private int m_result;

        public override void Decode(ByteStream stream)
        {
            base.Decode(stream);
            this.m_collectionItemId = stream.ReadInt();
            if (GlobalID.GetClassID(this.m_collectionItemId) != 114 ||
                LogicDataTables.GetTable(LogicDataType.COLLECTION_ITEM) != null && LogicDataTables.GetDataById(this.m_collectionItemId) == null)
                this.m_collectionItemId = 0;
            this.m_refundedDiamonds = stream.ReadVInt();
            this.m_traderName = stream.ReadStringReference(900000);
            this.m_result = stream.ReadVInt();
        }

        public override void Encode(ChecksumEncoder encoder)
        {
            base.Encode(encoder);
            encoder.WriteInt(this.m_collectionItemId);
            encoder.WriteVInt(this.m_refundedDiamonds);
            encoder.WriteStringReference(this.m_traderName);
            encoder.WriteVInt(this.m_result);
        }

        public override int Execute(LogicLevel level)
        {
            LogicCollectionItemData item = (LogicCollectionItemData) LogicDataTables.GetDataById(this.m_collectionItemId, LogicDataType.COLLECTION_ITEM);
            if (this.m_refundedDiamonds > 0)
                level.GetPlayerAvatar()?.AddFreeDiamonds(this.m_refundedDiamonds, 38, item);
            else if (item != null)
                level.GetCollectionItemManager()?.AddItem(item, this.m_result == 0 ? 3 : 4, 1);

            if (this.m_result == 0 && !string.IsNullOrEmpty(this.m_traderName) && item != null)
                level.GetGameListener()?.CollectionItemTradeCompleted(this.m_traderName);
            return 0;
        }

        public override LogicCommandType GetCommandType()
        {
            return LogicCommandType.APPLY_COLLECTION_ITEM_TRADE_RESULT;
        }
    }
}
