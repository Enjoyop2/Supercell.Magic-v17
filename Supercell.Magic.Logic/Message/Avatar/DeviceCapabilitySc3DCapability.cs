namespace Supercell.Magic.Logic.Message.Avatar
{
    using Supercell.Magic.Titan.DataStream;

    public sealed class DeviceCapabilitySc3DCapability
    {
        private bool m_enabled;
        private string m_name = string.Empty;

        public void Decode(ByteStream stream)
        {
            this.m_enabled = stream.ReadBoolean();
            this.m_name = stream.ReadStringReference(256);
        }

        public void Encode(ChecksumEncoder encoder)
        {
            encoder.WriteBoolean(this.m_enabled);
            encoder.WriteStringReference(this.m_name);
        }

        public bool IsEnabled() => this.m_enabled;
        public void SetEnabled(bool value) => this.m_enabled = value;
        public string GetName() => this.m_name;
        public void SetName(string value) => this.m_name = value;
    }
}
