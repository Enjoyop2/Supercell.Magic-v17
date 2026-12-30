using Supercell.Magic.Titan.Math;
using Supercell.Magic.Titan.Message;

namespace Supercell.Magic.Logic.Message.Alliance
{
	public sealed class SendAllianceInvitationToFriendMessage : PiranhaMessage
	{
		public const int MESSAGE_TYPE = 19576;

		private LogicLong m_avatarId;
		private string s_facebookId;
		private string s_gameCenterId;
		private string s_openId;

		public SendAllianceInvitationToFriendMessage() : base(0) { }

		public override void Decode()
		{
			base.Decode();
			m_avatarId = m_stream.ReadLong();
			s_facebookId = m_stream.ReadString(900000);
			s_gameCenterId = m_stream.ReadString(900000);
			s_openId = m_stream.ReadString(900000);
		}

		public override void Encode()
		{
			base.Encode();
			m_stream.WriteLong(m_avatarId);
			m_stream.WriteString(s_facebookId);
			m_stream.WriteString(s_gameCenterId);
			m_stream.WriteString(s_openId);
		}

		public override short GetMessageType() => MESSAGE_TYPE;

		public override int GetServiceNodeType() => 26;

		public LogicLong GetAvatarId() => m_avatarId;
		public void SetAvatarId(LogicLong value) => m_avatarId = value;
		public string GetFacebookId() => s_facebookId;
		public void SetFacebookId(string value) => s_facebookId = value;
		public string GetGameCenterId() => s_gameCenterId;
		public void SetGameCenterId(string value) => s_gameCenterId = value;
		public string GetOpenId() => s_openId;
		public void SetOpenId(string value) => s_openId = value;
	}
}