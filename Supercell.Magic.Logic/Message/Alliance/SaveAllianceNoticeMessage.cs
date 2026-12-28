namespace Supercell.Magic.Logic.Message.Alliance
{
    using Supercell.Magic.Titan.Message;

    // v17.360.13 0x100CBD604 / 0x100CBD65C
    public sealed class SaveAllianceNoticeMessage : PiranhaMessage
    {
        public const int MESSAGE_TYPE = 15715;
        private string m_customDescription;
        private bool m_useCustomDescription;
        private int m_background;

        public SaveAllianceNoticeMessage() : this(0) { }
        public SaveAllianceNoticeMessage(short messageVersion) : base(messageVersion) { }

        public override void Decode()
        {
            base.Decode();
            this.m_useCustomDescription = this.m_stream.ReadBoolean();
            this.m_background = this.m_stream.ReadVInt();
            this.m_customDescription = this.m_stream.ReadString(1024);
        }

        public override void Encode()
        {
            base.Encode();
            this.m_stream.WriteBoolean(this.m_useCustomDescription);
            this.m_stream.WriteVInt(this.m_background);
            this.m_stream.WriteString(this.m_customDescription);
        }

        public override short GetMessageType() => MESSAGE_TYPE;
        public override int GetServiceNodeType() => 11;

        public override void Destruct()
        {
            base.Destruct();
            this.m_customDescription = null;
            this.m_useCustomDescription = false;
            this.m_background = 0;
        }

        public string GetCustomDescription() => this.m_customDescription;
        public void SetCustomDescription(string value) => this.m_customDescription = value;

        public bool GetUseCustomDescription() => this.m_useCustomDescription;
        public void SetUseCustomDescription(bool value) => this.m_useCustomDescription = value;

        public int GetBackground() => this.m_background;
        public void SetBackground(int value) => this.m_background = value;
    }
}
