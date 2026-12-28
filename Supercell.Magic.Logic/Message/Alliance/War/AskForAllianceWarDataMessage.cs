namespace Supercell.Magic.Logic.Message.Alliance.War
{
    using Supercell.Magic.Titan.Math;
    using Supercell.Magic.Titan.Message;

    /// <summary>Game.i64 encode/decode at 0x100c4a570 / 0x100c4a5b0.</summary>
    public sealed class AskForAllianceWarDataMessage : PiranhaMessage
    {
        public const int MESSAGE_TYPE = 16833;

        private LogicLong m_allianceId;
        private LogicLong m_warId;
        private int m_value160;

        public AskForAllianceWarDataMessage() : base(0)
        {
        }

        public override void Decode()
        {
            base.Decode();

            this.m_allianceId = this.m_stream.ReadLong();
            this.m_warId = this.m_stream.ReadLong();
            this.m_value160 = this.m_stream.ReadInt();
        }

        public override void Encode()
        {
            base.Encode();

            this.m_stream.WriteLong(this.m_allianceId);
            this.m_stream.WriteLong(this.m_warId);
            this.m_stream.WriteInt(this.m_value160);
        }

        public override short GetMessageType() => MESSAGE_TYPE;

        public override int GetServiceNodeType() => 11;

        public override void Destruct()
        {
            base.Destruct();

            this.m_allianceId = null;
            this.m_warId = null;
            this.m_value160 = 0;
        }

        public LogicLong GetAllianceId() => this.m_allianceId;

        public void SetAllianceId(LogicLong value) => this.m_allianceId = value;

        public LogicLong GetWarId() => this.m_warId;

        public void SetWarId(LogicLong value) => this.m_warId = value;

        public int GetValue160() => this.m_value160;

        public void SetValue160(int value) => this.m_value160 = value;
    }
}
