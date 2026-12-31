namespace Supercell.Magic.Logic.Manager
{
    using Supercell.Magic.Logic.Calendar;
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Titan.Util;

    internal sealed class LogicEventBoostManager
    {
        private readonly LogicLevel m_level;
        private readonly LogicArrayList<LogicCalendarEvent> m_events = new();

        public LogicEventBoostManager(LogicLevel level)
        {
            this.m_level = level;
        }

        public void LoadingFinished()
        {
            if (this.m_level.GetState() == 1)
                this.Refresh();
        }

        public void Tick()
        {
            if (!this.m_level.IsInHomeState())
                return;

            int timestamp = this.m_level.GetGameMode().GetCurrentTime();
            for (int i = 0; i < this.m_events.Size(); i++)
            {
                if (!this.m_events[i].IsActive(timestamp))
                {
                    this.Refresh();
                    return;
                }
            }
        }

        private void Refresh()
        {
            this.m_events.Clear();
            var avatar = this.m_level.GetHomeOwnerAvatar();
            if (avatar == null || !avatar.IsClientAvatar())
                return;

            avatar.ClearEventBoostedObjects();
            this.m_level.GetCalendar().GetActiveCalendarEventsOfType(LogicCalendarEventBoostedObjects.EVENT_TYPE, this.m_events);
            for (int i = 0; i < this.m_events.Size(); i++)
            {
                var objects = ((LogicCalendarEventBoostedObjects) this.m_events[i]).GetBoostedObjects();
                for (int j = 0; j < objects.Size(); j++)
                    avatar.AddEventBoostedObject(objects[j]);
            }
        }
    }
}
