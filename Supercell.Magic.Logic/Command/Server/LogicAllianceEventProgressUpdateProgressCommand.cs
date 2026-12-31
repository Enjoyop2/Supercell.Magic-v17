namespace Supercell.Magic.Logic.Command.Server
{
    using Supercell.Magic.Logic.Avatar;
    using Supercell.Magic.Logic.Calendar;
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Logic.Manager;
    using Supercell.Magic.Logic.Util;
    using Supercell.Magic.Titan.DataStream;
    using Supercell.Magic.Titan.Math;
    using Supercell.Magic.Titan.Util;

    public sealed class LogicAllianceEventProgressUpdateProgressCommand : LogicServerCommand
    {
        private LogicArrayList<LogicAllianceEventProgressEntry> m_entries;

        private long m_progress;

        public override void Decode(ByteStream stream)
        {
            base.Decode(stream);
            this.m_entries = null;

            if (stream.ReadBoolean())
            {
                int count = stream.ReadVInt();
                // Only the initial capacity is capped.
                this.m_entries = new LogicArrayList<LogicAllianceEventProgressEntry>(System.Math.Clamp(count, 0, 1024));
                for (int i = 0; i < count; i++)
                {
                    LogicAllianceEventProgressEntry entry = null;
                    if (stream.ReadBoolean())
                    {
                        entry = new LogicAllianceEventProgressEntry();
                        entry.Decode(stream);
                    }

                    this.m_entries.Add(entry);
                }
            }
        }

        public override void Encode(ChecksumEncoder encoder)
        {
            base.Encode(encoder);
            encoder.WriteBoolean(this.m_entries != null);

            if (this.m_entries != null)
            {
                encoder.WriteVInt(this.m_entries.Size());
                for (int i = 0; i < this.m_entries.Size(); i++)
                {
                    LogicAllianceEventProgressEntry entry = this.m_entries[i];
                    encoder.WriteBoolean(entry != null);
                    entry?.Encode(encoder);
                }
            }
        }

        public override int Execute(LogicLevel level)
        {
            if (level == null)
                return -1;
            if (level.GetLiveGlobalManager().IsDynamicFeatureFlagOn("DisableClanEventProgressSync") || level.GetState() != 1)
                return 0;

            LogicClientAvatar avatar = level.GetPlayerAvatar();
            if (avatar == null)
                return -2;

            LogicCalendarEventClanProgress active = LogicClanProgressEventUtil.GetPlayerActiveEvent(level, avatar, level.GetGameMode().GetCurrentTime());
            if (active == null || level.GetEventRewardTrackManager() == null)
                return -3;

            LogicEventRewardTrack track = level.GetEventRewardTrackManager().GetTrack(active.GetId(), 0);
            if (track == null)
                return -4;

            this.m_progress = 0;
            for (int i = 0; i < (this.m_entries?.Size() ?? 0); i++)
            {
                LogicAllianceEventProgressEntry entry = this.m_entries[i];
                if (entry?.GetAllianceId() == null || entry.GetEventId() != active.GetId() ||
                    !LogicLong.Equals(entry.GetAllianceId(), avatar.GetAllianceId()))
                    continue;

                foreach (LogicAllianceEventContribution contribution in entry.GetContributions())
                {
                    long value = contribution.GetContribution();
                    this.m_progress = (this.m_progress ^ long.MaxValue) < value ? long.MaxValue : this.m_progress + value;
                }
                break;
            }

            track.SetProgress(this.m_progress);
            return 0;
        }

        public override LogicCommandType GetCommandType()
        {
            return LogicCommandType.ALLIANCE_EVENT_PROGRESS_UPDATE_PROGRESS;
        }
    }
}
