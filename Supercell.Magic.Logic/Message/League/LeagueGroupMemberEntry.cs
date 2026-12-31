namespace Supercell.Magic.Logic.Message.League
{
    using Supercell.Magic.Titan.DataStream;
    using Supercell.Magic.Titan.Debug;
    using Supercell.Magic.Titan.Math;
    using Supercell.Magic.Titan.Util;

    public sealed class LeagueGroupMemberEntry
    {
        private int m_value96;
        private int m_value100;
        private int m_defenseCount;
        private int m_value140;
        private int m_value72;
        private int m_value84;
        private int m_value68;
        private string m_allianceName;
        private int m_value92;
        private int m_value88;
        private int m_value112;
        private int m_value104;
        private int m_value64;
        private int m_previousOrder;
        private LogicLong m_allianceId;
        private int m_value108;
        private int m_value76;
        private int m_order;
        private int m_score;
        private LogicLong m_avatarId;
        private int m_allianceBadgeData;
        private string m_name = string.Empty;
        private int m_value80;
        private long m_value0;
        private LogicArrayList<long> m_value40;
        private int m_value60;

        public int GetValue96() => this.m_value96;

        public void SetValue96(int value) => this.m_value96 = value;

        public int GetValue100() => this.m_value100;

        public void SetValue100(int value) => this.m_value100 = value;

        public int GetDefenseCount() => this.m_defenseCount;

        public void SetDefenseCount(int value) => this.m_defenseCount = value;

        public int GetValue140() => this.m_value140;

        public void SetValue140(int value) => this.m_value140 = value;

        public int GetValue72() => this.m_value72;

        public void SetValue72(int value) => this.m_value72 = value;

        public int GetValue84() => this.m_value84;

        public void SetValue84(int value) => this.m_value84 = value;

        public int GetValue68() => this.m_value68;

        public void SetValue68(int value) => this.m_value68 = value;

        public string GetAllianceName() => this.m_allianceName;

        public void SetAllianceName(string value) => this.m_allianceName = value;

        public int GetValue92() => this.m_value92;

        public void SetValue92(int value) => this.m_value92 = value;

        public int GetValue88() => this.m_value88;

        public void SetValue88(int value) => this.m_value88 = value;

        public int GetValue112() => this.m_value112;

        public void SetValue112(int value) => this.m_value112 = value;

        public int GetValue104() => this.m_value104;

        public void SetValue104(int value) => this.m_value104 = value;

        public int GetValue64() => this.m_value64;

        public void SetValue64(int value) => this.m_value64 = value;

        public int GetPreviousOrder() => this.m_previousOrder;

        public void SetPreviousOrder(int value) => this.m_previousOrder = value;

        public LogicLong GetAllianceId() => this.m_allianceId;

        public void SetAllianceId(LogicLong value) => this.m_allianceId = value;

        public int GetValue108() => this.m_value108;

        public void SetValue108(int value) => this.m_value108 = value;

        public int GetValue76() => this.m_value76;

        public void SetValue76(int value) => this.m_value76 = value;

        public int GetOrder() => this.m_order;

        public void SetOrder(int value) => this.m_order = value;

        public int GetScore() => this.m_score;

        public void SetScore(int value) => this.m_score = value;

        public LogicLong GetAvatarId() => this.m_avatarId;

        public void SetAvatarId(LogicLong value) => this.m_avatarId = value;

        public int GetAllianceBadgeData() => this.m_allianceBadgeData;

        public void SetAllianceBadgeData(int value) => this.m_allianceBadgeData = value;

        public string GetName() => this.m_name;

        public void SetName(string value) => this.m_name = value;

        public int GetValue80() => this.m_value80;

        public void SetValue80(int value) => this.m_value80 = value;

        public long GetValue0() => this.m_value0;

        public void SetValue0(long value) => this.m_value0 = value;

        public LogicArrayList<long> GetValue40() => this.m_value40;

        public void SetValue40(LogicArrayList<long> value) => this.m_value40 = value;

        public int GetValue60() => this.m_value60;

        public void SetValue60(int value) => this.m_value60 = value;

        public void Decode(ByteStream stream)
        {
            this.m_value96 = stream.ReadVInt();
            this.m_value100 = stream.ReadVInt();
            this.m_defenseCount = stream.ReadVInt();
            this.m_value140 = stream.ReadVInt();
            this.m_value72 = stream.ReadVInt();
            this.m_value84 = stream.ReadVInt();
            this.m_value68 = stream.ReadVInt();
            this.m_allianceName = stream.ReadString(900000);
            this.m_value92 = stream.ReadVInt();
            this.m_value88 = stream.ReadVInt();
            this.m_value112 = stream.ReadVInt();
            this.m_value104 = stream.ReadVInt();
            this.m_value64 = stream.ReadVInt();
            this.m_previousOrder = stream.ReadVInt();
            this.m_allianceId = stream.ReadBoolean() ? stream.ReadLong() : null;
            this.m_value108 = stream.ReadVInt();
            this.m_value76 = stream.ReadVInt();
            this.m_order = stream.ReadVInt();
            this.m_score = stream.ReadVInt();
            this.m_avatarId = stream.ReadBoolean() ? stream.ReadLong() : null;
            this.m_allianceBadgeData = stream.ReadVInt();
            this.m_name = stream.ReadStringReference(900000);
            this.m_value80 = stream.ReadVInt();
            this.m_value0 = stream.ReadVLong();
            this.m_value40 = null;
            if (stream.ReadBoolean())
            {
                int count = stream.ReadVInt();
                if (count > 32)
                    Debugger.Error("Too many items in array decode.");
                this.m_value40 = new LogicArrayList<long>();
                for (int i = 0; i < count; i++)
                    this.m_value40.Add(stream.ReadVLong());
            }
            this.m_value60 = stream.ReadVInt();
        }

        public void Encode(ByteStream stream)
        {
            stream.WriteVInt(this.m_value96);
            stream.WriteVInt(this.m_value100);
            stream.WriteVInt(this.m_defenseCount);
            stream.WriteVInt(this.m_value140);
            stream.WriteVInt(this.m_value72);
            stream.WriteVInt(this.m_value84);
            stream.WriteVInt(this.m_value68);
            stream.WriteString(this.m_allianceName);
            stream.WriteVInt(this.m_value92);
            stream.WriteVInt(this.m_value88);
            stream.WriteVInt(this.m_value112);
            stream.WriteVInt(this.m_value104);
            stream.WriteVInt(this.m_value64);
            stream.WriteVInt(this.m_previousOrder);
            stream.WriteBoolean(this.m_allianceId != null);
            if (this.m_allianceId != null)
                stream.WriteLong(this.m_allianceId);
            stream.WriteVInt(this.m_value108);
            stream.WriteVInt(this.m_value76);
            stream.WriteVInt(this.m_order);
            stream.WriteVInt(this.m_score);
            stream.WriteBoolean(this.m_avatarId != null);
            if (this.m_avatarId != null)
                stream.WriteLong(this.m_avatarId);
            stream.WriteVInt(this.m_allianceBadgeData);
            stream.WriteStringReference(this.m_name);
            stream.WriteVInt(this.m_value80);
            stream.WriteVLong(this.m_value0);
            stream.WriteBoolean(this.m_value40 != null);
            if (this.m_value40 != null)
            {
                stream.WriteVInt(this.m_value40.Size());
                for (int i = 0; i < this.m_value40.Size(); i++)
                    stream.WriteVLong(this.m_value40[i]);
            }
            stream.WriteVInt(this.m_value60);
        }
    }
}
