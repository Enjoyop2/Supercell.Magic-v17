using Supercell.Magic.Titan.DataStream;
using Supercell.Magic.Titan.Math;

namespace Supercell.Magic.Logic.Message.Alliance.War
{
	public class AllianceWarResultEntry
	{
		private LogicLong m_allianceId;
		private string m_allianceName;
		private int m_allianceBadgeData;
		private int m_allianceExpLevel;
		private int m_allianceLeagueType;
		private int m_warType;
		private int m_seasonStart;
		private int m_value152;
		private int m_position;
		private bool m_value160;
		private LogicLong m_allianceEnemyId;
		private string m_opponentAllianceName;
		private int m_opponentAllianceBadgeData;
		private int m_opponentAllianceExpLevel;
		private int m_starsAcquiredInTotal;
		private int m_defenceStarsAcquiredInTotal;
		private int m_destructionPointsAcquiredInTotal;
		private int m_defenceDestructionPointsAcquiredInTotal;
		private int m_value104;
		private int m_value108;
		private int m_value112;
		private int m_allianceExpEarned;
		private LogicLong m_warId;
		private int m_teamSize;
		private int m_result;
		private bool m_detailsDeleted;
		private int m_ageInSeconds;
		private LogicLong m_value80;
		private int m_value164;
		private int m_value168;

		public AllianceWarResultEntry()
		{
			m_allianceName = string.Empty;
			m_allianceBadgeData = -1;
			m_opponentAllianceName = string.Empty;
			m_opponentAllianceBadgeData = -1;
			m_result = -1;
		}

		public void Decode(ByteStream stream)
		{
			m_allianceId = stream.ReadLong();
			m_allianceName = stream.ReadStringReference(900000);
			m_allianceBadgeData = stream.ReadInt();
			m_allianceExpLevel = stream.ReadInt();
			m_allianceLeagueType = stream.ReadInt();
			m_warType = stream.ReadInt();

			if (m_warType == 3)
			{
				m_seasonStart = stream.ReadInt();
				m_value152 = stream.ReadInt();
				m_position = stream.ReadInt();
				m_value160 = stream.ReadBoolean();
			}
			else
			{
				m_allianceEnemyId = stream.ReadLong();
				m_opponentAllianceName = stream.ReadStringReference(900000);
				m_opponentAllianceBadgeData = stream.ReadInt();
				m_opponentAllianceExpLevel = stream.ReadInt();
			}

			m_starsAcquiredInTotal = stream.ReadInt();
			m_defenceStarsAcquiredInTotal = stream.ReadInt();
			m_destructionPointsAcquiredInTotal = stream.ReadInt();
			m_defenceDestructionPointsAcquiredInTotal = stream.ReadInt();
			m_value104 = stream.ReadInt();
			m_value108 = stream.ReadInt();
			m_value112 = stream.ReadInt();
			m_allianceExpEarned = stream.ReadInt();
			m_warId = stream.ReadLong();
			m_teamSize = stream.ReadInt();
			m_result = stream.ReadInt();
			m_detailsDeleted = stream.ReadBoolean();
			m_ageInSeconds = stream.ReadInt();
			m_value80 = stream.ReadLong();
			m_value164 = stream.ReadInt();
			m_value168 = stream.ReadInt();
		}

		public void Encode(ByteStream stream)
		{
			stream.WriteLong(m_allianceId);
			stream.WriteStringReference(m_allianceName);
			stream.WriteInt(m_allianceBadgeData);
			stream.WriteInt(m_allianceExpLevel);
			stream.WriteInt(m_allianceLeagueType);
			stream.WriteInt(m_warType);

			if (m_warType == 3)
			{
				stream.WriteInt(m_seasonStart);
				stream.WriteInt(m_value152);
				stream.WriteInt(m_position);
				stream.WriteBoolean(m_value160);
			}
			else
			{
				stream.WriteLong(m_allianceEnemyId);
				stream.WriteStringReference(m_opponentAllianceName);
				stream.WriteInt(m_opponentAllianceBadgeData);
				stream.WriteInt(m_opponentAllianceExpLevel);
			}

			stream.WriteInt(m_starsAcquiredInTotal);
			stream.WriteInt(m_defenceStarsAcquiredInTotal);
			stream.WriteInt(m_destructionPointsAcquiredInTotal);
			stream.WriteInt(m_defenceDestructionPointsAcquiredInTotal);
			stream.WriteInt(m_value104);
			stream.WriteInt(m_value108);
			stream.WriteInt(m_value112);
			stream.WriteInt(m_allianceExpEarned);
			stream.WriteLong(m_warId);
			stream.WriteInt(m_teamSize);
			stream.WriteInt(m_result);
			stream.WriteBoolean(m_detailsDeleted);
			stream.WriteInt(m_ageInSeconds);
			stream.WriteLong(m_value80);
			stream.WriteInt(m_value164);
			stream.WriteInt(m_value168);
		}

