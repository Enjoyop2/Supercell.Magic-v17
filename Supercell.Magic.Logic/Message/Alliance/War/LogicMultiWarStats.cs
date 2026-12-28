namespace Supercell.Magic.Logic.Message.Alliance.War
{
    using Supercell.Magic.Titan.DataStream;

    public sealed class LogicMultiWarStats : LogicWarStats
    {
        private int m_warCount;
        private int m_warWins;
        private int m_personalMedalsReward;

        public override void Destruct()
        {
            this.m_warCount = 0;
            this.m_warWins = 0;
            this.m_personalMedalsReward = 0;
            base.Destruct();
        }

        /// <summary>LogicMultiWarStats::encode (0x100CD6350).</summary>
        public override void Encode(ChecksumEncoder encoder)
        {
            base.Encode(encoder);
            encoder.WriteInt(this.m_warCount);
            encoder.WriteInt(this.m_warWins);
            encoder.WriteInt(this.m_personalMedalsReward);
        }

        /// <summary>LogicMultiWarStats::decode (0x100CD63AC).</summary>
        public override void Decode(ByteStream stream)
        {
            base.Decode(stream);
            this.m_warCount = stream.ReadInt();
            this.m_warWins = stream.ReadInt();
            this.m_personalMedalsReward = stream.ReadInt();
        }

        public int GetWarCount()
        {
            return this.m_warCount;
        }

        public int GetWarWins()
        {
            return this.m_warWins;
        }

        public int GetPersonalMedalsReward()
        {
            return this.m_personalMedalsReward;
        }

        public void SetWarCount(int value) => this.m_warCount = value;

        public void SetWarWins(int value) => this.m_warWins = value;

        public void SetPersonalMedalsReward(int value) => this.m_personalMedalsReward = value;
    }
}
