using Supercell.Magic.Titan.DataStream;
using Supercell.Magic.Titan.Math;

namespace Supercell.Magic.Logic.Message.Alliance
{
	public class AllianceWarHeaderData
	{
		private long m_allianceWarStateId;
		private int i_allianceWarState;
		private int i_allianceWarType;
		private LogicLong m_allianceWarId;
		private LogicLong m_enemyAllianceId;

		public void Decode(ByteStream stream)
		{
			m_allianceWarStateId = stream.ReadLongLong();
			i_allianceWarState = stream.ReadInt();
			i_allianceWarType = stream.ReadInt();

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
			stream.WriteInt(i_allianceWarState);
			stream.WriteInt(i_allianceWarType);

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
			i_allianceWarState = 0;
			i_allianceWarType = 0;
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
			return i_allianceWarState;
		}

		public void SetAllianceWarState(int value)
		{
			i_allianceWarState = value;
		}

		public int GetAllianceWarType()
		{
			return i_allianceWarType;
		}

		public void SetAllianceWarType(int value)
		{
			i_allianceWarType = value;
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
			clone.i_allianceWarState = i_allianceWarState;
			clone.i_allianceWarType = i_allianceWarType;
			clone.m_allianceWarId = m_allianceWarId?.Clone();
			clone.m_enemyAllianceId = m_enemyAllianceId?.Clone();

			return clone;
		}
	}
}