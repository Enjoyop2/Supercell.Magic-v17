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
		private string m_name;
		private LogicAvatarAllianceRole m_role;
		private int m_expLevel;
		private int m_leagueType;
		private int m_score;
		private int m_duelScore;
		private int m_donations;
		private int m_donationsReceived;
		private int m_order;
		private int m_previousOrder;
		private int m_duelOrder;
		private int m_previousDuelOrder;
		private int m_townHallLevel;
		private int m_memberAgeInSeconds;
		private int m_warCooldownSecondsLeft;
		private int m_warLeagueCooldownSecondsLeft;
		private int m_warPreference;
		private int m_value140;
		private int m_capitalReputation;
		private int m_capitalReputationLevel;
		private int m_value176;
		private LogicLong m_homeId;
		private int m_friendlyWarCooldownSecondsLeft;
		private long m_lastSeen;

		public AllianceMemberEntry()
		{
			m_value176 = -1;
		}

		public void Decode(ByteStream stream)
		{
			m_avatarId = stream.ReadLong();
			m_name = stream.ReadString(900000);
			m_role = (LogicAvatarAllianceRole)stream.ReadInt();
			m_expLevel = stream.ReadInt();
			m_leagueType = stream.ReadInt();
			m_score = stream.ReadInt();
			m_duelScore = stream.ReadInt();
			m_donations = stream.ReadInt();
			m_donationsReceived = stream.ReadInt();
			m_order = stream.ReadInt();
			m_previousOrder = stream.ReadInt();
			m_duelOrder = stream.ReadInt();
			m_previousDuelOrder = stream.ReadInt();
			m_townHallLevel = stream.ReadInt();
			m_memberAgeInSeconds = stream.ReadInt();
			m_warCooldownSecondsLeft = stream.ReadInt();
			m_warLeagueCooldownSecondsLeft = stream.ReadInt();
			m_warPreference = stream.ReadInt();
			m_value140 = stream.ReadInt();
			m_capitalReputation = stream.ReadInt();
			m_capitalReputationLevel = stream.ReadInt();
			m_value176 = stream.ReadInt();

			if (stream.ReadBoolean())
			{
				m_homeId = stream.ReadLong();
			}

			m_friendlyWarCooldownSecondsLeft = stream.ReadInt();
		}

		public void Encode(ByteStream stream)
		{
			stream.WriteLong(m_avatarId);
			stream.WriteString(m_name);
			stream.WriteInt((int)m_role);
			stream.WriteInt(m_expLevel);
			stream.WriteInt(m_leagueType);
			stream.WriteInt(m_score);
			stream.WriteInt(m_duelScore);
			stream.WriteInt(m_donations);
			stream.WriteInt(m_donationsReceived);
			stream.WriteInt(m_order);
			stream.WriteInt(m_previousOrder);
			stream.WriteInt(m_duelOrder);
			stream.WriteInt(m_previousDuelOrder);
			stream.WriteInt(m_townHallLevel);
			stream.WriteInt(m_memberAgeInSeconds);
			stream.WriteInt(m_warCooldownSecondsLeft);
			stream.WriteInt(m_warLeagueCooldownSecondsLeft);
			stream.WriteInt(m_warPreference);
			stream.WriteInt(m_value140);
			stream.WriteInt(m_capitalReputation);
			stream.WriteInt(m_capitalReputationLevel);
			stream.WriteInt(m_value176);

			if (m_homeId != null)
			{
				stream.WriteBoolean(true);
				stream.WriteLong(m_homeId);
			}
			else
			{
				stream.WriteBoolean(false);
			}

			stream.WriteInt(m_friendlyWarCooldownSecondsLeft);
		}

		public void Destruct()
		{
			m_avatarId = null;
			m_name = null;
			m_role = 0;
			m_expLevel = 0;
			m_leagueType = 0;
			m_score = 0;
			m_duelScore = 0;
			m_donations = 0;
			m_donationsReceived = 0;
			m_order = 0;
			m_previousOrder = 0;
			m_duelOrder = 0;
			m_previousDuelOrder = 0;
			m_townHallLevel = 0;
			m_memberAgeInSeconds = 0;
			m_warCooldownSecondsLeft = 0;
			m_warLeagueCooldownSecondsLeft = 0;
			m_warPreference = 0;
			m_value140 = 0;
			m_capitalReputation = 0;
			m_capitalReputationLevel = 0;
			m_value176 = -1;
			m_homeId = null;
			m_friendlyWarCooldownSecondsLeft = 0;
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
			return m_name;
		}

		public void SetName(string value)
		{
			m_name = value;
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

		public int GetDonations()
		{
			return m_donations;
		}

		public void SetDonations(int value)
		{
			m_donations = value;
		}

		public int GetDonationsReceived()
		{
			return m_donationsReceived;
		}

		public void SetDonationsReceived(int value)
		{
			m_donationsReceived = value;
		}

		public int GetOrder()
		{
			return m_order;
		}

		public void SetOrder(int value)
		{
			m_order = value;
		}

		public int GetPreviousOrder()
		{
			return m_previousOrder;
		}

		public void SetPreviousOrder(int value)
		{
			m_previousOrder = value;
		}

		public int GetDuelOrder()
		{
			return m_duelOrder;
		}

		public void SetDuelOrder(int value)
		{
			m_duelOrder = value;
		}

		public int GetPreviousDuelOrder()
		{
			return m_previousDuelOrder;
		}

		public void SetPreviousDuelOrder(int value)
		{
			m_previousDuelOrder = value;
		}

		public int GetTownHallLevel()
		{
			return m_townHallLevel;
		}

		public void SetTownHallLevel(int value)
		{
			m_townHallLevel = value;
		}

		public int GetMemberAgeInSeconds()
		{
			return m_memberAgeInSeconds;
		}

		public void SetMemberAgeInSeconds(int value)
		{
			m_memberAgeInSeconds = value;
		}

		public int GetWarCooldownSecondsLeft()
		{
			return m_warCooldownSecondsLeft;
		}

		public void SetWarCooldownSecondsLeft(int value)
		{
			m_warCooldownSecondsLeft = value;
		}

		public int GetWarLeagueCooldownSecondsLeft()
		{
			return m_warLeagueCooldownSecondsLeft;
		}

		public void SetWarLeagueCooldownSecondsLeft(int value)
		{
			m_warLeagueCooldownSecondsLeft = value;
		}

		public int GetWarPreference()
		{
			return m_warPreference;
		}

		public void SetWarPreference(int value)
		{
			m_warPreference = value;
		}

		public int GetCapitalReputation()
		{
			return m_capitalReputation;
		}

		public void SetCapitalReputation(int value)
		{
			m_capitalReputation = value;
		}

		public int GetCapitalReputationLevel()
		{
			return m_capitalReputationLevel;
		}

		public void SetCapitalReputationLevel(int value)
		{
			m_capitalReputationLevel = value;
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
			return m_friendlyWarCooldownSecondsLeft;
		}

		public void SetFriendlyWarCooldownSecondsLeft(int value)
		{
			m_friendlyWarCooldownSecondsLeft = value;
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

			if (m_leagueType < 0 || m_leagueType >= table.GetItemCount())
			{
				Debugger.Error("Player league ranking out of bounds");
			}

			return (LogicLeagueData)table.GetItemAt(m_leagueType);
		}

		public bool IsNewMember()
		{
			return m_memberAgeInSeconds < 259200;
		}

		public bool HasWarCooldown()
		{
			return m_warCooldownSecondsLeft > 0;
		}

		public bool HasFriendlyWarCooldown()
		{
			return m_friendlyWarCooldownSecondsLeft > 0;
		}

		public bool HasWarLeagueCooldown()
		{
			return m_warLeagueCooldownSecondsLeft > 0;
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

			m_name = LogicJSONHelper.GetString(jsonObject, "name");
			m_role = (LogicAvatarAllianceRole)LogicJSONHelper.GetInt(jsonObject, "alliance_role");
			m_expLevel = LogicJSONHelper.GetInt(jsonObject, "xp_level");
			m_leagueType = LogicJSONHelper.GetInt(jsonObject, "league_type");
			m_score = LogicJSONHelper.GetInt(jsonObject, "score");
			m_duelScore = LogicJSONHelper.GetInt(jsonObject, "duel_score");
			m_donations = LogicJSONHelper.GetInt(jsonObject, "donations");
			m_donationsReceived = LogicJSONHelper.GetInt(jsonObject, "received_donations");
			m_order = LogicJSONHelper.GetInt(jsonObject, "order");
			m_previousOrder = LogicJSONHelper.GetInt(jsonObject, "prev_order");
			m_duelOrder = LogicJSONHelper.GetInt(jsonObject, "order_v2");
			m_previousDuelOrder = LogicJSONHelper.GetInt(jsonObject, "prev_order_v2");
			m_warCooldownSecondsLeft = LogicJSONHelper.GetInt(jsonObject, "war_cooldown");
			m_warPreference = LogicJSONHelper.GetInt(jsonObject, "war_preference");
			m_townHallLevel = LogicJSONHelper.GetInt(jsonObject, "town_hall_level", 0, false);
			m_warLeagueCooldownSecondsLeft = LogicJSONHelper.GetInt(jsonObject, "war_league_cooldown", 0, false);
			m_friendlyWarCooldownSecondsLeft = LogicJSONHelper.GetInt(jsonObject, "friendly_war_cooldown", 0, false);
			m_capitalReputation = LogicJSONHelper.GetInt(jsonObject, "capital_reputation", 0, false);
			m_capitalReputationLevel = LogicJSONHelper.GetInt(jsonObject, "capital_reputation_level", 0, false);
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

			jsonObject.Put("name", new LogicJSONString(m_name));
			jsonObject.Put("alliance_role", new LogicJSONNumber((int)m_role));
			jsonObject.Put("xp_level", new LogicJSONNumber(m_expLevel));
			jsonObject.Put("league_type", new LogicJSONNumber(m_leagueType));
			jsonObject.Put("score", new LogicJSONNumber(m_score));
			jsonObject.Put("duel_score", new LogicJSONNumber(m_duelScore));
			jsonObject.Put("donations", new LogicJSONNumber(m_donations));
			jsonObject.Put("received_donations", new LogicJSONNumber(m_donationsReceived));
			jsonObject.Put("order", new LogicJSONNumber(m_order));
			jsonObject.Put("prev_order", new LogicJSONNumber(m_previousOrder));
			jsonObject.Put("order_v2", new LogicJSONNumber(m_duelOrder));
			jsonObject.Put("prev_order_v2", new LogicJSONNumber(m_previousDuelOrder));
			jsonObject.Put("war_cooldown", new LogicJSONNumber(m_warCooldownSecondsLeft));
			jsonObject.Put("war_preference", new LogicJSONNumber(m_warPreference));
			jsonObject.Put("town_hall_level", new LogicJSONNumber(m_townHallLevel));
			jsonObject.Put("war_league_cooldown", new LogicJSONNumber(m_warLeagueCooldownSecondsLeft));
			jsonObject.Put("friendly_war_cooldown", new LogicJSONNumber(m_friendlyWarCooldownSecondsLeft));
			jsonObject.Put("capital_reputation", new LogicJSONNumber(m_capitalReputation));
			jsonObject.Put("capital_reputation_level", new LogicJSONNumber(m_capitalReputationLevel));
			LogicJSONHelper.SetLong(jsonObject, "last_seen", m_lastSeen);

			return jsonObject;
		}
	}
}