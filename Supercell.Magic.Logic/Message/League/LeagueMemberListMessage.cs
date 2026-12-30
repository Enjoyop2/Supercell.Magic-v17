using Supercell.Magic.Titan.Message;
using Supercell.Magic.Titan.Util;

namespace Supercell.Magic.Logic.Message.League
{
	public class LeagueMemberListMessage : PiranhaMessage
	{
		public const int MESSAGE_TYPE = 23805;

		private int i_nextEndTimeSeconds;
		private LogicArrayList<LeagueMemberEntry> m_leagueMemberList;

		public LeagueMemberListMessage() : this(0)
		{
			// LeagueMemberListMessage.
		}

		public LeagueMemberListMessage(short messageVersion) : base(messageVersion)
		{
			// LeagueMemberListMessage.
		}

		public override void Decode()
		{
			base.Decode();

			i_nextEndTimeSeconds = m_stream.ReadInt();

			int count = m_stream.ReadInt();

			if (count > -1)
			{
				m_leagueMemberList = new LogicArrayList<LeagueMemberEntry>(count);

				for (int i = 0; i < count; i++)
				{
					LeagueMemberEntry leagueMemberEntry = new LeagueMemberEntry();
					leagueMemberEntry.Decode(m_stream);
					m_leagueMemberList.Add(leagueMemberEntry);
				}
			}
		}

		public override void Encode()
		{
			base.Encode();

			m_stream.WriteInt(i_nextEndTimeSeconds);

			if (m_leagueMemberList != null)
			{
				m_stream.WriteInt(m_leagueMemberList.Size());

				for (int i = 0; i < m_leagueMemberList.Size(); i++)
				{
					m_leagueMemberList[i].Encode(m_stream);
				}
			}
			else
			{
				m_stream.WriteInt(-1);
			}
		}

		public override short GetMessageType()
		{
			return LeagueMemberListMessage.MESSAGE_TYPE;
		}

		public override int GetServiceNodeType()
		{
			return 13;
		}

		public override void Destruct()
		{
			base.Destruct();

			i_nextEndTimeSeconds = 0;
			m_leagueMemberList = null;
		}

		public int GetNextEndTimeSeconds()
		{
			return i_nextEndTimeSeconds;
		}

		public void SetNextEndTimeSeconds(int value)
		{
			i_nextEndTimeSeconds = value;
		}

		public LogicArrayList<LeagueMemberEntry> RemoveLeagueMemberList()
		{
			LogicArrayList<LeagueMemberEntry> tmp = m_leagueMemberList;
			m_leagueMemberList = null;
			return tmp;
		}

		public void SetLeagueMemberList(LogicArrayList<LeagueMemberEntry> value)
		{
			m_leagueMemberList = value;
		}
	}
}