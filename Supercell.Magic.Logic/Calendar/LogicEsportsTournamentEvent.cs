namespace Supercell.Magic.Logic.Calendar
{
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.Helper;
    using Supercell.Magic.Titan.Json;

    /// <summary>v17.360.13 LogicEsportsTournamentEvent: a tournament with wars that have their own size and times.</summary>
    public class LogicEsportsTournamentEvent : LogicCalendarEvent
    {
        public const int EVENT_TYPE = 24;

        private int m_warSize;
        private int m_preparationLengthMinutes;
        private int m_warLengthMinutes;
        private int m_numAttacks;
        private LogicData m_minParticipatingLeague;

        public override void Load(LogicJSONObject jsonObject)
        {
            base.Load(jsonObject);

            this.m_warSize = LogicJSONHelper.GetInt(jsonObject, "warSize", 0);
            this.m_preparationLengthMinutes = LogicJSONHelper.GetInt(jsonObject, "preparationLengthMinutes", 0);
            this.m_warLengthMinutes = LogicJSONHelper.GetInt(jsonObject, "warLengthMinutes", 0);
            this.m_numAttacks = LogicJSONHelper.GetInt(jsonObject, "numAttacks", 0);
            this.m_minParticipatingLeague = LogicJSONHelper.GetLogicData(jsonObject, "minParticipatingLeague");
        }

        public override LogicJSONObject Save()
        {
            LogicJSONObject jsonObject = base.Save();

            jsonObject.Put("warSize", new LogicJSONNumber(this.m_warSize));
            jsonObject.Put("preparationLengthMinutes", new LogicJSONNumber(this.m_preparationLengthMinutes));
            jsonObject.Put("warLengthMinutes", new LogicJSONNumber(this.m_warLengthMinutes));
            jsonObject.Put("numAttacks", new LogicJSONNumber(this.m_numAttacks));

            if (this.m_minParticipatingLeague != null)
            {
                LogicJSONHelper.SetLogicData(jsonObject, "minParticipatingLeague", this.m_minParticipatingLeague);
            }

            return jsonObject;
        }

        public override int GetCalendarEventType()
        {
            return LogicEsportsTournamentEvent.EVENT_TYPE;
        }

        public override bool SupportsVisibleTime()
        {
            return this.GetSCFile() != null && this.GetImageFile() != null;
        }

        public int GetWarSize()
        {
            return this.m_warSize;
        }
    }
}
