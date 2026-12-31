namespace Supercell.Magic.Logic.Message.Home
{
    using Supercell.Magic.Titan.Message;

    public sealed class StartFriendlyScoutFailedMessage : PiranhaMessage
    {
        public const int MESSAGE_TYPE = 24132;

        private int m_reason;

        public StartFriendlyScoutFailedMessage() : base(0)
        {
        }

        public override int GetMessageType() => MESSAGE_TYPE;

        public override int GetServiceNodeType() => 9;

        public override void Decode()
        {
            base.Decode();
            this.m_reason = this.m_stream.ReadInt();
        }

        public override void Encode()
        {
            base.Encode();
            this.m_stream.WriteInt(this.m_reason);
        }

        public override void Destruct()
        {
            base.Destruct();
            this.m_reason = 0;
        }
    }
}
