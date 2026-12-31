namespace Supercell.Magic.Logic.Message.Avatar.Attack
{
    using Supercell.Magic.Titan.Math;
    using Supercell.Magic.Titan.Message;

    public sealed class StartFriendlyChallengeAttackByCodeMessage : PiranhaMessage
    {
        public const int MESSAGE_TYPE = 10061;

        private bool m_value144;
        private int m_value168;
        private LogicLong m_allianceId;
        private LogicLong m_streamEntryId;

        public StartFriendlyChallengeAttackByCodeMessage() : base(0) { }

        public override int GetMessageType() => MESSAGE_TYPE;

        public override int GetServiceNodeType() => 9;

        public bool GetValue144() => this.m_value144;

        public void SetValue144(bool value) => this.m_value144 = value;

        public int GetValue168() => this.m_value168;

        public void SetValue168(int value) => this.m_value168 = value;

        public LogicLong GetAllianceId() => this.m_allianceId;

        public void SetAllianceId(LogicLong value) => this.m_allianceId = value;

        public LogicLong GetStreamEntryId() => this.m_streamEntryId;

        public void SetStreamEntryId(LogicLong value) => this.m_streamEntryId = value;

        public override void Decode()
        {
            base.Decode();
            this.m_value144 = this.m_stream.ReadBoolean();
            this.m_value168 = this.m_stream.ReadVInt();
            this.m_allianceId = this.m_stream.ReadBoolean() ? this.m_stream.ReadLong() : null;
            this.m_streamEntryId = this.m_stream.ReadBoolean() ? this.m_stream.ReadLong() : null;
        }

        public override void Encode()
        {
            base.Encode();
            this.m_stream.WriteBoolean(this.m_value144);
            this.m_stream.WriteVInt(this.m_value168);
            this.m_stream.WriteBoolean(this.m_allianceId != null);
            if (this.m_allianceId != null)
                this.m_stream.WriteLong(this.m_allianceId);
            this.m_stream.WriteBoolean(this.m_streamEntryId != null);
            if (this.m_streamEntryId != null)
                this.m_stream.WriteLong(this.m_streamEntryId);
        }
    }
}
