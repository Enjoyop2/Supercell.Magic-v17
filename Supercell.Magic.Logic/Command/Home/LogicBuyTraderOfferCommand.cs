namespace Supercell.Magic.Logic.Command.Home
{
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Logic.Manager;
    using Supercell.Magic.Titan.DataStream;

    /// <summary>The player buys something from the trader.</summary>
    public sealed class LogicBuyTraderOfferCommand : LogicCommand
    {
        private int m_itemIndex;
        private int m_cycleId;

        public override void Decode(ByteStream stream)
        {
            base.Decode(stream);

            this.m_itemIndex = stream.ReadVInt();
            this.m_cycleId = stream.ReadVInt();
        }

        public override void Encode(ChecksumEncoder encoder)
        {
            base.Encode(encoder);

            encoder.WriteVInt(this.m_itemIndex);
            encoder.WriteVInt(this.m_cycleId);
        }

        public override LogicCommandType GetCommandType()
        {
            return LogicCommandType.BUY_TRADER_OFFER;
        }

        public override int Execute(LogicLevel level)
        {
            // v17.360.13 LogicBuyTraderOfferCommand::execute (0x100837EA8)
            if (level.GetPlayerAvatar() == null)
            {
                return -1;
            }

            LogicTraderManager traderManager = level.GetTraderManager();

            if (!traderManager.IsTraderAvailable())
            {
                return -2;
            }

            ILogicTraderCycle cycle = traderManager.GetCurrentCycle();

            if (cycle == null || cycle.GetCycleId() != this.m_cycleId)
            {
                return -3;
            }

            if (!traderManager.CanBuyItem(this.m_itemIndex))
            {
                return -4;
            }

            return traderManager.BuyItem(this.m_itemIndex) ? 0 : -5;
        }
    }
}
