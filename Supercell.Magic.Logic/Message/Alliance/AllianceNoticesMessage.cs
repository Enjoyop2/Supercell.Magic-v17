namespace Supercell.Magic.Logic.Message.Alliance
{
    using Supercell.Magic.Titan.Message;
    using Supercell.Magic.Titan.Util;

    // v17.360.13 0x100CB753C / 0x100CB7600
    public sealed class AllianceNoticesMessage : PiranhaMessage
    {
        public const int MESSAGE_TYPE = 23193;
        private LogicArrayList<AllianceNotice> m_notices;

        public AllianceNoticesMessage() : this(0) { }
        public AllianceNoticesMessage(short messageVersion) : base(messageVersion) { }

        public override void Decode()
        {
            base.Decode();
            this.m_notices = null;
            if (!this.m_stream.ReadBoolean())
                return;

            int count = this.m_stream.ReadVInt();
            this.m_notices = new LogicArrayList<AllianceNotice>();
            for (int i = 0; i < count; i++)
            {
                AllianceNotice notice = null;
                if (this.m_stream.ReadBoolean())
                {
                    notice = new AllianceNotice();
                    notice.Decode(this.m_stream);
                }
                this.m_notices.Add(notice);
            }
        }

        public override void Encode()
        {
            base.Encode();
            this.m_stream.WriteBoolean(this.m_notices != null);
            if (this.m_notices == null)
                return;

            this.m_stream.WriteVInt(this.m_notices.Size());
            for (int i = 0; i < this.m_notices.Size(); i++)
            {
                AllianceNotice notice = this.m_notices[i];
                this.m_stream.WriteBoolean(notice != null);
                notice?.Encode(this.m_stream);
            }
        }

        public override short GetMessageType() => MESSAGE_TYPE;
        public override int GetServiceNodeType() => 9;

        public override void Destruct()
        {
            base.Destruct();
            this.m_notices = null;
        }

        public LogicArrayList<AllianceNotice> GetNotices() => this.m_notices;
        public void SetNotices(LogicArrayList<AllianceNotice> value) => this.m_notices = value;

        public LogicArrayList<AllianceNotice> RemoveNotices()
        {
            LogicArrayList<AllianceNotice> notices = this.m_notices;
            this.m_notices = null;
            return notices;
        }
    }
}
