namespace Supercell.Magic.Logic.Message.Alliance.War
{
    using Supercell.Magic.Titan.Math;
    using Supercell.Magic.Titan.Message;

    public sealed class WarSignupViaAllianceStreamEntrySuccessMessage : PiranhaMessage
    {
        public const int MESSAGE_TYPE = 28368;

        private LogicLong m_avatarId;
        private bool m_participating;
        private LogicLong m_streamEntryId;

        public WarSignupViaAllianceStreamEntrySuccessMessage() : base(0)
        {
        }

        public override void Decode()
        {
            base.Decode();

            this.m_avatarId = this.m_stream.ReadBoolean() ? this.m_stream.ReadLong() : null;
            this.m_participating = this.m_stream.ReadBoolean();
            this.m_streamEntryId = this.m_stream.ReadBoolean() ? this.m_stream.ReadLong() : null;
        }

        public override void Encode()
        {
            base.Encode();

            this.m_stream.WriteBoolean(this.m_avatarId != null);

            if (this.m_avatarId != null)
            {
                this.m_stream.WriteLong(this.m_avatarId);
            }

            this.m_stream.WriteBoolean(this.m_participating);
            this.m_stream.WriteBoolean(this.m_streamEntryId != null);

            if (this.m_streamEntryId != null)
            {
                this.m_stream.WriteLong(this.m_streamEntryId);
            }
        }

        public override int GetMessageType() => MESSAGE_TYPE;

        public override int GetServiceNodeType() => 11;

        public override void Destruct()
        {
            base.Destruct();

            this.m_avatarId = null;
            this.m_participating = false;
            this.m_streamEntryId = null;
        }

        public LogicLong GetAvatarId() => this.m_avatarId;

        public void SetAvatarId(LogicLong value) => this.m_avatarId = value;

        public bool IsParticipating() => this.m_participating;

        public void SetParticipating(bool value) => this.m_participating = value;

        public LogicLong GetStreamEntryId() => this.m_streamEntryId;

        public void SetStreamEntryId(LogicLong value) => this.m_streamEntryId = value;
    }
}
