namespace Supercell.Magic.Logic.Message.Alliance.Capital
{
    using Supercell.Magic.Titan.Math;
    using Supercell.Magic.Titan.Message;

    /// <summary>v17.360.13 CapitalRaidVisitMessage (0x100d448dc / 0x100d44934).</summary>
    public sealed class CapitalRaidVisitMessage : PiranhaMessage
    {
        public const int MESSAGE_TYPE = 16114;

        private LogicLong m_raidId;

        public CapitalRaidVisitMessage() : base(0) { }

        public override short GetMessageType() => MESSAGE_TYPE;

        public override int GetServiceNodeType() => 11;

        public LogicLong GetRaidId() => this.m_raidId;

        public void SetRaidId(LogicLong value) => this.m_raidId = value;

        public override void Decode()
        {
            base.Decode();
            this.m_raidId = this.m_stream.ReadBoolean() ? this.m_stream.ReadLong() : null;
        }

        public override void Encode()
        {
            base.Encode();
            this.m_stream.WriteBoolean(this.m_raidId != null);
            if (this.m_raidId != null)
                this.m_stream.WriteLong(this.m_raidId);
        }
    }
}
