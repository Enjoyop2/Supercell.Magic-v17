using Supercell.Magic.Logic.Avatar;
using Supercell.Magic.Titan.Math;
using Supercell.Magic.Titan.Message;

namespace Supercell.Magic.Logic.Message.Alliance
{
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

			m_memberAvatarId = m_stream.ReadLong();
			m_newRole = (LogicAvatarAllianceRole)m_stream.ReadInt();
		}

		public override void Encode()
		{
			base.Encode();

			m_stream.WriteLong(m_memberAvatarId);
			m_stream.WriteInt((int)m_newRole);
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

			m_memberAvatarId = null;
			m_newRole = 0;
		}

		public LogicLong RemoveMemberAvatarId()
		{
			LogicLong tmp = m_memberAvatarId;
			m_memberAvatarId = null;
			return tmp;
		}

		public void SetMemberAvatarId(LogicLong value)
		{
			m_memberAvatarId = value;
		}

		public LogicAvatarAllianceRole GetNewRole()
		{
			return m_newRole;
		}

		public void SetNewRole(LogicAvatarAllianceRole value)
		{
			m_newRole = value;
		}
	}
}