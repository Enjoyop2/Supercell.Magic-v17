namespace Supercell.Magic.Logic.Message.Alliance.War
{
    using Supercell.Magic.Titan.Math;
    using Supercell.Magic.Titan.Message;

    /// <summary>Game.i64 encode/decode at 0x100c4b530 / 0x100c4b558.</summary>
    public sealed class AskForAllianceWarHistoryMessage : PiranhaMessage
    {
        public const int MESSAGE_TYPE = 18622;

        private LogicLong m_allianceId;

        public AskForAllianceWarHistoryMessage() : base(0)
        {
        }

        public override void Decode()
        {
            base.Decode();

            this.m_allianceId = this.m_stream.ReadLong();
        }

        public override void Encode()
        {
            base.Encode();

            this.m_stream.WriteLong(this.m_allianceId);
        }

        public override short GetMessageType() => MESSAGE_TYPE;

        public override int GetServiceNodeType() => 11;

        public override void Destruct()
        {
            base.Destruct();

            this.m_allianceId = null;
        }

        public LogicLong GetAllianceId() => this.m_allianceId;

        public void SetAllianceId(LogicLong value) => this.m_allianceId = value;
    }
}
