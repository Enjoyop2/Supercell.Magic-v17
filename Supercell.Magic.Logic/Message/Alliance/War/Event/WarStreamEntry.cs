using Supercell.Magic.Titan.DataStream;
using Supercell.Magic.Titan.Math;

namespace Supercell.Magic.Logic.Message.Alliance.War.Event
{
	public abstract class WarStreamEntry
	{
		public const int WAR_STREAM_ENTRY_TYPE_BATTLE_REPORT = 1;

		private LogicLong m_id;
		private int i_timeUntilWarEndSeconds;

		public virtual void Decode(ByteStream stream)
		{
			m_id = stream.ReadLong();
			i_timeUntilWarEndSeconds = stream.ReadInt();
		}

		public virtual void Encode(ByteStream stream)
		{
			stream.WriteLong(m_id);
			stream.WriteInt(i_timeUntilWarEndSeconds);
		}

		public virtual void Destruct()
		{
			m_id = null;
			i_timeUntilWarEndSeconds = 0;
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
			return i_timeUntilWarEndSeconds;
		}

		public void SetTimeUntilWarEndSeconds(int value)
		{
			i_timeUntilWarEndSeconds = value;
		}

		public abstract int GetWarStreamEntryType();
	}
}