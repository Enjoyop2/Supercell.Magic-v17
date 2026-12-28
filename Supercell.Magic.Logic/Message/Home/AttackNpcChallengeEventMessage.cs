namespace Supercell.Magic.Logic.Message.Home
{
    using Supercell.Magic.Titan.Message;

    // MapScreen::attackNpcChallenge (0x10033F6BC) stores the event id at +144.
    public sealed class AttackNpcChallengeEventMessage : PiranhaMessage
    {
        public const int MESSAGE_TYPE = 10400;

        private int m_value144;
        private int m_value148;
        private bool m_value152;

        public AttackNpcChallengeEventMessage() : this(0)
        {
        }

        public AttackNpcChallengeEventMessage(short messageVersion) : base(messageVersion)
        {
        }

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

        public override short GetMessageType() => MESSAGE_TYPE;
        public override int GetServiceNodeType() => 10;

        public int GetValue144() => this.m_value144;
        public void SetValue144(int value) => this.m_value144 = value;
        public int GetValue148() => this.m_value148;
        public void SetValue148(int value) => this.m_value148 = value;
        public bool GetValue152() => this.m_value152;
        public void SetValue152(bool value) => this.m_value152 = value;
    }
}
