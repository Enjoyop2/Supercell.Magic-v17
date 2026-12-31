namespace Supercell.Magic.Logic.Message.Alliance.Stream
{
    using Supercell.Magic.Titan.Message;

    public sealed class SendAllianceChatEmoteMessage : PiranhaMessage
    {
        public const int MESSAGE_TYPE = 16354;

        private int m_emoteId;

        public SendAllianceChatEmoteMessage() : base(0) { }

        public override int GetMessageType() => MESSAGE_TYPE;

        public override int GetServiceNodeType() => 9;

        public int GetEmoteId() => this.m_emoteId;

        public void SetEmoteId(int value) => this.m_emoteId = value;

        public override void Decode()
        {
            base.Decode();
            this.m_emoteId = this.m_stream.ReadVInt();
        }

        public override void Encode()
        {
            base.Encode();
            this.m_stream.WriteVInt(this.m_emoteId);
        }
    }
}
