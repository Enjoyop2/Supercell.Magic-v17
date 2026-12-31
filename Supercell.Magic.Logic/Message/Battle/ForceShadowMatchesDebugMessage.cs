namespace Supercell.Magic.Logic.Message.Battle
{
    using Supercell.Magic.Titan.Math;
    using Supercell.Magic.Titan.Message;

    public sealed class ForceShadowMatchesDebugMessage : PiranhaMessage
    {
        public const int MESSAGE_TYPE = 16832;

        private LogicLong m_value152;
        private bool m_value144;

        public ForceShadowMatchesDebugMessage() : base(0) { }

        public override int GetMessageType() => MESSAGE_TYPE;

        public override int GetServiceNodeType() => 7;

        public LogicLong GetValue152() => this.m_value152;

        public void SetValue152(LogicLong value) => this.m_value152 = value;

        public bool GetValue144() => this.m_value144;

        public void SetValue144(bool value) => this.m_value144 = value;

        public override void Decode()
        {
            base.Decode();
            this.m_value152 = this.m_stream.ReadBoolean() ? this.m_stream.ReadLong() : null;
            this.m_value144 = this.m_stream.ReadBoolean();
        }

        public override void Encode()
        {
            base.Encode();
            this.m_stream.WriteBoolean(this.m_value152 != null);
            if (this.m_value152 != null)
                this.m_stream.WriteLong(this.m_value152);
            this.m_stream.WriteBoolean(this.m_value144);
        }
    }
}
