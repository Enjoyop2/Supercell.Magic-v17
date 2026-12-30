using System.Collections.Generic;

using Supercell.Magic.Logic.Avatar;
using Supercell.Magic.Logic.Calendar;
using Supercell.Magic.Logic.Data;
using Supercell.Magic.Logic.Helper;
using Supercell.Magic.Logic.Level;
using Supercell.Magic.Logic.Util;
using Supercell.Magic.Titan.Debug;
using Supercell.Magic.Titan.Json;
using Supercell.Magic.Titan.Math;

namespace Supercell.Magic.Logic.Manager
{
	/// <summary>v17.360.13 LogicTraderManager: what the player bought from the trader, by offer.</summary>
	public class LogicTraderManager
	{
		private const int SOURCE_CAPITAL_REWARD = 7;
		private const int SOURCE_DIAMONDS = 20;
		private const int SOURCE_FREE_DIAMONDS = 21;

		private readonly LogicLevel m_level;
		private LogicCalendarEventTraderOffer m_event;

		private int i_eventId;
		private bool b_seen;
		private long m_hash;

		private readonly Dictionary<int, int> m_purchased = new Dictionary<int, int>();
		private readonly Dictionary<int, int> m_purchasedEvent = new Dictionary<int, int>();
		private readonly Dictionary<int, int> m_purchasedEventFreeItems = new Dictionary<int, int>();
		private readonly Dictionary<int, int> m_purchasedSpecialEvent = new Dictionary<int, int>();

		public LogicTraderManager(LogicLevel level)
		{
			m_level = level;
		}

		public void LoadingFinished()
		{
			// v17.360.13 LogicTraderManager::loadingFinished (0x100E40F38)
			if (m_level.GetState() != 1)
			{
				return;
			}

			if (m_event != null && m_level.GetGameMode().GetCurrentTime() > m_event.GetEndTime())
			{
				EventChanged();
			}
			else if (i_eventId == 0)
			{
				CheckChronosEvent();
			}

			if (i_eventId >= 1 && m_event == null)
			{
				m_event = m_level.GetCalendar().GetCalendarEventById(i_eventId) as LogicCalendarEventTraderOffer;

				if (m_event != null)
				{
					m_event.SetActiveFreeItemMask(m_hash);
				}
				else
				{
					i_eventId = 0;
				}
			}
		}

		private void CheckChronosEvent()
		{
			// v17.360.13 LogicTraderManager::checkChronosEvent (0x100E41014)
			if (i_eventId != 0 || m_event != null)
			{
				return;
			}

			LogicCalendarEventTraderOffer calendarEvent =
				(LogicCalendarEventTraderOffer)m_level.GetCalendar().GetFirstActiveCalendarEventOfType(LogicCalendarEventTraderOffer.EVENT_TYPE);

			if (calendarEvent != null && (!calendarEvent.IsPersonallyTargeted() || m_level.GetShopPersonalisation()))
			{
				m_event = calendarEvent;
				i_eventId = calendarEvent.GetId();
				m_purchasedEvent.Clear();
				m_purchasedEventFreeItems.Clear();
				b_seen = false;
				m_hash = 0;
			}
		}

		private void EventChanged()
		{
			// v17.360.13 LogicTraderManager::eventChanged (0x100E42668)
			i_eventId = 0;
			m_event = null;
			m_hash = 0;
			CheckChronosEvent();
			m_purchased.Clear();
			m_purchasedEvent.Clear();
			m_purchasedEventFreeItems.Clear();
		}

		public void Tick()
		{
			// v17.360.13 LogicTraderManager::tick (0x100E42524)
			if (m_level.GetState() != 1)
			{
				return;
			}

			if (m_event == null)
			{
				CheckChronosEvent();
			}
			else if (m_event.IsPersonallyTargeted() && !m_level.GetShopPersonalisation())
			{
				m_event = null;
				i_eventId = 0;
				b_seen = true;
			}
			else if (m_level.GetGameMode().GetCurrentTime() > m_event.GetEndTime())
			{
				EventChanged();
			}

			if (m_event != null && m_event.UpdateActiveFreeItems(LogicMath.Max(m_level.GetGameMode().GetCurrentTime() - m_event.GetStartTime(), 0) / 60))
			{
				b_seen = false;
				m_hash = m_event.GetActiveFreeItemMask();
			}
		}

