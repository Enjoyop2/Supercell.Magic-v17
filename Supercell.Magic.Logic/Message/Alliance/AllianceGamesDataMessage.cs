using Supercell.Magic.Logic.Avatar;
using Supercell.Magic.Titan.Debug;
using Supercell.Magic.Titan.Message;
using Supercell.Magic.Titan.Util;

namespace Supercell.Magic.Logic.Message.Alliance
{
	/// <summary>Game.i64 encode at 0x100c2728c.</summary>
	public sealed class AllianceGamesDataMessage : PiranhaMessage
	{
		public const int MESSAGE_TYPE = 25751;

		private LogicArrayList<AllianceGamesTaskEntry> m_allianceGamesTaskList;

		public AllianceGamesDataMessage() : base(0)
		{
		}

		public override void Decode()
		{
			base.Decode();
			if (m_stream.ReadBoolean())
			{
				int allianceGamesTaskListCount = m_stream.ReadInt();
				if (allianceGamesTaskListCount >= 5000)
					Debugger.Error("Too many entries for alliance games data");
				m_allianceGamesTaskList = new LogicArrayList<AllianceGamesTaskEntry>();
				for (int i = 0; i < allianceGamesTaskListCount; i++)
				{
					AllianceGamesTaskEntry entry = new AllianceGamesTaskEntry();
					entry.Decode(m_stream);
					m_allianceGamesTaskList.Add(entry);
				}
			}
			else
			{
				m_allianceGamesTaskList = null;
			}
		}

		public override void Encode()
		{
			base.Encode();
			m_stream.WriteBoolean(m_allianceGamesTaskList != null);
			if (m_allianceGamesTaskList != null)
			{
				int allianceGamesTaskListCount = m_allianceGamesTaskList.Size();
				m_stream.WriteInt(allianceGamesTaskListCount);
				for (int i = 0; i < allianceGamesTaskListCount; i++)
					m_allianceGamesTaskList[i].Encode(m_stream);
			}
		}

		public override short GetMessageType() => MESSAGE_TYPE;

		public override int GetServiceNodeType() => 11;

		public override void Destruct()
		{
			base.Destruct();
			m_allianceGamesTaskList = null;
		}

		public LogicArrayList<AllianceGamesTaskEntry> GetAllianceGamesTaskList() => m_allianceGamesTaskList;

		public void SetAllianceGamesTaskList(LogicArrayList<AllianceGamesTaskEntry> value) => m_allianceGamesTaskList = value;

		public void AddAllianceGamesTaskEntry(AllianceGamesTaskEntry value)
		{
			m_allianceGamesTaskList ??= new LogicArrayList<AllianceGamesTaskEntry>();
			m_allianceGamesTaskList.Add(value);
		}

		public LogicArrayList<AllianceGamesTaskEntry> RemoveAllianceGamesTaskList()
		{
			LogicArrayList<AllianceGamesTaskEntry> value = m_allianceGamesTaskList;
			m_allianceGamesTaskList = null;
			return value;
		}
	}
}