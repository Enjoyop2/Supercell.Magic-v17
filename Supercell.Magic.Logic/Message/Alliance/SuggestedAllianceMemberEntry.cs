namespace Supercell.Magic.Logic.Message.Alliance
{
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.Helper;
    using Supercell.Magic.Titan.DataStream;
    using Supercell.Magic.Titan.Util;
    using Supercell.Magic.Titan.Math;

    public sealed class SuggestedAllianceMemberEntry
    {
        private LogicLong m_avatarId;
        private LogicLong m_homeId;
        private int m_expLevel;
        private int m_score;
        private int m_leagueTier;
        private int m_townHallLevel;
        private LogicLong m_value16;
        private string m_name;
        private LogicArrayList<LogicData> m_tags;
        private int m_value64 = -1;
        private string m_value72;

        public void Decode(ByteStream stream)
        {
            this.m_avatarId = stream.ReadLong();
            this.m_homeId = stream.ReadLong();
            this.m_expLevel = stream.ReadInt();
            this.m_score = stream.ReadInt();
            this.m_leagueTier = stream.ReadInt();
            this.m_townHallLevel = stream.ReadInt();
            if (stream.ReadBoolean())
                this.m_value16 = stream.ReadLong();
            this.m_name = stream.ReadString(900000);
            this.m_tags = new LogicArrayList<LogicData>();
            for (int count = stream.ReadInt(); count > 0; count--)
            {
                LogicData tag = ByteStreamHelper.ReadDataReference(stream, LogicDataType.PLAYER_TAG);
                if (tag != null)
                    this.m_tags.Add(tag);
            }
            this.m_value64 = stream.ReadInt();
            this.m_value72 = stream.ReadString(900000);
        }

        public void Encode(ChecksumEncoder encoder)
        {
            encoder.WriteLong(this.m_avatarId);
            encoder.WriteLong(this.m_homeId);
            encoder.WriteInt(this.m_expLevel);
            encoder.WriteInt(this.m_score);
            encoder.WriteInt(this.m_leagueTier);
            encoder.WriteInt(this.m_townHallLevel);
            encoder.WriteBoolean(this.m_value16 != null);
            if (this.m_value16 != null)
                encoder.WriteLong(this.m_value16);
            encoder.WriteString(this.m_name);
            encoder.WriteInt(this.m_tags?.Size() ?? 0);
            for (int i = 0; i < (this.m_tags?.Size() ?? 0); i++)
                ByteStreamHelper.WriteDataReference(encoder, this.m_tags[i]);
            encoder.WriteInt(this.m_value64);
            encoder.WriteString(this.m_value72);
        }

        public LogicLong GetAvatarId() => this.m_avatarId;
        public void SetAvatarId(LogicLong value) => this.m_avatarId = value;
        public LogicLong GetHomeId() => this.m_homeId;
        public void SetHomeId(LogicLong value) => this.m_homeId = value;
        public int GetExpLevel() => this.m_expLevel;
        public void SetExpLevel(int value) => this.m_expLevel = value;
        public int GetScore() => this.m_score;
        public void SetScore(int value) => this.m_score = value;
        public int GetLeagueTier() => this.m_leagueTier;
        public void SetLeagueTier(int value) => this.m_leagueTier = value;
        public int GetTownHallLevel() => this.m_townHallLevel;
        public void SetTownHallLevel(int value) => this.m_townHallLevel = value;
        public LogicLong GetValue16() => this.m_value16;
        public void SetValue16(LogicLong value) => this.m_value16 = value;
        public string GetName() => this.m_name;
        public void SetName(string value) => this.m_name = value;
        public LogicArrayList<LogicData> GetTags() => this.m_tags;
        public void SetTags(LogicArrayList<LogicData> value) => this.m_tags = value;
        public int GetValue64() => this.m_value64;
        public void SetValue64(int value) => this.m_value64 = value;
        public string GetValue72() => this.m_value72;
        public void SetValue72(string value) => this.m_value72 = value;
    }
}
