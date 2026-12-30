using Supercell.Magic.Titan.DataStream;
using Supercell.Magic.Titan.Math;

namespace Supercell.Magic.Logic.Message.League
{
	public class LeagueMemberEntry
	{
		private LogicLong m_id;
		private string m_name;
		private int m_order;
		private int m_score;
		private int m_previousOrder;
		private int m_value40;
		private int m_attackWinCount;
		private int m_attackLoseCount;
		private int m_defenseWinCount;
		private int m_defenseLoseCount;
		private LogicLong m_homeId;
		private LogicLong m_value72;
		private LogicLong m_allianceId;
		private string m_allianceName;
		private int m_allianceBadgeData;
		private LogicLong m_value112;

		public LeagueMemberEntry()
		{
			m_allianceBadgeData = -1;
		}

		public void Decode(ByteStream stream)
		{
			m_id = stream.ReadLong();
			m_name = stream.ReadString(900000);
			m_order = stream.ReadInt();
			m_score = stream.ReadInt();
			m_previousOrder = stream.ReadInt();
			m_value40 = stream.ReadInt();
			m_attackWinCount = stream.ReadInt();
			m_attackLoseCount = stream.ReadInt();
			m_defenseWinCount = stream.ReadInt();
			m_defenseLoseCount = stream.ReadInt();
			m_homeId = stream.ReadLong();
			m_value72 = stream.ReadLong();

			if (stream.ReadBoolean())
			{
				m_allianceId = stream.ReadLong();
				m_allianceName = stream.ReadString(900000);
				m_allianceBadgeData = stream.ReadInt();
			}

			m_value112 = stream.ReadLong();
		}

		public void Encode(ChecksumEncoder encoder)
		{
			encoder.WriteLong(m_id);
			encoder.WriteString(m_name);
			encoder.WriteInt(m_order);
			encoder.WriteInt(m_score);
			encoder.WriteInt(m_previousOrder);
			encoder.WriteInt(m_value40);
			encoder.WriteInt(m_attackWinCount);
			encoder.WriteInt(m_attackLoseCount);
			encoder.WriteInt(m_defenseWinCount);
			encoder.WriteInt(m_defenseLoseCount);
			encoder.WriteLong(m_homeId);
			encoder.WriteLong(m_value72);

			if (m_allianceId != null)
			{
				encoder.WriteBoolean(true);
				encoder.WriteLong(m_allianceId);
				encoder.WriteString(m_allianceName);
				encoder.WriteInt(m_allianceBadgeData);
			}
			else
			{
				encoder.WriteBoolean(false);
			}

			encoder.WriteLong(m_value112);
		}

		public void Destruct()
		{
			m_id = null;
			m_name = null;
			m_order = 0;
			m_score = 0;
			m_previousOrder = 0;
			m_value40 = 0;
			m_attackWinCount = 0;
			m_attackLoseCount = 0;
			m_defenseWinCount = 0;
			m_defenseLoseCount = 0;
			m_homeId = null;
			m_value72 = null;
			m_allianceId = null;
			m_allianceName = null;
			m_allianceBadgeData = -1;
			m_value112 = null;
		}

		public LogicLong GetId()
		{
			return m_id;
		}

		public void SetId(LogicLong value)
		{
			m_id = value;
		}

		public string GetName()
		{
			return m_name;
		}

		public void SetName(string value)
		{
			m_name = value;
		}

		public int GetOrder()
		{
			return m_order;
		}

		public void SetOrder(int value)
		{
			m_order = value;
		}

		public int GetScore()
		{
			return m_score;
		}

		public void SetScore(int value)
		{
			m_score = value;
		}

		public int GetPreviousOrder()
		{
			return m_previousOrder;
		}

		public void SetPreviousOrder(int value)
		{
			m_previousOrder = value;
		}

		public int GetAttackWinCount()
		{
			return m_attackWinCount;
		}

		public void SetAttackWinCount(int value)
		{
			m_attackWinCount = value;
		}

		public int GetAttackLoseCount()
		{
			return m_attackLoseCount;
		}

		public void SetAttackLoseCount(int value)
		{
			m_attackLoseCount = value;
		}

		public int GetDefenseWinCount()
		{
			return m_defenseWinCount;
		}

		public void SetDefenseWinCount(int value)
		{
			m_defenseWinCount = value;
		}

		public int GetDefenseLoseCount()
		{
			return m_defenseLoseCount;
		}

		public void SetDefenseLoseCount(int value)
		{
			m_defenseLoseCount = value;
		}

		public LogicLong GetHomeId()
		{
			return m_homeId;
		}

		public void SetHomeId(LogicLong value)
		{
			m_homeId = value;
		}

		public LogicLong GetAllianceId()
		{
			return m_allianceId;
		}

		public void SetAllianceId(LogicLong value)
		{
			m_allianceId = value;
		}

		public string GetAllianceName()
		{
			return m_allianceName;
		}

		public void SetAllianceName(string value)
		{
			m_allianceName = value;
		}

		public int GetAllianceBadgeData()
		{
			return m_allianceBadgeData;
		}

		public void SetAllianceBadgeData(int value)
		{
			m_allianceBadgeData = value;
		}
	}
}