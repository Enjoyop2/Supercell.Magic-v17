namespace Supercell.Magic.Logic.Message.Alliance.Capital
{
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.Helper;
    using Supercell.Magic.Titan.Message;

    /// <summary>v17.360.13 DonateToAllianceCapitalUpgradeMessage (0x100c55fc0 / 0x100c56030).</summary>
    public sealed class DonateToAllianceCapitalUpgradeMessage : PiranhaMessage
    {
        public const int MESSAGE_TYPE = 19583;

        private bool m_value168;
        private int m_value172;
        private LogicCapitalDistrictData m_value144;
        private int m_value152;
        private LogicData m_value160;

        public DonateToAllianceCapitalUpgradeMessage() : base(0) { }

        public override short GetMessageType() => MESSAGE_TYPE;

        public override int GetServiceNodeType() => 9;

        public bool GetValue168() => this.m_value168;

        public void SetValue168(bool value) => this.m_value168 = value;

        public int GetValue172() => this.m_value172;

        public void SetValue172(int value) => this.m_value172 = value;

        public LogicCapitalDistrictData GetValue144() => this.m_value144;

        public void SetValue144(LogicCapitalDistrictData value) => this.m_value144 = value;

        public int GetValue152() => this.m_value152;

        public void SetValue152(int value) => this.m_value152 = value;

        public LogicData GetValue160() => this.m_value160;

        public void SetValue160(LogicData value) => this.m_value160 = value;

        public override void Decode()
        {
            base.Decode();
            this.m_value168 = this.m_stream.ReadBoolean();
            this.m_value172 = this.m_stream.ReadVInt();
            this.m_value144 = (LogicCapitalDistrictData) ByteStreamHelper.ReadDataReference(this.m_stream, LogicDataType.CAPITAL_DISTRICT);
            this.m_value152 = this.m_stream.ReadVInt();
            this.m_value160 = ByteStreamHelper.ReadDataReference(this.m_stream);
        }

        public override void Encode()
        {
            base.Encode();
            this.m_stream.WriteBoolean(this.m_value168);
            this.m_stream.WriteVInt(this.m_value172);
            ByteStreamHelper.WriteDataReference(this.m_stream, this.m_value144);
            this.m_stream.WriteVInt(this.m_value152);
            ByteStreamHelper.WriteDataReference(this.m_stream, this.m_value160);
        }
    }
}
