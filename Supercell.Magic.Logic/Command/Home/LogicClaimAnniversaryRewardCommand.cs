namespace Supercell.Magic.Logic.Command.Home
{
    using Supercell.Magic.Logic.Calendar;
    using Supercell.Magic.Logic.Helper;
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Titan.DataStream;

    public class LogicClaimAnniversaryRewardCommand : LogicCommand
    {
        private int m_rewardIndex;
        private bool m_sellOverflow;
        private int m_eventId;

        public override void Decode(ByteStream stream)
        {
            base.Decode(stream);
            this.m_sellOverflow = stream.ReadBoolean();
            this.m_eventId = stream.ReadVInt();
            this.m_rewardIndex = stream.ReadVInt();
        }

        public override void Encode(ChecksumEncoder encoder)
        {
            base.Encode(encoder);
            encoder.WriteBoolean(this.m_sellOverflow);
            encoder.WriteVInt(this.m_eventId);
            encoder.WriteVInt(this.m_rewardIndex);
        }

        public override int Execute(LogicLevel level)
        {
            LogicCalendarEvent calendarEvent = level.GetGameMode().GetCalendar().GetCalendarEventById(this.m_eventId);

            if (calendarEvent == null || calendarEvent.GetCalendarEventType() != LogicAnniversaryEvent.EVENT_TYPE)
            {
                return -1;
            }

            LogicAnniversaryEvent anniversaryEvent = (LogicAnniversaryEvent) calendarEvent;

            if (anniversaryEvent.HasClaimedReward(this.m_rewardIndex, level))
            {
                return -2;
            }

            if (!anniversaryEvent.CanClaimReward(this.m_rewardIndex, level.GetPlayerAvatar()))
            {
                return -3;
            }

            if (anniversaryEvent.GetRewardTypes()[this.m_rewardIndex] == null)
                return -5;

            Reward reward = new Reward(anniversaryEvent.GetRewardTypes()[this.m_rewardIndex], anniversaryEvent.GetRewardQuantities()[this.m_rewardIndex], false, this.m_sellOverflow, 9);

            if (!RewardHelper.CanTakeReward(level, reward))
            {
                return -4;
            }

            RewardHelper.TakeReward(level, reward, anniversaryEvent.GetId(), anniversaryEvent.GetVariantId(), 8);
            level.TrackClaimedAnniversaryReward(this.m_rewardIndex);

            return 0;
        }

        public override LogicCommandType GetCommandType()
        {
            return LogicCommandType.CLAIM_ANNIVERSARY_REWARD;
        }
    }
}
