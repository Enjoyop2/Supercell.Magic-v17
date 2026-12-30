using Supercell.Magic.Logic.Data;
using Supercell.Magic.Logic.Helper;
using Supercell.Magic.Titan.Json;

namespace Supercell.Magic.Logic.Calendar
{
	/// <summary>v17.360.13 LogicEnableVillageBackgroundPurchaseEvent: players can buy a scenery with gems.</summary>
	public class LogicEnableVillageBackgroundPurchaseEvent : LogicCalendarEvent
	{
		public const int EVENT_TYPE = 22;

		private LogicVillageBackgroundData m_background;
		private int m_price;

		public override void Load(LogicJSONObject jsonObject)
		{
			base.Load(jsonObject);

			m_background = LogicJSONHelper.GetDataFromObject(jsonObject, "background", LogicDataType.VILLAGE_BACKGROUND, null) as LogicVillageBackgroundData;
			DoFieldAssert(m_background != null, "background", "Background must be set");
			m_price = LogicJSONHelper.GetInt(jsonObject, "price");
			DoFieldAssert(m_price > 0, "price", "Price must be greater than 0");

			if (m_background != null)
			{
				DoFieldAssert(m_background.IsPlayerBackground(), "background", "Cannot sell NPC backgrounds");
			}
		}

		public override LogicJSONObject Save()
		{
			LogicJSONObject jsonObject = base.Save();
			LogicJSONHelper.SetLogicData(jsonObject, "background", m_background);
			jsonObject.Put("price", new LogicJSONNumber(m_price));
			return jsonObject;
		}

		public override int GetCalendarEventType()
		{
			return LogicEnableVillageBackgroundPurchaseEvent.EVENT_TYPE;
		}

		public LogicVillageBackgroundData GetBackground()
		{
			return m_background;
		}

		public int GetPrice()
		{
			return m_price;
		}
	}
}