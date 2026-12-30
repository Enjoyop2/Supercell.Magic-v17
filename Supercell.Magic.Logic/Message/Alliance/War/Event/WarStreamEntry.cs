using Supercell.Magic.Titan.DataStream;
using Supercell.Magic.Titan.Math;

namespace Supercell.Magic.Logic.Message.Alliance.War.Event
{
	public abstract class WarStreamEntry
	{
		public const int WAR_STREAM_ENTRY_TYPE_BATTLE_REPORT = 1;

		private LogicLong m_id;
		private int m_timeUntilWarEndSeconds;

		public virtual void Decode(ByteStream stream)
		{
			m_id = stream.ReadLong();
			m_timeUntilWarEndSeconds = stream.ReadInt();
		}

		public virtual void Encode(ByteStream stream)
		{
			stream.WriteLong(m_id);
			stream.WriteInt(m_timeUntilWarEndSeconds);
		}

		public virtual void Destruct()
		{
			m_id = null;
			m_timeUntilWarEndSeconds = 0;
		}

		public LogicLong GetId()
		{
			return m_id;
		}

		public void SetId(LogicLong value)
		{
			m_id = value;
		}

		public int GetTimeUntilWarEndSeconds()
		{
			return m_timeUntilWarEndSeconds;
		}

		public void SetTimeUntilWarEndSeconds(int value)
		{
			m_timeUntilWarEndSeconds = value;
		}

		public abstract int GetWarStreamEntryType();
	}
}