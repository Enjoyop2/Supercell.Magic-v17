namespace Supercell.Magic.Logic.Command.Server
{
    using Supercell.Magic.Logic.Avatar;
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Titan.DataStream;
    using Supercell.Magic.Titan.Math;

    /// <summary>The clan that the player helps in the event of the clan, as long as the event lasts.</summary>
    public sealed class LogicAllianceEventProgressUpdateAvatarLockedAllianceCommand : LogicServerCommand
    {
        private long m_allianceId;
        private bool m_locked;
        private int m_eventId;

        public override void Decode(ByteStream stream)
        {
            base.Decode(stream);

            this.m_allianceId = stream.ReadVLong();
            this.m_locked = stream.ReadBoolean();
            this.m_eventId = stream.ReadVInt();
        }

        public override void Encode(ChecksumEncoder encoder)
        {
            base.Encode(encoder);

            encoder.WriteVLong(this.m_allianceId);
            encoder.WriteBoolean(this.m_locked);
            encoder.WriteVInt(this.m_eventId);
        }

        public override LogicCommandType GetCommandType()
        {
            return LogicCommandType.ALLIANCE_EVENT_PROGRESS_UPDATE_AVATAR_LOCKED_ALLIANCE;
        }

        public override int Execute(LogicLevel level)
        {
            // v17.360.13 LogicAllianceEventProgressUpdateAvatarLockedAllianceCommand::execute (0x100977F34)
            if (level == null)
            {
                return -1;
            }

            if (level.GetState() != 1)
            {
                return -2;
            }

            LogicClientAvatar playerAvatar = level.GetPlayerAvatar();

            if (playerAvatar == null)
            {
                return -3;
            }

            playerAvatar.SetLockedAllianceId(this.m_locked ? (LogicLong) this.m_allianceId : null);
            playerAvatar.SetLockedEventId(this.m_locked ? this.m_eventId : -1);
            return 0;
        }
    }
}