		public bool IsTraderAvailable()
		{
			LogicGlobals globals = LogicDataTables.GetGlobals();
			return globals.IsTraderEnabled() && m_level.GetState() == 1 && m_level.GetTownHallLevel(0) >= globals.GetMinTownHallLevelForTrader();
		}

		public bool IsTraderGemOffersAvailable()
		{
			LogicGlobals globals = LogicDataTables.GetGlobals();
			return globals.IsTraderEnabled() && m_level.GetState() == 1 && m_level.GetTownHallLevel(0) >= globals.GetMinTownHallLevelForTraderGemOffers();
		}

		public int GetSecondsToCycleChange()
		{
			return m_event == null ? 0 : LogicMath.Max(0, m_event.GetEndTime() - m_level.GetGameMode().GetCurrentTime());
		}

		public int GetTimeLeftForItem(int index)
		{
			if (m_event == null || m_event.GetFreeItemIndex(index) == -1)
				return -1;

			int end = m_event.GetFreeItemEndTime(index);
			int now = m_level.GetGameMode().GetCurrentTime();
			return end < now ? -1 : end - now;
		}

		public bool HasSeenCurrentCycle()
		{
			return b_seen || m_event == null;
		}

		public void SetSeenCurrentCycle()
		{
			b_seen = true;
		}

		public ILogicTraderCycle GetCurrentCycle()
		{
			return m_event;
		}

		public int GetBoughtItemCount(int index)
		{
			// v17.360.13 LogicTraderManager::getBoughtItemCount (0x100E41240)
			if (m_event == null)
			{
				return 0;
			}

			int freeItemIndex = m_event.GetFreeItemIndex(index);

			if (freeItemIndex != -1)
			{
				return m_purchasedEventFreeItems.GetValueOrDefault(freeItemIndex);
			}

			return (i_eventId != 0 ? m_purchasedEvent : m_purchased).GetValueOrDefault(index);
		}

		public int GetBoughtSpecialItemCount(int index)
		{
			return m_purchasedSpecialEvent.GetValueOrDefault(index);
		}

		public void BoughtSpecialItem(int index)
		{
			m_purchasedSpecialEvent[index] = GetBoughtSpecialItemCount(index) + 1;
		}

		public bool CanBuyItem(int index)
		{
			return GetItemPurchaseStatus(index) == 0;
		}

