namespace Supercell.Magic.Logic.Message.Alliance.Capital
{
    using Supercell.Magic.Titan.Message;

    /// <summary>v17.360.13 CapitalRaidAskSeasonResultsFailedMessage (0x100d23dcc / 0x100d23dfc).</summary>
    public sealed class CapitalRaidAskSeasonResultsFailedMessage : PiranhaMessage
    {
        public const int MESSAGE_TYPE = 27772;

        private int m_value144;

        public CapitalRaidAskSeasonResultsFailedMessage() : base(0) { }

        public override short GetMessageType() => MESSAGE_TYPE;

        public override int GetServiceNodeType() => 9;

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
