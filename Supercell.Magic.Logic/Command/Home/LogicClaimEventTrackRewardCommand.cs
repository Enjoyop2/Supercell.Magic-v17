namespace Supercell.Magic.Logic.Command.Home
{
    using Supercell.Magic.Logic.Avatar;
    using Supercell.Magic.Logic.Calendar;
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Logic.Manager;
    using Supercell.Magic.Logic.Util;
    using Supercell.Magic.Titan.DataStream;

    public class LogicClaimEventTrackRewardCommand : LogicCommand
    {
        private bool m_sellOverflow;
        private int m_rewardIndex;
        private int m_trackId;
        private int m_tierIndex;
        private int m_eventId;

        public override void Decode(ByteStream stream)
        {
            base.Decode(stream);
            this.m_sellOverflow = stream.ReadBoolean();
            this.m_tierIndex = stream.ReadVInt();
            this.m_trackId = stream.ReadVInt();
            this.m_rewardIndex = stream.ReadVInt();
            this.m_eventId = stream.ReadVInt();
        }

        public override void Encode(ChecksumEncoder encoder)
        {
            base.Encode(encoder);
            encoder.WriteBoolean(this.m_sellOverflow);
            encoder.WriteVInt(this.m_tierIndex);
            encoder.WriteVInt(this.m_trackId);
            encoder.WriteVInt(this.m_rewardIndex);
            encoder.WriteVInt(this.m_eventId);
        }

        public override int Execute(LogicLevel level)
        {
            if (level == null)
                return -1;
            if (LogicEventRewardTrackUtil.GetClientAvatar(level) == null)
                return -2;
            if (level.GetCalendar() == null)
                return -3;

            LogicCalendarEvent calendarEvent = level.GetCalendar().GetCalendarEventById(this.m_eventId);
            if (calendarEvent == null)
                return -4;

            int now = level.GetGameMode().GetCurrentTime();
            if (!calendarEvent.IsActive(now))
                return -5;
            if (level.GetEventRewardTrackManager() == null)
                return -6;

            LogicEventRewardTrack track = level.GetEventRewardTrackManager().GetTrack(this.m_eventId, this.m_trackId);
            if (track == null)
                return -7;
            if (now > track.GetEndTime())
                return -8;
            if (!calendarEvent.CanClaimTrack(level, this.m_trackId))
                return -15;
            if ((uint) this.m_tierIndex >= track.GetTiers().Size())
                return -9;
            long progress = track.GetProgress();
            if (!track.IsTierUnlocked(this.m_tierIndex, progress) || track.GetTiers()[this.m_tierIndex].GetReward() == null)
                return -10;
            if (track.GetClaimed().IndexOf(this.m_tierIndex) >= 0)
                return -11;

            if (this.m_rewardIndex < 0)
                return -12;
            LogicDataSlot reward = track.GetRewardIfClaimable(this.m_tierIndex, this.m_rewardIndex, progress);
            if (reward == null)
                return -12;

            int validation = level.CanClaimReward(reward, level, this.m_sellOverflow, true);
            if (validation != 0)
                return validation;
            if (!level.ClaimReward(this.m_tierIndex, progress, track, level, this.m_sellOverflow, this.m_rewardIndex, false))
                return -14;

            level.GetGameListener()?.EventTrackRewardClaimed(reward, this.m_eventId, this.m_sellOverflow);
            if (calendarEvent.GetCalendarEventType() == 56 && level.GetHomeOwnerAvatar().GetChangeListener() is { } listener)
            {
                var tier = track.GetTiers()[this.m_tierIndex];
                listener.EventPassRewardClaimed(this.m_eventId, reward.GetData(), reward.GetCount(), tier.GetProgress(),
                    level.GetEventPassLevel() == 1, this.m_rewardIndex, track.GetRewardCount(this.m_tierIndex));
            }
            return 0;
        }

        public override LogicCommandType GetCommandType()
        {
            return LogicCommandType.CLAIM_EVENT_TRACK_REWARD;
        }
    }
}
