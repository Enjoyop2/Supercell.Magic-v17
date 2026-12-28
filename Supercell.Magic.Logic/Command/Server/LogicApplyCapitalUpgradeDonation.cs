namespace Supercell.Magic.Logic.Command.Server
{
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Logic.Message.Alliance;
    using Supercell.Magic.Titan.DataStream;

    /// <summary>A member has paid for an upgrade in the Clan Capital.</summary>
    public sealed class LogicApplyCapitalUpgradeDonation : LogicServerCommand
    {
        private int m_value48;
        private AllianceCapitalUpgradeEntry m_upgradeEntry;
        private string m_value32;

        public void SetValue48(int value) => this.m_value48 = value;
        public void SetValue32(string value) => this.m_value32 = value;
        public void SetUpgradeEntry(AllianceCapitalUpgradeEntry value) => this.m_upgradeEntry = value;

        public override void Decode(ByteStream stream)
        {
            base.Decode(stream);

            this.m_value48 = stream.ReadVInt();

            this.m_upgradeEntry = null;

            if (stream.ReadBoolean())
            {
                this.m_upgradeEntry = new AllianceCapitalUpgradeEntry();
                this.m_upgradeEntry.Decode(stream);
            }

            this.m_value32 = stream.ReadStringReference(900000);
        }

        public override void Encode(ChecksumEncoder encoder)
        {
            base.Encode(encoder);

            encoder.WriteVInt(this.m_value48);

            encoder.WriteBoolean(this.m_upgradeEntry != null);
            this.m_upgradeEntry?.Encode(encoder);

            encoder.WriteStringReference(this.m_value32);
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
            // v17.360.13 LogicApplyCapitalUpgradeDonation::execute (0x10081CA6C)
            if (this.m_upgradeEntry == null)
            {
                return -1;
            }

            level.ApplyCapitalUpgrade(this.m_upgradeEntry, string.Empty, 0);
            level.GetGameListener()?.Slot1928(level.GetCapitalInfo());
            return 0;
        }
    }
}
