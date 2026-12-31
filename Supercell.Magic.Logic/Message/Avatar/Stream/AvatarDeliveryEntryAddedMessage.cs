namespace Supercell.Magic.Logic.Message.Avatar.Stream
{
    using Supercell.Magic.Logic.Offer;
    using Supercell.Magic.Titan.Message;

    public sealed class AvatarDeliveryEntryAddedMessage : PiranhaMessage
    {
        public const int MESSAGE_TYPE = 22001;
        private LogicDeliveryEntry m_entry;

        public AvatarDeliveryEntryAddedMessage() : base(0) { }

        public override int GetMessageType() => MESSAGE_TYPE;

        public override int GetServiceNodeType() => 9;

        public override void Decode()
        {
            base.Decode();
            int type = this.m_stream.ReadInt();
            this.m_entry = DeliveryEntryFactory.CreateByType(type);
            this.m_entry.Decode(this.m_stream);
        }

        public override void Encode()
        {
            base.Encode();
            this.m_stream.WriteInt(this.m_entry.GetDeliveryEntryType());
            this.m_entry.Encode(this.m_stream);
        }

        public LogicDeliveryEntry GetEntry() => this.m_entry;
        public void SetEntry(LogicDeliveryEntry value) => this.m_entry = value;
    }
}
