using Supercell.Magic.Titan.DataStream;
using Supercell.Magic.Titan.Math;

namespace Supercell.Magic.Logic.Message.League
{
	public class LeagueMemberEntry
	{
		private int
			i_order,
			i_score,
			i_previousOrder,
			i_value40,
			i_attackWinCount,
			i_attackLoseCount,
			i_defenseWinCount,
			i_defenseLoseCount,
			i_allianceBadgeData;

		private string
			s_name,
			s_allianceName;

		private LogicLong m_id;
		private LogicLong m_homeId;
		private LogicLong m_value72;
		private LogicLong m_allianceId;
		private LogicLong m_value112;

		public LeagueMemberEntry()
		{
			i_allianceBadgeData = -1;
		}

		public void Decode(ByteStream stream)
		{
			m_id = stream.ReadLong();
			s_name = stream.ReadString(900000);
			i_order = stream.ReadInt();
			i_score = stream.ReadInt();
			i_previousOrder = stream.ReadInt();
			i_value40 = stream.ReadInt();
			i_attackWinCount = stream.ReadInt();
			i_attackLoseCount = stream.ReadInt();
			i_defenseWinCount = stream.ReadInt();
			i_defenseLoseCount = stream.ReadInt();
			m_homeId = stream.ReadLong();
			m_value72 = stream.ReadLong();

			if (stream.ReadBoolean())
			{
				m_allianceId = stream.ReadLong();
				s_allianceName = stream.ReadString(900000);
				i_allianceBadgeData = stream.ReadInt();
			}

			m_value112 = stream.ReadLong();
		}

		public void Encode(ChecksumEncoder encoder)
		{
			encoder.WriteLong(m_id);
			encoder.WriteString(s_name);
			encoder.WriteInt(i_order);
			encoder.WriteInt(i_score);
			encoder.WriteInt(i_previousOrder);
			encoder.WriteInt(i_value40);
			encoder.WriteInt(i_attackWinCount);
			encoder.WriteInt(i_attackLoseCount);
			encoder.WriteInt(i_defenseWinCount);
			encoder.WriteInt(i_defenseLoseCount);
			encoder.WriteLong(m_homeId);
			encoder.WriteLong(m_value72);

			if (m_allianceId != null)
			{
				encoder.WriteBoolean(true);
				encoder.WriteLong(m_allianceId);
				encoder.WriteString(s_allianceName);
				encoder.WriteInt(i_allianceBadgeData);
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
			s_name = null;
			i_order = 0;
			i_score = 0;
			i_previousOrder = 0;
			i_value40 = 0;
			i_attackWinCount = 0;
			i_attackLoseCount = 0;
			i_defenseWinCount = 0;
			i_defenseLoseCount = 0;
			m_homeId = null;
			m_value72 = null;
			m_allianceId = null;
			s_allianceName = null;
			i_allianceBadgeData = -1;
			m_value112 = null;
		}

		public LogicLong GetId() =>
			m_id;

		public void SetId(LogicLong value)
		{
			m_id = value;
		}

		public string GetName() =>
			s_name;

		public void SetName(string value)
		{
			s_name = value;
		}

		public int GetOrder() =>
			i_order;

		public void SetOrder(int value)
		{
			i_order = value;
		}

		public int GetScore() =>
			i_score;

		public void SetScore(int value)
		{
			i_score = value;
		}

		public int GetPreviousOrder() =>
			i_previousOrder;

		public void SetPreviousOrder(int value)
		{
			i_previousOrder = value;
		}

		public int GetAttackWinCount() =>
			i_attackWinCount;

		public void SetAttackWinCount(int value)
		{
			i_attackWinCount = value;
		}

		public int GetAttackLoseCount() =>
			i_attackLoseCount;

		public void SetAttackLoseCount(int value)
		{
			i_attackLoseCount = value;
		}

		public int GetDefenseWinCount() =>
			i_defenseWinCount;

		public void SetDefenseWinCount(int value)
		{
			i_defenseWinCount = value;
		}

		public int GetDefenseLoseCount() =>
			i_defenseLoseCount;

		public void SetDefenseLoseCount(int value)
		{
			i_defenseLoseCount = value;
		}

		public LogicLong GetHomeId() =>
			m_homeId;

		public void SetHomeId(LogicLong value)
		{
			m_homeId = value;
		}

		public LogicLong GetAllianceId() =>
			m_allianceId;

		public void SetAllianceId(LogicLong value)
		{
			m_allianceId = value;
		}

		public string GetAllianceName() =>
			s_allianceName;

		public void SetAllianceName(string value)
		{
			s_allianceName = value;
		}

		public int GetAllianceBadgeData() =>
			i_allianceBadgeData;

		public void SetAllianceBadgeData(int value)
		{
			i_allianceBadgeData = value;
		}
	}
}