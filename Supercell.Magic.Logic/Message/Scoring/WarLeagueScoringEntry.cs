namespace Supercell.Magic.Logic.Message.Scoring
{
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.Helper;
    using Supercell.Magic.Titan.DataStream;

    /// <summary>Game.i64 encode at 0x100de439c.</summary>
    public sealed class WarLeagueScoringEntry : RankingEntry
    {
        private int m_value36;
        private int m_allianceBadgeData = -1;
        private int m_winStars;
        private int m_attackStars;
        private int m_destructionPct;
        private LogicData m_value56;
        private int m_expLevel;
        private int m_value68;
        private int m_bracketPos;

        public override void Decode(ByteStream stream)
        {
            base.Decode(stream);
            this.m_value36 = stream.ReadInt();
            this.m_allianceBadgeData = stream.ReadInt();
            this.m_winStars = stream.ReadInt();
            this.m_attackStars = stream.ReadInt();
            this.m_destructionPct = stream.ReadInt();
            this.m_value56 = ByteStreamHelper.ReadDataReference(stream);
            this.m_expLevel = stream.ReadInt();
            this.m_value68 = stream.ReadInt();
            this.m_bracketPos = stream.ReadInt();
        }

        public override void Encode(ChecksumEncoder encoder)
        {
            base.Encode(encoder);
            encoder.WriteInt(this.m_value36);
            encoder.WriteInt(this.m_allianceBadgeData);
            encoder.WriteInt(this.m_winStars);
            encoder.WriteInt(this.m_attackStars);
            encoder.WriteInt(this.m_destructionPct);
            ByteStreamHelper.WriteDataReference(encoder, this.m_value56);
            encoder.WriteInt(this.m_expLevel);
            encoder.WriteInt(this.m_value68);
            encoder.WriteInt(this.m_bracketPos);
        }

        public override void Destruct()
        {
            this.m_value36 = 0;
            this.m_allianceBadgeData = -1;
            this.m_winStars = 0;
            this.m_attackStars = 0;
            this.m_destructionPct = 0;
            this.m_value56 = null;
            this.m_expLevel = 0;
            this.m_value68 = 0;
            this.m_bracketPos = 0;
            base.Destruct();
        }

        public int GetValue36() => this.m_value36;

        public void SetValue36(int value) => this.m_value36 = value;

        public int GetAllianceBadgeData() => this.m_allianceBadgeData;

        public void SetAllianceBadgeData(int value) => this.m_allianceBadgeData = value;

        public int GetWinStars() => this.m_winStars;

        public void SetWinStars(int value) => this.m_winStars = value;

        public int GetAttackStars() => this.m_attackStars;

        public void SetAttackStars(int value) => this.m_attackStars = value;

        public int GetDestructionPct() => this.m_destructionPct;

        public void SetDestructionPct(int value) => this.m_destructionPct = value;

        public LogicData GetValue56() => this.m_value56;

        public void SetValue56(LogicData value) => this.m_value56 = value;

        public int GetExpLevel() => this.m_expLevel;

        public void SetExpLevel(int value) => this.m_expLevel = value;

        public int GetValue68() => this.m_value68;

        public void SetValue68(int value) => this.m_value68 = value;

        public int GetBracketPos() => this.m_bracketPos;

        public void SetBracketPos(int value) => this.m_bracketPos = value;

        public override RankingEntry Clone()
        {
            return new WarLeagueScoringEntry
            {
                m_value36 = this.m_value36,
                m_allianceBadgeData = this.m_allianceBadgeData,
                m_winStars = this.m_winStars,
                m_attackStars = this.m_attackStars,
                m_destructionPct = this.m_destructionPct,
                m_value56 = this.m_value56,
                m_expLevel = this.m_expLevel,
                m_value68 = this.m_value68,
                m_bracketPos = this.m_bracketPos
            };
        }
    }
}
