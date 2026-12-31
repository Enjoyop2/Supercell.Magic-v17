namespace Supercell.Magic.Logic.Calendar
{
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.Helper;
    using Supercell.Magic.Logic.Offer;
    using Supercell.Magic.Titan.Json;

    public class LogicCalendarEventOffer : LogicCalendarEvent
    {
        private const int VILLAGE_TYPE_BOTH = -1;

        private LogicDeliverableBundle m_deliverableBundle;
        private LogicPricePointData m_pricePoint;
        private LogicPricePointData m_replacePricePoint;
        private LogicBillingPackageData m_billingPackage;
        private LogicBillingPackageData m_replaceBillingPackage;

        private int m_amountCanBePurchased;
        private int m_priority;
        private string m_chainOfferId;
        private int m_villageType;
        private int m_value;
        private int m_linkedPackageId;
        private int m_diamondCountOverride;
        private int m_shopItemBGTheme = -1;
        private int m_shopItemBGColor = -1;
        private int m_shopItemValueSticker = -1;

        private bool m_availableTreasurePage;
        private bool m_availableFrontPage;
        private bool m_availableCosmeticsPage;
        private bool m_gemShopOffer;
        private bool m_scidEnabled;
        private bool m_scidExclusive;
        private bool m_supercellPayEnabled;
        private bool m_useGoldShopButton;
        private bool m_showSpecialShopNotification;
        private bool m_useRibbon;
        private bool m_keepShopOpenAfterPurchase;
        private bool m_personallyTargeted;

        private string m_tid = string.Empty;
        private string m_infoTid = string.Empty;
        private string m_addInfoTid = string.Empty;
        private string m_animatedTid = string.Empty;
        private string m_shopItemExportName = string.Empty;
        private string m_shopInfoItemExportName = string.Empty;

        public override void Destruct()
        {
            this.m_deliverableBundle = null;
            base.Destruct();
        }

        public override int GetCalendarEventType()
        {
            return LogicCalendarEvent.EVENT_TYPE_OFFER;
        }

        public override bool SupportsVisibleTime()
        {
            return this.GetSCFile() != null && this.GetImageFile() != null;
        }

        public override void Load(LogicJSONObject jsonObject)
        {
            base.Load(jsonObject);

            this.m_chainOfferId = LogicJSONHelper.GetString(jsonObject, "chainOfferId", string.Empty, false);
            this.LoadDeliverables(jsonObject);
            this.LoadClanGift(jsonObject);

            this.m_pricePoint = LogicJSONHelper.GetLogicData(jsonObject, "pricePoint", null) as LogicPricePointData;
            this.m_replacePricePoint = LogicJSONHelper.GetLogicData(jsonObject, "replacePricePoint", null) as LogicPricePointData;
            this.DoFieldAssert(this.m_pricePoint != null || this.m_replacePricePoint == null, "replacePricePoint",
                               "ReplacePricePoint cannot be set when PricePoint is empty");

            this.m_billingPackage = LogicJSONHelper.GetLogicData(jsonObject, "billingPackage", null) as LogicBillingPackageData;
            this.DoFieldAssert(this.m_pricePoint != null || this.m_billingPackage != null, "billingPackage", "Billing Package or price point must be set.");
            this.DoFieldAssert(this.m_pricePoint == null || this.m_billingPackage == null, "billingPackage", "You cannot set both billing package and price point.");

            this.m_replaceBillingPackage = LogicJSONHelper.GetLogicData(jsonObject, "replaceBillingPackage", null) as LogicBillingPackageData;
            this.DoFieldAssert(this.m_billingPackage != null || this.m_replaceBillingPackage == null, "replaceBillingPackage",
                               "ReplaceBillingPackage cannot be set when BillingPackage is empty");

            this.m_amountCanBePurchased = LogicJSONHelper.GetInt(jsonObject, "amountCanBePurchased", 0);
            this.DoFieldAssert(this.m_amountCanBePurchased > 0, "amountCanBePurchased", "Must set a limit on amountCanBePurchased");

            this.m_priority = LogicJSONHelper.GetInt(jsonObject, "priority", 0);
            this.LoadVillageType(jsonObject);

            this.m_availableTreasurePage = LogicJSONHelper.GetBool(jsonObject, "availableTreasurePage");
            this.m_availableFrontPage = LogicJSONHelper.GetBool(jsonObject, "availableFrontPage");
            this.m_availableCosmeticsPage = LogicJSONHelper.GetBool(jsonObject, "availableCosmeticsPage");
            this.m_gemShopOffer = LogicJSONHelper.GetBool(jsonObject, "isGemShopOffer");
            this.m_supercellPayEnabled = LogicJSONHelper.GetBool(jsonObject, "supercellPayEnabled", true);
            this.m_diamondCountOverride = LogicJSONHelper.GetInt(jsonObject, "diamondCountOverride", 0);

            // Older calendars have no type and are enabled when the object is there.
            LogicJSONObject storeObject = jsonObject.GetJSONObject("SupercellStore");
            LogicJSONString storeType = storeObject?.GetJSONString("type");
            LogicJSONObject scidObject = storeType == null || storeType.GetStringValue() == "Enabled" ? storeObject?.GetJSONObject("Enabled") : null;

            this.m_scidEnabled = scidObject != null;
            this.m_scidExclusive = scidObject != null && LogicJSONHelper.GetBool(scidObject, "Exclusive");

            this.m_tid = LogicJSONHelper.GetString(jsonObject, "tid", string.Empty, false);
            this.m_infoTid = LogicJSONHelper.GetString(jsonObject, "infoTid", string.Empty, false);
            this.m_addInfoTid = LogicJSONHelper.GetString(jsonObject, "addInfoTid", string.Empty, false);
            this.m_animatedTid = LogicJSONHelper.GetString(jsonObject, "animatedTid", string.Empty, false);
            this.m_shopItemExportName = LogicJSONHelper.GetString(jsonObject, "shopItemExportName", string.Empty, false);
            this.m_shopInfoItemExportName = LogicJSONHelper.GetString(jsonObject, "shopInfoItemExportName", string.Empty, false);
            this.m_value = LogicJSONHelper.GetInt(jsonObject, "value", 0);
            this.m_useGoldShopButton = LogicJSONHelper.GetBool(jsonObject, "useGoldShopButton");
            this.m_showSpecialShopNotification = LogicJSONHelper.GetBool(jsonObject, "showSpecialShopNotification");
            this.m_useRibbon = LogicJSONHelper.GetBool(jsonObject, "useRibbon");
            this.m_keepShopOpenAfterPurchase = LogicJSONHelper.GetBool(jsonObject, "keepShopOpenAfterPurchase");
            this.m_personallyTargeted = LogicJSONHelper.GetBool(jsonObject, "personallyTargeted");
            this.m_shopItemBGTheme = LogicJSONHelper.GetInt(jsonObject, "shopItemBGTheme", -1);
            this.m_shopItemBGColor = LogicJSONHelper.GetInt(jsonObject, "shopItemBGColor", -1);
            this.m_shopItemValueSticker = LogicJSONHelper.GetInt(jsonObject, "shopItemValueSticker", -1);
            this.m_linkedPackageId = LogicJSONHelper.GetInt(jsonObject, "linkedPackageId", 0);

            if (this.m_availableCosmeticsPage)
            {
                LogicDeliverable cosmetic = this.m_deliverableBundle.GetFirstDeliverableWithType(9) ?? this.m_deliverableBundle.GetFirstDeliverableWithType(12);

                this.DoFieldAssert(cosmetic != null && this.m_deliverableBundle.GetDeliverableCount() == 1, "availableCosmeticsPage",
                                   "Cosmetic page offers must contain a single skin or scenery as their only deliverable");

                if (this.m_tid.Length == 0 && cosmetic != null)
                {
                    this.m_tid = cosmetic.GetData().GetTID();
                }
            }

            if (this.m_scidEnabled)
            {
                this.CheckWebStoreDeliverables();
            }
        }

        private void LoadDeliverables(LogicJSONObject jsonObject)
        {
            this.m_deliverableBundle = new LogicDeliverableBundle();

            LogicJSONArray deliverableArray = jsonObject.GetJSONArray("deliverables");

            if (deliverableArray == null || deliverableArray.Size() == 0)
            {
                deliverableArray = jsonObject.GetJSONArray("deliverables2");
            }

            for (int i = 0; deliverableArray != null && i < deliverableArray.Size(); i++)
            {
                this.m_deliverableBundle.AddDeliverable(LogicJSONHelper.GetLogicDeliverable(deliverableArray.GetJSONObject(i)));
            }
        }

        private void LoadClanGift(LogicJSONObject jsonObject)
        {
            int gemAmount = LogicJSONHelper.GetInt(jsonObject, "clanGiftGemAmount", 0);

            if (gemAmount >= 1)
            {
                LogicDeliverableClanGift clanGift = new LogicDeliverableClanGift();

                clanGift.AddResources(LogicDataTables.GetDiamondsData(), gemAmount);
                clanGift.SetGiftLimit(LogicJSONHelper.GetInt(jsonObject, "clanGiftLimit", 0));
                this.m_deliverableBundle.AddDeliverable(clanGift);
            }
        }

        private void LoadVillageType(LogicJSONObject jsonObject)
        {
            bool availableInVillage = LogicJSONHelper.GetBool(jsonObject, "availableInVillage");
            bool availableInBuilderBase = LogicJSONHelper.GetBool(jsonObject, "availableInBuilderBase");

            this.DoAssert(availableInVillage || availableInBuilderBase, "Offer must be available in either Village or Builder Base.");

            if (availableInVillage && availableInBuilderBase)
            {
                this.m_villageType = LogicCalendarEventOffer.VILLAGE_TYPE_BOTH;
            }
            else
            {
                this.m_villageType = availableInBuilderBase ? 1 : 0;
            }
        }

        private void CheckWebStoreDeliverables()
        {
            int previousType = -1;

            for (int i = 0; i < this.m_deliverableBundle.GetDeliverableCount(); i++)
            {
                int type = this.m_deliverableBundle.GetDeliverable(i).GetDeliverableType();
                bool pass = type == 10 || type == 14 || type == 18 || type == 22;

                if (previousType != type && (pass ? previousType != -1 : previousType == 10 || previousType == 14))
                {
                    this.RaiseFieldError("deliverables", "SC Store enabled offers can only contain single pass type as deliverable and cannot be bundled with any other deliverable type");
                    return;
                }

                previousType = type;
            }
        }

        public override LogicJSONObject Save()
        {
            LogicJSONObject jsonObject = base.Save();

            this.SaveDeliverables(jsonObject);
            this.SaveClanGift(jsonObject);

            LogicCalendarEventOffer.SaveData(jsonObject, "billingPackage", this.m_billingPackage);
            LogicCalendarEventOffer.SaveData(jsonObject, "replaceBillingPackage", this.m_replaceBillingPackage);
            LogicCalendarEventOffer.SaveData(jsonObject, "pricePoint", this.m_pricePoint);
            LogicCalendarEventOffer.SaveData(jsonObject, "replacePricePoint", this.m_replacePricePoint);
            LogicCalendarEventOffer.SaveInt(jsonObject, "amountCanBePurchased", this.m_amountCanBePurchased, this.m_amountCanBePurchased != 0);
            if (!string.IsNullOrEmpty(this.m_chainOfferId))
                jsonObject.Put("chainOfferId", new LogicJSONString(this.m_chainOfferId));
            LogicCalendarEventOffer.SaveInt(jsonObject, "priority", this.m_priority, this.m_priority != 0);
            LogicCalendarEventOffer.SaveFlag(jsonObject, "availableInVillage", this.m_villageType != 1);
            LogicCalendarEventOffer.SaveFlag(jsonObject, "availableInBuilderBase", this.m_villageType != 0);
            LogicCalendarEventOffer.SaveFlag(jsonObject, "availableTreasurePage", this.m_availableTreasurePage);
            LogicCalendarEventOffer.SaveFlag(jsonObject, "availableFrontPage", this.m_availableFrontPage);
            LogicCalendarEventOffer.SaveFlag(jsonObject, "availableCosmeticsPage", this.m_availableCosmeticsPage);
            LogicCalendarEventOffer.SaveFlag(jsonObject, "isGemShopOffer", this.m_gemShopOffer);
            if (!this.m_supercellPayEnabled)
                jsonObject.Put("supercellPayEnabled", new LogicJSONBoolean(false));
            LogicCalendarEventOffer.SaveInt(jsonObject, "diamondCountOverride", this.m_diamondCountOverride, this.m_diamondCountOverride >= 1);
            LogicCalendarEventOffer.SaveText(jsonObject, "tid", this.m_tid);
            LogicCalendarEventOffer.SaveText(jsonObject, "infoTid", this.m_infoTid);
            LogicCalendarEventOffer.SaveText(jsonObject, "animatedTid", this.m_animatedTid);
            LogicCalendarEventOffer.SaveText(jsonObject, "addInfoTid", this.m_addInfoTid);
            LogicCalendarEventOffer.SaveText(jsonObject, "shopItemExportName", this.m_shopItemExportName);
            LogicCalendarEventOffer.SaveText(jsonObject, "shopInfoItemExportName", this.m_shopInfoItemExportName);
            LogicCalendarEventOffer.SaveText(jsonObject, "shopItemBGTheme", this.m_shopItemBGTheme >= 0 ? this.m_shopItemBGTheme.ToString() : string.Empty);
            LogicCalendarEventOffer.SaveText(jsonObject, "shopItemBGColor", this.m_shopItemBGColor >= 0 ? this.m_shopItemBGColor.ToString() : string.Empty);
            LogicCalendarEventOffer.SaveText(jsonObject, "shopItemValueSticker", this.m_shopItemValueSticker >= 0 ? this.m_shopItemValueSticker.ToString() : string.Empty);
            LogicCalendarEventOffer.SaveInt(jsonObject, "value", this.m_value, this.m_value >= 1);
            LogicCalendarEventOffer.SaveInt(jsonObject, "linkedPackageId", this.m_linkedPackageId, this.m_linkedPackageId >= 1);
            LogicCalendarEventOffer.SaveFlag(jsonObject, "useGoldShopButton", this.m_useGoldShopButton);
            LogicCalendarEventOffer.SaveFlag(jsonObject, "showSpecialShopNotification", this.m_showSpecialShopNotification);
            LogicCalendarEventOffer.SaveFlag(jsonObject, "useRibbon", this.m_useRibbon);
            LogicCalendarEventOffer.SaveFlag(jsonObject, "keepShopOpenAfterPurchase", this.m_keepShopOpenAfterPurchase);
            LogicCalendarEventOffer.SaveFlag(jsonObject, "personallyTargeted", this.m_personallyTargeted);

            LogicJSONObject storeObject = new LogicJSONObject(2);

            if (this.m_scidEnabled)
            {
                LogicJSONObject enabledObject = new LogicJSONObject(1);

                LogicCalendarEventOffer.SaveFlag(enabledObject, "Exclusive", this.m_scidExclusive);
                storeObject.Put("Enabled", enabledObject);
            }

            storeObject.Put("type", new LogicJSONString(this.m_scidEnabled ? "Enabled" : "Disabled"));
            jsonObject.Put("SupercellStore", storeObject);

            return jsonObject;
        }

        private void SaveDeliverables(LogicJSONObject jsonObject)
        {
            LogicJSONArray deliverableArray = new LogicJSONArray();

            for (int i = 0; i < this.m_deliverableBundle.GetDeliverableCount(); i++)
            {
                LogicDeliverable deliverable = this.m_deliverableBundle.GetDeliverable(i);

                if (deliverable.GetDeliverableType() != 6)
                {
                    LogicJSONObject deliverableObject = new LogicJSONObject();
                    deliverable.WriteToJSON(deliverableObject);
                    deliverableArray.Add(deliverableObject);
                }
            }

            if (deliverableArray.Size() > 0)
            {
                jsonObject.Put("deliverables", deliverableArray);
            }
        }

        private void SaveClanGift(LogicJSONObject jsonObject)
        {
            if (this.m_deliverableBundle.GetFirstDeliverableWithType(6) is LogicDeliverableClanGift clanGift && clanGift.GetDeliverableCount() > 0)
            {
                int gemAmount = ((LogicDeliverableResource) clanGift.GetDeliverable(0)).GetResourceAmount();

                if (gemAmount >= 1)
                {
                    jsonObject.Put("clanGiftGemAmount", new LogicJSONNumber(gemAmount));
                    jsonObject.Put("clanGiftLimit", new LogicJSONNumber(clanGift.GetGiftLimit()));
                }
            }
        }

        private static void SaveData(LogicJSONObject jsonObject, string key, LogicData data)
        {
            if (data != null)
            {
                LogicJSONHelper.SetLogicData(jsonObject, key, data);
            }
        }

        private static void SaveInt(LogicJSONObject jsonObject, string key, int value, bool save)
        {
            if (save)
            {
                jsonObject.Put(key, new LogicJSONNumber(value));
            }
        }

        private static void SaveFlag(LogicJSONObject jsonObject, string key, bool value)
        {
            if (value)
            {
                jsonObject.Put(key, new LogicJSONBoolean(true));
            }
        }

        private static void SaveText(LogicJSONObject jsonObject, string key, string value)
        {
            if (value.Length != 0)
            {
                jsonObject.Put(key, new LogicJSONString(value));
            }
        }

        public LogicDeliverableBundle GetDeliverableBundle()
        {
            return this.m_deliverableBundle;
        }

        public LogicBillingPackageData GetBillingPackage(int storeGroup)
        {
            return this.m_pricePoint != null ? this.m_pricePoint.GetBillingPackage(storeGroup) : this.m_billingPackage;
        }

        public int GetAmountCanBePurchased()
        {
            return this.m_amountCanBePurchased;
        }

        public int GetVillageType()
        {
            return this.m_villageType;
        }

        public int GetPriority() => this.m_priority;
        public string GetChainOfferId() => this.m_chainOfferId;

        public int GetLinkedPackageId()
        {
            return this.m_linkedPackageId;
        }

        public bool IsAvailableFrontPage() => this.m_availableFrontPage;
        public bool IsAvailableTreasurePage() => this.m_availableTreasurePage;
        public bool IsAvailableCosmeticsPage() => this.m_availableCosmeticsPage;
        public bool IsPersonallyTargeted() => this.m_personallyTargeted;

        public LogicBillingPackageData GetReplaceBillingPackage(int storeGroup)
        {
            return this.m_replacePricePoint != null ? this.m_replacePricePoint.GetBillingPackage(storeGroup) : this.m_replaceBillingPackage;
        }

        public bool IsGemShopOffer()
        {
            return this.m_gemShopOffer;
        }

        public bool IsScidExclusive()
        {
            return this.m_scidExclusive;
        }
    }
}
