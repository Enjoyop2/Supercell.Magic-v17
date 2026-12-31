namespace Supercell.Magic.Logic.Message.Avatar
{
    using Supercell.Magic.Titan.DataStream;

    public sealed class DevicePerformanceMeasurementBucket
    {
        private int m_value8;
        private int m_value0;
        private int m_value4;

        public void Decode(ByteStream stream)
        {
            this.m_value8 = stream.ReadVInt();
            this.m_value0 = stream.ReadVInt();
            this.m_value4 = stream.ReadVInt();
        }

        public void Encode(ChecksumEncoder encoder)
        {
            encoder.WriteVInt(this.m_value8);
            encoder.WriteVInt(this.m_value0);
            encoder.WriteVInt(this.m_value4);
        }

        public int GetValue8() => this.m_value8;
        public void SetValue8(int value) => this.m_value8 = value;
        public int GetValue0() => this.m_value0;
        public void SetValue0(int value) => this.m_value0 = value;
        public int GetValue4() => this.m_value4;
        public void SetValue4(int value) => this.m_value4 = value;
    }
}
