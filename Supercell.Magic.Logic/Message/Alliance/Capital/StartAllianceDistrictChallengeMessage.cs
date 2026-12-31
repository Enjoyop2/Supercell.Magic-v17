namespace Supercell.Magic.Logic.Message.Alliance.Capital
{
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.Helper;
    using Supercell.Magic.Titan.Message;

    public sealed class StartAllianceDistrictChallengeMessage : PiranhaMessage
    {
        public const int MESSAGE_TYPE = 10024;

        private int m_value168 = -1;
        private string m_message = string.Empty;
        private LogicCapitalDistrictData m_district;

        public StartAllianceDistrictChallengeMessage() : base(0) { }

        public override int GetMessageType() => MESSAGE_TYPE;

        public override int GetServiceNodeType() => 11;

        public int GetValue168() => this.m_value168;

        public void SetValue168(int value) => this.m_value168 = value;

        public string GetMessage() => this.m_message;

        public void SetMessage(string value) => this.m_message = value;

        public LogicCapitalDistrictData GetDistrict() => this.m_district;

        public void SetDistrict(LogicCapitalDistrictData value) => this.m_district = value;

        public override void Decode()
        {
            base.Decode();
            this.m_value168 = this.m_stream.ReadVInt();
            this.m_message = this.m_stream.ReadStringReference(900000);
            this.m_district = (LogicCapitalDistrictData) ByteStreamHelper.ReadDataReference(this.m_stream, LogicDataType.CAPITAL_DISTRICT);
        }

        public override void Encode()
        {
            base.Encode();
            this.m_stream.WriteVInt(this.m_value168);
            this.m_stream.WriteStringReference(this.m_message);
            ByteStreamHelper.WriteDataReference(this.m_stream, this.m_district);
        }
    }
}
