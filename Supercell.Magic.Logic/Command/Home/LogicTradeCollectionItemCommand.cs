namespace Supercell.Magic.Logic.Command.Home
{
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Titan.DataStream;

    public sealed class LogicTradeCollectionItemCommand : LogicCommand
    {
        private int m_sourceItemId;
        private int m_targetItemId;
        private bool m_useDiamonds;
        private long m_tradeId;

        public override void Decode(ByteStream stream)
        {
            base.Decode(stream);
            this.m_sourceItemId = stream.ReadInt();
            if (!LogicHomeDataReference.IsValid(this.m_sourceItemId, 113))
                this.m_sourceItemId = 0;
            this.m_targetItemId = stream.ReadInt();
            if (!LogicHomeDataReference.IsValid(this.m_targetItemId, 113))
                this.m_targetItemId = 0;
            this.m_useDiamonds = stream.ReadBoolean();
            this.m_tradeId = stream.ReadVLong();
        }

        public override void Encode(ChecksumEncoder encoder)
        {
            base.Encode(encoder);
            encoder.WriteInt(this.m_sourceItemId);
            encoder.WriteInt(this.m_targetItemId);
            encoder.WriteBoolean(this.m_useDiamonds);
            encoder.WriteVLong(this.m_tradeId);
        }

        public override int Execute(LogicLevel level)
        {
            var source = LogicDataTables.GetDataById(this.m_sourceItemId) as LogicCollectionItemData;
            if (source == null)
                return -1;
            var target = LogicDataTables.GetDataById(this.m_targetItemId) as LogicCollectionItemData;
            if (target == null)
                return -2;
            if (source.GetRarity() != target.GetRarity())
                return -3;
            if (source == target)
                return -4;

            var manager = level?.GetPlayerAvatar() != null ? level.GetCollectionItemManager() : null;
            if (manager == null)
                return -5;
            if (!manager.IsItemInCurrentSeason(source))
                return -6;
            if (!manager.IsItemInCurrentSeason(target))
                return -7;

            int cost = 0;
            if (this.m_useDiamonds)
            {
                if (!manager.CanTradeForDiamonds())
                    return -11;
                var player = level.GetPlayerAvatar();
                if (player == null)
                    return -8;
                cost = source.GetGemCost();
                if (!player.HasEnoughDiamonds(cost, true, level))
                    return -9;
                player.UseDiamonds(cost);
                player.GetChangeListener().DiamondPurchaseMade(38, source.GetGlobalID(), 0, cost, level.GetVillageType());
            }
            else
            {
                if (!manager.CanDonate(source))
                    return -10;
                manager.RemoveItem(source, 6, 1);
            }
            manager.Trade(this.m_tradeId, source, target, cost);
            return 0;
        }

        public override LogicCommandType GetCommandType()
        {
            return LogicCommandType.TRADE_COLLECTION_ITEM;
        }
    }
}
