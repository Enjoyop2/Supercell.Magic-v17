namespace Supercell.Magic.Logic.Message.Alliance.Capital
{
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.Helper;
    using Supercell.Magic.Titan.Message;

    /// <summary>v17.360.13 GoOwnAllianceDistrictMessage (0x100d591ec / 0x100d59228).</summary>
    public sealed class GoOwnAllianceDistrictMessage : PiranhaMessage
    {
        public const int MESSAGE_TYPE = 13261;

        private bool m_value152;
        private LogicCapitalDistrictData m_value144;

        public GoOwnAllianceDistrictMessage() : base(0) { }

        public override short GetMessageType() => MESSAGE_TYPE;

        public override int GetServiceNodeType() => 9;

        public bool GetValue152() => this.m_value152;

        public void SetValue152(bool value) => this.m_value152 = value;

        public LogicCapitalDistrictData GetValue144() => this.m_value144;

        public void SetValue144(LogicCapitalDistrictData value) => this.m_value144 = value;

        public override void Decode()
        {
            base.Decode();
            this.m_value152 = this.m_stream.ReadBoolean();
            this.m_value144 = (LogicCapitalDistrictData) ByteStreamHelper.ReadDataReference(this.m_stream, LogicDataType.CAPITAL_DISTRICT);
        }

        public override void Encode()
        {
            base.Encode();
            this.m_stream.WriteBoolean(this.m_value152);
            ByteStreamHelper.WriteDataReference(this.m_stream, this.m_value144);
        }
    }
}
