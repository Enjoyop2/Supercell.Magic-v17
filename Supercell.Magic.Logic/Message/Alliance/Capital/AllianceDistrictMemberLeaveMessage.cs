namespace Supercell.Magic.Logic.Message.Alliance.Capital
{
    using Supercell.Magic.Titan.Math;
    using Supercell.Magic.Titan.Message;

    public sealed class AllianceDistrictMemberLeaveMessage : PiranhaMessage
    {
        public const int MESSAGE_TYPE = 20390;

        private LogicLong m_avatarId;

        public AllianceDistrictMemberLeaveMessage() : base(0) { }

        public override int GetMessageType() => MESSAGE_TYPE;

        public override int GetServiceNodeType() => 55;

        public LogicLong GetAvatarId() => this.m_avatarId;

        public void SetAvatarId(LogicLong value) => this.m_avatarId = value;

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
    }
}
