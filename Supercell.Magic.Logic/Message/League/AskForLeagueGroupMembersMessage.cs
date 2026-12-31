namespace Supercell.Magic.Logic.Message.League
{
    using Supercell.Magic.Titan.Message;

    public sealed class AskForLeagueGroupMembersMessage : PiranhaMessage
    {
        public const int MESSAGE_TYPE = 19593;

        private bool m_value145 = true;
        private bool m_value144 = true;

        public AskForLeagueGroupMembersMessage() : base(0) { }

        public override int GetMessageType() => MESSAGE_TYPE;

        public override int GetServiceNodeType() => 74;

        public bool GetValue145() => this.m_value145;

        public void SetValue145(bool value) => this.m_value145 = value;

        public bool GetValue144() => this.m_value144;

        public void SetValue144(bool value) => this.m_value144 = value;

        public override void Decode()
        {
            base.Decode();
            this.m_value145 = this.m_stream.ReadBoolean();
            this.m_value144 = this.m_stream.ReadBoolean();
        }

        public override void Encode()
        {
            base.Encode();
            this.m_stream.WriteBoolean(this.m_value145);
            this.m_stream.WriteBoolean(this.m_value144);
        }
    }
}
