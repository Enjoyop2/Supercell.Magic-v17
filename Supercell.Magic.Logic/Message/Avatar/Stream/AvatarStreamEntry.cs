using Supercell.Magic.Titan.DataStream;
using Supercell.Magic.Titan.Json;
using Supercell.Magic.Titan.Math;

namespace Supercell.Magic.Logic.Message.Avatar.Stream
{
	public abstract class AvatarStreamEntry
	{
		private LogicLong m_id;
		private LogicLong m_senderAvatarId;
		private string s_senderName;
		private int i_senderLevel;
		private int i_senderLeagueType;
		private int i_ageSeconds;
		private bool b_removed;
		private bool b_isNew;

		protected AvatarStreamEntry()
		{
			b_isNew = true;
		}

		public virtual void Decode(ByteStream stream)
		{
			m_id = stream.ReadLong();

			if (stream.ReadBoolean())
			{
				m_senderAvatarId = stream.ReadLong();
			}

			s_senderName = stream.ReadString(900000);
			i_senderLevel = stream.ReadInt();
			i_senderLeagueType = stream.ReadInt();
			i_ageSeconds = stream.ReadInt();
			b_removed = stream.ReadBoolean();
			b_isNew = stream.ReadBoolean();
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

			encoder.WriteString(s_senderName);
			encoder.WriteInt(i_senderLevel);
			encoder.WriteInt(i_senderLeagueType);
			encoder.WriteInt(i_ageSeconds);
			encoder.WriteBoolean(b_removed);
			encoder.WriteBoolean(b_isNew);
		}

		public virtual void Destruct()
		{
			m_id = null;
			m_senderAvatarId = null;
			s_senderName = null;
			i_senderLevel = 0;
			i_senderLeagueType = 0;
			i_ageSeconds = 0;
			b_removed = false;
			b_isNew = true;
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
			return s_senderName;
		}

		public void SetSenderName(string value)
		{
			s_senderName = value;
		}

		public int GetSenderLevel()
		{
			return i_senderLevel;
		}

		public void SetSenderLevel(int value)
		{
			i_senderLevel = value;
		}

		public int GetSenderLeagueType()
		{
			return i_senderLeagueType;
		}

		public void SetSenderLeagueType(int value)
		{
			i_senderLeagueType = value;
		}

		public int GetAgeSeconds()
		{
			return i_ageSeconds;
		}

		public void SetAgeSeconds(int value)
		{
			i_ageSeconds = value;
		}

		public void SetRemoved()
		{
			b_removed = true;
		}

		public bool IsRemoved()
		{
			return b_removed;
		}

		public virtual void SetIsNew(bool value)
		{
			b_isNew = value;
		}

		public bool IsNew()
		{
			return b_isNew;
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

				s_senderName = senderObject.GetJSONString("name").GetStringValue();
				i_senderLevel = senderObject.GetJSONNumber("exp_lvl").GetIntValue();
				i_senderLeagueType = senderObject.GetJSONNumber("league_type").GetIntValue();

				LogicJSONBoolean isDismissedObject = senderObject.GetJSONBoolean("is_dismissed");

				if (isDismissedObject != null)
				{
					b_removed = isDismissedObject.IsTrue();
				}

				LogicJSONBoolean isNewObject = senderObject.GetJSONBoolean("is_new");

				if (isNewObject != null)
				{
					b_isNew = isNewObject.IsTrue();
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

			senderObject.Put("name", new LogicJSONString(s_senderName));
			senderObject.Put("exp_lvl", new LogicJSONNumber(i_senderLevel));
			senderObject.Put("league_type", new LogicJSONNumber(i_senderLeagueType));
			senderObject.Put("is_dismissed", new LogicJSONBoolean(b_removed));
			senderObject.Put("is_new", new LogicJSONBoolean(b_isNew));

			jsonObject.Put("sender", senderObject);
		}
	}
}