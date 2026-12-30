using Supercell.Magic.Titan.Math;
using Supercell.Magic.Titan.Message;

namespace Supercell.Magic.Logic.Message.Alliance
{
	public class JoinAllianceMessage : PiranhaMessage
	{
		public const int MESSAGE_TYPE = 12733;

		private LogicLong m_allianceId;
		private LogicLong m_currentAllianceId;
		private string s_noticeId;

		public JoinAllianceMessage() : this(0)
		{
			// JoinAllianceMessage.
		}

		public JoinAllianceMessage(short messageVersion) : base(messageVersion)
		{
			// JoinAllianceMessage.
		}

		public override void Decode()
		{
			base.Decode();

			m_allianceId = m_stream.ReadLong();

			if (m_stream.ReadBoolean())
			{
				m_currentAllianceId = m_stream.ReadLong();
			}

			if (m_stream.ReadBoolean())
			{
				s_noticeId = m_stream.ReadString(36);
			}
		}

		public override void Encode()
		{
			base.Encode();

			m_stream.WriteLong(m_allianceId);

			if (m_currentAllianceId != null)
			{
				m_stream.WriteBoolean(true);
				m_stream.WriteLong(m_currentAllianceId);
			}
			else
			{
				m_stream.WriteBoolean(false);
			}

			if (s_noticeId != null)
			{
				m_stream.WriteBoolean(true);
				m_stream.WriteString(s_noticeId);
			}
			else
			{
				m_stream.WriteBoolean(false);
			}
		}

		public override short GetMessageType()
		{
			return JoinAllianceMessage.MESSAGE_TYPE;
		}

		public override int GetServiceNodeType()
		{
			return 10;
		}

		public override void Destruct()
		{
			base.Destruct();

			m_allianceId = null;
			m_currentAllianceId = null;
			s_noticeId = null;
		}

		public LogicLong RemoveAllianceId()
		{
			LogicLong tmp = m_allianceId;
			m_allianceId = null;
			return tmp;
		}

		public void SetAllianceId(LogicLong value)
		{
			m_allianceId = value;
		}

		public LogicLong RemoveCurrentAllianceId()
		{
			LogicLong tmp = m_currentAllianceId;
			m_currentAllianceId = null;
			return tmp;
		}

		public void SetCurrentAllianceId(LogicLong value)
		{
			m_currentAllianceId = value;
		}

		public string GetNoticeId()
		{
			return s_noticeId;
		}

		public void SetNoticeId(string value)
		{
			s_noticeId = value;
		}
	}
}