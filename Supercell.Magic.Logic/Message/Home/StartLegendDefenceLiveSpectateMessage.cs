namespace Supercell.Magic.Logic.Message.Home
{
    using Supercell.Magic.Titan.Math;
    using Supercell.Magic.Titan.Message;

    public sealed class StartLegendDefenceLiveSpectateMessage : PiranhaMessage
    {
        public const int MESSAGE_TYPE = 18958;

        private LogicLong m_attackerAvatarId;

        public StartLegendDefenceLiveSpectateMessage() : base(0)
        {
        }

        public override void Decode()
        {
            base.Decode();
            this.m_attackerAvatarId = this.m_stream.ReadLong();
        }

        public override void Encode()
        {
            base.Encode();
            this.m_stream.WriteLong(this.m_attackerAvatarId);
        }

        public void SetAttackerAvatarId(LogicLong id)
        {
            this.m_attackerAvatarId = id;
        }

        public override int GetMessageType()
        {
            return StartLegendDefenceLiveSpectateMessage.MESSAGE_TYPE;
        }

        public override int GetServiceNodeType()
        {
            return 9;
        }

        public override void Destruct()
        {
            base.Destruct();
            this.m_attackerAvatarId = null;
        }
    }
}
