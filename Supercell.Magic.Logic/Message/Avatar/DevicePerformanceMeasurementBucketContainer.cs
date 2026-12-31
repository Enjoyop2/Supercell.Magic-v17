namespace Supercell.Magic.Logic.Message.Avatar
{
    using Supercell.Magic.Titan.DataStream;
    using Supercell.Magic.Titan.Util;

    public sealed class DevicePerformanceMeasurementBucketContainer
    {
        private LogicArrayList<DevicePerformanceMeasurementBucket> m_buckets;
        private int m_value0;

        public void Decode(ByteStream stream)
        {
            this.m_buckets = null;
            if (stream.ReadBoolean())
            {
                this.m_buckets = new LogicArrayList<DevicePerformanceMeasurementBucket>();
                for (int count = stream.ReadVInt(); count > 0; count--)
                {
                    DevicePerformanceMeasurementBucket entry = null;
                    if (stream.ReadBoolean())
                    {
                        entry = new DevicePerformanceMeasurementBucket();
                        entry.Decode(stream);
                    }
                    this.m_buckets.Add(entry);
                }
            }
            this.m_value0 = stream.ReadVInt();
        }

        public void Encode(ChecksumEncoder encoder)
        {
            encoder.WriteBoolean(this.m_buckets != null);
            if (this.m_buckets != null)
            {
                encoder.WriteVInt(this.m_buckets.Size());
                for (int i = 0; i < this.m_buckets.Size(); i++)
                {
                    DevicePerformanceMeasurementBucket entry = this.m_buckets[i];
                    encoder.WriteBoolean(entry != null);
                    entry?.Encode(encoder);
                }
            }
            encoder.WriteVInt(this.m_value0);
        }

        public LogicArrayList<DevicePerformanceMeasurementBucket> GetBuckets() => this.m_buckets;
        public void SetBuckets(LogicArrayList<DevicePerformanceMeasurementBucket> value) => this.m_buckets = value;
        public int GetValue0() => this.m_value0;
        public void SetValue0(int value) => this.m_value0 = value;
    }
}
