namespace Supercell.Magic.Logic.Message.Alliance.Capital
{
    using Supercell.Magic.Titan.Math;
    using Supercell.Magic.Titan.Message;

    /// <summary>v17.360.13 CapitalRaidSeenMessage (0x100d3e48c / 0x100d3e4e4).</summary>
    public sealed class CapitalRaidSeenMessage : PiranhaMessage
    {
        public const int MESSAGE_TYPE = 16463;

        private LogicLong m_raidId;

        public CapitalRaidSeenMessage() : base(0) { }

        public override short GetMessageType() => MESSAGE_TYPE;

        public override int GetServiceNodeType() => 9;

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
