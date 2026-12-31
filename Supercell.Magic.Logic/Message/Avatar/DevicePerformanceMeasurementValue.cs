namespace Supercell.Magic.Logic.Message.Avatar
{
    using Supercell.Magic.Titan.DataStream;

    public sealed class DevicePerformanceMeasurementValue
    {
        private long m_value8;
        private int m_value0;

        public void Decode(ByteStream stream)
        {
            this.m_value8 = stream.ReadVLong();
            this.m_value0 = stream.ReadVInt();
        }

        public void Encode(ChecksumEncoder encoder)
        {
            encoder.WriteVLong(this.m_value8);
            encoder.WriteVInt(this.m_value0);
        }

        public long GetValue8() => this.m_value8;
        public void SetValue8(long value) => this.m_value8 = value;
        public int GetValue0() => this.m_value0;
        public void SetValue0(int value) => this.m_value0 = value;
    }
}
