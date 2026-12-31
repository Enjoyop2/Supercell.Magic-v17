namespace Supercell.Magic.Logic.Message.Account
{
    using Supercell.Magic.Titan.Message;

    public sealed class SetPlayerAgeMessage : PiranhaMessage
    {
        public const int MESSAGE_TYPE = 14902;

        private int m_age;

        public SetPlayerAgeMessage() : base(0) { }

        public override int GetMessageType() => MESSAGE_TYPE;

        public override int GetServiceNodeType() => 1;

        public int GetAge() => this.m_age;

        public void SetAge(int value) => this.m_age = value;

        public override void Decode()
        {
            base.Decode();
            this.m_age = this.m_stream.ReadVInt();
        }

        public override void Encode()
        {
            base.Encode();
            this.m_stream.WriteVInt(this.m_age);
        }
    }
}
