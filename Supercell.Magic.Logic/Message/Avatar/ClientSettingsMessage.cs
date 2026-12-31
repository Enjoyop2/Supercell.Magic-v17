namespace Supercell.Magic.Logic.Message.Avatar
{
    using Supercell.Magic.Titan.Message;

    public sealed class ClientSettingsMessage : PiranhaMessage
    {
        public const int MESSAGE_TYPE = 21941;

        private bool m_value144;
        private int m_value148 = 1;
        private bool m_value152;

        public ClientSettingsMessage() : base(0) { }

        public override int GetMessageType() => MESSAGE_TYPE;

        public override int GetServiceNodeType() => 9;

        public bool GetValue144() => this.m_value144;

        public void SetValue144(bool value) => this.m_value144 = value;

        public int GetValue148() => this.m_value148;

        public void SetValue148(int value) => this.m_value148 = value;

        public bool GetValue152() => this.m_value152;

        public void SetValue152(bool value) => this.m_value152 = value;

        public override void Decode()
        {
            base.Decode();
            this.m_value144 = this.m_stream.ReadBoolean();
            if (!this.m_stream.IsAtEnd())
            {
                this.m_value148 = this.m_stream.ReadInt();
                this.m_value152 = this.m_stream.ReadBoolean();
            }
        }

        public override void Encode()
        {
            base.Encode();
            this.m_stream.WriteBoolean(this.m_value144);
            this.m_stream.WriteInt(this.m_value148);
            this.m_stream.WriteBoolean(this.m_value152);
        }
    }
}
