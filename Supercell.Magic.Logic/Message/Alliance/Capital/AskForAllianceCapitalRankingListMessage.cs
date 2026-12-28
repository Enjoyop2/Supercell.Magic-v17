namespace Supercell.Magic.Logic.Message.Alliance.Capital
{
    using Supercell.Magic.Titan.Math;
    using Supercell.Magic.Titan.Message;

    /// <summary>v17.360.13 AskForAllianceCapitalRankingListMessage (0x100dce540 / 0x100dce5ac).</summary>
    public sealed class AskForAllianceCapitalRankingListMessage : PiranhaMessage
    {
        public const int MESSAGE_TYPE = 13877;

        private bool m_value152;
        private LogicLong m_allianceId;

        public AskForAllianceCapitalRankingListMessage() : base(0) { }

        public override short GetMessageType() => MESSAGE_TYPE;

        public override int GetServiceNodeType() => 66;

        public bool GetValue152() => this.m_value152;

        public void SetValue152(bool value) => this.m_value152 = value;

        public LogicLong GetAllianceId() => this.m_allianceId;

        public void SetAllianceId(LogicLong value) => this.m_allianceId = value;

        public override void Decode()
        {
            base.Decode();
            this.m_value152 = this.m_stream.ReadBoolean();
            this.m_allianceId = this.m_stream.ReadBoolean() ? this.m_stream.ReadLong() : null;
        }

        public override void Encode()
        {
            base.Encode();
            this.m_stream.WriteBoolean(this.m_value152);
            this.m_stream.WriteBoolean(this.m_allianceId != null);
            if (this.m_allianceId != null)
                this.m_stream.WriteLong(this.m_allianceId);
        }
    }
}
