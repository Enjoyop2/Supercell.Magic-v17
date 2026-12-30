using Supercell.Magic.Logic.Data;
using Supercell.Magic.Logic.Helper;
using Supercell.Magic.Logic.Manager;
using Supercell.Magic.Titan.Json;
using Supercell.Magic.Titan.Math;
using Supercell.Magic.Titan.Util;

namespace Supercell.Magic.Logic.Calendar
{
	/// <summary>v17.360.13 LogicCalendarEventTraderOffer: what the trader sells while the event lasts.</summary>
	public class LogicCalendarEventTraderOffer : LogicCalendarEvent, ILogicTraderCycle
	{
		public const int EVENT_TYPE = 7;

		private const int GEM_DONATION_VARIABLE = 40;

		private bool m_personallyTargeted;
		private int m_offerCount;
		private int m_specialOfferCount;
		private long m_activeFreeItemMask;

		private readonly LogicArrayList<LogicData> m_items = new LogicArrayList<LogicData>();
		private readonly LogicArrayList<int> m_amounts = new LogicArrayList<int>();
		private readonly LogicArrayList<int> m_maxBuys = new LogicArrayList<int>();
		private readonly LogicArrayList<LogicArrayList<int>> m_costs = new LogicArrayList<LogicArrayList<int>>();

		private readonly LogicArrayList<LogicData> m_freeItems = new LogicArrayList<LogicData>();
		private readonly LogicArrayList<int> m_freeAmounts = new LogicArrayList<int>();
		private readonly LogicArrayList<int> m_freeStarts = new LogicArrayList<int>();
		private readonly LogicArrayList<int> m_freeEnds = new LogicArrayList<int>();
		private readonly LogicArrayList<LogicCalendarFile> m_freeBgImages = new LogicArrayList<LogicCalendarFile>();
		private readonly LogicArrayList<int> m_activeFreeItems = new LogicArrayList<int>();

		public override void Load(LogicJSONObject jsonObject)
		{
			base.Load(jsonObject);

			LogicJSONArray freeArray = jsonObject.GetJSONArray("free");

			for (int i = 0; freeArray != null && i < freeArray.Size(); i++)
			{
				LogicJSONObject itemObject = freeArray.GetJSONObject(i);
				LogicData item = LogicJSONHelper.GetLogicData(itemObject, "item");
				int amount = LogicJSONHelper.GetInt(itemObject, "amount");

				DoFieldAssert(amount > 0, "amount", "Amount must be > 0");

				m_freeItems.Add(item);
				m_freeAmounts.Add(amount);
				m_freeStarts.Add(LogicJSONHelper.GetInt(itemObject, "start"));
				m_freeEnds.Add(LogicJSONHelper.GetInt(itemObject, "end"));
				m_freeBgImages.Add(ParseFile(itemObject, "bgImage", "png", "ktx"));
				CheckReward(item, amount);
			}

			LogicJSONArray offerArray = jsonObject.GetJSONArray("offer");

			if (offerArray != null)
			{
				m_offerCount = offerArray.Size();
				FillOffers(offerArray);
			}

			LogicJSONArray specialOfferArray = jsonObject.GetJSONArray("specialoffer");

			if (specialOfferArray != null)
			{
				m_specialOfferCount = specialOfferArray.Size();
				FillOffers(specialOfferArray);
			}

			LogicJSONArray capitalArray = jsonObject.GetJSONArray("capital");

			if (capitalArray != null)
			{
				FillOffers(capitalArray);
			}

			m_personallyTargeted = LogicJSONHelper.GetBool(jsonObject, "personallyTargeted");
		}

