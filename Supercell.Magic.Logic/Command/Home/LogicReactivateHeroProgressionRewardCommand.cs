namespace Supercell.Magic.Logic.Command.Home
{
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Titan.DataStream;

    public sealed class LogicReactivateHeroProgressionRewardCommand : LogicCommand
    {
        private int m_rewardIndex;

        public override void Decode(ByteStream stream)
        {
            base.Decode(stream);
            this.m_rewardIndex = stream.ReadVInt();
        }

        public override void Encode(ChecksumEncoder encoder)
        {
            base.Encode(encoder);
            encoder.WriteVInt(this.m_rewardIndex);
        }

        public override int Execute(LogicLevel level)
        {
            var manager = level?.GetPlayerAvatar() != null ? level.GetHeroProgressionManager() : null;
            if (manager == null)
                return -1;
            if (!manager.HasEvent())
                return -2;
            if ((uint) this.m_rewardIndex >= manager.GetRewardCount())
                return -3;
            if (manager.GetNodeType(this.m_rewardIndex) != 1)
                return -4;
            return manager.ReactivateReward(this.m_rewardIndex) ? 0 : -5;
        }

        public override LogicCommandType GetCommandType()
        {
            return LogicCommandType.REACTIVATE_HERO_PROGRESSION_REWARD;
        }
    }
}
