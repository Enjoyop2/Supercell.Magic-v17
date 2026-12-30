using Supercell.Magic.Titan.DataStream;
using Supercell.Magic.Titan.Math;

namespace Supercell.Magic.Logic.Message.Alliance.War
{
	public class AllianceWarHeaderEntry
	{
		private LogicLong m_allianceId;
		private string m_allianceName;
		private int m_allianceBadgeInfo;
		private int m_allianceExpLevel;
		private int m_value32;
		private long m_value40;

		public AllianceWarHeaderEntry()
		{
			m_allianceName = string.Empty;
		}

		public void Decode(ByteStream stream)
		{
			m_allianceId = stream.ReadLong();
			m_allianceName = stream.ReadStringReference(900000);
			m_allianceBadgeInfo = stream.ReadInt();
			m_allianceExpLevel = stream.ReadInt();
			m_value32 = stream.ReadInt();
			m_value40 = stream.ReadLongLong();
		}

		public void Encode(ByteStream stream)
		{
			stream.WriteLong(m_allianceId);
			stream.WriteStringReference(m_allianceName);
			stream.WriteInt(m_allianceBadgeInfo);
			stream.WriteInt(m_allianceExpLevel);
			stream.WriteInt(m_value32);
			stream.WriteLongLong(m_value40);
		}

		public void Destruct()
		{
			m_allianceId = null;
			m_allianceName = string.Empty;
			m_allianceBadgeInfo = 0;
			m_allianceExpLevel = 0;
			m_value32 = 0;
			m_value40 = 0;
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

		public int GetAllianceBadgeInfo()
		{
			return m_allianceBadgeInfo;
		}

		public void SetAllianceBadgeInfo(int value)
		{
			m_allianceBadgeInfo = value;
		}

		public int GetAllianceExpLevel()
		{
			return m_allianceExpLevel;
		}

		public void SetAllianceExpLevel(int value)
		{
			m_allianceExpLevel = value;
		}
	}
}