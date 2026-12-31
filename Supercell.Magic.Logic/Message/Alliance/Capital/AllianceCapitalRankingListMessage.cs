namespace Supercell.Magic.Logic.Message.Alliance.Capital
{
    using Supercell.Magic.Logic.Message.Scoring;
    using Supercell.Magic.Titan.Debug;
    using Supercell.Magic.Titan.Message;
    using Supercell.Magic.Titan.Util;

    public sealed class AllianceCapitalRankingListMessage : PiranhaMessage
    {
        public const int MESSAGE_TYPE = 28285;

        private bool m_local;
        private LogicArrayList<AllianceRankingEntry> m_allianceCapitalRankingList;

        public AllianceCapitalRankingListMessage() : base(0) { }

        public override int GetMessageType() => MESSAGE_TYPE;

        public override int GetServiceNodeType() => 66;

        public bool IsLocal() => this.m_local;

        public void SetLocal(bool value) => this.m_local = value;

        public LogicArrayList<AllianceRankingEntry> GetAllianceCapitalRankingList() => this.m_allianceCapitalRankingList;

        public void SetAllianceCapitalRankingList(LogicArrayList<AllianceRankingEntry> value) => this.m_allianceCapitalRankingList = value;

        public override void Decode()
        {
            base.Decode();
            this.m_local = this.m_stream.ReadBoolean();
            this.m_allianceCapitalRankingList = null;
            if (this.m_stream.ReadBoolean())
            {
                int count = this.m_stream.ReadVInt();
                if (count > 1024)
                    Debugger.Error("Too many items in array decode.");
                this.m_allianceCapitalRankingList = new LogicArrayList<AllianceRankingEntry>();
                for (int i = 0; i < count; i++)
                {
                    AllianceRankingEntry item = null;
                    if (this.m_stream.ReadBoolean())
                    {
                        item = new AllianceCapitalRankingEntry();
                        item.Decode(this.m_stream);
                    }
                    this.m_allianceCapitalRankingList.Add(item);
                }
            }
        }

        public override void Encode()
        {
            base.Encode();
            this.m_stream.WriteBoolean(this.m_local);
            this.m_stream.WriteBoolean(this.m_allianceCapitalRankingList != null);
            if (this.m_allianceCapitalRankingList != null)
            {
                this.m_stream.WriteVInt(this.m_allianceCapitalRankingList.Size());
                for (int i = 0; i < this.m_allianceCapitalRankingList.Size(); i++)
                {
                    var entry = this.m_allianceCapitalRankingList[i];
                    this.m_stream.WriteBoolean(entry != null);
                    entry?.Encode(this.m_stream);
                    if (entry != null && !(entry is AllianceCapitalRankingEntry))
                        this.m_stream.WriteVInt(0);
                }
            }
        }
    }
}
