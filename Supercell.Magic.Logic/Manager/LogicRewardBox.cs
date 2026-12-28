namespace Supercell.Magic.Logic.Manager
{
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.Helper;
    using Supercell.Magic.Titan.Json;

    /// <summary>v17.360.13 LogicRewardBox: a chest that the player got and did not open yet.</summary>
    public class LogicRewardBox
    {
        private int m_initialRarity;
        private LogicRandomRewardBoxData m_box;
        private int m_calendarEventId;
        private int m_calendarEventVariantId;
        private int m_coi;
        private int m_source;

        public LogicRewardBox()
        {
        }

        public LogicRewardBox(LogicRandomRewardBoxData box, int initialRarity, int calendarEventId, int calendarEventVariantId, int coi, int source)
        {
            this.m_box = box;
            this.m_initialRarity = initialRarity;
            this.m_calendarEventId = calendarEventId;
            this.m_calendarEventVariantId = calendarEventVariantId;
            this.m_coi = coi;
            this.m_source = source;
        }

        public LogicRandomRewardBoxData GetBox()
        {
            return this.m_box;
        }

        public int GetInitialRarity()
        {
            return this.m_initialRarity;
        }

        public void Load(LogicJSONObject jsonObject)
        {
            this.m_initialRarity = LogicJSONHelper.GetInt(jsonObject, "m_initialRarity", 0);
            this.m_box = (LogicRandomRewardBoxData) LogicDataTables.GetDataById(LogicJSONHelper.GetInt(jsonObject, "m_box", 0), LogicDataType.RANDOM_REWARD_BOX);
            this.m_calendarEventId = LogicJSONHelper.GetInt(jsonObject, "ceid", 0);
            this.m_calendarEventVariantId = LogicJSONHelper.GetInt(jsonObject, "cevid", 0);
            this.m_coi = LogicJSONHelper.GetInt(jsonObject, "coi", 0);
            this.m_source = LogicJSONHelper.GetInt(jsonObject, "m_source", 0);
        }

        public LogicJSONObject Save()
        {
            LogicJSONObject jsonObject = new LogicJSONObject();

            jsonObject.Put("m_initialRarity", new LogicJSONNumber(this.m_initialRarity));

            if (this.m_box != null)
            {
                jsonObject.Put("m_box", new LogicJSONNumber(this.m_box.GetGlobalID()));
            }

            jsonObject.Put("ceid", new LogicJSONNumber(this.m_calendarEventId));
            jsonObject.Put("cevid", new LogicJSONNumber(this.m_calendarEventVariantId));
            jsonObject.Put("coi", new LogicJSONNumber(this.m_coi));
            jsonObject.Put("m_source", new LogicJSONNumber(this.m_source));

            return jsonObject;
        }
    }
}
