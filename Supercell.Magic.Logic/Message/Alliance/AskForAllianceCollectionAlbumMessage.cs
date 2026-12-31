namespace Supercell.Magic.Logic.Message.Alliance
{
    using Supercell.Magic.Titan.Math;
    using Supercell.Magic.Titan.Message;

    public sealed class AskForAllianceCollectionAlbumMessage : PiranhaMessage
    {
        public const int MESSAGE_TYPE = 14134;

        private int m_seasonId = -1;
        private LogicLong m_avatarId;

        public AskForAllianceCollectionAlbumMessage() : base(0) { }

        public override int GetMessageType() => MESSAGE_TYPE;

        public override int GetServiceNodeType() => 9;

        public int GetSeasonId() => this.m_seasonId;

        public void SetSeasonId(int value) => this.m_seasonId = value;

        public LogicLong GetAvatarId() => this.m_avatarId;

        public void SetAvatarId(LogicLong value) => this.m_avatarId = value;

        public override void Decode()
        {
            base.Decode();
            this.m_seasonId = this.m_stream.ReadVInt();
            this.m_avatarId = this.m_stream.ReadBoolean() ? this.m_stream.ReadLong() : null;
        }

        public override void Encode()
        {
            base.Encode();
            this.m_stream.WriteVInt(this.m_seasonId);
            this.m_stream.WriteBoolean(this.m_avatarId != null);
            if (this.m_avatarId != null)
                this.m_stream.WriteLong(this.m_avatarId);
        }
    }
}
