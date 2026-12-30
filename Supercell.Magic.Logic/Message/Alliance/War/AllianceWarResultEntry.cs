using Supercell.Magic.Titan.DataStream;
using Supercell.Magic.Titan.Math;

namespace Supercell.Magic.Logic.Message.Alliance.War
{
	public class AllianceWarResultEntry
	{
		private bool
			b_value160,
			b_detailsDeleted;

		private int
			i_allianceBadgeData,
			i_allianceExpLevel,
			i_allianceLeagueType,
			i_warType,
			i_seasonStart,
			i_value152,
			i_position,
			i_opponentAllianceBadgeData,
			i_opponentAllianceExpLevel,
			i_starsAcquiredInTotal,
			i_defenceStarsAcquiredInTotal,
			i_destructionPointsAcquiredInTotal,
			i_defenceDestructionPointsAcquiredInTotal,
			i_value104,
			i_value108,
			i_value112,
			i_allianceExpEarned,
			i_teamSize,
			i_result,
			i_ageInSeconds,
			i_value164,
			i_value168;

		private string
			s_allianceName,
			s_opponentAllianceName;

		private LogicLong m_allianceId;
		private LogicLong m_allianceEnemyId;
		private LogicLong m_warId;
		private LogicLong m_value80;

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

		public int GetAllianceExpLevel() =>
			i_allianceExpLevel;

		public void SetAllianceExpLevel(int value)
		{
			i_allianceExpLevel = value;
		}

		public int GetAllianceLeagueType() =>
			i_allianceLeagueType;

		public void SetAllianceLeagueType(int value)
		{
			i_allianceLeagueType = value;
		}

		public int GetWarType() =>
			i_warType;

		public void SetWarType(int value)
		{
			i_warType = value;
		}

		public int GetSeasonStart() =>
			i_seasonStart;

		public void SetSeasonStart(int value)
		{
			i_seasonStart = value;
		}

		public void SetValue152(int value) => i_value152 = value;

		public int GetPosition() =>
			i_position;

		public void SetPosition(int value)
		{
			i_position = value;
		}

		public void SetValue160(bool value) => b_value160 = value;

		public LogicLong GetAllianceEnemyId() =>
			m_allianceEnemyId;

		public void SetAllianceEnemyId(LogicLong value)
		{
			m_allianceEnemyId = value;
		}

		public string GetOpponentAllianceName() =>
			s_opponentAllianceName;

		public void SetOpponentAllianceName(string value)
		{
			s_opponentAllianceName = value;
		}

		public int GetOpponentAllianceBadgeData() =>
			i_opponentAllianceBadgeData;

		public void SetOpponentAllianceBadgeData(int value)
		{
			i_opponentAllianceBadgeData = value;
		}

		public int GetOpponentAllianceExpLevel() =>
			i_opponentAllianceExpLevel;

		public void SetOpponentAllianceExpLevel(int value)
		{
			i_opponentAllianceExpLevel = value;
		}

		public int GetStarsAcquiredInTotal() =>
			i_starsAcquiredInTotal;

		public void SetStarsAcquiredInTotal(int value)
		{
			i_starsAcquiredInTotal = value;
		}

		public int GetDefenceStarsAcquiredInTotal() =>
			i_defenceStarsAcquiredInTotal;

		public void SetDefenceStarsAcquiredInTotal(int value)
		{
			i_defenceStarsAcquiredInTotal = value;
		}

		public int GetDestructionPointsAcquiredInTotal() =>
			i_destructionPointsAcquiredInTotal;

		public void SetDestructionPointsAcquiredInTotal(int value)
		{
			i_destructionPointsAcquiredInTotal = value;
		}

		public int GetDefenceDestructionPointsAcquiredInTotal() =>
			i_defenceDestructionPointsAcquiredInTotal;

		public void SetDefenceDestructionPointsAcquiredInTotal(int value)
		{
			i_defenceDestructionPointsAcquiredInTotal = value;
		}

		public void SetValue104(int value) => i_value104 = value;

		public void SetValue108(int value) => i_value108 = value;

		public void SetValue112(int value) => i_value112 = value;

		public int GetAllianceExpEarned() =>
			i_allianceExpEarned;

		public void SetAllianceExpEarned(int value)
		{
			i_allianceExpEarned = value;
		}

		public LogicLong GetWarId() =>
			m_warId;

		public void SetWarId(LogicLong value)
		{
			m_warId = value;
		}

		public int GetTeamSize() =>
			i_teamSize;

		public void SetTeamSize(int value)
		{
			i_teamSize = value;
		}

		public int GetResult() =>
			i_result;

		public void SetResult(int value)
		{
			i_result = value;
		}

		public bool GetDetailsDeleted() =>
			b_detailsDeleted;

		public void SetDetailsDeleted(bool value)
		{
			b_detailsDeleted = value;
		}

		public int GetAgeInSeconds() =>
			i_ageInSeconds;

		public void SetAgeInSeconds(int value)
		{
			i_ageInSeconds = value;
		}

		public void SetValue80(LogicLong value) => m_value80 = value;

		public void SetValue164(int value) => i_value164 = value;

		public void SetValue168(int value) => i_value168 = value;
	}
}