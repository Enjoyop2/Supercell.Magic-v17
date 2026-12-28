namespace Supercell.Magic.Logic.Message.Alliance.Capital
{
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.Helper;
    using Supercell.Magic.Titan.Message;

    /// <summary>v17.360.13 StartAllianceDistrictChallengeMessage (0x100c6a514 / 0x100c6a564).</summary>
    public sealed class StartAllianceDistrictChallengeMessage : PiranhaMessage
    {
        public const int MESSAGE_TYPE = 15953;

        private int m_value168;
        private string m_value144 = string.Empty;
        private LogicCapitalDistrictData m_value160;

        public StartAllianceDistrictChallengeMessage() : base(0) { }

        public override short GetMessageType() => MESSAGE_TYPE;

        public override int GetServiceNodeType() => 11;

        public int GetValue168() => this.m_value168;

        public void SetValue168(int value) => this.m_value168 = value;

        public string GetValue144() => this.m_value144;

        public void SetValue144(string value) => this.m_value144 = value;

        public LogicCapitalDistrictData GetValue160() => this.m_value160;

        public void SetValue160(LogicCapitalDistrictData value) => this.m_value160 = value;

        public override void Decode()
        {
            base.Decode();
            this.m_value168 = this.m_stream.ReadVInt();
            this.m_value144 = this.m_stream.ReadStringReference(900000);
            this.m_value160 = (LogicCapitalDistrictData) ByteStreamHelper.ReadDataReference(this.m_stream, LogicDataType.CAPITAL_DISTRICT);
        }

        public override void Encode()
        {
            base.Encode();
            this.m_stream.WriteVInt(this.m_value168);
            this.m_stream.WriteStringReference(this.m_value144);
            ByteStreamHelper.WriteDataReference(this.m_stream, this.m_value160);
        }
    }
}
