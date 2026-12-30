using Supercell.Magic.Logic.Avatar;
using Supercell.Magic.Logic.Data;
using Supercell.Magic.Logic.Helper;
using Supercell.Magic.Titan.DataStream;
using Supercell.Magic.Titan.Debug;
using Supercell.Magic.Titan.Json;
using Supercell.Magic.Titan.Math;

namespace Supercell.Magic.Logic.Message.Alliance
{
	public class AllianceMemberEntry
	{
		private LogicLong m_avatarId;
		private string s_name;
		private LogicAvatarAllianceRole m_role;
		private int i_expLevel;
		private int i_leagueType;
		private int i_score;
		private int i_duelScore;
		private int i_donations;
		private int i_donationsReceived;
		private int i_order;
		private int i_previousOrder;
		private int i_duelOrder;
		private int i_previousDuelOrder;
		private int i_townHallLevel;
		private int i_memberAgeInSeconds;
		private int i_warCooldownSecondsLeft;
		private int i_warLeagueCooldownSecondsLeft;
		private int i_warPreference;
		private int i_value140;
		private int i_capitalReputation;
		private int i_capitalReputationLevel;
		private int i_value176;
		private LogicLong m_homeId;
		private int i_friendlyWarCooldownSecondsLeft;
		private long m_lastSeen;

		public AllianceMemberEntry()
		{
			i_value176 = -1;
		}

		public void Decode(ByteStream stream)
		{
			m_avatarId = stream.ReadLong();
			s_name = stream.ReadString(900000);
			m_role = (LogicAvatarAllianceRole)stream.ReadInt();
			i_expLevel = stream.ReadInt();
			i_leagueType = stream.ReadInt();
			i_score = stream.ReadInt();
			i_duelScore = stream.ReadInt();
			i_donations = stream.ReadInt();
			i_donationsReceived = stream.ReadInt();
			i_order = stream.ReadInt();
			i_previousOrder = stream.ReadInt();
			i_duelOrder = stream.ReadInt();
			i_previousDuelOrder = stream.ReadInt();
			i_townHallLevel = stream.ReadInt();
			i_memberAgeInSeconds = stream.ReadInt();
			i_warCooldownSecondsLeft = stream.ReadInt();
			i_warLeagueCooldownSecondsLeft = stream.ReadInt();
			i_warPreference = stream.ReadInt();
			i_value140 = stream.ReadInt();
			i_capitalReputation = stream.ReadInt();
			i_capitalReputationLevel = stream.ReadInt();
			i_value176 = stream.ReadInt();

			if (stream.ReadBoolean())
			{
				m_homeId = stream.ReadLong();
			}

			i_friendlyWarCooldownSecondsLeft = stream.ReadInt();
		}

		public void Encode(ByteStream stream)
		{
			stream.WriteLong(m_avatarId);
			stream.WriteString(s_name);
			stream.WriteInt((int)m_role);
			stream.WriteInt(i_expLevel);
			stream.WriteInt(i_leagueType);
			stream.WriteInt(i_score);
			stream.WriteInt(i_duelScore);
			stream.WriteInt(i_donations);
			stream.WriteInt(i_donationsReceived);
			stream.WriteInt(i_order);
			stream.WriteInt(i_previousOrder);
			stream.WriteInt(i_duelOrder);
			stream.WriteInt(i_previousDuelOrder);
			stream.WriteInt(i_townHallLevel);
			stream.WriteInt(i_memberAgeInSeconds);
			stream.WriteInt(i_warCooldownSecondsLeft);
			stream.WriteInt(i_warLeagueCooldownSecondsLeft);
			stream.WriteInt(i_warPreference);
			stream.WriteInt(i_value140);
			stream.WriteInt(i_capitalReputation);
			stream.WriteInt(i_capitalReputationLevel);
			stream.WriteInt(i_value176);

			if (m_homeId != null)
			{
				stream.WriteBoolean(true);
				stream.WriteLong(m_homeId);
			}
			else
			{
				stream.WriteBoolean(false);
			}

			stream.WriteInt(i_friendlyWarCooldownSecondsLeft);
		}