		private void FillOffers(LogicJSONArray offerArray)
		{
			for (int i = 0; i < offerArray.Size(); i++)
			{
				LogicJSONObject offerObject = offerArray.GetJSONObject(i);
				LogicData item = LogicJSONHelper.GetLogicData(offerObject, "item");
				int amount = LogicJSONHelper.GetInt(offerObject, "amount");
				int maxBuys = LogicJSONHelper.GetInt(offerObject, "maxBuys");
				LogicArrayList<int> costs = new LogicArrayList<int>();

				if (offerObject.Get("cost") is LogicJSONArray costArray)
				{
					for (int j = 0; j < costArray.Size(); j++)
					{
						int cost = costArray.GetJSONNumber(j).GetIntValue();

						DoFieldAssert(j == 0 || cost >= costs[j - 1], "cost", "Cost list must be progressive");
						costs.Add(cost);
					}
				}
				else
				{
					costs.Add(LogicJSONHelper.GetInt(offerObject, "cost"));
				}

				DoFieldAssert(amount > 0, "amount", "Amount must be > 0");
				DoFieldAssert(maxBuys > 0, "maxBuys", "Max buys must be > 0");
				DoFieldAssert(costs.Size() > 0, "cost", "Cost list can't be empty");

				m_items.Add(item);
				m_amounts.Add(amount);
				m_maxBuys.Add(maxBuys);
				m_costs.Add(costs);
				CheckReward(item, amount);
			}
		}

		private void CheckReward(LogicData data, int count)
		{
			// v17.360.13 LogicCalendarEventTraderOffer::checkReward (0x1007E6E1C)
			if (data is LogicVariableData variableData)
			{
				if (variableData.GetMaxValue() < count)
				{
					RaiseError($"LogicCalendarEventTraderOffer::checkReward - Cannot give more than {variableData.GetMaxValue()} for reward {data.GetName()}");
				}

				if (count != 99 && variableData.GetId() == LogicCalendarEventTraderOffer.GEM_DONATION_VARIABLE)
				{
					RaiseError("LogicCalendarEventTraderOffer::checkReward - Cannot give anything except 1 gem donation");
				}
			}
			else if (data is LogicBoosterData boosterData)
			{
				if (boosterData.GetMaxItems() < count)
				{
					RaiseError($"LogicCalendarEventTraderOffer::checkReward - Cannot give more than {boosterData.GetMaxItems()} for reward {data.GetName()}");
				}
			}
			else if (data is LogicCharacterItemData characterItemData)
			{
				if (!characterItemData.IsClaimable())
				{
					RaiseError($"LogicCalendarEventTraderOffer::checkReward - Cannot claim reward {data.GetName()}");
				}

				if (count >= 2)
				{
					RaiseError($"LogicCalendarEventTraderOffer::checkReward - Cannot give more than 1 for reward {data.GetName()}");
				}
			}
		}

		public override LogicJSONObject Save()
		{
			LogicJSONObject jsonObject = base.Save();
			LogicJSONArray freeArray = new LogicJSONArray(m_freeItems.Size());

			jsonObject.Put("free", freeArray);

			for (int i = 0; i < m_freeItems.Size(); i++)
			{
				LogicJSONObject itemObject = new LogicJSONObject(5);

				LogicJSONHelper.SetLogicData(itemObject, "item", m_freeItems[i]);
				itemObject.Put("amount", new LogicJSONNumber(m_freeAmounts[i]));
				itemObject.Put("start", new LogicJSONNumber(m_freeStarts[i]));
				itemObject.Put("end", new LogicJSONNumber(m_freeEnds[i]));

				if (m_freeBgImages[i] != null)
				{
					itemObject.Put("bgImage", m_freeBgImages[i].Save());
				}

				freeArray.Add(itemObject);
			}

			int capitalIndex = m_offerCount + m_specialOfferCount;
			LogicJSONArray offerArray = new LogicJSONArray(m_offerCount);
			LogicJSONArray specialOfferArray = new LogicJSONArray(m_specialOfferCount);
			LogicJSONArray capitalArray = new LogicJSONArray(m_items.Size() - capitalIndex);

			jsonObject.Put("offer", offerArray);
			jsonObject.Put("specialoffer", specialOfferArray);
			jsonObject.Put("capital", capitalArray);

			for (int i = 0; i < m_items.Size(); i++)
			{
				LogicJSONObject offerObject = new LogicJSONObject(4);
				LogicJSONArray costArray = new LogicJSONArray(m_costs[i].Size());

				for (int j = 0; j < m_costs[i].Size(); j++)
				{
					costArray.Add(new LogicJSONNumber(m_costs[i][j]));
				}

				LogicJSONHelper.SetLogicData(offerObject, "item", m_items[i]);
				offerObject.Put("amount", new LogicJSONNumber(m_amounts[i]));
				offerObject.Put("maxBuys", new LogicJSONNumber(m_maxBuys[i]));
				offerObject.Put("cost", costArray);

				(i < m_offerCount ? offerArray : i < capitalIndex ? specialOfferArray : capitalArray).Add(offerObject);
			}

			jsonObject.Put("personallyTargeted", new LogicJSONBoolean(m_personallyTargeted));
			return jsonObject;
		}

