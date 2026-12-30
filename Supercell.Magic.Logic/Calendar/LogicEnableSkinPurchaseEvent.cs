using Supercell.Magic.Logic.Data;
using Supercell.Magic.Logic.Helper;
using Supercell.Magic.Titan.Json;
using Supercell.Magic.Titan.Util;

namespace Supercell.Magic.Logic.Calendar
{
	/// <summary>v17.360.13 LogicEnableSkinPurchaseEvent: players can buy a skin with gems.</summary>
	public class LogicEnableSkinPurchaseEvent : LogicCalendarEvent
	{
		public const int EVENT_TYPE = 21;

		private LogicSkinData m_skin;
		private int i_price;

		public override void Load(LogicJSONObject jsonObject)
		{
			base.Load(jsonObject);

			m_skin = LogicJSONHelper.GetDataFromObject(jsonObject, "skin", LogicDataType.SKIN, null) as LogicSkinData;
			DoFieldAssert(m_skin != null, "skin", "Skin must be set");
			DoFieldAssert(m_skin != null && !m_skin.IsDefaultSkin(), "skin", "Skin must not be a default skin");
			i_price = LogicJSONHelper.GetInt(jsonObject, "price");
			DoFieldAssert(i_price > 0, "price", "Price must be greater than 0");
		}

		public override LogicJSONObject Save()
		{
			LogicJSONObject jsonObject = base.Save();
			LogicJSONHelper.SetLogicData(jsonObject, "skin", m_skin);
			jsonObject.Put("price", new LogicJSONNumber(i_price));
			return jsonObject;
		}

		public override int GetCalendarEventType()
		{
			return LogicEnableSkinPurchaseEvent.EVENT_TYPE;
		}

		public LogicSkinData GetSkin()
		{
			return m_skin;
		}

		public int GetPrice()
		{
			return i_price;
		}

		public static LogicEnableSkinPurchaseEvent FindEventForSkin(LogicCalendar calendar, LogicSkinData data)
		{
			LogicArrayList<LogicCalendarEvent> events = calendar.GetActiveCalendarEvents();

			for (int i = 0; i < events.Size(); i++)
			{
				if (events[i] is LogicEnableSkinPurchaseEvent purchaseEvent && purchaseEvent.m_skin == data)
				{
					return purchaseEvent;
				}
			}

			return null;
		}
	}
}