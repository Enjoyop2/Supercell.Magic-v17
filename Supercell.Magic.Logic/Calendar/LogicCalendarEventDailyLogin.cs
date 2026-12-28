namespace Supercell.Magic.Logic.Calendar
{
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.Helper;
    using Supercell.Magic.Logic.Util;
    using Supercell.Magic.Titan.Debug;
    using Supercell.Magic.Titan.Json;
    using Supercell.Magic.Titan.Util;

    /// <summary>v17.360.13 LogicCalendarEventDailyLogin: one reward for each of seven days.</summary>
    public class LogicCalendarEventDailyLogin : LogicCalendarEvent
    {
        public const int EVENT_TYPE = 32;

        private readonly LogicArrayList<LogicDataSlot> m_dailyRewards = new LogicArrayList<LogicDataSlot>();

        private int m_minHoursToCollect = -1;
        private int m_maxHoursToCollect = -1;
        private int m_priority = -1;
        private bool m_reengagement;

        public override void Load(LogicJSONObject jsonObject)
        {
            base.Load(jsonObject);

            this.m_minHoursToCollect = LogicJSONHelper.GetInt(jsonObject, "MinHoursToCollect", 0);
            this.m_maxHoursToCollect = LogicJSONHelper.GetInt(jsonObject, "MaxHoursToCollect", 0);
            this.m_priority = LogicJSONHelper.GetInt(jsonObject, "Priority", 0);
            this.m_reengagement = LogicJSONHelper.GetBool(jsonObject, "reengagement");

            LogicJSONArray dailyRewardArray = jsonObject.GetJSONArray("dailyRewards");

            if (dailyRewardArray == null)
            {
                Debugger.Error("JSON key 'dailyRewards' not found (for LogicCalendarEventDailyLogin)!");
            }

            if (dailyRewardArray.Size() != 7)
            {
                Debugger.Error("'dailyRewards' reward count not 7. Only 7 supported for now (for LogicCalendarEventDailyLogin)!");
            }

            for (int i = 0; i < dailyRewardArray.Size(); i++)
            {
                LogicJSONObject dailyRewardObject = dailyRewardArray.GetJSONObject(i);
                LogicData data = LogicJSONHelper.GetLogicData(dailyRewardObject, "reward", null);

                if (data == null)
                {
                    Debugger.Error("reward data null in LogicCalendarEventDailyLogin!");
                }

                int amount = LogicJSONHelper.GetInt(dailyRewardObject, "amount", 0);

                if (RewardHelper.IsSupportedRewardType(new Reward(data, amount)))
                {
                    this.m_dailyRewards.Add(new LogicDataSlot(data, amount));
                }
                else
                {
                    Debugger.Warning(string.Format("unsupported reward type {0} in LogicCalendarEventDailyLogin!", data.GetName()));
                }
            }
        }

        public override LogicJSONObject Save()
        {
            LogicJSONObject jsonObject = base.Save();

            jsonObject.Put("MinHoursToCollect", new LogicJSONNumber(this.m_minHoursToCollect));
            jsonObject.Put("MaxHoursToCollect", new LogicJSONNumber(this.m_maxHoursToCollect));
            jsonObject.Put("Priority", new LogicJSONNumber(this.m_priority));
            jsonObject.Put("reengagement", new LogicJSONBoolean(this.m_reengagement));

            LogicJSONArray dailyRewardArray = new LogicJSONArray(this.m_dailyRewards.Size());

            for (int i = 0; i < this.m_dailyRewards.Size(); i++)
            {
                LogicJSONObject dailyRewardObject = new LogicJSONObject();

                LogicJSONHelper.SetLogicData(dailyRewardObject, "reward", this.m_dailyRewards[i].GetData());
                dailyRewardObject.Put("amount", new LogicJSONNumber(this.m_dailyRewards[i].GetCount()));
                dailyRewardArray.Add(dailyRewardObject);
            }

            jsonObject.Put("dailyRewards", dailyRewardArray);

            return jsonObject;
        }

        public override int GetCalendarEventType()
        {
            return LogicCalendarEventDailyLogin.EVENT_TYPE;
        }

        public LogicArrayList<LogicDataSlot> GetDailyRewards()
        {
            return this.m_dailyRewards;
        }

        public int GetMinHoursToCollect()
        {
            return this.m_minHoursToCollect;
        }

        public int GetMaxHoursToCollect()
        {
            return this.m_maxHoursToCollect;
        }

        public int GetPriority()
        {
            return this.m_priority;
        }

        /// <summary>Only for players who come back after a long time.</summary>
        public bool IsReengagement()
        {
            return this.m_reengagement;
        }
    }
}
