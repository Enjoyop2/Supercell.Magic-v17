namespace Supercell.Magic.Logic.Calendar
{
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.Helper;
    using Supercell.Magic.Titan.Json;

    public class LogicCalendarEventArmyCookbookRecipe : LogicCalendarEvent
    {
        public const int EVENT_TYPE = 51;

        private string m_armyName;
        private string m_armyNameTID;
        private string m_creatorName;
        private string m_armyCode;
        private string m_languageCode;
        private string m_guideUrl;

        private int m_armyType;
        private int m_minRequiredTH;
        private int m_maxRequiredTH;
        private int m_displayOrder;
        private bool m_hideRefreshTimer;

        private LogicCookbookArmyData m_cookbookData;

        public override void Load(LogicJSONObject jsonObject)
        {
            base.Load(jsonObject);

            this.m_armyName = LogicJSONHelper.GetString(jsonObject, "armyName", string.Empty, false);
            this.m_armyNameTID = LogicJSONHelper.GetString(jsonObject, "armyNameTID", string.Empty, false);
            this.m_creatorName = LogicJSONHelper.GetString(jsonObject, "creatorName", string.Empty, false);
            this.m_armyCode = LogicJSONHelper.GetString(jsonObject, "armyCode", string.Empty, false);
            this.m_armyType = LogicCookbookArmyData.StringToArmyType(LogicJSONHelper.GetString(jsonObject, "armyType", string.Empty, false), false);
            this.m_minRequiredTH = jsonObject.GetJSONNumber("minRequiredTH")?.GetIntValue() ?? 0;
            this.m_maxRequiredTH = jsonObject.GetJSONNumber("maxRequiredTH")?.GetIntValue() ?? 0;
            this.m_languageCode = LogicJSONHelper.GetString(jsonObject, "languageCode", string.Empty, false);
            this.m_guideUrl = LogicJSONHelper.GetString(jsonObject, "guideUrl", string.Empty, false);

            this.m_displayOrder = jsonObject.GetJSONNumber("displayOrder")?.GetIntValue() ?? 0;
            this.m_hideRefreshTimer = LogicJSONHelper.GetBool(jsonObject, "hideRefreshTimer");

            this.m_cookbookData = new LogicCookbookArmyData(this.m_armyName, this.m_armyCode, this.m_armyType,
                this.m_armyNameTID, this.m_creatorName, this.m_minRequiredTH, this.m_maxRequiredTH,
                this.m_languageCode, this.m_guideUrl, this.m_displayOrder, this.m_hideRefreshTimer);
        }

        public override LogicJSONObject Save()
        {
            LogicJSONObject jsonObject = base.Save();

            jsonObject.Put("armyName", new LogicJSONString(this.m_armyName));
            jsonObject.Put("armyNameTID", new LogicJSONString(this.m_armyNameTID));
            jsonObject.Put("creatorName", new LogicJSONString(this.m_creatorName));
            jsonObject.Put("armyCode", new LogicJSONString(this.m_armyCode));
            jsonObject.Put("armyType", new LogicJSONString(LogicCookbookArmyData.ArmyTypeToString(this.m_armyType)));
            jsonObject.Put("minRequiredTH", new LogicJSONNumber(this.m_minRequiredTH));
            jsonObject.Put("maxRequiredTH", new LogicJSONNumber(this.m_maxRequiredTH));
            jsonObject.Put("languageCode", new LogicJSONString(this.m_languageCode));
            jsonObject.Put("guideUrl", new LogicJSONString(this.m_guideUrl));
            jsonObject.Put("displayOrder", new LogicJSONNumber(this.m_displayOrder));
            jsonObject.Put("hideRefreshTimer", new LogicJSONBoolean(this.m_hideRefreshTimer));

            return jsonObject;
        }

        public override bool HasEventEntry()
        {
            return false;
        }

        public override int GetCalendarEventType()
        {
            return LogicCalendarEventArmyCookbookRecipe.EVENT_TYPE;
        }

        public LogicCookbookArmyData GetCookbookData()
        {
            return this.m_cookbookData;
        }

        // Event bounds start at one and include both ends.
        public bool IsAvailableForTownHallLevel(int townHallLevel)
        {
            return (this.m_maxRequiredTH == 0 || this.m_maxRequiredTH > townHallLevel) &&
                   (this.m_minRequiredTH == 0 || this.m_minRequiredTH - 1 <= townHallLevel);
        }
    }
}
