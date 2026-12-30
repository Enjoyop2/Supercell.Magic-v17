using Supercell.Magic.Logic.Helper;
using Supercell.Magic.Logic.Level;
using Supercell.Magic.Titan.DataStream;
using Supercell.Magic.Titan.Math;

namespace Supercell.Magic.Logic.Offer
{
	/// <summary>Something that waits for a player, like the medals of a clan war league, until the server hands it over.</summary>
	public abstract class LogicDeliveryEntry
	{
		private long m_id;
		private LogicLong m_avatarId;
		private int m_source;

		protected LogicDeliveryEntry(int source = 0)
		{
			m_source = source;
		}

		public virtual void Destruct()
		{
			m_avatarId = null;
		}

		public virtual void Encode(ChecksumEncoder encoder)
		{
			encoder.WriteVInt(m_source);
			encoder.WriteLongLong(m_id);
			encoder.WriteBoolean(m_avatarId != null);

			if (m_avatarId != null)
			{
				encoder.WriteLong(m_avatarId);
			}
		}

		public virtual void Decode(ByteStream stream)
		{
			m_source = stream.ReadVInt();
			m_id = stream.ReadLongLong();
			m_avatarId = stream.ReadBoolean() ? stream.ReadLong() : null;
		}

		public abstract int GetDeliveryEntryType();

		public abstract bool Deliver(LogicLevel level, LogicDeliveryResult result);

		public LogicLong GetAvatarId()
		{
			return m_avatarId;
		}
	}
}