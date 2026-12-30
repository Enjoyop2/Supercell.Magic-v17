using Supercell.Magic.Titan.Message;
using Supercell.Magic.Titan.Util;

namespace Supercell.Magic.Logic.Message.Alliance.War
{
	/// <summary>Game.i64 encode at 0x100cdac90.</summary>
	public sealed class WarLeagueDataMessage : PiranhaMessage
	{
		public const int MESSAGE_TYPE = 29024;

		private WarLeagueHeaderData m_warLeagueHeaderData;
		private LogicArrayList<WarLeagueAllianceEntry> m_warLeagueAllianceEntryList;
		private LogicArrayList<WarLeagueWarEntry> m_warLeagueWarEntryList;

		public WarLeagueDataMessage() : base(0)
		{
		}

		public override void Decode()
		{
			base.Decode();
			m_warLeagueHeaderData = new WarLeagueHeaderData();
			m_warLeagueHeaderData.Decode(m_stream);
			int warLeagueAllianceEntryListCount = m_stream.ReadInt();
			m_warLeagueAllianceEntryList = new LogicArrayList<WarLeagueAllianceEntry>();
			for (int i = 0; i < warLeagueAllianceEntryListCount; i++)
			{
				WarLeagueAllianceEntry entry = new WarLeagueAllianceEntry();
				entry.Decode(m_stream);
				m_warLeagueAllianceEntryList.Add(entry);
			}
			int warLeagueWarEntryListCount = m_stream.ReadInt();
			m_warLeagueWarEntryList = new LogicArrayList<WarLeagueWarEntry>();
			for (int i = 0; i < warLeagueWarEntryListCount; i++)
			{
				WarLeagueWarEntry entry = new WarLeagueWarEntry();
				entry.Decode(m_stream);
				m_warLeagueWarEntryList.Add(entry);
			}
		}

		public override void Encode()
		{
			base.Encode();
			m_warLeagueHeaderData.Encode(m_stream);
			int warLeagueAllianceEntryListCount = m_warLeagueAllianceEntryList.Size();
			m_stream.WriteInt(warLeagueAllianceEntryListCount);
			for (int i = 0; i < warLeagueAllianceEntryListCount; i++)
				m_warLeagueAllianceEntryList[i].Encode(m_stream);
			int warLeagueWarEntryListCount = m_warLeagueWarEntryList.Size();
			m_stream.WriteInt(warLeagueWarEntryListCount);
			for (int i = 0; i < warLeagueWarEntryListCount; i++)
				m_warLeagueWarEntryList[i].Encode(m_stream);
		}

		public override short GetMessageType() => MESSAGE_TYPE;

		public override int GetServiceNodeType() => 45;

		public override void Destruct()
		{
			base.Destruct();
			m_warLeagueHeaderData = null;
			m_warLeagueAllianceEntryList = null;
			m_warLeagueWarEntryList = null;
		}

		public WarLeagueHeaderData GetWarLeagueHeaderData() => m_warLeagueHeaderData;

		public void SetWarLeagueHeaderData(WarLeagueHeaderData value) => m_warLeagueHeaderData = value;

		public WarLeagueHeaderData RemoveWarLeagueHeaderData()
		{
			WarLeagueHeaderData value = m_warLeagueHeaderData;
			m_warLeagueHeaderData = null;
			return value;
		}

		public LogicArrayList<WarLeagueAllianceEntry> GetWarLeagueAllianceEntryList() => m_warLeagueAllianceEntryList;

		public void SetWarLeagueAllianceEntryList(LogicArrayList<WarLeagueAllianceEntry> value) => m_warLeagueAllianceEntryList = value;

		public void AddWarLeagueAllianceEntry(WarLeagueAllianceEntry value)
		{
			m_warLeagueAllianceEntryList ??= new LogicArrayList<WarLeagueAllianceEntry>();
			m_warLeagueAllianceEntryList.Add(value);
		}

		public LogicArrayList<WarLeagueAllianceEntry> RemoveWarLeagueAllianceEntryList()
		{
			LogicArrayList<WarLeagueAllianceEntry> value = m_warLeagueAllianceEntryList;
			m_warLeagueAllianceEntryList = null;
			return value;
		}

		public LogicArrayList<WarLeagueWarEntry> GetWarLeagueWarEntryList() => m_warLeagueWarEntryList;

		public void SetWarLeagueWarEntryList(LogicArrayList<WarLeagueWarEntry> value) => m_warLeagueWarEntryList = value;

		public void AddWarLeagueWarEntry(WarLeagueWarEntry value)
		{
			m_warLeagueWarEntryList ??= new LogicArrayList<WarLeagueWarEntry>();
			m_warLeagueWarEntryList.Add(value);
		}

		public LogicArrayList<WarLeagueWarEntry> RemoveWarLeagueWarEntryList()
		{
			LogicArrayList<WarLeagueWarEntry> value = m_warLeagueWarEntryList;
			m_warLeagueWarEntryList = null;
			return value;
		}
	}
}