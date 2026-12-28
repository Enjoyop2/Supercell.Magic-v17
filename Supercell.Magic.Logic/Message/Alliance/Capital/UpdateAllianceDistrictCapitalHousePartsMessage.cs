namespace Supercell.Magic.Logic.Message.Alliance.Capital
{
    using Supercell.Magic.Titan.Message;

    /// <summary>v17.360.13 UpdateAllianceDistrictCapitalHousePartsMessage (0x100d5c4bc / 0x100d5c4f8).</summary>
    public sealed class UpdateAllianceDistrictCapitalHousePartsMessage : PiranhaMessage
    {
        public const int MESSAGE_TYPE = 20389;

        private AllianceDistrictCapitalHouseData m_value144;
        private int m_value152;

        public UpdateAllianceDistrictCapitalHousePartsMessage() : base(0) { }

        public override short GetMessageType() => MESSAGE_TYPE;

        public override int GetServiceNodeType() => 55;

        public AllianceDistrictCapitalHouseData GetValue144() => this.m_value144;

        public void SetValue144(AllianceDistrictCapitalHouseData value) => this.m_value144 = value;

        public int GetValue152() => this.m_value152;

        public void SetValue152(int value) => this.m_value152 = value;

        public override void Decode()
        {
            base.Decode();
            this.m_value144 = new AllianceDistrictCapitalHouseData();
            this.m_value144.Decode(this.m_stream);
            this.m_value152 = this.m_stream.ReadVInt();
        }

        public override void Encode()
        {
            base.Encode();
            this.m_value144.Encode(this.m_stream);
            this.m_stream.WriteVInt(this.m_value152);
        }
    }
}
