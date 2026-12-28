namespace Supercell.Magic.Logic.Message.Alliance
{
    using Supercell.Magic.Titan.Math;
    using Supercell.Magic.Titan.Message;

    // Game.i64 v17.360.13 encode at 0x100c39880.
    public sealed class AllianceStartMemberLiveSpectateMessage : PiranhaMessage
    {
        public const int MESSAGE_TYPE = 17786;

        private LogicLong m_avatarId;

        public AllianceStartMemberLiveSpectateMessage() : base(0)
        {
        }

        public override short GetMessageType() => MESSAGE_TYPE;

        public override int GetServiceNodeType() => 11;

        public override void Decode()
        {
            base.Decode();
            this.m_avatarId = this.m_stream.ReadLong();
        }

        public override void Encode()
        {
            base.Encode();
            this.m_stream.WriteLong(this.m_avatarId);
        }

        public override void Destruct()
        {
            base.Destruct();
            this.m_avatarId = null;
        }

        public void SetAvatarId(LogicLong value) => this.m_avatarId = value;
    }
}
