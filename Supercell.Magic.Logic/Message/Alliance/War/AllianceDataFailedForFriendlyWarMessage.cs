namespace Supercell.Magic.Logic.Message.Alliance.War
{
    using Supercell.Magic.Titan.Math;
    using Supercell.Magic.Titan.Message;

    /// <summary>Game.i64 encode/decode at 0x100c1a764 / 0x100c1a798.</summary>
    public sealed class AllianceDataFailedForFriendlyWarMessage : PiranhaMessage
    {
        public const int MESSAGE_TYPE = 24407;

        private int m_reason;
        private LogicLong m_allianceId;

        public AllianceDataFailedForFriendlyWarMessage() : base(0)
        {
        }

        public override void Decode()
        {
            base.Decode();

            this.m_reason = this.m_stream.ReadInt();
            this.m_allianceId = this.m_stream.ReadLong();
        }

        public override void Encode()
        {
            base.Encode();

            this.m_stream.WriteInt(this.m_reason);
            this.m_stream.WriteLong(this.m_allianceId);
        }

        public override short GetMessageType() => MESSAGE_TYPE;

        public override int GetServiceNodeType() => 11;

        public override void Destruct()
        {
            base.Destruct();

            this.m_reason = 0;
            this.m_allianceId = null;
        }

        public int GetReason() => this.m_reason;

        public void SetReason(int value) => this.m_reason = value;

        public LogicLong GetAllianceId() => this.m_allianceId;

        public void SetAllianceId(LogicLong value) => this.m_allianceId = value;
    }
}