		/// <returns>0 when the player can buy it, 1 when it is sold out, 2 when it is not for sale, 3 when it is too expensive and 4 when there is no room for it</returns>
		public int GetItemPurchaseStatus(int index)
		{
			// v17.360.13 LogicTraderManager::getItemPurchaseStatus (0x100E4186C)
			if (!IsTraderAvailable() || index < 0 || m_event == null || m_event.GetItemCount() <= index)
			{
				return 2;
			}

			LogicData data = m_event.GetItem(index);
			int count = m_event.GetItemCount(index);
			int boughtCount = GetBoughtItemCount(index);
			int cost = m_event.GetItemCost(index, boughtCount);
			bool costsDiamonds = index < m_event.GetSectionStartingIndex(2);

			if (costsDiamonds && !IsTraderGemOffersAvailable())
			{
				return 2;
			}

			LogicClientAvatar playerAvatar = m_level.GetPlayerAvatar();

			if (boughtCount >= m_event.GetItemTotalAvailableBuys(index) && (!(data is LogicCharacterItemData itemData) || playerAvatar.IsCharacterItemClaimed(itemData)))
			{
				return 1;
			}

			switch (data)
			{
				case LogicBoosterData boosterData:
					if (playerAvatar.GetBoosterCount(boosterData) + count > boosterData.GetMaxItems())
					{
						return 4;
					}

					break;
				case LogicResourceData resourceData:
					int room = playerAvatar.GetUnusedResourceCap(resourceData);

					if (!resourceData.IsUncapped() && (cost >= 1 && room < count || cost == 0 && room == 0))
					{
						return 4;
					}

					break;
				case LogicBuildingPartData buildingPartData:
					if (playerAvatar.IsBuildingPartOwned(buildingPartData))
					{
						return 4;
					}

					break;
				case LogicDecoData decoData:
					if (count > decoData.GetMaxCount() - m_level.GetPurchasedDecoCountPerData(decoData, decoData.GetVillageType()))
					{
						return 4;
					}

					break;
				case LogicCharacterItemData characterItemData:
					if (!characterItemData.IsClaimable() || playerAvatar.IsCharacterItemClaimed(characterItemData))
					{
						return 4;
					}

					break;
				case LogicSkinData skinData:
					if (m_level.HasSkin(skinData))
					{
						return 4;
					}

					break;
				case LogicVillageBackgroundData backgroundData:
					if (m_level.HasVillageBackground(backgroundData, false))
					{
						return 4;
					}

					break;
			}

			return costsDiamonds
				? playerAvatar.HasEnoughDiamonds(cost, false, m_level) ? 0 : 3
				: playerAvatar.HasEnoughResources(LogicDataTables.GetCapitalRewardData(), cost, false, null, false) ? 0 : 3;
		}

		public bool BuyItem(int index)
		{
			// v17.360.13 LogicTraderManager::buyItem (0x100E41C38)
			if (m_event == null || GetItemPurchaseStatus(index) != 0)
			{
				return false;
			}

			LogicData data = m_event.GetItem(index);
			int count = m_event.GetItemCount(index);
			int cost = m_event.GetItemCost(index, GetBoughtItemCount(index));
			int freeItemIndex = m_event.GetFreeItemIndex(index);
			LogicClientAvatar playerAvatar = m_level.GetPlayerAvatar();

			if (index < m_event.GetSectionStartingIndex(2))
			{
				int source = playerAvatar.GetDiamonds() - playerAvatar.GetFreeDiamonds() < cost ? LogicTraderManager.SOURCE_DIAMONDS : LogicTraderManager.SOURCE_FREE_DIAMONDS;

				playerAvatar.UseDiamonds(cost);
				playerAvatar.GetChangeListener().DiamondPurchaseMade(20, data.GetGlobalID(), count, cost, m_level.GetVillageType());
				LogicTraderManager.GiveGoodsForItem(m_level, data, count, source, LogicDataTables.GetDiamondsData(), cost);
			}
			else
			{
				playerAvatar.CommodityCountChangeHelper(0, LogicDataTables.GetCapitalRewardData(), -cost);
				LogicTraderManager.GiveGoodsForItem(m_level, data, count, LogicTraderManager.SOURCE_CAPITAL_REWARD, LogicDataTables.GetCapitalRewardData(), cost);
			}

			if (freeItemIndex != -1)
			{
				m_purchasedEventFreeItems[freeItemIndex] = m_purchasedEventFreeItems.GetValueOrDefault(freeItemIndex) + 1;
			}
			else
			{
				Dictionary<int, int> purchased = i_eventId != 0 ? m_purchasedEvent : m_purchased;
				purchased[index] = purchased.GetValueOrDefault(index) + 1;
			}

			m_level.GetGameListener().PurchasedTraderOffer(m_event, index);
			return true;
		}

