using Supercell.Magic.Titan.DataStream;
using Supercell.Magic.Titan.Math;

namespace Supercell.Magic.Logic.Message.Alliance.Stream
{
	public class AllianceStreamEntryReaction
	{
		private int m_reactionType;
		private LogicLong m_avatarId;

		public void Decode(ByteStream stream)
		{
			m_reactionType = stream.ReadVInt();

			if (stream.ReadBoolean())
			{
				m_avatarId = stream.ReadLong();
			}
		}

		public void Encode(ChecksumEncoder encoder)
		{
			encoder.WriteVInt(m_reactionType);

			if (m_avatarId != null)
			{
				encoder.WriteBoolean(true);
				encoder.WriteLong(m_avatarId);
			}
			else
			{
				encoder.WriteBoolean(false);
			}
		}

		public void Destruct()
		{
			m_reactionType = 0;
			m_avatarId = null;
		}

		public int GetReactionType()
		{
			return m_reactionType;
		}

		public void SetReactionType(int value)
		{
			m_reactionType = value;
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