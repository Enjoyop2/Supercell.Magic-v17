namespace Supercell.Magic.Logic.Util
{
    using Supercell.Magic.Logic.Helper;
    using Supercell.Magic.Titan.Json;

    public sealed class LogicExpendableRefreshCursor
    {
        private readonly int m_eventId;
        private readonly int m_expendableGlobalId;
        private readonly int m_lastApplied;
        private readonly int m_eventEnd;

        public LogicExpendableRefreshCursor(LogicJSONObject row)
        {
            this.m_eventId = LogicJSONHelper.GetInt(row, "m_eventId", 0);
            this.m_expendableGlobalId = LogicJSONHelper.GetInt(row, "m_expendableGlobalId", 0);
            this.m_lastApplied = LogicJSONHelper.GetInt(row, "m_lastApplied", 0);
            this.m_eventEnd = LogicJSONHelper.GetInt(row, "m_eventEnd", 0);
        }

        public int GetEventId() => this.m_eventId;
        public int GetExpendableGlobalId() => this.m_expendableGlobalId;
        public int GetLastApplied() => this.m_lastApplied;
        public int GetEventEnd() => this.m_eventEnd;

        public LogicJSONObject Save()
        {
            var row = new LogicJSONObject();
            row.Put("m_eventId", new LogicJSONNumber(this.m_eventId));
            row.Put("m_expendableGlobalId", new LogicJSONNumber(this.m_expendableGlobalId));
            row.Put("m_lastApplied", new LogicJSONNumber(this.m_lastApplied));
            row.Put("m_eventEnd", new LogicJSONNumber(this.m_eventEnd));
            return row;
        }
    }
}
