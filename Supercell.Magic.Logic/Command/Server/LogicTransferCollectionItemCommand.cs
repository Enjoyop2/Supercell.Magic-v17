namespace Supercell.Magic.Logic.Command.Server
{
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Logic.Manager;
    using Supercell.Magic.Titan.DataStream;

    public sealed class LogicTransferCollectionItemCommand : LogicServerCommand
    {
        private int m_count;
        private int m_seasonId;
        private int m_collectionItemId;

        public override void Decode(ByteStream stream)
        {
            base.Decode(stream);
            this.m_count = stream.ReadVInt();
            this.m_seasonId = stream.ReadVInt();
            this.m_collectionItemId = stream.ReadInt();
            if (GlobalID.GetClassID(this.m_collectionItemId) != 114 ||
                LogicDataTables.GetTable(LogicDataType.COLLECTION_ITEM) != null && LogicDataTables.GetDataById(this.m_collectionItemId) == null)
                this.m_collectionItemId = 0;
        }

        public override void Encode(ChecksumEncoder encoder)
        {
            base.Encode(encoder);
            encoder.WriteVInt(this.m_count);
            encoder.WriteVInt(this.m_seasonId);
            encoder.WriteInt(this.m_collectionItemId);
        }

        public override int Execute(LogicLevel level)
        {
            LogicCollectionItemData item = (LogicCollectionItemData) LogicDataTables.GetDataById(this.m_collectionItemId, LogicDataType.COLLECTION_ITEM);
            LogicCollectionItemManager manager = level.GetCollectionItemManager();
            if (item == null || manager == null)
                return 0;

            if (this.m_seasonId != 0)
            {
                manager.SetArchivedItemCount(this.m_seasonId, item, this.m_count);
            }
            else
            {
                int previous = manager.GetItemCount(item);
                if (previous > 0)
                    manager.RemoveItem(item, 1, previous);
                if (this.m_count > 0)
                    manager.AddItem(item, 7, this.m_count);
            }
            return 0;
        }

        public override LogicCommandType GetCommandType()
        {
            return LogicCommandType.TRANSFER_COLLECTION_ITEM;
        }
    }
}
