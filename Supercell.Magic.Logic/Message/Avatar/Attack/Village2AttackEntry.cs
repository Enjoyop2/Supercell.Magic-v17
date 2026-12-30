using Supercell.Magic.Titan.DataStream;
using Supercell.Magic.Titan.Json;
using Supercell.Magic.Titan.Math;

namespace Supercell.Magic.Logic.Message.Avatar.Attack
{
	public class Village2AttackEntry
	{
		public const int ATTACK_ENTRY_TYPE_BASE = 0;
		public const int ATTACK_ENTRY_TYPE_BATTLE_PROGRESS = 1;

		private bool b_new;
		private bool b_removed;

		private LogicLong m_id;
		private LogicLong m_accountId;
		private LogicLong m_avatarId;
		private LogicLong m_homeId;
		private LogicLong m_allianceId;

		private string s_name;
		private string s_allianceName;

		private int i_allianceBadgeId;
		private int i_allianceExpLevel;
		private int i_remainingSeconds;

		public Village2AttackEntry()
		{
			b_new = true;
		}

		public virtual void Encode(ChecksumEncoder encoder)
		{
			encoder.WriteBoolean(b_new);
			encoder.WriteBoolean(b_removed);

			if (!b_removed)
			{
				encoder.WriteLong(m_id);

				if (m_allianceId != null)
				{
					encoder.WriteBoolean(true);
					encoder.WriteLong(m_allianceId);
					encoder.WriteString(s_allianceName);
					encoder.WriteInt(i_allianceBadgeId);
					encoder.WriteInt(i_allianceExpLevel);
				}
				else
				{
					encoder.WriteBoolean(false);
				}

				encoder.WriteLong(m_accountId);
				encoder.WriteLong(m_avatarId);
				encoder.WriteString(s_name);
				encoder.WriteInt(-1);

				if (m_homeId != null)
				{
					encoder.WriteBoolean(true);
					encoder.WriteLong(m_homeId);
				}
				else
				{
					encoder.WriteBoolean(false);
				}

				encoder.WriteVInt(5);
				encoder.WriteVInt(10);
				encoder.WriteVInt(15);
				encoder.WriteVInt(20);
				encoder.WriteBoolean(false);
				encoder.WriteVInt(i_remainingSeconds);
			}
		}

		public virtual void Decode(ByteStream stream)
		{
			b_new = stream.ReadBoolean();
			b_removed = stream.ReadBoolean();

			if (!b_removed)
			{
				m_id = stream.ReadLong();

				if (stream.ReadBoolean())
				{
					m_allianceId = stream.ReadLong();
					s_allianceName = stream.ReadString(900000);
					i_allianceBadgeId = stream.ReadInt();
					i_allianceExpLevel = stream.ReadInt();
				}

				m_accountId = stream.ReadLong();
				m_avatarId = stream.ReadLong();
				s_name = stream.ReadString(900000);

				stream.ReadInt();

				if (stream.ReadBoolean())
				{
					m_homeId = stream.ReadLong();
				}

				stream.ReadVInt();
				stream.ReadVInt();
				stream.ReadVInt();
				stream.ReadVInt();
				stream.ReadBoolean();

				i_remainingSeconds = stream.ReadVInt();
			}
		}

		public virtual int GetAttackEntryType()
		{
			return Village2AttackEntry.ATTACK_ENTRY_TYPE_BASE;
		}

		public bool IsNew()
		{
			return b_new;
		}

		public void SetNew(bool value)
		{
			b_new = value;
		}

		public bool IsRemoved()
		{
			return b_removed;
		}

		public void SetRemoved(bool value)
		{
			b_removed = value;
		}

		public LogicLong GetId()
		{
			return m_id;
		}

		public void SetId(LogicLong value)
		{
			m_id = value;
		}

		public LogicLong GetAccountId()
		{
			return m_accountId;
		}

