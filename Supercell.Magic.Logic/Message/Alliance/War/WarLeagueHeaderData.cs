namespace Supercell.Magic.Logic.Message.Alliance.War
{
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.Helper;
    using Supercell.Magic.Titan.DataStream;
    using Supercell.Magic.Titan.Math;

    public sealed class WarLeagueHeaderData
    {
        private LogicLong m_warLeagueId;
        private int m_warLeagueState;
        private int m_warLeagueType;
        private int m_warDay;
        private int m_maxWarDays;
        private int m_endTime;
        private int m_startTime;
        private int m_warDuration;
        private int m_warSize;
        private int m_warBracketSize;
        private int m_value52;
        private int m_numPromotions;
        private int m_numDemotions;
        private int m_seasonStartTime;
        private LogicData m_battleModifier;

        public void Decode(ByteStream stream)
        {
            this.m_warLeagueId = stream.ReadLong();
            this.m_warLeagueState = stream.ReadInt();
            this.m_warLeagueType = stream.ReadInt();
            this.m_warDay = stream.ReadInt();
            this.m_maxWarDays = stream.ReadInt();
            this.m_endTime = stream.ReadInt();
            this.m_startTime = stream.ReadInt();
            this.m_warDuration = stream.ReadInt();
            this.m_warSize = stream.ReadInt();
            this.m_warBracketSize = stream.ReadInt();
            this.m_value52 = stream.ReadInt();
            this.m_numPromotions = stream.ReadInt();
            this.m_numDemotions = stream.ReadInt();
            this.m_seasonStartTime = stream.ReadInt();
            this.m_battleModifier = ByteStreamHelper.ReadDataReference(stream, LogicDataType.BATTLE_MODIFIER);
        }

        public void Encode(ByteStream encoder)
        {
            encoder.WriteLong(this.m_warLeagueId);
            encoder.WriteInt(this.m_warLeagueState);
            encoder.WriteInt(this.m_warLeagueType);
            encoder.WriteInt(this.m_warDay);
            encoder.WriteInt(this.m_maxWarDays);
            encoder.WriteInt(this.m_endTime);
            encoder.WriteInt(this.m_startTime);
            encoder.WriteInt(this.m_warDuration);
            encoder.WriteInt(this.m_warSize);
            encoder.WriteInt(this.m_warBracketSize);
            encoder.WriteInt(this.m_value52);
            encoder.WriteInt(this.m_numPromotions);
            encoder.WriteInt(this.m_numDemotions);
            encoder.WriteInt(this.m_seasonStartTime);
            ByteStreamHelper.WriteDataReference(encoder, this.m_battleModifier);
        }

        public void Destruct()
        {
            this.m_warLeagueId = null;
            this.m_warLeagueState = 0;
            this.m_warLeagueType = 0;
            this.m_warDay = 0;
            this.m_maxWarDays = 0;
            this.m_endTime = 0;
            this.m_startTime = 0;
            this.m_warDuration = 0;
            this.m_warSize = 0;
            this.m_warBracketSize = 0;
            this.m_value52 = 0;
            this.m_numPromotions = 0;
            this.m_numDemotions = 0;
            this.m_seasonStartTime = 0;
            this.m_battleModifier = null;
        }

        public LogicLong GetWarLeagueId() => this.m_warLeagueId;

        public void SetWarLeagueId(LogicLong value) => this.m_warLeagueId = value;

        public int GetWarLeagueState() => this.m_warLeagueState;

        public void SetWarLeagueState(int value) => this.m_warLeagueState = value;

        public int GetWarLeagueType() => this.m_warLeagueType;

        public void SetWarLeagueType(int value) => this.m_warLeagueType = value;

        public int GetWarDay() => this.m_warDay;

        public void SetWarDay(int value) => this.m_warDay = value;

        public int GetMaxWarDays() => this.m_maxWarDays;

        public void SetMaxWarDays(int value) => this.m_maxWarDays = value;

        public int GetEndTime() => this.m_endTime;

        public void SetEndTime(int value) => this.m_endTime = value;

        public int GetStartTime() => this.m_startTime;

        public void SetStartTime(int value) => this.m_startTime = value;

        public int GetWarDuration() => this.m_warDuration;

        public void SetWarDuration(int value) => this.m_warDuration = value;

        public int GetWarSize() => this.m_warSize;

        public void SetWarSize(int value) => this.m_warSize = value;

        public int GetWarBracketSize() => this.m_warBracketSize;

        public void SetWarBracketSize(int value) => this.m_warBracketSize = value;

        public int GetValue52() => this.m_value52;

        public void SetValue52(int value) => this.m_value52 = value;

        public int GetNumPromotions() => this.m_numPromotions;

        public void SetNumPromotions(int value) => this.m_numPromotions = value;

        public int GetNumDemotions() => this.m_numDemotions;

        public void SetNumDemotions(int value) => this.m_numDemotions = value;

        public int GetSeasonStartTime() => this.m_seasonStartTime;

        public void SetSeasonStartTime(int value) => this.m_seasonStartTime = value;

        public LogicData GetBattleModifier() => this.m_battleModifier;

        public void SetBattleModifier(LogicData value) => this.m_battleModifier = value;

        public int GetBonusExpiryTime() => this.m_endTime + 86400 * LogicDataTables.GetClientGlobalByName("WL_BONUS_EXPIRY_DURATION_DAYS", null).GetNumberValue();
    }
}
