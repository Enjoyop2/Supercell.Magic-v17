namespace Supercell.Magic.Logic.Message.Battle
{
    using Supercell.Magic.Titan.Math;
    using Supercell.Magic.Titan.Message;

    public sealed class AskForMatchmakingStatusDebugMessage : PiranhaMessage
    {
        public const int MESSAGE_TYPE = 17950;

        private int m_value152;
        private LogicLong m_value144;

        public AskForMatchmakingStatusDebugMessage() : base(0) { }

        public override int GetMessageType() => MESSAGE_TYPE;

        public override int GetServiceNodeType() => 7;

        public int GetValue152() => this.m_value152;

        public void SetValue152(int value) => this.m_value152 = value;

        public LogicLong GetValue144() => this.m_value144;

        public void SetValue144(LogicLong value) => this.m_value144 = value;

        public override void Decode()
        {
            base.Decode();
            this.m_value152 = this.m_stream.ReadVInt();
            this.m_value144 = this.m_stream.ReadBoolean() ? this.m_stream.ReadLong() : null;
        }

        public override void Encode()
        {
            base.Encode();
            this.m_stream.WriteVInt(this.m_value152);
            this.m_stream.WriteBoolean(this.m_value144 != null);
            if (this.m_value144 != null)
                this.m_stream.WriteLong(this.m_value144);
        }
    }
}
