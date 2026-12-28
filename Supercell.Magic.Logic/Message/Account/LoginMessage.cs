namespace Supercell.Magic.Logic.Message.Account
{
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.Helper;
    using Supercell.Magic.Titan.Math;
    using Supercell.Magic.Titan.Message;

    public class LoginMessage : PiranhaMessage
    {
        public const int MESSAGE_TYPE = 10101;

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

        public string ClientMetadata336 { get; set; } = string.Empty;
        public string ClientMetadata384 { get; set; } = string.Empty;
        public string ClientMetadata400 { get; set; } = string.Empty;
        public int ClientMetadata496 { get; set; }
        public string ClientMetadata520 { get; set; } = string.Empty;
        public string ClientMetadata416 { get; set; } = string.Empty;
        public string ClientMetadata432 { get; set; } = string.Empty;
        public int ClientMetadata448 { get; set; }
        public string ClientMetadata536 { get; set; } = string.Empty;
        public string ClientMetadata552 { get; set; } = string.Empty;
        public string ClientMetadata568 { get; set; } = string.Empty;
        public string ClientMetadata584 { get; set; } = string.Empty;

        public LoginMessage() : this(9)
        {
            // LoginMessage.
        }

        public LoginMessage(short messageVersion) : base(messageVersion)
        {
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

            // Matches v17.360.13 LoginMessage::encode (0x100bf99b0)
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
            this.m_stream.WriteStringReference(this.ClientMetadata336 ?? string.Empty);
            this.m_stream.WriteBoolean(this.m_advertisingEnabled);
            this.m_stream.WriteString(this.m_advertisingId);
            this.m_stream.WriteInt(this.m_featureFlags);
            this.m_stream.WriteVInt(this.m_appStore);
            this.m_stream.WriteStringReference(this.ClientMetadata384 ?? string.Empty);
            this.m_stream.WriteStringReference(this.ClientMetadata400 ?? string.Empty);
            this.m_stream.WriteStringReference(this.m_appVersion ?? string.Empty);
            this.m_stream.WriteStringReference(this.m_kunlunSSO ?? string.Empty);
            this.m_stream.WriteStringReference(this.m_kunlunUserId ?? string.Empty);
            this.m_stream.WriteVInt(this.ClientMetadata496);
            this.m_stream.WriteBytes(this.m_supercellIdToken, this.m_supercellIdToken != null ? this.m_supercellIdToken.Length : -1);
            this.m_stream.WriteStringReference(this.ClientMetadata520 ?? string.Empty);
            this.m_stream.WriteStringReference(this.ClientMetadata416 ?? string.Empty);
            this.m_stream.WriteStringReference(this.ClientMetadata432 ?? string.Empty);
            this.m_stream.WriteInt(this.ClientMetadata448);
            this.m_stream.WriteStringReference(this.ClientMetadata536 ?? string.Empty);
            this.m_stream.WriteStringReference(this.ClientMetadata552 ?? string.Empty);
            this.m_stream.WriteStringReference(this.ClientMetadata568 ?? string.Empty);
            this.m_stream.WriteStringReference(this.ClientMetadata584 ?? string.Empty);
            this.m_stream.WriteStringReference(this.m_appStoreCountry ?? string.Empty);
        }

        public override void Decode()
        {
            base.Decode();

            // Matches v17.360.13 LoginMessage::decode (0x100bf9ba4)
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

            if (!this.m_stream.IsAtEnd())
            {
                this.m_preferredLanguage = ByteStreamHelper.ReadDataReference(this.m_stream, LogicDataType.LOCALE);
                this.m_preferredDeviceLanguage = this.m_stream.ReadString(900000) ?? string.Empty;

                if (!this.m_stream.IsAtEnd())
                {
                    this.m_adid = this.m_stream.ReadString(900000);

                    if (!this.m_stream.IsAtEnd())
                    {
                        this.m_osVersion = this.m_stream.ReadString(900000);

                        if (!this.m_stream.IsAtEnd())
                        {
                            this.m_androidClient = this.m_stream.ReadBoolean();

                            if (!this.m_stream.IsAtEnd())
                            {
                                this.m_imei = this.m_stream.ReadStringReference(900000);
                                this.m_androidId = this.m_stream.ReadStringReference(900000);

                                if (!this.m_stream.IsAtEnd())
                                {
                                    this.ClientMetadata336 = this.m_stream.ReadStringReference(900000);

                                    if (!this.m_stream.IsAtEnd())
                                    {
                                        this.m_advertisingEnabled = this.m_stream.ReadBoolean();
                                        this.m_advertisingId = this.m_stream.ReadString(900000);

                                        if (!this.m_stream.IsAtEnd())
                                        {
                                            this.m_featureFlags = this.m_stream.ReadInt();

                                            if (!this.m_stream.IsAtEnd())
                                            {
                                                this.m_appStore = this.m_stream.ReadVInt();
                                                this.ClientMetadata384 = this.m_stream.ReadStringReference(900000);
                                                this.ClientMetadata400 = this.m_stream.ReadStringReference(900000);

                                                if (!this.m_stream.IsAtEnd())
                                                {
                                                    this.m_appVersion = this.m_stream.ReadStringReference(900000);

                                                    if (!this.m_stream.IsAtEnd())
                                                    {
                                                        this.m_kunlunSSO = this.m_stream.ReadStringReference(900000);
                                                        this.m_kunlunUserId = this.m_stream.ReadStringReference(900000);

                                                        if (!this.m_stream.IsAtEnd())
                                                        {
                                                            this.ClientMetadata496 = this.m_stream.ReadVInt();

                                                            if (!this.m_stream.IsAtEnd())
                                                            {
                                                                int tokenLen = this.m_stream.ReadBytesLength();
                                                                if (tokenLen >= 0)
                                                                    this.m_supercellIdToken = this.m_stream.ReadBytes(tokenLen, 900000);

                                                                if (!this.m_stream.IsAtEnd())
                                                                {
                                                                    this.ClientMetadata520 = this.m_stream.ReadStringReference(900000);
                                                                    if (!this.m_stream.IsAtEnd())
                                                                    {
                                                                        this.ClientMetadata416 = this.m_stream.ReadStringReference(900000);
                                                                        this.ClientMetadata432 = this.m_stream.ReadStringReference(900000);
                                                                    }
                                                                    if (!this.m_stream.IsAtEnd())
                                                                        this.ClientMetadata448 = this.m_stream.ReadInt();
                                                                    if (!this.m_stream.IsAtEnd())
                                                                        this.ClientMetadata536 = this.m_stream.ReadStringReference(900000);
                                                                    if (!this.m_stream.IsAtEnd())
                                                                        this.ClientMetadata552 = this.m_stream.ReadStringReference(900000);
                                                                    if (!this.m_stream.IsAtEnd())
                                                                        this.ClientMetadata568 = this.m_stream.ReadStringReference(900000);
                                                                    if (!this.m_stream.IsAtEnd())
                                                                        this.ClientMetadata584 = this.m_stream.ReadStringReference(900000);
                                                                    if (!this.m_stream.IsAtEnd())
                                                                        this.m_appStoreCountry = this.m_stream.ReadStringReference(900000);
                                                                }
                                                            }
                                                        }
                                                    }
                                                }
                                            }
                                        }
                                    }
                                }
                            }
                        }
                    }
                }
            }
        }

        public override short GetMessageType()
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

        public int FeatureFlags { get => this.m_featureFlags; set => this.m_featureFlags = value; }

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
    }
}
