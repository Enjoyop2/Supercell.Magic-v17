namespace Supercell.Magic.Logic.Message.Account
{
    using Supercell.Magic.Titan.Message;

    public sealed class AdUpdateConversionValueMessage : PiranhaMessage
    {
        public const int MESSAGE_TYPE = 40000;

        private int m_conversionValue;

        public AdUpdateConversionValueMessage() : base(0) { }

        public override int GetMessageType() => MESSAGE_TYPE;

        public override int GetServiceNodeType() => 1;

        public int GetConversionValue() => this.m_conversionValue;

        public void SetConversionValue(int value) => this.m_conversionValue = value;

        public override void Decode()
        {
            base.Decode();
            this.m_conversionValue = this.m_stream.ReadInt();
        }

        public override void Encode()
        {
            base.Encode();
            this.m_stream.WriteInt(this.m_conversionValue);
        }
    }
}