		public override int GetCalendarEventType()
		{
			return LogicCalendarEventTraderOffer.EVENT_TYPE;
		}

		public bool IsPersonallyTargeted()
		{
			return m_personallyTargeted;
		}

		public int GetCycleId()
		{
			return GetId();
		}

		public int GetItemCount()
		{
			return m_activeFreeItems.Size() + m_items.Size();
		}

		public int GetSectionStartingIndex(int section)
		{
			// v17.360.13 LogicCalendarEventTraderOffer::getSectionStartingIndex (0x1007E5E08)
			switch (section)
			{
				case 0:
					return 0;
				case 1:
					return m_offerCount + m_activeFreeItems.Size();
				case 2:
					return m_offerCount + m_activeFreeItems.Size() + m_specialOfferCount;
				default:
					return m_items.Size() + m_activeFreeItems.Size();
			}
		}

		public LogicData GetItem(int index)
		{
			int freeCount = m_activeFreeItems.Size();
			return index < freeCount ? m_freeItems[m_activeFreeItems[index]] : m_items[index - freeCount];
		}

		public int GetItemCount(int index)
		{
			int freeCount = m_activeFreeItems.Size();
			return index < freeCount ? m_freeAmounts[m_activeFreeItems[index]] : m_amounts[index - freeCount];
		}

		public int GetItemTotalAvailableBuys(int index)
		{
			int freeCount = m_activeFreeItems.Size();
			return index < freeCount ? 1 : m_maxBuys[index - freeCount];
		}

		/// <summary>The price can go up with each buy.</summary>
		public int GetItemCost(int index, int boughtCount)
		{
			int freeCount = m_activeFreeItems.Size();

			if (index < freeCount || m_costs[index - freeCount].Size() == 0)
			{
				return 0;
			}

			LogicArrayList<int> costs = m_costs[index - freeCount];
			return costs[LogicMath.Min(boughtCount, costs.Size() - 1)];
		}

		public int GetFreeItemIndex(int index)
		{
			return index < m_activeFreeItems.Size() ? m_activeFreeItems[index] : -1;
		}

		public int GetFreeItemEndTime(int index)
		{
			int freeIndex = GetFreeItemIndex(index);
			return freeIndex == -1 ? -1 : LogicMath.Min(GetEndTime(), GetStartTime() + 60 * m_freeEnds[freeIndex]);
		}

		public long GetActiveFreeItemMask()
		{
			return m_activeFreeItemMask;
		}

		public void SetActiveFreeItemMask(long value)
		{
			m_activeFreeItemMask = value;
		}

		/// <summary>Finds the free items of this minute of the event.</summary>
		/// <returns>true when they are not the same as before</returns>
		public bool UpdateActiveFreeItems(int minutes)
		{
			// v17.360.13 LogicCalendarEventTraderOffer::updateActiveFreeItems (0x1007E6580)
			long mask = 0;

			m_activeFreeItems.Clear();

			for (int i = 0; i < m_freeItems.Size(); i++)
			{
				if (m_freeStarts[i] <= minutes && m_freeEnds[i] > minutes)
				{
					m_activeFreeItems.Add(i);
					mask |= 1L << i;
				}
			}

			if (mask == m_activeFreeItemMask)
			{
				return false;
			}

			m_activeFreeItemMask = mask;
			return true;
		}
	}
}