namespace Supercell.Magic.Logic.Message.Avatar.Attack
{
    using Supercell.Magic.Titan.Math;
    using Supercell.Magic.Titan.Message;

    public sealed class StartFriendlyChallengeReplayMessage : PiranhaMessage
    {
        public const int MESSAGE_TYPE = 15044;

        private int m_value160;
        private LogicLong m_value144;
        private LogicLong m_value152;

        public StartFriendlyChallengeReplayMessage() : base(0) { }

        public override int GetMessageType() => MESSAGE_TYPE;

        public override int GetServiceNodeType() => 9;

        public int GetValue160() => this.m_value160;

        public void SetValue160(int value) => this.m_value160 = value;

        public LogicLong GetValue144() => this.m_value144;

        public void SetValue144(LogicLong value) => this.m_value144 = value;

        public LogicLong GetValue152() => this.m_value152;

        public void SetValue152(LogicLong value) => this.m_value152 = value;

        public override void Decode()
        {
            base.Decode();
            this.m_value160 = this.m_stream.ReadVInt();
            this.m_value144 = this.m_stream.ReadBoolean() ? this.m_stream.ReadLong() : null;
            this.m_value152 = this.m_stream.ReadBoolean() ? this.m_stream.ReadLong() : null;
        }

        public override void Encode()
        {
            base.Encode();
            this.m_stream.WriteVInt(this.m_value160);
            this.m_stream.WriteBoolean(this.m_value144 != null);
            if (this.m_value144 != null)
                this.m_stream.WriteLong(this.m_value144);
            this.m_stream.WriteBoolean(this.m_value152 != null);
            if (this.m_value152 != null)
                this.m_stream.WriteLong(this.m_value152);
        }
    }
}
