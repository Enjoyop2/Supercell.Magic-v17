using Supercell.Magic.Titan.DataStream;
using Supercell.Magic.Titan.Math;

namespace Supercell.Magic.Logic.Message.Alliance
{
	public class AllianceWarHeaderData
	{
		private long m_allianceWarStateId;
		private int m_allianceWarState;
		private int m_allianceWarType;
		private LogicLong m_allianceWarId;
		private LogicLong m_enemyAllianceId;

		public void Decode(ByteStream stream)
		{
			m_allianceWarStateId = stream.ReadLongLong();
			m_allianceWarState = stream.ReadInt();
			m_allianceWarType = stream.ReadInt();

			if (stream.ReadBoolean())
			{
				m_allianceWarId = stream.ReadLong();
			}

			if (stream.ReadBoolean())
			{
				m_enemyAllianceId = stream.ReadLong();
			}
		}

		public void Encode(ByteStream stream)
		{
			stream.WriteLongLong(m_allianceWarStateId);
			stream.WriteInt(m_allianceWarState);
			stream.WriteInt(m_allianceWarType);

			if (m_allianceWarId != null)
			{
				stream.WriteBoolean(true);
				stream.WriteLong(m_allianceWarId);
			}
			else
			{
				stream.WriteBoolean(false);
			}

			if (m_enemyAllianceId != null)
			{
				stream.WriteBoolean(true);
				stream.WriteLong(m_enemyAllianceId);
			}
			else
			{
				stream.WriteBoolean(false);
			}
		}

		public void Destruct()
		{
			m_allianceWarStateId = 0;
			m_allianceWarState = 0;
			m_allianceWarType = 0;
			m_allianceWarId = null;
			m_enemyAllianceId = null;
		}

		public long GetAllianceWarStateId()
		{
			return m_allianceWarStateId;
		}

		public void SetAllianceWarStateId(long value)
		{
			m_allianceWarStateId = value;
		}

		public int GetAllianceWarState()
		{
			return m_allianceWarState;
		}

		public void SetAllianceWarState(int value)
		{
			m_allianceWarState = value;
		}

		public int GetAllianceWarType()
		{
			return m_allianceWarType;
		}

		public void SetAllianceWarType(int value)
		{
			m_allianceWarType = value;
		}

		public LogicLong GetAllianceWarId()
		{
			return m_allianceWarId;
		}

		public void SetAllianceWarId(LogicLong value)
		{
			m_allianceWarId = value;
		}

		public LogicLong GetEnemyAllianceId()
		{
			return m_enemyAllianceId;
		}

		public void SetEnemyAllianceId(LogicLong value)
		{
			m_enemyAllianceId = value;
		}

		public static bool IsRaidType(int type)
		{
			return type >= 4 && type <= 6;
		}

		public AllianceWarHeaderData Clone()
		{
			AllianceWarHeaderData clone = new AllianceWarHeaderData();

			clone.m_allianceWarStateId = m_allianceWarStateId;
			clone.m_allianceWarState = m_allianceWarState;
			clone.m_allianceWarType = m_allianceWarType;
			clone.m_allianceWarId = m_allianceWarId?.Clone();
			clone.m_enemyAllianceId = m_enemyAllianceId?.Clone();

			return clone;
		}
	}
}