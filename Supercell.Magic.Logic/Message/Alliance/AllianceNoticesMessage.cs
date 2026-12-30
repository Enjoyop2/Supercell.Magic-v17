using Supercell.Magic.Titan.Message;
using Supercell.Magic.Titan.Util;

namespace Supercell.Magic.Logic.Message.Alliance
{
	// v17.360.13 0x100CB753C / 0x100CB7600
	public sealed class AllianceNoticesMessage : PiranhaMessage
	{
		public const int MESSAGE_TYPE = 23193;

		private LogicArrayList<AllianceNotice> m_notices;

		public AllianceNoticesMessage() : this(0) { }
		public AllianceNoticesMessage(short messageVersion) : base(messageVersion) { }

		public override void Decode()
		{
			base.Decode();
			m_notices = null;
			if (!m_stream.ReadBoolean())
				return;

			int count = m_stream.ReadVInt();
			m_notices = new LogicArrayList<AllianceNotice>();
			for (int i = 0; i < count; i++)
			{
				AllianceNotice notice = null;
				if (m_stream.ReadBoolean())
				{
					notice = new AllianceNotice();
					notice.Decode(m_stream);
				}
				m_notices.Add(notice);
			}
		}

		public override void Encode()
		{
			base.Encode();
			m_stream.WriteBoolean(m_notices != null);
			if (m_notices == null)
				return;

			m_stream.WriteVInt(m_notices.Size());
			for (int i = 0; i < m_notices.Size(); i++)
			{
				AllianceNotice notice = m_notices[i];
				m_stream.WriteBoolean(notice != null);
				notice?.Encode(m_stream);
			}
		}

		public override short GetMessageType() => MESSAGE_TYPE;
		public override int GetServiceNodeType() => 9;

		public override void Destruct()
		{
			base.Destruct();
			m_notices = null;
		}

		public LogicArrayList<AllianceNotice> GetNotices() => m_notices;
		public void SetNotices(LogicArrayList<AllianceNotice> value) => m_notices = value;

		public LogicArrayList<AllianceNotice> RemoveNotices()
		{
			LogicArrayList<AllianceNotice> notices = m_notices;
			m_notices = null;
			return notices;
		}
	}
}