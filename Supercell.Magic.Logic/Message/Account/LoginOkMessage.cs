using Supercell.Magic.Titan.Debug;
using Supercell.Magic.Titan.Math;
using Supercell.Magic.Titan.Message;
using Supercell.Magic.Titan.Util;

namespace Supercell.Magic.Logic.Message.Account
{
	public class LoginOkMessage : PiranhaMessage
	{
		public const int MESSAGE_TYPE = 23654;

		private LogicLong m_accountId;
		private LogicLong m_homeId;

		private string s_passToken;
		private string s_facebookId;
		private string s_gamecenterId;
		private string s_serverEnvironment;
		private string s_facebookAppId;
		private string s_serverTime;
		private string s_accountCreatedDate;
		private string s_googleServiceId;
		private string s_region;

		private int i_serverMajorVersion;
		private int i_serverBuildVersion;
		private int i_contentVersion;
		private int i_sessionCount;
		private int i_playTimeSeconds;
		private int i_daysSinceStartedPlaying;
		private int i_startupCooldownSeconds;

		private LogicArrayList<string> m_contentUrlList;
		private LogicArrayList<string> m_chronosContentUrlList;

		public string AccountMetadata272
		{
			get; set;
		}
		public int Tier
		{
			get; set;
		}
		public string AccountMetadata280
		{
			get; set;
		}
		public byte[] AccountToken
		{
			get; set;
		}
		public bool AccountFlag328
		{
			get; set;
		}
		public bool SupercellIdEligible { get; set; } = true;
		public int SecondsUntilAccountDeletion
		{
			get; set;
		}
		public string UpdateUrl { get; set; } = string.Empty;
		public string AccountMetadata288
		{
			get; set;
		}
		public bool AccountFlag352
		{
			get; set;
		}
		public int AccountMetadata356
		{
			get; set;
		}
		public string AccountMetadata360
		{
			get; set;
		}

		public LoginOkMessage() : this(1)
		{
			// LoginOkMessage.
		}

		public LoginOkMessage(short messageVersion) : base(messageVersion)
		{
			// LoginOkMessage.
		}

		public override void Decode()
		{
			base.Decode();

			m_accountId = m_stream.ReadLong();
			m_homeId = m_stream.ReadLong();
			s_passToken = m_stream.ReadString(900000);
			s_facebookId = m_stream.ReadString(900000);
			s_gamecenterId = m_stream.ReadString(900000);
			i_serverMajorVersion = m_stream.ReadInt();
			i_serverBuildVersion = m_stream.ReadInt();
			i_contentVersion = m_stream.ReadInt();
			s_serverEnvironment = m_stream.ReadString(900000);
			i_sessionCount = m_stream.ReadInt();
			i_playTimeSeconds = m_stream.ReadInt();
			i_daysSinceStartedPlaying = m_stream.ReadInt();
			s_facebookAppId = m_stream.ReadString(900000);
			if (m_stream.IsAtEnd())
				return;
			s_serverTime = m_stream.ReadString(50);
			s_accountCreatedDate = m_stream.ReadString(50);

			if (m_stream.IsAtEnd())
				return;
			i_startupCooldownSeconds = m_stream.ReadInt();
			if (m_stream.IsAtEnd())
				return;
			s_googleServiceId = m_stream.ReadString(900000);
			if (m_stream.IsAtEnd())
				return;
			s_region = m_stream.ReadString(900000);
			if (m_stream.IsAtEnd())
				return;
			this.AccountMetadata272 = m_stream.ReadString(900000);
			if (m_stream.IsAtEnd())
				return;
			this.Tier = m_stream.ReadInt();
			if (m_stream.IsAtEnd())
				return;
			// The native decoder consumes both reserved strings without storing them.
			_ = m_stream.ReadString(900000);
			if (m_stream.IsAtEnd())
				return;
			_ = m_stream.ReadString(900000);
			if (m_stream.IsAtEnd())
				return;
			this.AccountMetadata280 = m_stream.ReadString(900000);

			if (m_stream.IsAtEnd())
				return;
			m_contentUrlList = null;
			int contentUrlCount = m_stream.ReadInt();
			if (contentUrlCount >= 0)
			{
				Debugger.DoAssert(contentUrlCount < 100, "Content URL list too large");
				m_contentUrlList = new LogicArrayList<string>();
				for (int i = 0; i < contentUrlCount; i++)
					m_contentUrlList.Add(m_stream.ReadString(900000));
			}

			m_chronosContentUrlList = null;
			int chronosContentUrlCount = m_stream.ReadInt();
			if (chronosContentUrlCount >= 0)
			{
				Debugger.DoAssert(chronosContentUrlCount < 100, "Chronos content URL list too large");
				m_chronosContentUrlList = new LogicArrayList<string>();
				for (int i = 0; i < chronosContentUrlCount; i++)
					m_chronosContentUrlList.Add(m_stream.ReadString(900000));
			}

			if (m_stream.IsAtEnd())
				return;
			int accountTokenLength = m_stream.ReadBytesLength();
			this.AccountToken = m_stream.ReadBytes(accountTokenLength, 900000);
			this.AccountFlag328 = m_stream.ReadBoolean();
			this.SupercellIdEligible = !m_stream.ReadBoolean();

			if (m_stream.IsAtEnd())
				return;
			this.SecondsUntilAccountDeletion = m_stream.ReadVInt();
			this.UpdateUrl = m_stream.ReadStringReference(900000);

			if (m_stream.IsAtEnd())
				return;
			this.AccountMetadata288 = m_stream.ReadString(900000);
			this.AccountFlag352 = m_stream.ReadBoolean();

			if (m_stream.IsAtEnd())
				return;
			this.AccountMetadata356 = m_stream.ReadVInt();
			if (m_stream.IsAtEnd())
				return;
			this.AccountMetadata360 = m_stream.ReadString(900000);
		}

