namespace Supercell.Magic.Logic.Data
{
    using Supercell.Magic.Titan.CSV;

    /// <summary>v17.360.13 LogicHeroFlagData (hero_flags).</summary>
    public class LogicHeroFlagData : LogicGameObjectData
    {
        private int m_width;
        private int m_height;
        private int m_passableSubtilesAtEdge;

        public LogicHeroFlagData(CSVRow row, LogicDataTable table) : base(row, table)
        {
            // LogicHeroFlagData.
        }

        public override void CreateReferences()
        {
            base.CreateReferences();

            this.m_width = this.GetIntegerValue("Width", 0);
            this.m_height = this.GetIntegerValue("Height", 0);
            this.m_passableSubtilesAtEdge = this.GetIntegerValue("PassableSubtilesAtEdge", 0);
        }

        public int GetWidth()
        {
            return this.m_width;
        }

        public int GetHeight()
        {
            return this.m_height;
        }

        public int GetPassableSubtilesAtEdge()
        {
            return this.m_passableSubtilesAtEdge;
        }
    }
}
