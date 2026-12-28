namespace Supercell.Magic.Logic.Message.Alliance.Capital
{
    using Supercell.Magic.Titan.Message;

    /// <summary>v17.360.13 StartAllianceDistrictChallengeFailedMessage (0x100c695ac / 0x100c695dc).</summary>
    public sealed class StartAllianceDistrictChallengeFailedMessage : PiranhaMessage
    {
        public const int MESSAGE_TYPE = 20077;

        private int m_value144;

        public StartAllianceDistrictChallengeFailedMessage() : base(0) { }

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
