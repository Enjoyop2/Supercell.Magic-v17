namespace Supercell.Magic.Logic.Message.Alliance
{
    using Supercell.Magic.Titan.Math;
    using Supercell.Magic.Titan.Message;

    public class JoinAllianceMessage : PiranhaMessage
    {
        public const int MESSAGE_TYPE = 12733;
        private string m_value168;

        private LogicLong m_allianceId;
        private LogicLong m_currentAllianceId;
        private string m_noticeId;

        public JoinAllianceMessage() : this(0)
        {
            // JoinAllianceMessage.
        }

        public JoinAllianceMessage(short messageVersion) : base(messageVersion)
        {
            // JoinAllianceMessage.
        }

        public override void Decode()
        {
            base.Decode();
            this.m_allianceId = this.m_stream.ReadLong();
            if (this.m_stream.ReadBoolean())
                this.m_currentAllianceId = this.m_stream.ReadLong();
            if (this.m_stream.ReadBoolean())
                this.m_noticeId = this.m_stream.ReadString(36);
            if (this.m_stream.ReadBoolean())
                this.m_value168 = this.m_stream.ReadString(100);
        }

        public override void Encode()
        {
            base.Encode();
            this.m_stream.WriteLong(this.m_allianceId);
            this.m_stream.WriteBoolean(this.m_currentAllianceId != null);
            if (this.m_currentAllianceId != null)
                this.m_stream.WriteLong(this.m_currentAllianceId);
            this.m_stream.WriteBoolean(this.m_noticeId != null);
            if (this.m_noticeId != null)
                this.m_stream.WriteString(this.m_noticeId);
            this.m_stream.WriteBoolean(this.m_value168 != null);
            if (this.m_value168 != null)
                this.m_stream.WriteString(this.m_value168);
        }

        public override int GetMessageType()
        {
            return JoinAllianceMessage.MESSAGE_TYPE;
        }

        public override int GetServiceNodeType()
        {
            return 10;
        }

        public override void Destruct()
        {
            base.Destruct();

            this.m_allianceId = null;
            this.m_currentAllianceId = null;
            this.m_noticeId = null;
            this.m_value168 = null;
        }

        public LogicLong RemoveAllianceId()
        {
            LogicLong tmp = this.m_allianceId;
            this.m_allianceId = null;
            return tmp;
        }

        public void SetAllianceId(LogicLong value)
        {
            this.m_allianceId = value;
        }

        public LogicLong RemoveCurrentAllianceId()
        {
            LogicLong tmp = this.m_currentAllianceId;
            this.m_currentAllianceId = null;
            return tmp;
        }

        public void SetCurrentAllianceId(LogicLong value)
        {
            this.m_currentAllianceId = value;
        }

        public string GetNoticeId()
        {
            return this.m_noticeId;
        }

        public void SetNoticeId(string value)
        {
            this.m_noticeId = value;
        }

        public string GetValue168() => this.m_value168;
        public void SetValue168(string value) => this.m_value168 = value;
    }
}
