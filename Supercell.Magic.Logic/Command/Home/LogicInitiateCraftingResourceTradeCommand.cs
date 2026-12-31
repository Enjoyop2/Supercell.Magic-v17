namespace Supercell.Magic.Logic.Command.Home
{
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Titan.DataStream;

    public sealed class LogicInitiateCraftingResourceTradeCommand : LogicCommand
    {
        private int m_sourceCount;
        private int m_requestedCount;
        private int m_sourceResourceId;
        private int m_targetResourceId;

        public override void Decode(ByteStream stream)
        {
            base.Decode(stream);
            this.m_sourceCount = stream.ReadVInt();
            this.m_requestedCount = stream.ReadVInt();
            this.m_sourceResourceId = stream.ReadInt();
            if (!LogicHomeDataReference.IsValid(this.m_sourceResourceId, 2))
                this.m_sourceResourceId = 0;
            this.m_targetResourceId = stream.ReadInt();
            if (!LogicHomeDataReference.IsValid(this.m_targetResourceId, 2))
                this.m_targetResourceId = 0;
        }

        public override void Encode(ChecksumEncoder encoder)
        {
            base.Encode(encoder);
            encoder.WriteVInt(this.m_sourceCount);
            encoder.WriteVInt(this.m_requestedCount);
            encoder.WriteInt(this.m_sourceResourceId);
            encoder.WriteInt(this.m_targetResourceId);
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
                return -9;
            if (requested < 1)
                return -10;

            var manager = level?.GetPlayerAvatar() != null ? level.GetCraftingEventManager() : null;
            if (manager == null)
                return -3;
            if (!manager.HasTradeSlot())
                return -4;
            if (!manager.IsValidTrade(source, count, target, requested))
                return -5;
            var player = level.GetPlayerAvatar();
            if (player == null)
                return -6;
            if (!player.IsInAlliance())
                return -7;
            if (player.GetResourceCount(source) < count)
                return -8;
            if (manager.GetTradeCooldown() > 0)
                return -11;

            player.CommodityCountChangeHelper(0, source, -count);
            manager.StartTradeCooldown();
            manager.InitiateTrade(source, count, target, requested);
            return 0;
        }

        public override LogicCommandType GetCommandType()
        {
            return LogicCommandType.INITIATE_CRAFTING_RESOURCE_TRADE;
        }
    }
}
