namespace Supercell.Magic.Logic.Command.Home
{
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Titan.DataStream;

    public sealed class LogicMarkHeroProgressionRewardSeenCommand : LogicCommand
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
            manager.SetLastSeenReward(this.m_rewardIndex);
            return 0;
        }

        public override LogicCommandType GetCommandType()
        {
            return LogicCommandType.MARK_HERO_PROGRESSION_REWARD_SEEN;
        }
    }
}
