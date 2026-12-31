namespace Supercell.Magic.Logic.Command.Home
{
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Titan.DataStream;

    public sealed class LogicMarkCraftingTradeRequestCommand : LogicCommand
    {
        private int m_popupIndex = -1;

        public override void Decode(ByteStream stream)
        {
            base.Decode(stream);
            this.m_popupIndex = stream.ReadVInt();
        }

        public override void Encode(ChecksumEncoder encoder)
        {
            base.Encode(encoder);
            encoder.WriteVInt(this.m_popupIndex);
        }

        public override int Execute(LogicLevel level)
        {
            if (level == null)
                return -3;
            return (level?.GetPlayerAvatar() != null ? level.GetCraftingEventManager() : null)?.MarkTradeRequest(this.m_popupIndex) ?? -1;
        }

        public override LogicCommandType GetCommandType()
        {
            return LogicCommandType.MARK_CRAFTING_TRADE_REQUEST;
        }
    }
}
