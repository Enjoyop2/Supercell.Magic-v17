using Supercell.Magic.Titan.Debug;
using Supercell.Magic.Titan.Math;
using Supercell.Magic.Titan.Message;
using Supercell.Magic.Titan.Util;

namespace Supercell.Magic.Logic.Message.Alliance.War
{
	public class AllianceWarHistoryMessage : PiranhaMessage
	{
		public const int MESSAGE_TYPE = 29023;

		private LogicArrayList<AllianceWarResultEntry> m_allianceWarHistoryList;
		private LogicLong m_allianceId;
		private bool m_ownAlliance;

		public AllianceWarHistoryMessage() : this(0)
		{
			// AllianceWarHistoryMessage.
		}

		public AllianceWarHistoryMessage(short messageVersion) : base(messageVersion)
		{
			// AllianceWarHistoryMessage.
		}

		public override void Decode()
		{
			base.Decode();

			int count = m_stream.ReadInt();

			if (count >= 1000)
			{
				Debugger.Error("Too many entries for alliance war history message");
			}

			m_allianceWarHistoryList = null;

			if (count > -1)
			{
				m_allianceWarHistoryList = new LogicArrayList<AllianceWarResultEntry>(count);

				for (int i = 0; i < count; i++)
				{
					AllianceWarResultEntry allianceWarResultEntry = new AllianceWarResultEntry();
					allianceWarResultEntry.Decode(m_stream);
					m_allianceWarHistoryList.Add(allianceWarResultEntry);
				}
			}

			m_allianceId = m_stream.ReadLong();
			m_ownAlliance = m_stream.ReadBoolean();
		}

		public override void Encode()
		{
			base.Encode();

			if (m_allianceWarHistoryList != null)
			{
				m_stream.WriteInt(m_allianceWarHistoryList.Size());

				for (int i = 0; i < m_allianceWarHistoryList.Size(); i++)
				{
					m_allianceWarHistoryList[i].Encode(m_stream);
				}
			}
			else
			{
				m_stream.WriteInt(-1);
			}

			m_stream.WriteLong(m_allianceId);
			m_stream.WriteBoolean(m_ownAlliance);
		}

		public override short GetMessageType()
		{
			return AllianceWarHistoryMessage.MESSAGE_TYPE;
		}

		public override int GetServiceNodeType()
		{
			return 11;
		}

		public override void Destruct()
		{
			base.Destruct();

			m_allianceWarHistoryList = null;
			m_allianceId = null;
			m_ownAlliance = false;
		}

		public LogicArrayList<AllianceWarResultEntry> RemoveAllianceWarHistoryList()
		{
			LogicArrayList<AllianceWarResultEntry> tmp = m_allianceWarHistoryList;
			m_allianceWarHistoryList = null;
			return tmp;
		}

		public void SetAllianceWarHistoryList(LogicArrayList<AllianceWarResultEntry> value)
		{
			m_allianceWarHistoryList = value;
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

		public bool IsOwnAlliance()
		{
			return m_ownAlliance;
		}

		public void SetOwnAlliance(bool value)
		{
			m_ownAlliance = value;
		}
	}
}