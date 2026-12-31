namespace Supercell.Magic.Logic.Message.Battle
{
    using Supercell.Magic.Titan.Message;

    public sealed class MatchmakingDebugStatusDataMessage : PiranhaMessage
    {
        public const int MESSAGE_TYPE = 28851;

        private int m_value148;
        private bool m_value152;
        private int m_value144;

        public MatchmakingDebugStatusDataMessage() : base(0) { }

        public override int GetMessageType() => MESSAGE_TYPE;

        public override int GetServiceNodeType() => 7;

        public int GetValue148() => this.m_value148;

        public void SetValue148(int value) => this.m_value148 = value;

        public bool GetValue152() => this.m_value152;

        public void SetValue152(bool value) => this.m_value152 = value;

        public int GetValue144() => this.m_value144;

        public void SetValue144(int value) => this.m_value144 = value;

        public override void Decode()
        {
            base.Decode();
            this.m_value148 = this.m_stream.ReadVInt();
            this.m_value152 = this.m_stream.ReadBoolean();
            this.m_value144 = this.m_stream.ReadVInt();
        }

        public override void Encode()
        {
            base.Encode();
            this.m_stream.WriteVInt(this.m_value148);
            this.m_stream.WriteBoolean(this.m_value152);
            this.m_stream.WriteVInt(this.m_value144);
        }
    }
}
