namespace Supercell.Magic.Logic.Manager
{
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.Helper;
    using Supercell.Magic.Titan.Json;

    public class LogicRewardBox
    {
        private int m_initialRarity;
        private LogicRandomRewardPoolData m_pool;
        private LogicRandomRewardBoxData m_box;
        private int m_calendarEventId;
        private int m_calendarEventVariantId;
        private int m_coi;
        private int m_source;
        private int m_overrideAmount;

        internal int GetOverrideAmount() => this.m_overrideAmount;
        internal void SetOverrideAmount(int amount) => this.m_overrideAmount = amount;

        public LogicRewardBox()
        {
        }

        public LogicRewardBox(LogicRandomRewardBoxData box, LogicRandomRewardPoolData pool, int initialRarity, int calendarEventId, int calendarEventVariantId, int coi, int source)
        {
            this.m_box = box;
            this.m_pool = pool;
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

        public LogicRandomRewardPoolData GetPool()
        {
            return this.m_pool;
        }

        public int GetInitialRarity()
        {
            return this.m_initialRarity;
        }

        public void Load(LogicJSONObject jsonObject)
        {
            this.m_initialRarity = LogicJSONHelper.GetInt(jsonObject, "m_initialRarity", 0);
            this.m_pool = (LogicRandomRewardPoolData) LogicDataTables.GetDataById(LogicJSONHelper.GetInt(jsonObject, "m_pPool", 0), LogicDataType.RANDOM_REWARD_POOL);
            this.m_box = (LogicRandomRewardBoxData) LogicDataTables.GetDataById(LogicJSONHelper.GetInt(jsonObject, "m_box", 0), LogicDataType.RANDOM_REWARD_BOX);
            this.m_calendarEventId = LogicJSONHelper.GetInt(jsonObject, "ceid", 0);
            this.m_calendarEventVariantId = LogicJSONHelper.GetInt(jsonObject, "cevid", 0);
            this.m_coi = LogicJSONHelper.GetInt(jsonObject, "coi", 0);
            this.m_overrideAmount = LogicJSONHelper.GetInt(jsonObject, "oa", 0);
            this.m_source = LogicJSONHelper.GetInt(jsonObject, "m_source", 0);
        }

        public LogicJSONObject Save()
        {
            LogicJSONObject jsonObject = new LogicJSONObject();

            jsonObject.Put("m_initialRarity", new LogicJSONNumber(this.m_initialRarity));

            if (this.m_pool != null)
            {
                jsonObject.Put("m_pPool", new LogicJSONNumber(this.m_pool.GetGlobalID()));
            }

            if (this.m_box != null)
            {
                jsonObject.Put("m_box", new LogicJSONNumber(this.m_box.GetGlobalID()));
            }

            jsonObject.Put("ceid", new LogicJSONNumber(this.m_calendarEventId));
            jsonObject.Put("cevid", new LogicJSONNumber(this.m_calendarEventVariantId));
            jsonObject.Put("coi", new LogicJSONNumber(this.m_coi));
            jsonObject.Put("oa", new LogicJSONNumber(this.m_overrideAmount));
            jsonObject.Put("m_source", new LogicJSONNumber(this.m_source));

            return jsonObject;
        }
    }
}
