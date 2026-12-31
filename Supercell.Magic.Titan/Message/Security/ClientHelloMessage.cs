namespace Supercell.Magic.Titan.Message.Security
{
    public class ClientHelloMessage : PiranhaMessage
    {
        public const int MESSAGE_TYPE = 10100;

        private int m_protocol;
        private int m_keyVersion;
        private int m_majorVersion;
        private int m_minorVersion;
        private int m_buildVersion;
        private int m_deviceType;
        private int m_appStore;

        private string m_contentHash;
        private byte[] m_value208;
        private string m_bundleHash = string.Empty;

        public ClientHelloMessage() : this(0)
        {
            // ClientHelloMessage.
        }

        public ClientHelloMessage(short messageVersion) : base(messageVersion)
        {
            this.m_contentHash = string.Empty;
        }

        public override void Encode()
        {
            base.Encode();

            this.m_stream.WriteInt(this.m_protocol);
            this.m_stream.WriteInt(this.m_keyVersion);
            this.m_stream.WriteInt(this.m_majorVersion);
            this.m_stream.WriteInt(this.m_minorVersion);
            this.m_stream.WriteInt(this.m_buildVersion);
            this.m_stream.WriteStringReference(this.m_contentHash);
            this.m_stream.WriteInt(this.m_deviceType);
            this.m_stream.WriteInt(this.m_appStore);
            this.m_stream.WriteBytes(this.m_value208, this.m_value208?.Length ?? -1);
            this.m_stream.WriteStringReference(this.m_bundleHash);
        }

        public override void Decode()
        {
            base.Decode();

            this.m_protocol = this.m_stream.ReadInt();
            this.m_keyVersion = this.m_stream.ReadInt();
            this.m_majorVersion = this.m_stream.ReadInt();
            this.m_minorVersion = this.m_stream.ReadInt();
            this.m_buildVersion = this.m_stream.ReadInt();
            this.m_contentHash = this.m_stream.ReadStringReference(900000);
            this.m_deviceType = this.m_stream.ReadInt();
            this.m_appStore = this.m_stream.ReadInt();

            // The payload can end after the app store or byte array.
            this.m_value208 = this.m_stream.IsAtEnd() ? null : this.m_stream.ReadBytes(this.m_stream.ReadBytesLength(), 900000);
            this.m_bundleHash = this.m_stream.IsAtEnd() ? string.Empty : this.m_stream.ReadStringReference(900000);
        }

        public override int GetMessageType()
        {
            return ClientHelloMessage.MESSAGE_TYPE;
        }

        public override int GetServiceNodeType()
        {
            return 1;
        }

        public override void Destruct()
        {
            base.Destruct();

            this.m_protocol = 0;
            this.m_keyVersion = 0;
            this.m_majorVersion = 0;
            this.m_minorVersion = 0;
            this.m_buildVersion = 0;
            this.m_contentHash = string.Empty;
            this.m_deviceType = 0;
            this.m_appStore = 0;
            this.m_value208 = null;
            this.m_bundleHash = string.Empty;
        }

        public int GetProtocol()
        {
            return this.m_protocol;
        }

        public void SetProtocol(int value)
        {
            this.m_protocol = value;
        }

        public int GetKeyVersion()
        {
            return this.m_keyVersion;
        }

        public void SetKeyVersion(int value)
        {
            this.m_keyVersion = value;
        }

        public int GetMajorVersion()
        {
            return this.m_majorVersion;
        }

        public void SetMajorVersion(int value)
        {
            this.m_majorVersion = value;
        }

        public int GetMinorVersion()
        {
            return this.m_minorVersion;
        }

        public void SetMinorVersion(int value)
        {
            this.m_minorVersion = value;
        }

        public int GetBuildVersion()
        {
            return this.m_buildVersion;
        }

        public void SetBuildVersion(int value)
        {
            this.m_buildVersion = value;
        }

        public string GetContentHash()
        {
            return this.m_contentHash;
        }

        public void SetContentHash(string value)
        {
            this.m_contentHash = value;
        }

        public byte[] GetValue208()
        {
            return this.m_value208;
        }

        public void SetValue208(byte[] value)
        {
            this.m_value208 = value;
        }

        public string GetBundleHash()
        {
            return this.m_bundleHash;
        }

        public void SetBundleHash(string value)
        {
            this.m_bundleHash = value;
        }

        public int GetDeviceType()
        {
            return this.m_deviceType;
        }

        public void SetDeviceType(int value)
        {
            this.m_deviceType = value;
        }

        public int GetAppStore()
        {
            return this.m_appStore;
        }

        public void SetAppStore(int value)
        {
            this.m_appStore = value;
        }
    }
}