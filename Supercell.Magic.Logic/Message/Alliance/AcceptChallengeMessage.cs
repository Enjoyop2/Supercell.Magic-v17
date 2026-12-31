namespace Supercell.Magic.Logic.Message.Alliance
{
    using Supercell.Magic.Titan.Math;
    using Supercell.Magic.Titan.Message;

    public sealed class AcceptChallengeMessage : PiranhaMessage
    {
        private bool m_value144;

        public const int MESSAGE_TYPE = 16008;

        private LogicLong m_entryId;
        private int m_layout = -1;

        public AcceptChallengeMessage() : base(0)
        {
        }

        public override int GetMessageType() => MESSAGE_TYPE;

        public override int GetServiceNodeType() => 11;

        public override void Decode()
        {
            base.Decode();
            this.m_value144 = this.m_stream.ReadBoolean();
            this.m_entryId = this.m_stream.ReadLong();
            this.m_layout = this.m_stream.ReadInt();
        }

        public override void Encode()
        {
            base.Encode();
            this.m_stream.WriteBoolean(this.m_value144);
            this.m_stream.WriteLong(this.m_entryId);
            this.m_stream.WriteInt(this.m_layout);
        }

        public override void Destruct()
        {
            base.Destruct();
            this.m_value144 = false;
            this.m_entryId = null;
            this.m_layout = -1;
        }

        public void SetEntryId(LogicLong value) => this.m_entryId = value;

        public void SetLayout(int value) => this.m_layout = value;

        public bool GetValue144() => this.m_value144;
        public void SetValue144(bool value) => this.m_value144 = value;
    }
}
