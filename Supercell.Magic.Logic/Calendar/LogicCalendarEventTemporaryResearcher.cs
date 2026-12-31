namespace Supercell.Magic.Logic.Calendar
{
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Logic.Helper;
    using Supercell.Magic.Logic.Util;
    using Supercell.Magic.Titan.Json;
    using Supercell.Magic.Titan.Math;

    public class LogicCalendarEventTemporaryResearcher : LogicCalendarEvent
    {
        public const int EVENT_TYPE = 34;

        private const int SECONDS_PER_MONTH = 30 * 86400;

        private int m_requiredTownHallLevel;
        private int m_monthCost;
        private int m_minCost;

        public override void Load(LogicJSONObject jsonObject)
        {
            base.Load(jsonObject);

            this.m_requiredTownHallLevel = jsonObject.GetJSONNumber("requiredTownHallLevel")?.GetIntValue() ?? 0;
            this.m_monthCost = jsonObject.GetJSONNumber("monthCost")?.GetIntValue() ?? 0;
            this.m_minCost = jsonObject.GetJSONNumber("minCost")?.GetIntValue() ?? 0;
        }

        public override LogicJSONObject Save()
        {
            LogicJSONObject jsonObject = base.Save();

            jsonObject.Put("requiredTownHallLevel", new LogicJSONNumber(this.m_requiredTownHallLevel));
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
            return LogicCalendarEventTemporaryResearcher.EVENT_TYPE;
        }

        public int GetRequiredTownHallLevel() => this.m_requiredTownHallLevel;

        public int GetCost(LogicCombatItemData data, LogicLevel level, int costType)
        {
            int seconds = data.GetUpgradeTime(level.GetHomeOwnerAvatar().GetUnitUpgradeLevel(data), level);

            // A book finishes the research at once.
            if (costType == 2 && LogicGamePlayUtil.GetUpgradeBoosterIfHasEnough(data, level.GetPlayerAvatar(), 1) != null)
            {
                seconds = 0;
            }

            return LogicMath.Max((int) ((long) this.m_monthCost * seconds / SECONDS_PER_MONTH), this.m_minCost);
        }
    }
}
