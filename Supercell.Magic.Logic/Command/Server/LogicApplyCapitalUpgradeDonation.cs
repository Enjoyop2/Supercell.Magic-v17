namespace Supercell.Magic.Logic.Command.Server
{
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Logic.Message.Alliance;
    using Supercell.Magic.Titan.DataStream;

    public sealed class LogicApplyCapitalUpgradeDonation : LogicServerCommand
    {
        private int m_donatedResources;
        private AllianceCapitalUpgradeEntry m_upgradeEntry;
        private string m_donorName = string.Empty;

        public void SetDonatedResources(int value) => this.m_donatedResources = value;
        public void SetDonorName(string value) => this.m_donorName = value;
        public void SetUpgradeEntry(AllianceCapitalUpgradeEntry value) => this.m_upgradeEntry = value;

        public override void Decode(ByteStream stream)
        {
            base.Decode(stream);

            this.m_donatedResources = stream.ReadVInt();

            this.m_upgradeEntry = null;

            if (stream.ReadBoolean())
            {
                this.m_upgradeEntry = new AllianceCapitalUpgradeEntry();
                this.m_upgradeEntry.Decode(stream);
            }

            this.m_donorName = stream.ReadStringReference(900000);
        }

        public override void Encode(ChecksumEncoder encoder)
        {
            base.Encode(encoder);

            encoder.WriteVInt(this.m_donatedResources);

            encoder.WriteBoolean(this.m_upgradeEntry != null);
            this.m_upgradeEntry?.Encode(encoder);

            encoder.WriteStringReference(this.m_donorName);
        }

        public override LogicCommandType GetCommandType()
        {
            return LogicCommandType.APPLY_CAPITAL_UPGRADE_DONATION;
        }

        public override bool IsCapitalDistrictEditModeCommand()
        {
            return true;
        }

        public override int Execute(LogicLevel level)
        {
            if (this.m_upgradeEntry == null)
            {
                return -1;
            }

            level.ApplyCapitalUpgrade(this.m_upgradeEntry, string.Empty, 0);
            level.GetGameListener()?.CapitalInfoUpdated(level.GetCapitalInfo());
            return 0;
        }
    }
}
