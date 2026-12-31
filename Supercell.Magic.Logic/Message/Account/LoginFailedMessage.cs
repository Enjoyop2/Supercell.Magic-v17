namespace Supercell.Magic.Logic.Message.Account
{
    using Supercell.Magic.Titan.Debug;
    using Supercell.Magic.Titan.Math;
    using Supercell.Magic.Titan.Message;
    using Supercell.Magic.Titan.Util;

    public class LoginFailedMessage : PiranhaMessage
    {
        public const int MESSAGE_TYPE = 20103;

        private LogicArrayList<string> m_value232;
        private string m_value280;
        private string m_value288;
        private string m_value296;
        private int m_value252;
        private int m_value256;
        private int m_value260;
        private LogicArrayList<string> m_contentUrlList;

        private bool m_bannedShowHelpshiftContact;

        private ErrorCode m_errorCode;
        private int m_endMaintenanceTime;

        private string m_resourceFingerprintContent;
        private string m_redirectDomain;
        private string m_reason;
        private string m_updateUrl;
        private string m_contentUrl;

        private byte[] m_compressedFingerprintData;

        private int m_failureMetadata156;
        private int m_maintenanceType;
        private string m_failureMetadata208;
        private int m_tier = -1;
        private LogicLong m_optionalTargetedAccountId;
        private string m_optionalHelpshiftAuthToken;

        public LoginFailedMessage() : this(14)
        {
            // LoginFailedMessage.
        }

        public LoginFailedMessage(short messageVersion) : base(messageVersion)
        {
        }

        public override void Decode()
        {
            base.Decode();

            this.m_errorCode = (ErrorCode) this.m_stream.ReadInt();
            this.m_resourceFingerprintContent = this.m_stream.ReadString(900000);
            this.m_redirectDomain = this.m_stream.ReadString(900000);
            this.m_contentUrl = this.m_stream.ReadString(900000);

            if (this.m_version < 1) return;
            this.m_updateUrl = this.m_stream.ReadString(900000);
            if (this.m_version < 2) return;
            this.m_reason = this.m_stream.ReadString(900000);
            if (this.m_version < 3) return;
            this.m_endMaintenanceTime = this.m_stream.ReadInt();
            if (this.m_version < 4) return;
            this.m_bannedShowHelpshiftContact = this.m_stream.ReadBoolean();
            if (this.m_version < 5) return;
            this.m_compressedFingerprintData = this.m_stream.ReadBytes(this.m_stream.ReadBytesLength(), 900000);
            this.m_contentUrlList = null;
            int contentUrlListSize = this.m_stream.ReadInt();
            Debugger.DoAssert(contentUrlListSize < 100, "Content URL list too large");
            if (contentUrlListSize >= 0)
            {
                this.m_contentUrlList = new LogicArrayList<string>();
                for (int i = 0; i < contentUrlListSize; i++)
                    this.m_contentUrlList.Add(this.m_stream.ReadString(900000));
            }

            if (this.m_version < 6) return;
            this.m_failureMetadata156 = this.m_stream.ReadInt();
            if (this.m_version < 7) return;
            this.m_maintenanceType = this.m_stream.ReadInt();
            if (this.m_version < 8) return;
            this.m_failureMetadata208 = this.m_stream.ReadString(900000);
            if (this.m_version < 9) return;
            this.m_tier = this.m_stream.ReadInt();
            if (this.m_version < 10) return;
            if (this.m_stream.ReadBoolean())
                this.m_optionalTargetedAccountId = this.m_stream.ReadLong();
            if (this.m_version < 11) return;
            if (this.m_stream.ReadBoolean())
                this.m_optionalHelpshiftAuthToken = this.m_stream.ReadString(900000);
            if (this.m_version < 12) return;
            int count = this.m_stream.ReadInt();
            this.m_value232 = count < 0 ? null : new LogicArrayList<string>();
            for (int i = 0; i < count; i++)
                this.m_value232.Add(this.m_stream.ReadString(900000));

            if (this.m_version < 13) return;
            if (this.m_stream.ReadBoolean())
                this.m_value280 = this.m_stream.ReadString(900000);
            if (this.m_stream.ReadBoolean())
                this.m_value288 = this.m_stream.ReadString(900000);
            if (this.m_stream.ReadBoolean())
                this.m_value296 = this.m_stream.ReadString(900000);

            if (this.m_version < 14) return;
            this.m_value252 = this.m_stream.ReadInt();
            this.m_value256 = this.m_stream.ReadInt();
            this.m_value260 = this.m_stream.ReadInt();
        }

        public override void Encode()
        {
            base.Encode();

            this.m_stream.WriteInt((int) this.m_errorCode);
            this.m_stream.WriteString(this.m_resourceFingerprintContent);
            this.m_stream.WriteString(this.m_redirectDomain);
            this.m_stream.WriteString(this.m_contentUrl);
            this.m_stream.WriteString(this.m_updateUrl);
            this.m_stream.WriteString(this.m_reason);
            this.m_stream.WriteInt(this.m_endMaintenanceTime);
            this.m_stream.WriteBoolean(this.m_bannedShowHelpshiftContact);
            this.m_stream.WriteBytes(this.m_compressedFingerprintData, this.m_compressedFingerprintData?.Length ?? -1);

            int contentUrlListSize = this.m_contentUrlList?.Size() ?? -1;
            this.m_stream.WriteInt(contentUrlListSize);
            for (int i = 0; i < contentUrlListSize; i++)
                this.m_stream.WriteString(this.m_contentUrlList[i]);

            this.m_stream.WriteInt(this.m_failureMetadata156);
            this.m_stream.WriteInt(this.m_maintenanceType);
            this.m_stream.WriteString(this.m_failureMetadata208);
            this.m_stream.WriteInt(this.m_tier);
            this.m_stream.WriteBoolean(this.m_optionalTargetedAccountId != null);
            if (this.m_optionalTargetedAccountId != null)
                this.m_stream.WriteLong(this.m_optionalTargetedAccountId);
            this.m_stream.WriteBoolean(this.m_optionalHelpshiftAuthToken != null);
            if (this.m_optionalHelpshiftAuthToken != null)
                this.m_stream.WriteString(this.m_optionalHelpshiftAuthToken);
            int count = this.m_value232?.Size() ?? -1;
            this.m_stream.WriteInt(count);
            for (int i = 0; i < count; i++)
                this.m_stream.WriteString(this.m_value232[i]);

            this.m_stream.WriteBoolean(this.m_value280 != null);
            if (this.m_value280 != null)
                this.m_stream.WriteString(this.m_value280);
            this.m_stream.WriteBoolean(this.m_value288 != null);
            if (this.m_value288 != null)
                this.m_stream.WriteString(this.m_value288);
            this.m_stream.WriteBoolean(this.m_value296 != null);
            if (this.m_value296 != null)
                this.m_stream.WriteString(this.m_value296);

            this.m_stream.WriteInt(this.m_value252);
            this.m_stream.WriteInt(this.m_value256);
            this.m_stream.WriteInt(this.m_value260);
        }

        public override int GetMessageType()
        {
            return LoginFailedMessage.MESSAGE_TYPE;
        }

        public override int GetServiceNodeType()
        {
            return 1;
        }

        public override void Destruct()
        {
            base.Destruct();

            this.m_resourceFingerprintContent = null;
            this.m_redirectDomain = null;
            this.m_reason = null;
            this.m_updateUrl = null;
            this.m_contentUrl = null;
            this.m_compressedFingerprintData = null;
            this.m_contentUrlList = null;
        }

        public LogicArrayList<string> GetContentUrlList()
        {
            return this.m_contentUrlList;
        }

        public void SetContentUrlList(LogicArrayList<string> value)
        {
            this.m_contentUrlList = value;
        }

        public bool IsBannedShowHelpshiftContact()
        {
            return this.m_bannedShowHelpshiftContact;
        }

        public void SetBannedShowHelpshiftContact(bool value)
        {
            this.m_bannedShowHelpshiftContact = value;
        }

        public ErrorCode GetErrorCode()
        {
            return this.m_errorCode;
        }

        public void SetErrorCode(ErrorCode value)
        {
            this.m_errorCode = value;
        }

        public int GetEndMaintenanceTime()
        {
            return this.m_endMaintenanceTime;
        }

        public void SetEndMaintenanceTime(int value)
        {
            this.m_endMaintenanceTime = value;
        }

        public string GetResourceFingerprintContent()
        {
            return this.m_resourceFingerprintContent;
        }

        public void SetResourceFingerprintContent(string value)
        {
            this.m_resourceFingerprintContent = value;
        }

        public string GetRedirectDomain()
        {
            return this.m_redirectDomain;
        }

        public void SetRedirectDomain(string value)
        {
            this.m_redirectDomain = value;
        }

        public string GetReason()
        {
            return this.m_reason;
        }

        public void SetReason(string value)
        {
            this.m_reason = value;
        }

        public string GetUpdateUrl()
        {
            return this.m_updateUrl;
        }

        public void SetUpdateUrl(string value)
        {
            this.m_updateUrl = value;
        }

        public string GetContentUrl()
        {
            return this.m_contentUrl;
        }

        public void SetContentUrl(string value)
        {
            this.m_contentUrl = value;
        }

        public byte[] GetCompressedFingerprint()
        {
            return this.m_compressedFingerprintData;
        }

        public void SetCompressedFingerprint(byte[] value)
        {
            this.m_compressedFingerprintData = value;
        }

        public enum ErrorCode
        {
            ACCOUNT_NOT_EXISTS = 1,
            DATA_VERSION = 7,
            CLIENT_VERSION = 8,
            REDIRECTION = 9,
            SERVER_MAINTENANCE = 10,
            BANNED = 11,
            PERSONAL_BREAK = 12,
            ACCOUNT_LOCKED = 13,
            WRONG_STORE = 15,
            VERSION_NOT_UP_TO_DATE_STORE_NOT_READY = 16,
            CHINESE_APP_STORE_CONFLICT_MESSAGE = 18,
            PERSONAL_BREAK_EXTENDED = 19,
            PERSONAL_BREAK_EXTENDED_FINAL = 20,
            PERSONAL_BREAK_FINAL = 21
        }

        public LogicArrayList<string> GetValue232() => this.m_value232;
        public void SetValue232(LogicArrayList<string> value) => this.m_value232 = value;

        public string GetValue280() => this.m_value280;
        public void SetValue280(string value) => this.m_value280 = value;

        public string GetValue288() => this.m_value288;
        public void SetValue288(string value) => this.m_value288 = value;

        public string GetValue296() => this.m_value296;
        public void SetValue296(string value) => this.m_value296 = value;

        public int GetValue252() => this.m_value252;
        public void SetValue252(int value) => this.m_value252 = value;

        public int GetValue256() => this.m_value256;
        public void SetValue256(int value) => this.m_value256 = value;

        public int GetValue260() => this.m_value260;
        public void SetValue260(int value) => this.m_value260 = value;

        public int GetFailureMetadata156() => this.m_failureMetadata156;
        public void SetFailureMetadata156(int value) => this.m_failureMetadata156 = value;
        public int GetMaintenanceType() => this.m_maintenanceType;
        public void SetMaintenanceType(int value) => this.m_maintenanceType = value;
        public string GetFailureMetadata208() => this.m_failureMetadata208;
        public void SetFailureMetadata208(string value) => this.m_failureMetadata208 = value;
        public int GetTier() => this.m_tier;
        public void SetTier(int value) => this.m_tier = value;
        public LogicLong GetOptionalTargetedAccountId() => this.m_optionalTargetedAccountId;
        public void SetOptionalTargetedAccountId(LogicLong value) => this.m_optionalTargetedAccountId = value;
        public string GetOptionalHelpshiftAuthToken() => this.m_optionalHelpshiftAuthToken;
        public void SetOptionalHelpshiftAuthToken(string value) => this.m_optionalHelpshiftAuthToken = value;
    }
}
