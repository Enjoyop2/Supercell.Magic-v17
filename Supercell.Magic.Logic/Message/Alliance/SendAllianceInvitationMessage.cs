using Supercell.Magic.Titan.Math;
using Supercell.Magic.Titan.Message;

namespace Supercell.Magic.Logic.Message.Alliance
{
	public class SendAllianceInvitationMessage : PiranhaMessage
	{
		public const int MESSAGE_TYPE = 11720;

		private LogicLong m_avatarId;
		private string m_inviteSource;

		public SendAllianceInvitationMessage() : this(0)
		{
			// SendAllianceInvitationMessage.
		}

		public SendAllianceInvitationMessage(short messageVersion) : base(messageVersion)
		{
			// SendAllianceInvitationMessage.
		}

		public override void Decode()
		{
			base.Decode();

			m_avatarId = m_stream.ReadLong();
			m_inviteSource = m_stream.ReadString(900000);
		}

		public override void Encode()
		{
			base.Encode();

			m_stream.WriteLong(m_avatarId);
			m_stream.WriteString(m_inviteSource);
		}

		public override short GetMessageType()
		{
			return SendAllianceInvitationMessage.MESSAGE_TYPE;
		}

		public override int GetServiceNodeType()
		{
			return 11;
		}

		public override void Destruct()
		{
			base.Destruct();

			m_avatarId = null;
			m_inviteSource = null;
		}

		public LogicLong GetAvatarId()
		{
			return m_avatarId;
		}

		public void SetAvatarId(LogicLong value)
		{
			m_avatarId = value;
		}

		public string GetInviteSource()
		{
			return m_inviteSource;
		}

		public void SetInviteSource(string value)
		{
			m_inviteSource = value;
		}
	}
}