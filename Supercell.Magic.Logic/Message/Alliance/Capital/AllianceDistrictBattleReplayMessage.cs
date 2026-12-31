namespace Supercell.Magic.Logic.Message.Alliance.Capital
{
    using Supercell.Magic.Logic.Message.Battle;
    using Supercell.Magic.Titan.Math;

    public sealed class AllianceDistrictBattleReplayMessage : BaseBattleRequestMessage
    {
        public const int MESSAGE_TYPE = 11169;

        private LogicLong m_entryId;
        private LogicLong m_raidId;

        public AllianceDistrictBattleReplayMessage() : base(0) { }

        public override int GetMessageType() => MESSAGE_TYPE;

        public override int GetServiceNodeType() => 11;

        public LogicLong GetEntryId() => this.m_entryId;

        public void SetEntryId(LogicLong value) => this.m_entryId = value;

        public LogicLong GetRaidId() => this.m_raidId;

        public void SetRaidId(LogicLong value) => this.m_raidId = value;

        public override void Decode()
        {
            base.Decode();
            this.m_entryId = this.m_stream.ReadBoolean() ? this.m_stream.ReadLong() : null;
            this.m_raidId = this.m_stream.ReadBoolean() ? this.m_stream.ReadLong() : null;
        }

        public override void Encode()
        {
            base.Encode();
            this.m_stream.WriteBoolean(this.m_entryId != null);
            if (this.m_entryId != null)
                this.m_stream.WriteLong(this.m_entryId);
            this.m_stream.WriteBoolean(this.m_raidId != null);
            if (this.m_raidId != null)
                this.m_stream.WriteLong(this.m_raidId);
        }
    }
}
