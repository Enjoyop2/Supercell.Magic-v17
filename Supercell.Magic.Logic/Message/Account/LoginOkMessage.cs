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

		private string m_passToken;
		private string m_facebookId;
		private string m_gamecenterId;
		private string m_serverEnvironment;
		private string m_facebookAppId;
		private string m_serverTime;
		private string m_accountCreatedDate;
		private string m_googleServiceId;
		private string m_region;

		private int m_serverMajorVersion;
		private int m_serverBuildVersion;
		private int m_contentVersion;
		private int m_sessionCount;
		private int m_playTimeSeconds;
		private int m_daysSinceStartedPlaying;
		private int m_startupCooldownSeconds;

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
			m_passToken = m_stream.ReadString(900000);
			m_facebookId = m_stream.ReadString(900000);
			m_gamecenterId = m_stream.ReadString(900000);
			m_serverMajorVersion = m_stream.ReadInt();
			m_serverBuildVersion = m_stream.ReadInt();
			m_contentVersion = m_stream.ReadInt();
			m_serverEnvironment = m_stream.ReadString(900000);
			m_sessionCount = m_stream.ReadInt();
			m_playTimeSeconds = m_stream.ReadInt();
			m_daysSinceStartedPlaying = m_stream.ReadInt();
			m_facebookAppId = m_stream.ReadString(900000);
			if (m_stream.IsAtEnd())
				return;
			m_serverTime = m_stream.ReadString(50);
			m_accountCreatedDate = m_stream.ReadString(50);

			if (m_stream.IsAtEnd())
				return;
			m_startupCooldownSeconds = m_stream.ReadInt();
			if (m_stream.IsAtEnd())
				return;
			m_googleServiceId = m_stream.ReadString(900000);
			if (m_stream.IsAtEnd())
				return;
			m_region = m_stream.ReadString(900000);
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
			m_stream.WriteString(m_passToken);
			m_stream.WriteString(m_facebookId);
			m_stream.WriteString(m_gamecenterId);
			m_stream.WriteInt(m_serverMajorVersion);
			m_stream.WriteInt(m_serverBuildVersion);
			m_stream.WriteInt(m_contentVersion);
			m_stream.WriteString(m_serverEnvironment);
			m_stream.WriteInt(m_sessionCount);
			m_stream.WriteInt(m_playTimeSeconds);
			m_stream.WriteInt(m_daysSinceStartedPlaying);
			m_stream.WriteString(m_facebookAppId);
			m_stream.WriteString(m_serverTime);
			m_stream.WriteString(m_accountCreatedDate);
			m_stream.WriteInt(m_startupCooldownSeconds);
			m_stream.WriteString(m_googleServiceId);
			m_stream.WriteString(m_region);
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

			m_passToken = null;
			m_facebookId = null;
			m_gamecenterId = null;
			m_serverEnvironment = null;
			m_facebookAppId = null;
			m_serverTime = null;
			m_accountCreatedDate = null;
			m_googleServiceId = null;
			m_region = null;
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
			return m_passToken;
		}

		public void SetPassToken(string value)
		{
			m_passToken = value;
		}

		public string GetFacebookId()
		{
			return m_facebookId;
		}

		public void SetFacebookId(string value)
		{
			m_facebookId = value;
		}

		public string GetGamecenterId()
		{
			return m_gamecenterId;
		}

		public void SetGamecenterId(string value)
		{
			m_gamecenterId = value;
		}

		public string GetServerEnvironment()
		{
			return m_serverEnvironment;
		}

		public void SetServerEnvironment(string value)
		{
			m_serverEnvironment = value;
		}

		public string GetFacebookAppId()
		{
			return m_facebookAppId;
		}

		public void SetFacebookAppId(string value)
		{
			m_facebookAppId = value;
		}

		public string GetServerTime()
		{
			return m_serverTime;
		}

		public void SetServerTime(string value)
		{
			m_serverTime = value;
		}

		public string GetAccountCreatedDate()
		{
			return m_accountCreatedDate;
		}

		public void SetAccountCreatedDate(string value)
		{
			m_accountCreatedDate = value;
		}

		public string GetGoogleServiceId()
		{
			return m_googleServiceId;
		}

		public void SetGoogleServiceId(string value)
		{
			m_googleServiceId = value;
		}

		public string GetRegion()
		{
			return m_region;
		}

		public void SetRegion(string value)
		{
			m_region = value;
		}

		public int GetServerMajorVersion()
		{
			return m_serverMajorVersion;
		}

		public void SetServerMajorVersion(int value)
		{
			m_serverMajorVersion = value;
		}

		public int GetServerBuildVersion()
		{
			return m_serverBuildVersion;
		}

		public void SetServerBuildVersion(int value)
		{
			m_serverBuildVersion = value;
		}

		public int GetContentVersion()
		{
			return m_contentVersion;
		}

		public void SetContentVersion(int value)
		{
			m_contentVersion = value;
		}

		public int GetSessionCount()
		{
			return m_sessionCount;
		}

		public void SetSessionCount(int value)
		{
			m_sessionCount = value;
		}

		public int GetPlayTimeSeconds()
		{
			return m_playTimeSeconds;
		}

		public void SetPlayTimeSeconds(int value)
		{
			m_playTimeSeconds = value;
		}

		public int GetDaysSinceStartedPlaying()
		{
			return m_daysSinceStartedPlaying;
		}

		public void SetDaysSinceStartedPlaying(int value)
		{
			m_daysSinceStartedPlaying = value;
		}

		public int GetStartupCooldownSeconds()
		{
			return m_startupCooldownSeconds;
		}

		public void SetStartupCooldownSeconds(int value)
		{
			m_startupCooldownSeconds = value;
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