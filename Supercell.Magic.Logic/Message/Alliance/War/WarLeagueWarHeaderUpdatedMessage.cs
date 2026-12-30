using Supercell.Magic.Titan.Debug;
using Supercell.Magic.Titan.Message;
using Supercell.Magic.Titan.Util;

namespace Supercell.Magic.Logic.Message.Alliance.War
{
	/// <summary>Game.i64 encode at 0x100ce18f4.</summary>
	public sealed class WarLeagueWarHeaderUpdatedMessage : PiranhaMessage
	{
		public const int MESSAGE_TYPE = 29026;

		private WarLeagueHeaderData m_warLeagueHeaderData;
		private LogicArrayList<WarLeagueAllianceEntry> m_updatedWarLeagueAllianceEntries;

		public WarLeagueWarHeaderUpdatedMessage() : base(0)
		{
		}

		public override void Decode()
		{
			base.Decode();
			m_warLeagueHeaderData = new WarLeagueHeaderData();
			m_warLeagueHeaderData.Decode(m_stream);
			int updatedWarLeagueAllianceEntriesCount = m_stream.ReadVInt();
			// Game.i64 0x100ce1988 checks for overflow despite the reversed wording in the error.
			if (updatedWarLeagueAllianceEntriesCount >= 0 && updatedWarLeagueAllianceEntriesCount > m_warLeagueHeaderData.GetWarBracketSize())
				Debugger.Error("Number of alliances cannot be smaller than war league bracket size");
			m_updatedWarLeagueAllianceEntries = updatedWarLeagueAllianceEntriesCount < 0 ? null : new LogicArrayList<WarLeagueAllianceEntry>();
			for (int i = 0; i < updatedWarLeagueAllianceEntriesCount; i++)
			{
				WarLeagueAllianceEntry entry = new WarLeagueAllianceEntry();
				entry.Decode(m_stream);
				m_updatedWarLeagueAllianceEntries.Add(entry);
			}
		}

		public override void Encode()
		{
			base.Encode();
			m_warLeagueHeaderData.Encode(m_stream);
			int updatedWarLeagueAllianceEntriesCount = m_updatedWarLeagueAllianceEntries?.Size() ?? -1;
			m_stream.WriteVInt(updatedWarLeagueAllianceEntriesCount);
			for (int i = 0; i < updatedWarLeagueAllianceEntriesCount; i++)
				m_updatedWarLeagueAllianceEntries[i].Encode(m_stream);
		}

		public override short GetMessageType() => MESSAGE_TYPE;

		public override int GetServiceNodeType() => 45;

		public override void Destruct()
		{
			base.Destruct();
			m_warLeagueHeaderData = null;
			m_updatedWarLeagueAllianceEntries = null;
		}

		public WarLeagueHeaderData GetWarLeagueHeaderData() => m_warLeagueHeaderData;

		public void SetWarLeagueHeaderData(WarLeagueHeaderData value) => m_warLeagueHeaderData = value;

		public WarLeagueHeaderData RemoveWarLeagueHeaderData()
		{
			WarLeagueHeaderData value = m_warLeagueHeaderData;
			m_warLeagueHeaderData = null;
			return value;
		}

		public LogicArrayList<WarLeagueAllianceEntry> GetUpdatedWarLeagueAllianceEntries() => m_updatedWarLeagueAllianceEntries;

		public void SetUpdatedWarLeagueAllianceEntries(LogicArrayList<WarLeagueAllianceEntry> value) => m_updatedWarLeagueAllianceEntries = value;

		public void AddWarLeagueAllianceEntry(WarLeagueAllianceEntry value)
		{
			m_updatedWarLeagueAllianceEntries ??= new LogicArrayList<WarLeagueAllianceEntry>();
			m_updatedWarLeagueAllianceEntries.Add(value);
		}

		public LogicArrayList<WarLeagueAllianceEntry> RemoveUpdatedWarLeagueAllianceEntries()
		{
			LogicArrayList<WarLeagueAllianceEntry> value = m_updatedWarLeagueAllianceEntries;
			m_updatedWarLeagueAllianceEntries = null;
			return value;
		}
	}
}