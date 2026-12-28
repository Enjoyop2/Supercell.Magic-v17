namespace Supercell.Magic.Logic.Command.Home
{
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Titan.DataStream;

    public sealed class LogicNewShopItemsSeenCommand : LogicCommand
    {
        private LogicDataType m_newShopItemsType;
        private int m_newShopItemsIndex;
        private int m_newShopItemsCount;


        public LogicNewShopItemsSeenCommand()
        {
            // LogicNewShopItemsSeenCommand.
        }

        public LogicNewShopItemsSeenCommand(int index, int type, int count)
        {
            this.m_newShopItemsIndex = index;
            this.m_newShopItemsType = (LogicDataType) type;
            this.m_newShopItemsCount = count;
        }

        public override void Decode(ByteStream stream)
        {
            base.Decode(stream);
            this.m_newShopItemsCount = stream.ReadVInt();
            this.m_newShopItemsIndex = stream.ReadVInt();
            this.m_newShopItemsType = (LogicDataType) stream.ReadVInt();
        }

        public override void Encode(ChecksumEncoder encoder)
        {
            base.Encode(encoder);
            encoder.WriteVInt(this.m_newShopItemsCount);
            encoder.WriteVInt(this.m_newShopItemsIndex);
            encoder.WriteVInt((int) this.m_newShopItemsType);
        }

        public override LogicCommandType GetCommandType()
        {
            return LogicCommandType.NEW_SHOP_ITEMS_SEEN;
        }

        public override void Destruct()
        {
            base.Destruct();
        }

        public override int Execute(LogicLevel level)
        {
            if (this.m_newShopItemsType == LogicDataType.BUILDING ||
                this.m_newShopItemsType == LogicDataType.TRAP ||
                this.m_newShopItemsType == LogicDataType.DECO)
            {
                LogicDataTable table = LogicDataTables.GetTable(this.m_newShopItemsType);

                // Not in Game.i64: the client reads past the table, the server refuses the index.
                if (this.m_newShopItemsIndex >= 0 && this.m_newShopItemsIndex < table.GetItemCount() &&
                    level.SetUnlockedShopItemCount((LogicGameObjectData) table.GetItemAt(this.m_newShopItemsIndex), this.m_newShopItemsIndex,
                                                   this.m_newShopItemsCount, level.GetVillageType()))
                {
                    return 0;
                }

                return -2;
            }

            return -1;
        }
    }
}