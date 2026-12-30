using Supercell.Magic.Titan.Math;
using Supercell.Magic.Titan.Message;

namespace Supercell.Magic.Logic.Message.Alliance
{
	public sealed class SendAllianceInvitationToFriendMessage : PiranhaMessage
	{
		public const int MESSAGE_TYPE = 19576;

		private LogicLong m_avatarId;
		private string m_facebookId;
		private string m_gameCenterId;
		private string m_openId;

		public SendAllianceInvitationToFriendMessage() : base(0) { }

		public override void Decode()
		{
			base.Decode();
			m_avatarId = m_stream.ReadLong();
			m_facebookId = m_stream.ReadString(900000);
			m_gameCenterId = m_stream.ReadString(900000);
			m_openId = m_stream.ReadString(900000);
		}

		public override void Encode()
		{
			base.Encode();
			m_stream.WriteLong(m_avatarId);
			m_stream.WriteString(m_facebookId);
			m_stream.WriteString(m_gameCenterId);
			m_stream.WriteString(m_openId);
		}

		public override short GetMessageType() => MESSAGE_TYPE;

		public override int GetServiceNodeType() => 26;

		public LogicLong GetAvatarId() => m_avatarId;
		public void SetAvatarId(LogicLong value) => m_avatarId = value;
		public string GetFacebookId() => m_facebookId;
		public void SetFacebookId(string value) => m_facebookId = value;
		public string GetGameCenterId() => m_gameCenterId;
		public void SetGameCenterId(string value) => m_gameCenterId = value;
		public string GetOpenId() => m_openId;
		public void SetOpenId(string value) => m_openId = value;
	}
}