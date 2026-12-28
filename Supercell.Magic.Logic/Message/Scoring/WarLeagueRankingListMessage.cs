namespace Supercell.Magic.Logic.Message.Scoring
{
    using Supercell.Magic.Titan.Message;
    using Supercell.Magic.Titan.Util;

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
            int warLeagueRankingListCount = this.m_stream.ReadInt();
            this.m_warLeagueRankingList = warLeagueRankingListCount < 0 ? null : new LogicArrayList<WarLeagueScoringEntry>();
            for (int i = 0; i < warLeagueRankingListCount; i++)
            {
                WarLeagueScoringEntry entry = new WarLeagueScoringEntry();
                entry.Decode(this.m_stream);
                this.m_warLeagueRankingList.Add(entry);
            }
            this.m_value152 = this.m_stream.ReadInt();
            this.m_tournamentYear = this.m_stream.ReadInt();
            this.m_tournamentMonth = this.m_stream.ReadInt();
        }

        public override void Encode()
        {
            base.Encode();
            int warLeagueRankingListCount = this.m_warLeagueRankingList?.Size() ?? -1;
            this.m_stream.WriteInt(warLeagueRankingListCount);
            for (int i = 0; i < warLeagueRankingListCount; i++)
                this.m_warLeagueRankingList[i].Encode(this.m_stream);
            this.m_stream.WriteInt(this.m_value152);
            this.m_stream.WriteInt(this.m_tournamentYear);
            this.m_stream.WriteInt(this.m_tournamentMonth);
        }

        public override short GetMessageType() => MESSAGE_TYPE;

        public override int GetServiceNodeType() => 49;

        public override void Destruct()
        {
            base.Destruct();
            this.m_warLeagueRankingList = null;
            this.m_value152 = 0;
            this.m_tournamentYear = 0;
            this.m_tournamentMonth = 0;
        }

        public LogicArrayList<WarLeagueScoringEntry> GetWarLeagueRankingList() => this.m_warLeagueRankingList;

        public void SetWarLeagueRankingList(LogicArrayList<WarLeagueScoringEntry> value) => this.m_warLeagueRankingList = value;

        public void AddWarLeagueScoringEntry(WarLeagueScoringEntry value)
        {
            this.m_warLeagueRankingList ??= new LogicArrayList<WarLeagueScoringEntry>();
            this.m_warLeagueRankingList.Add(value);
        }

        public LogicArrayList<WarLeagueScoringEntry> RemoveWarLeagueRankingList()
        {
            LogicArrayList<WarLeagueScoringEntry> value = this.m_warLeagueRankingList;
            this.m_warLeagueRankingList = null;
            return value;
        }

        public int GetValue152() => this.m_value152;

        public void SetValue152(int value) => this.m_value152 = value;

        public int GetTournamentYear() => this.m_tournamentYear;

        public void SetTournamentYear(int value) => this.m_tournamentYear = value;

        public int GetTournamentMonth() => this.m_tournamentMonth;

        public void SetTournamentMonth(int value) => this.m_tournamentMonth = value;
    }
}
