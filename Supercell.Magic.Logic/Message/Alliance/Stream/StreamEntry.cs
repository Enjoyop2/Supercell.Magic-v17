using Supercell.Magic.Logic.Avatar;
using Supercell.Magic.Logic.Helper;
using Supercell.Magic.Titan.DataStream;
using Supercell.Magic.Titan.Json;
using Supercell.Magic.Titan.Math;
using Supercell.Magic.Titan.Util;

namespace Supercell.Magic.Logic.Message.Alliance.Stream
{
	public abstract class StreamEntry
	{
		private LogicLong m_id;
		private LogicLong m_senderAvatarId;
		private LogicLong m_homeId;
		private bool b_removed;
		private bool b_lastRead;
		private string s_senderName;
		private int i_senderLevel;
		private int i_senderLeagueType;
		private LogicAvatarAllianceRole m_senderRole;
		private int i_ageSeconds;
		private AllianceStreamEntryReactionSet m_reactionSet;
		private int i_pinState;
		private LogicArrayList<ChatTagMeta> m_value88;

		protected StreamEntry()
		{
			m_id = new LogicLong();
			s_senderName = string.Empty;
			m_reactionSet = new AllianceStreamEntryReactionSet();
		}

		public virtual void Decode(ByteStream stream)
		{
			m_id = stream.ReadLong();

			bool hasSenderAvatarId = stream.ReadBoolean();
			bool hasHomeId = stream.ReadBoolean();

			b_removed = stream.ReadBoolean();

			if (hasSenderAvatarId)
			{
				m_senderAvatarId = stream.ReadLong();
			}

			if (hasHomeId)
			{
				m_homeId = stream.ReadLong();
			}

			s_senderName = stream.ReadStringReference(900000);
			i_senderLevel = stream.ReadInt();
			i_senderLeagueType = stream.ReadInt();
			m_senderRole = (LogicAvatarAllianceRole)stream.ReadInt();
			i_ageSeconds = stream.ReadInt();

			if (stream.ReadBoolean())
			{
				m_reactionSet = new AllianceStreamEntryReactionSet();
				m_reactionSet.Decode(stream);
			}

			i_pinState = stream.ReadInt();

			int count = stream.ReadVInt();

			if (count > 0)
			{
				m_value88 = new LogicArrayList<ChatTagMeta>(count);

				for (int i = 0; i < count; i++)
				{
					ChatTagMeta chatTagMeta = new ChatTagMeta();
					chatTagMeta.Decode(stream);
					m_value88.Add(chatTagMeta);
				}
			}
		}

		public virtual void Encode(ChecksumEncoder encoder)
		{
			encoder.WriteLong(m_id);

			encoder.WriteBoolean(m_senderAvatarId != null);
			encoder.WriteBoolean(m_homeId != null);
			encoder.WriteBoolean(b_removed);

			if (m_senderAvatarId != null)
			{
				encoder.WriteLong(m_senderAvatarId);
			}

			if (m_homeId != null)
			{
				encoder.WriteLong(m_homeId);
			}

			encoder.WriteStringReference(s_senderName);
			encoder.WriteInt(i_senderLevel);
			encoder.WriteInt(i_senderLeagueType);
			encoder.WriteInt((int)m_senderRole);
			encoder.WriteInt(i_ageSeconds);

			if (m_reactionSet != null)
			{
				encoder.WriteBoolean(true);
				m_reactionSet.Encode(encoder);
			}
			else
			{
				encoder.WriteBoolean(false);
			}

			encoder.WriteInt(i_pinState);

			if (m_value88 != null)
			{
				encoder.WriteVInt(m_value88.Size());

				for (int i = 0; i < m_value88.Size(); i++)
				{
					m_value88[i].Encode(encoder);
				}
			}
			else
			{
				encoder.WriteVInt(0);
			}
		}

