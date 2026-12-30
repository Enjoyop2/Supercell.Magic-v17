using Supercell.Magic.Logic.Message.Scoring;
using Supercell.Magic.Titan.Message;
using Supercell.Magic.Titan.Util;

namespace Supercell.Magic.Logic.Message.Alliance
{
	/// <summary>Game.i64 encode at 0x100c2848c.</summary>
	public sealed class AllianceGamesResultsMessage : PiranhaMessage
	{
		public const int MESSAGE_TYPE = 29500;

		private int m_eventId;
		private int m_value156;
		private int m_resultCode;
		private LogicArrayList<RankingEntry> m_resultsList;

		public AllianceGamesResultsMessage() : base(0)
		{
		}

		public override void Decode()
		{
			base.Decode();
			m_eventId = m_stream.ReadInt();
			m_value156 = m_stream.ReadInt();
			m_resultCode = m_stream.ReadInt();
			int resultsListCount = m_stream.ReadInt();
			m_resultsList = new LogicArrayList<RankingEntry>();
			for (int i = 0; i < resultsListCount; i++)
			{
				RankingEntry entry = new RankingEntry();
				entry.Decode(m_stream);
				m_resultsList.Add(entry);
			}
		}

		public override void Encode()
		{
			base.Encode();
			m_stream.WriteInt(m_eventId);
			m_stream.WriteInt(m_value156);
			m_stream.WriteInt(m_resultCode);
			int resultsListCount = m_resultsList.Size();
			m_stream.WriteInt(resultsListCount);
			for (int i = 0; i < resultsListCount; i++)
				m_resultsList[i].Encode(m_stream);
		}

		public override short GetMessageType() => MESSAGE_TYPE;

		public override int GetServiceNodeType() => 11;

		public override void Destruct()
		{
			base.Destruct();
			m_eventId = 0;
			m_value156 = 0;
			m_resultCode = 0;
			m_resultsList = null;
		}

		public int GetEventId() => m_eventId;

		public void SetEventId(int value) => m_eventId = value;

		public int GetValue156() => m_value156;

		public void SetValue156(int value) => m_value156 = value;

		public int GetResultCode() => m_resultCode;

		public void SetResultCode(int value) => m_resultCode = value;

		public LogicArrayList<RankingEntry> GetResultsList() => m_resultsList;

		public void SetResultsList(LogicArrayList<RankingEntry> value) => m_resultsList = value;

		public void AddRankingEntry(RankingEntry value)
		{
			m_resultsList ??= new LogicArrayList<RankingEntry>();
			m_resultsList.Add(value);
		}

		public LogicArrayList<RankingEntry> RemoveResultsList()
		{
			LogicArrayList<RankingEntry> value = m_resultsList;
			m_resultsList = null;
			return value;
		}
	}
}