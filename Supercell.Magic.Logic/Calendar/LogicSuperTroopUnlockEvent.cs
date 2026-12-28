namespace Supercell.Magic.Logic.Calendar
{
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.Helper;
    using Supercell.Magic.Titan.Json;
    using Supercell.Magic.Titan.Util;

    /// <summary>v17.360.13 LogicSuperTroopUnlockEvent: super licences that players can only buy while it runs.</summary>
    public class LogicSuperTroopUnlockEvent : LogicCalendarEvent
    {
        public const int EVENT_TYPE = 20;

        private readonly LogicArrayList<LogicData> m_unlocks = new LogicArrayList<LogicData>();

        public override void Load(LogicJSONObject jsonObject)
        {
            base.Load(jsonObject);

            LogicJSONArray unlockArray = jsonObject.GetJSONArray("unlocks");

            for (int i = 0; i < unlockArray.Size(); i++)
            {
                LogicData data = LogicJSONHelper.GetDataFromArray(unlockArray, i);

                this.AddEnabledData(data);
                this.m_unlocks.Add(data);
            }
        }

        public override LogicJSONObject Save()
        {
            LogicJSONObject jsonObject = base.Save();
            LogicJSONArray unlockArray = new LogicJSONArray(this.m_unlocks.Size());

            for (int i = 0; i < this.m_unlocks.Size(); i++)
            {
                LogicJSONHelper.AddDataToArray(unlockArray, this.m_unlocks[i]);
            }

            jsonObject.Put("unlocks", unlockArray);
            return jsonObject;
        }

        public override int GetCalendarEventType()
        {
            return LogicSuperTroopUnlockEvent.EVENT_TYPE;
        }

        public override bool SupportsVisibleTime()
        {
            return this.GetSCFile() != null && this.GetImageFile() != null;
        }
    }
}
