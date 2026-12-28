namespace Supercell.Magic.Logic.Message.Battle
{
    using Supercell.Magic.Titan.Message;

    public sealed class Village2AttackAvatarFailedMessage : PiranhaMessage
    {
        public const int MESSAGE_TYPE = 24336;

        private int m_failureCode;

        public override void Decode()
        {
            this.m_failureCode = this.m_stream.ReadInt();
        }

        public override void Encode()
        {
            this.m_stream.WriteInt(this.m_failureCode);
        }

        public int GetFailureCode() => this.m_failureCode;

        public void SetFailureCode(int value)
        {
            this.m_failureCode = value;
        }

        public override void Destruct()
        {
            this.m_failureCode = 0;
            base.Destruct();
        }

        public Village2AttackAvatarFailedMessage() : base(0)
        {
        }

        public override short GetMessageType() => MESSAGE_TYPE;
        public override int GetServiceNodeType() => 9;
    }
}
