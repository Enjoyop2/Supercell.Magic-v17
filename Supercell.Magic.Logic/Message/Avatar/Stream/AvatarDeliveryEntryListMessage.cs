namespace Supercell.Magic.Logic.Message.Avatar.Stream
{
    using Supercell.Magic.Titan.Debug;
    using Supercell.Magic.Titan.Util;
    using Supercell.Magic.Logic.Offer;
    using Supercell.Magic.Titan.Message;

    public sealed class AvatarDeliveryEntryListMessage : PiranhaMessage
    {
        public const int MESSAGE_TYPE = 22000;
        private LogicArrayList<LogicDeliveryEntry> m_entries;

        public AvatarDeliveryEntryListMessage() : base(0) { }

        public override int GetMessageType() => MESSAGE_TYPE;

        public override int GetServiceNodeType() => 9;

        public override void Decode()
        {
            base.Decode();
            int count = this.m_stream.ReadVInt();
            if (count > 100)
                Debugger.Error("Size of the delivery entry list cannot exceed 100 entries");
            this.m_entries = new LogicArrayList<LogicDeliveryEntry>();
            for (int i = 0; i < count; i++)
            {
                int type = this.m_stream.ReadVInt();
                LogicDeliveryEntry entry = DeliveryEntryFactory.CreateByType(type);
                entry.Decode(this.m_stream);
                this.m_entries.Add(entry);
            }
        }

        public override void Encode()
        {
            base.Encode();
            int count = this.m_entries?.Size() ?? 0;
            this.m_stream.WriteVInt(count);
            for (int i = 0; i < count; i++)
            {
                LogicDeliveryEntry entry = this.m_entries[i];
                this.m_stream.WriteVInt(entry.GetDeliveryEntryType());
                entry.Encode(this.m_stream);
            }
        }

        public LogicArrayList<LogicDeliveryEntry> GetEntries() => this.m_entries;
        public void SetEntries(LogicArrayList<LogicDeliveryEntry> value) => this.m_entries = value;
    }
}