		public override void Encode()
		{
			base.Encode();

			m_stream.WriteLong(m_accountId);
			m_stream.WriteLong(m_homeId);
			m_stream.WriteString(s_passToken);
			m_stream.WriteString(s_facebookId);
			m_stream.WriteString(s_gamecenterId);
			m_stream.WriteInt(i_serverMajorVersion);
			m_stream.WriteInt(i_serverBuildVersion);
			m_stream.WriteInt(i_contentVersion);
			m_stream.WriteString(s_serverEnvironment);
			m_stream.WriteInt(i_sessionCount);
			m_stream.WriteInt(i_playTimeSeconds);
			m_stream.WriteInt(i_daysSinceStartedPlaying);
			m_stream.WriteString(s_facebookAppId);
			m_stream.WriteString(s_serverTime);
			m_stream.WriteString(s_accountCreatedDate);
			m_stream.WriteInt(i_startupCooldownSeconds);
			m_stream.WriteString(s_googleServiceId);
			m_stream.WriteString(s_region);
			m_stream.WriteString(this.AccountMetadata272);
			m_stream.WriteInt(this.Tier);
			// Both reserved strings are null in the v17 writer.
			m_stream.WriteString(null);
			m_stream.WriteString(null);
			m_stream.WriteString(this.AccountMetadata280);

			if (m_contentUrlList != null)
			{
				m_stream.WriteInt(m_contentUrlList.Size());

				for (int i = 0; i < m_contentUrlList.Size(); i++)
				{
					m_stream.WriteString(m_contentUrlList[i]);
				}
			}
			else
			{
				m_stream.WriteInt(-1);
			}

			if (m_chronosContentUrlList != null)
			{
				m_stream.WriteInt(m_chronosContentUrlList.Size());

				for (int i = 0; i < m_chronosContentUrlList.Size(); i++)
				{
					m_stream.WriteString(m_chronosContentUrlList[i]);
				}
			}
			else
			{
				m_stream.WriteInt(-1);
			}

			// v17.360.13 tail fields (LoginOkMessage::encode 0x100bfb344)
			m_stream.WriteBytes(this.AccountToken, this.AccountToken?.Length ?? -1);
			m_stream.WriteBoolean(this.AccountFlag328);
			m_stream.WriteBoolean(!this.SupercellIdEligible);
			m_stream.WriteVInt(this.SecondsUntilAccountDeletion);
			m_stream.WriteStringReference(this.UpdateUrl ?? string.Empty);
			m_stream.WriteString(this.AccountMetadata288);
			m_stream.WriteBoolean(this.AccountFlag352);
			m_stream.WriteVInt(this.AccountMetadata356);
			m_stream.WriteString(this.AccountMetadata360);
		}

