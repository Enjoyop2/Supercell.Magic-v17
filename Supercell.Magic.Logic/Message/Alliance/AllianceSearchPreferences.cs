namespace Supercell.Magic.Logic.Message.Alliance
{
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.Helper;
    using Supercell.Magic.Titan.DataStream;
    using Supercell.Magic.Titan.Util;

    // AllianceSearchOptions getters 0x10014143C..0x100141558, default preferences 0x100C381CC.
    public sealed class AllianceSearchPreferences
    {
        private int m_allianceWarFreq;
        private LogicData m_allianceChatLocale;
        private LogicData m_allianceRegion;
        private int m_minMembers;
        private int m_maxMembers;
        private int m_minTrophies;
        private int m_minTrophiesBuilderBase;
        private int m_minLevel;
        private int m_minTownHallLevel;
        private bool m_onlyJoinable;
        private bool m_familyFriendly;
        private LogicArrayList<LogicData> m_tags;

        public AllianceSearchPreferences()
        {
            this.m_minMembers = 1;
            this.m_maxMembers = 50;
            this.m_minLevel = 1;
            this.m_tags = new LogicArrayList<LogicData>();
        }

        // 0x100C388AC and decodeCustom at 0x100C38440
        public void Decode(ByteStream stream)
        {
            this.m_allianceChatLocale = ByteStreamHelper.ReadDataReference(stream, LogicDataType.CHAT_LOCALE);
            this.m_familyFriendly = stream.ReadBoolean();
            this.m_onlyJoinable = stream.ReadBoolean();
            this.m_allianceWarFreq = stream.ReadVInt();
            this.m_minTrophies = stream.ReadVInt();
            this.m_minTownHallLevel = stream.ReadVInt();
            this.m_allianceRegion = ByteStreamHelper.ReadDataReference(stream);
            this.m_minMembers = stream.ReadVInt();
            this.m_minLevel = stream.ReadVInt();
            this.m_maxMembers = stream.ReadVInt();
            this.m_minTrophiesBuilderBase = stream.ReadVInt();

            this.m_tags.Clear();
            for (int i = 0, count = (sbyte)stream.ReadByte(); i < count; i++)
            {
                LogicData tag = ByteStreamHelper.ReadDataReference(stream, LogicDataType.CLAN_TAG);
                if (tag != null)
                    this.m_tags.Add(tag);
            }
        }

        // 0x100C38738
        public void Encode(ChecksumEncoder encoder)
        {
            ByteStreamHelper.WriteDataReference(encoder, this.m_allianceChatLocale);
            encoder.WriteBoolean(this.m_familyFriendly);
            encoder.WriteBoolean(this.m_onlyJoinable);
            encoder.WriteVInt(this.m_allianceWarFreq);
            encoder.WriteVInt(this.m_minTrophies);
            encoder.WriteVInt(this.m_minTownHallLevel);
            ByteStreamHelper.WriteDataReference(encoder, this.m_allianceRegion);
            encoder.WriteVInt(this.m_minMembers);
            encoder.WriteVInt(this.m_minLevel);
            encoder.WriteVInt(this.m_maxMembers);
            encoder.WriteVInt(this.m_minTrophiesBuilderBase);

            int count = System.Math.Min(this.m_tags.Size(), 127);
            encoder.WriteByte((byte)count);
            for (int i = 0; i < count; i++)
                ByteStreamHelper.WriteDataReference(encoder, this.m_tags[i]);
        }

        public int GetAllianceWarFreq() => this.m_allianceWarFreq;
        public void SetAllianceWarFreq(int value) => this.m_allianceWarFreq = value;

        public LogicData GetAllianceChatLocale() => this.m_allianceChatLocale;
        public void SetAllianceChatLocale(LogicData value) => this.m_allianceChatLocale = value;

        public LogicData GetAllianceRegion() => this.m_allianceRegion;
        public void SetAllianceRegion(LogicData value) => this.m_allianceRegion = value;

        public int GetMinMembers() => this.m_minMembers;
        public void SetMinMembers(int value) => this.m_minMembers = value;

        public int GetMaxMembers() => this.m_maxMembers;
        public void SetMaxMembers(int value) => this.m_maxMembers = value;

        public int GetMinTrophies() => this.m_minTrophies;
        public void SetMinTrophies(int value) => this.m_minTrophies = value;

        public int GetMinTrophiesBuilderBase() => this.m_minTrophiesBuilderBase;
        public void SetMinTrophiesBuilderBase(int value) => this.m_minTrophiesBuilderBase = value;

        public int GetMinLevel() => this.m_minLevel;
        public void SetMinLevel(int value) => this.m_minLevel = value;

        public int GetMinTownHallLevel() => this.m_minTownHallLevel;
        public void SetMinTownHallLevel(int value) => this.m_minTownHallLevel = value;

        public bool GetOnlyJoinable() => this.m_onlyJoinable;
        public void SetOnlyJoinable(bool value) => this.m_onlyJoinable = value;

        public bool GetFamilyFriendly() => this.m_familyFriendly;
        public void SetFamilyFriendly(bool value) => this.m_familyFriendly = value;

        public LogicArrayList<LogicData> GetTags() => this.m_tags;
        public void SetTags(LogicArrayList<LogicData> value) => this.m_tags = value;
    }
}
