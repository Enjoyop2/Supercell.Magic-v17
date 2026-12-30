using Supercell.Magic.Logic.Avatar;
using Supercell.Magic.Logic.Home;
using Supercell.Magic.Titan.Message;

namespace Supercell.Magic.Logic.Message.Home
{
	public class VisitedHomeDataMessage : PiranhaMessage
	{
		public const int MESSAGE_TYPE = 25863;

		private int i_secondsSinceLastSave;
		private int i_currentTimestamp;
		private LogicClientHome m_logicClientHome;
		private LogicClientAvatar m_ownerLogicClientAvatar;
		private int i_visitType;
		private LogicClientAvatar m_visitorLogicClientAvatar;

		public VisitedHomeDataMessage() : this(0)
		{
			// VisitedHomeDataMessage.
		}

		public VisitedHomeDataMessage(short messageVersion) : base(messageVersion)
		{
			i_currentTimestamp = -1;
		}

		public override void Decode()
		{
			base.Decode();

			i_secondsSinceLastSave = m_stream.ReadInt();
			i_currentTimestamp = m_stream.ReadInt();

			m_logicClientHome = new LogicClientHome();
			m_logicClientHome.Decode(m_stream);

			m_ownerLogicClientAvatar = new LogicClientAvatar();
			m_ownerLogicClientAvatar.Decode(m_stream);

			i_visitType = m_stream.ReadInt();

			if (m_stream.ReadBoolean())
			{
				m_visitorLogicClientAvatar = new LogicClientAvatar();
				m_visitorLogicClientAvatar.Decode(m_stream);
			}
		}

		public override void Encode()
		{
			base.Encode();

			m_stream.WriteInt(i_secondsSinceLastSave);
			m_stream.WriteInt(i_currentTimestamp);
			m_logicClientHome.Encode(m_stream);
			m_ownerLogicClientAvatar.Encode(m_stream);
			m_stream.WriteInt(i_visitType);

			if (m_visitorLogicClientAvatar != null)
			{
				m_stream.WriteBoolean(true);
				m_visitorLogicClientAvatar.Encode(m_stream);
			}
			else
			{
				m_stream.WriteBoolean(false);
			}
		}

		public override short GetMessageType()
		{
			return VisitedHomeDataMessage.MESSAGE_TYPE;
		}

		public override int GetServiceNodeType()
		{
			return 10;
		}

		public override void Destruct()
		{
			base.Destruct();

			i_secondsSinceLastSave = 0;
			i_currentTimestamp = -1;
			m_logicClientHome = null;
			m_ownerLogicClientAvatar = null;
			i_visitType = 0;
			m_visitorLogicClientAvatar = null;
		}

		public int GetSecondsSinceLastSave()
		{
			return i_secondsSinceLastSave;
		}

		public void SetSecondsSinceLastSave(int value)
		{
			i_secondsSinceLastSave = value;
		}

		public int GetCurrentTimestamp()
		{
			return i_currentTimestamp;
		}

		public void SetCurrentTimestamp(int value)
		{
			i_currentTimestamp = value;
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

		public LogicClientAvatar RemoveOwnerLogicClientAvatar()
		{
			LogicClientAvatar tmp = m_ownerLogicClientAvatar;
			m_ownerLogicClientAvatar = null;
			return tmp;
		}

		public void SetOwnerLogicClientAvatar(LogicClientAvatar value)
		{
			m_ownerLogicClientAvatar = value;
		}

		public int GetVisitType()
		{
			return i_visitType;
		}

		public void SetVisitType(int value)
		{
			i_visitType = value;
		}

		public LogicClientAvatar RemoveVisitorLogicClientAvatar()
		{
			LogicClientAvatar tmp = m_visitorLogicClientAvatar;
			m_visitorLogicClientAvatar = null;
			return tmp;
		}

		public void SetVisitorLogicClientAvatar(LogicClientAvatar value)
		{
			m_visitorLogicClientAvatar = value;
		}
	}
}