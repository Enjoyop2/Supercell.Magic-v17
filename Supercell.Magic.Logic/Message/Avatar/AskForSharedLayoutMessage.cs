namespace Supercell.Magic.Logic.Message.Avatar
{
    using Supercell.Magic.Titan.Message;

    public sealed class AskForSharedLayoutMessage : PiranhaMessage
    {
        public const int MESSAGE_TYPE = 19603;

        private string m_layoutShareCode;

        public AskForSharedLayoutMessage() : base(0) { }

        public override int GetMessageType() => MESSAGE_TYPE;

        public override int GetServiceNodeType() => 9;

        public string GetLayoutShareCode() => this.m_layoutShareCode;

        public void SetLayoutShareCode(string value) => this.m_layoutShareCode = value;

        public override void Decode()
        {
            base.Decode();
            this.m_layoutShareCode = this.m_stream.ReadString(900000);
        }

        public override void Encode()
        {
            base.Encode();
            this.m_stream.WriteString(this.m_layoutShareCode);
        }
    }
}
