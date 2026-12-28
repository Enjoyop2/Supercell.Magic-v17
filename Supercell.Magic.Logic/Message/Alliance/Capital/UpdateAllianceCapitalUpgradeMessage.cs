namespace Supercell.Magic.Logic.Message.Alliance.Capital
{
    using Supercell.Magic.Titan.Message;

    /// <summary>v17.360.13 UpdateAllianceCapitalUpgradeMessage (0x100c6da94 / 0x100c6db28).</summary>
    public sealed class UpdateAllianceCapitalUpgradeMessage : PiranhaMessage
    {
        public const int MESSAGE_TYPE = 23215;

        private string m_value152 = string.Empty;
        private int m_value168;
        private int m_value172;
        private AllianceCapitalUpgradeEntry m_value144;

        public UpdateAllianceCapitalUpgradeMessage() : base(0) { }

        public override short GetMessageType() => MESSAGE_TYPE;

        public override int GetServiceNodeType() => 11;

        public string GetValue152() => this.m_value152;

        public void SetValue152(string value) => this.m_value152 = value;

        public int GetValue168() => this.m_value168;

        public void SetValue168(int value) => this.m_value168 = value;

        public int GetValue172() => this.m_value172;

        public void SetValue172(int value) => this.m_value172 = value;

        public AllianceCapitalUpgradeEntry GetValue144() => this.m_value144;

        public void SetValue144(AllianceCapitalUpgradeEntry value) => this.m_value144 = value;

        public override void Decode()
        {
            base.Decode();
            this.m_value152 = this.m_stream.ReadStringReference(900000);
            this.m_value168 = this.m_stream.ReadVInt();
            this.m_value172 = this.m_stream.ReadVInt();
            this.m_value144 = this.m_stream.ReadBoolean() ? new AllianceCapitalUpgradeEntry() : null;
            this.m_value144?.Decode(this.m_stream);
        }

        public override void Encode()
        {
            base.Encode();
            this.m_stream.WriteStringReference(this.m_value152);
            this.m_stream.WriteVInt(this.m_value168);
            this.m_stream.WriteVInt(this.m_value172);
            this.m_stream.WriteBoolean(this.m_value144 != null);
            this.m_value144?.Encode(this.m_stream);
        }
    }
}
