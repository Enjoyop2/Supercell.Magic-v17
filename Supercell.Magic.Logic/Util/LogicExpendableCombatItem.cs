namespace Supercell.Magic.Logic.Util
{
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.Helper;
    using Supercell.Magic.Titan.Json;
    using Supercell.Magic.Titan.Math;

    public sealed class LogicExpendableCombatItem
    {
        private readonly int m_expendableGlobalId;
        private int m_count;
        private int m_expiresAt;
        private readonly int m_matchTypeMask;

        public LogicExpendableCombatItem(int id, int count, int expiresAt, int mask)
        {
            this.m_expendableGlobalId = id;
            this.m_count = count;
            this.m_expiresAt = expiresAt;
            this.m_matchTypeMask = mask;
        }

        public int GetExpendableGlobalId() => this.m_expendableGlobalId;
        public int GetCount() => this.m_count;
        public void SetCount(int count) => this.m_count = LogicMath.Max(0, count);
        public int GetExpiresAt() => this.m_expiresAt;
        public void SetExpiresAt(int time) => this.m_expiresAt = time;
        public int GetMatchTypeMask() => this.m_matchTypeMask;
        public LogicExpendableCombatItemData GetData() =>
            (LogicExpendableCombatItemData) LogicDataTables.GetDataById(this.m_expendableGlobalId, LogicDataType.EXPENDABLE_COMBAT_ITEM);

        public bool IsAllowed(int matchType) => (uint) matchType < 16 && (this.m_matchTypeMask & (1 << matchType)) != 0;

        public static LogicExpendableCombatItem Load(LogicJSONObject json)
        {
            return new LogicExpendableCombatItem(LogicJSONHelper.GetInt(json, "m_expendableGlobalId", 0),
                LogicMath.Max(0, LogicJSONHelper.GetInt(json, "m_count", 0)), LogicJSONHelper.GetInt(json, "m_expiresAt", 0),
                LogicJSONHelper.GetInt(json, "m_matchTypeMask", 0));
        }

        public LogicJSONObject Save()
        {
            LogicJSONObject json = new LogicJSONObject();
            LogicJSONHelper.SetInt(json, "m_expendableGlobalId", this.m_expendableGlobalId);
            LogicJSONHelper.SetInt(json, "m_count", this.m_count);
            LogicJSONHelper.SetInt(json, "m_expiresAt", this.m_expiresAt);
            LogicJSONHelper.SetInt(json, "m_matchTypeMask", this.m_matchTypeMask);
            return json;
        }
    }
}
