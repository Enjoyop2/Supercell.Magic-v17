namespace Supercell.Magic.Logic.Offer
{
    using Supercell.Magic.Logic.Helper;
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Titan.DataStream;
    using Supercell.Magic.Titan.Util;

    public class LogicResourcesDeliveryEntry : LogicDeliveryEntry
    {
        private LogicArrayList<LogicDeliverableResource> m_resources;

        public LogicResourcesDeliveryEntry(int source = 0) : base(source)
        {
        }

        public override void Destruct()
        {
            base.Destruct();
            this.m_resources = null;
        }

        public override void Encode(ChecksumEncoder encoder)
        {
            base.Encode(encoder);
            encoder.WriteBoolean(this.m_resources != null);

            if (this.m_resources != null)
            {
                encoder.WriteVInt(this.m_resources.Size());

                for (int i = 0; i < this.m_resources.Size(); i++)
                {
                    encoder.WriteBoolean(this.m_resources[i] != null);
                    this.m_resources[i]?.Encode(encoder);
                }
            }
        }

        public override void Decode(ByteStream stream)
        {
            base.Decode(stream);
            this.m_resources = null;

            if (stream.ReadBoolean())
            {
                this.m_resources = new LogicArrayList<LogicDeliverableResource>();

                for (int i = stream.ReadVInt(); i > 0; i--)
                {
                    LogicDeliverableResource resource = null;

                    if (stream.ReadBoolean())
                    {
                        resource = new LogicDeliverableResource();
                        resource.Decode(stream);
                    }

                    this.m_resources.Add(resource);
                }
            }
        }

        public override int GetDeliveryEntryType()
        {
            return 2;
        }

        public override bool Deliver(LogicLevel level, LogicDeliveryResult result)
        {
            if (level.GetHomeOwnerAvatar() == null || this.m_resources == null)
            {
                return false;
            }

            for (int i = 0; i < this.m_resources.Size(); i++)
            {
                LogicDeliveryHelper.Deliver(level, this.m_resources[i], result);
            }

            return true;
        }
    }
}
