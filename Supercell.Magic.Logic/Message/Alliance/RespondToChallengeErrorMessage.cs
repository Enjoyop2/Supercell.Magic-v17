namespace Supercell.Magic.Logic.Message.Alliance
{
    using Supercell.Magic.Titan.Message;

    public sealed class RespondToChallengeErrorMessage : PiranhaMessage
    {
        public const int MESSAGE_TYPE = 23069;

        private int m_errorCode;

        public RespondToChallengeErrorMessage() : base(0)
        {
        }

        public override int GetMessageType() => MESSAGE_TYPE;

        public override int GetServiceNodeType() => 11;

        public override void Decode()
        {
            base.Decode();
            this.m_errorCode = this.m_stream.ReadVInt();
        }

        public override void Encode()
        {
            base.Encode();
            this.m_stream.WriteVInt(this.m_errorCode);
        }

        public override void Destruct()
        {
            base.Destruct();
            this.m_errorCode = 0;
        }
    }
}
