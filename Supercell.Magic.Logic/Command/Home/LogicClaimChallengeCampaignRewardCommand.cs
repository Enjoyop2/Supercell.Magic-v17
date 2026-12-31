namespace Supercell.Magic.Logic.Command.Home
{
    using Supercell.Magic.Logic.Calendar;
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.Helper;
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Titan.DataStream;

    public class LogicClaimChallengeCampaignRewardCommand : LogicCommand
    {
        private bool m_sellOverflow;
        private int m_eventId;
        private int m_rewardIndex;

        public override void Decode(ByteStream stream)
        {
            base.Decode(stream);
            this.m_rewardIndex = stream.ReadVInt();
            this.m_sellOverflow = stream.ReadBoolean();
            this.m_eventId = stream.ReadVInt();
        }

        public override void Encode(ChecksumEncoder encoder)
        {
            base.Encode(encoder);
            encoder.WriteVInt(this.m_rewardIndex);
            encoder.WriteBoolean(this.m_sellOverflow);
            encoder.WriteVInt(this.m_eventId);
        }

        public override int Execute(LogicLevel level)
        {
            LogicCalendarEvent calendarEvent = level.GetGameMode().GetCalendar().GetCalendarEventById(this.m_eventId);

            if (calendarEvent == null || calendarEvent.GetCalendarEventType() != LogicChallengeCampaignEvent.EVENT_TYPE)
            {
                return -1;
            }

            LogicChallengeCampaignEvent campaignEvent = (LogicChallengeCampaignEvent) calendarEvent;

            if (campaignEvent.HasClaimedReward(this.m_rewardIndex, level))
            {
                return -2;
            }

            if (!campaignEvent.CanClaimReward(this.m_rewardIndex, level.GetPlayerAvatar()))
            {
                return -3;
            }

            LogicData data = campaignEvent.GetRewardTypes()[this.m_rewardIndex];

            if (data == null)
            {
                return -5;
            }

            if (LogicCollectionItemAvailability.HasUnavailableCollectionItem(data, level))
            {
                return -6;
            }

            Reward reward = new Reward(data, campaignEvent.GetRewardQuantities()[this.m_rewardIndex], false, this.m_sellOverflow, 9);

            if (!RewardHelper.CanTakeReward(level, reward))
            {
                return -4;
            }

            RewardHelper.TakeReward(level, reward, this.m_eventId, 0, 9);
            level.TrackClaimedAnniversaryReward(this.m_rewardIndex);

            return 0;
        }

        public override LogicCommandType GetCommandType()
        {
            return LogicCommandType.CLAIM_CHALLENGE_CAMPAIGN_REWARD;
        }
    }
}
