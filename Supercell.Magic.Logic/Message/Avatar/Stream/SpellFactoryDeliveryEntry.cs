namespace Supercell.Magic.Logic.Message.Avatar.Stream
{
    using Supercell.Magic.Logic.Offer;
    using Supercell.Magic.Titan.DataStream;

    internal sealed class SpellFactoryDeliveryEntry : LogicDeliverableBundleDeliveryEntry
    {
        private string m_message = string.Empty;

        internal SpellFactoryDeliveryEntry() : base(5) { }

        public override int GetDeliveryEntryType() => 7;

        public override void Encode(ChecksumEncoder encoder)
        {
            base.Encode(encoder);
            encoder.WriteStringReference(this.m_message);
        }

        public override void Decode(ByteStream stream)
        {
            base.Decode(stream);
            this.m_message = stream.ReadStringReference(2048);
        }
    }
}
