using Supercell.Magic.Logic.Data;
using Supercell.Magic.Logic.Helper;
using Supercell.Magic.Titan.Math;
using Supercell.Magic.Titan.Message;

namespace Supercell.Magic.Logic.Message.Account
{
	public class LoginMessage : PiranhaMessage
	{
		public const int MESSAGE_TYPE = 10101;

		private LogicLong m_accountId;
		private LogicData m_preferredLanguage;

		private bool b_androidClient;
		private bool b_advertisingEnabled;

		private int i_featureFlags;
		private int i_clientMajorVersion;
		private int i_clientMinorVersion;
		private int i_clientFlags;
		private int i_clientBuildVersion;
		private int i_appStore;

		private byte[] m_supercellIdToken;

		private string s_androidId;
		private string s_adid;
		private string s_device;
		private string s_imei;
		private string s_macAddress;
		private string s_openUDID;
		private string s_osVersion;
		private string s_advertisingId;
		private string s_appVersion;
		private string s_passToken;
		private string s_preferredDeviceLanguage;
		private string s_resourceSha;
		private string s_udid;
		private string s_kunlunSSO;
		private string s_kunlunUserId;
		private string s_appStoreCountry;

		public string ClientMetadata336 { get; set; } = string.Empty;
		public string ClientMetadata384 { get; set; } = string.Empty;
		public string ClientMetadata400 { get; set; } = string.Empty;
		public int ClientMetadata496
		{
			get; set;
		}
		public string ClientMetadata520 { get; set; } = string.Empty;
		public string ClientMetadata416 { get; set; } = string.Empty;
		public string ClientMetadata432 { get; set; } = string.Empty;
		public int ClientMetadata448
		{
			get; set;
		}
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
			s_imei = string.Empty;
			s_androidId = string.Empty;
			s_kunlunSSO = string.Empty;
			s_kunlunUserId = string.Empty;
			s_appVersion = string.Empty;
			s_preferredDeviceLanguage = string.Empty;
			s_appStoreCountry = string.Empty;
		}

		public override void Encode()
		{
			base.Encode();

			// Matches v17.360.13 LoginMessage::encode (0x100bf99b0)
			m_stream.WriteLong(m_accountId);
			m_stream.WriteString(s_passToken);
			m_stream.WriteVInt(i_clientMajorVersion);
			m_stream.WriteVInt(i_clientMinorVersion);
			m_stream.WriteInt(i_clientFlags);
			m_stream.WriteVInt(i_clientBuildVersion);
			m_stream.WriteString(s_resourceSha);
			m_stream.WriteString(s_udid);
			m_stream.WriteString(s_openUDID);
			m_stream.WriteString(s_macAddress);
			m_stream.WriteString(s_device);
			ByteStreamHelper.WriteDataReference(m_stream, m_preferredLanguage);
			m_stream.WriteString(s_preferredDeviceLanguage);
			m_stream.WriteString(s_adid);
			m_stream.WriteString(s_osVersion);
			m_stream.WriteBoolean(b_androidClient);
			m_stream.WriteStringReference(s_imei ?? string.Empty);
			m_stream.WriteStringReference(s_androidId ?? string.Empty);
			m_stream.WriteStringReference(this.ClientMetadata336 ?? string.Empty);
			m_stream.WriteBoolean(b_advertisingEnabled);
			m_stream.WriteString(s_advertisingId);
			m_stream.WriteInt(i_featureFlags);
			m_stream.WriteVInt(i_appStore);
			m_stream.WriteStringReference(this.ClientMetadata384 ?? string.Empty);
			m_stream.WriteStringReference(this.ClientMetadata400 ?? string.Empty);
			m_stream.WriteStringReference(s_appVersion ?? string.Empty);
			m_stream.WriteStringReference(s_kunlunSSO ?? string.Empty);
			m_stream.WriteStringReference(s_kunlunUserId ?? string.Empty);
			m_stream.WriteVInt(this.ClientMetadata496);
			m_stream.WriteBytes(m_supercellIdToken, m_supercellIdToken != null ? m_supercellIdToken.Length : -1);
			m_stream.WriteStringReference(this.ClientMetadata520 ?? string.Empty);
			m_stream.WriteStringReference(this.ClientMetadata416 ?? string.Empty);
			m_stream.WriteStringReference(this.ClientMetadata432 ?? string.Empty);
			m_stream.WriteInt(this.ClientMetadata448);
			m_stream.WriteStringReference(this.ClientMetadata536 ?? string.Empty);
			m_stream.WriteStringReference(this.ClientMetadata552 ?? string.Empty);
			m_stream.WriteStringReference(this.ClientMetadata568 ?? string.Empty);
			m_stream.WriteStringReference(this.ClientMetadata584 ?? string.Empty);
			m_stream.WriteStringReference(s_appStoreCountry ?? string.Empty);
		}

