using Supercell.Magic.Logic.Avatar;
using Supercell.Magic.Logic.Home;
using Supercell.Magic.Titan.Message;

namespace Supercell.Magic.Logic.Message.Home
{
	public class NpcDataMessage : PiranhaMessage
	{
		public const int MESSAGE_TYPE = 24346;

		private int i_secondsSinceLastSave;
		private int i_currentTimestamp;
		private LogicClientHome m_logicClientHome;
		private LogicClientAvatar m_logicClientAvatar;
		private LogicNpcAvatar m_logicNpcAvatar;
		private bool b_npcDuel;

		public NpcDataMessage() : this(0)
		{
			// NpcDataMessage.
		}

		public NpcDataMessage(short messageVersion) : base(messageVersion)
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

			m_logicClientAvatar = new LogicClientAvatar();
			m_logicClientAvatar.Decode(m_stream);

			m_logicNpcAvatar = new LogicNpcAvatar();
			m_logicNpcAvatar.Decode(m_stream);

			b_npcDuel = m_stream.ReadBoolean();
		}

		public override void Encode()
		{
			base.Encode();

			m_stream.WriteInt(i_secondsSinceLastSave);
			m_stream.WriteInt(i_currentTimestamp);
			m_logicClientHome.Encode(m_stream);
			m_logicClientAvatar.Encode(m_stream);
			m_logicNpcAvatar.Encode(m_stream);
			m_stream.WriteBoolean(b_npcDuel);
		}

		public override short GetMessageType()
		{
			return NpcDataMessage.MESSAGE_TYPE;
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
			m_logicClientAvatar = null;
			m_logicNpcAvatar = null;
			b_npcDuel = false;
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

		public LogicClientAvatar RemoveLogicClientAvatar()
		{
			LogicClientAvatar tmp = m_logicClientAvatar;
			m_logicClientAvatar = null;
			return tmp;
		}

		public void SetLogicClientAvatar(LogicClientAvatar value)
		{
			m_logicClientAvatar = value;
		}

		public LogicNpcAvatar RemoveLogicNpcAvatar()
		{
			LogicNpcAvatar tmp = m_logicNpcAvatar;
			m_logicNpcAvatar = null;
			return tmp;
		}

		public void SetLogicNpcAvatar(LogicNpcAvatar value)
		{
			m_logicNpcAvatar = value;
		}

		public bool IsNpcDuel()
		{
			return b_npcDuel;
		}

		public void SetNpcDuel(bool value)
		{
			b_npcDuel = value;
		}
	}
}