		public static void GiveGoodsForItem(LogicLevel level, LogicData data, int count, int source, LogicResourceData costResourceData, int cost)
		{
			// v17.360.13 LogicTraderManager::giveGoodsForItem (0x100E421EC)
			LogicClientAvatar playerAvatar = level.GetPlayerAvatar();

			switch (data)
			{
				case LogicBoosterData boosterData:
					playerAvatar.CommodityCountChangeHelper(0, boosterData, count);
					playerAvatar.GetChangeListener().Slot856(boosterData, source, count, playerAvatar.GetBoosterCount(boosterData), costResourceData, cost);
					break;
				case LogicResourceData resourceData:
					if (!resourceData.IsUncapped())
					{
						count = LogicMath.Min(count, playerAvatar.GetUnusedResourceCap(resourceData));
					}

					if (resourceData == LogicDataTables.GetCapitalResourceData())
					{
						playerAvatar.AddCapitalResource(count);
					}
					else
					{
						playerAvatar.CommodityCountChangeHelper(0, resourceData, count);
					}

					break;
				case LogicBuildingPartData _:
					playerAvatar.CommodityCountChangeHelper(0, data, 1);
					break;
				case LogicDecoData decoData:
					int decoCount = LogicMath.Min(count, decoData.GetMaxCount() - level.GetPurchasedDecoCountPerData(decoData, decoData.GetVillageType()));

					for (int i = 0; i < decoCount; i++)
					{
						level.AddUnplacedBuilding(new LogicDataSlot(decoData, 0));
					}

					break;
				case LogicSkinData skinData:
					level.AddSkin(skinData);
					break;
				case LogicCharacterItemData characterItemData:
					playerAvatar.CommodityCountChangeHelper(0, characterItemData, 1);
					playerAvatar.GetChangeListener().Slot1152(characterItemData);
					level.GetGameListener().OnCharacterItemClaimed(characterItemData);
					break;
				case LogicVillageBackgroundData backgroundData:
					level.AddVillageBackground(backgroundData);
					level.GetGameListener().OnVillageBackgroundPurchased(backgroundData);
					break;
				default:
					Debugger.Warning($"No goods received for item type {(int)data.GetDataType()} !");
					break;
			}
		}

		public void ClearSpecialItemPurchases()
		{
			m_purchasedSpecialEvent.Clear();
		}

		public void Load(LogicJSONObject jsonObject)
		{
			i_eventId = LogicJSONHelper.GetInt(jsonObject, "event", 0);
			b_seen = LogicJSONHelper.GetBool(jsonObject, "seen");
			m_hash = LogicJSONHelper.GetLong(jsonObject, "hash", 0);
			LogicJSONHelper.CopyMapFromJSON(jsonObject.GetJSONArray("purchased"), m_purchased);
			LogicJSONHelper.CopyMapFromJSON(jsonObject.GetJSONArray("purchased_event"), m_purchasedEvent);
			LogicJSONHelper.CopyMapFromJSON(jsonObject.GetJSONArray("purchased_event_free_items"), m_purchasedEventFreeItems);
			LogicJSONHelper.CopyMapFromJSON(jsonObject.GetJSONArray("purchased_special_event"), m_purchasedSpecialEvent);
		}

		public LogicJSONObject Save()
		{
			LogicJSONObject jsonObject = new LogicJSONObject();

			jsonObject.Put("event", new LogicJSONNumber(i_eventId));
			jsonObject.Put("seen", new LogicJSONBoolean(b_seen));

			if (m_hash != 0)
			{
				LogicJSONHelper.SetLong(jsonObject, "hash", m_hash);
			}

			if (m_purchased.Count > 0)
			{
				jsonObject.Put("purchased", LogicJSONHelper.CreateJSONFromMap(m_purchased));
			}

			if (m_purchasedEvent.Count > 0)
			{
				jsonObject.Put("purchased_event", LogicJSONHelper.CreateJSONFromMap(m_purchasedEvent));
			}

			if (m_purchasedEventFreeItems.Count > 0)
			{
				jsonObject.Put("purchased_event_free_items", LogicJSONHelper.CreateJSONFromMap(m_purchasedEventFreeItems));
			}

			if (m_purchasedSpecialEvent.Count > 0)
			{
				jsonObject.Put("purchased_special_event", LogicJSONHelper.CreateJSONFromMap(m_purchasedSpecialEvent));
			}

			return jsonObject;
		}
	}
}