namespace Supercell.Magic.Logic.Message.Account
{
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.Helper;
    using Supercell.Magic.Titan.Math;
    using Supercell.Magic.Titan.Message;

    public class LoginMessage : PiranhaMessage
    {
        public const int MESSAGE_TYPE = 10101;

        private bool m_value464;
        private string m_value232;
        private bool m_value608;
        private LogicLong m_accountId;
        private LogicData m_preferredLanguage;

        private bool m_androidClient;
        private bool m_advertisingEnabled;

        private int m_featureFlags;
        private int m_clientMajorVersion;
        private int m_clientMinorVersion;
        private int m_clientFlags;
        private int m_clientBuildVersion;
        private int m_appStore;

        private byte[] m_supercellIdToken;

        private string m_androidId;
        private string m_adid;
        private string m_device;
        private string m_imei;
        private string m_macAddress;
        private string m_openUDID;
        private string m_osVersion;
        private string m_advertisingId;
        private string m_appVersion;
        private string m_passToken;
        private string m_preferredDeviceLanguage;
        private string m_resourceSha;
        private string m_udid;
        private string m_kunlunSSO;
        private string m_kunlunUserId;
        private string m_appStoreCountry;

        private string m_clientMetadata336 = string.Empty;
        private string m_clientMetadata384 = string.Empty;
        private string m_clientMetadata400 = string.Empty;
        private int m_clientMetadata496;
        private string m_clientMetadata520 = string.Empty;
        private string m_clientMetadata416 = string.Empty;
        private string m_clientMetadata432 = string.Empty;
        private int m_clientMetadata448;
        private string m_clientMetadata536 = string.Empty;
        private string m_clientMetadata552 = string.Empty;
        private string m_clientMetadata568 = string.Empty;
        private string m_clientMetadata584 = string.Empty;

        public LoginMessage() : this(12)
        {
            // LoginMessage.
        }

        public LoginMessage(short messageVersion) : base(messageVersion)
        {
            this.m_clientMajorVersion = -1;
            this.m_clientBuildVersion = -1;
            this.m_advertisingEnabled = true;
            this.m_clientMetadata448 = -1;
            this.m_imei = string.Empty;
            this.m_androidId = string.Empty;
            this.m_kunlunSSO = string.Empty;
            this.m_kunlunUserId = string.Empty;
            this.m_appVersion = string.Empty;
            this.m_preferredDeviceLanguage = string.Empty;
            this.m_appStoreCountry = string.Empty;
        }

        public override void Encode()
        {
            base.Encode();

            this.m_stream.WriteLong(this.m_accountId);
            this.m_stream.WriteString(this.m_passToken);
            this.m_stream.WriteVInt(this.m_clientMajorVersion);
            this.m_stream.WriteVInt(this.m_clientMinorVersion);
            this.m_stream.WriteInt(this.m_clientFlags);
            this.m_stream.WriteVInt(this.m_clientBuildVersion);
            this.m_stream.WriteString(this.m_resourceSha);
            this.m_stream.WriteString(this.m_udid);
            this.m_stream.WriteString(this.m_openUDID);
            this.m_stream.WriteString(this.m_macAddress);
            this.m_stream.WriteString(this.m_device);
            ByteStreamHelper.WriteDataReference(this.m_stream, this.m_preferredLanguage);
            this.m_stream.WriteString(this.m_preferredDeviceLanguage);
            this.m_stream.WriteString(this.m_adid);
            this.m_stream.WriteString(this.m_osVersion);
            this.m_stream.WriteBoolean(this.m_androidClient);
            this.m_stream.WriteStringReference(this.m_imei ?? string.Empty);
            this.m_stream.WriteStringReference(this.m_androidId ?? string.Empty);
            this.m_stream.WriteStringReference(this.m_clientMetadata336 ?? string.Empty);
            this.m_stream.WriteBoolean(this.m_advertisingEnabled);
            this.m_stream.WriteString(this.m_advertisingId);
            this.m_stream.WriteInt(this.m_featureFlags);
            this.m_stream.WriteVInt(this.m_appStore);
            this.m_stream.WriteStringReference(this.m_clientMetadata384 ?? string.Empty);
            this.m_stream.WriteStringReference(this.m_clientMetadata400 ?? string.Empty);
            this.m_stream.WriteStringReference(this.m_appVersion ?? string.Empty);
            this.m_stream.WriteStringReference(this.m_kunlunSSO ?? string.Empty);
            this.m_stream.WriteStringReference(this.m_kunlunUserId ?? string.Empty);
            this.m_stream.WriteVInt(this.m_clientMetadata496);
            this.m_stream.WriteBytes(this.m_supercellIdToken, this.m_supercellIdToken != null ? this.m_supercellIdToken.Length : -1);
            this.m_stream.WriteStringReference(this.m_clientMetadata520 ?? string.Empty);
            this.m_stream.WriteStringReference(this.m_clientMetadata416 ?? string.Empty);
            this.m_stream.WriteStringReference(this.m_clientMetadata432 ?? string.Empty);
            this.m_stream.WriteInt(this.m_clientMetadata448);
            this.m_stream.WriteStringReference(this.m_clientMetadata536 ?? string.Empty);
            this.m_stream.WriteStringReference(this.m_clientMetadata552 ?? string.Empty);
            this.m_stream.WriteStringReference(this.m_clientMetadata568 ?? string.Empty);
            this.m_stream.WriteStringReference(this.m_clientMetadata584 ?? string.Empty);
            this.m_stream.WriteStringReference(this.m_appStoreCountry ?? string.Empty);
            this.m_stream.WriteBoolean(this.m_value464);
            this.m_stream.WriteString(this.m_value232);
            this.m_stream.WriteBoolean(this.m_value608);
        }