		public void SetAccountId(LogicLong value)
		{
			m_accountId = value;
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

		public LogicLong GetAllianceId()
		{
			return m_allianceId;
		}

		public void SetAllianceId(LogicLong value)
		{
			m_allianceId = value;
		}

		public string GetName()
		{
			return s_name;
		}

		public void SetName(string value)
		{
			s_name = value;
		}

		public string GetAllianceName()
		{
			return s_allianceName;
		}

		public void SetAllianceName(string value)
		{
			s_allianceName = value;
		}

		public int GetAllianceBadgeId()
		{
			return i_allianceBadgeId;
		}

		public void SetAllianceBadgeId(int value)
		{
			i_allianceBadgeId = value;
		}

		public int GetAllianceExpLevel()
		{
			return i_allianceExpLevel;
		}

		public void SetAllianceExpLevel(int value)
		{
			i_allianceExpLevel = value;
		}

		public int GetRemainingSeconds()
		{
			return i_remainingSeconds;
		}

		public void SetRemainingSeconds(int value)
		{
			i_remainingSeconds = value;
		}

		public virtual void Load(LogicJSONObject jsonObject)
		{
			LogicJSONNumber allianceIdHighNumber = jsonObject.GetJSONNumber("alliance_id_hi");

			if (allianceIdHighNumber != null)
			{
				m_allianceId = new LogicLong(allianceIdHighNumber.GetIntValue(), jsonObject.GetJSONNumber("alliance_id_lo").GetIntValue());
				s_allianceName = jsonObject.GetJSONString("alliance_name").GetStringValue();
				i_allianceBadgeId = jsonObject.GetJSONNumber("alliance_badge").GetIntValue();
				i_allianceExpLevel = jsonObject.GetJSONNumber("alliance_xp_lvl").GetIntValue();
			}

			m_accountId = new LogicLong(jsonObject.GetJSONNumber("acc_id_hi").GetIntValue(), jsonObject.GetJSONNumber("acc_id_lo").GetIntValue());
			m_avatarId = new LogicLong(jsonObject.GetJSONNumber("avatar_id_hi").GetIntValue(), jsonObject.GetJSONNumber("avatar_id_lo").GetIntValue());

			LogicJSONNumber homeIdHighNumber = jsonObject.GetJSONNumber("home_id_hi");

			if (homeIdHighNumber != null)
			{
				m_homeId = new LogicLong(homeIdHighNumber.GetIntValue(), jsonObject.GetJSONNumber("home_id_lo").GetIntValue());
			}

			s_name = jsonObject.GetJSONString("name").GetStringValue();
			i_remainingSeconds = jsonObject.GetJSONNumber("remainingSecs").GetIntValue();
		}

		public virtual void Save(LogicJSONObject jsonObject)
		{
			if (m_allianceId != null)
			{
				jsonObject.Put("alliance_id_hi", new LogicJSONNumber(m_allianceId.GetHigherInt()));
				jsonObject.Put("alliance_id_lo", new LogicJSONNumber(m_allianceId.GetLowerInt()));
				jsonObject.Put("alliance_name", new LogicJSONString(s_allianceName));
				jsonObject.Put("alliance_badge", new LogicJSONNumber(i_allianceBadgeId));
				jsonObject.Put("alliance_xp_lvl", new LogicJSONNumber(i_allianceExpLevel));
			}

			jsonObject.Put("acc_id_hi", new LogicJSONNumber(m_accountId.GetHigherInt()));
			jsonObject.Put("acc_id_lo", new LogicJSONNumber(m_accountId.GetLowerInt()));
			jsonObject.Put("avatar_id_hi", new LogicJSONNumber(m_avatarId.GetHigherInt()));
			jsonObject.Put("avatar_id_lo", new LogicJSONNumber(m_avatarId.GetLowerInt()));

			if (m_homeId != null)
			{
				jsonObject.Put("home_id_hi", new LogicJSONNumber(m_homeId.GetHigherInt()));
				jsonObject.Put("home_id_lo", new LogicJSONNumber(m_homeId.GetLowerInt()));
			}

			jsonObject.Put("name", new LogicJSONString(s_name));
			jsonObject.Put("remainingSecs", new LogicJSONNumber(i_remainingSeconds));
		}
	}
}