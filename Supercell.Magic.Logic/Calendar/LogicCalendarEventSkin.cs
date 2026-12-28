namespace Supercell.Magic.Logic.Calendar
{
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.Helper;
    using Supercell.Magic.Titan.Json;

    /// <summary>v17.360.13 LogicCalendarEventSkin: the files of a skin that comes with an event.</summary>
    public class LogicCalendarEventSkin : LogicCalendarEvent
    {
        public const int EVENT_TYPE = 16;

        private LogicSkinData m_skin;
        private LogicCalendarFile m_skinPack;
        private LogicCalendarFile m_fallbackSkinPackIos;
        private LogicCalendarFile m_fallbackSkinPackAndroid;
        private LogicCalendarKey m_key;

        public override void Load(LogicJSONObject jsonObject)
        {
            base.Load(jsonObject);

            this.m_skin = LogicJSONHelper.GetDataFromObject(jsonObject, "skin", LogicDataType.SKIN, null) as LogicSkinData;
            this.m_skinPack = this.ParseFile(jsonObject, "skinPack", "scp", null);
            this.m_fallbackSkinPackIos = this.ParseFile(jsonObject, "fallbackSkinPackIos", "scp", null);
            this.m_fallbackSkinPackAndroid = this.ParseFile(jsonObject, "fallbackSkinPackAndroid", "scp", null);

            LogicJSONObject keyObject = jsonObject.GetJSONObject("key");
            this.m_key = keyObject != null ? LogicCalendarKey.Create(keyObject) : null;

            if (this.m_skin == null)
            {
                this.RaiseFieldError("skin", "Missing skin object");
            }
            else
            {
                this.DoFieldAssert(this.m_skin.IsEnableByCalendar(), "skin", "Selected skin is not enabled by calendar!");
            }
        }

        public override LogicJSONObject Save()
        {
            LogicJSONObject jsonObject = base.Save();

            if (this.m_skin != null)
            {
                LogicJSONHelper.SetLogicData(jsonObject, "skin", this.m_skin);
            }

            LogicCalendarEvent.SaveFile(jsonObject, "skinPack", this.m_skinPack);
            LogicCalendarEvent.SaveFile(jsonObject, "fallbackSkinPackIos", this.m_fallbackSkinPackIos);
            LogicCalendarEvent.SaveFile(jsonObject, "fallbackSkinPackAndroid", this.m_fallbackSkinPackAndroid);

            if (this.m_key != null)
            {
                LogicJSONObject keyObject = new LogicJSONObject();
                this.m_key.Save(keyObject);
                jsonObject.Put("key", keyObject);
            }

            return jsonObject;
        }

        public override int GetCalendarEventType()
        {
            return LogicCalendarEventSkin.EVENT_TYPE;
        }

        public LogicSkinData GetSkin()
        {
            return this.m_skin;
        }
    }
}
