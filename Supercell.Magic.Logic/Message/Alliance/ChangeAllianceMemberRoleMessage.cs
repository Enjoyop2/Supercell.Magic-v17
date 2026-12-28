namespace Supercell.Magic.Logic.Message.Alliance
{
    using Supercell.Magic.Logic.Avatar;
    using Supercell.Magic.Titan.Math;
    using Supercell.Magic.Titan.Message;

    public class ChangeAllianceMemberRoleMessage : PiranhaMessage
    {
        public const int MESSAGE_TYPE = 19038;

        private LogicLong m_memberAvatarId;
        private LogicAvatarAllianceRole m_newRole;

        public ChangeAllianceMemberRoleMessage() : this(0)
        {
            // ChangeAllianceMemberRoleMessage.
        }

        public ChangeAllianceMemberRoleMessage(short messageVersion) : base(messageVersion)
        {
            // ChangeAllianceMemberRoleMessage.
        }

        public override void Decode()
        {
            base.Decode();

            this.m_memberAvatarId = this.m_stream.ReadLong();
            this.m_newRole = (LogicAvatarAllianceRole) this.m_stream.ReadInt();
        }

        public override void Encode()
        {
            base.Encode();

            this.m_stream.WriteLong(this.m_memberAvatarId);
            this.m_stream.WriteInt((int) this.m_newRole);
        }

        public override short GetMessageType()
        {
            return ChangeAllianceMemberRoleMessage.MESSAGE_TYPE;
        }

        public override int GetServiceNodeType()
        {
            return 11;
        }

        public override void Destruct()
        {
            base.Destruct();

            this.m_memberAvatarId = null;
            this.m_newRole = 0;
        }

        public LogicLong RemoveMemberAvatarId()
        {
            LogicLong tmp = this.m_memberAvatarId;
            this.m_memberAvatarId = null;
            return tmp;
        }

        public void SetMemberAvatarId(LogicLong value)
        {
            this.m_memberAvatarId = value;
        }

        public LogicAvatarAllianceRole GetNewRole()
        {
            return this.m_newRole;
        }

        public void SetNewRole(LogicAvatarAllianceRole value)
        {
            this.m_newRole = value;
        }
    }
}