namespace Supercell.Magic.Logic.Command.Home
{
    using Supercell.Magic.Logic.Calendar;
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Logic.Manager;
    using Supercell.Magic.Titan.DataStream;

    public class LogicClaimEventTrackRewardCommand : LogicCommand
    {
        private int m_trackId;
        private int m_tierIndex;
        private int m_eventId;

        public override void Decode(ByteStream stream)
        {
            base.Decode(stream);
            this.m_trackId = stream.ReadVInt();
            this.m_tierIndex = stream.ReadVInt();
            this.m_eventId = stream.ReadVInt();
        }

        public override void Encode(ChecksumEncoder encoder)
        {
            base.Encode(encoder);
            encoder.WriteVInt(this.m_trackId);
            encoder.WriteVInt(this.m_tierIndex);
            encoder.WriteVInt(this.m_eventId);
        }

        public override int Execute(LogicLevel level)
        {
            if (LogicEventRewardTrackUtil.GetClientAvatar(level) == null)
            {
                return -2;
            }

            LogicCalendarEvent calendarEvent = level.GetGameMode().GetCalendar().GetCalendarEventById(this.m_eventId);

            if (calendarEvent == null)
            {
                return -4;
            }

            if (!calendarEvent.IsActive(level.GetGameMode().GetCurrentTime()))
            {
                return -5;
            }

            LogicEventRewardTrack track = level.GetEventRewardTrackManager().GetTrack(this.m_eventId, this.m_trackId);

            if (track == null)
            {
                return -7;
            }

            if (this.m_tierIndex < 0 || this.m_tierIndex >= track.GetTiers().Size())
            {
                return -8;
            }

            LogicEventRewardTrackTier tier = track.GetTiers()[this.m_tierIndex];

            if (tier?.GetReward() == null)
            {
                return -9;
            }

            long progress = calendarEvent.GetProgress();

            if (progress < tier.GetProgress())
            {
                return -10;
            }

            return LogicEventRewardTrackUtil.ClaimReward(this.m_tierIndex, progress, track, level) ? 0 : -11;
        }

        public override LogicCommandType GetCommandType()
        {
            return LogicCommandType.CLAIM_EVENT_TRACK_REWARD;
        }
    }
}
