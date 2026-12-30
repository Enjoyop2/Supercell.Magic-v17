using Supercell.Magic.Titan.DataStream;
using Supercell.Magic.Titan.Math;

namespace Supercell.Magic.Logic.Message.Friend
{
	public class FriendEntry
	{
		private LogicLong m_avatarId;
		private LogicLong m_homeId;
		private string s_name;
		private string s_facebookId;
		private string s_gamecenterId;
		private string s_value40;
		private string s_supercellId;
		private int i_protectionDurationSeconds;
		private int i_expLevel;
		private int i_leagueType;
		private int i_score;
		private int i_duelScore;
		private int i_friendState;
		private int i_value84;
		private LogicLong m_allianceId;
		private int i_allianceBadgeId;
		private string s_allianceName;
		private int i_allianceRole;
		private int i_allianceLevel;
		private LogicLong m_liveReplayId;
		private int i_value128;

		public FriendEntry()
		{
			i_friendState = -1;
			i_allianceBadgeId = -1;
		}

		public void Decode(ByteStream stream)
		{
			m_avatarId = stream.ReadLong();

			if (stream.ReadBoolean())
			{
				m_homeId = stream.ReadLong();
			}

			s_name = stream.ReadString(900000);
			s_facebookId = stream.ReadString(900000);
			s_gamecenterId = stream.ReadString(900000);
			s_value40 = stream.ReadString(900000);
			s_supercellId = stream.ReadString(900000);
			i_protectionDurationSeconds = stream.ReadInt();
			i_expLevel = stream.ReadInt();
			i_leagueType = stream.ReadInt();
			i_score = stream.ReadInt();
			i_duelScore = stream.ReadInt();
			i_friendState = stream.ReadInt();
			i_value84 = stream.ReadInt();

			if (stream.ReadBoolean())
			{
				m_allianceId = stream.ReadLong();
				i_allianceBadgeId = stream.ReadInt();
				s_allianceName = stream.ReadString(900000);
				i_allianceRole = stream.ReadInt();
				i_allianceLevel = stream.ReadInt();
			}

			if (stream.ReadBoolean())
			{
				m_liveReplayId = stream.ReadLong();
				i_value128 = stream.ReadInt();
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

			encoder.WriteString(s_name);
			encoder.WriteString(null);
			encoder.WriteString(s_gamecenterId);
			encoder.WriteString(s_value40);
			encoder.WriteString(s_supercellId);
			encoder.WriteInt(i_protectionDurationSeconds);
			encoder.WriteInt(i_expLevel);
			encoder.WriteInt(i_leagueType);
			encoder.WriteInt(i_score);
			encoder.WriteInt(i_duelScore);
			encoder.WriteInt(i_friendState);
			encoder.WriteInt(i_value84);

			if (m_allianceId != null)
			{
				encoder.WriteBoolean(true);
				encoder.WriteLong(m_allianceId);
				encoder.WriteInt(i_allianceBadgeId);
				encoder.WriteString(s_allianceName);
				encoder.WriteInt(i_allianceRole);
				encoder.WriteInt(i_allianceLevel);
			}
			else
			{
				encoder.WriteBoolean(false);
			}

			if (m_liveReplayId != null)
			{
				encoder.WriteBoolean(true);
				encoder.WriteLong(m_liveReplayId);
				encoder.WriteInt(i_value128);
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
			s_name = null;
			s_facebookId = null;
			s_gamecenterId = null;
			s_value40 = null;
			s_supercellId = null;
			i_protectionDurationSeconds = 0;
			i_expLevel = 0;
			i_leagueType = 0;
			i_score = 0;
			i_duelScore = 0;
			i_friendState = -1;
			i_value84 = 0;
			m_allianceId = null;
			i_allianceBadgeId = -1;
			s_allianceName = null;
			i_allianceRole = 0;
			i_allianceLevel = 0;
			m_liveReplayId = null;
			i_value128 = 0;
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
			return s_name;
		}

		public void SetName(string value)
		{
			s_name = value;
		}

		public string GetFacebookId()
		{
			return s_facebookId;
		}

		public string GetGamecenterId()
		{
			return s_gamecenterId;
		}

		public void SetGamecenterId(string value)
		{
			s_gamecenterId = value;
		}

		public string GetSupercellId()
		{
			return s_supercellId;
		}

		public void SetSupercellId(string value)
		{
			s_supercellId = value;
		}

		public int GetProtectionDurationSeconds()
		{
			return i_protectionDurationSeconds;
		}

		public void SetProtectionDurationSeconds(int value)
		{
			i_protectionDurationSeconds = value;
		}

		public int GetExpLevel()
		{
			return i_expLevel;
		}

		public void SetExpLevel(int value)
		{
			i_expLevel = value;
		}

		public int GetLeagueType()
		{
			return i_leagueType;
		}

		public void SetLeagueType(int value)
		{
			i_leagueType = value;
		}

		public int GetScore()
		{
			return i_score;
		}

		public void SetScore(int value)
		{
			i_score = value;
		}

		public int GetDuelScore()
		{
			return i_duelScore;
		}

		public void SetDuelScore(int value)
		{
			i_duelScore = value;
		}

		public int GetFriendState()
		{
			return i_friendState;
		}

		public void SetFriendState(int value)
		{
			i_friendState = value;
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
			return i_allianceBadgeId;
		}

		public void SetAllianceBadgeId(int value)
		{
			i_allianceBadgeId = value;
		}

		public string GetAllianceName()
		{
			return s_allianceName;
		}

		public void SetAllianceName(string value)
		{
			s_allianceName = value;
		}

		public int GetAllianceRole()
		{
			return i_allianceRole;
		}

		public void SetAllianceRole(int value)
		{
			i_allianceRole = value;
		}

		public int GetAllianceLevel()
		{
			return i_allianceLevel;
		}

		public void SetAllianceLevel(int value)
		{
			i_allianceLevel = value;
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