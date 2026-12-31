namespace Supercell.Magic.Logic.Calendar
{
    using Supercell.Magic.Logic.Helper;
    using Supercell.Magic.Titan.Json;
    using Supercell.Magic.Titan.Math;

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

            this.m_requiredWorkerCount = jsonObject.GetJSONNumber("requiredWorkerCount")?.GetIntValue() ?? 0;
            this.m_requiredTownHallLevel = jsonObject.GetJSONNumber("requiredTownHallLevel")?.GetIntValue() ?? 0;
            this.m_temporaryWorkerCount = jsonObject.GetJSONNumber("temporaryWorkerCount")?.GetIntValue() ?? 0;
            this.m_monthCost = jsonObject.GetJSONNumber("monthCost")?.GetIntValue() ?? 0;
            this.m_minCost = jsonObject.GetJSONNumber("minCost")?.GetIntValue() ?? 0;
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

        public override bool HasEventEntry()
        {
            return false;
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

        public int GetCost(int secs)
        {
            return LogicMath.Max((int) ((long) this.m_monthCost * secs / LogicCalendarEventTemporaryWorker.SECONDS_PER_MONTH), this.m_minCost);
        }
    }
}
