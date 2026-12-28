namespace Supercell.Magic.Logic.Message.Alliance.Capital
{
    using Supercell.Magic.Titan.Message;

    /// <summary>v17.360.13 PrioritizeAllianceCapitalUpgradeFailedMessage (0x100c5f280 / 0x100c5f2b0).</summary>
    public sealed class PrioritizeAllianceCapitalUpgradeFailedMessage : PiranhaMessage
    {
        public const int MESSAGE_TYPE = 29790;

        private int m_value144;

        public PrioritizeAllianceCapitalUpgradeFailedMessage() : base(0) { }

        public override short GetMessageType() => MESSAGE_TYPE;

        public override int GetServiceNodeType() => 11;

        public int GetValue144() => this.m_value144;

        public void SetValue144(int value) => this.m_value144 = value;

        public override void Decode()
        {
            base.Decode();
            this.m_value144 = this.m_stream.ReadVInt();
        }

        public override void Encode()
        {
            base.Encode();
            this.m_stream.WriteVInt(this.m_value144);
        }
    }
}