        public override void Decode()
        {
            base.Decode();

            this.m_accountId = this.m_stream.ReadLong();
            this.m_passToken = this.m_stream.ReadString(900000);
            this.m_clientMajorVersion = this.m_stream.ReadVInt();
            this.m_clientMinorVersion = this.m_stream.ReadVInt();
            this.m_clientFlags = this.m_stream.ReadInt();
            this.m_clientBuildVersion = this.m_stream.ReadVInt();
            this.m_resourceSha = this.m_stream.ReadString(900000);
            this.m_udid = this.m_stream.ReadString(900000);
            this.m_openUDID = this.m_stream.ReadString(900000);
            this.m_macAddress = this.m_stream.ReadString(900000);
            this.m_device = this.m_stream.ReadString(900000);

            if (this.m_stream.IsAtEnd()) return;
            this.m_preferredLanguage = ByteStreamHelper.ReadDataReference(this.m_stream, LogicDataType.LOCALE);
            this.m_preferredDeviceLanguage = this.m_stream.ReadString(900000) ?? string.Empty;
            if (this.m_stream.IsAtEnd()) return;
            this.m_adid = this.m_stream.ReadString(900000);
            if (this.m_stream.IsAtEnd()) return;
            this.m_osVersion = this.m_stream.ReadString(900000);
            if (this.m_stream.IsAtEnd()) return;
            this.m_androidClient = this.m_stream.ReadBoolean();
            if (this.m_stream.IsAtEnd()) return;
            this.m_imei = this.m_stream.ReadStringReference(900000);
            this.m_androidId = this.m_stream.ReadStringReference(900000);
            if (this.m_stream.IsAtEnd()) return;
            this.m_clientMetadata336 = this.m_stream.ReadStringReference(900000);
            if (this.m_stream.IsAtEnd()) return;
            this.m_advertisingEnabled = this.m_stream.ReadBoolean();
            this.m_advertisingId = this.m_stream.ReadString(900000);
            if (this.m_stream.IsAtEnd()) return;
            this.m_featureFlags = this.m_stream.ReadInt();
            if (this.m_stream.IsAtEnd()) return;
            this.m_appStore = this.m_stream.ReadVInt();
            this.m_clientMetadata384 = this.m_stream.ReadStringReference(900000);
            this.m_clientMetadata400 = this.m_stream.ReadStringReference(900000);
            if (this.m_stream.IsAtEnd()) return;
            this.m_appVersion = this.m_stream.ReadStringReference(900000);
            if (this.m_stream.IsAtEnd()) return;
            this.m_kunlunSSO = this.m_stream.ReadStringReference(900000);
            this.m_kunlunUserId = this.m_stream.ReadStringReference(900000);
            this.m_clientMetadata496 = this.m_stream.ReadVInt();
            if (this.m_stream.IsAtEnd()) return;
            this.m_supercellIdToken = this.m_stream.ReadBytes(this.m_stream.ReadBytesLength(), 900000);
            if (this.m_stream.IsAtEnd()) return;
            this.m_clientMetadata520 = this.m_stream.ReadStringReference(900000);
            if (this.m_stream.IsAtEnd()) return;
            this.m_clientMetadata416 = this.m_stream.ReadStringReference(900000);
            this.m_clientMetadata432 = this.m_stream.ReadStringReference(900000);
            if (this.m_stream.IsAtEnd()) return;
            this.m_clientMetadata448 = this.m_stream.ReadInt();
            if (this.m_stream.IsAtEnd()) return;
            this.m_clientMetadata536 = this.m_stream.ReadStringReference(900000);
            this.m_clientMetadata552 = this.m_stream.ReadStringReference(900000);
            this.m_clientMetadata568 = this.m_stream.ReadStringReference(900000);
            this.m_clientMetadata584 = this.m_stream.ReadStringReference(900000);
            if (this.m_stream.IsAtEnd()) return;
            this.m_appStoreCountry = this.m_stream.ReadStringReference(900000);
            if (this.m_stream.IsAtEnd()) return;
            this.m_value464 = this.m_stream.ReadBoolean();
            if (this.m_stream.IsAtEnd()) return;
            this.m_value232 = this.m_stream.ReadString(900000);
            if (this.m_stream.IsAtEnd()) return;
            this.m_value608 = this.m_stream.ReadBoolean();
        }

