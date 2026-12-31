namespace Supercell.Magic.Logic.Message.Alliance
{
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.Helper;
    using Supercell.Magic.Titan.Debug;
    using Supercell.Magic.Titan.Math;
    using Supercell.Magic.Titan.Message;
    using Supercell.Magic.Titan.Util;

    public class SearchAlliancesMessage : PiranhaMessage
    {
        public const int MESSAGE_TYPE = 13316;

        private string m_searchString;
        private int m_desiredWarFrequencyType;
        private LogicData m_desiredRegion;
        private int m_minMembers;
        private int m_maxMembers;
        private int m_minTrophies;
        private int m_minTrophiesV2;
        private bool m_findOnlyJoinableClans;
        private int m_value192;
        private int m_value196;
        private int m_value200;
        private int m_minTownHallLevel;
        private int m_minLevel;
        private int m_value208;
        private string m_value216;
        private LogicArrayList<LogicLong> m_value232;
        private LogicArrayList<LogicData> m_tagList;
        private bool m_findOnlyFamilyFriendlyClans;

        public SearchAlliancesMessage() : this(0)
        {
            // SearchAlliancesMessage.
        }

        public SearchAlliancesMessage(short messageVersion) : base(messageVersion)
        {
            this.m_maxMembers = 50;
            this.m_value208 = 0;
            this.m_value216 = string.Empty;
            this.m_tagList = new LogicArrayList<LogicData>();
        }

        public override void Decode()
        {
            base.Decode();

            this.m_searchString = this.m_stream.ReadString(900000);
            this.m_desiredWarFrequencyType = this.m_stream.ReadInt();
            this.m_desiredRegion = ByteStreamHelper.ReadDataReference(this.m_stream, LogicDataType.REGION);
            this.m_minMembers = this.m_stream.ReadInt();
            this.m_maxMembers = this.m_stream.ReadInt();
            this.m_minTrophies = this.m_stream.ReadInt();
            this.m_minTrophiesV2 = this.m_stream.ReadInt();
            this.m_findOnlyJoinableClans = this.m_stream.ReadBoolean();
            this.m_value192 = this.m_stream.ReadInt();
            this.m_value196 = this.m_stream.ReadInt();
            this.m_value200 = this.m_stream.ReadInt();
            this.m_minTownHallLevel = this.m_stream.ReadInt();
            this.m_minLevel = this.m_stream.ReadInt();
            this.m_value216 = this.m_stream.ReadStringReference(900000);

            this.m_value232 = null;
            int count = this.m_stream.ReadInt();

            if (count > -1)
            {
                if (count > 500)
                {
                    Debugger.Error("Too many alliances in subset");
                }

                this.m_value232 = new LogicArrayList<LogicLong>(count);

                for (int i = 0; i < count; i++)
                {
                    this.m_value232.Add(this.m_stream.ReadLong());
                }
            }

            this.m_tagList.Clear();

            for (int i = 0, tagCount = (sbyte) this.m_stream.ReadByte(); i < tagCount; i++)
            {
                LogicData tagData = ByteStreamHelper.ReadDataReference(this.m_stream, LogicDataType.CLAN_TAG);

                if (tagData != null)
                {
                    this.m_tagList.Add(tagData);
                }
            }

            this.m_findOnlyFamilyFriendlyClans = this.m_stream.ReadBoolean();
            this.m_value208 = this.m_stream.ReadInt();
        }

        public override void Encode()
        {
            base.Encode();

            this.m_stream.WriteString(this.m_searchString);
            this.m_stream.WriteInt(this.m_desiredWarFrequencyType);
            ByteStreamHelper.WriteDataReference(this.m_stream, this.m_desiredRegion);
            this.m_stream.WriteInt(this.m_minMembers);
            this.m_stream.WriteInt(this.m_maxMembers);
            this.m_stream.WriteInt(this.m_minTrophies);
            this.m_stream.WriteInt(this.m_minTrophiesV2);
            this.m_stream.WriteBoolean(this.m_findOnlyJoinableClans);
            this.m_stream.WriteInt(this.m_value192);
            this.m_stream.WriteInt(this.m_value196);
            this.m_stream.WriteInt(this.m_value200);
            this.m_stream.WriteInt(this.m_minTownHallLevel);
            this.m_stream.WriteInt(this.m_minLevel);
            this.m_stream.WriteStringReference(this.m_value216);

            if (this.m_value232 != null)
            {
                this.m_stream.WriteInt(this.m_value232.Size());

                for (int i = 0; i < this.m_value232.Size(); i++)
                {
                    this.m_stream.WriteLong(this.m_value232[i]);
                }
            }
            else
            {
                this.m_stream.WriteInt(-1);
            }

            this.m_stream.WriteByte((byte) this.m_tagList.Size());

            for (int i = 0; i < this.m_tagList.Size(); i++)
            {
                ByteStreamHelper.WriteDataReference(this.m_stream, this.m_tagList[i]);
            }

            this.m_stream.WriteBoolean(this.m_findOnlyFamilyFriendlyClans);
            this.m_stream.WriteInt(this.m_value208);
        }

        public int GetValue208() => this.m_value208;
        public void SetValue208(int value) => this.m_value208 = value;

        public override int GetMessageType()
        {
            return SearchAlliancesMessage.MESSAGE_TYPE;
        }

        public override int GetServiceNodeType()
        {
            return 11;
        }

        public override void Destruct()
        {
            base.Destruct();

            this.m_searchString = null;
            this.m_desiredWarFrequencyType = 0;
            this.m_desiredRegion = null;
            this.m_minMembers = 0;
            this.m_maxMembers = 50;
            this.m_minTrophies = 0;
            this.m_minTrophiesV2 = 0;
            this.m_findOnlyJoinableClans = false;
            this.m_value192 = 0;
            this.m_value196 = 0;
            this.m_value200 = 0;
            this.m_minTownHallLevel = 0;
            this.m_minLevel = 0;
            this.m_value208 = 0;
            this.m_value216 = string.Empty;
            this.m_value232 = null;
            this.m_tagList = new LogicArrayList<LogicData>();
            this.m_findOnlyFamilyFriendlyClans = false;
        }

        public string GetSearchString()
        {
            return this.m_searchString;
        }

        public void SetSearchString(string value)
        {
            this.m_searchString = value;
        }

        public int GetDesiredWarFrequencyType()
        {
            return this.m_desiredWarFrequencyType;
        }

        public void SetDesiredWarFrequencyType(int value)
        {
            this.m_desiredWarFrequencyType = value;
        }

        public LogicData GetDesiredRegion()
        {
            return this.m_desiredRegion;
        }

        public void SetDesiredRegion(LogicData value)
        {
            this.m_desiredRegion = value;
        }

        public int GetMinMembers()
        {
            return this.m_minMembers;
        }

        public void SetMinMembers(int value)
        {
            this.m_minMembers = value;
        }

        public int GetMaxMembers()
        {
            return this.m_maxMembers;
        }

        public void SetMaxMembers(int value)
        {
            this.m_maxMembers = value;
        }

        public int GetMinTrophies()
        {
            return this.m_minTrophies;
        }

        public void SetMinTrophies(int value)
        {
            this.m_minTrophies = value;
        }

        public int GetMinTrophiesV2()
        {
            return this.m_minTrophiesV2;
        }

        public void SetMinTrophiesV2(int value)
        {
            this.m_minTrophiesV2 = value;
        }

        public bool GetFindOnlyJoinableClans()
        {
            return this.m_findOnlyJoinableClans;
        }

        public void SetFindOnlyJoinableClans(bool value)
        {
            this.m_findOnlyJoinableClans = value;
        }

        public int GetMinTownHallLevel()
        {
            return this.m_minTownHallLevel;
        }

        public void SetMinTownHallLevel(int value)
        {
            this.m_minTownHallLevel = value;
        }

        public int GetMinLevel()
        {
            return this.m_minLevel;
        }

        public void SetMinLevel(int value)
        {
            this.m_minLevel = value;
        }

        public LogicArrayList<LogicData> GetTagList()
        {
            return this.m_tagList;
        }

        public void SetTagList(LogicArrayList<LogicData> value)
        {
            this.m_tagList = value;
        }

        public bool GetFindOnlyFamilyFriendlyClans()
        {
            return this.m_findOnlyFamilyFriendlyClans;
        }

        public void SetFindOnlyFamilyFriendlyClans(bool value)
        {
            this.m_findOnlyFamilyFriendlyClans = value;
        }
    }
}
