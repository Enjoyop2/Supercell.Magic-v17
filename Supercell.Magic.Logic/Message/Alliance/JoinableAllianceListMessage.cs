using Supercell.Magic.Titan.Math;
using Supercell.Magic.Titan.Message;
using Supercell.Magic.Titan.Util;

namespace Supercell.Magic.Logic.Message.Alliance
{
	public class JoinableAllianceListMessage : PiranhaMessage
	{
		public const int MESSAGE_TYPE = 23429;

		private LogicArrayList<AllianceHeaderEntry> m_joinableAlliances;
		private LogicArrayList<LogicLong> m_friendsAllianceIds;

		public JoinableAllianceListMessage() : this(0)
		{
			// JoinableAllianceListMessage.
		}

		public JoinableAllianceListMessage(short messageVersion) : base(messageVersion)
		{
			// JoinableAllianceListMessage.
		}

		public override void Decode()
		{
			base.Decode();

			int count = m_stream.ReadInt();

			if (count > -1)
			{
				m_joinableAlliances = new LogicArrayList<AllianceHeaderEntry>(count);

				for (int i = 0; i < count; i++)
				{
					AllianceHeaderEntry allianceHeaderEntry = new AllianceHeaderEntry();
					allianceHeaderEntry.Decode(m_stream);
					m_joinableAlliances.Add(allianceHeaderEntry);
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

			if (m_joinableAlliances != null)
			{
				m_stream.WriteInt(m_joinableAlliances.Size());

				for (int i = 0; i < m_joinableAlliances.Size(); i++)
				{
					m_joinableAlliances[i].Encode(m_stream);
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
			return JoinableAllianceListMessage.MESSAGE_TYPE;
		}

		public override int GetServiceNodeType()
		{
			return 11;
		}

		public override void Destruct()
		{
			base.Destruct();

			m_joinableAlliances = null;
			m_friendsAllianceIds = null;
		}

		public LogicArrayList<AllianceHeaderEntry> RemoveJoinableAlliances()
		{
			LogicArrayList<AllianceHeaderEntry> tmp = m_joinableAlliances;
			m_joinableAlliances = null;
			return tmp;
		}

		public void SetJoinableAlliances(LogicArrayList<AllianceHeaderEntry> value)
		{
			m_joinableAlliances = value;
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