        public override int GetMessageType()
        {
            return LoginMessage.MESSAGE_TYPE;
        }

        public override int GetServiceNodeType()
        {
            return 1;
        }

        public override void Destruct()
        {
            base.Destruct();

            this.m_adid = null;
            this.m_passToken = null;
            this.m_device = null;
            this.m_imei = null;
            this.m_macAddress = null;
            this.m_osVersion = null;
            this.m_androidId = null;
            this.m_openUDID = null;
            this.m_preferredDeviceLanguage = null;
            this.m_resourceSha = null;
            this.m_kunlunSSO = null;
            this.m_kunlunUserId = null;
            this.m_udid = null;
            this.m_supercellIdToken = null;
            this.m_appStoreCountry = null;
        }

        public LogicLong GetAccountId() => this.m_accountId;
        public void SetAccountId(LogicLong value) => this.m_accountId = value;

        public LogicData GetPreferredLanguage() => this.m_preferredLanguage;
        public void SetPreferredLanguage(LogicData value) => this.m_preferredLanguage = value;

        public bool IsAndroidClient() => this.m_androidClient;
        public void SetAndroidClient(bool value) => this.m_androidClient = value;

        public bool IsAdvertisingEnabled() => this.m_advertisingEnabled;
        public void SetAdvertisingEnabled(bool value) => this.m_advertisingEnabled = value;

        public int GetFeatureFlags() => this.m_featureFlags;
        public void SetFeatureFlags(int value) => this.m_featureFlags = value;

        public int GetScramblerSeed() => this.m_featureFlags;
        public void SetScramblerSeed(int value) => this.m_featureFlags = value;

        public int GetClientMajorVersion() => this.m_clientMajorVersion;
        public void SetClientMajorVersion(int value) => this.m_clientMajorVersion = value;

        public int GetClientMinorVersion() => this.m_clientMinorVersion;
        public void SetClientMinorVersion(int value) => this.m_clientMinorVersion = value;

        public int GetClientFlags() => this.m_clientFlags;
        public void SetClientFlags(int value) => this.m_clientFlags = value;

        public int GetClientBuildVersion() => this.m_clientBuildVersion;
        public void SetClientBuildVersion(int value) => this.m_clientBuildVersion = value;

        public int GetAppStore() => this.m_appStore;
        public void SetAppStore(int value) => this.m_appStore = value;

        public byte[] GetSupercellIdToken() => this.m_supercellIdToken;
        public void SetSupercellIdToken(byte[] value) => this.m_supercellIdToken = value;

