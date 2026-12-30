using Supercell.Magic.Titan.DataStream;
using Supercell.Magic.Titan.Math;

namespace Supercell.Magic.Logic.Message.Friend
{
	public class FriendEntry
	{
		private LogicLong m_avatarId;
		private LogicLong m_homeId;
		private string m_name;
		private string m_facebookId;
		private string m_gamecenterId;
		private string m_value40;
		private string m_supercellId;
		private int m_protectionDurationSeconds;
		private int m_expLevel;
		private int m_leagueType;
		private int m_score;
		private int m_duelScore;
		private int m_friendState;
		private int m_value84;
		private LogicLong m_allianceId;
		private int m_allianceBadgeId;
		private string m_allianceName;
		private int m_allianceRole;
		private int m_allianceLevel;
		private LogicLong m_liveReplayId;
		private int m_value128;

		public FriendEntry()
		{
			m_friendState = -1;
			m_allianceBadgeId = -1;
		}

		public void Decode(ByteStream stream)
		{
			m_avatarId = stream.ReadLong();

			if (stream.ReadBoolean())
			{
				m_homeId = stream.ReadLong();
			}

			m_name = stream.ReadString(900000);
			m_facebookId = stream.ReadString(900000);
			m_gamecenterId = stream.ReadString(900000);
			m_value40 = stream.ReadString(900000);
			m_supercellId = stream.ReadString(900000);
			m_protectionDurationSeconds = stream.ReadInt();
			m_expLevel = stream.ReadInt();
			m_leagueType = stream.ReadInt();
			m_score = stream.ReadInt();
			m_duelScore = stream.ReadInt();
			m_friendState = stream.ReadInt();
			m_value84 = stream.ReadInt();

			if (stream.ReadBoolean())
			{
				m_allianceId = stream.ReadLong();
				m_allianceBadgeId = stream.ReadInt();
				m_allianceName = stream.ReadString(900000);
				m_allianceRole = stream.ReadInt();
				m_allianceLevel = stream.ReadInt();
			}

			if (stream.ReadBoolean())
			{
				m_liveReplayId = stream.ReadLong();
				m_value128 = stream.ReadInt();
			}
		}

		public void Encode(ChecksumEncoder encoder)
		{
			encoder.WriteLong(m_avatarId);

			if (m_homeId != null)
			{
				encoder.WriteBoolean(true);
				encoder.WriteLong(m_homeId);
			}
			else
			{
				encoder.WriteBoolean(false);
			}

			encoder.WriteString(m_name);
			encoder.WriteString(null);
			encoder.WriteString(m_gamecenterId);
			encoder.WriteString(m_value40);
			encoder.WriteString(m_supercellId);
			encoder.WriteInt(m_protectionDurationSeconds);
			encoder.WriteInt(m_expLevel);
			encoder.WriteInt(m_leagueType);
			encoder.WriteInt(m_score);
			encoder.WriteInt(m_duelScore);
			encoder.WriteInt(m_friendState);
			encoder.WriteInt(m_value84);

			if (m_allianceId != null)
			{
				encoder.WriteBoolean(true);
				encoder.WriteLong(m_allianceId);
				encoder.WriteInt(m_allianceBadgeId);
				encoder.WriteString(m_allianceName);
				encoder.WriteInt(m_allianceRole);
				encoder.WriteInt(m_allianceLevel);
			}
			else
			{
				encoder.WriteBoolean(false);
			}

			if (m_liveReplayId != null)
			{
				encoder.WriteBoolean(true);
				encoder.WriteLong(m_liveReplayId);
				encoder.WriteInt(m_value128);
			}
			else
			{
				encoder.WriteBoolean(false);
			}
		}

		public void Destruct()
		{
			m_avatarId = null;
			m_homeId = null;
			m_name = null;
			m_facebookId = null;
			m_gamecenterId = null;
			m_value40 = null;
			m_supercellId = null;
			m_protectionDurationSeconds = 0;
			m_expLevel = 0;
			m_leagueType = 0;
			m_score = 0;
			m_duelScore = 0;
			m_friendState = -1;
			m_value84 = 0;
			m_allianceId = null;
			m_allianceBadgeId = -1;
			m_allianceName = null;
			m_allianceRole = 0;
			m_allianceLevel = 0;
			m_liveReplayId = null;
			m_value128 = 0;
		}

		public LogicLong GetAvatarId()
		{
			return m_avatarId;
		}

		public void SetAvatarId(LogicLong value)
		{
			m_avatarId = value;
		}

		public LogicLong GetHomeId()
		{
			return m_homeId;
		}

		public void SetHomeId(LogicLong value)
		{
			m_homeId = value;
		}

		public string GetName()
		{
			return m_name;
		}

		public void SetName(string value)
		{
			m_name = value;
		}

		public string GetFacebookId()
		{
			return m_facebookId;
		}

		public string GetGamecenterId()
		{
			return m_gamecenterId;
		}

		public void SetGamecenterId(string value)
		{
			m_gamecenterId = value;
		}

		public string GetSupercellId()
		{
			return m_supercellId;
		}

		public void SetSupercellId(string value)
		{
			m_supercellId = value;
		}

		public int GetProtectionDurationSeconds()
		{
			return m_protectionDurationSeconds;
		}

		public void SetProtectionDurationSeconds(int value)
		{
			m_protectionDurationSeconds = value;
		}

		public int GetExpLevel()
		{
			return m_expLevel;
		}

		public void SetExpLevel(int value)
		{
			m_expLevel = value;
		}

		public int GetLeagueType()
		{
			return m_leagueType;
		}

		public void SetLeagueType(int value)
		{
			m_leagueType = value;
		}

		public int GetScore()
		{
			return m_score;
		}

		public void SetScore(int value)
		{
			m_score = value;
		}

		public int GetDuelScore()
		{
			return m_duelScore;
		}

		public void SetDuelScore(int value)
		{
			m_duelScore = value;
		}

		public int GetFriendState()
		{
			return m_friendState;
		}

		public void SetFriendState(int value)
		{
			m_friendState = value;
		}

		public LogicLong GetAllianceId()
		{
			return m_allianceId;
		}

		public void SetAllianceId(LogicLong value)
		{
			m_allianceId = value;
		}

		public int GetAllianceBadgeId()
		{
			return m_allianceBadgeId;
		}

		public void SetAllianceBadgeId(int value)
		{
			m_allianceBadgeId = value;
		}

		public string GetAllianceName()
		{
			return m_allianceName;
		}

		public void SetAllianceName(string value)
		{
			m_allianceName = value;
		}

		public int GetAllianceRole()
		{
			return m_allianceRole;
		}

		public void SetAllianceRole(int value)
		{
			m_allianceRole = value;
		}

		public int GetAllianceLevel()
		{
			return m_allianceLevel;
		}

		public void SetAllianceLevel(int value)
		{
			m_allianceLevel = value;
		}

		public LogicLong GetLiveReplayId()
		{
			return m_liveReplayId;
		}

		public void SetLiveReplayId(LogicLong value)
		{
			m_liveReplayId = value;
		}
	}
}