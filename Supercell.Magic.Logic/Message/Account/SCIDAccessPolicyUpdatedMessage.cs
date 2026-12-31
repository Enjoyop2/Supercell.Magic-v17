namespace Supercell.Magic.Logic.Message.Account
{
    using Supercell.Magic.Titan.Message;

    public sealed class SCIDAccessPolicyUpdatedMessage : PiranhaMessage
    {
        public const int MESSAGE_TYPE = 29901;

        private SCIDAccessPolicy m_accessPolicy = new SCIDAccessPolicy();
        private byte[] m_value152;

        public SCIDAccessPolicyUpdatedMessage() : base(0) { }

        public override int GetMessageType() => MESSAGE_TYPE;

        public override int GetServiceNodeType() => 9;

        public SCIDAccessPolicy GetAccessPolicy() => this.m_accessPolicy;
        public void SetAccessPolicy(SCIDAccessPolicy value) => this.m_accessPolicy = value;

        public byte[] GetValue152() => this.m_value152;
        public void SetValue152(byte[] value) => this.m_value152 = value;

        public override void Decode()
        {
            base.Decode();
            this.m_accessPolicy = new SCIDAccessPolicy();
            this.m_accessPolicy.Decode(this.m_stream);
            this.m_value152 = this.m_stream.ReadBytes(this.m_stream.ReadBytesLength(), 900000);
        }

        public override void Encode()
        {
            base.Encode();
            this.m_accessPolicy.Encode(this.m_stream);
            this.m_stream.WriteBytes(this.m_value152, this.m_value152?.Length ?? -1);
        }
    }
}
