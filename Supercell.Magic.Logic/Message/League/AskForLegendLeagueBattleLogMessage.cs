namespace Supercell.Magic.Logic.Message.League
{
    using Supercell.Magic.Titan.Message;

    public sealed class AskForLegendLeagueBattleLogMessage : PiranhaMessage
    {
        public const int MESSAGE_TYPE = 11929;

        private long m_seasonId;

        public AskForLegendLeagueBattleLogMessage() : base(0) { }

        public override int GetMessageType() => MESSAGE_TYPE;

        public override int GetServiceNodeType() => 78;

        public long GetSeasonId() => this.m_seasonId;

        public void SetSeasonId(long value) => this.m_seasonId = value;

        public override void Decode()
        {
            base.Decode();
            this.m_seasonId = this.m_stream.ReadVLong();
        }

        public override void Encode()
        {
            base.Encode();
            this.m_stream.WriteVLong(this.m_seasonId);
        }
    }
}
