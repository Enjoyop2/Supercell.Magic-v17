namespace Supercell.Magic.Logic.Command.Home
{
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Logic.Manager;
    using Supercell.Magic.Titan.DataStream;

    public class LogicClaimProgressTrackEventRewardCommand : LogicCommand
    {
        private bool m_premium;
        private bool m_alternative;
        private int m_tier;

        public override void Decode(ByteStream stream)
        {
            base.Decode(stream);
            this.m_premium = stream.ReadBoolean();
            this.m_alternative = stream.ReadBoolean();
            this.m_tier = stream.ReadVInt();
        }

        public override void Encode(ChecksumEncoder encoder)
        {
            base.Encode(encoder);
            encoder.WriteBoolean(this.m_premium);
            encoder.WriteBoolean(this.m_alternative);
            encoder.WriteVInt(this.m_tier);
        }

        public override int Execute(LogicLevel level)
        {
            LogicProgressTrackEventManager progressTrackEventManager = level.GetProgressTrackEventManager();

            if (!progressTrackEventManager.IsEventShopActive())
            {
                return -1;
            }

            if (!progressTrackEventManager.HasUnlockedReward(this.m_tier, this.m_premium))
            {
                return -2;
            }

            if (progressTrackEventManager.HasClaimedReward(this.m_tier, this.m_premium))
            {
                return -3;
            }

            if (level.GetPlayerAvatar() == null)
            {
                return -4;
            }

            if (!progressTrackEventManager.CanClaimReward(this.m_tier, this.m_premium, this.m_alternative))
            {
                return -5;
            }

            return progressTrackEventManager.ClaimReward(this.m_tier, this.m_premium, this.m_alternative) ? 0 : -6;
        }

        public override LogicCommandType GetCommandType()
        {
            return LogicCommandType.CLAIM_PROGRESS_TRACK_EVENT_REWARD;
        }
    }
}
