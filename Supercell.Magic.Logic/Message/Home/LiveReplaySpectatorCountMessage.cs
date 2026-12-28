namespace Supercell.Magic.Logic.Message.Home
{
    using Supercell.Magic.Titan.Message;

    // Game.i64 v17.360.13 encode at 0x100da0994.
    public sealed class LiveReplaySpectatorCountMessage : PiranhaMessage
    {
        public const int MESSAGE_TYPE = 24462;

        private int m_attackerSpectatorCount;
        private int m_defenderSpectatorCount;

        public LiveReplaySpectatorCountMessage() : base(0)
        {
        }

        public override short GetMessageType() => MESSAGE_TYPE;

        public override int GetServiceNodeType() => 10;

        public override void Decode()
        {
            base.Decode();
            this.m_attackerSpectatorCount = this.m_stream.ReadInt();
            this.m_defenderSpectatorCount = this.m_stream.ReadInt();
        }

        public override void Encode()
        {
            base.Encode();
            this.m_stream.WriteInt(this.m_attackerSpectatorCount);
            this.m_stream.WriteInt(this.m_defenderSpectatorCount);
        }

        public override void Destruct()
        {
            base.Destruct();
            this.m_attackerSpectatorCount = 0;
            this.m_defenderSpectatorCount = 0;
        }

        public int GetAttackerSpectatorCount() => this.m_attackerSpectatorCount;

        public int GetDefenderSpectatorCount() => this.m_defenderSpectatorCount;
    }
}
