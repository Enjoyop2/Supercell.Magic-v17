namespace Supercell.Magic.Logic.Message.Alliance
{
    using Supercell.Magic.Logic.Message.Scoring;
    using Supercell.Magic.Titan.Message;
    using Supercell.Magic.Titan.Util;

    public sealed class AllianceGamesResultsMessage : PiranhaMessage
    {
        public const int MESSAGE_TYPE = 29500;

        private int m_eventId;
        private int m_allianceScore;
        private int m_resultCode;
        private LogicArrayList<RankingEntry> m_resultsList;

        public AllianceGamesResultsMessage() : base(0)
        {
        }

        public override void Decode()
        {
            base.Decode();
            this.m_eventId = this.m_stream.ReadInt();
            this.m_allianceScore = this.m_stream.ReadInt();
            this.m_resultCode = this.m_stream.ReadInt();
            int resultsListCount = this.m_stream.ReadInt();
            this.m_resultsList = new LogicArrayList<RankingEntry>();
            for (int i = 0; i < resultsListCount; i++)
            {
                RankingEntry entry = new AllianceGamesRankingEntry();
                entry.Decode(this.m_stream);
                this.m_resultsList.Add(entry);
            }
        }

        public override void Encode()
        {
            base.Encode();
            this.m_stream.WriteInt(this.m_eventId);
            this.m_stream.WriteInt(this.m_allianceScore);
            this.m_stream.WriteInt(this.m_resultCode);
            int resultsListCount = this.m_resultsList.Size();
            this.m_stream.WriteInt(resultsListCount);
            for (int i = 0; i < resultsListCount; i++)
            {
                this.m_resultsList[i].Encode(this.m_stream);
            }
        }

        public override int GetMessageType() => MESSAGE_TYPE;

        public override int GetServiceNodeType() => 11;

        public override void Destruct()
        {
            base.Destruct();
            this.m_eventId = 0;
            this.m_allianceScore = 0;
            this.m_resultCode = 0;
            this.m_resultsList = null;
        }

        public int GetEventId() => this.m_eventId;

        public void SetEventId(int value) => this.m_eventId = value;

        public int GetAllianceScore() => this.m_allianceScore;

        public void SetAllianceScore(int value) => this.m_allianceScore = value;

        public int GetResultCode() => this.m_resultCode;

        public void SetResultCode(int value) => this.m_resultCode = value;

        public LogicArrayList<RankingEntry> GetResultsList() => this.m_resultsList;

        public void SetResultsList(LogicArrayList<RankingEntry> value) => this.m_resultsList = value;

        public void AddRankingEntry(RankingEntry value)
        {
            this.m_resultsList ??= new LogicArrayList<RankingEntry>();
            this.m_resultsList.Add(value);
        }

        public LogicArrayList<RankingEntry> RemoveResultsList()
        {
            LogicArrayList<RankingEntry> value = this.m_resultsList;
            this.m_resultsList = null;
            return value;
        }
    }
}
