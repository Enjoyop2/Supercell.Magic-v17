using Supercell.Magic.Titan.Message;
using Supercell.Magic.Titan.Util;

namespace Supercell.Magic.Logic.Message.Scoring
{
	/// <summary>Game.i64 encode at 0x100de3170.</summary>
	public sealed class WarLeagueRankingListMessage : PiranhaMessage
	{
		public const int MESSAGE_TYPE = 24482;

		private LogicArrayList<WarLeagueScoringEntry> m_warLeagueRankingList;
		private int i_value152;
		private int i_tournamentYear;
		private int i_tournamentMonth;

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
			i_value152 = m_stream.ReadInt();
			i_tournamentYear = m_stream.ReadInt();
			i_tournamentMonth = m_stream.ReadInt();
		}

		public override void Encode()
		{
			base.Encode();
			int warLeagueRankingListCount = m_warLeagueRankingList?.Size() ?? -1;
			m_stream.WriteInt(warLeagueRankingListCount);
			for (int i = 0; i < warLeagueRankingListCount; i++)
				m_warLeagueRankingList[i].Encode(m_stream);
			m_stream.WriteInt(i_value152);
			m_stream.WriteInt(i_tournamentYear);
			m_stream.WriteInt(i_tournamentMonth);
		}

		public override short GetMessageType() => MESSAGE_TYPE;

		public override int GetServiceNodeType() => 49;

		public override void Destruct()
		{
			base.Destruct();
			m_warLeagueRankingList = null;
			i_value152 = 0;
			i_tournamentYear = 0;
			i_tournamentMonth = 0;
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

		public int GetValue152() => i_value152;

		public void SetValue152(int value) => i_value152 = value;

		public int GetTournamentYear() => i_tournamentYear;

		public void SetTournamentYear(int value) => i_tournamentYear = value;

		public int GetTournamentMonth() => i_tournamentMonth;

		public void SetTournamentMonth(int value) => i_tournamentMonth = value;
	}
}