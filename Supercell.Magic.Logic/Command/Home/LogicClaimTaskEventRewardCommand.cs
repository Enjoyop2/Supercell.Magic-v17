namespace Supercell.Magic.Logic.Command.Home
{
    using Supercell.Magic.Logic.Avatar;
    using Supercell.Magic.Logic.Calendar;
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.Helper;
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Logic.Util;
    using Supercell.Magic.Titan.DataStream;

    // Claimed tasks exceed the goal by one. A challenge has a flag of its own.
    public class LogicClaimTaskEventRewardCommand : LogicCommand
    {
        private int m_eventId;
        private bool m_alternative;

        public override void Decode(ByteStream stream)
        {
            base.Decode(stream);
            this.m_eventId = stream.ReadInt();
            this.m_alternative = stream.ReadBoolean();
        }

        public override void Encode(ChecksumEncoder encoder)
        {
            base.Encode(encoder);
            encoder.WriteInt(this.m_eventId);
            encoder.WriteBoolean(this.m_alternative);
        }

        public override int Execute(LogicLevel level)
        {
            LogicClientAvatar playerAvatar = level.GetPlayerAvatar();
            LogicCalendarEventTask calendarEvent = level.GetCalendar().GetCalendarEventById(this.m_eventId) as LogicCalendarEventTask;

            if (calendarEvent == null)
            {
                return -1;
            }

            if (!calendarEvent.IsActive(level.GetGameMode().GetCurrentTime()))
            {
                return -2;
            }

            int progress = playerAvatar.GetTaskEventProgress(calendarEvent);
            int goal = calendarEvent.GetTask().GetQuantity();

            LogicNpcData eventSlot = (calendarEvent as LogicCalendarEventTaskNpcChallenge)?.GetEventSlot();

            if (eventSlot != null ? playerAvatar.IsNpcRewardClaimed(eventSlot) : progress > goal)
            {
                return -3;
            }

            if (progress < goal)
            {
                return -4;
            }

            LogicBoosterData boosterData = (LogicBoosterData) calendarEvent.GetRewardBooster();
            int boosterAmount = calendarEvent.GetRewardBoosterAmount();
            Reward reward = null;

            if (calendarEvent.GetRewardData() is LogicBoosterData rewardBooster)
            {
                boosterData = rewardBooster;
                boosterAmount = calendarEvent.GetRewardQuantity();
            }

            if (!this.m_alternative)
            {
                if (boosterData != null)
                {
                    if (!EventRewardUtil.CanClaimBoosterReward(playerAvatar, boosterData, boosterAmount))
                    {
                        return -5;
                    }
                }
                else if (calendarEvent.GetRewardData() != null)
                {
                    reward = new Reward(calendarEvent.GetRewardData(), calendarEvent.GetRewardQuantity(), false, false, 9);

                    if (!RewardHelper.CanTakeReward(level, reward))
                    {
                        return -5;
                    }
                }
            }

            if (reward != null)
            {
                RewardHelper.TakeReward(level, reward, this.m_eventId, 0, 16);
            }

            if (eventSlot != null)
            {
                playerAvatar.SetNpcRewardClaimed(eventSlot, true);
                playerAvatar.GetChangeListener().CommodityCountChanged(5, eventSlot, 1);
            }
            else
            {
                playerAvatar.SetTaskEventProgress(calendarEvent, goal + 1);
            }

            level.GetActionsTracker().CompletedEventGoal();
            EventRewardUtil.ClaimEventRewards(level, calendarEvent.GetRewardXP(), calendarEvent.GetRewardGems(), boosterData, boosterAmount);

            return 0;
        }

        public override LogicCommandType GetCommandType()
        {
            return LogicCommandType.CLAIM_TASK_EVENT_REWARD;
        }
    }
}
