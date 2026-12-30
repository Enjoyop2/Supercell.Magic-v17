using Supercell.Magic.Titan.DataStream;
using Supercell.Magic.Titan.Math;

namespace Supercell.Magic.Logic.Message.Alliance.War
{
	public class AllianceWarResultEntry
	{
		private LogicLong m_allianceId;
		private string s_allianceName;
		private int i_allianceBadgeData;
		private int i_allianceExpLevel;
		private int i_allianceLeagueType;
		private int i_warType;
		private int i_seasonStart;
		private int i_value152;
		private int i_position;
		private bool b_value160;
		private LogicLong m_allianceEnemyId;
		private string s_opponentAllianceName;
		private int i_opponentAllianceBadgeData;
		private int i_opponentAllianceExpLevel;
		private int i_starsAcquiredInTotal;
		private int i_defenceStarsAcquiredInTotal;
		private int i_destructionPointsAcquiredInTotal;
		private int i_defenceDestructionPointsAcquiredInTotal;
		private int i_value104;
		private int i_value108;
		private int i_value112;
		private int i_allianceExpEarned;
		private LogicLong m_warId;
		private int i_teamSize;
		private int i_result;
		private bool b_detailsDeleted;
		private int i_ageInSeconds;
		private LogicLong m_value80;
		private int i_value164;
		private int i_value168;

		public AllianceWarResultEntry()
		{
			s_allianceName = string.Empty;
			i_allianceBadgeData = -1;
			s_opponentAllianceName = string.Empty;
			i_opponentAllianceBadgeData = -1;
			i_result = -1;
		}

		public void Decode(ByteStream stream)
		{
			m_allianceId = stream.ReadLong();
			s_allianceName = stream.ReadStringReference(900000);
			i_allianceBadgeData = stream.ReadInt();
			i_allianceExpLevel = stream.ReadInt();
			i_allianceLeagueType = stream.ReadInt();
			i_warType = stream.ReadInt();

			if (i_warType == 3)
			{
				i_seasonStart = stream.ReadInt();
				i_value152 = stream.ReadInt();
				i_position = stream.ReadInt();
				b_value160 = stream.ReadBoolean();
			}
			else
			{
				m_allianceEnemyId = stream.ReadLong();
				s_opponentAllianceName = stream.ReadStringReference(900000);
				i_opponentAllianceBadgeData = stream.ReadInt();
				i_opponentAllianceExpLevel = stream.ReadInt();
			}

			i_starsAcquiredInTotal = stream.ReadInt();
			i_defenceStarsAcquiredInTotal = stream.ReadInt();
			i_destructionPointsAcquiredInTotal = stream.ReadInt();
			i_defenceDestructionPointsAcquiredInTotal = stream.ReadInt();
			i_value104 = stream.ReadInt();
			i_value108 = stream.ReadInt();
			i_value112 = stream.ReadInt();
			i_allianceExpEarned = stream.ReadInt();
			m_warId = stream.ReadLong();
			i_teamSize = stream.ReadInt();
			i_result = stream.ReadInt();
			b_detailsDeleted = stream.ReadBoolean();
			i_ageInSeconds = stream.ReadInt();
			m_value80 = stream.ReadLong();
			i_value164 = stream.ReadInt();
			i_value168 = stream.ReadInt();
		}

		public void Encode(ByteStream stream)
		{
			stream.WriteLong(m_allianceId);
			stream.WriteStringReference(s_allianceName);
			stream.WriteInt(i_allianceBadgeData);
			stream.WriteInt(i_allianceExpLevel);
			stream.WriteInt(i_allianceLeagueType);
			stream.WriteInt(i_warType);

			if (i_warType == 3)
			{
				stream.WriteInt(i_seasonStart);
				stream.WriteInt(i_value152);
				stream.WriteInt(i_position);
				stream.WriteBoolean(b_value160);
			}
			else
			{
				stream.WriteLong(m_allianceEnemyId);
				stream.WriteStringReference(s_opponentAllianceName);
				stream.WriteInt(i_opponentAllianceBadgeData);
				stream.WriteInt(i_opponentAllianceExpLevel);
			}

			stream.WriteInt(i_starsAcquiredInTotal);
			stream.WriteInt(i_defenceStarsAcquiredInTotal);
			stream.WriteInt(i_destructionPointsAcquiredInTotal);
			stream.WriteInt(i_defenceDestructionPointsAcquiredInTotal);
			stream.WriteInt(i_value104);
			stream.WriteInt(i_value108);
			stream.WriteInt(i_value112);
			stream.WriteInt(i_allianceExpEarned);
			stream.WriteLong(m_warId);
			stream.WriteInt(i_teamSize);
			stream.WriteInt(i_result);
			stream.WriteBoolean(b_detailsDeleted);
			stream.WriteInt(i_ageInSeconds);
			stream.WriteLong(m_value80);
			stream.WriteInt(i_value164);
			stream.WriteInt(i_value168);
		}

