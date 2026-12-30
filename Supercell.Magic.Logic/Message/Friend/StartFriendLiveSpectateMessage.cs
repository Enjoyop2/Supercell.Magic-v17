using Supercell.Magic.Titan.Math;
using Supercell.Magic.Titan.Message;

namespace Supercell.Magic.Logic.Message.Friend
{
	public class StartFriendLiveSpectateMessage : PiranhaMessage
	{
		public const int MESSAGE_TYPE = 18956;

		private LogicLong m_avatarId;

		public StartFriendLiveSpectateMessage() : this(0)
		{
			// StartFriendLiveSpectateMessage.
		}

		public StartFriendLiveSpectateMessage(short messageVersion) : base(messageVersion)
		{
			// StartFriendLiveSpectateMessage.
		}

		public override void Decode()
		{
			base.Decode();
			m_avatarId = m_stream.ReadLong();
		}

		public override void Encode()
		{
			base.Encode();
			m_stream.WriteLong(m_avatarId);
		}

		public override short GetMessageType()
		{
			return StartFriendLiveSpectateMessage.MESSAGE_TYPE;
		}

		public override int GetServiceNodeType()
		{
			return 26;
		}

		public override void Destruct()
		{
			base.Destruct();

			m_avatarId = null;
		}

		public LogicLong GetAvatarId()
		{
			return m_avatarId;
		}

		public void SetAvatarId(LogicLong value)
		{
			m_avatarId = value;
		}
	}
}