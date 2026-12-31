namespace Supercell.Magic.Logic.Message.Alliance.Capital
{
    using Supercell.Magic.Titan.Debug;
    using Supercell.Magic.Titan.Message;
    using Supercell.Magic.Titan.Util;

    public sealed class AllianceCapitalUpgradesMessage : PiranhaMessage
    {
        public const int MESSAGE_TYPE = 28288;

        private LogicArrayList<AllianceCapitalUpgradeEntry> m_upgrades;

        public AllianceCapitalUpgradesMessage() : base(0) { }

        public override int GetMessageType() => MESSAGE_TYPE;

        public override int GetServiceNodeType() => 11;

        public LogicArrayList<AllianceCapitalUpgradeEntry> GetUpgrades() => this.m_upgrades;

        public void SetUpgrades(LogicArrayList<AllianceCapitalUpgradeEntry> value) => this.m_upgrades = value;

        public override void Decode()
        {
            base.Decode();
            this.m_upgrades = null;
            if (this.m_stream.ReadBoolean())
            {
                int count = this.m_stream.ReadVInt();
                if (count > 1024)
                    Debugger.Error("Too many items in array decode.");
                this.m_upgrades = new LogicArrayList<AllianceCapitalUpgradeEntry>();
                for (int i = 0; i < count; i++)
                {
                    AllianceCapitalUpgradeEntry item = null;
                    if (this.m_stream.ReadBoolean())
                    {
                        item = new AllianceCapitalUpgradeEntry();
                        item.Decode(this.m_stream);
                    }
                    this.m_upgrades.Add(item);
                }
            }
        }

        public override void Encode()
        {
            base.Encode();
            this.m_stream.WriteBoolean(this.m_upgrades != null);
            if (this.m_upgrades != null)
            {
                this.m_stream.WriteVInt(this.m_upgrades.Size());
                for (int i = 0; i < this.m_upgrades.Size(); i++)
                {
                    this.m_stream.WriteBoolean(this.m_upgrades[i] != null);
                    this.m_upgrades[i]?.Encode(this.m_stream);
                }
            }
        }
    }
}
