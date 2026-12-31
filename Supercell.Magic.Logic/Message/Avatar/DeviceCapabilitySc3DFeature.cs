namespace Supercell.Magic.Logic.Message.Avatar
{
    using Supercell.Magic.Titan.DataStream;

    public sealed class DeviceCapabilitySc3DFeature
    {
        private int m_value16;
        private string m_name = string.Empty;

        public void Decode(ByteStream stream)
        {
            this.m_value16 = stream.ReadVInt();
            this.m_name = stream.ReadStringReference(256);
        }

        public void Encode(ChecksumEncoder encoder)
        {
            encoder.WriteVInt(this.m_value16);
            encoder.WriteStringReference(this.m_name);
        }

        public int GetValue16() => this.m_value16;
        public void SetValue16(int value) => this.m_value16 = value;
        public string GetName() => this.m_name;
        public void SetName(string value) => this.m_name = value;
    }
}
