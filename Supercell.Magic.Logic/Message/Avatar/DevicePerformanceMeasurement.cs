namespace Supercell.Magic.Logic.Message.Avatar
{
    using Supercell.Magic.Titan.DataStream;
    using Supercell.Magic.Titan.Util;

    public sealed class DevicePerformanceMeasurement
    {
        private int m_value36;
        private long m_value40;
        private int m_value32;
        private string m_value0 = string.Empty;
        private LogicArrayList<DevicePerformanceMeasurementBucketContainer> m_bucketContainers;
        private LogicArrayList<DevicePerformanceMeasurementValue> m_values;

        public void Decode(ByteStream stream)
        {
            this.m_value36 = stream.ReadVInt();
            this.m_value40 = stream.ReadVLong();
            this.m_value32 = stream.ReadVInt();
            this.m_value0 = stream.ReadStringReference(256);
            this.m_bucketContainers = null;
            if (stream.ReadBoolean())
            {
                this.m_bucketContainers = new LogicArrayList<DevicePerformanceMeasurementBucketContainer>();
                for (int count = stream.ReadVInt(); count > 0; count--)
                {
                    DevicePerformanceMeasurementBucketContainer entry = null;
                    if (stream.ReadBoolean())
                    {
                        entry = new DevicePerformanceMeasurementBucketContainer();
                        entry.Decode(stream);
                    }
                    this.m_bucketContainers.Add(entry);
                }
            }
            this.m_values = null;
            if (stream.ReadBoolean())
            {
                this.m_values = new LogicArrayList<DevicePerformanceMeasurementValue>();
                for (int count = stream.ReadVInt(); count > 0; count--)
                {
                    DevicePerformanceMeasurementValue entry = null;
                    if (stream.ReadBoolean())
                    {
                        entry = new DevicePerformanceMeasurementValue();
                        entry.Decode(stream);
                    }
                    this.m_values.Add(entry);
                }
            }
        }

        public void Encode(ChecksumEncoder encoder)
        {
            encoder.WriteVInt(this.m_value36);
            encoder.WriteVLong(this.m_value40);
            encoder.WriteVInt(this.m_value32);
            encoder.WriteStringReference(this.m_value0);
            encoder.WriteBoolean(this.m_bucketContainers != null);
            if (this.m_bucketContainers != null)
            {
                encoder.WriteVInt(this.m_bucketContainers.Size());
                for (int i = 0; i < this.m_bucketContainers.Size(); i++)
                {
                    DevicePerformanceMeasurementBucketContainer entry = this.m_bucketContainers[i];
                    encoder.WriteBoolean(entry != null);
                    entry?.Encode(encoder);
                }
            }
            encoder.WriteBoolean(this.m_values != null);
            if (this.m_values != null)
            {
                encoder.WriteVInt(this.m_values.Size());
                for (int i = 0; i < this.m_values.Size(); i++)
                {
                    DevicePerformanceMeasurementValue entry = this.m_values[i];
                    encoder.WriteBoolean(entry != null);
                    entry?.Encode(encoder);
                }
            }
        }

        public int GetValue36() => this.m_value36;
        public void SetValue36(int value) => this.m_value36 = value;
        public long GetValue40() => this.m_value40;
        public void SetValue40(long value) => this.m_value40 = value;
        public int GetValue32() => this.m_value32;
        public void SetValue32(int value) => this.m_value32 = value;
        public string GetValue0() => this.m_value0;
        public void SetValue0(string value) => this.m_value0 = value;
        public LogicArrayList<DevicePerformanceMeasurementBucketContainer> GetBucketContainers() => this.m_bucketContainers;
        public void SetBucketContainers(LogicArrayList<DevicePerformanceMeasurementBucketContainer> value) => this.m_bucketContainers = value;
        public LogicArrayList<DevicePerformanceMeasurementValue> GetValues() => this.m_values;
        public void SetValues(LogicArrayList<DevicePerformanceMeasurementValue> value) => this.m_values = value;
    }
}
