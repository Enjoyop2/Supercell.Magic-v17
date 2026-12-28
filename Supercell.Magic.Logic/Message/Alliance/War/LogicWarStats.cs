namespace Supercell.Magic.Logic.Message.Alliance.War
{
    using Supercell.Magic.Titan.DataStream;
    using Supercell.Magic.Titan.Math;

    public class LogicWarStats
    {
        private LogicLong m_avatarId;
        private int m_attacks;
        private int m_attackStars;
        private int m_defenseStars;
        private int m_destructionPct;

        public virtual void Destruct()
        {
            this.m_avatarId = null;
            this.m_attacks = 0;
            this.m_attackStars = 0;
            this.m_defenseStars = 0;
            this.m_destructionPct = 0;
        }

        /// <summary>LogicWarStats::encode (0x100CD7338).</summary>
        public virtual void Encode(ChecksumEncoder encoder)
        {
            this.m_avatarId.Encode(encoder);
            encoder.WriteInt(this.m_attacks);
            encoder.WriteInt(this.m_attackStars);
            encoder.WriteInt(this.m_defenseStars);
            encoder.WriteInt(this.m_destructionPct);
        }

        /// <summary>LogicWarStats::decode (0x100CD73AC).</summary>
        public virtual void Decode(ByteStream stream)
        {
            this.m_avatarId = new LogicLong();
            this.m_avatarId.Decode(stream);
            this.m_attacks = stream.ReadInt();
            this.m_attackStars = stream.ReadInt();
            this.m_defenseStars = stream.ReadInt();
            this.m_destructionPct = stream.ReadInt();
        }

        public LogicLong GetAvatarId()
        {
            return this.m_avatarId;
        }

        public int GetAttacks()
        {
            return this.m_attacks;
        }

        public int GetAttackStars()
        {
            return this.m_attackStars;
        }

        public int GetDefenseStars()
        {
            return this.m_defenseStars;
        }

        public int GetDestructionPct()
        {
            return this.m_destructionPct;
        }

        public void SetAvatarId(LogicLong value) => this.m_avatarId = value;

        public void SetAttacks(int value) => this.m_attacks = value;

        public void SetAttackStars(int value) => this.m_attackStars = value;

        public void SetDefenseStars(int value) => this.m_defenseStars = value;

        public void SetDestructionPct(int value) => this.m_destructionPct = value;
    }
}