		public override void Decode()
		{
			base.Decode();

			// Matches v17.360.13 LoginMessage::decode (0x100bf9ba4)
			m_accountId = m_stream.ReadLong();
			s_passToken = m_stream.ReadString(900000);
			i_clientMajorVersion = m_stream.ReadVInt();
			i_clientMinorVersion = m_stream.ReadVInt();
			i_clientFlags = m_stream.ReadInt();
			i_clientBuildVersion = m_stream.ReadVInt();
			s_resourceSha = m_stream.ReadString(900000);
			s_udid = m_stream.ReadString(900000);
			s_openUDID = m_stream.ReadString(900000);
			s_macAddress = m_stream.ReadString(900000);
			s_device = m_stream.ReadString(900000);

			if (!m_stream.IsAtEnd())
			{
				m_preferredLanguage = ByteStreamHelper.ReadDataReference(m_stream, LogicDataType.LOCALE);
				s_preferredDeviceLanguage = m_stream.ReadString(900000) ?? string.Empty;

				if (!m_stream.IsAtEnd())
				{
					s_adid = m_stream.ReadString(900000);

					if (!m_stream.IsAtEnd())
					{
						s_osVersion = m_stream.ReadString(900000);

						if (!m_stream.IsAtEnd())
						{
							b_androidClient = m_stream.ReadBoolean();

							if (!m_stream.IsAtEnd())
							{
								s_imei = m_stream.ReadStringReference(900000);
								s_androidId = m_stream.ReadStringReference(900000);

								if (!m_stream.IsAtEnd())
								{
									this.ClientMetadata336 = m_stream.ReadStringReference(900000);

									if (!m_stream.IsAtEnd())
									{
										b_advertisingEnabled = m_stream.ReadBoolean();
										s_advertisingId = m_stream.ReadString(900000);

										if (!m_stream.IsAtEnd())
										{
											i_featureFlags = m_stream.ReadInt();

											if (!m_stream.IsAtEnd())
											{
												i_appStore = m_stream.ReadVInt();
												this.ClientMetadata384 = m_stream.ReadStringReference(900000);
												this.ClientMetadata400 = m_stream.ReadStringReference(900000);

												if (!m_stream.IsAtEnd())
												{
													s_appVersion = m_stream.ReadStringReference(900000);

													if (!m_stream.IsAtEnd())
													{
														s_kunlunSSO = m_stream.ReadStringReference(900000);
														s_kunlunUserId = m_stream.ReadStringReference(900000);

														if (!m_stream.IsAtEnd())
														{
															this.ClientMetadata496 = m_stream.ReadVInt();

															if (!m_stream.IsAtEnd())
															{
																int tokenLen = m_stream.ReadBytesLength();
																if (tokenLen >= 0)
																	m_supercellIdToken = m_stream.ReadBytes(tokenLen, 900000);

																if (!m_stream.IsAtEnd())
																{
																	this.ClientMetadata520 = m_stream.ReadStringReference(900000);
																	if (!m_stream.IsAtEnd())
																	{
																		this.ClientMetadata416 = m_stream.ReadStringReference(900000);
																		this.ClientMetadata432 = m_stream.ReadStringReference(900000);
																	}
																	if (!m_stream.IsAtEnd())
																		this.ClientMetadata448 = m_stream.ReadInt();
																	if (!m_stream.IsAtEnd())
																		this.ClientMetadata536 = m_stream.ReadStringReference(900000);
																	if (!m_stream.IsAtEnd())
																		this.ClientMetadata552 = m_stream.ReadStringReference(900000);
																	if (!m_stream.IsAtEnd())
																		this.ClientMetadata568 = m_stream.ReadStringReference(900000);
																	if (!m_stream.IsAtEnd())
																		this.ClientMetadata584 = m_stream.ReadStringReference(900000);
																	if (!m_stream.IsAtEnd())
																		s_appStoreCountry = m_stream.ReadStringReference(900000);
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

			s_adid = null;
			s_passToken = null;
			s_device = null;
			s_imei = null;
			s_macAddress = null;
			s_osVersion = null;
			s_androidId = null;
			s_openUDID = null;
			s_preferredDeviceLanguage = null;
			s_resourceSha = null;
			s_kunlunSSO = null;
			s_kunlunUserId = null;
			s_udid = null;
			m_supercellIdToken = null;
			s_appStoreCountry = null;
		}

		public LogicLong GetAccountId() => m_accountId;
		public void SetAccountId(LogicLong value) => m_accountId = value;

		public LogicData GetPreferredLanguage() => m_preferredLanguage;
		public void SetPreferredLanguage(LogicData value) => m_preferredLanguage = value;

		public bool IsAndroidClient() => b_androidClient;
		public void SetAndroidClient(bool value) => b_androidClient = value;

		public bool IsAdvertisingEnabled() => b_advertisingEnabled;
		public void SetAdvertisingEnabled(bool value) => b_advertisingEnabled = value;

		public int FeatureFlags
		{
			get => i_featureFlags; set => i_featureFlags = value;
		}

		public int GetScramblerSeed() => i_featureFlags;
		public void SetScramblerSeed(int value) => i_featureFlags = value;

		public int GetClientMajorVersion() => i_clientMajorVersion;
		public void SetClientMajorVersion(int value) => i_clientMajorVersion = value;

		public int GetClientMinorVersion() => i_clientMinorVersion;
		public void SetClientMinorVersion(int value) => i_clientMinorVersion = value;

		public int GetClientFlags() => i_clientFlags;
		public void SetClientFlags(int value) => i_clientFlags = value;

		public int GetClientBuildVersion() => i_clientBuildVersion;
		public void SetClientBuildVersion(int value) => i_clientBuildVersion = value;

		public int GetAppStore() => i_appStore;
		public void SetAppStore(int value) => i_appStore = value;

		public byte[] GetSupercellIdToken() => m_supercellIdToken;
		public void SetSupercellIdToken(byte[] value) => m_supercellIdToken = value;

		public string GetAppStoreCountry() => s_appStoreCountry;
		public void SetAppStoreCountry(string value) => s_appStoreCountry = value;

		public string GetAndroidID() => s_androidId;
		public void SetAndroidID(string value) => s_androidId = value;

		public string GetADID() => s_adid;
		public void SetADID(string value) => s_adid = value;

		public string GetDevice() => s_device;
		public void SetDevice(string value) => s_device = value;

		public string GetIMEI() => s_imei;
		public void SetIMEI(string value) => s_imei = value;

		public string GetMacAddress() => s_macAddress;
		public void SetMacAddress(string value) => s_macAddress = value;

		public string GetOpenUDID() => s_openUDID;
		public void SetOpenUDID(string value) => s_openUDID = value;

		public string GetOSVersion() => s_osVersion;
		public void SetOSVersion(string value) => s_osVersion = value;

		public string GetAdvertisingId() => s_advertisingId;
		public void SetAdvertisingId(string value) => s_advertisingId = value;

		public string GetAppVersion() => s_appVersion;
		public void SetAppVersion(string value) => s_appVersion = value;

		public string GetPassToken() => s_passToken;
		public void SetPassToken(string value) => s_passToken = value;

		public string GetPreferredDeviceLanguage() => s_preferredDeviceLanguage;
		public void SetPreferredDeviceLanguage(string value) => s_preferredDeviceLanguage = value;

		public string GetResourceSha() => s_resourceSha;
		public void SetResourceSha(string value) => s_resourceSha = value;

		public string GetUDID() => s_udid;
		public void SetUDID(string value) => s_udid = value;

		public string GetKunlunSSO() => s_kunlunSSO;
		public void SetKunlunSSO(string value) => s_kunlunSSO = value;

		public string GetKunlunUID() => s_kunlunUserId;
		public void SetKunlunUID(string value) => s_kunlunUserId = value;
	}
}