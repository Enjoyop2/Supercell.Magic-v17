namespace Supercell.Magic.Logic.Message.Account
{
    using Supercell.Magic.Titan.Math;
    using Supercell.Magic.Titan.Message;

    public class ReportUserMessage : PiranhaMessage
    {
        public const int MESSAGE_TYPE = 12289;

        private int m_value144;
        private LogicLong m_reportedAvatarId;
        private int m_value160;

        public ReportUserMessage() : this(0)
        {
            // ReportUserMessage.
        }

        public ReportUserMessage(short messageVersion) : base(messageVersion)
        {
            this.m_value160 = -1;
        }

        public override void Decode()
        {
            base.Decode();

            this.m_value144 = this.m_stream.ReadInt();
            this.m_reportedAvatarId = this.m_stream.ReadLong();

            if (!this.m_stream.IsAtEnd())
            {
                this.m_value160 = this.m_stream.ReadInt();
            }
        }

        public override void Encode()
        {
            base.Encode();

            this.m_stream.WriteInt(this.m_value144);
            this.m_stream.WriteLong(this.m_reportedAvatarId ?? new LogicLong());
            this.m_stream.WriteInt(this.m_value160);
        }

        public override short GetMessageType()
        {
            return ReportUserMessage.MESSAGE_TYPE;
        }

        public override int GetServiceNodeType()
        {
            return 1;
        }

        public override void Destruct()
        {
            base.Destruct();

            this.m_value144 = 0;
            this.m_reportedAvatarId = null;
            this.m_value160 = -1;
        }

        public LogicLong RemoveReportedAvatarId()
        {
            LogicLong tmp = this.m_reportedAvatarId;
            this.m_reportedAvatarId = null;
            return tmp;
        }

        public void SetReportedAvatarId(LogicLong value)
        {
            this.m_reportedAvatarId = value;
        }
    }
}