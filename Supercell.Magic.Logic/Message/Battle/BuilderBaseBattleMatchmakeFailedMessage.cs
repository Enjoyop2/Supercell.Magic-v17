namespace Supercell.Magic.Logic.Message.Battle
{
    using Supercell.Magic.Titan.Message;

    public sealed class BuilderBaseBattleMatchmakeFailedMessage : PiranhaMessage
    {
        public const int MESSAGE_TYPE = 28342;

        private int m_value144;

        public override void Decode()
        {
            this.m_value144 = this.m_stream.ReadVInt();
        }

        public override void Encode()
        {
            this.m_stream.WriteVInt(this.m_value144);
        }

        public BuilderBaseBattleMatchmakeFailedMessage() : base(0)
        {
        }

        public override short GetMessageType() => MESSAGE_TYPE;
        public override int GetServiceNodeType() => 9;
    }
}
