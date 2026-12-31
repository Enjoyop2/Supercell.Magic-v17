namespace Supercell.Magic.Logic.Message.Alliance
{
    using Supercell.Magic.Titan.Util;
    using Supercell.Magic.Titan.Message;

    public sealed class AllianceEventProgressUpdateMessage : PiranhaMessage
    {
        public const int MESSAGE_TYPE = 28291;

        private LogicArrayList<AllianceEventProgress> m_progress;

        public AllianceEventProgressUpdateMessage() : base(0) { }

        public override int GetMessageType() => MESSAGE_TYPE;

        public override int GetServiceNodeType() => 11;

        public override void Decode()
        {
            base.Decode();
            this.m_progress = null;
            if (this.m_stream.ReadBoolean())
            {
                this.m_progress = new LogicArrayList<AllianceEventProgress>();
                for (int count = this.m_stream.ReadVInt(); count > 0; count--)
                {
                    AllianceEventProgress entry = null;
                    if (this.m_stream.ReadBoolean())
                    {
                        entry = new AllianceEventProgress();
                        entry.Decode(this.m_stream);
                    }
                    this.m_progress.Add(entry);
                }
            }
        }

        public override void Encode()
        {
            base.Encode();
            this.m_stream.WriteBoolean(this.m_progress != null);
            if (this.m_progress != null)
            {
                this.m_stream.WriteVInt(this.m_progress.Size());
                for (int i = 0; i < this.m_progress.Size(); i++)
                {
                    AllianceEventProgress entry = this.m_progress[i];
                    this.m_stream.WriteBoolean(entry != null);
                    entry?.Encode(this.m_stream);
                }
            }
        }

        public LogicArrayList<AllianceEventProgress> GetProgress() => this.m_progress;
        public void SetProgress(LogicArrayList<AllianceEventProgress> value) => this.m_progress = value;
    }
}
