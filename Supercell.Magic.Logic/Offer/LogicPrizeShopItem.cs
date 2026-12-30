using Supercell.Magic.Logic.Avatar;
using Supercell.Magic.Logic.Calendar;
using Supercell.Magic.Logic.Data;
using Supercell.Magic.Logic.Helper;
using Supercell.Magic.Logic.Level;
using Supercell.Magic.Titan.Json;
using Supercell.Magic.Titan.Util;

namespace Supercell.Magic.Logic.Offer
{
	/// <summary>v17.360.13 LogicPrizeShopItem: something that the player can buy for league medals.</summary>
	public class LogicPrizeShopItem
	{
		private LogicDeliverable m_deliverable;
		private LogicData m_minLeague;
		private int i_cost;
		private int i_cooldownHours;

		/// <returns>null while the shop is closed</returns>
		public static LogicArrayList<LogicPrizeShopItem> GetAllItems(LogicLevel level)
		{
			// v17.360.13 LogicPrizeShopItem::getAllItems (0x10080331C)
			return ((LogicCalendarEventPrizeShop)level.GetCalendar().GetFirstActiveCalendarEventOfType(LogicCalendarEventPrizeShop.EVENT_TYPE))?.GetItems();
		}

		/// <summary>Fixes what depends on the player, such as an amount that grows with the town hall.</summary>
		public void InitDeliverable(LogicClientAvatar avatar)
		{
			m_deliverable = m_deliverable?.CloneFinal(avatar);
		}

		public LogicDeliverable GetDeliverable()
		{
			return m_deliverable;
		}

		public int GetCost()
		{
			return i_cost;
		}

		public int GetCooldownHours()
		{
			return i_cooldownHours;
		}

		public void ParseJson(LogicJSONObject jsonObject)
		{
			// v17.360.13 LogicPrizeShopItem::parseJson (0x1008034E0)
			LogicJSONObject deliverableObject = jsonObject.GetJSONObject("deliverable");

			m_deliverable = deliverableObject != null ? LogicJSONHelper.GetLogicDeliverable(deliverableObject) : null;
			i_cost = LogicJSONHelper.GetInt(jsonObject, "cost", 0);
			m_minLeague = LogicJSONHelper.GetLogicData(jsonObject, "minLeague", null);
			i_cooldownHours = LogicJSONHelper.GetInt(jsonObject, "cooldownHours", 0);
		}

		public LogicJSONObject CreateJson()
		{
			// v17.360.13 LogicPrizeShopItem::createJson (0x1008033F8)
			LogicJSONObject jsonObject = new LogicJSONObject(2);
			LogicJSONObject deliverableObject = new LogicJSONObject();

			m_deliverable.WriteToJSON(deliverableObject);
			jsonObject.Put("deliverable", deliverableObject);
			jsonObject.Put("cost", new LogicJSONNumber(i_cost));

			if (m_minLeague != null)
			{
				LogicJSONHelper.SetLogicData(jsonObject, "minLeague", m_minLeague);
			}

			if (i_cooldownHours >= 1)
			{
				jsonObject.Put("cooldownHours", new LogicJSONNumber(i_cooldownHours));
			}

			return jsonObject;
		}
	}
}