namespace Supercell.Magic.Logic.Data
{
    using Supercell.Magic.Titan.CSV;
    using Supercell.Magic.Titan.Math;

    public class LogicHintData : LogicData
    {
        private int m_townHallLevelMin;
        private int m_townHallLevelMax;
        private int m_villageType;

        private bool m_hiddenYoungPlayer;

        private string m_iOSTID;

        public LogicHintData(CSVRow row, LogicDataTable table) : base(row, table)
        {
            // LogicHintData.
        }

        public override void CreateReferences()
        {
            base.CreateReferences();

            this.m_townHallLevelMin = this.GetIntegerValue("TownHallLevelMin", 0) - 1;
            this.m_townHallLevelMax = LogicMath.Max(this.GetIntegerValue("TownHallLevelMax", 0) - 1, this.m_townHallLevelMin);
            this.m_iOSTID = this.GetValue("iOSTID", 0);
            this.m_villageType = this.GetIntegerValue("VillageType", 0);
            this.m_hiddenYoungPlayer = this.GetBooleanValue("HiddenYoungPlayer", 0);
        }

        public bool IsTownHallLevelOk(int townHallLevel, int townHallVillage2Level, int villageType)
        {
            int level = villageType == 1 ? townHallVillage2Level : townHallLevel;

            return level >= this.m_townHallLevelMin &&
                   level <= this.m_townHallLevelMax &&
                   (this.m_villageType == -1 || this.m_villageType == villageType);
        }

        public override string GetTID()
        {
            string tid = base.GetTID();
            return string.IsNullOrEmpty(tid) ? this.m_iOSTID : tid;
        }

        public bool IsHiddenYoungPlayer()
        {
            return this.m_hiddenYoungPlayer;
        }
    }
}
