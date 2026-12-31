namespace Supercell.Magic.Logic.Message.Alliance.Stream
{
    using Supercell.Magic.Logic.Avatar;
    using Supercell.Magic.Logic.Helper;
    using Supercell.Magic.Titan.DataStream;
    using Supercell.Magic.Titan.Json;
    using Supercell.Magic.Titan.Math;
    using Supercell.Magic.Titan.Util;

    public abstract class StreamEntry
    {
        private LogicLong m_id;
        private LogicLong m_senderAvatarId;
        private LogicLong m_homeId;
        private bool m_removed;
        private bool m_lastRead;
        private string m_senderName;
        private int m_senderLevel;
        private int m_senderLeagueType;
        private int m_value56;
        private LogicAvatarAllianceRole m_senderRole;
        private int m_ageSeconds;
        private AllianceStreamEntryReactionSet m_reactionSet;
        private int m_pinState;
        private LogicArrayList<ChatTagMeta> m_chatTags;

        protected StreamEntry()
        {
            this.m_id = new LogicLong();
            this.m_senderName = string.Empty;
            this.m_reactionSet = new AllianceStreamEntryReactionSet();
        }

        public virtual void Decode(ByteStream stream)
        {
            this.m_id = stream.ReadLong();

            bool hasSenderAvatarId = stream.ReadBoolean();
            bool hasHomeId = stream.ReadBoolean();

            this.m_removed = stream.ReadBoolean();

            if (hasSenderAvatarId)
            {
                this.m_senderAvatarId = stream.ReadLong();
            }

            if (hasHomeId)
            {
                this.m_homeId = stream.ReadLong();
            }

            this.m_senderName = stream.ReadStringReference(900000);
            this.m_senderLevel = stream.ReadInt();
            this.m_senderLeagueType = stream.ReadInt();
            this.m_value56 = stream.ReadInt();
            this.m_senderRole = (LogicAvatarAllianceRole) stream.ReadInt();
            this.m_ageSeconds = stream.ReadInt();

            // An absent flag keeps the default set.
            if (stream.ReadBoolean())
            {
                this.m_reactionSet = new AllianceStreamEntryReactionSet();
                this.m_reactionSet.Decode(stream);
            }

            this.m_pinState = stream.ReadInt();

            this.m_chatTags = null;
            int count = stream.ReadVInt();

            if (count > 0)
            {
                this.m_chatTags = new LogicArrayList<ChatTagMeta>(count);

                for (int i = 0; i < count; i++)
                {
                    ChatTagMeta chatTagMeta = new ChatTagMeta();
                    chatTagMeta.Decode(stream);
                    this.m_chatTags.Add(chatTagMeta);
                }
            }
        }

        public virtual void Encode(ChecksumEncoder encoder)
        {
            encoder.WriteLong(this.m_id);

            encoder.WriteBoolean(this.m_senderAvatarId != null);
            encoder.WriteBoolean(this.m_homeId != null);
            encoder.WriteBoolean(this.m_removed);

            if (this.m_senderAvatarId != null)
            {
                encoder.WriteLong(this.m_senderAvatarId);
            }

            if (this.m_homeId != null)
            {
                encoder.WriteLong(this.m_homeId);
            }

            encoder.WriteStringReference(this.m_senderName);
            encoder.WriteInt(this.m_senderLevel);
            encoder.WriteInt(this.m_senderLeagueType);
            encoder.WriteInt(this.m_value56);
            encoder.WriteInt((int) this.m_senderRole);
            encoder.WriteInt(this.m_ageSeconds);

            if (this.m_reactionSet != null)
            {
                encoder.WriteBoolean(true);
                this.m_reactionSet.Encode(encoder);
            }
            else
            {
                encoder.WriteBoolean(false);
            }

            encoder.WriteInt(this.m_pinState);

            if (this.m_chatTags != null)
            {
                encoder.WriteVInt(this.m_chatTags.Size());

                for (int i = 0; i < this.m_chatTags.Size(); i++)
                {
                    this.m_chatTags[i].Encode(encoder);
                }
            }
            else
            {
                encoder.WriteVInt(0);
            }
        }

        public virtual void Destruct()
        {
            this.m_id = new LogicLong();
            this.m_senderAvatarId = null;
            this.m_homeId = null;
            this.m_removed = false;
            this.m_lastRead = false;
            this.m_senderName = string.Empty;
            this.m_senderLevel = 0;
            this.m_senderLeagueType = 0;
            this.m_value56 = 0;
            this.m_senderRole = 0;
            this.m_ageSeconds = 0;
            this.m_reactionSet = new AllianceStreamEntryReactionSet();
            this.m_pinState = 0;
            this.m_chatTags = null;
        }

        public LogicLong GetId()
        {
            return this.m_id;
        }

        public void SetId(LogicLong value)
        {
            this.m_id = value;
        }

        public LogicLong GetSenderAvatarId()
        {
            return this.m_senderAvatarId;
        }

        public void SetSenderAvatarId(LogicLong value)
        {
            this.m_senderAvatarId = value;
        }

        public LogicLong GetHomeId()
        {
            return this.m_homeId;
        }

        public void SetHomeId(LogicLong value)
        {
            this.m_homeId = value;
        }

        public void SetLastRead(bool value)
        {
            this.m_lastRead = value;
        }

        public string GetSenderName()
        {
            return this.m_senderName;
        }

        public void SetSenderName(string value)
        {
            this.m_senderName = value;
        }

        public int GetSenderLevel()
        {
            return this.m_senderLevel;
        }

        public void SetSenderLevel(int value)
        {
            this.m_senderLevel = value;
        }

        public int GetSenderLeagueType()
        {
            return this.m_senderLeagueType;
        }

        public void SetSenderLeagueType(int value)
        {
            this.m_senderLeagueType = value;
        }

        public LogicAvatarAllianceRole GetSenderRole()
        {
            return this.m_senderRole;
        }

        public void SetSenderRole(LogicAvatarAllianceRole value)
        {
            this.m_senderRole = value;
        }

        public int GetAgeSeconds()
        {
            return this.m_ageSeconds;
        }

        public void SetAgeSeconds(int value)
        {
            this.m_ageSeconds = value;
        }

        public AllianceStreamEntryReactionSet GetReactionSet()
        {
            return this.m_reactionSet;
        }

        public int GetPinState()
        {
            return this.m_pinState;
        }

        public void SetPinState(int value)
        {
            this.m_pinState = value;
        }

        public LogicArrayList<ChatTagMeta> GetChatTags()
        {
            return this.m_chatTags;
        }

        public void SetChatTags(LogicArrayList<ChatTagMeta> value)
        {
            this.m_chatTags = value;
        }

        public void SetRemoved()
        {
            this.m_removed = true;
        }

        public bool IsRemoved()
        {
            return this.m_removed;
        }

        public bool IsSpam()
        {
            return ((this.m_id.GetHigherInt() >> 30) & 1) != 0;
        }

        public virtual bool IsReactable()
        {
            return false;
        }

        public abstract StreamEntryType GetStreamEntryType();

        public virtual void Save(LogicJSONObject baseObject)
        {
            if (this.m_senderAvatarId != null)
            {
                baseObject.Put("sender_avatar_id_high", new LogicJSONNumber(this.m_senderAvatarId.GetHigherInt()));
                baseObject.Put("sender_avatar_id_low", new LogicJSONNumber(this.m_senderAvatarId.GetLowerInt()));
            }

            if (this.m_homeId != null)
            {
                baseObject.Put("sender_home_id_high", new LogicJSONNumber(this.m_homeId.GetHigherInt()));
                baseObject.Put("sender_home_id_low", new LogicJSONNumber(this.m_homeId.GetLowerInt()));
            }

            baseObject.Put("sender_name", new LogicJSONString(this.m_senderName));
            baseObject.Put("sender_level", new LogicJSONNumber(this.m_senderLevel));
            baseObject.Put("sender_league_type", new LogicJSONNumber(this.m_senderLeagueType));
            baseObject.Put("sender_role", new LogicJSONNumber((int) this.m_senderRole));
            baseObject.Put("removed", new LogicJSONBoolean(this.m_removed));
            baseObject.Put("reactions", this.m_reactionSet.Save());
            baseObject.Put("pin_state", new LogicJSONNumber(this.m_pinState));

            if (this.m_chatTags != null)
            {
                LogicJSONArray chatTagArray = new LogicJSONArray(this.m_chatTags.Size());

                for (int i = 0; i < this.m_chatTags.Size(); i++)
                {
                    chatTagArray.Add(this.m_chatTags[i].Save());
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
                this.m_senderAvatarId = new LogicLong(senderAvatarIdHighObject.GetIntValue(), senderAvatarIdLowObject.GetIntValue());
            }

            LogicJSONNumber senderHomeIdHighObject = jsonObject.GetJSONNumber("sender_home_id_high");
            LogicJSONNumber senderHomeIdLowObject = jsonObject.GetJSONNumber("sender_home_id_low");

            if (senderHomeIdHighObject != null && senderHomeIdLowObject != null)
            {
                this.m_homeId = new LogicLong(senderHomeIdHighObject.GetIntValue(), senderHomeIdLowObject.GetIntValue());
            }

            this.m_senderName = LogicJSONHelper.GetString(jsonObject, "sender_name");
            this.m_senderLevel = LogicJSONHelper.GetInt(jsonObject, "sender_level");
            this.m_senderLeagueType = LogicJSONHelper.GetInt(jsonObject, "sender_league_type");
            this.m_senderRole = (LogicAvatarAllianceRole) LogicJSONHelper.GetInt(jsonObject, "sender_role");
            this.m_removed = LogicJSONHelper.GetBool(jsonObject, "removed");
            this.m_pinState = LogicJSONHelper.GetInt(jsonObject, "pin_state", 0, false);

            LogicJSONArray reactionArray = jsonObject.GetJSONArray("reactions");

            if (reactionArray != null)
            {
                this.m_reactionSet.Load(reactionArray);
            }

            LogicJSONArray chatTagArray = jsonObject.GetJSONArray("chat_tags");

            if (chatTagArray != null)
            {
                this.m_chatTags = new LogicArrayList<ChatTagMeta>(chatTagArray.Size());

                for (int i = 0; i < chatTagArray.Size(); i++)
                {
                    ChatTagMeta chatTagMeta = new ChatTagMeta();
                    chatTagMeta.Load(chatTagArray.GetJSONObject(i));
                    this.m_chatTags.Add(chatTagMeta);
                }
            }
        }

        public int GetValue56() => this.m_value56;
        public void SetValue56(int value) => this.m_value56 = value;
    }
}