		public void Destruct()
		{
			m_avatarId = null;
			s_name = null;
			m_role = 0;
			i_expLevel = 0;
			i_leagueType = 0;
			i_score = 0;
			i_duelScore = 0;
			i_donations = 0;
			i_donationsReceived = 0;
			i_order = 0;
			i_previousOrder = 0;
			i_duelOrder = 0;
			i_previousDuelOrder = 0;
			i_townHallLevel = 0;
			i_memberAgeInSeconds = 0;
			i_warCooldownSecondsLeft = 0;
			i_warLeagueCooldownSecondsLeft = 0;
			i_warPreference = 0;
			i_value140 = 0;
			i_capitalReputation = 0;
			i_capitalReputationLevel = 0;
			i_value176 = -1;
			m_homeId = null;
			i_friendlyWarCooldownSecondsLeft = 0;
			m_lastSeen = 0;
		}

		public LogicLong GetAvatarId()
		{
			return m_avatarId;
		}

		public void SetAvatarId(LogicLong value)
		{
			m_avatarId = value;
		}

		public string GetName()
		{
			return s_name;
		}

		public void SetName(string value)
		{
			s_name = value;
		}

		public LogicAvatarAllianceRole GetRole()
		{
			return m_role;
		}

		public void SetRole(LogicAvatarAllianceRole value)
		{
			m_role = value;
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

		public int GetDonations()
		{
			return i_donations;
		}

		public void SetDonations(int value)
		{
			i_donations = value;
		}

		public int GetDonationsReceived()
		{
			return i_donationsReceived;
		}

		public void SetDonationsReceived(int value)
		{
			i_donationsReceived = value;
		}

		public int GetOrder()
		{
			return i_order;
		}

		public void SetOrder(int value)
		{
			i_order = value;
		}

		public int GetPreviousOrder()
		{
			return i_previousOrder;
		}

		public void SetPreviousOrder(int value)
		{
			i_previousOrder = value;
		}

		public int GetDuelOrder()
		{
			return i_duelOrder;
		}

		public void SetDuelOrder(int value)
		{
			i_duelOrder = value;
		}

		public int GetPreviousDuelOrder()
		{
			return i_previousDuelOrder;
		}

		public void SetPreviousDuelOrder(int value)
		{
			i_previousDuelOrder = value;
		}

		public int GetTownHallLevel()
		{
			return i_townHallLevel;
		}

		public void SetTownHallLevel(int value)
		{
			i_townHallLevel = value;
		}

		public int GetMemberAgeInSeconds()
		{
			return i_memberAgeInSeconds;
		}

		public void SetMemberAgeInSeconds(int value)
		{
			i_memberAgeInSeconds = value;
		}

		public int GetWarCooldownSecondsLeft()
		{
			return i_warCooldownSecondsLeft;
		}

		public void SetWarCooldownSecondsLeft(int value)
		{
			i_warCooldownSecondsLeft = value;
		}

		public int GetWarLeagueCooldownSecondsLeft()
		{
			return i_warLeagueCooldownSecondsLeft;
		}

		public void SetWarLeagueCooldownSecondsLeft(int value)
		{
			i_warLeagueCooldownSecondsLeft = value;
		}

		public int GetWarPreference()
		{
			return i_warPreference;
		}

		public void SetWarPreference(int value)
		{
			i_warPreference = value;
		}

		public int GetCapitalReputation()
		{
			return i_capitalReputation;
		}

		public void SetCapitalReputation(int value)
		{
			i_capitalReputation = value;
		}

		public int GetCapitalReputationLevel()
		{
			return i_capitalReputationLevel;
		}

		public void SetCapitalReputationLevel(int value)
		{
			i_capitalReputationLevel = value;
		}

		public LogicLong GetHomeId()
		{
			return m_homeId;
		}

		public void SetHomeId(LogicLong value)
		{
			m_homeId = value;
		}

		public int GetFriendlyWarCooldownSecondsLeft()
		{
			return i_friendlyWarCooldownSecondsLeft;
		}

		public void SetFriendlyWarCooldownSecondsLeft(int value)
		{
			i_friendlyWarCooldownSecondsLeft = value;
		}

		public long GetLastSeen()
		{
			return m_lastSeen;
		}

		public void SetLastSeen(long value)
		{
			m_lastSeen = value;
		}

		public LogicLeagueData GetLeagueTypeData()
		{
			LogicDataTable table = LogicDataTables.GetTable(LogicDataType.LEAGUE);

			if (i_leagueType < 0 || i_leagueType >= table.GetItemCount())
			{
				Debugger.Error("Player league ranking out of bounds");
			}

			return (LogicLeagueData)table.GetItemAt(i_leagueType);
		}

		public bool IsNewMember()
		{
			return i_memberAgeInSeconds < 259200;
		}

		public bool HasWarCooldown()
		{
			return i_warCooldownSecondsLeft > 0;
		}

		public bool HasFriendlyWarCooldown()
		{
			return i_friendlyWarCooldownSecondsLeft > 0;
		}

		public bool HasWarLeagueCooldown()
		{
			return i_warLeagueCooldownSecondsLeft > 0;
		}

		public bool HasLowerRoleThan(LogicAvatarAllianceRole role)
		{
			return AllianceMemberEntry.HasLowerRole(m_role, role);
		}

		public static bool HasLowerRole(LogicAvatarAllianceRole role1, LogicAvatarAllianceRole role2)
		{
			switch (role2)
			{
				case LogicAvatarAllianceRole.LEADER:
					return role1 != LogicAvatarAllianceRole.LEADER;
				case LogicAvatarAllianceRole.ELDER:
					return role1 == LogicAvatarAllianceRole.MEMBER;
				case LogicAvatarAllianceRole.CO_LEADER:
					return role1 != LogicAvatarAllianceRole.LEADER &&
						   role1 != LogicAvatarAllianceRole.CO_LEADER;
				default:
					return false;
			}
		}

		public void Load(LogicJSONObject jsonObject)
		{
			LogicJSONNumber avatarIdHighObject = jsonObject.GetJSONNumber("avatar_id_high");
			LogicJSONNumber avatarIdLowObject = jsonObject.GetJSONNumber("avatar_id_low");

			if (avatarIdHighObject != null && avatarIdLowObject != null)
			{
				m_avatarId = new LogicLong(avatarIdHighObject.GetIntValue(), avatarIdLowObject.GetIntValue());
			}

			LogicJSONNumber homeIdHighObject = jsonObject.GetJSONNumber("home_id_high");
			LogicJSONNumber homeIdLowObject = jsonObject.GetJSONNumber("home_id_low");

			if (homeIdHighObject != null && homeIdLowObject != null)
			{
				m_homeId = new LogicLong(homeIdHighObject.GetIntValue(), homeIdLowObject.GetIntValue());
			}

			s_name = LogicJSONHelper.GetString(jsonObject, "name");
			m_role = (LogicAvatarAllianceRole)LogicJSONHelper.GetInt(jsonObject, "alliance_role");
			i_expLevel = LogicJSONHelper.GetInt(jsonObject, "xp_level");
			i_leagueType = LogicJSONHelper.GetInt(jsonObject, "league_type");
			i_score = LogicJSONHelper.GetInt(jsonObject, "score");
			i_duelScore = LogicJSONHelper.GetInt(jsonObject, "duel_score");
			i_donations = LogicJSONHelper.GetInt(jsonObject, "donations");
			i_donationsReceived = LogicJSONHelper.GetInt(jsonObject, "received_donations");
			i_order = LogicJSONHelper.GetInt(jsonObject, "order");
			i_previousOrder = LogicJSONHelper.GetInt(jsonObject, "prev_order");
			i_duelOrder = LogicJSONHelper.GetInt(jsonObject, "order_v2");
			i_previousDuelOrder = LogicJSONHelper.GetInt(jsonObject, "prev_order_v2");
			i_warCooldownSecondsLeft = LogicJSONHelper.GetInt(jsonObject, "war_cooldown");
			i_warPreference = LogicJSONHelper.GetInt(jsonObject, "war_preference");
			i_townHallLevel = LogicJSONHelper.GetInt(jsonObject, "town_hall_level", 0, false);
			i_warLeagueCooldownSecondsLeft = LogicJSONHelper.GetInt(jsonObject, "war_league_cooldown", 0, false);
			i_friendlyWarCooldownSecondsLeft = LogicJSONHelper.GetInt(jsonObject, "friendly_war_cooldown", 0, false);
			i_capitalReputation = LogicJSONHelper.GetInt(jsonObject, "capital_reputation", 0, false);
			i_capitalReputationLevel = LogicJSONHelper.GetInt(jsonObject, "capital_reputation_level", 0, false);
			m_lastSeen = LogicJSONHelper.GetLong(jsonObject, "last_seen", 0);
		}

		public LogicJSONObject Save()
		{
			LogicJSONObject jsonObject = new LogicJSONObject();

			jsonObject.Put("avatar_id_high", new LogicJSONNumber(m_avatarId.GetHigherInt()));
			jsonObject.Put("avatar_id_low", new LogicJSONNumber(m_avatarId.GetLowerInt()));

			if (m_homeId != null)
			{
				jsonObject.Put("home_id_high", new LogicJSONNumber(m_homeId.GetHigherInt()));
				jsonObject.Put("home_id_low", new LogicJSONNumber(m_homeId.GetLowerInt()));
			}

			jsonObject.Put("name", new LogicJSONString(s_name));
			jsonObject.Put("alliance_role", new LogicJSONNumber((int)m_role));
			jsonObject.Put("xp_level", new LogicJSONNumber(i_expLevel));
			jsonObject.Put("league_type", new LogicJSONNumber(i_leagueType));
			jsonObject.Put("score", new LogicJSONNumber(i_score));
			jsonObject.Put("duel_score", new LogicJSONNumber(i_duelScore));
			jsonObject.Put("donations", new LogicJSONNumber(i_donations));
			jsonObject.Put("received_donations", new LogicJSONNumber(i_donationsReceived));
			jsonObject.Put("order", new LogicJSONNumber(i_order));
			jsonObject.Put("prev_order", new LogicJSONNumber(i_previousOrder));
			jsonObject.Put("order_v2", new LogicJSONNumber(i_duelOrder));
			jsonObject.Put("prev_order_v2", new LogicJSONNumber(i_previousDuelOrder));
			jsonObject.Put("war_cooldown", new LogicJSONNumber(i_warCooldownSecondsLeft));
			jsonObject.Put("war_preference", new LogicJSONNumber(i_warPreference));
			jsonObject.Put("town_hall_level", new LogicJSONNumber(i_townHallLevel));
			jsonObject.Put("war_league_cooldown", new LogicJSONNumber(i_warLeagueCooldownSecondsLeft));
			jsonObject.Put("friendly_war_cooldown", new LogicJSONNumber(i_friendlyWarCooldownSecondsLeft));
			jsonObject.Put("capital_reputation", new LogicJSONNumber(i_capitalReputation));
			jsonObject.Put("capital_reputation_level", new LogicJSONNumber(i_capitalReputationLevel));
			LogicJSONHelper.SetLong(jsonObject, "last_seen", m_lastSeen);

			return jsonObject;
		}
	}
}