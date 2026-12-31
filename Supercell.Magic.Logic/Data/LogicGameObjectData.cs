namespace Supercell.Magic.Logic.Data
{
    using Supercell.Magic.Titan.CSV;

    public abstract class LogicGameObjectData : LogicData
    {
        protected int m_villageType;
        private int m_stage;

        protected LogicGameObjectData(CSVRow row, LogicDataTable table) : base(row, table)
        {
            this.m_villageType = -1;
        }

        public override void CreateReferences()
        {
            base.CreateReferences();
            int columnIndex = this.m_row.GetColumnIndexByName("VillageType");

            if (columnIndex > 0)
            {
                this.m_villageType = this.m_row.GetIntegerValueAt(columnIndex, 0);
            }

            this.m_stage = this.GetIntegerValue("Stage", 0) - 1;
        }

        public virtual int GetImmunityType()
        {
            return 0;
        }

        public int GetStage()
        {
            return this.m_stage;
        }

        public bool IsEnabledOnStage(int stage)
        {
            return this.m_stage == -1 || this.m_stage == stage;
        }

        public int GetVillageType()
        {
            return this.m_villageType;
        }

        public bool IsEnabledInVillageType(int villageType)
        {
            return this.m_villageType == -1 || this.m_villageType == villageType;
        }
    }
}