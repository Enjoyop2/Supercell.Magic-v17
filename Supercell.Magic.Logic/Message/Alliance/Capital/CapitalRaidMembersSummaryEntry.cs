namespace Supercell.Magic.Logic.Message.Alliance.Capital
{
    using Supercell.Magic.Titan.DataStream;

    public sealed class CapitalRaidMembersSummaryEntry
    {
        private int m_totalLooted;
        private int m_value12;
        private int m_attackCount;
        private int m_memberCount;
        private int m_value24;
        private int m_value8;
        private int m_value20;

        public int GetTotalLooted() => this.m_totalLooted;

        public void SetTotalLooted(int value) => this.m_totalLooted = value;

        public int GetValue12() => this.m_value12;

        public void SetValue12(int value) => this.m_value12 = value;

        public int GetAttackCount() => this.m_attackCount;

        public void SetAttackCount(int value) => this.m_attackCount = value;

        public int GetMemberCount() => this.m_memberCount;

        public void SetMemberCount(int value) => this.m_memberCount = value;

        public int GetValue24() => this.m_value24;

        public void SetValue24(int value) => this.m_value24 = value;

        public int GetValue8() => this.m_value8;

        public void SetValue8(int value) => this.m_value8 = value;

        public int GetValue20() => this.m_value20;

        public void SetValue20(int value) => this.m_value20 = value;

        public void Decode(ByteStream stream)
        {
            this.m_totalLooted = stream.ReadVInt();
            this.m_value20 = stream.ReadVInt();
            this.m_memberCount = stream.ReadVInt();
            this.m_value24 = stream.ReadVInt();
            this.m_attackCount = stream.ReadVInt();
            this.m_value12 = stream.ReadVInt();
            this.m_value8 = stream.ReadVInt();
        }

        public void Encode(ChecksumEncoder encoder)
        {
            encoder.WriteVInt(this.m_totalLooted);
            encoder.WriteVInt(this.m_value20);
            encoder.WriteVInt(this.m_memberCount);
            encoder.WriteVInt(this.m_value24);
            encoder.WriteVInt(this.m_attackCount);
            encoder.WriteVInt(this.m_value12);
            encoder.WriteVInt(this.m_value8);
        }
    }
}
