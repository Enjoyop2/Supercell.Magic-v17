namespace Supercell.Magic.Logic.Command.Home
{
    using Supercell.Magic.Logic.Calendar;
    using Supercell.Magic.Logic.Helper;
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Titan.DataStream;

    public class LogicClaimAnniversaryRewardCommand : LogicCommand
    {
        private int m_rewardIndex;
        private bool m_value20;
        private int m_eventId;

        public override void Decode(ByteStream stream)
        {
            base.Decode(stream);
            this.m_rewardIndex = stream.ReadVInt();
            this.m_value20 = stream.ReadBoolean();
            this.m_eventId = stream.ReadVInt();
        }

        public override void Encode(ChecksumEncoder encoder)
        {
            base.Encode(encoder);
            encoder.WriteVInt(this.m_rewardIndex);
            encoder.WriteBoolean(this.m_value20);
            encoder.WriteVInt(this.m_eventId);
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

            Reward reward = new Reward(anniversaryEvent.GetRewardTypes()[this.m_rewardIndex], anniversaryEvent.GetRewardQuantities()[this.m_rewardIndex], false, this.m_value20, 9);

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
