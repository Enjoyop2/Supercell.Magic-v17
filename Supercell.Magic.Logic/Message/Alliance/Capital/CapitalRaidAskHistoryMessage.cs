namespace Supercell.Magic.Logic.Message.Alliance.Capital
{
    using Supercell.Magic.Titan.Math;
    using Supercell.Magic.Titan.Message;

    /// <summary>v17.360.13 CapitalRaidAskHistoryMessage (0x100d22e18 / 0x100d22e70).</summary>
    public sealed class CapitalRaidAskHistoryMessage : PiranhaMessage
    {
        public const int MESSAGE_TYPE = 12762;

        private LogicLong m_allianceId;

        public CapitalRaidAskHistoryMessage() : base(0) { }

        public override short GetMessageType() => MESSAGE_TYPE;

        public override int GetServiceNodeType() => 64;

        public LogicLong GetAllianceId() => this.m_allianceId;

        public void SetAllianceId(LogicLong value) => this.m_allianceId = value;

        public override void Decode()
        {
            base.Decode();
            this.m_allianceId = this.m_stream.ReadBoolean() ? this.m_stream.ReadLong() : null;
        }

        public override void Encode()
        {
            base.Encode();
            this.m_stream.WriteBoolean(this.m_allianceId != null);
            if (this.m_allianceId != null)
                this.m_stream.WriteLong(this.m_allianceId);
        }
    }
}