		public virtual void Destruct()
		{
			m_id = new LogicLong();
			m_senderAvatarId = null;
			m_homeId = null;
			b_removed = false;
			b_lastRead = false;
			s_senderName = string.Empty;
			i_senderLevel = 0;
			i_senderLeagueType = 0;
			m_senderRole = 0;
			i_ageSeconds = 0;
			m_reactionSet = new AllianceStreamEntryReactionSet();
			i_pinState = 0;
			m_value88 = null;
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

		public LogicLong GetHomeId()
		{
			return m_homeId;
		}

		public void SetHomeId(LogicLong value)
		{
			m_homeId = value;
		}

		public void SetLastRead(bool value)
		{
			b_lastRead = value;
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

		public LogicAvatarAllianceRole GetSenderRole()
		{
			return m_senderRole;
		}

		public void SetSenderRole(LogicAvatarAllianceRole value)
		{
			m_senderRole = value;
		}

		public int GetAgeSeconds()
		{
			return i_ageSeconds;
		}

		public void SetAgeSeconds(int value)
		{
			i_ageSeconds = value;
		}

		public AllianceStreamEntryReactionSet GetReactionSet()
		{
			return m_reactionSet;
		}

		public int GetPinState()
		{
			return i_pinState;
		}

		public void SetPinState(int value)
		{
			i_pinState = value;
		}

		public LogicArrayList<ChatTagMeta> GetValue88()
		{
			return m_value88;
		}

		public void SetValue88(LogicArrayList<ChatTagMeta> value)
		{
			m_value88 = value;
		}

		public void SetRemoved()
		{
			b_removed = true;
		}

		public bool IsRemoved()
		{
			return b_removed;
		}

		public bool IsSpam()
		{
			return ((m_id.GetHigherInt() >> 30) & 1) != 0;
		}

		public virtual bool IsReactable()
		{
			return false;
		}

		public abstract StreamEntryType GetStreamEntryType();

		public virtual void Save(LogicJSONObject baseObject)
		{
			if (m_senderAvatarId != null)
			{
				baseObject.Put("sender_avatar_id_high", new LogicJSONNumber(m_senderAvatarId.GetHigherInt()));
				baseObject.Put("sender_avatar_id_low", new LogicJSONNumber(m_senderAvatarId.GetLowerInt()));
			}

			if (m_homeId != null)
			{
				baseObject.Put("sender_home_id_high", new LogicJSONNumber(m_homeId.GetHigherInt()));
				baseObject.Put("sender_home_id_low", new LogicJSONNumber(m_homeId.GetLowerInt()));
			}

			baseObject.Put("sender_name", new LogicJSONString(s_senderName));
			baseObject.Put("sender_level", new LogicJSONNumber(i_senderLevel));
			baseObject.Put("sender_league_type", new LogicJSONNumber(i_senderLeagueType));
			baseObject.Put("sender_role", new LogicJSONNumber((int)m_senderRole));
			baseObject.Put("removed", new LogicJSONBoolean(b_removed));
			baseObject.Put("reactions", m_reactionSet.Save());
			baseObject.Put("pin_state", new LogicJSONNumber(i_pinState));

			if (m_value88 != null)
			{
				LogicJSONArray chatTagArray = new LogicJSONArray(m_value88.Size());

				for (int i = 0; i < m_value88.Size(); i++)
				{
					chatTagArray.Add(m_value88[i].Save());
				}

				baseObject.Put("chat_tags", chatTagArray);
			}
		}

		public virtual void Load(LogicJSONObject jsonObject)
		{
			LogicJSONNumber senderAvatarIdHighObject = jsonObject.GetJSONNumber("sender_avatar_id_high");
			LogicJSONNumber senderAvatarIdLowObject = jsonObject.GetJSONNumber("sender_avatar_id_low");

			if (senderAvatarIdHighObject != null && senderAvatarIdLowObject != null)
			{
				m_senderAvatarId = new LogicLong(senderAvatarIdHighObject.GetIntValue(), senderAvatarIdLowObject.GetIntValue());
			}

			LogicJSONNumber senderHomeIdHighObject = jsonObject.GetJSONNumber("sender_home_id_high");
			LogicJSONNumber senderHomeIdLowObject = jsonObject.GetJSONNumber("sender_home_id_low");

			if (senderHomeIdHighObject != null && senderHomeIdLowObject != null)
			{
				m_homeId = new LogicLong(senderHomeIdHighObject.GetIntValue(), senderHomeIdLowObject.GetIntValue());
			}

			s_senderName = LogicJSONHelper.GetString(jsonObject, "sender_name");
			i_senderLevel = LogicJSONHelper.GetInt(jsonObject, "sender_level");
			i_senderLeagueType = LogicJSONHelper.GetInt(jsonObject, "sender_league_type");
			m_senderRole = (LogicAvatarAllianceRole)LogicJSONHelper.GetInt(jsonObject, "sender_role");
			b_removed = LogicJSONHelper.GetBool(jsonObject, "removed");
			i_pinState = LogicJSONHelper.GetInt(jsonObject, "pin_state", 0, false);

			LogicJSONArray reactionArray = jsonObject.GetJSONArray("reactions");

			if (reactionArray != null)
			{
				m_reactionSet.Load(reactionArray);
			}

			LogicJSONArray chatTagArray = jsonObject.GetJSONArray("chat_tags");

			if (chatTagArray != null)
			{
				m_value88 = new LogicArrayList<ChatTagMeta>(chatTagArray.Size());

				for (int i = 0; i < chatTagArray.Size(); i++)
				{
					ChatTagMeta chatTagMeta = new ChatTagMeta();
					chatTagMeta.Load(chatTagArray.GetJSONObject(i));
					m_value88.Add(chatTagMeta);
				}
			}
		}
	}
}