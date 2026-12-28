namespace Supercell.Magic.Logic.Message.Alliance
{
    using Supercell.Magic.Titan.Message;

    /// <summary>Game.i64 encode at 0x100c4962c.</summary>
    public sealed class AskForAllianceGamesScoreMessage : PiranhaMessage
    {
        public const int MESSAGE_TYPE = 17579;

        private int m_data;

        public AskForAllianceGamesScoreMessage() : base(0)
        {
        }

        public override void Decode()
        {
            base.Decode();
            this.m_data = this.m_stream.ReadInt();
        }

        public override void Encode()
        {
            base.Encode();
            this.m_stream.WriteInt(this.m_data);
        }

        public override short GetMessageType() => MESSAGE_TYPE;

        public override int GetServiceNodeType() => 11;

        public override void Destruct()
        {
            base.Destruct();
            this.m_data = 0;
        }

        public int GetData() => this.m_data;

        public void SetData(int value) => this.m_data = value;
    }
}
