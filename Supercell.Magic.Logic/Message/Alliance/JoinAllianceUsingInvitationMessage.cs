using Supercell.Magic.Titan.Math;
using Supercell.Magic.Titan.Message;

namespace Supercell.Magic.Logic.Message.Alliance
{
	public class JoinAllianceUsingInvitationMessage : PiranhaMessage
	{
		public const int MESSAGE_TYPE = 19662;

		private LogicLong m_avatarStreamEntryId;
		private LogicLong m_inviterAvatarId;
		private LogicLong m_currentAllianceId;

		public JoinAllianceUsingInvitationMessage() : this(0)
		{
			// JoinAllianceUsingInvitationMessage.
		}

		public JoinAllianceUsingInvitationMessage(short messageVersion) : base(messageVersion)
		{
			// JoinAllianceUsingInvitationMessage.
		}

		public override void Decode()
		{
			base.Decode();

			m_avatarStreamEntryId = m_stream.ReadLong();
			m_inviterAvatarId = m_stream.ReadLong();

			if (m_stream.ReadBoolean())
			{
				m_currentAllianceId = m_stream.ReadLong();
			}
		}

		public override void Encode()
		{
			base.Encode();

			m_stream.WriteLong(m_avatarStreamEntryId);
			m_stream.WriteLong(m_inviterAvatarId);

			if (m_currentAllianceId != null)
			{
				m_stream.WriteBoolean(true);
				m_stream.WriteLong(m_currentAllianceId);
			}
			else
			{
				m_stream.WriteBoolean(false);
			}
		}

		public override short GetMessageType()
		{
			return JoinAllianceUsingInvitationMessage.MESSAGE_TYPE;
		}

		public override int GetServiceNodeType()
		{
			return 10;
		}

		public override void Destruct()
		{
			base.Destruct();

			m_avatarStreamEntryId = null;
			m_inviterAvatarId = null;
			m_currentAllianceId = null;
		}

		public LogicLong GetAvatarStreamEntryId()
		{
			return m_avatarStreamEntryId;
		}

		public void SetAvatarStreamEntryId(LogicLong value)
		{
			m_avatarStreamEntryId = value;
		}

		public LogicLong GetInviterAvatarId()
		{
			return m_inviterAvatarId;
		}

		public void SetInviterAvatarId(LogicLong value)
		{
			m_inviterAvatarId = value;
		}

		public LogicLong GetCurrentAllianceId()
		{
			return m_currentAllianceId;
		}

		public void SetCurrentAllianceId(LogicLong value)
		{
			m_currentAllianceId = value;
		}
	}
}