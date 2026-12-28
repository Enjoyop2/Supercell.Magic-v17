namespace Supercell.Magic.Logic.Data
{
    using System;
    using Supercell.Magic.Titan.CSV;

    /// <summary>v17.360.13 LogicCookbookArmyData (cookbook_armies): an army that the game suggests to players.</summary>
    public class LogicCookbookArmyData : LogicData
    {
        public const int ARMY_TYPE_SUGGESTED = 0;
        public const int ARMY_TYPE_CREATOR = 1;
        public const int ARMY_TYPE_EVENT = 2;

        private string m_armyName;
        private string m_armyCode;
        private int m_armyType;
        private bool m_enabledByCalendar;

        public LogicCookbookArmyData(CSVRow row, LogicDataTable table) : base(row, table)
        {
            // LogicCookbookArmyData.
        }

        /// <summary>The recipe of a calendar event is in no table.</summary>
        public LogicCookbookArmyData(string armyName, string armyCode, int armyType) : base(null, null)
        {
            this.m_armyName = armyName;
            this.m_armyCode = armyCode;
            this.m_armyType = armyType;
            this.m_enabledByCalendar = true;
        }

        public override void CreateReferences()
        {
            base.CreateReferences();

            this.m_armyName = this.GetValue("ArmyName", 0);
            this.m_armyCode = this.GetValue("ArmyCode", 0);
            this.m_armyType = LogicCookbookArmyData.StringToArmyType(this.GetValue("ArmyType", 0), true);
            this.m_enabledByCalendar = this.GetBooleanValue("EnabledByCalendar", 0);
        }

        public string GetArmyName()
        {
            return this.m_armyName;
        }

        public string GetArmyCode()
        {
            return this.m_armyCode;
        }

        public int GetArmyType()
        {
            return this.m_armyType;
        }

        public override bool IsEnableByCalendar()
        {
            return this.m_enabledByCalendar;
        }

        public static int StringToArmyType(string value, bool ignoreCase)
        {
            StringComparison comparison = ignoreCase ? StringComparison.OrdinalIgnoreCase : StringComparison.Ordinal;

            if (string.Equals(value, "CREATOR", comparison))
            {
                return LogicCookbookArmyData.ARMY_TYPE_CREATOR;
            }

            return string.Equals(value, "EVENT", comparison) ? LogicCookbookArmyData.ARMY_TYPE_EVENT : LogicCookbookArmyData.ARMY_TYPE_SUGGESTED;
        }

        public static string ArmyTypeToString(int armyType)
        {
            switch (armyType)
            {
                case LogicCookbookArmyData.ARMY_TYPE_CREATOR:
                    return "CREATOR";
                case LogicCookbookArmyData.ARMY_TYPE_EVENT:
                    return "EVENT";
                default:
                    return "SUGGESTED";
            }
        }
    }
}
