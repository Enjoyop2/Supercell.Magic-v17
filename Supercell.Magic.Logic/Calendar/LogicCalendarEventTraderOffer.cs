namespace Supercell.Magic.Logic.Calendar
{
    using System.Collections.Generic;
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.Helper;
    using Supercell.Magic.Logic.Manager;
    using Supercell.Magic.Titan.Json;
    using Supercell.Magic.Titan.Math;
    using Supercell.Magic.Titan.Util;

    public class LogicCalendarEventTraderOffer : LogicCalendarEvent
    {
        public const int EVENT_TYPE = 7;

        private const int GEM_DONATION_VARIABLE = 40;
        private const int LIST_TYPE_OFFER = 1 << 16;

        private bool m_personallyTargeted;
        private int m_offerCount;
        private int m_specialOfferCount;
        private int m_lastOfferId;
        private long m_activeFreeItemMask;

        // The position of an item in its list, with the type of the list in the upper half.
        private readonly Dictionary<int, int> m_itemPositions = new Dictionary<int, int>();

        private readonly LogicArrayList<LogicData> m_items = new LogicArrayList<LogicData>();
        private readonly LogicArrayList<int> m_itemIds = new LogicArrayList<int>();
        private readonly LogicArrayList<int> m_amounts = new LogicArrayList<int>();
        private readonly LogicArrayList<int> m_maxBuys = new LogicArrayList<int>();
        private readonly LogicArrayList<LogicArrayList<int>> m_costs = new LogicArrayList<LogicArrayList<int>>();

        private readonly LogicArrayList<LogicData> m_freeItems = new LogicArrayList<LogicData>();
        private readonly LogicArrayList<int> m_freeItemIds = new LogicArrayList<int>();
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

                if (itemObject == null)
                {
                    break;
                }

                LogicData item = this.LoadFieldData(itemObject, "item", "free");

                if (item == null)
                {
                    continue;
                }

                int id = LogicJSONHelper.GetInt(itemObject, "id", -1);
                int amount = LogicJSONHelper.GetInt(itemObject, "amount");

                if (id == -1)
                {
                    id = i == 0 ? 0 : i + 999;
                }

                this.DoFieldAssert(amount > 0, "amount", "Amount must be > 0");
                this.AddItemPosition(id, this.m_freeItems.Size());

                this.m_freeItems.Add(item);
                this.m_freeItemIds.Add(id);
                this.m_freeAmounts.Add(amount);
                this.m_freeStarts.Add(LogicJSONHelper.GetInt(itemObject, "start"));
                this.m_freeEnds.Add(LogicJSONHelper.GetInt(itemObject, "end"));
                this.m_freeBgImages.Add(this.ParseFile(itemObject, "bgImage", "png", "ktx", "sctx"));
                this.CheckReward(item, amount);
            }

            LogicJSONArray offerArray = jsonObject.GetJSONArray("offer");

            if (offerArray != null)
            {
                this.m_offerCount = this.FillOffers(offerArray);
            }

            LogicJSONArray specialOfferArray = jsonObject.GetJSONArray("specialoffer");

            if (specialOfferArray != null)
            {
                this.m_specialOfferCount = this.FillOffers(specialOfferArray);
            }

            LogicJSONArray capitalArray = jsonObject.GetJSONArray("capital");

            if (capitalArray != null)
            {
                this.FillOffers(capitalArray);
            }

            this.m_personallyTargeted = LogicJSONHelper.GetBool(jsonObject, "personallyTargeted");
        }

        private void AddItemPosition(int id, int position)
        {
            this.DoFieldAssert(id >= 0, "id", "ID must be set");
            this.DoFieldAssert(!this.m_itemPositions.ContainsKey(id), "id", string.Format("Duplicate ID found: {0}", id));
            this.m_itemPositions[id] = position;
        }

        private int FillOffers(LogicJSONArray offerArray)
        {
            int previousCount = this.m_items.Size();

            for (int i = 0; i < offerArray.Size(); i++)
            {
                LogicJSONObject offerObject = offerArray.GetJSONObject(i);

                if (offerObject == null)
                {
                    break;
                }

                this.m_lastOfferId += 1;
                LogicData item = this.LoadFieldData(offerObject, "item", "offer");

                if (item == null)
                {
                    continue;
                }

                int id = LogicJSONHelper.GetInt(offerObject, "id", -1);
                int amount = LogicJSONHelper.GetInt(offerObject, "amount");
                int maxBuys = LogicJSONHelper.GetInt(offerObject, "maxBuys");
                LogicArrayList<int> costs = new LogicArrayList<int>();

                if (offerObject.Get("cost") is LogicJSONArray costArray)
                {
                    for (int j = 0; j < costArray.Size(); j++)
                    {
                        int cost = costArray.GetJSONNumber(j).GetIntValue();

                        this.DoFieldAssert(j == 0 || cost >= costs[j - 1], "cost", "Cost list must be progressive");
                        costs.Add(cost);
                    }
                }
                else
                {
                    costs.Add(LogicJSONHelper.GetInt(offerObject, "cost"));
                }

                this.DoFieldAssert(amount > 0, "amount", "Amount must be > 0");
                this.DoFieldAssert(maxBuys > 0, "maxBuys", "Max buys must be > 0");
                this.DoFieldAssert(costs.Size() > 0, "cost", "Cost list can't be empty");

                if (id == -1)
                {
                    id = this.m_lastOfferId;
                }

                for (int j = 0; j < costs.Size(); j++)
                {
                    if (costs[j] <= 0)
                    {
                        this.RaiseFieldError("cost", string.Format("Cost must be > 0 for item {0}, use the free item list for giveaways", id));
                        break;
                    }
                }

                this.AddItemPosition(id, this.m_items.Size() | LogicCalendarEventTraderOffer.LIST_TYPE_OFFER);

                this.m_items.Add(item);
                this.m_itemIds.Add(id);
                this.m_amounts.Add(amount);
                this.m_maxBuys.Add(maxBuys);
                this.m_costs.Add(costs);
                this.CheckReward(item, amount);
            }

            return this.m_items.Size() - previousCount;
        }

        private void CheckReward(LogicData data, int count)
        {
            if (data is LogicVariableData variableData)
            {
                if (variableData.GetMaxValue() < count)
                {
                    this.RaiseError($"LogicCalendarEventTraderOffer::checkReward - Cannot give more than {variableData.GetMaxValue()} for reward {data.GetName()}");
                }

                if (count != 99 && variableData.GetId() == LogicCalendarEventTraderOffer.GEM_DONATION_VARIABLE)
                {
                    this.RaiseError("LogicCalendarEventTraderOffer::checkReward - Cannot give anything except 1 gem donation");
                }
            }
            else if (data is LogicBoosterData boosterData)
            {
                if (boosterData.GetMaxItems() < count)
                {
                    this.RaiseError($"LogicCalendarEventTraderOffer::checkReward - Cannot give more than {boosterData.GetMaxItems()} for reward {data.GetName()}");
                }
            }
            else if (data is LogicCharacterItemData characterItemData)
            {
                if (!characterItemData.IsClaimable())
                {
                    this.RaiseError($"LogicCalendarEventTraderOffer::checkReward - Cannot claim reward {data.GetName()}");
                }

                if (count >= 2)
                {
                    this.RaiseError($"LogicCalendarEventTraderOffer::checkReward - Cannot give more than 1 for reward {data.GetName()}");
                }
            }
        }

        public override LogicJSONObject Save()
        {
            LogicJSONObject jsonObject = base.Save();
            LogicJSONArray freeArray = new LogicJSONArray(this.m_freeItems.Size());

            jsonObject.Put("free", freeArray);

            for (int i = 0; i < this.m_freeItems.Size(); i++)
            {
                LogicJSONObject itemObject = new LogicJSONObject(6);

                LogicJSONHelper.SetLogicData(itemObject, "item", this.m_freeItems[i]);
                itemObject.Put("amount", new LogicJSONNumber(this.m_freeAmounts[i]));
                itemObject.Put("id", new LogicJSONNumber(this.m_freeItemIds[i]));
                itemObject.Put("start", new LogicJSONNumber(this.m_freeStarts[i]));
                itemObject.Put("end", new LogicJSONNumber(this.m_freeEnds[i]));

                if (this.m_freeBgImages[i] != null)
                {
                    itemObject.Put("bgImage", this.m_freeBgImages[i].Save());
                }

                freeArray.Add(itemObject);
            }

            int capitalIndex = this.m_offerCount + this.m_specialOfferCount;
            LogicJSONArray offerArray = new LogicJSONArray(this.m_offerCount);
            LogicJSONArray specialOfferArray = new LogicJSONArray(this.m_specialOfferCount);
            LogicJSONArray capitalArray = new LogicJSONArray(this.m_items.Size() - capitalIndex);

            jsonObject.Put("offer", offerArray);
            jsonObject.Put("specialoffer", specialOfferArray);
            jsonObject.Put("capital", capitalArray);

            for (int i = 0; i < this.m_items.Size(); i++)
            {
                LogicJSONObject offerObject = new LogicJSONObject(5);
                LogicJSONArray costArray = new LogicJSONArray(this.m_costs[i].Size());

                for (int j = 0; j < this.m_costs[i].Size(); j++)
                {
                    costArray.Add(new LogicJSONNumber(this.m_costs[i][j]));
                }

                LogicJSONHelper.SetLogicData(offerObject, "item", this.m_items[i]);
                offerObject.Put("amount", new LogicJSONNumber(this.m_amounts[i]));
                offerObject.Put("id", new LogicJSONNumber(this.m_itemIds[i]));
                offerObject.Put("maxBuys", new LogicJSONNumber(this.m_maxBuys[i]));
                offerObject.Put("cost", costArray);

                (i < this.m_offerCount ? offerArray : i < capitalIndex ? specialOfferArray : capitalArray).Add(offerObject);
            }

            jsonObject.Put("personallyTargeted", new LogicJSONBoolean(this.m_personallyTargeted));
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

        public override int GetCalendarEventType()
        {
            return LogicCalendarEventTraderOffer.EVENT_TYPE;
        }

        public bool IsPersonallyTargeted()
        {
            return this.m_personallyTargeted;
        }

        public int GetCycleId()
        {
            return this.GetId();
        }

        public int GetItemCount()
        {
            return this.m_activeFreeItems.Size() + this.m_items.Size();
        }

        private int GetItemPosition(int id)
        {
            if (this.m_itemPositions.TryGetValue(id, out int position))
            {
                return position;
            }

            this.RaiseError(string.Format("LogicCalendarEventTraderOffer: Item not found: {0}", id));
            return -1;
        }

        public bool IsFreeItem(int id)
        {
            int position = this.GetItemPosition(id);
            return position >= 0 && position < LogicCalendarEventTraderOffer.LIST_TYPE_OFFER;
        }

        // 0 offers and free items, 1 special offers, 2 Clan Capital offers.
        public int GetSection(int id)
        {
            int position = this.GetItemPosition(id);

            if (position < LogicCalendarEventTraderOffer.LIST_TYPE_OFFER)
            {
                return 0;
            }

            int index = position & 0xFFFF;
            return index < this.m_offerCount ? 0 : index < this.m_offerCount + this.m_specialOfferCount ? 1 : 2;
        }

        public LogicData GetItem(int id)
        {
            int position = this.GetItemPosition(id);
            return position == -1 ? null : position < LogicCalendarEventTraderOffer.LIST_TYPE_OFFER ? this.m_freeItems[position] : this.m_items[position & 0xFFFF];
        }

        public int GetItemCount(int id)
        {
            int position = this.GetItemPosition(id);
            return position == -1 ? 0 : position < LogicCalendarEventTraderOffer.LIST_TYPE_OFFER ? this.m_freeAmounts[position] : this.m_amounts[position & 0xFFFF];
        }

        public int GetItemTotalAvailableBuys(int id)
        {
            int position = this.GetItemPosition(id);
            return position == -1 ? 0 : position < LogicCalendarEventTraderOffer.LIST_TYPE_OFFER ? 1 : this.m_maxBuys[position & 0xFFFF];
        }

        public int GetItemCost(int id, int boughtCount)
        {
            int position = this.GetItemPosition(id);

            if (position < LogicCalendarEventTraderOffer.LIST_TYPE_OFFER || this.m_costs[position & 0xFFFF].Size() == 0)
            {
                return 0;
            }

            LogicArrayList<int> costs = this.m_costs[position & 0xFFFF];
            return costs[LogicMath.Min(boughtCount, costs.Size() - 1)];
        }

        public int GetFreeItemEndTime(int id)
        {
            return this.IsFreeItem(id) ? LogicMath.Min(this.GetEndTime(), this.GetStartTime() + 60 * this.m_freeEnds[this.GetItemPosition(id)]) : 0;
        }

        public long GetActiveFreeItemMask()
        {
            return this.m_activeFreeItemMask;
        }

        public void SetActiveFreeItemMask(long value)
        {
            this.m_activeFreeItemMask = value;
        }

        public bool UpdateActiveFreeItems(int minutes)
        {
            long mask = 0;

            this.m_activeFreeItems.Clear();

            for (int i = 0; i < this.m_freeItems.Size(); i++)
            {
                if (this.m_freeStarts[i] <= minutes && this.m_freeEnds[i] > minutes)
                {
                    this.m_activeFreeItems.Add(this.m_freeItemIds[i]);
                    mask |= 1L << i;
                }
            }

            if (mask == this.m_activeFreeItemMask)
            {
                return false;
            }

            this.m_activeFreeItemMask = mask;
            return true;
        }
    }
}
