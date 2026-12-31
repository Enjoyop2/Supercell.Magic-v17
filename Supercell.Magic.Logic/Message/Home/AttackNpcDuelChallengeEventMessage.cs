namespace Supercell.Magic.Logic.Message.Home
{
    using Supercell.Magic.Titan.Message;

    public sealed class AttackNpcDuelChallengeEventMessage : PiranhaMessage
    {
        public const int MESSAGE_TYPE = 13786;

        private bool m_flag144;
        private int m_eventId;

        public AttackNpcDuelChallengeEventMessage() : this(0)
        {
        }

        public AttackNpcDuelChallengeEventMessage(short messageVersion) : base(messageVersion)
        {
        }

        public override void Decode()
        {
            base.Decode();
            this.m_flag144 = this.m_stream.ReadBoolean();
            this.m_eventId = this.m_stream.ReadVInt();
        }

        public override void Encode()
        {
            base.Encode();
            this.m_stream.WriteBoolean(this.m_flag144);
            this.m_stream.WriteVInt(this.m_eventId);
        }

        public override int GetMessageType() => MESSAGE_TYPE;
        public override int GetServiceNodeType() => 10;

        public int GetEventId() => this.m_eventId;
        public void SetEventId(int value) => this.m_eventId = value;

        public bool GetFlag144() => this.m_flag144;
        public void SetFlag144(bool value) => this.m_flag144 = value;
    }
}
