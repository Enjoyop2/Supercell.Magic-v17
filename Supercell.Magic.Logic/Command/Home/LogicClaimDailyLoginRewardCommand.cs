namespace Supercell.Magic.Logic.Command.Home
{
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Titan.DataStream;

    public sealed class LogicClaimDailyLoginRewardCommand : LogicCommand
    {
        private int m_rewardIndex = -1;
        private int m_calendarEventId = -1;

        public override void Decode(ByteStream stream)
        {
            base.Decode(stream);
            this.m_rewardIndex = stream.ReadVInt();
            this.m_calendarEventId = stream.ReadVInt();
        }

        public override void Encode(ChecksumEncoder encoder)
        {
            base.Encode(encoder);
            encoder.WriteVInt(this.m_rewardIndex);
            encoder.WriteVInt(this.m_calendarEventId);
        }

        public override LogicCommandType GetCommandType()
        {
            return LogicCommandType.CLAIM_DAILY_LOGIN_REWARD;
        }

        public override int Execute(LogicLevel level)
        {
            if (level.GetState() != 1)
            {
                return -1;
            }

            if (this.m_rewardIndex != level.GetDailyLoginManager().GetLastCollectedRewardIndex() + 1)
            {
                return -2;
            }

            return level.GetDailyLoginManager().CollectReward(this.m_rewardIndex) ? 0 : -3;
        }
    }
}
