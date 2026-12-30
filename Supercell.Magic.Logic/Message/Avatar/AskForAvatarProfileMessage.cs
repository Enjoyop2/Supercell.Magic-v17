using Supercell.Magic.Titan.Math;
using Supercell.Magic.Titan.Message;

namespace Supercell.Magic.Logic.Message.Avatar
{
	public class AskForAvatarProfileMessage : PiranhaMessage
	{
		public const int MESSAGE_TYPE = 11734;

		private LogicLong m_avatarId;
		private LogicLong m_homeId;
		private bool b_search;

		public AskForAvatarProfileMessage() : this(0)
		{
			// AskForAvatarProfileMessage.
		}

		public AskForAvatarProfileMessage(short messageVersion) : base(messageVersion)
		{
			// AskForAvatarProfileMessage.
		}

		public override void Decode()
		{
			base.Decode();

			m_avatarId = m_stream.ReadLong();

			if (m_stream.ReadBoolean())
			{
				m_homeId = m_stream.ReadLong();
			}

			b_search = m_stream.ReadBoolean();
		}

		public override void Encode()
		{
			base.Encode();

			m_stream.WriteLong(m_avatarId);

			if (m_homeId != null)
			{
				m_stream.WriteBoolean(true);
				m_stream.WriteLong(m_homeId);
			}
			else
			{
				m_stream.WriteBoolean(false);
			}

			m_stream.WriteBoolean(b_search);
		}

		public override short GetMessageType()
		{
			return AskForAvatarProfileMessage.MESSAGE_TYPE;
		}

		public override int GetServiceNodeType()
		{
			return 9;
		}

		public override void Destruct()
		{
			base.Destruct();

			m_avatarId = null;
			m_homeId = null;
			b_search = false;
		}

		public LogicLong RemoveAvatarId()
		{
			LogicLong tmp = m_avatarId;
			m_avatarId = null;
			return tmp;
		}

		public void SetAvatarId(LogicLong value)
		{
			m_avatarId = value;
		}

		public LogicLong RemoveHomeId()
		{
			LogicLong tmp = m_homeId;
			m_homeId = null;
			return tmp;
		}

		public void SetHomeId(LogicLong value)
		{
			m_homeId = value;
		}

		public bool IsSearch()
		{
			return b_search;
		}

		public void SetSearch(bool value)
		{
			b_search = value;
		}
	}
}