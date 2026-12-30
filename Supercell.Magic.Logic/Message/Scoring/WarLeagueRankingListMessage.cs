using Supercell.Magic.Titan.Message;
using Supercell.Magic.Titan.Util;

namespace Supercell.Magic.Logic.Message.Scoring
{
	/// <summary>Game.i64 encode at 0x100de3170.</summary>
	public sealed class WarLeagueRankingListMessage : PiranhaMessage
	{
		public const int MESSAGE_TYPE = 24482;

		private LogicArrayList<WarLeagueScoringEntry> m_warLeagueRankingList;
		private int m_value152;
		private int m_tournamentYear;
		private int m_tournamentMonth;

		public WarLeagueRankingListMessage() : base(0)
		{
		}

		public override void Decode()
		{
			base.Decode();
			int warLeagueRankingListCount = m_stream.ReadInt();
			m_warLeagueRankingList = warLeagueRankingListCount < 0 ? null : new LogicArrayList<WarLeagueScoringEntry>();
			for (int i = 0; i < warLeagueRankingListCount; i++)
			{
				WarLeagueScoringEntry entry = new WarLeagueScoringEntry();
				entry.Decode(m_stream);
				m_warLeagueRankingList.Add(entry);
			}
			m_value152 = m_stream.ReadInt();
			m_tournamentYear = m_stream.ReadInt();
			m_tournamentMonth = m_stream.ReadInt();
		}

		public override void Encode()
		{
			base.Encode();
			int warLeagueRankingListCount = m_warLeagueRankingList?.Size() ?? -1;
			m_stream.WriteInt(warLeagueRankingListCount);
			for (int i = 0; i < warLeagueRankingListCount; i++)
				m_warLeagueRankingList[i].Encode(m_stream);
			m_stream.WriteInt(m_value152);
			m_stream.WriteInt(m_tournamentYear);
			m_stream.WriteInt(m_tournamentMonth);
		}

		public override short GetMessageType() => MESSAGE_TYPE;

		public override int GetServiceNodeType() => 49;

		public override void Destruct()
		{
			base.Destruct();
			m_warLeagueRankingList = null;
			m_value152 = 0;
			m_tournamentYear = 0;
			m_tournamentMonth = 0;
		}

		public LogicArrayList<WarLeagueScoringEntry> GetWarLeagueRankingList() => m_warLeagueRankingList;

		public void SetWarLeagueRankingList(LogicArrayList<WarLeagueScoringEntry> value) => m_warLeagueRankingList = value;

		public void AddWarLeagueScoringEntry(WarLeagueScoringEntry value)
		{
			m_warLeagueRankingList ??= new LogicArrayList<WarLeagueScoringEntry>();
			m_warLeagueRankingList.Add(value);
		}

		public LogicArrayList<WarLeagueScoringEntry> RemoveWarLeagueRankingList()
		{
			LogicArrayList<WarLeagueScoringEntry> value = m_warLeagueRankingList;
			m_warLeagueRankingList = null;
			return value;
		}

		public int GetValue152() => m_value152;

		public void SetValue152(int value) => m_value152 = value;

		public int GetTournamentYear() => m_tournamentYear;

		public void SetTournamentYear(int value) => m_tournamentYear = value;

		public int GetTournamentMonth() => m_tournamentMonth;

		public void SetTournamentMonth(int value) => m_tournamentMonth = value;
	}
}