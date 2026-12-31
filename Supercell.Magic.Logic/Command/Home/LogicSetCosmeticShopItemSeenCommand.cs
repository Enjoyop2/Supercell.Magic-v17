namespace Supercell.Magic.Logic.Command.Home
{
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Titan.DataStream;

    public sealed class LogicSetCosmeticShopItemSeenCommand : LogicCommand
    {
        private int m_itemId;

        public override void Decode(ByteStream stream)
        {
            base.Decode(stream);
            this.m_itemId = stream.ReadInt();
            if (!LogicHomeDataReference.IsValid(this.m_itemId))
                this.m_itemId = 0;
        }

        public override void Encode(ChecksumEncoder encoder)
        {
            base.Encode(encoder);
            encoder.WriteInt(this.m_itemId);
        }

        public override int Execute(LogicLevel level)
        {
            LogicData data = LogicDataTables.GetDataById(this.m_itemId);
            if (data == null)
                return -1;
            level.GetLastSeenManager().SetCosmeticShopItemSeen(data, true);
            return 0;
        }

        public override LogicCommandType GetCommandType()
        {
            return LogicCommandType.SET_COSMETIC_SHOP_ITEM_SEEN;
        }
    }
}
