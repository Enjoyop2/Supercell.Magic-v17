namespace Supercell.Magic.Logic.Message.Alliance
{
    using Supercell.Magic.Titan.Message;

    // Game.i64 v17.360.13 encode at 0x100cf800c.
    public sealed class RespondToChallengeErrorMessage : PiranhaMessage
    {
        public const int MESSAGE_TYPE = 23069;

        private int m_value144;

        public RespondToChallengeErrorMessage() : base(0)
        {
        }

        public override short GetMessageType() => MESSAGE_TYPE;

        public override int GetServiceNodeType() => 11;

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

        public override void Destruct()
        {
            base.Destruct();
            this.m_value144 = 0;
        }
    }
}
