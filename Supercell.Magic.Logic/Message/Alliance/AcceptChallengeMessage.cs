namespace Supercell.Magic.Logic.Message.Alliance
{
    using Supercell.Magic.Titan.Math;
    using Supercell.Magic.Titan.Message;

    // Game.i64 v17.360.13 encode at 0x100ce5eb4.
    public sealed class AcceptChallengeMessage : PiranhaMessage
    {
        public const int MESSAGE_TYPE = 16008;

        private LogicLong m_entryId;
        private int m_layout = -1;

        public AcceptChallengeMessage() : base(0)
        {
        }

        public override short GetMessageType() => MESSAGE_TYPE;

        public override int GetServiceNodeType() => 11;

        public override void Decode()
        {
            base.Decode();
            this.m_entryId = this.m_stream.ReadLong();
            this.m_layout = this.m_stream.ReadInt();
        }

        public override void Encode()
        {
            base.Encode();
            this.m_stream.WriteLong(this.m_entryId);
            this.m_stream.WriteInt(this.m_layout);
        }

        public override void Destruct()
        {
            base.Destruct();
            this.m_entryId = null;
            this.m_layout = -1;
        }

        public void SetEntryId(LogicLong value) => this.m_entryId = value;

        public void SetLayout(int value) => this.m_layout = value;
    }
}
