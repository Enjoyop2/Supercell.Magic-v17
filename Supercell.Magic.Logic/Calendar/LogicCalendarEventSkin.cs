namespace Supercell.Magic.Logic.Calendar
{
    using System;
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.Helper;
    using Supercell.Magic.Titan.Json;

    public class LogicCalendarEventSkin : LogicCalendarEvent
    {
        public const int EVENT_TYPE = 16;

        private LogicSkinData m_skin;
        private LogicCalendarFile m_skinPack;
        private LogicCalendarKey m_key;

        public override void Load(LogicJSONObject jsonObject)
        {
            base.Load(jsonObject);

            this.m_skin = LogicJSONHelper.GetDataFromObject(jsonObject, "skin", LogicDataType.SKIN, null) as LogicSkinData;
            this.m_skinPack = this.ParseFile(jsonObject, "skinPack", "scp", null, null, false);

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

            if (this.m_skinPack == null)
            {
                this.RaiseFieldError("skinPack", "Missing skin pack");
            }
            else if (this.m_skinPack.GetPath().EndsWith("_ios.scp", StringComparison.Ordinal) || this.m_skinPack.GetPath().EndsWith("_android.scp", StringComparison.Ordinal))
            {
                this.RaiseFieldError("skinPack", "Incorrect file name for skin pack");
            }
            else
            {
                this.DoFieldAssert(!this.m_skinPack.GetPath().Contains("DEBUG_"), "skinPack", "Cannot use debug skin pack in non-debug environment");
            }

            if (this.m_key != null)
            {
                this.DoFieldAssert(this.m_key.GetNonce().Length != 0, "key", "Missing nonce");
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

            if (this.m_key != null)
            {
                LogicJSONObject keyObject = new LogicJSONObject();
                this.m_key.Save(keyObject);
                jsonObject.Put("key", keyObject);
            }

            return jsonObject;
        }

        public override bool HasEventEntry()
        {
            return false;
        }

        public override bool SupportsVisibleTime()
        {
            return false;
        }

        public override bool IsNeededForReplay()
        {
            return true;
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
