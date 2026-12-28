namespace Supercell.Magic.Logic.Message.Alliance.War
{
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Titan.DataStream;
    using Supercell.Magic.Titan.Math;

    /// <summary>Game.i64 encode at 0x100cdc0c0.</summary>
    public sealed class WarLeagueHeaderData
    {
        private LogicLong m_warLeagueId;
        private int m_warLeagueState;
        private int m_warLeagueType;
        private int m_warDay;
        private int m_maxWarDays;
        private int m_value32;
        private int m_value36;
        private int m_warDuration;
        private int m_warSize;
        private int m_warBracketSize;
        private int m_value52;
        private int m_value56;
        private int m_value60;
        private int m_value64;

        public void Decode(ByteStream stream)
        {
            this.m_warLeagueId = stream.ReadLong();
            this.m_warLeagueState = stream.ReadInt();
            this.m_warLeagueType = stream.ReadInt();
            this.m_warDay = stream.ReadInt();
            this.m_maxWarDays = stream.ReadInt();
            this.m_value32 = stream.ReadInt();
            this.m_value36 = stream.ReadInt();
            this.m_warDuration = stream.ReadInt();
            this.m_warSize = stream.ReadInt();
            this.m_warBracketSize = stream.ReadInt();
            this.m_value52 = stream.ReadInt();
            this.m_value56 = stream.ReadInt();
            this.m_value60 = stream.ReadInt();
            this.m_value64 = stream.ReadInt();
        }

        public void Encode(ByteStream encoder)
        {
            encoder.WriteLong(this.m_warLeagueId);
            encoder.WriteInt(this.m_warLeagueState);
            encoder.WriteInt(this.m_warLeagueType);
            encoder.WriteInt(this.m_warDay);
            encoder.WriteInt(this.m_maxWarDays);
            encoder.WriteInt(this.m_value32);
            encoder.WriteInt(this.m_value36);
            encoder.WriteInt(this.m_warDuration);
            encoder.WriteInt(this.m_warSize);
            encoder.WriteInt(this.m_warBracketSize);
            encoder.WriteInt(this.m_value52);
            encoder.WriteInt(this.m_value56);
            encoder.WriteInt(this.m_value60);
            encoder.WriteInt(this.m_value64);
        }

        public void Destruct()
        {
            this.m_warLeagueId = null;
            this.m_warLeagueState = 0;
            this.m_warLeagueType = 0;
            this.m_warDay = 0;
            this.m_maxWarDays = 0;
            this.m_value32 = 0;
            this.m_value36 = 0;
            this.m_warDuration = 0;
            this.m_warSize = 0;
            this.m_warBracketSize = 0;
            this.m_value52 = 0;
            this.m_value56 = 0;
            this.m_value60 = 0;
            this.m_value64 = 0;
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

        public int GetValue32() => this.m_value32;

        public void SetValue32(int value) => this.m_value32 = value;

        public int GetValue36() => this.m_value36;

        public void SetValue36(int value) => this.m_value36 = value;

        public int GetWarDuration() => this.m_warDuration;

        public void SetWarDuration(int value) => this.m_warDuration = value;

        public int GetWarSize() => this.m_warSize;

        public void SetWarSize(int value) => this.m_warSize = value;

        public int GetWarBracketSize() => this.m_warBracketSize;

        public void SetWarBracketSize(int value) => this.m_warBracketSize = value;

        public int GetValue52() => this.m_value52;

        public void SetValue52(int value) => this.m_value52 = value;

        public int GetValue56() => this.m_value56;

        public void SetValue56(int value) => this.m_value56 = value;

        public int GetValue60() => this.m_value60;

        public void SetValue60(int value) => this.m_value60 = value;

        public int GetValue64() => this.m_value64;

        public void SetValue64(int value) => this.m_value64 = value;

        public int GetBonusExpiryTime() => this.m_value32 + 86400 * LogicDataTables.GetClientGlobalByName("WL_BONUS_EXPIRY_DURATION_DAYS", null).GetNumberValue();
    }
}
