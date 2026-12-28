namespace Supercell.Magic.Logic.Message.Scoring
{
    using Supercell.Magic.Titan.Math;
    using Supercell.Magic.Titan.Message;

    /// <summary>v17.360.13, AskForLastAvatarTournamentResultsMessage::encode at 0x100dd3488.</summary>
    public sealed class AskForLastAvatarTournamentResultsMessage : PiranhaMessage
    {
        public const int MESSAGE_TYPE = 12461;

        private LogicLong m_avatarId;

        public AskForLastAvatarTournamentResultsMessage() : base(0)
        {
        }

        public override void Decode()
        {
            base.Decode();
            if (this.m_stream.ReadBoolean())
                this.m_avatarId = this.m_stream.ReadLong();
        }

        public override void Encode()
        {
            base.Encode();
            this.m_stream.WriteBoolean(this.m_avatarId != null);
            if (this.m_avatarId != null)
                this.m_stream.WriteLong(this.m_avatarId);
        }

        public void SetAvatarId(LogicLong id)
        {
            this.m_avatarId = id;
        }

        public override short GetMessageType()
        {
            return AskForLastAvatarTournamentResultsMessage.MESSAGE_TYPE;
        }

        public override int GetServiceNodeType()
        {
            return 13;
        }

        public override void Destruct()
        {
            base.Destruct();
            this.m_avatarId = null;
        }
    }
}
