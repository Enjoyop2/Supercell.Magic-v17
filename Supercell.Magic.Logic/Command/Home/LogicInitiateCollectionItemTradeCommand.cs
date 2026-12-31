namespace Supercell.Magic.Logic.Command.Home
{
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Titan.DataStream;

    public sealed class LogicInitiateCollectionItemTradeCommand : LogicCommand
    {
        private int m_targetItemId;
        private int m_sourceItemId;

        public override void Decode(ByteStream stream)
        {
            base.Decode(stream);
            this.m_targetItemId = stream.ReadInt();
            if (!LogicHomeDataReference.IsValid(this.m_targetItemId, 113))
                this.m_targetItemId = 0;
            this.m_sourceItemId = stream.ReadInt();
            if (!LogicHomeDataReference.IsValid(this.m_sourceItemId, 113))
                this.m_sourceItemId = 0;
        }

        public override void Encode(ChecksumEncoder encoder)
        {
            base.Encode(encoder);
            encoder.WriteInt(this.m_targetItemId);
            encoder.WriteInt(this.m_sourceItemId);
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
            if (!manager.CanDonate(source))
                return -8;
            if (!manager.CanRequest(target))
                return -9;
            if (manager.GetTradeCooldown() > 0)
                return -10;
            if (level.GetHomeOwnerAvatar()?.IsInAlliance() != true)
                return -11;

            manager.RemoveItem(source, 5, 1);
            manager.StartTradeCooldown();
            manager.InitiateTrade(source, target);
            return 0;
        }

        public override LogicCommandType GetCommandType()
        {
            return LogicCommandType.INITIATE_COLLECTION_ITEM_TRADE;
        }
    }
}
