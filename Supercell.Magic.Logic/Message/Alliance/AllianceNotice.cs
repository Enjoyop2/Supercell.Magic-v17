namespace Supercell.Magic.Logic.Message.Alliance
{
    using Supercell.Magic.Titan.DataStream;

    // 0x100CB62AC / 0x100CB63BC. The editor selects +16 or +24 using +32.
    // The unpublish button (0x1000A2C48) compares now - publishTime (+44) to the cooldown.
    // updatePublishTimer reads +48 as absolute expiry. +40/+64/+72 have no proven names.
    public class AllianceNotice
    {
        private int m_expireTime;
        private string m_allianceDescription;
        private int m_value64;
        private int m_background;
        private AllianceHeaderEntry m_allianceHeaderEntry;
        private int m_publishTime;
        private bool m_useCustomDescription;
        private string m_noticeId;
        private string m_customDescription;
        private long m_value72;
        private int m_value40;

        public void Decode(ByteStream stream)
        {
            this.m_expireTime = stream.ReadVInt();
            this.m_allianceDescription = stream.ReadString(900000);
            this.m_value64 = stream.ReadVInt();
            this.m_background = stream.ReadVInt();

            this.m_allianceHeaderEntry = null;
            if (stream.ReadBoolean())
            {
                this.m_allianceHeaderEntry = new AllianceHeaderEntry();
                this.m_allianceHeaderEntry.Decode(stream);
            }

            this.m_publishTime = stream.ReadVInt();
            this.m_useCustomDescription = stream.ReadBoolean();
            this.m_noticeId = stream.ReadString(36);
            this.m_customDescription = stream.ReadString(16000);
            this.m_value72 = stream.ReadVLong();
            this.m_value40 = stream.ReadVInt();
        }

        public void Encode(ChecksumEncoder encoder)
        {
            encoder.WriteVInt(this.m_expireTime);
            encoder.WriteString(this.m_allianceDescription);
            encoder.WriteVInt(this.m_value64);
            encoder.WriteVInt(this.m_background);

            if (this.m_allianceHeaderEntry != null)
            {
                encoder.WriteBoolean(true);
                this.m_allianceHeaderEntry.Encode(encoder);
            }
            else
            {
                encoder.WriteBoolean(false);
            }

            encoder.WriteVInt(this.m_publishTime);
            encoder.WriteBoolean(this.m_useCustomDescription);
            encoder.WriteString(this.m_noticeId);
            encoder.WriteString(this.m_customDescription);
            encoder.WriteVLong(this.m_value72);
            encoder.WriteVInt(this.m_value40);
        }

        public void Destruct()
        {
            this.m_expireTime = 0;
            this.m_allianceDescription = null;
            this.m_value64 = 0;
            this.m_background = 0;
            this.m_allianceHeaderEntry = null;
            this.m_publishTime = 0;
            this.m_useCustomDescription = false;
            this.m_noticeId = null;
            this.m_customDescription = null;
            this.m_value72 = 0;
            this.m_value40 = 0;
        }

        public string GetDescription()
        {
            return this.m_useCustomDescription ? this.m_customDescription : this.m_allianceDescription;
        }

        public int GetExpireTime() => this.m_expireTime;
        public void SetExpireTime(int value) => this.m_expireTime = value;

        public string GetAllianceDescription() => this.m_allianceDescription;
        public void SetAllianceDescription(string value) => this.m_allianceDescription = value;

        public int GetValue64() => this.m_value64;
        public void SetValue64(int value) => this.m_value64 = value;

        public int GetBackground() => this.m_background;
        public void SetBackground(int value) => this.m_background = value;

        public AllianceHeaderEntry GetAllianceHeaderEntry() => this.m_allianceHeaderEntry;
        public void SetAllianceHeaderEntry(AllianceHeaderEntry value) => this.m_allianceHeaderEntry = value;

        public int GetPublishTime() => this.m_publishTime;
        public void SetPublishTime(int value) => this.m_publishTime = value;

        public bool GetUseCustomDescription() => this.m_useCustomDescription;
        public void SetUseCustomDescription(bool value) => this.m_useCustomDescription = value;

        public string GetNoticeId() => this.m_noticeId;
        public void SetNoticeId(string value) => this.m_noticeId = value;

        public string GetCustomDescription() => this.m_customDescription;
        public void SetCustomDescription(string value) => this.m_customDescription = value;

        public long GetValue72() => this.m_value72;
        public void SetValue72(long value) => this.m_value72 = value;

        public int GetValue40() => this.m_value40;
        public void SetValue40(int value) => this.m_value40 = value;

        public AllianceNotice Clone()
        {
            AllianceNotice clone = (AllianceNotice)this.MemberwiseClone();
            AllianceHeaderEntry source = this.m_allianceHeaderEntry;
            if (source != null)
            {
                AllianceHeaderEntry header = new AllianceHeaderEntry();
                header.SetAllianceId(source.GetAllianceId()?.Clone());
                header.SetAllianceName(source.GetAllianceName());
                header.SetAllianceBadgeInfo(source.GetAllianceBadgeInfo());
                header.SetAllianceType(source.GetAllianceType());
                header.SetNumberOfMembers(source.GetNumberOfMembers());
                header.SetScore(source.GetScore());
                header.SetDuelScore(source.GetDuelScore());
                header.SetRequiredScore(source.GetRequiredScore());
                header.SetRequiredDuelScore(source.GetRequiredDuelScore());
                header.SetRequiredTownHallLevel(source.GetRequiredTownHallLevel());
                header.SetWarWinCount(source.GetWarWinCount());
                header.SetWarLostCount(source.GetWarLostCount());
                header.SetWarTieCount(source.GetWarTieCount());
                header.SetLocaleData(source.GetLocaleData());
                header.SetChatLanguage(source.GetChatLanguage());
                header.SetAllianceWarFrequency(source.GetAllianceWarFrequency());
                header.SetRegion(source.GetRegion());
                header.SetExpPoints(source.GetExpPoints());
                header.SetExpLevel(source.GetExpLevel());
                header.SetWarWinStreak(source.GetWarWinStreak());
                header.SetPublishWarLog(source.GetPublishWarLog());
                header.SetWarNotAllowedTimer(source.GetWarNotAllowedTimer());
                header.SetAllowWarChallenges(source.GetAllowWarChallenges());
                header.SetDistrictsEnabled(source.GetDistrictsEnabled());
                header.SetCapitalScore(source.GetCapitalScore());
                header.SetFamilyFriendly(source.GetFamilyFriendly());
                header.SetWarLeague(source.GetWarLeague());
                header.GetTagList().AddAll(source.GetTagList());
                clone.SetAllianceHeaderEntry(header);
            }
            return clone;
        }
    }
}
