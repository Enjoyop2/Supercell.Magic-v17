namespace Supercell.Magic.Logic.Message.Alliance.Stream
{
    using Supercell.Magic.Titan.DataStream;

    public sealed class ChatEmoteStreamEntry : StreamEntry
    {
        private int m_emoteId;

        public override void Decode(ByteStream stream)
        {
            base.Decode(stream);
            this.m_emoteId = stream.ReadVInt();
        }

        public override void Encode(ChecksumEncoder encoder)
        {
            base.Encode(encoder);
            encoder.WriteVInt(this.m_emoteId);
        }

        public int GetEmoteId() => this.m_emoteId;
        public void SetEmoteId(int value) => this.m_emoteId = value;

        public override StreamEntryType GetStreamEntryType() => StreamEntryType.CHAT_EMOTE;
    }
}
