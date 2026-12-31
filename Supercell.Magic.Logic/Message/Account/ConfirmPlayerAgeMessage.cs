namespace Supercell.Magic.Logic.Message.Account
{
    using Supercell.Magic.Titan.Message;

    public sealed class ConfirmPlayerAgeMessage : PiranhaMessage
    {
        public const int MESSAGE_TYPE = 14904;

        private bool m_ageConfirmed;

        public ConfirmPlayerAgeMessage() : base(0) { }

        public override int GetMessageType() => MESSAGE_TYPE;

        public override int GetServiceNodeType() => 1;

        public bool IsAgeConfirmed() => this.m_ageConfirmed;

        public void SetAgeConfirmed(bool value) => this.m_ageConfirmed = value;

        public override void Decode()
        {
            base.Decode();
            this.m_ageConfirmed = this.m_stream.ReadBoolean();
        }

        public override void Encode()
        {
            base.Encode();
            this.m_stream.WriteBoolean(this.m_ageConfirmed);
        }
    }
}
