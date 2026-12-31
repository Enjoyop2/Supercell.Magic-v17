namespace Supercell.Magic.Logic.Data
{
    using Supercell.Magic.Titan.CSV;

    public class LogicDecoData : LogicGameObjectData
    {
        private int m_width;
        private int m_height;
        private int m_passableSubtilesAtEdge;
        private int m_buildCost;
        private int m_maxCount;
        private int m_requiredExpLevel;
        private int m_requiredTownHallLevel;

        private bool m_inShop;
        private bool m_passable;
        private bool m_isFadedAndPassableInCombat;
        private bool m_nationalFlag;
        private bool m_enabledByCalendar;

        private LogicResourceData m_buildResourceData;
        private LogicDecoAnimConfig m_animConfig;

        public LogicDecoData(CSVRow row, LogicDataTable table) : base(row, table)
        {
            // LogicDecoData.
        }

        public override void CreateReferences()
        {
            base.CreateReferences();

            this.m_width = this.GetIntegerValue("Width", 0);
            this.m_height = this.GetIntegerValue("Height", 0);
            this.m_passableSubtilesAtEdge = this.GetIntegerValue("PassableSubtilesAtEdge", 0);
            this.m_maxCount = this.GetIntegerValue("MaxCount", 0);
            this.m_inShop = !this.GetBooleanValue("NotInShop", 0);
            this.m_buildCost = this.GetIntegerValue("BuildCost", 0);
            this.m_requiredExpLevel = this.GetIntegerValue("RequiredExpLevel", 0);
            this.m_requiredTownHallLevel = this.GetIntegerValue("RequiredTownHallLevel", 0) - 1;
            this.m_passable = this.GetBooleanValue("DecoPath", 0);
            this.m_isFadedAndPassableInCombat = this.GetBooleanValue("IsFadedAndPassableInCombat", 0);
            this.m_enabledByCalendar = this.GetBooleanValue("EnabledByCalendar", 0);
            this.m_nationalFlag = this.GetName().Contains(" Flag") && this.GetBooleanValue("NationalFlag", 0);

            this.m_buildResourceData = LogicDataTables.GetResourceByName(this.GetValue("BuildResource", 0), this);
            this.m_animConfig = new LogicDecoAnimConfig(this);
        }

        public override bool IsEnableByCalendar()
        {
            return this.m_enabledByCalendar;
        }

        public bool IsInShop()
        {
            return this.m_inShop;
        }

        public int GetMaxCount()
        {
            return this.m_maxCount;
        }

        public int GetRequiredExpLevel()
        {
            return this.m_requiredExpLevel;
        }

        public int GetRequiredTownHallLevel()
        {
            return this.m_requiredTownHallLevel;
        }

        public int GetBuildCost()
        {
            return this.m_buildCost;
        }

        public int GetWidth()
        {
            return this.m_width;
        }

        public int GetHeight()
        {
            return this.m_height;
        }

        public LogicResourceData GetBuildResource()
        {
            return this.m_buildResourceData;
        }

        public int GetPassableSubtilesAtEdge()
        {
            return this.m_passableSubtilesAtEdge;
        }

        public bool IsFadedAndPassableInCombat()
        {
            return this.m_isFadedAndPassableInCombat;
        }

        public bool IsPassable()
        {
            return this.m_passable;
        }

        public bool IsNationalFlag()
        {
            return this.m_nationalFlag;
        }

        public LogicDecoAnimConfig GetAnimConfig()
        {
            return this.m_animConfig;
        }
    }
}