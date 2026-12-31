namespace Supercell.Magic.Logic.Command.Home
{
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Titan.DataStream;

    public sealed class LogicPurchaseChainOfferStepCommand : LogicCommand
    {
        private int m_step;
        private int m_offerId;

        public override void Decode(ByteStream stream)
        {
            base.Decode(stream);
            this.m_step = stream.ReadVInt();
            this.m_offerId = stream.ReadVInt();
        }

        public override void Encode(ChecksumEncoder encoder)
        {
            base.Encode(encoder);
            encoder.WriteVInt(this.m_step);
            encoder.WriteVInt(this.m_offerId);
        }

        public override int Execute(LogicLevel level)
        {
            var manager = level?.GetPlayerAvatar() != null ? level.GetChainOfferManager() : null;
            if (manager == null)
                return -1;
            int id = this.m_offerId;
            int step = this.m_step;
            if (step < 0 || step >= manager.GetStepCount(id) || !manager.IsAvailable(id, step))
                return -2;
            int type = manager.GetStepType(id, step);
            if (type < 0)
                return -3;
            if (type == 2)
                return -4;
            var player = level.GetPlayerAvatar();
            if (player == null)
                return -5;

            if (type == 1)
            {
                int cost = manager.GetDiamondCost(id, step);
                if (cost < 1)
                    return -3;
                if (!player.HasEnoughDiamonds(cost, true, level))
                    return -5;
                player.UseDiamonds(cost);
                player.GetChangeListener()?.DiamondPurchaseMade(40, id, step, cost, level.GetVillageType());
            }
            manager.DeliverStep(id, step, player);
            manager.StepPurchased(id, step, type == 1);
            return 0;
        }

        public override LogicCommandType GetCommandType()
        {
            return LogicCommandType.PURCHASE_CHAIN_OFFER_STEP;
        }
    }
}
