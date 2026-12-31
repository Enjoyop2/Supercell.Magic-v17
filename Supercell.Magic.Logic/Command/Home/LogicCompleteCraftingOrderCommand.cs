namespace Supercell.Magic.Logic.Command.Home
{
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Titan.DataStream;

    public sealed class LogicCompleteCraftingOrderCommand : LogicCommand
    {
        private bool m_useDiamonds;
        private int m_orderIndex;

        public override void Decode(ByteStream stream)
        {
            base.Decode(stream);
            this.m_useDiamonds = stream.ReadBoolean();
            this.m_orderIndex = stream.ReadVInt();
        }

        public override void Encode(ChecksumEncoder encoder)
        {
            base.Encode(encoder);
            encoder.WriteBoolean(this.m_useDiamonds);
            encoder.WriteVInt(this.m_orderIndex);
        }

        public override int Execute(LogicLevel level)
        {
            if (level == null)
                return -3;
            return (level?.GetPlayerAvatar() != null ? level.GetCraftingEventManager() : null)?.CompleteOrder(this.m_orderIndex, this.m_useDiamonds) ?? -1;
        }

        public override LogicCommandType GetCommandType()
        {
            return LogicCommandType.COMPLETE_CRAFTING_ORDER;
        }
    }
}
