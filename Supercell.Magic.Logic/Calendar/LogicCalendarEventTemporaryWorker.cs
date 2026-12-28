namespace Supercell.Magic.Logic.Calendar
{
    using Supercell.Magic.Logic.Helper;
    using Supercell.Magic.Titan.Json;
    using Supercell.Magic.Titan.Math;

    /// <summary>v17.360.13 LogicCalendarEventTemporaryWorker: the player can hire goblin builders for single upgrades.</summary>
    public class LogicCalendarEventTemporaryWorker : LogicCalendarEvent
    {
        public const int EVENT_TYPE = 33;

        private const int SECONDS_PER_MONTH = 30 * 86400;

        private int m_requiredWorkerCount;
        private int m_requiredTownHallLevel;
        private int m_temporaryWorkerCount;
        private int m_monthCost;
        private int m_minCost;

        public override void Load(LogicJSONObject jsonObject)
        {
            base.Load(jsonObject);

            this.m_requiredWorkerCount = LogicJSONHelper.GetInt(jsonObject, "requiredWorkerCount", 0);
            this.m_requiredTownHallLevel = LogicJSONHelper.GetInt(jsonObject, "requiredTownHallLevel", 0);
            this.m_temporaryWorkerCount = LogicJSONHelper.GetInt(jsonObject, "temporaryWorkerCount", 0);
            this.m_monthCost = LogicJSONHelper.GetInt(jsonObject, "monthCost", 0);
            this.m_minCost = LogicJSONHelper.GetInt(jsonObject, "minCost", 0);
        }

        public override LogicJSONObject Save()
        {
            LogicJSONObject jsonObject = base.Save();

            jsonObject.Put("requiredWorkerCount", new LogicJSONNumber(this.m_requiredWorkerCount));
            jsonObject.Put("requiredTownHallLevel", new LogicJSONNumber(this.m_requiredTownHallLevel));
            jsonObject.Put("temporaryWorkerCount", new LogicJSONNumber(this.m_temporaryWorkerCount));
            jsonObject.Put("monthCost", new LogicJSONNumber(this.m_monthCost));
            jsonObject.Put("minCost", new LogicJSONNumber(this.m_minCost));

            return jsonObject;
        }

        public override int GetCalendarEventType()
        {
            return LogicCalendarEventTemporaryWorker.EVENT_TYPE;
        }

        public int GetRequiredWorkerCount()
        {
            return this.m_requiredWorkerCount;
        }

        public int GetRequiredTownHallLevel()
        {
            return this.m_requiredTownHallLevel;
        }

        public int GetTemporaryWorkerCount()
        {
            return this.m_temporaryWorkerCount;
        }

        /// <summary>What a goblin builder costs for this many seconds of work.</summary>
        public int GetCost(int secs)
        {
            // v17.360.13 LogicCalendarEventTemporaryWorker::getCost (0x1007E1FD0)
            return LogicMath.Max((int) ((long) this.m_monthCost * secs / LogicCalendarEventTemporaryWorker.SECONDS_PER_MONTH), this.m_minCost);
        }
    }
}
