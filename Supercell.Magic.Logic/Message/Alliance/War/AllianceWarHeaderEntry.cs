using Supercell.Magic.Titan.DataStream;
using Supercell.Magic.Titan.Math;

namespace Supercell.Magic.Logic.Message.Alliance.War
{
	public class AllianceWarHeaderEntry
	{
		private LogicLong m_allianceId;
		private string s_allianceName;
		private int i_allianceBadgeInfo;
		private int i_allianceExpLevel;
		private int i_value32;
		private long m_value40;

		public AllianceWarHeaderEntry()
		{
			s_allianceName = string.Empty;
		}

		public void Decode(ByteStream stream)
		{
			m_allianceId = stream.ReadLong();
			s_allianceName = stream.ReadStringReference(900000);
			i_allianceBadgeInfo = stream.ReadInt();
			i_allianceExpLevel = stream.ReadInt();
			i_value32 = stream.ReadInt();
			m_value40 = stream.ReadLongLong();
		}

		public void Encode(ByteStream stream)
		{
			stream.WriteLong(m_allianceId);
			stream.WriteStringReference(s_allianceName);
			stream.WriteInt(i_allianceBadgeInfo);
			stream.WriteInt(i_allianceExpLevel);
			stream.WriteInt(i_value32);
			stream.WriteLongLong(m_value40);
		}

		public void Destruct()
		{
			m_allianceId = null;
			s_allianceName = string.Empty;
			i_allianceBadgeInfo = 0;
			i_allianceExpLevel = 0;
			i_value32 = 0;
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
			return s_allianceName;
		}

		public void SetAllianceName(string value)
		{
			s_allianceName = value;
		}

		public int GetAllianceBadgeInfo()
		{
			return i_allianceBadgeInfo;
		}

		public void SetAllianceBadgeInfo(int value)
		{
			i_allianceBadgeInfo = value;
		}

		public int GetAllianceExpLevel()
		{
			return i_allianceExpLevel;
		}

		public void SetAllianceExpLevel(int value)
		{
			i_allianceExpLevel = value;
		}
	}
}