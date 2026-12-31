namespace Supercell.Magic.Logic.Message.Alliance.Capital
{
    using Supercell.Magic.Logic.Message.Scoring;
    using Supercell.Magic.Titan.DataStream;

    public sealed class AllianceCapitalRankingEntry : AllianceRankingEntry
    {
        private int m_value60;

        public int GetValue60() => this.m_value60;

        public void SetValue60(int value) => this.m_value60 = value;

        public override void Decode(ByteStream stream)
        {
            base.Decode(stream);
            this.m_value60 = stream.ReadVInt();
        }

        public override void Encode(ChecksumEncoder encoder)
        {
            base.Encode(encoder);
            encoder.WriteVInt(this.m_value60);
        }
    }
}
