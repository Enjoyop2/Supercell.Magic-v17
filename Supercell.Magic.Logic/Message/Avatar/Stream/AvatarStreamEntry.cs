using Supercell.Magic.Titan.DataStream;
using Supercell.Magic.Titan.Json;
using Supercell.Magic.Titan.Math;

namespace Supercell.Magic.Logic.Message.Avatar.Stream
{
	public abstract class AvatarStreamEntry
	{
		private LogicLong m_id;
		private LogicLong m_senderAvatarId;
		private string m_senderName;
		private int m_senderLevel;
		private int m_senderLeagueType;
		private int m_ageSeconds;
		private bool m_removed;
		private bool m_isNew;

		protected AvatarStreamEntry()
		{
			m_isNew = true;
		}

		public virtual void Decode(ByteStream stream)
		{
			m_id = stream.ReadLong();

			if (stream.ReadBoolean())
			{
				m_senderAvatarId = stream.ReadLong();
			}

			m_senderName = stream.ReadString(900000);
			m_senderLevel = stream.ReadInt();
			m_senderLeagueType = stream.ReadInt();
			m_ageSeconds = stream.ReadInt();
			m_removed = stream.ReadBoolean();
			m_isNew = stream.ReadBoolean();
		}

		public virtual void Encode(ChecksumEncoder encoder)
		{
			encoder.WriteLong(m_id ?? new LogicLong());

			if (m_senderAvatarId != null)
			{
				encoder.WriteBoolean(true);
				encoder.WriteLong(m_senderAvatarId);
			}
			else
			{
				encoder.WriteBoolean(false);
			}

			encoder.WriteString(m_senderName);
			encoder.WriteInt(m_senderLevel);
			encoder.WriteInt(m_senderLeagueType);
			encoder.WriteInt(m_ageSeconds);
			encoder.WriteBoolean(m_removed);
			encoder.WriteBoolean(m_isNew);
		}

		public virtual void Destruct()
		{
			m_id = null;
			m_senderAvatarId = null;
			m_senderName = null;
			m_senderLevel = 0;
			m_senderLeagueType = 0;
			m_ageSeconds = 0;
			m_removed = false;
			m_isNew = true;
		}

		public LogicLong GetId()
		{
			return m_id;
		}

		public void SetId(LogicLong value)
		{
			m_id = value;
		}

		public LogicLong GetSenderAvatarId()
		{
			return m_senderAvatarId;
		}

		public void SetSenderAvatarId(LogicLong value)
		{
			m_senderAvatarId = value;
		}

		public string GetSenderName()
		{
			return m_senderName;
		}

		public void SetSenderName(string value)
		{
			m_senderName = value;
		}

		public int GetSenderLevel()
		{
			return m_senderLevel;
		}

		public void SetSenderLevel(int value)
		{
			m_senderLevel = value;
		}

		public int GetSenderLeagueType()
		{
			return m_senderLeagueType;
		}

		public void SetSenderLeagueType(int value)
		{
			m_senderLeagueType = value;
		}

		public int GetAgeSeconds()
		{
			return m_ageSeconds;
		}

		public void SetAgeSeconds(int value)
		{
			m_ageSeconds = value;
		}

		public void SetRemoved()
		{
			m_removed = true;
		}

		public bool IsRemoved()
		{
			return m_removed;
		}

		public virtual void SetIsNew(bool value)
		{
			m_isNew = value;
		}

		public bool IsNew()
		{
			return m_isNew;
		}

		public virtual void Dismiss()
		{
		}

		public virtual bool IsDismissed()
		{
			return true;
		}

		public virtual void UpdateStateFrom(AvatarStreamEntry entry)
		{
		}

		public abstract AvatarStreamEntryType GetStreamEntryType();

		public virtual void Load(LogicJSONObject jsonObject)
		{
			LogicJSONObject senderObject = jsonObject.GetJSONObject("sender");

			if (senderObject != null)
			{
				LogicJSONNumber avatarIdHighNumber = senderObject.GetJSONNumber("avatar_id_hi");

				if (avatarIdHighNumber != null)
				{
					m_senderAvatarId = new LogicLong(avatarIdHighNumber.GetIntValue(), senderObject.GetJSONNumber("avatar_id_lo").GetIntValue());
				}

				m_senderName = senderObject.GetJSONString("name").GetStringValue();
				m_senderLevel = senderObject.GetJSONNumber("exp_lvl").GetIntValue();
				m_senderLeagueType = senderObject.GetJSONNumber("league_type").GetIntValue();

				LogicJSONBoolean isDismissedObject = senderObject.GetJSONBoolean("is_dismissed");

				if (isDismissedObject != null)
				{
					m_removed = isDismissedObject.IsTrue();
				}

				LogicJSONBoolean isNewObject = senderObject.GetJSONBoolean("is_new");

				if (isNewObject != null)
				{
					m_isNew = isNewObject.IsTrue();
				}
			}
		}

		public virtual void Save(LogicJSONObject jsonObject)
		{
			LogicJSONObject senderObject = new LogicJSONObject();

			if (m_senderAvatarId != null)
			{
				senderObject.Put("avatar_id_hi", new LogicJSONNumber(m_senderAvatarId.GetHigherInt()));
				senderObject.Put("avatar_id_lo", new LogicJSONNumber(m_senderAvatarId.GetLowerInt()));
			}

			senderObject.Put("name", new LogicJSONString(m_senderName));
			senderObject.Put("exp_lvl", new LogicJSONNumber(m_senderLevel));
			senderObject.Put("league_type", new LogicJSONNumber(m_senderLeagueType));
			senderObject.Put("is_dismissed", new LogicJSONBoolean(m_removed));
			senderObject.Put("is_new", new LogicJSONBoolean(m_isNew));

			jsonObject.Put("sender", senderObject);
		}
	}
}