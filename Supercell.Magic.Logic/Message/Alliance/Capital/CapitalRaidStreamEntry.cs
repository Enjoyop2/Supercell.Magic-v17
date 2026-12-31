namespace Supercell.Magic.Logic.Message.Alliance.Capital
{
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.Helper;
    using Supercell.Magic.Titan.DataStream;
    using Supercell.Magic.Titan.Math;

    public sealed class CapitalRaidStreamEntry
    {
        private LogicLong m_attackerId;
        private string m_attackerName = string.Empty;
        private int m_value72;
        private int m_stars;
        private int m_destructionPercentage;
        private int m_value84;
        private LogicLong m_value104;
        private int m_value112;
        private int m_loot;
        private LogicLong m_allianceId;
        private LogicLong m_raidId;
        private int m_contentVersion;
        private LogicLong m_streamId;
        private LogicCapitalDistrictData m_district;
        private int m_minorVersion;
        private LogicLong m_replayId;
        private int m_majorVersion;

        public LogicLong GetAttackerId() => this.m_attackerId;

        public void SetAttackerId(LogicLong value) => this.m_attackerId = value;

        public string GetAttackerName() => this.m_attackerName;

        public void SetAttackerName(string value) => this.m_attackerName = value;

        public int GetValue72() => this.m_value72;

        public void SetValue72(int value) => this.m_value72 = value;

        public int GetStars() => this.m_stars;

        public void SetStars(int value) => this.m_stars = value;

        public int GetDestructionPercentage() => this.m_destructionPercentage;

        public void SetDestructionPercentage(int value) => this.m_destructionPercentage = value;

        public int GetValue84() => this.m_value84;

        public void SetValue84(int value) => this.m_value84 = value;

        public LogicLong GetValue104() => this.m_value104;

        public void SetValue104(LogicLong value) => this.m_value104 = value;

        public int GetValue112() => this.m_value112;

        public void SetValue112(int value) => this.m_value112 = value;

        public int GetLoot() => this.m_loot;

        public void SetLoot(int value) => this.m_loot = value;

        public LogicLong GetAllianceId() => this.m_allianceId;

        public void SetAllianceId(LogicLong value) => this.m_allianceId = value;

        public LogicLong GetRaidId() => this.m_raidId;

        public void SetRaidId(LogicLong value) => this.m_raidId = value;

        public int GetContentVersion() => this.m_contentVersion;

        public void SetContentVersion(int value) => this.m_contentVersion = value;

        public LogicLong GetStreamId() => this.m_streamId;

        public void SetStreamId(LogicLong value) => this.m_streamId = value;

        public LogicCapitalDistrictData GetDistrict() => this.m_district;

        public void SetDistrict(LogicCapitalDistrictData value) => this.m_district = value;

        public int GetMinorVersion() => this.m_minorVersion;

        public void SetMinorVersion(int value) => this.m_minorVersion = value;

        public LogicLong GetReplayId() => this.m_replayId;

        public void SetReplayId(LogicLong value) => this.m_replayId = value;

        public int GetMajorVersion() => this.m_majorVersion;

        public void SetMajorVersion(int value) => this.m_majorVersion = value;

        public void Decode(ByteStream stream)
        {
            this.m_contentVersion = stream.ReadVInt();
            this.m_loot = stream.ReadVInt();
            this.m_destructionPercentage = stream.ReadVInt();
            this.m_value104 = stream.ReadBoolean() ? stream.ReadLong() : null;
            this.m_raidId = stream.ReadBoolean() ? stream.ReadLong() : null;
            this.m_value72 = stream.ReadVInt();
            this.m_minorVersion = stream.ReadVInt();
            this.m_streamId = stream.ReadBoolean() ? stream.ReadLong() : null;
            this.m_attackerId = stream.ReadBoolean() ? stream.ReadLong() : null;
            this.m_attackerName = stream.ReadStringReference(900000);
            this.m_district = (LogicCapitalDistrictData) ByteStreamHelper.ReadDataReference(stream, LogicDataType.CAPITAL_DISTRICT);
            this.m_replayId = stream.ReadBoolean() ? stream.ReadLong() : null;
            this.m_majorVersion = stream.ReadVInt();
            this.m_value112 = stream.ReadVInt();
            this.m_value84 = stream.ReadVInt();
            this.m_stars = stream.ReadVInt();
            this.m_allianceId = stream.ReadBoolean() ? stream.ReadLong() : null;
        }

        public void Encode(ChecksumEncoder encoder)
        {
            encoder.WriteVInt(this.m_contentVersion);
            encoder.WriteVInt(this.m_loot);
            encoder.WriteVInt(this.m_destructionPercentage);
            encoder.WriteBoolean(this.m_value104 != null);
            if (this.m_value104 != null)
                encoder.WriteLong(this.m_value104);
            encoder.WriteBoolean(this.m_raidId != null);
            if (this.m_raidId != null)
                encoder.WriteLong(this.m_raidId);
            encoder.WriteVInt(this.m_value72);
            encoder.WriteVInt(this.m_minorVersion);
            encoder.WriteBoolean(this.m_streamId != null);
            if (this.m_streamId != null)
                encoder.WriteLong(this.m_streamId);
            encoder.WriteBoolean(this.m_attackerId != null);
            if (this.m_attackerId != null)
                encoder.WriteLong(this.m_attackerId);
            encoder.WriteStringReference(this.m_attackerName);
            ByteStreamHelper.WriteDataReference(encoder, this.m_district);
            encoder.WriteBoolean(this.m_replayId != null);
            if (this.m_replayId != null)
                encoder.WriteLong(this.m_replayId);
            encoder.WriteVInt(this.m_majorVersion);
            encoder.WriteVInt(this.m_value112);
            encoder.WriteVInt(this.m_value84);
            encoder.WriteVInt(this.m_stars);
            encoder.WriteBoolean(this.m_allianceId != null);
            if (this.m_allianceId != null)
                encoder.WriteLong(this.m_allianceId);
        }
    }
}
