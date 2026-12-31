namespace Supercell.Magic.Logic.Message.Alliance
{
    using Supercell.Magic.Titan.Math;
    using Supercell.Magic.Titan.Message;

    public sealed class ChangeAllianceMemberRoleDebugMessage : PiranhaMessage
    {
        public const int MESSAGE_TYPE = 15922;

        private int m_role;
        private LogicLong m_avatarId;

        public ChangeAllianceMemberRoleDebugMessage() : base(0) { }

        public override int GetMessageType() => MESSAGE_TYPE;

        public override int GetServiceNodeType() => 11;

        public int GetRole() => this.m_role;

        public void SetRole(int value) => this.m_role = value;

        public LogicLong GetAvatarId() => this.m_avatarId;

        public void SetAvatarId(LogicLong value) => this.m_avatarId = value;

        public override void Decode()
        {
            base.Decode();
            this.m_role = this.m_stream.ReadVInt();
            this.m_avatarId = this.m_stream.ReadBoolean() ? this.m_stream.ReadLong() : null;
        }

        public override void Encode()
        {
            base.Encode();
            this.m_stream.WriteVInt(this.m_role);
            this.m_stream.WriteBoolean(this.m_avatarId != null);
            if (this.m_avatarId != null)
                this.m_stream.WriteLong(this.m_avatarId);
        }
    }
}
