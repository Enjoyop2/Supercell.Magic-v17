namespace Supercell.Magic.Logic.Offer
{
    using Supercell.Magic.Titan.DataStream;

    public sealed class LogicSpellFactoryDeliveryEntry : LogicDeliverableBundleDeliveryEntry
    {
        private string m_message = string.Empty;

        public LogicSpellFactoryDeliveryEntry() : base(5)
        {
        }

        public override void Encode(ChecksumEncoder encoder)
        {
            base.Encode(encoder);
            encoder.WriteString(this.m_message);
        }

        public override void Decode(ByteStream stream)
        {
            base.Decode(stream);
            this.m_message = stream.ReadString(2048);
        }

        public override int GetDeliveryEntryType()
        {
            return 7;
        }
    }
}
