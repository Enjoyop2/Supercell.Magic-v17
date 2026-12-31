namespace Supercell.Magic.Logic.Message.League
{
    using Supercell.Magic.Titan.Math;
    using Supercell.Magic.Titan.Message;

    public sealed class StartLeagueBattleSpectateMessage : PiranhaMessage
    {
        public const int MESSAGE_TYPE = 12945;

        private LogicLong m_attackerId;

        public StartLeagueBattleSpectateMessage() : base(0) { }

        public override int GetMessageType() => MESSAGE_TYPE;

        public override int GetServiceNodeType() => 9;

        public LogicLong GetAttackerId() => this.m_attackerId;

        public void SetAttackerId(LogicLong value) => this.m_attackerId = value;

        public override void Decode()
        {
            base.Decode();
            this.m_attackerId = this.m_stream.ReadBoolean() ? this.m_stream.ReadLong() : null;
        }

        public override void Encode()
        {
            base.Encode();
            this.m_stream.WriteBoolean(this.m_attackerId != null);
            if (this.m_attackerId != null)
                this.m_stream.WriteLong(this.m_attackerId);
        }
    }
}
