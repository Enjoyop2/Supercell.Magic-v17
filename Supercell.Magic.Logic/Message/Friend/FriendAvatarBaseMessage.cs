using Supercell.Magic.Titan.Math;
using Supercell.Magic.Titan.Message;

namespace Supercell.Magic.Logic.Message.Friend
{
	public class FriendAvatarBaseMessage : PiranhaMessage
	{
		private int i_avatarIdHigh;
		private int i_avatarIdLow;

		public FriendAvatarBaseMessage() : this(0)
		{
			// FriendAvatarBaseMessage.
		}

		public FriendAvatarBaseMessage(short messageVersion) : base(messageVersion)
		{
			// FriendAvatarBaseMessage.
		}

		public override void Decode()
		{
			base.Decode();

			i_avatarIdHigh = m_stream.ReadInt();
			i_avatarIdLow = m_stream.ReadInt();
		}

		public override void Encode()
		{
			base.Encode();

			m_stream.WriteInt(i_avatarIdHigh);
			m_stream.WriteInt(i_avatarIdLow);
		}

		public override int GetServiceNodeType()
		{
			return 26;
		}

		public override void Destruct()
		{
			base.Destruct();

			i_avatarIdHigh = 0;
			i_avatarIdLow = 0;
		}

		public LogicLong GetAvatarId()
		{
			return new LogicLong(i_avatarIdHigh, i_avatarIdLow);
		}

		public void SetAvatarId(LogicLong avatarId)
		{
			i_avatarIdHigh = avatarId.GetHigherInt();
			i_avatarIdLow = avatarId.GetLowerInt();
		}
	}
}