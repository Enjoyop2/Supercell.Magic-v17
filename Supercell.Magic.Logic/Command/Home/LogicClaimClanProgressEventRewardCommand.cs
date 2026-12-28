namespace Supercell.Magic.Logic.Command.Home
{
    using Supercell.Magic.Logic.Avatar;
    using Supercell.Magic.Logic.Calendar;
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Logic.Manager;
    using Supercell.Magic.Logic.Util;
    using Supercell.Magic.Titan.DataStream;
    using Supercell.Magic.Titan.Math;

    /// <summary>The player takes a reward of the event of the clan.</summary>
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
            // v17.360.13 LogicClaimClanProgressEventRewardCommand::execute (0x100853EE8)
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

            LogicEventRewardTrack track = level.GetEventRewardTrackManager().GetTrack(eventId, 0);

            if (track == null)
            {
                return -8;
            }

            if (this.m_tierIndex < 0 || this.m_tierIndex >= track.GetTiers().Size())
            {
                return -9;
            }

            LogicEventRewardTrackTier tier = track.GetTiers()[this.m_tierIndex];

            if (tier?.GetReward() == null)
            {
                return -10;
            }

            if (track.GetClaimed().IndexOf(this.m_tierIndex) == -1)
            {
                level.GetHomeOwnerAvatarChangeListener().Slot712(avatar.GetAllianceId(), eventId, this.m_tierIndex, tier.GetProgress());
            }

            return 0;
        }
    }
}
