namespace Supercell.Magic.Logic.Command.Home
{
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Titan.DataStream;

    public sealed class LogicTradeCraftingResourcesCommand : LogicCommand
    {
        private bool m_useDiamonds;
        private int m_targetResourceId;
        private int m_sourceResourceId;
        private int m_requestedCount;
        private long m_tradeId;
        private int m_sourceCount;

        public override void Decode(ByteStream stream)
        {
            base.Decode(stream);
            this.m_useDiamonds = stream.ReadBoolean();
            this.m_targetResourceId = stream.ReadInt();
            if (!LogicHomeDataReference.IsValid(this.m_targetResourceId, 2))
                this.m_targetResourceId = 0;
            this.m_sourceResourceId = stream.ReadInt();
            if (!LogicHomeDataReference.IsValid(this.m_sourceResourceId, 2))
                this.m_sourceResourceId = 0;
            this.m_requestedCount = stream.ReadVInt();
            this.m_tradeId = stream.ReadVLong();
            this.m_sourceCount = stream.ReadVInt();
        }

        public override void Encode(ChecksumEncoder encoder)
        {
            base.Encode(encoder);
            encoder.WriteBoolean(this.m_useDiamonds);
            encoder.WriteInt(this.m_targetResourceId);
            encoder.WriteInt(this.m_sourceResourceId);
            encoder.WriteVInt(this.m_requestedCount);
            encoder.WriteVLong(this.m_tradeId);
            encoder.WriteVInt(this.m_sourceCount);
        }

        public override int Execute(LogicLevel level)
        {
            var source = LogicDataTables.GetDataById(this.m_sourceResourceId) as LogicResourceData;
            if (source == null)
                return -1;
            var target = LogicDataTables.GetDataById(this.m_targetResourceId) as LogicResourceData;
            if (target == null)
                return -2;
            int count = this.m_sourceCount;
            int requested = this.m_requestedCount;
            if (count < 1)
                return -8;
            if (requested < 1)
                return -9;

            var manager = level?.GetPlayerAvatar() != null ? level.GetCraftingEventManager() : null;
            if (manager == null)
                return -3;
            if (!manager.HasTradeSlot())
                return -4;
            var player = level.GetPlayerAvatar();
            if (player == null)
                return -5;

            int diamonds = 0;
            if (this.m_useDiamonds)
            {
                diamonds = manager.GetTradeCost(source, count);
                if (diamonds < 1)
                    return -11;
                if (!player.HasEnoughDiamonds(diamonds, true, level))
                    return -6;
                player.UseDiamonds(diamonds);
                player.GetChangeListener().DiamondPurchaseMade(5, source.GetGlobalID(), 0, diamonds, level.GetVillageType());
            }
            else
            {
                if (player.GetResourceCount(source) < count)
                    return -7;
                player.CommodityCountChangeHelper(0, source, -count);
            }
            manager.Trade(this.m_tradeId, source, count, target, requested, diamonds);
            return 0;
        }

        public override LogicCommandType GetCommandType()
        {
            return LogicCommandType.TRADE_CRAFTING_RESOURCES;
        }
    }
}
