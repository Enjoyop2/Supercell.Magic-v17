namespace Supercell.Magic.Logic.Command.Home
{
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Logic.Manager;
    using Supercell.Magic.Titan.DataStream;

    public class LogicClaimStreakEventRewardCommand : LogicCommand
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
            LogicStreakEventManager streakEventManager = level.GetStreakEventManager();

            if (streakEventManager.GetEvent() == null)
            {
                return -1;
            }

            if (!streakEventManager.HasUnlockedReward(this.m_tier, this.m_premium))
            {
                return -2;
            }

            if (streakEventManager.HasClaimedReward(this.m_tier, this.m_premium))
            {
                return -3;
            }

            if (level.GetPlayerAvatar() == null)
            {
                return -4;
            }

            if (!streakEventManager.IsOnlyLeagueBoostTier(this.m_tier))
            {
                if (!streakEventManager.CanClaimReward(this.m_tier, this.m_premium, this.m_alternative))
                {
                    return -5;
                }

                if (!streakEventManager.ClaimReward(this.m_tier, this.m_premium, this.m_alternative))
                {
                    return -6;
                }
            }

            return streakEventManager.ClaimLeagueBoostForTier(this.m_tier) ? 0 : -7;
        }

        public override LogicCommandType GetCommandType()
        {
            return LogicCommandType.CLAIM_STREAK_EVENT_REWARD;
        }
    }
}
