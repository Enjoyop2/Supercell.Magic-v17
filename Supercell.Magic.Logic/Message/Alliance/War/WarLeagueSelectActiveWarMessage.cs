namespace Supercell.Magic.Logic.Message.Alliance.War
{
    using Supercell.Magic.Titan.Math;
    using Supercell.Magic.Titan.Message;

    /// <summary>Game.i64 encode at 0x100cde3f0.</summary>
    public sealed class WarLeagueSelectActiveWarMessage : PiranhaMessage
    {
        public const int MESSAGE_TYPE = 12900;

        private LogicLong m_targetWarId;

        public WarLeagueSelectActiveWarMessage() : base(0)
        {
        }

        public override void Decode()
        {
            base.Decode();
            this.m_targetWarId = this.m_stream.ReadLong();
        }

        public override void Encode()
        {
            base.Encode();
            this.m_stream.WriteLong(this.m_targetWarId);
        }

        public override short GetMessageType() => MESSAGE_TYPE;

        public override int GetServiceNodeType() => 11;

        public override void Destruct()
        {
            base.Destruct();
            this.m_targetWarId = null;
        }

        public LogicLong GetTargetWarId() => this.m_targetWarId;

        public void SetTargetWarId(LogicLong value) => this.m_targetWarId = value;
    }
}
