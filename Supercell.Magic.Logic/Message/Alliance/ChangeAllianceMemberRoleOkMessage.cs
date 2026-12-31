namespace Supercell.Magic.Logic.Message.Alliance
{
    using Supercell.Magic.Titan.Math;
    using Supercell.Magic.Titan.Message;

    public sealed class ChangeAllianceMemberRoleOkMessage : PiranhaMessage
    {
        public const int MESSAGE_TYPE = 26212;

        private LogicLong m_avatarId = new LogicLong();
        private int m_role;

        public ChangeAllianceMemberRoleOkMessage() : base(0) { }

        public override int GetMessageType() => MESSAGE_TYPE;

        public override int GetServiceNodeType() => 11;

        public LogicLong GetAvatarId() => this.m_avatarId;

        public void SetAvatarId(LogicLong value) => this.m_avatarId = value;

        public int GetRole() => this.m_role;

        public void SetRole(int value) => this.m_role = value;

        public override void Decode()
        {
            base.Decode();
            this.m_avatarId = this.m_stream.ReadLong();
            this.m_role = this.m_stream.ReadInt();
        }

        public override void Encode()
        {
            base.Encode();
            this.m_stream.WriteLong(this.m_avatarId);
            this.m_stream.WriteInt(this.m_role);
        }
    }
}
