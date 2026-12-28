namespace Supercell.Magic.Logic.Calendar
{
    using Supercell.Magic.Titan.Json;
    using Supercell.Magic.Titan.Util;

    /// <summary>v17.360.13 LogicCalendarEventReengagementHub: the items that the welcome back window shows.</summary>
    public class LogicCalendarEventReengagementHub : LogicCalendarEvent
    {
        public const int EVENT_TYPE = 40;

        private readonly LogicArrayList<string> m_reengagementHubItems = new LogicArrayList<string>();

        public override void Load(LogicJSONObject jsonObject)
        {
            base.Load(jsonObject);

            this.m_reengagementHubItems.Clear();

            LogicJSONArray itemArray = jsonObject.GetJSONArray("reengagementHubItems");

            for (int i = 0; itemArray != null && i < itemArray.Size(); i++)
            {
                this.m_reengagementHubItems.Add((itemArray.Get(i) as LogicJSONString)?.GetStringValue() ?? string.Empty);
            }
        }

        public override LogicJSONObject Save()
        {
            LogicJSONObject jsonObject = base.Save();

            if (this.m_reengagementHubItems.Size() > 0)
            {
                LogicJSONArray itemArray = new LogicJSONArray(this.m_reengagementHubItems.Size());

                for (int i = 0; i < this.m_reengagementHubItems.Size(); i++)
                {
                    itemArray.Add(new LogicJSONString(this.m_reengagementHubItems[i]));
                }

                jsonObject.Put("reengagementHubItems", itemArray);
            }

            return jsonObject;
        }

        public override int GetCalendarEventType()
        {
            return LogicCalendarEventReengagementHub.EVENT_TYPE;
        }
    }
}
