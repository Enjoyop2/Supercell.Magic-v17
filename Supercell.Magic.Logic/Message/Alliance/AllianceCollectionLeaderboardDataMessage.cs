namespace Supercell.Magic.Logic.Message.Alliance
{
    using Supercell.Magic.Titan.Util;
    using Supercell.Magic.Titan.Message;

    public sealed class AllianceCollectionLeaderboardDataMessage : PiranhaMessage
    {
        public const int MESSAGE_TYPE = 20406;

        private LogicArrayList<AllianceCollectionLeaderboard> m_leaderboards;

        public AllianceCollectionLeaderboardDataMessage() : base(0) { }

        public override int GetMessageType() => MESSAGE_TYPE;

        public override int GetServiceNodeType() => 11;

        public override void Decode()
        {
            base.Decode();
            this.m_leaderboards = null;
            if (this.m_stream.ReadBoolean())
            {
                this.m_leaderboards = new LogicArrayList<AllianceCollectionLeaderboard>();
                for (int count = this.m_stream.ReadVInt(); count > 0; count--)
                {
                    AllianceCollectionLeaderboard entry = null;
                    if (this.m_stream.ReadBoolean())
                    {
                        entry = new AllianceCollectionLeaderboard();
                        entry.Decode(this.m_stream);
                    }
                    this.m_leaderboards.Add(entry);
                }
            }
        }

        public override void Encode()
        {
            base.Encode();
            this.m_stream.WriteBoolean(this.m_leaderboards != null);
            if (this.m_leaderboards != null)
            {
                this.m_stream.WriteVInt(this.m_leaderboards.Size());
                for (int i = 0; i < this.m_leaderboards.Size(); i++)
                {
                    AllianceCollectionLeaderboard entry = this.m_leaderboards[i];
                    this.m_stream.WriteBoolean(entry != null);
                    entry?.Encode(this.m_stream);
                }
            }
        }

        public LogicArrayList<AllianceCollectionLeaderboard> GetLeaderboards() => this.m_leaderboards;
        public void SetLeaderboards(LogicArrayList<AllianceCollectionLeaderboard> value) => this.m_leaderboards = value;
    }
}