		public override short GetMessageType()
		{
			return LoginOkMessage.MESSAGE_TYPE;
		}

		public override int GetServiceNodeType()
		{
			return 1;
		}

		public override void Destruct()
		{
			base.Destruct();

			m_chronosContentUrlList = null;
			m_contentUrlList = null;

			s_passToken = null;
			s_facebookId = null;
			s_gamecenterId = null;
			s_serverEnvironment = null;
			s_facebookAppId = null;
			s_serverTime = null;
			s_accountCreatedDate = null;
			s_googleServiceId = null;
			s_region = null;
		}

		public LogicLong GetAccountId()
		{
			return m_accountId;
		}

		public void SetAccountId(LogicLong value)
		{
			m_accountId = value;
		}

		public LogicLong GetHomeId()
		{
			return m_homeId;
		}

		public void SetHomeId(LogicLong value)
		{
			m_homeId = value;
		}

		public string GetPassToken()
		{
			return s_passToken;
		}

		public void SetPassToken(string value)
		{
			s_passToken = value;
		}

		public string GetFacebookId()
		{
			return s_facebookId;
		}

		public void SetFacebookId(string value)
		{
			s_facebookId = value;
		}

		public string GetGamecenterId()
		{
			return s_gamecenterId;
		}

		public void SetGamecenterId(string value)
		{
			s_gamecenterId = value;
		}

		public string GetServerEnvironment()
		{
			return s_serverEnvironment;
		}

		public void SetServerEnvironment(string value)
		{
			s_serverEnvironment = value;
		}

		public string GetFacebookAppId()
		{
			return s_facebookAppId;
		}

		public void SetFacebookAppId(string value)
		{
			s_facebookAppId = value;
		}

		public string GetServerTime()
		{
			return s_serverTime;
		}

		public void SetServerTime(string value)
		{
			s_serverTime = value;
		}

		public string GetAccountCreatedDate()
		{
			return s_accountCreatedDate;
		}

		public void SetAccountCreatedDate(string value)
		{
			s_accountCreatedDate = value;
		}

		public string GetGoogleServiceId()
		{
			return s_googleServiceId;
		}

		public void SetGoogleServiceId(string value)
		{
			s_googleServiceId = value;
		}

		public string GetRegion()
		{
			return s_region;
		}

		public void SetRegion(string value)
		{
			s_region = value;
		}

		public int GetServerMajorVersion()
		{
			return i_serverMajorVersion;
		}

		public void SetServerMajorVersion(int value)
		{
			i_serverMajorVersion = value;
		}

		public int GetServerBuildVersion()
		{
			return i_serverBuildVersion;
		}

		public void SetServerBuildVersion(int value)
		{
			i_serverBuildVersion = value;
		}

		public int GetContentVersion()
		{
			return i_contentVersion;
		}

		public void SetContentVersion(int value)
		{
			i_contentVersion = value;
		}

		public int GetSessionCount()
		{
			return i_sessionCount;
		}

		public void SetSessionCount(int value)
		{
			i_sessionCount = value;
		}

		public int GetPlayTimeSeconds()
		{
			return i_playTimeSeconds;
		}

		public void SetPlayTimeSeconds(int value)
		{
			i_playTimeSeconds = value;
		}

		public int GetDaysSinceStartedPlaying()
		{
			return i_daysSinceStartedPlaying;
		}

		public void SetDaysSinceStartedPlaying(int value)
		{
			i_daysSinceStartedPlaying = value;
		}

		public int GetStartupCooldownSeconds()
		{
			return i_startupCooldownSeconds;
		}

		public void SetStartupCooldownSeconds(int value)
		{
			i_startupCooldownSeconds = value;
		}

		public LogicArrayList<string> GetContentUrlList()
		{
			return m_contentUrlList;
		}

		public void SetContentUrlList(LogicArrayList<string> value)
		{
			m_contentUrlList = value;
		}

		public LogicArrayList<string> GetChronosContentUrlList()
		{
			return m_chronosContentUrlList;
		}

		public void SetChronosContentUrlList(LogicArrayList<string> value)
		{
			m_chronosContentUrlList = value;
		}
	}
}