        public string GetAppStoreCountry() => this.m_appStoreCountry;
        public void SetAppStoreCountry(string value) => this.m_appStoreCountry = value;

        public string GetAndroidID() => this.m_androidId;
        public void SetAndroidID(string value) => this.m_androidId = value;

        public string GetADID() => this.m_adid;
        public void SetADID(string value) => this.m_adid = value;

        public string GetDevice() => this.m_device;
        public void SetDevice(string value) => this.m_device = value;

        public string GetIMEI() => this.m_imei;
        public void SetIMEI(string value) => this.m_imei = value;

        public string GetMacAddress() => this.m_macAddress;
        public void SetMacAddress(string value) => this.m_macAddress = value;

        public string GetOpenUDID() => this.m_openUDID;
        public void SetOpenUDID(string value) => this.m_openUDID = value;

        public string GetOSVersion() => this.m_osVersion;
        public void SetOSVersion(string value) => this.m_osVersion = value;

        public string GetAdvertisingId() => this.m_advertisingId;
        public void SetAdvertisingId(string value) => this.m_advertisingId = value;

        public string GetAppVersion() => this.m_appVersion;
        public void SetAppVersion(string value) => this.m_appVersion = value;

        public string GetPassToken() => this.m_passToken;
        public void SetPassToken(string value) => this.m_passToken = value;

        public string GetPreferredDeviceLanguage() => this.m_preferredDeviceLanguage;
        public void SetPreferredDeviceLanguage(string value) => this.m_preferredDeviceLanguage = value;

        public string GetResourceSha() => this.m_resourceSha;
        public void SetResourceSha(string value) => this.m_resourceSha = value;

        public string GetUDID() => this.m_udid;
        public void SetUDID(string value) => this.m_udid = value;

        public string GetKunlunSSO() => this.m_kunlunSSO;
        public void SetKunlunSSO(string value) => this.m_kunlunSSO = value;

        public string GetKunlunUID() => this.m_kunlunUserId;
        public void SetKunlunUID(string value) => this.m_kunlunUserId = value;

        public bool GetValue464() => this.m_value464;
        public void SetValue464(bool value) => this.m_value464 = value;

        public string GetValue232() => this.m_value232;
        public void SetValue232(string value) => this.m_value232 = value;

        public bool GetValue608() => this.m_value608;
        public void SetValue608(bool value) => this.m_value608 = value;

        public string GetClientMetadata336() => this.m_clientMetadata336;
        public void SetClientMetadata336(string value) => this.m_clientMetadata336 = value;
        public string GetClientMetadata384() => this.m_clientMetadata384;
        public void SetClientMetadata384(string value) => this.m_clientMetadata384 = value;
        public string GetClientMetadata400() => this.m_clientMetadata400;
        public void SetClientMetadata400(string value) => this.m_clientMetadata400 = value;
        public int GetClientMetadata496() => this.m_clientMetadata496;
        public void SetClientMetadata496(int value) => this.m_clientMetadata496 = value;
        public string GetClientMetadata520() => this.m_clientMetadata520;
        public void SetClientMetadata520(string value) => this.m_clientMetadata520 = value;
        public string GetClientMetadata416() => this.m_clientMetadata416;
        public void SetClientMetadata416(string value) => this.m_clientMetadata416 = value;
        public string GetClientMetadata432() => this.m_clientMetadata432;
        public void SetClientMetadata432(string value) => this.m_clientMetadata432 = value;
        public int GetClientMetadata448() => this.m_clientMetadata448;
        public void SetClientMetadata448(int value) => this.m_clientMetadata448 = value;
        public string GetClientMetadata536() => this.m_clientMetadata536;
        public void SetClientMetadata536(string value) => this.m_clientMetadata536 = value;
        public string GetClientMetadata552() => this.m_clientMetadata552;
        public void SetClientMetadata552(string value) => this.m_clientMetadata552 = value;
        public string GetClientMetadata568() => this.m_clientMetadata568;
        public void SetClientMetadata568(string value) => this.m_clientMetadata568 = value;
        public string GetClientMetadata584() => this.m_clientMetadata584;
        public void SetClientMetadata584(string value) => this.m_clientMetadata584 = value;
    }
}
