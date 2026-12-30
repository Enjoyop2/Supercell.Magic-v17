using Supercell.Magic.Logic.Avatar;
using Supercell.Magic.Logic.Data;
using Supercell.Magic.Logic.Helper;
using Supercell.Magic.Logic.Home;
using Supercell.Magic.Logic.Message.Alliance;
using Supercell.Magic.Titan.Math;
using Supercell.Magic.Titan.Message;

namespace Supercell.Magic.Logic.Message.Home
{
	public class FriendlyScoutHomeDataMessage : PiranhaMessage
	{
		public const int MESSAGE_TYPE = 26532;

		private int m_currentTimestamp;
		private LogicLong m_visitedAvatarId;
		private LogicLong m_accountId;
		private LogicClientHome m_logicClientHome;
		private int m_visitType;
		private LogicClientAvatar m_visitorAvatar;
		private LogicLong m_streamEntryId;
		private CapitalLoadingContext m_capitalContext;
		private LogicData m_battleModifierData;

		public FriendlyScoutHomeDataMessage() : this(0)
		{
			// FriendlyScoutHomeDataMessage.
		}

		public FriendlyScoutHomeDataMessage(short messageVersion) : base(messageVersion)
		{
			m_currentTimestamp = -1;
		}

		public override void Decode()
		{
			base.Decode();

			m_currentTimestamp = m_stream.ReadInt();
			m_visitedAvatarId = m_stream.ReadLong();
			m_accountId = m_stream.ReadLong();

			m_logicClientHome = new LogicClientHome();
			m_logicClientHome.Decode(m_stream);

			m_visitType = m_stream.ReadInt();

			if (m_stream.ReadBoolean())
			{
				m_visitorAvatar = new LogicClientAvatar();
				m_visitorAvatar.Decode(m_stream);
			}

			m_streamEntryId = m_stream.ReadLong();

			if (m_stream.ReadBoolean())
			{
				m_capitalContext = new CapitalLoadingContext();
				m_capitalContext.Decode(m_stream);
			}

			m_battleModifierData = ByteStreamHelper.ReadDataReference(m_stream, LogicDataType.BATTLE_MODIFIER);
		}

		public override void Encode()
		{
			base.Encode();

			m_stream.WriteInt(m_currentTimestamp);
			m_stream.WriteLong(m_visitedAvatarId);
			m_stream.WriteLong(m_accountId);
			m_logicClientHome.Encode(m_stream);
			m_stream.WriteInt(m_visitType);

			if (m_visitorAvatar != null)
			{
				m_stream.WriteBoolean(true);
				m_visitorAvatar.Encode(m_stream);
			}
			else
			{
				m_stream.WriteBoolean(false);
			}

			m_stream.WriteLong(m_streamEntryId);

			if (m_capitalContext != null)
			{
				m_stream.WriteBoolean(true);
				m_capitalContext.Encode(m_stream);
			}
			else
			{
				m_stream.WriteBoolean(false);
			}

			ByteStreamHelper.WriteDataReference(m_stream, m_battleModifierData);
		}

		public override short GetMessageType()
		{
			return FriendlyScoutHomeDataMessage.MESSAGE_TYPE;
		}

		public override int GetServiceNodeType()
		{
			return 9;
		}

		public override void Destruct()
		{
			base.Destruct();

			m_currentTimestamp = -1;
			m_visitedAvatarId = null;
			m_accountId = null;
			m_logicClientHome = null;
			m_visitType = 0;
			m_visitorAvatar = null;
			m_streamEntryId = null;
			m_capitalContext = null;
			m_battleModifierData = null;
		}

		public int GetCurrentTimestamp()
		{
			return m_currentTimestamp;
		}

		public void SetCurrentTimestamp(int value)
		{
			m_currentTimestamp = value;
		}

		public LogicLong RemoveVisitedAvatarId()
		{
			LogicLong tmp = m_visitedAvatarId;
			m_visitedAvatarId = null;
			return tmp;
		}

		public void SetVisitedAvatarId(LogicLong value)
		{
			m_visitedAvatarId = value;
		}

		public LogicLong GetAccountId()
		{
			return m_accountId;
		}

		public void SetAccountId(LogicLong value)
		{
			m_accountId = value;
		}

		public LogicClientHome RemoveLogicClientHome()
		{
			LogicClientHome tmp = m_logicClientHome;
			m_logicClientHome = null;
			return tmp;
		}

		public void SetLogicClientHome(LogicClientHome value)
		{
			m_logicClientHome = value;
		}

		public int GetVisitType()
		{
			return m_visitType;
		}

		public void SetVisitType(int value)
		{
			m_visitType = value;
		}

		public LogicClientAvatar RemoveVisitorAvatar()
		{
			LogicClientAvatar tmp = m_visitorAvatar;
			m_visitorAvatar = null;
			return tmp;
		}

		public void SetVisitorAvatar(LogicClientAvatar value)
		{
			m_visitorAvatar = value;
		}

		public LogicLong RemoveStreamEntryId()
		{
			LogicLong tmp = m_streamEntryId;
			m_streamEntryId = null;
			return tmp;
		}

		public void SetStreamEntryId(LogicLong value)
		{
			m_streamEntryId = value;
		}

		public CapitalLoadingContext RemoveCapitalContext()
		{
			CapitalLoadingContext tmp = m_capitalContext;
			m_capitalContext = null;
			return tmp;
		}

		public void SetCapitalContext(CapitalLoadingContext value)
		{
			m_capitalContext = value;
		}

		public LogicData GetBattleModifierData()
		{
			return m_battleModifierData;
		}

		public void SetBattleModifierData(LogicData value)
		{
			m_battleModifierData = value;
		}
	}
}