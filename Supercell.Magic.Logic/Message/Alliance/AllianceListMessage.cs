using Supercell.Magic.Titan.Math;
using Supercell.Magic.Titan.Message;
using Supercell.Magic.Titan.Util;

namespace Supercell.Magic.Logic.Message.Alliance
{
	public class AllianceListMessage : PiranhaMessage
	{
		public const int MESSAGE_TYPE = 29511;

		private string m_searchString;
		private LogicArrayList<AllianceHeaderEntry> m_alliances;
		private LogicArrayList<LogicLong> m_friendsAllianceIds;

		public AllianceListMessage() : this(0)
		{
			// AllianceListMessage.
		}

		public AllianceListMessage(short messageVersion) : base(messageVersion)
		{
			// AllianceListMessage.
		}

		public override void Decode()
		{
			base.Decode();

			m_searchString = m_stream.ReadString(900000);

			int count = m_stream.ReadInt();

			if (count > -1 && count <= 10000)
			{
				m_alliances = new LogicArrayList<AllianceHeaderEntry>(count);

				for (int i = 0; i < count; i++)
				{
					AllianceHeaderEntry allianceHeaderEntry = new AllianceHeaderEntry();
					allianceHeaderEntry.Decode(m_stream);
					m_alliances.Add(allianceHeaderEntry);
				}
			}

			int count2 = m_stream.ReadInt();

			if (count2 > -1)
			{
				m_friendsAllianceIds = new LogicArrayList<LogicLong>(count2);

				for (int i = 0; i < count2; i++)
				{
					m_friendsAllianceIds.Add(m_stream.ReadLong());
				}
			}
		}

		public override void Encode()
		{
			base.Encode();

			m_stream.WriteString(m_searchString);

			if (m_alliances != null)
			{
				m_stream.WriteInt(m_alliances.Size());

				for (int i = 0; i < m_alliances.Size(); i++)
				{
					m_alliances[i].Encode(m_stream);
				}
			}
			else
			{
				m_stream.WriteInt(-1);
			}

			if (m_friendsAllianceIds != null)
			{
				m_stream.WriteInt(m_friendsAllianceIds.Size());

				for (int i = 0; i < m_friendsAllianceIds.Size(); i++)
				{
					m_stream.WriteLong(m_friendsAllianceIds[i]);
				}
			}
			else
			{
				m_stream.WriteInt(-1);
			}
		}

		public override short GetMessageType()
		{
			return AllianceListMessage.MESSAGE_TYPE;
		}

		public override int GetServiceNodeType()
		{
			return 11;
		}

		public override void Destruct()
		{
			base.Destruct();

			m_searchString = null;
			m_alliances = null;
			m_friendsAllianceIds = null;
		}

		public string RemoveSearchString()
		{
			string tmp = m_searchString;
			m_searchString = null;
			return tmp;
		}

		public void SetSearchString(string value)
		{
			m_searchString = value;
		}

		public LogicArrayList<AllianceHeaderEntry> RemoveAlliances()
		{
			LogicArrayList<AllianceHeaderEntry> tmp = m_alliances;
			m_alliances = null;
			return tmp;
		}

		public void SetAlliances(LogicArrayList<AllianceHeaderEntry> value)
		{
			m_alliances = value;
		}

		public LogicArrayList<LogicLong> GetFriendsAllianceIds()
		{
			return m_friendsAllianceIds;
		}

		public void SetFriendsAllianceIds(LogicArrayList<LogicLong> value)
		{
			m_friendsAllianceIds = value;
		}
	}
}