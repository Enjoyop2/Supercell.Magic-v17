namespace Supercell.Magic.Logic.Message.Alliance.Capital
{
    using Supercell.Magic.Titan.Message;

    public sealed class UpdateAllianceCapitalUpgradeMessage : PiranhaMessage
    {
        public const int MESSAGE_TYPE = 22057;

        private string m_donorName = string.Empty;
        private int m_donatedResources;
        private int m_value172;
        private AllianceCapitalUpgradeEntry m_upgradeEntry;

        public UpdateAllianceCapitalUpgradeMessage() : base(0) { }

        public override int GetMessageType() => MESSAGE_TYPE;

        public override int GetServiceNodeType() => 11;

        public string GetDonorName() => this.m_donorName;

        public void SetDonorName(string value) => this.m_donorName = value;

        public int GetDonatedResources() => this.m_donatedResources;

        public void SetDonatedResources(int value) => this.m_donatedResources = value;

        public int GetValue172() => this.m_value172;

        public void SetValue172(int value) => this.m_value172 = value;

        public AllianceCapitalUpgradeEntry GetUpgradeEntry() => this.m_upgradeEntry;

        public void SetUpgradeEntry(AllianceCapitalUpgradeEntry value) => this.m_upgradeEntry = value;

        public override void Decode()
        {
            base.Decode();
            this.m_donatedResources = this.m_stream.ReadVInt();
            this.m_upgradeEntry = this.m_stream.ReadBoolean() ? new AllianceCapitalUpgradeEntry() : null;
            this.m_upgradeEntry?.Decode(this.m_stream);
            this.m_value172 = this.m_stream.ReadVInt();
            this.m_donorName = this.m_stream.ReadStringReference(900000);
        }

        public override void Encode()
        {
            base.Encode();
            this.m_stream.WriteVInt(this.m_donatedResources);
            this.m_stream.WriteBoolean(this.m_upgradeEntry != null);
            this.m_upgradeEntry?.Encode(this.m_stream);
            this.m_stream.WriteVInt(this.m_value172);
            this.m_stream.WriteStringReference(this.m_donorName);
        }
    }
}
