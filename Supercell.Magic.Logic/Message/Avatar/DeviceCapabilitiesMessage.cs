namespace Supercell.Magic.Logic.Message.Avatar
{
    using Supercell.Magic.Titan.Util;
    using Supercell.Magic.Titan.Math;
    using Supercell.Magic.Titan.Message;

    public sealed class DeviceCapabilitiesMessage : PiranhaMessage
    {
        public const int MESSAGE_TYPE = 15057;

        private string m_value168 = string.Empty;
        private LogicArrayList<DeviceCapabilitySc3DCapability> m_capabilities;
        private string m_value152 = string.Empty;
        private LogicLong m_memoryTotal;
        private string m_value216 = string.Empty;
        private int m_value248;
        private LogicArrayList<DeviceCapabilitySc3DFeature> m_features;
        private int m_value144;
        private string m_value200 = string.Empty;
        private string m_value232 = string.Empty;
        private string m_value184 = string.Empty;
        private int m_value252;

        public DeviceCapabilitiesMessage() : base(0) { }

        public override int GetMessageType() => MESSAGE_TYPE;

        public override int GetServiceNodeType() => 9;

        public override void Decode()
        {
            base.Decode();
            this.m_value168 = this.m_stream.ReadStringReference(256);
            this.m_capabilities = null;
            if (this.m_stream.ReadBoolean())
            {
                this.m_capabilities = new LogicArrayList<DeviceCapabilitySc3DCapability>();
                for (int count = this.m_stream.ReadVInt(); count > 0; count--)
                {
                    DeviceCapabilitySc3DCapability entry = null;
                    if (this.m_stream.ReadBoolean())
                    {
                        entry = new DeviceCapabilitySc3DCapability();
                        entry.Decode(this.m_stream);
                    }
                    this.m_capabilities.Add(entry);
                }
            }
            this.m_value152 = this.m_stream.ReadStringReference(256);
            this.m_memoryTotal = this.m_stream.ReadBoolean() ? this.m_stream.ReadLong() : null;
            this.m_value216 = this.m_stream.ReadStringReference(256);
            this.m_value248 = this.m_stream.ReadVInt();
            this.m_features = null;
            if (this.m_stream.ReadBoolean())
            {
                this.m_features = new LogicArrayList<DeviceCapabilitySc3DFeature>();
                for (int count = this.m_stream.ReadVInt(); count > 0; count--)
                {
                    DeviceCapabilitySc3DFeature entry = null;
                    if (this.m_stream.ReadBoolean())
                    {
                        entry = new DeviceCapabilitySc3DFeature();
                        entry.Decode(this.m_stream);
                    }
                    this.m_features.Add(entry);
                }
            }
            this.m_value144 = this.m_stream.ReadVInt();
            this.m_value200 = this.m_stream.ReadStringReference(256);
            this.m_value232 = this.m_stream.ReadStringReference(256);
            this.m_value184 = this.m_stream.ReadStringReference(256);
            this.m_value252 = this.m_stream.ReadVInt();
        }

        public override void Encode()
        {
            base.Encode();
            this.m_stream.WriteStringReference(this.m_value168);
            this.m_stream.WriteBoolean(this.m_capabilities != null);
            if (this.m_capabilities != null)
            {
                this.m_stream.WriteVInt(this.m_capabilities.Size());
                for (int i = 0; i < this.m_capabilities.Size(); i++)
                {
                    DeviceCapabilitySc3DCapability entry = this.m_capabilities[i];
                    this.m_stream.WriteBoolean(entry != null);
                    entry?.Encode(this.m_stream);
                }
            }
            this.m_stream.WriteStringReference(this.m_value152);
            this.m_stream.WriteBoolean(this.m_memoryTotal != null);
            if (this.m_memoryTotal != null)
                this.m_stream.WriteLong(this.m_memoryTotal);
            this.m_stream.WriteStringReference(this.m_value216);
            this.m_stream.WriteVInt(this.m_value248);
            this.m_stream.WriteBoolean(this.m_features != null);
            if (this.m_features != null)
            {
                this.m_stream.WriteVInt(this.m_features.Size());
                for (int i = 0; i < this.m_features.Size(); i++)
                {
                    DeviceCapabilitySc3DFeature entry = this.m_features[i];
                    this.m_stream.WriteBoolean(entry != null);
                    entry?.Encode(this.m_stream);
                }
            }
            this.m_stream.WriteVInt(this.m_value144);
            this.m_stream.WriteStringReference(this.m_value200);
            this.m_stream.WriteStringReference(this.m_value232);
            this.m_stream.WriteStringReference(this.m_value184);
            this.m_stream.WriteVInt(this.m_value252);
        }

        public string GetValue168() => this.m_value168;
        public void SetValue168(string value) => this.m_value168 = value;
        public LogicArrayList<DeviceCapabilitySc3DCapability> GetCapabilities() => this.m_capabilities;
        public void SetCapabilities(LogicArrayList<DeviceCapabilitySc3DCapability> value) => this.m_capabilities = value;
        public string GetValue152() => this.m_value152;
        public void SetValue152(string value) => this.m_value152 = value;
        public LogicLong GetMemoryTotal() => this.m_memoryTotal;
        public void SetMemoryTotal(LogicLong value) => this.m_memoryTotal = value;
        public string GetValue216() => this.m_value216;
        public void SetValue216(string value) => this.m_value216 = value;
        public int GetValue248() => this.m_value248;
        public void SetValue248(int value) => this.m_value248 = value;
        public LogicArrayList<DeviceCapabilitySc3DFeature> GetFeatures() => this.m_features;
        public void SetFeatures(LogicArrayList<DeviceCapabilitySc3DFeature> value) => this.m_features = value;
        public int GetValue144() => this.m_value144;
        public void SetValue144(int value) => this.m_value144 = value;
        public string GetValue200() => this.m_value200;
        public void SetValue200(string value) => this.m_value200 = value;
        public string GetValue232() => this.m_value232;
        public void SetValue232(string value) => this.m_value232 = value;
        public string GetValue184() => this.m_value184;
        public void SetValue184(string value) => this.m_value184 = value;
        public int GetValue252() => this.m_value252;
        public void SetValue252(int value) => this.m_value252 = value;
    }
}
