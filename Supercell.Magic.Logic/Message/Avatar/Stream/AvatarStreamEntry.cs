namespace Supercell.Magic.Logic.Message.Avatar.Stream
{
    using Supercell.Magic.Titan.DataStream;
    using Supercell.Magic.Titan.Json;
    using Supercell.Magic.Titan.Math;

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
            this.m_isNew = true;
        }

        public virtual void Decode(ByteStream stream)
        {
            this.m_id = stream.ReadLong();

            if (stream.ReadBoolean())
            {
                this.m_senderAvatarId = stream.ReadLong();
            }

            this.m_senderName = stream.ReadString(900000);
            this.m_senderLevel = stream.ReadInt();
            this.m_senderLeagueType = stream.ReadInt();
            this.m_ageSeconds = stream.ReadInt();
            this.m_removed = stream.ReadBoolean();
            this.m_isNew = stream.ReadBoolean();
        }

        public virtual void Encode(ChecksumEncoder encoder)
        {
            encoder.WriteLong(this.m_id ?? new LogicLong());

            if (this.m_senderAvatarId != null)
            {
                encoder.WriteBoolean(true);
                encoder.WriteLong(this.m_senderAvatarId);
            }
            else
            {
                encoder.WriteBoolean(false);
            }

            encoder.WriteString(this.m_senderName);
            encoder.WriteInt(this.m_senderLevel);
            encoder.WriteInt(this.m_senderLeagueType);
            encoder.WriteInt(this.m_ageSeconds);
            encoder.WriteBoolean(this.m_removed);
            encoder.WriteBoolean(this.m_isNew);
        }

        public virtual void Destruct()
        {
            this.m_id = null;
            this.m_senderAvatarId = null;
            this.m_senderName = null;
            this.m_senderLevel = 0;
            this.m_senderLeagueType = 0;
            this.m_ageSeconds = 0;
            this.m_removed = false;
            this.m_isNew = true;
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

        public int GetAgeSeconds()
        {
            return this.m_ageSeconds;
        }

        public void SetAgeSeconds(int value)
        {
            this.m_ageSeconds = value;
        }

        public void SetRemoved()
        {
            this.m_removed = true;
        }

        public bool IsRemoved()
        {
            return this.m_removed;
        }

        public virtual void SetIsNew(bool value)
        {
            this.m_isNew = value;
        }

        public bool IsNew()
        {
            return this.m_isNew;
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
                    this.m_senderAvatarId = new LogicLong(avatarIdHighNumber.GetIntValue(), senderObject.GetJSONNumber("avatar_id_lo").GetIntValue());
                }

                this.m_senderName = senderObject.GetJSONString("name").GetStringValue();
                this.m_senderLevel = senderObject.GetJSONNumber("exp_lvl").GetIntValue();
                this.m_senderLeagueType = senderObject.GetJSONNumber("league_type").GetIntValue();

                LogicJSONBoolean isDismissedObject = senderObject.GetJSONBoolean("is_dismissed");

                if (isDismissedObject != null)
                {
                    this.m_removed = isDismissedObject.IsTrue();
                }

                LogicJSONBoolean isNewObject = senderObject.GetJSONBoolean("is_new");

                if (isNewObject != null)
                {
                    this.m_isNew = isNewObject.IsTrue();
                }
            }
        }

        public virtual void Save(LogicJSONObject jsonObject)
        {
            LogicJSONObject senderObject = new LogicJSONObject();

            if (this.m_senderAvatarId != null)
            {
                senderObject.Put("avatar_id_hi", new LogicJSONNumber(this.m_senderAvatarId.GetHigherInt()));
                senderObject.Put("avatar_id_lo", new LogicJSONNumber(this.m_senderAvatarId.GetLowerInt()));
            }

            senderObject.Put("name", new LogicJSONString(this.m_senderName));
            senderObject.Put("exp_lvl", new LogicJSONNumber(this.m_senderLevel));
            senderObject.Put("league_type", new LogicJSONNumber(this.m_senderLeagueType));
            senderObject.Put("is_dismissed", new LogicJSONBoolean(this.m_removed));
            senderObject.Put("is_new", new LogicJSONBoolean(this.m_isNew));

            jsonObject.Put("sender", senderObject);
        }
    }
}