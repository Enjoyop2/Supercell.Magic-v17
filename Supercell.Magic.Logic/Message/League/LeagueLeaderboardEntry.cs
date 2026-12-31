namespace Supercell.Magic.Logic.Message.League
{
    using Supercell.Magic.Titan.DataStream;
    using Supercell.Magic.Titan.Math;

    public sealed class LeagueLeaderboardEntry
    {
        private int m_defenseCount;
        private string m_allianceName;
        private int m_value100;
        private LogicLong m_allianceId;
        private int m_value76;
        private LogicLong m_avatarId;
        private int m_value68;
        private int m_leagueTier;
        private int m_order;
        private int m_allianceBadgeData;
        private int m_value44;
        private int m_score;
        private int m_townHallLevel;
        private int m_value72;
        private string m_name = string.Empty;
        private int m_previousOrder;
        private int m_attackCount;
        private int m_maxBattleCount;
        private int m_value60;
        private int m_value64;

        public int GetDefenseCount() => this.m_defenseCount;

        public void SetDefenseCount(int value) => this.m_defenseCount = value;

        public string GetAllianceName() => this.m_allianceName;

        public void SetAllianceName(string value) => this.m_allianceName = value;

        public int GetValue100() => this.m_value100;

        public void SetValue100(int value) => this.m_value100 = value;

        public LogicLong GetAllianceId() => this.m_allianceId;

        public void SetAllianceId(LogicLong value) => this.m_allianceId = value;

        public int GetValue76() => this.m_value76;

        public void SetValue76(int value) => this.m_value76 = value;

        public LogicLong GetAvatarId() => this.m_avatarId;

        public void SetAvatarId(LogicLong value) => this.m_avatarId = value;

        public int GetValue68() => this.m_value68;

        public void SetValue68(int value) => this.m_value68 = value;

        public int GetLeagueTier() => this.m_leagueTier;

        public void SetLeagueTier(int value) => this.m_leagueTier = value;

        public int GetOrder() => this.m_order;

        public void SetOrder(int value) => this.m_order = value;

        public int GetAllianceBadgeData() => this.m_allianceBadgeData;

        public void SetAllianceBadgeData(int value) => this.m_allianceBadgeData = value;

        public int GetValue44() => this.m_value44;

        public void SetValue44(int value) => this.m_value44 = value;

        public int GetScore() => this.m_score;

        public void SetScore(int value) => this.m_score = value;

        public int GetTownHallLevel() => this.m_townHallLevel;

        public void SetTownHallLevel(int value) => this.m_townHallLevel = value;

        public int GetValue72() => this.m_value72;

        public void SetValue72(int value) => this.m_value72 = value;

        public string GetName() => this.m_name;

        public void SetName(string value) => this.m_name = value;

        public int GetPreviousOrder() => this.m_previousOrder;

        public void SetPreviousOrder(int value) => this.m_previousOrder = value;

        public int GetAttackCount() => this.m_attackCount;

        public void SetAttackCount(int value) => this.m_attackCount = value;

        public int GetMaxBattleCount() => this.m_maxBattleCount;

        public void SetMaxBattleCount(int value) => this.m_maxBattleCount = value;

        public int GetValue60() => this.m_value60;

        public void SetValue60(int value) => this.m_value60 = value;

        public int GetValue64() => this.m_value64;

        public void SetValue64(int value) => this.m_value64 = value;

        public void Decode(ByteStream stream)
        {
            this.m_defenseCount = stream.ReadVInt();
            this.m_allianceName = stream.ReadString(900000);
            this.m_value100 = stream.ReadVInt();
            this.m_allianceId = stream.ReadBoolean() ? stream.ReadLong() : null;
            this.m_value76 = stream.ReadVInt();
            this.m_avatarId = stream.ReadBoolean() ? stream.ReadLong() : null;
            this.m_value68 = stream.ReadVInt();
            this.m_leagueTier = stream.ReadVInt();
            this.m_order = stream.ReadVInt();
            this.m_allianceBadgeData = stream.ReadVInt();
            this.m_value44 = stream.ReadVInt();
            this.m_score = stream.ReadVInt();
            this.m_townHallLevel = stream.ReadVInt();
            this.m_value72 = stream.ReadVInt();
            this.m_name = stream.ReadStringReference(900000);
            this.m_previousOrder = stream.ReadVInt();
            this.m_attackCount = stream.ReadVInt();
            this.m_maxBattleCount = stream.ReadVInt();
            this.m_value60 = stream.ReadVInt();
            this.m_value64 = stream.ReadVInt();
        }

        public void Encode(ByteStream stream)
        {
            stream.WriteVInt(this.m_defenseCount);
            stream.WriteString(this.m_allianceName);
            stream.WriteVInt(this.m_value100);
            stream.WriteBoolean(this.m_allianceId != null);
            if (this.m_allianceId != null)
                stream.WriteLong(this.m_allianceId);
            stream.WriteVInt(this.m_value76);
            stream.WriteBoolean(this.m_avatarId != null);
            if (this.m_avatarId != null)
                stream.WriteLong(this.m_avatarId);
            stream.WriteVInt(this.m_value68);
            stream.WriteVInt(this.m_leagueTier);
            stream.WriteVInt(this.m_order);
            stream.WriteVInt(this.m_allianceBadgeData);
            stream.WriteVInt(this.m_value44);
            stream.WriteVInt(this.m_score);
            stream.WriteVInt(this.m_townHallLevel);
            stream.WriteVInt(this.m_value72);
            stream.WriteStringReference(this.m_name);
            stream.WriteVInt(this.m_previousOrder);
            stream.WriteVInt(this.m_attackCount);
            stream.WriteVInt(this.m_maxBattleCount);
            stream.WriteVInt(this.m_value60);
            stream.WriteVInt(this.m_value64);
        }
    }
}
