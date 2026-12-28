namespace Supercell.Magic.Logic.Command.Server
{
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Logic.Manager;
    using Supercell.Magic.Logic.Util;
    using Supercell.Magic.Titan.DataStream;

    /// <summary>The answer to a claimed reward of the event of the clan.</summary>
    public sealed class LogicAllianceEventProgressClaimRewardCommand : LogicServerCommand
    {
        private bool m_success;
        private int m_eventId;
        private int m_tierIndex;

        public override void Decode(ByteStream stream)
        {
            base.Decode(stream);

            this.m_success = stream.ReadBoolean();
            this.m_eventId = stream.ReadVInt();
            this.m_tierIndex = stream.ReadVInt();
        }

        public override void Encode(ChecksumEncoder encoder)
        {
            base.Encode(encoder);

            encoder.WriteBoolean(this.m_success);
            encoder.WriteVInt(this.m_eventId);
            encoder.WriteVInt(this.m_tierIndex);
        }

        public override LogicCommandType GetCommandType()
        {
            return LogicCommandType.ALLIANCE_EVENT_PROGRESS_CLAIM_REWARD;
        }

        public override int Execute(LogicLevel level)
        {
            // v17.360.13 LogicAllianceEventProgressClaimRewardCommand::execute (0x1009758E4)
            if (level == null)
            {
                return -1;
            }

            if (level.GetState() != 1)
            {
                return -2;
            }

            if (!this.m_success)
            {
                LogicClanProgressEventUtil.ClaimRewardFailed(level, this.m_eventId, this.m_tierIndex);
                return 0;
            }

            if (level.GetEventRewardTrackManager() == null)
            {
                return -3;
            }

            LogicEventRewardTrack track = level.GetEventRewardTrackManager().GetTrack(this.m_eventId, 0);

            if (track == null)
            {
                return -4;
            }

            if (this.m_tierIndex < 0 || this.m_tierIndex >= track.GetTiers().Size())
            {
                return -5;
            }

            LogicEventRewardTrackTier tier = track.GetTiers()[this.m_tierIndex];

            if (tier == null || tier.GetReward() == null)
            {
                return -6;
            }

            if (!LogicEventRewardTrackUtil.ClaimReward(this.m_tierIndex, tier.GetProgress(), track, level))
            {
                return -7;
            }

            LogicClanProgressEventUtil.ClaimRewardSuccess(level, this.m_eventId, tier.GetReward(), this.m_tierIndex);
            return 0;
        }
    }
}
