namespace Supercell.Magic.Logic.Command.Home
{
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Titan.DataStream;

    public sealed class LogicRefreshCraftingOrderCommand : LogicCommand
    {
        private int m_orderIndex;

        public override void Decode(ByteStream stream)
        {
            base.Decode(stream);
            this.m_orderIndex = stream.ReadVInt();
        }

        public override void Encode(ChecksumEncoder encoder)
        {
            base.Encode(encoder);
            encoder.WriteVInt(this.m_orderIndex);
        }

        public override int Execute(LogicLevel level)
        {
            if (level == null)
                return -3;
            return (level?.GetPlayerAvatar() != null ? level.GetCraftingEventManager() : null)?.RefreshOrder(this.m_orderIndex) ?? -1;
        }

        public override LogicCommandType GetCommandType()
        {
            return LogicCommandType.REFRESH_CRAFTING_ORDER;
        }
    }
}
