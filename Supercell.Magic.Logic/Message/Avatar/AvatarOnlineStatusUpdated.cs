using Supercell.Magic.Titan.Math;
using Supercell.Magic.Titan.Message;

namespace Supercell.Magic.Logic.Message.Avatar
{
	public class AvatarOnlineStatusUpdated : PiranhaMessage
	{
		public const int MESSAGE_TYPE = 20206;

		private LogicLong m_avatarId;
		private int i_status;

		public AvatarOnlineStatusUpdated() : this(0)
		{
			// AvatarOnlineStatusUpdated.
		}

		public AvatarOnlineStatusUpdated(short messageVersion) : base(messageVersion)
		{
			// AvatarOnlineStatusUpdated.
		}

		public override void Decode()
		{
			base.Decode();

			m_avatarId = m_stream.ReadLong();
			i_status = m_stream.ReadVInt();
		}

		public override void Encode()
		{
			base.Encode();

			m_stream.WriteLong(m_avatarId);
			m_stream.WriteVInt(i_status);
		}

		public override short GetMessageType()
		{
			return AvatarOnlineStatusUpdated.MESSAGE_TYPE;
		}

		public override int GetServiceNodeType()
		{
			return 9;
		}

		public override void Destruct()
		{
			base.Destruct();

			m_avatarId = null;
			i_status = 0;
		}

		public LogicLong GetAvatarId()
		{
			return m_avatarId;
		}

		public void SetAvatarId(LogicLong value)
		{
			m_avatarId = value;
		}

		public int GetStatus()
		{
			return i_status;
		}

		public void SetStatus(int value)
		{
			i_status = value;
		}
	}
}