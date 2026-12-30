using Supercell.Magic.Titan.DataStream;
using Supercell.Magic.Titan.Math;

namespace Supercell.Magic.Logic.Message.Alliance.Stream
{
	public class AllianceStreamEntryReaction
	{
		private int i_reactionType;
		private LogicLong m_avatarId;

		public void Decode(ByteStream stream)
		{
			i_reactionType = stream.ReadVInt();

			if (stream.ReadBoolean())
			{
				m_avatarId = stream.ReadLong();
			}
		}

		public void Encode(ChecksumEncoder encoder)
		{
			encoder.WriteVInt(i_reactionType);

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
			i_reactionType = 0;
			m_avatarId = null;
		}

		public int GetReactionType()
		{
			return i_reactionType;
		}

		public void SetReactionType(int value)
		{
			i_reactionType = value;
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