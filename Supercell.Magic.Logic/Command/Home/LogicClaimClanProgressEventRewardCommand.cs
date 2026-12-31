namespace Supercell.Magic.Logic.Command.Home
{
    using Supercell.Magic.Logic.Avatar;
    using Supercell.Magic.Logic.Calendar;
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Logic.Manager;
    using Supercell.Magic.Logic.Util;
    using Supercell.Magic.Titan.DataStream;
    using Supercell.Magic.Titan.Math;

    public sealed class LogicClaimClanProgressEventRewardCommand : LogicCommand
    {
        private int m_tierIndex;

        public override void Decode(ByteStream stream)
        {
            base.Decode(stream);

            this.m_tierIndex = stream.ReadVInt();
        }

        public override void Encode(ChecksumEncoder encoder)
        {
            base.Encode(encoder);

            encoder.WriteVInt(this.m_tierIndex);
        }

        public override LogicCommandType GetCommandType()
        {
            return LogicCommandType.CLAIM_CLAN_PROGRESS_EVENT_REWARD;
        }

        public override int Execute(LogicLevel level)
        {
            if (level == null)
                return -1;

            LogicClientAvatar avatar = LogicEventRewardTrackUtil.GetClientAvatar(level);

            if (avatar == null)
            {
                return -2;
            }

            if (!avatar.IsInAlliance())
            {
                return -3;
            }

            LogicCalendarEventClanProgress calendarEvent = LogicClanProgressEventUtil.GetPlayerActiveEvent(level, avatar, level.GetGameMode().GetCurrentTime());

            if (calendarEvent == null)
            {
                return -5;
            }

            int eventId = calendarEvent.GetId();

            if (level.GetLastEventIdStore().GetLastEventId(calendarEvent.GetCalendarEventType()) != eventId || avatar.GetLockedEventId() != eventId)
            {
                return -6;
            }

            if (!LogicLong.Equals(avatar.GetLockedAllianceId(), avatar.GetAllianceId()))
            {
                return -4;
            }

            var manager = level.GetEventRewardTrackManager();
            if (manager == null)
                return -7;
            LogicEventRewardTrack track = manager.GetTrack(eventId, 0);

            if (track == null)
            {
                return -8;
            }

            if (level.GetGameMode().GetCurrentTime() > track.GetEndTime())
                return -9;
            if ((uint) this.m_tierIndex >= track.GetTiers().Size())
                return -10;

            LogicEventRewardTrackTier tier = track.GetTiers()[this.m_tierIndex];

            if (tier?.GetReward() == null)
            {
                return -11;
            }

            if (track.GetClaimed().IndexOf(this.m_tierIndex) == -1)
            {
                if (level.CanClaimReward(tier.GetReward(), level, false, true) != 0)
                    return -13;

                level.GetHomeOwnerAvatarChangeListener().ClanProgressEventRewardClaimed(avatar.GetAllianceId(), eventId, this.m_tierIndex, tier.GetProgress());
            }

            return 0;
        }
    }
}
