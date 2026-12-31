namespace Supercell.Magic.Logic.Message.Home
{
    using System.IO;
    using Supercell.Magic.Titan.Math;
    using Supercell.Magic.Titan.Message;

    public sealed class SetCopyLayoutDataMessage : PiranhaMessage
    {
        public const int MESSAGE_TYPE = 28321;

        private LogicLong m_targetHomeId;
        private CopyLayoutDataEntry[] m_entries;

        public SetCopyLayoutDataMessage() : base(0) { }

        public override int GetMessageType() => MESSAGE_TYPE;

        public override int GetServiceNodeType() => 10;

        public LogicLong GetTargetHomeId() => this.m_targetHomeId;
        public void SetTargetHomeId(LogicLong value) => this.m_targetHomeId = value;

        public CopyLayoutDataEntry[] GetEntries() => this.m_entries;
        public void SetEntries(CopyLayoutDataEntry[] value) => this.m_entries = value;

        public override void Decode()
        {
            base.Decode();
            if (this.m_stream.ReadBoolean())
                this.m_targetHomeId = this.m_stream.ReadLong();
            int count = this.m_stream.ReadInt();
            if (count > (this.m_stream.GetLength() - this.m_stream.GetOffset()) / 13)
                throw new InvalidDataException("Invalid copy layout entry count.");

            if (count > 0)
                this.m_entries = new CopyLayoutDataEntry[count];
            for (int i = 0; i < count; i++)
            {
                this.m_entries[i] = new CopyLayoutDataEntry();
                this.m_entries[i].Decode(this.m_stream);
            }
        }

        public override void Encode()
        {
            base.Encode();
            this.m_stream.WriteBoolean(this.m_targetHomeId != null);
            if (this.m_targetHomeId != null)
                this.m_stream.WriteLong(this.m_targetHomeId);

            int count = this.m_entries?.Length ?? 0;
            this.m_stream.WriteInt(count);
            for (int i = 0; i < count; i++)
                this.m_entries[i].Encode(this.m_stream);
        }
    }
}
