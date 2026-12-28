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

        /// <summary>The bit that protects this object from a spell or a hit with a matching immunity mask, 0 when nothing does.</summary>
        public virtual int GetImmunityType()
        {
            return 0;
        }

        /// <summary>The only Builder Base stage this may stand on, or -1 when it fits on every stage.</summary>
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