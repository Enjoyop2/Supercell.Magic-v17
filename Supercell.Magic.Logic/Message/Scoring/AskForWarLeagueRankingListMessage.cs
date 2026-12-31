namespace Supercell.Magic.Logic.Message.Scoring
{
    using Supercell.Magic.Titan.Math;
    using Supercell.Magic.Titan.Message;

    public sealed class AskForWarLeagueRankingListMessage : PiranhaMessage
    {
        public const int MESSAGE_TYPE = 12866;

        private LogicLong m_allianceId;

        public AskForWarLeagueRankingListMessage() : base(0)
        {
        }

        public override void Decode()
        {
            base.Decode();
            if (this.m_stream.ReadBoolean())
            {
                this.m_allianceId = this.m_stream.ReadLong();
            }
        }

        public override void Encode()
        {
            base.Encode();
            this.m_stream.WriteBoolean(this.m_allianceId != null);
            if (this.m_allianceId != null)
            {
                this.m_stream.WriteLong(this.m_allianceId);
            }
        }

        public override int GetMessageType() => MESSAGE_TYPE;

        public override int GetServiceNodeType() => 49;

        public override void Destruct()
        {
            base.Destruct();
            this.m_allianceId = null;
        }

        public LogicLong GetAllianceId() => this.m_allianceId;

        public void SetAllianceId(LogicLong value) => this.m_allianceId = value;
    }
}
