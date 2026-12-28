namespace Supercell.Magic.Logic.Message.Alliance.Capital
{
    using Supercell.Magic.Titan.Message;

    /// <summary>v17.360.13 ExitOwnAllianceDistrictMessage (0x100d57350 / 0x100d57380).</summary>
    public sealed class ExitOwnAllianceDistrictMessage : PiranhaMessage
    {
        public const int MESSAGE_TYPE = 28737;

        private int m_value144;

        public ExitOwnAllianceDistrictMessage() : base(0) { }

        public override short GetMessageType() => MESSAGE_TYPE;

        public override int GetServiceNodeType() => 55;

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
