namespace Supercell.Magic.Logic.Calendar
{
    using Supercell.Magic.Logic.Avatar;
    using Supercell.Magic.Logic.Helper;
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Titan.Json;

    /// <summary>v17.360.13 LogicCalendarEventEnableHeroes: heroes can fight while a builder upgrades them.</summary>
    public class LogicCalendarEventEnableHeroes : LogicCalendarEvent
    {
        public const int EVENT_TYPE = 42;

        private int m_notificationFrequencySeconds;

        public override void Load(LogicJSONObject jsonObject)
        {
            base.Load(jsonObject);
            this.m_notificationFrequencySeconds = LogicJSONHelper.GetInt(jsonObject, "notificationFrequencySeconds", 0);
        }

        public override LogicJSONObject Save()
        {
            LogicJSONObject jsonObject = base.Save();
            jsonObject.Put("notificationFrequencySeconds", new LogicJSONNumber(this.m_notificationFrequencySeconds));
            return jsonObject;
        }

        public override bool IsNeededForReplay()
        {
            return true;
        }

        public override int GetCalendarEventType()
        {
            return LogicCalendarEventEnableHeroes.EVENT_TYPE;
        }

        public override void EventStarted(LogicAvatar homeOwnerAvatar, LogicLevel level)
        {
            base.EventStarted(homeOwnerAvatar, level);

            if (level.GetState() == 1)
            {
                level.RefreshEnableHeroesWhileUpgradingFlag();
                level.RefreshHeroStates();
            }
        }
    }
}