		public void Destruct()
		{
			m_allianceId = null;
			s_allianceName = string.Empty;
			i_allianceBadgeData = -1;
			i_allianceExpLevel = 0;
			i_allianceLeagueType = 0;
			i_warType = 0;
			i_seasonStart = 0;
			i_value152 = 0;
			i_position = 0;
			b_value160 = false;
			m_allianceEnemyId = null;
			s_opponentAllianceName = string.Empty;
			i_opponentAllianceBadgeData = -1;
			i_opponentAllianceExpLevel = 0;
			i_starsAcquiredInTotal = 0;
			i_defenceStarsAcquiredInTotal = 0;
			i_destructionPointsAcquiredInTotal = 0;
			i_defenceDestructionPointsAcquiredInTotal = 0;
			i_value104 = 0;
			i_value108 = 0;
			i_value112 = 0;
			i_allianceExpEarned = 0;
			m_warId = null;
			i_teamSize = 0;
			i_result = -1;
			b_detailsDeleted = false;
			i_ageInSeconds = 0;
			m_value80 = null;
			i_value164 = 0;
			i_value168 = 0;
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

		public int GetAllianceBadgeData()
		{
			return i_allianceBadgeData;
		}

		public void SetAllianceBadgeData(int value)
		{
			i_allianceBadgeData = value;
		}

		public int GetAllianceExpLevel()
		{
			return i_allianceExpLevel;
		}

		public void SetAllianceExpLevel(int value)
		{
			i_allianceExpLevel = value;
		}

		public int GetAllianceLeagueType()
		{
			return i_allianceLeagueType;
		}

		public void SetAllianceLeagueType(int value)
		{
			i_allianceLeagueType = value;
		}

		public int GetWarType()
		{
			return i_warType;
		}

		public void SetWarType(int value)
		{
			i_warType = value;
		}

		public int GetSeasonStart()
		{
			return i_seasonStart;
		}

		public void SetSeasonStart(int value)
		{
			i_seasonStart = value;
		}

		public void SetValue152(int value) => i_value152 = value;

		public int GetPosition()
		{
			return i_position;
		}

		public void SetPosition(int value)
		{
			i_position = value;
		}

		public void SetValue160(bool value) => b_value160 = value;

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
			return s_opponentAllianceName;
		}

		public void SetOpponentAllianceName(string value)
		{
			s_opponentAllianceName = value;
		}

		public int GetOpponentAllianceBadgeData()
		{
			return i_opponentAllianceBadgeData;
		}

		public void SetOpponentAllianceBadgeData(int value)
		{
			i_opponentAllianceBadgeData = value;
		}

		public int GetOpponentAllianceExpLevel()
		{
			return i_opponentAllianceExpLevel;
		}

		public void SetOpponentAllianceExpLevel(int value)
		{
			i_opponentAllianceExpLevel = value;
		}

		public int GetStarsAcquiredInTotal()
		{
			return i_starsAcquiredInTotal;
		}

		public void SetStarsAcquiredInTotal(int value)
		{
			i_starsAcquiredInTotal = value;
		}

		public int GetDefenceStarsAcquiredInTotal()
		{
			return i_defenceStarsAcquiredInTotal;
		}

		public void SetDefenceStarsAcquiredInTotal(int value)
		{
			i_defenceStarsAcquiredInTotal = value;
		}

		public int GetDestructionPointsAcquiredInTotal()
		{
			return i_destructionPointsAcquiredInTotal;
		}

		public void SetDestructionPointsAcquiredInTotal(int value)
		{
			i_destructionPointsAcquiredInTotal = value;
		}

		public int GetDefenceDestructionPointsAcquiredInTotal()
		{
			return i_defenceDestructionPointsAcquiredInTotal;
		}

		public void SetDefenceDestructionPointsAcquiredInTotal(int value)
		{
			i_defenceDestructionPointsAcquiredInTotal = value;
		}

		public void SetValue104(int value) => i_value104 = value;

		public void SetValue108(int value) => i_value108 = value;

		public void SetValue112(int value) => i_value112 = value;

		public int GetAllianceExpEarned()
		{
			return i_allianceExpEarned;
		}

		public void SetAllianceExpEarned(int value)
		{
			i_allianceExpEarned = value;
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
			return i_teamSize;
		}

		public void SetTeamSize(int value)
		{
			i_teamSize = value;
		}

		public int GetResult()
		{
			return i_result;
		}

		public void SetResult(int value)
		{
			i_result = value;
		}

		public bool GetDetailsDeleted()
		{
			return b_detailsDeleted;
		}

		public void SetDetailsDeleted(bool value)
		{
			b_detailsDeleted = value;
		}

		public int GetAgeInSeconds()
		{
			return i_ageInSeconds;
		}

		public void SetAgeInSeconds(int value)
		{
			i_ageInSeconds = value;
		}

		public void SetValue80(LogicLong value) => m_value80 = value;

		public void SetValue164(int value) => i_value164 = value;

		public void SetValue168(int value) => i_value168 = value;
	}
}