namespace Supercell.Magic.Logic.Command.Home
{
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Logic.Manager;
    using Supercell.Magic.Titan.DataStream;

    public class LogicClaimBattlePassRewardCommand : LogicCommand
    {
        private int m_tier;
        private bool m_premium;
        private bool m_alternative;

        public override void Decode(ByteStream stream)
        {
            base.Decode(stream);
            this.m_tier = stream.ReadInt();
            this.m_premium = stream.ReadBoolean();
            this.m_alternative = stream.ReadBoolean();
        }

        public override void Encode(ChecksumEncoder encoder)
        {
            base.Encode(encoder);
            encoder.WriteInt(this.m_tier);
            encoder.WriteBoolean(this.m_premium);
            encoder.WriteBoolean(this.m_alternative);
        }

        public override int Execute(LogicLevel level)
        {
            LogicBattlePassManager battlePassManager = level.GetBattlePassManager();

            if (battlePassManager.GetSeason() == null)
            {
                return -1;
            }

            if (!battlePassManager.HasUnlockedReward(this.m_tier, this.m_premium))
            {
                return -2;
            }

            if (battlePassManager.HasClaimedReward(this.m_tier, this.m_premium))
            {
                return -3;
            }

            if (level.GetPlayerAvatar() == null)
            {
                return -4;
            }

            if (!battlePassManager.CanClaimReward(this.m_tier, this.m_premium, this.m_alternative))
            {
                return -5;
            }

            battlePassManager.ClaimReward(this.m_tier, this.m_premium, this.m_alternative);
            return 0;
        }

        public override LogicCommandType GetCommandType()
        {
            return LogicCommandType.CLAIM_BATTLE_PASS_REWARD;
        }
    }
}
