namespace Supercell.Magic.Logic.Message.Debug
{
    using Supercell.Magic.Titan.Message;

    public sealed class GameDebugStatusDataMessage : PiranhaMessage
    {
        public const int MESSAGE_TYPE = 28613;

        private int m_value156;
        private int m_value144;
        private int m_value148;
        private int m_value152;

        public GameDebugStatusDataMessage() : base(0) { }

        public override int GetMessageType() => MESSAGE_TYPE;

        public override int GetServiceNodeType() => 9;

        public int GetValue156() => this.m_value156;

        public void SetValue156(int value) => this.m_value156 = value;

        public int GetValue144() => this.m_value144;

        public void SetValue144(int value) => this.m_value144 = value;

        public int GetValue148() => this.m_value148;

        public void SetValue148(int value) => this.m_value148 = value;

        public int GetValue152() => this.m_value152;

        public void SetValue152(int value) => this.m_value152 = value;

        public override void Decode()
        {
            base.Decode();
            this.m_value156 = this.m_stream.ReadVInt();
            this.m_value144 = this.m_stream.ReadVInt();
            this.m_value148 = this.m_stream.ReadVInt();
            this.m_value152 = this.m_stream.ReadVInt();
        }

        public override void Encode()
        {
            base.Encode();
            this.m_stream.WriteVInt(this.m_value156);
            this.m_stream.WriteVInt(this.m_value144);
            this.m_stream.WriteVInt(this.m_value148);
            this.m_stream.WriteVInt(this.m_value152);
        }
    }
}
