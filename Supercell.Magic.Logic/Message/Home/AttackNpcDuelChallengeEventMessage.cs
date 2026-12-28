namespace Supercell.Magic.Logic.Message.Home
{
    using Supercell.Magic.Titan.Message;

    // MapScreen::attackNpcChallenge (0x10033F6BC) stores the event id at +144.
    public sealed class AttackNpcDuelChallengeEventMessage : PiranhaMessage
    {
        public const int MESSAGE_TYPE = 15717;

        private int m_value144;

        public AttackNpcDuelChallengeEventMessage() : this(0)
        {
        }

        public AttackNpcDuelChallengeEventMessage(short messageVersion) : base(messageVersion)
        {
        }

        public override void Decode()
        {
            base.Decode();
            this.m_value144 = this.m_stream.ReadVInt();
        }

        public override void Encode()
        {
            base.Encode();
            this.m_stream.WriteVInt(this.m_value144);
        }

        public override short GetMessageType() => MESSAGE_TYPE;
        public override int GetServiceNodeType() => 10;

        public int GetValue144() => this.m_value144;
        public void SetValue144(int value) => this.m_value144 = value;
    }
}