		public void Destruct()
		{
			m_allianceId = null;
			m_allianceName = string.Empty;
			m_allianceBadgeData = -1;
			m_allianceExpLevel = 0;
			m_allianceLeagueType = 0;
			m_warType = 0;
			m_seasonStart = 0;
			m_value152 = 0;
			m_position = 0;
			m_value160 = false;
			m_allianceEnemyId = null;
			m_opponentAllianceName = string.Empty;
			m_opponentAllianceBadgeData = -1;
			m_opponentAllianceExpLevel = 0;
			m_starsAcquiredInTotal = 0;
			m_defenceStarsAcquiredInTotal = 0;
			m_destructionPointsAcquiredInTotal = 0;
			m_defenceDestructionPointsAcquiredInTotal = 0;
			m_value104 = 0;
			m_value108 = 0;
			m_value112 = 0;
			m_allianceExpEarned = 0;
			m_warId = null;
			m_teamSize = 0;
			m_result = -1;
			m_detailsDeleted = false;
			m_ageInSeconds = 0;
			m_value80 = null;
			m_value164 = 0;
			m_value168 = 0;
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

		public int GetAllianceExpLevel()
		{
			return m_allianceExpLevel;
		}

		public void SetAllianceExpLevel(int value)
		{
			m_allianceExpLevel = value;
		}

		public int GetAllianceLeagueType()
		{
			return m_allianceLeagueType;
		}

		public void SetAllianceLeagueType(int value)
		{
			m_allianceLeagueType = value;
		}

		public int GetWarType()
		{
			return m_warType;
		}

		public void SetWarType(int value)
		{
			m_warType = value;
		}

		public int GetSeasonStart()
		{
			return m_seasonStart;
		}

		public void SetSeasonStart(int value)
		{
			m_seasonStart = value;
		}

		public void SetValue152(int value) => m_value152 = value;

		public int GetPosition()
		{
			return m_position;
		}

		public void SetPosition(int value)
		{
			m_position = value;
		}

		public void SetValue160(bool value) => m_value160 = value;

		public LogicLong GetAllianceEnemyId()
		{
			return m_allianceEnemyId;
		}

		public void SetAllianceEnemyId(LogicLong value)
		{
			m_allianceEnemyId = value;
		}

		public string GetOpponentAllianceName()
		{
			return m_opponentAllianceName;
		}

		public void SetOpponentAllianceName(string value)
		{
			m_opponentAllianceName = value;
		}

		public int GetOpponentAllianceBadgeData()
		{
			return m_opponentAllianceBadgeData;
		}

		public void SetOpponentAllianceBadgeData(int value)
		{
			m_opponentAllianceBadgeData = value;
		}

		public int GetOpponentAllianceExpLevel()
		{
			return m_opponentAllianceExpLevel;
		}

		public void SetOpponentAllianceExpLevel(int value)
		{
			m_opponentAllianceExpLevel = value;
		}

		public int GetStarsAcquiredInTotal()
		{
			return m_starsAcquiredInTotal;
		}

		public void SetStarsAcquiredInTotal(int value)
		{
			m_starsAcquiredInTotal = value;
		}

		public int GetDefenceStarsAcquiredInTotal()
		{
			return m_defenceStarsAcquiredInTotal;
		}

		public void SetDefenceStarsAcquiredInTotal(int value)
		{
			m_defenceStarsAcquiredInTotal = value;
		}

		public int GetDestructionPointsAcquiredInTotal()
		{
			return m_destructionPointsAcquiredInTotal;
		}

		public void SetDestructionPointsAcquiredInTotal(int value)
		{
			m_destructionPointsAcquiredInTotal = value;
		}

		public int GetDefenceDestructionPointsAcquiredInTotal()
		{
			return m_defenceDestructionPointsAcquiredInTotal;
		}

		public void SetDefenceDestructionPointsAcquiredInTotal(int value)
		{
			m_defenceDestructionPointsAcquiredInTotal = value;
		}

		public void SetValue104(int value) => m_value104 = value;

		public void SetValue108(int value) => m_value108 = value;

		public void SetValue112(int value) => m_value112 = value;

		public int GetAllianceExpEarned()
		{
			return m_allianceExpEarned;
		}

		public void SetAllianceExpEarned(int value)
		{
			m_allianceExpEarned = value;
		}

		public LogicLong GetWarId()
		{
			return m_warId;
		}

		public void SetWarId(LogicLong value)
		{
			m_warId = value;
		}

		public int GetTeamSize()
		{
			return m_teamSize;
		}

		public void SetTeamSize(int value)
		{
			m_teamSize = value;
		}

		public int GetResult()
		{
			return m_result;
		}

		public void SetResult(int value)
		{
			m_result = value;
		}

		public bool GetDetailsDeleted()
		{
			return m_detailsDeleted;
		}

		public void SetDetailsDeleted(bool value)
		{
			m_detailsDeleted = value;
		}

		public int GetAgeInSeconds()
		{
			return m_ageInSeconds;
		}

		public void SetAgeInSeconds(int value)
		{
			m_ageInSeconds = value;
		}

		public void SetValue80(LogicLong value) => m_value80 = value;

		public void SetValue164(int value) => m_value164 = value;

		public void SetValue168(int value) => m_value168 = value;
	}
}