namespace Supercell.Magic.Logic.Data
{
    using System;
    using Supercell.Magic.Titan.CSV;

    public class LogicCookbookArmyData : LogicData
    {
        public const int ARMY_TYPE_SUGGESTED = 0;
        public const int ARMY_TYPE_CREATOR = 1;
        public const int ARMY_TYPE_EVENT = 2;

        private string m_armyName;
        private string m_armyNameTID;
        private string m_creatorName;
        private string m_armyCode;
        private int m_armyType;
        private int m_minRequiredTownHallLevel = 1;
        private int m_maxRequiredTownHallLevel = 1;
        private string m_languageCode;
        private string m_guideUrl;
        private bool m_enabledByCalendar;
        private int m_displayOrder;
        private bool m_hideRefreshTimer;

        public LogicCookbookArmyData(CSVRow row, LogicDataTable table) : base(row, table)
        {
            // LogicCookbookArmyData.
        }

        public LogicCookbookArmyData(string armyName, string armyCode, int armyType, string armyNameTID = "", string creatorName = "",
                                     int minRequiredTH = 0, int maxRequiredTH = 0, string languageCode = "", string guideUrl = "",
                                     int displayOrder = 0, bool hideRefreshTimer = false) : base(null, null)
        {
            this.m_armyName = armyName;
            this.m_armyNameTID = armyNameTID;
            this.m_creatorName = creatorName;
            this.m_armyCode = armyCode;
            this.m_armyType = armyType;
            this.m_minRequiredTownHallLevel = minRequiredTH - 1;
            this.m_maxRequiredTownHallLevel = maxRequiredTH - 1;
            this.m_languageCode = languageCode;
            this.m_guideUrl = guideUrl;
            this.m_enabledByCalendar = true;
            this.m_displayOrder = displayOrder;
            this.m_hideRefreshTimer = hideRefreshTimer;
        }

        public override void CreateReferences()
        {
            base.CreateReferences();

            this.m_armyName = this.GetValue("ArmyName", 0);
            this.m_armyNameTID = this.GetValue("ArmyNameTID", 0);
            this.m_creatorName = this.GetValue("CreatorName", 0);
            this.m_armyCode = this.GetValue("ArmyCode", 0);
            this.m_armyType = LogicCookbookArmyData.StringToArmyType(this.GetValue("ArmyType", 0), true);
            this.m_minRequiredTownHallLevel = this.GetIntegerValue("MinRequiredTownHallLevel", 0) - 1;
            this.m_maxRequiredTownHallLevel = this.GetIntegerValue("MaxRequiredTownHallLevel", 0) - 1;
            this.m_languageCode = this.GetValue("LanguageCode", 0);
            this.m_guideUrl = this.GetValue("GuideUrl", 0);
            this.m_enabledByCalendar = this.GetBooleanValue("EnabledByCalendar", 0);
            this.m_displayOrder = this.GetIntegerValue("DisplayOrder", 0);
            this.m_hideRefreshTimer = this.GetBooleanValue("HideRefreshTimer", 0);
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

        // Zero means no end date.
        public bool IsAvailableForTownHallLevel(int level)
        {
            return (this.m_maxRequiredTownHallLevel == -1 || level <= this.m_maxRequiredTownHallLevel) &&
                   (this.m_minRequiredTownHallLevel == -1 || level >= this.m_minRequiredTownHallLevel);
        }

        public string GetArmyNameTID() => this.m_armyNameTID;
        public string GetCreatorName() => this.m_creatorName;
        public string GetLanguageCode() => this.m_languageCode;
        public string GetGuideUrl() => this.m_guideUrl;
        public int GetDisplayOrder() => this.m_displayOrder;
        public bool GetHideRefreshTimer() => this.m_hideRefreshTimer;
    }
}
