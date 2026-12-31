namespace Supercell.Magic.Logic.Message.League
{
    using Supercell.Magic.Titan.Message;

    public sealed class LegendLeagueRankMessage : PiranhaMessage
    {
        public const int MESSAGE_TYPE = 25005;

        private int m_rank;

        public LegendLeagueRankMessage() : base(0) { }

        public override int GetMessageType() => MESSAGE_TYPE;

        public override int GetServiceNodeType() => 77;

        public int GetRank() => this.m_rank;

        public void SetRank(int value) => this.m_rank = value;

        public override void Decode()
        {
            base.Decode();
            this.m_rank = this.m_stream.ReadVInt();
        }

        public override void Encode()
        {
            base.Encode();
            this.m_stream.WriteVInt(this.m_rank);
        }
    }
}
