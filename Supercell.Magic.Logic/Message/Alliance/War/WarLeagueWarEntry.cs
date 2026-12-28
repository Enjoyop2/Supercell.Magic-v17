namespace Supercell.Magic.Logic.Message.Alliance.War
{
    using Supercell.Magic.Logic.Util;
    using Supercell.Magic.Titan.DataStream;
    using Supercell.Magic.Titan.Debug;
    using Supercell.Magic.Titan.Math;
    using Supercell.Magic.Titan.Util;

    /// <summary>Game.i64 encode at 0x100cdf398.</summary>
    public sealed class WarLeagueWarEntry
    {
        private LogicLong m_allianceIdA;
        private LogicLong m_allianceIdB;
        private int m_warDay;
        private int m_value20;
        private int m_allianceAStars;
        private int m_allianceADestructionPercentage;
        private int m_allianceAAttacks;
        private int m_allianceBStars;
        private int m_allianceBDestructionPercentage;
        private int m_allianceBAttacks;
        private int m_prepDayStartTime;
        private LogicArrayList<LogicWarStats> m_warStats;

        public void Decode(ByteStream stream)
        {
            this.m_allianceIdA = stream.ReadLong();
            this.m_allianceIdB = stream.ReadLong();
            this.m_warDay = stream.ReadInt();
            this.m_value20 = stream.ReadInt();
            this.m_allianceAStars = stream.ReadVInt();
            this.m_allianceADestructionPercentage = stream.ReadVInt();
            this.m_allianceAAttacks = stream.ReadVInt();
            this.m_allianceBStars = stream.ReadVInt();
            this.m_allianceBDestructionPercentage = stream.ReadVInt();
            this.m_allianceBAttacks = stream.ReadVInt();
            this.m_prepDayStartTime = stream.ReadInt();
            int warStatsCount = stream.ReadInt();
            if (warStatsCount >= 500)
                Debugger.Error("Too many war stat entries");
            this.m_warStats = warStatsCount < 0 ? null : new LogicArrayList<LogicWarStats>();
            for (int i = 0; i < warStatsCount; i++)
            {
                LogicWarStats entry = new LogicWarStats();
                entry.Decode(stream);
                this.m_warStats.Add(entry);
            }
        }

        public void Encode(ByteStream encoder)
        {
            encoder.WriteLong(this.m_allianceIdA);
            encoder.WriteLong(this.m_allianceIdB);
            encoder.WriteInt(this.m_warDay);
            encoder.WriteInt(this.m_value20);
            encoder.WriteVInt(this.m_allianceAStars);
            encoder.WriteVInt(this.m_allianceADestructionPercentage);
            encoder.WriteVInt(this.m_allianceAAttacks);
            encoder.WriteVInt(this.m_allianceBStars);
            encoder.WriteVInt(this.m_allianceBDestructionPercentage);
            encoder.WriteVInt(this.m_allianceBAttacks);
            encoder.WriteInt(this.m_prepDayStartTime);
            int warStatsCount = this.m_warStats?.Size() ?? -1;
            encoder.WriteInt(warStatsCount);
            for (int i = 0; i < warStatsCount; i++)
                this.m_warStats[i].Encode(encoder);
        }

        public void Destruct()
        {
            this.m_allianceIdA = null;
            this.m_allianceIdB = null;
            this.m_warDay = 0;
            this.m_value20 = 0;
            this.m_allianceAStars = 0;
            this.m_allianceADestructionPercentage = 0;
            this.m_allianceAAttacks = 0;
            this.m_allianceBStars = 0;
            this.m_allianceBDestructionPercentage = 0;
            this.m_allianceBAttacks = 0;
            this.m_prepDayStartTime = 0;
            this.m_warStats = null;
        }

        public LogicLong GetAllianceIdA() => this.m_allianceIdA;

        public void SetAllianceIdA(LogicLong value) => this.m_allianceIdA = value;

        public LogicLong GetAllianceIdB() => this.m_allianceIdB;

        public void SetAllianceIdB(LogicLong value) => this.m_allianceIdB = value;

        public int GetWarDay() => this.m_warDay;

        public void SetWarDay(int value) => this.m_warDay = value;

        public int GetValue20() => this.m_value20;

        public void SetValue20(int value) => this.m_value20 = value;

        public int GetAllianceAStars() => this.m_allianceAStars;

        public void SetAllianceAStars(int value) => this.m_allianceAStars = value;

        public int GetAllianceADestructionPercentage() => this.m_allianceADestructionPercentage;

        public void SetAllianceADestructionPercentage(int value) => this.m_allianceADestructionPercentage = value;

        public int GetAllianceAAttacks() => this.m_allianceAAttacks;

        public void SetAllianceAAttacks(int value) => this.m_allianceAAttacks = value;

        public int GetAllianceBStars() => this.m_allianceBStars;

        public void SetAllianceBStars(int value) => this.m_allianceBStars = value;

        public int GetAllianceBDestructionPercentage() => this.m_allianceBDestructionPercentage;

        public void SetAllianceBDestructionPercentage(int value) => this.m_allianceBDestructionPercentage = value;

        public int GetAllianceBAttacks() => this.m_allianceBAttacks;

        public void SetAllianceBAttacks(int value) => this.m_allianceBAttacks = value;

        public int GetPrepDayStartTime() => this.m_prepDayStartTime;

        public void SetPrepDayStartTime(int value) => this.m_prepDayStartTime = value;

        public LogicArrayList<LogicWarStats> GetWarStats() => this.m_warStats;

        public void SetWarStats(LogicArrayList<LogicWarStats> value) => this.m_warStats = value;

        public void AddLogicWarStats(LogicWarStats value)
        {
            this.m_warStats ??= new LogicArrayList<LogicWarStats>();
            this.m_warStats.Add(value);
        }

        public LogicArrayList<LogicWarStats> PeekWarStats() => this.m_warStats;

        public int GetResult()
        {
            if (this.m_value20 != 2)
                return 0;
            if (WarLeagueResultUtil.IsWinner(this.m_allianceAStars, this.m_allianceADestructionPercentage, this.m_allianceBStars, this.m_allianceBDestructionPercentage))
                return 1;
            return WarLeagueResultUtil.IsWinner(this.m_allianceBStars, this.m_allianceBDestructionPercentage, this.m_allianceAStars, this.m_allianceADestructionPercentage) ? 2 : 3;
        }

        public bool DidAllianceWin(LogicLong id)
        {
            return LogicLong.Equals(this.m_allianceIdA, id) ? this.GetResult() == 1 : LogicLong.Equals(this.m_allianceIdB, id) && this.GetResult() == 2;
        }
    }
}
