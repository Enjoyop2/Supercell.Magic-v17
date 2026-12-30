using Supercell.Magic.Logic.Message.Alliance;
using Supercell.Magic.Titan.Message;
using Supercell.Magic.Titan.Util;

namespace Supercell.Magic.Logic.Message.Avatar
{
	public class AllianceBookmarksFullDataMessage : PiranhaMessage
	{
		public const int MESSAGE_TYPE = 29377;

		private LogicArrayList<AllianceHeaderEntry> m_bookmarks;

		public AllianceBookmarksFullDataMessage() : this(0)
		{
			// AllianceBookmarksFullDataMessage.
		}

		public AllianceBookmarksFullDataMessage(short messageVersion) : base(messageVersion)
		{
			// AllianceBookmarksFullDataMessage.
		}

		public override void Decode()
		{
			base.Decode();

			int count = m_stream.ReadInt();

			if (count > -1)
			{
				m_bookmarks = new LogicArrayList<AllianceHeaderEntry>(count);

				for (int i = 0; i < count; i++)
				{
					AllianceHeaderEntry allianceHeaderEntry = new AllianceHeaderEntry();
					allianceHeaderEntry.Decode(m_stream);
					m_bookmarks.Add(allianceHeaderEntry);
				}
			}
		}

		public override void Encode()
		{
			base.Encode();

			if (m_bookmarks != null)
			{
				m_stream.WriteInt(m_bookmarks.Size());

				for (int i = 0; i < m_bookmarks.Size(); i++)
				{
					m_bookmarks[i].Encode(m_stream);
				}
			}
			else
			{
				m_stream.WriteInt(-1);
			}
		}

		public override short GetMessageType()
		{
			return AllianceBookmarksFullDataMessage.MESSAGE_TYPE;
		}

		public override int GetServiceNodeType()
		{
			return 9;
		}

		public override void Destruct()
		{
			base.Destruct();

			m_bookmarks = null;
		}

		public LogicArrayList<AllianceHeaderEntry> RemoveBookmarks()
		{
			LogicArrayList<AllianceHeaderEntry> tmp = m_bookmarks;
			m_bookmarks = null;
			return tmp;
		}

		public void SetBookmarks(LogicArrayList<AllianceHeaderEntry> value)
		{
			m_bookmarks = value;
		}
	}
}