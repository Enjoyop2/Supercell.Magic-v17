namespace Supercell.Magic.Logic.Message.Avatar.Attack
{
    using Supercell.Magic.Titan.Math;
    using Supercell.Magic.Titan.Message;

    public sealed class StartFriendlyChallengeSpectateByLinkMessage : PiranhaMessage
    {
        public const int MESSAGE_TYPE = 19860;

        private LogicLong m_streamEntryId;
        private LogicLong m_allianceId;

        public StartFriendlyChallengeSpectateByLinkMessage() : base(0) { }

        public override int GetMessageType() => MESSAGE_TYPE;

        public override int GetServiceNodeType() => 9;

        public LogicLong GetStreamEntryId() => this.m_streamEntryId;

        public void SetStreamEntryId(LogicLong value) => this.m_streamEntryId = value;

        public LogicLong GetAllianceId() => this.m_allianceId;

        public void SetAllianceId(LogicLong value) => this.m_allianceId = value;

        public override void Decode()
        {
            base.Decode();
            this.m_streamEntryId = this.m_stream.ReadBoolean() ? this.m_stream.ReadLong() : null;
            this.m_allianceId = this.m_stream.ReadBoolean() ? this.m_stream.ReadLong() : null;
        }

        public override void Encode()
        {
            base.Encode();
            this.m_stream.WriteBoolean(this.m_streamEntryId != null);
            if (this.m_streamEntryId != null)
                this.m_stream.WriteLong(this.m_streamEntryId);
            this.m_stream.WriteBoolean(this.m_allianceId != null);
            if (this.m_allianceId != null)
                this.m_stream.WriteLong(this.m_allianceId);
        }
    }
}
