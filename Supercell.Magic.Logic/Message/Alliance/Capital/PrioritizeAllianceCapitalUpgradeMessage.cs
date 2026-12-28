namespace Supercell.Magic.Logic.Message.Alliance.Capital
{
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.Helper;
    using Supercell.Magic.Titan.Message;

    /// <summary>v17.360.13 PrioritizeAllianceCapitalUpgradeMessage (0x100c601a4 / 0x100c601f4).</summary>
    public sealed class PrioritizeAllianceCapitalUpgradeMessage : PiranhaMessage
    {
        public const int MESSAGE_TYPE = 15476;

        private int m_value152;
        private int m_value156;
        private LogicCapitalDistrictData m_value144;

        public PrioritizeAllianceCapitalUpgradeMessage() : base(0) { }

        public override short GetMessageType() => MESSAGE_TYPE;

        public override int GetServiceNodeType() => 11;

        public int GetValue152() => this.m_value152;

        public void SetValue152(int value) => this.m_value152 = value;

        public int GetValue156() => this.m_value156;

        public void SetValue156(int value) => this.m_value156 = value;

        public LogicCapitalDistrictData GetValue144() => this.m_value144;

        public void SetValue144(LogicCapitalDistrictData value) => this.m_value144 = value;

        public override void Decode()
        {
            base.Decode();
            this.m_value152 = this.m_stream.ReadVInt();
            this.m_value156 = this.m_stream.ReadVInt();
            this.m_value144 = (LogicCapitalDistrictData) ByteStreamHelper.ReadDataReference(this.m_stream, LogicDataType.CAPITAL_DISTRICT);
        }

        public override void Encode()
        {
            base.Encode();
            this.m_stream.WriteVInt(this.m_value152);
            this.m_stream.WriteVInt(this.m_value156);
            ByteStreamHelper.WriteDataReference(this.m_stream, this.m_value144);
        }
    }
}
