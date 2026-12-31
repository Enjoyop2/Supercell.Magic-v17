namespace Supercell.Magic.Logic.Message.Battle
{
    using Supercell.Magic.Titan.Message;

    public sealed class BuilderBaseBattleMatchmakeFailedMessage : PiranhaMessage
    {
        public const int MESSAGE_TYPE = 25374;

        private int m_reason;

        public override void Decode()
        {
            this.m_reason = this.m_stream.ReadVInt();
        }

        public override void Encode()
        {
            this.m_stream.WriteVInt(this.m_reason);
        }

        public BuilderBaseBattleMatchmakeFailedMessage() : base(0)
        {
        }

        public override int GetMessageType() => MESSAGE_TYPE;
        public override int GetServiceNodeType() => 9;
    }
}
