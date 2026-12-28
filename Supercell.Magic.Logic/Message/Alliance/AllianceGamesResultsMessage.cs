namespace Supercell.Magic.Logic.Message.Alliance
{
    using Supercell.Magic.Logic.Message.Scoring;
    using Supercell.Magic.Titan.Message;
    using Supercell.Magic.Titan.Util;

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
            this.m_eventId = this.m_stream.ReadInt();
            this.m_value156 = this.m_stream.ReadInt();
            this.m_resultCode = this.m_stream.ReadInt();
            int resultsListCount = this.m_stream.ReadInt();
            this.m_resultsList = new LogicArrayList<RankingEntry>();
            for (int i = 0; i < resultsListCount; i++)
            {
                RankingEntry entry = new RankingEntry();
                entry.Decode(this.m_stream);
                this.m_resultsList.Add(entry);
            }
        }

        public override void Encode()
        {
            base.Encode();
            this.m_stream.WriteInt(this.m_eventId);
            this.m_stream.WriteInt(this.m_value156);
            this.m_stream.WriteInt(this.m_resultCode);
            int resultsListCount = this.m_resultsList.Size();
            this.m_stream.WriteInt(resultsListCount);
            for (int i = 0; i < resultsListCount; i++)
                this.m_resultsList[i].Encode(this.m_stream);
        }

        public override short GetMessageType() => MESSAGE_TYPE;

        public override int GetServiceNodeType() => 11;

        public override void Destruct()
        {
            base.Destruct();
            this.m_eventId = 0;
            this.m_value156 = 0;
            this.m_resultCode = 0;
            this.m_resultsList = null;
        }

        public int GetEventId() => this.m_eventId;

        public void SetEventId(int value) => this.m_eventId = value;

        public int GetValue156() => this.m_value156;

        public void SetValue156(int value) => this.m_value156 = value;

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
