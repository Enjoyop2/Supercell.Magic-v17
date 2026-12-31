namespace Supercell.Magic.Logic.Message.Alliance.Capital
{
    using Supercell.Magic.Titan.Message;

    public sealed class UpdateAllianceDistrictCapitalHousePartsMessage : PiranhaMessage
    {
        public const int MESSAGE_TYPE = 20389;

        private AllianceDistrictCapitalHouseData m_houseData;
        private int m_value152;

        public UpdateAllianceDistrictCapitalHousePartsMessage() : base(0) { }

        public override int GetMessageType() => MESSAGE_TYPE;

        public override int GetServiceNodeType() => 55;

        public AllianceDistrictCapitalHouseData GetHouseData() => this.m_houseData;

        public void SetHouseData(AllianceDistrictCapitalHouseData value) => this.m_houseData = value;

        public int GetValue152() => this.m_value152;

        public void SetValue152(int value) => this.m_value152 = value;

        public override void Decode()
        {
            base.Decode();
            this.m_houseData = new AllianceDistrictCapitalHouseData();
            this.m_houseData.Decode(this.m_stream);
            this.m_value152 = this.m_stream.ReadVInt();
        }

        public override void Encode()
        {
            base.Encode();
            this.m_houseData.Encode(this.m_stream);
            this.m_stream.WriteVInt(this.m_value152);
        }
    }
}
