using Supercell.Magic.Logic.Data;
using Supercell.Magic.Logic.Helper;
using Supercell.Magic.Titan.Json;

namespace Supercell.Magic.Logic.Calendar
{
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

			m_skin = LogicJSONHelper.GetDataFromObject(jsonObject, "skin", LogicDataType.SKIN, null) as LogicSkinData;
			m_skinPack = ParseFile(jsonObject, "skinPack", "scp", null);
			m_fallbackSkinPackIos = ParseFile(jsonObject, "fallbackSkinPackIos", "scp", null);
			m_fallbackSkinPackAndroid = ParseFile(jsonObject, "fallbackSkinPackAndroid", "scp", null);

			LogicJSONObject keyObject = jsonObject.GetJSONObject("key");
			m_key = keyObject != null ? LogicCalendarKey.Create(keyObject) : null;

			if (m_skin == null)
			{
				RaiseFieldError("skin", "Missing skin object");
			}
			else
			{
				DoFieldAssert(m_skin.IsEnableByCalendar(), "skin", "Selected skin is not enabled by calendar!");
			}
		}

		public override LogicJSONObject Save()
		{
			LogicJSONObject jsonObject = base.Save();

			if (m_skin != null)
			{
				LogicJSONHelper.SetLogicData(jsonObject, "skin", m_skin);
			}

			LogicCalendarEvent.SaveFile(jsonObject, "skinPack", m_skinPack);
			LogicCalendarEvent.SaveFile(jsonObject, "fallbackSkinPackIos", m_fallbackSkinPackIos);
			LogicCalendarEvent.SaveFile(jsonObject, "fallbackSkinPackAndroid", m_fallbackSkinPackAndroid);

			if (m_key != null)
			{
				LogicJSONObject keyObject = new LogicJSONObject();
				m_key.Save(keyObject);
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
			return m_skin;
		}
	}
}