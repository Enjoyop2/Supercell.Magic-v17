namespace Supercell.Magic.Logic.Command.Home
{
    using Supercell.Magic.Logic.Avatar;
    using Supercell.Magic.Logic.Calendar;
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Logic.Util;
    using Supercell.Magic.Titan.DataStream;

    /// <summary>A claimed task has one step more than its goal.</summary>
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
            int goal = calendarEvent.GetTask().Quantity;

            if (progress > goal)
            {
                return -3;
            }

            if (progress < goal)
            {
                return -4;
            }

            LogicBoosterData boosterData = (LogicBoosterData) calendarEvent.GetRewardBooster();

            if (boosterData != null && !this.m_alternative &&
                !EventRewardUtil.CanClaimBoosterReward(playerAvatar, boosterData, calendarEvent.GetRewardBoosterAmount()))
            {
                return -5;
            }

            if (calendarEvent.GetCalendarEventType() == LogicCalendarEvent.EVENT_TYPE_TASK_NPC_CHALLENGE)
            {
                LogicNpcData eventSlot = ((LogicCalendarEventTaskNpcChallenge) calendarEvent).GetEventSlot();

                playerAvatar.SetNpcStars(eventSlot, goal + 1);
                playerAvatar.GetChangeListener().CommodityCountChanged(0, eventSlot, goal + 1);
            }
            else
            {
                playerAvatar.SetTaskEventProgress(calendarEvent, goal + 1);
            }

            level.GetActionsTracker().CompletedEventGoal();
            EventRewardUtil.ClaimEventRewards(level, calendarEvent.GetRewardXP(), calendarEvent.GetRewardGems(), boosterData,
                                              calendarEvent.GetRewardBoosterAmount());

            return 0;
        }

        public override LogicCommandType GetCommandType()
        {
            return LogicCommandType.CLAIM_TASK_EVENT_REWARD;
        }
    }
}
