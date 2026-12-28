namespace Supercell.Magic.Logic.Message.Alliance.Capital
{
    using Supercell.Magic.Logic.Message.Scoring;
    using Supercell.Magic.Titan.Debug;
    using Supercell.Magic.Titan.Message;
    using Supercell.Magic.Titan.Util;

    /// <summary>v17.360.13 AllianceCapitalRankingListMessage (0x100dc9b00 / 0x100dc9be0).</summary>
    public sealed class AllianceCapitalRankingListMessage : PiranhaMessage
    {
        public const int MESSAGE_TYPE = 23784;

        private bool m_value152;
        private LogicArrayList<AllianceRankingEntry> m_allianceCapitalRankingList;

        public AllianceCapitalRankingListMessage() : base(0) { }

        public override short GetMessageType() => MESSAGE_TYPE;

        public override int GetServiceNodeType() => 66;

        public bool GetValue152() => this.m_value152;

        public void SetValue152(bool value) => this.m_value152 = value;

        public LogicArrayList<AllianceRankingEntry> GetAllianceCapitalRankingList() => this.m_allianceCapitalRankingList;

        public void SetAllianceCapitalRankingList(LogicArrayList<AllianceRankingEntry> value) => this.m_allianceCapitalRankingList = value;

        public override void Decode()
        {
            base.Decode();
            this.m_value152 = this.m_stream.ReadBoolean();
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
                        item = new AllianceRankingEntry();
                        item.Decode(this.m_stream);
                    }
                    this.m_allianceCapitalRankingList.Add(item);
                }
            }
        }

        public override void Encode()
        {
            base.Encode();
            this.m_stream.WriteBoolean(this.m_value152);
            this.m_stream.WriteBoolean(this.m_allianceCapitalRankingList != null);
            if (this.m_allianceCapitalRankingList != null)
            {
                this.m_stream.WriteVInt(this.m_allianceCapitalRankingList.Size());
                for (int i = 0; i < this.m_allianceCapitalRankingList.Size(); i++)
                {
                    this.m_stream.WriteBoolean(this.m_allianceCapitalRankingList[i] != null);
                    this.m_allianceCapitalRankingList[i]?.Encode(this.m_stream);
                }
            }
        }
    }
}
