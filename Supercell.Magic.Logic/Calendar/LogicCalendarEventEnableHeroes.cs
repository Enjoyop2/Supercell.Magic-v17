namespace Supercell.Magic.Logic.Calendar
{
    using Supercell.Magic.Logic.Avatar;
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.Helper;
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Titan.Json;
    using Supercell.Magic.Titan.Util;

    public class LogicCalendarEventEnableHeroes : LogicCalendarEvent
    {
        public const int EVENT_TYPE = 42;

        private int m_notificationFrequencySeconds;
        private bool m_enableAllHeros;

        private readonly LogicArrayList<LogicData> m_enabledHeros = new LogicArrayList<LogicData>();

        public override void Load(LogicJSONObject jsonObject)
        {
            base.Load(jsonObject);
            this.m_notificationFrequencySeconds = jsonObject.GetJSONNumber("notificationFrequencySeconds")?.GetIntValue() ?? 0;
            this.m_enableAllHeros = LogicJSONHelper.GetBool(jsonObject, "enableAllHeros");
            this.m_enabledHeros.Clear();

            LogicJSONArray heroArray = jsonObject.GetJSONArray("enabledHeros");

            for (int i = 0; heroArray != null && i < heroArray.Size(); i++)
            {
                this.m_enabledHeros.Add(LogicJSONHelper.GetDataFromArray(heroArray, i));
            }
        }

        public override LogicJSONObject Save()
        {
            LogicJSONObject jsonObject = base.Save();
            jsonObject.Put("notificationFrequencySeconds", new LogicJSONNumber(this.m_notificationFrequencySeconds));
            jsonObject.Put("enableAllHeros", new LogicJSONBoolean(this.m_enableAllHeros));

            if (this.m_enabledHeros.Size() >= 1)
            {
                LogicJSONArray heroArray = new LogicJSONArray(this.m_enabledHeros.Size());

                for (int i = 0; i < this.m_enabledHeros.Size(); i++)
                {
                    LogicJSONHelper.AddDataToArray(heroArray, this.m_enabledHeros[i]);
                }

                jsonObject.Put("enabledHeros", heroArray);
            }

            return jsonObject;
        }

        public bool IsEnableAllHeros()
        {
            return this.m_enableAllHeros;
        }

        public LogicArrayList<LogicData> GetEnabledHeros()
        {
            return this.m_enabledHeros;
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
