namespace Supercell.Magic.Logic.Message.Avatar.Stream
{
    using Supercell.Magic.Titan.Message;

    public sealed class InjectAvatarStreamEntryDebugMessage : PiranhaMessage
    {
        public const int MESSAGE_TYPE = 17491;
        private AvatarStreamEntry m_entry;

        public InjectAvatarStreamEntryDebugMessage() : base(0) { }

        public override int GetMessageType() => MESSAGE_TYPE;

        public override int GetServiceNodeType() => 10;

        public override void Decode()
        {
            base.Decode();
            var type = (AvatarStreamEntryType)this.m_stream.ReadInt();
            this.m_entry = AvatarStreamEntryFactory.CreateStreamEntryByType(type);
            this.m_entry.Decode(this.m_stream);
        }

        public override void Encode()
        {
            base.Encode();
            this.m_stream.WriteInt((int)this.m_entry.GetStreamEntryType());
            this.m_entry.Encode(this.m_stream);
        }

        public AvatarStreamEntry GetEntry() => this.m_entry;
        public void SetEntry(AvatarStreamEntry value) => this.m_entry = value;
    }
}
