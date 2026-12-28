namespace Supercell.Magic.Logic.Offer
{
    using Supercell.Magic.Logic.Helper;
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Titan.DataStream;

    public class LogicDeliverableBundleDeliveryEntry : LogicDeliveryEntry
    {
        private LogicDeliverableBundle m_bundle;

        public LogicDeliverableBundleDeliveryEntry(int source = 0) : base(source)
        {
        }

        public override void Destruct()
        {
            base.Destruct();

            if (this.m_bundle != null)
            {
                this.m_bundle.Destruct();
                this.m_bundle = null;
            }
        }

        public override void Encode(ChecksumEncoder encoder)
        {
            base.Encode(encoder);
            encoder.WriteBoolean(this.m_bundle != null);
            this.m_bundle?.Encode(encoder);
        }

        public override void Decode(ByteStream stream)
        {
            base.Decode(stream);
            this.m_bundle = null;

            if (stream.ReadBoolean())
            {
                this.m_bundle = new LogicDeliverableBundle();
                this.m_bundle.Decode(stream);
            }
        }

        public override int GetDeliveryEntryType()
        {
            return 3;
        }

        public override bool Deliver(LogicLevel level, LogicDeliveryResult result)
        {
            if (level.GetHomeOwnerAvatar() == null || this.m_bundle == null)
            {
                return false;
            }

            LogicDeliveryHelper.Deliver(level, this.m_bundle, result);
            return true;
        }
    }
}
