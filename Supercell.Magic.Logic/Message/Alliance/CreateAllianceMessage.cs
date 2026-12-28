namespace Supercell.Magic.Logic.Message.Alliance
{
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.Helper;
    using Supercell.Magic.Titan.Message;
    using Supercell.Magic.Titan.Util;

    public class CreateAllianceMessage : PiranhaMessage
    {
        public const int MESSAGE_TYPE = 19044;

        private string m_allianceName;
        private string m_allianceDescription;
        private int m_allianceBadgeInfo;
        private int m_allianceType;
        private int m_requiredScore;
        private int m_requiredDuelScore;
        private int m_requiredTownHallLevel;
        private int m_warFrequency;
        private LogicData m_region;
        private LogicData m_chatLocale;
        private bool m_publishWarLog;
        private bool m_allowArrangedWarRequests;
        private bool m_familyFriendly;
        private LogicArrayList<LogicData> m_tagList;

        public CreateAllianceMessage() : this(0)
        {
            // CreateAllianceMessage.
        }

        public CreateAllianceMessage(short messageVersion) : base(messageVersion)
        {
            this.m_tagList = new LogicArrayList<LogicData>();
        }

        public override void Decode()
        {
            base.Decode();

            this.m_allianceName = this.m_stream.ReadString(900000);
            this.m_allianceDescription = this.m_stream.ReadString(900000);
            this.m_allianceBadgeInfo = this.m_stream.ReadInt();
            this.m_allianceType = this.m_stream.ReadInt();
            this.m_requiredScore = this.m_stream.ReadInt();
            this.m_requiredDuelScore = this.m_stream.ReadInt();
            this.m_requiredTownHallLevel = this.m_stream.ReadInt();
            this.m_warFrequency = this.m_stream.ReadInt();
            this.m_region = ByteStreamHelper.ReadDataReference(this.m_stream);
            this.m_chatLocale = ByteStreamHelper.ReadDataReference(this.m_stream);
            this.m_publishWarLog = this.m_stream.ReadBoolean();
            this.m_allowArrangedWarRequests = this.m_stream.ReadBoolean();
            this.m_familyFriendly = this.m_stream.ReadBoolean();

            this.m_tagList.Clear();

            for (int i = 0, tagCount = (sbyte) this.m_stream.ReadByte(); i < tagCount; i++)
            {
                LogicData tagData = ByteStreamHelper.ReadDataReference(this.m_stream, LogicDataType.CLAN_TAG);

                if (tagData != null)
                {
                    this.m_tagList.Add(tagData);
                }
            }
        }

        public override void Encode()
        {
            base.Encode();

            this.m_stream.WriteString(this.m_allianceName);
            this.m_stream.WriteString(this.m_allianceDescription);
            this.m_stream.WriteInt(this.m_allianceBadgeInfo);
            this.m_stream.WriteInt(this.m_allianceType);
            this.m_stream.WriteInt(this.m_requiredScore);
            this.m_stream.WriteInt(this.m_requiredDuelScore);
            this.m_stream.WriteInt(this.m_requiredTownHallLevel);
            this.m_stream.WriteInt(this.m_warFrequency);
            ByteStreamHelper.WriteDataReference(this.m_stream, this.m_region);
            ByteStreamHelper.WriteDataReference(this.m_stream, this.m_chatLocale);
            this.m_stream.WriteBoolean(this.m_publishWarLog);
            this.m_stream.WriteBoolean(this.m_allowArrangedWarRequests);
            this.m_stream.WriteBoolean(this.m_familyFriendly);

            this.m_stream.WriteByte((byte) this.m_tagList.Size());

            for (int i = 0; i < this.m_tagList.Size(); i++)
            {
                ByteStreamHelper.WriteDataReference(this.m_stream, this.m_tagList[i]);
            }
        }

        public override short GetMessageType()
        {
            return CreateAllianceMessage.MESSAGE_TYPE;
        }

        public override int GetServiceNodeType()
        {
            return 10;
        }

        public override void Destruct()
        {
            base.Destruct();

            this.m_allianceName = null;
            this.m_allianceDescription = null;
            this.m_allianceBadgeInfo = 0;
            this.m_allianceType = 0;
            this.m_requiredScore = 0;
            this.m_requiredDuelScore = 0;
            this.m_requiredTownHallLevel = 0;
            this.m_warFrequency = 0;
            this.m_region = null;
            this.m_chatLocale = null;
            this.m_publishWarLog = false;
            this.m_allowArrangedWarRequests = false;
            this.m_familyFriendly = false;
            this.m_tagList = new LogicArrayList<LogicData>();
        }

        public string GetAllianceName()
        {
            return this.m_allianceName;
        }

        public void SetAllianceName(string value)
        {
            this.m_allianceName = value;
        }

        public string GetAllianceDescription()
        {
            return this.m_allianceDescription;
        }

        public void SetAllianceDescription(string value)
        {
            this.m_allianceDescription = value;
        }

        public int GetAllianceBadgeInfo()
        {
            return this.m_allianceBadgeInfo;
        }

        public void SetAllianceBadgeInfo(int value)
        {
            this.m_allianceBadgeInfo = value;
        }

        public int GetAllianceType()
        {
            return this.m_allianceType;
        }

        public void SetAllianceType(int value)
        {
            this.m_allianceType = value;
        }

        public int GetRequiredScore()
        {
            return this.m_requiredScore;
        }

        public void SetRequiredScore(int value)
        {
            this.m_requiredScore = value;
        }

        public int GetRequiredDuelScore()
        {
            return this.m_requiredDuelScore;
        }

        public void SetRequiredDuelScore(int value)
        {
            this.m_requiredDuelScore = value;
        }

        public int GetRequiredTownHallLevel()
        {
            return this.m_requiredTownHallLevel;
        }

        public void SetRequiredTownHallLevel(int value)
        {
            this.m_requiredTownHallLevel = value;
        }

        public int GetWarFrequency()
        {
            return this.m_warFrequency;
        }

        public void SetWarFrequency(int value)
        {
            this.m_warFrequency = value;
        }

        // LocalAllianceSettings +48 feeds both create (+176) and change (0x1000E78D8 / 0x1000E77F4).
        public LogicData GetChatLocale() => this.m_chatLocale;
        public void SetChatLocale(LogicData value) => this.m_chatLocale = value;

        public LogicData GetRegion()
        {
            return this.m_region;
        }

        public void SetRegion(LogicData value)
        {
            this.m_region = value;
        }

        public bool GetPublishWarLog()
        {
            return this.m_publishWarLog;
        }

        public void SetPublishWarLog(bool value)
        {
            this.m_publishWarLog = value;
        }

        public bool GetAllowArrangedWarRequests()
        {
            return this.m_allowArrangedWarRequests;
        }

        public void SetAllowArrangedWarRequests(bool value)
        {
            this.m_allowArrangedWarRequests = value;
        }

        public bool GetFamilyFriendly()
        {
            return this.m_familyFriendly;
        }

        public void SetFamilyFriendly(bool value)
        {
            this.m_familyFriendly = value;
        }

        public LogicArrayList<LogicData> GetTagList()
        {
            return this.m_tagList;
        }

        public void SetTagList(LogicArrayList<LogicData> value)
        {
            this.m_tagList = value;
        }
    }
}