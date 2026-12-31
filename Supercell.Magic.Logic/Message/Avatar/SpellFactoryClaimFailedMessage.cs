namespace Supercell.Magic.Logic.Message.Avatar
{
    using Supercell.Magic.Titan.Message;

    public sealed class SpellFactoryClaimFailedMessage : PiranhaMessage
    {
        public const int MESSAGE_TYPE = 26074;

        private string m_value152 = string.Empty;
        private int m_value144;

        public SpellFactoryClaimFailedMessage() : base(0) { }

        public override int GetMessageType() => MESSAGE_TYPE;

        public override int GetServiceNodeType() => 9;

        public string GetValue152() => this.m_value152;

        public void SetValue152(string value) => this.m_value152 = value;

        public int GetValue144() => this.m_value144;

        public void SetValue144(int value) => this.m_value144 = value;

        public override void Decode()
        {
            base.Decode();
            this.m_value152 = this.m_stream.ReadStringReference(2048) ?? string.Empty;
            this.m_value144 = this.m_stream.ReadVInt();
        }

        public override void Encode()
        {
            base.Encode();
            this.m_stream.WriteStringReference(this.m_value152);
            this.m_stream.WriteVInt(this.m_value144);
        }
    }
}
