namespace Supercell.Magic.Logic.Data
{
    using Supercell.Magic.Titan.CSV;
    using Supercell.Magic.Titan.Math;

    public class LogicCapitalTrapData : LogicTrapData
    {
        private int m_capitalTriggerCount;
        private int[] m_capitalHallLevel;

        public LogicCapitalTrapData(CSVRow row, LogicDataTable table) : base(row, table)
        {
            // LogicCapitalTrapData.
        }

        public override void CreateReferences()
        {
            base.CreateReferences();

            this.m_capitalTriggerCount = this.GetIntegerValue("CapitalTriggerCount", 0);
            this.m_capitalHallLevel = new int[this.GetUpgradeLevelCount()];

            for (int i = 0; i < this.m_capitalHallLevel.Length; i++)
            {
                this.m_capitalHallLevel[i] = LogicMath.Max(this.GetClampedIntegerValue("CapitalHallLevel", i), 1) - 1;
            }
        }

        public int GetRequiredCapitalHallLevel(int upgLevel)
        {
            return this.m_capitalHallLevel[upgLevel];
        }

        public override int GetCapitalTriggerCount()
        {
            return this.m_capitalTriggerCount;
        }

        public int GetDamageReductionToHeroes() => GetIntegerValue("DamageReductionToHeroes", 0);
    }
}
