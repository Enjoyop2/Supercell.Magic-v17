using Supercell.Magic.Logic.Data;
using Supercell.Magic.Logic.Helper;
using Supercell.Magic.Logic.Offer;
using Supercell.Magic.Titan.Json;

namespace Supercell.Magic.Logic.Calendar
{
	/// <summary>v17.360.13 LogicCalendarEventOffer: a package that is for sale for a while.</summary>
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
		private bool m_useGoldShopButton;
		private bool m_showSpecialShopNotification;
		private bool m_useRibbon;
		private bool m_personallyTargeted;

		private string m_tid = string.Empty;
		private string m_infoTid = string.Empty;
		private string m_addInfoTid = string.Empty;
		private string m_animatedTid = string.Empty;
		private string m_shopItemExportName = string.Empty;
		private string m_shopInfoItemExportName = string.Empty;

		public override void Destruct()
		{
			m_deliverableBundle = null;
			base.Destruct();
		}

		public override int GetCalendarEventType()
		{
			return LogicCalendarEvent.EVENT_TYPE_OFFER;
		}

		public override bool SupportsVisibleTime()
		{
			return GetSCFile() != null && GetImageFile() != null;
		}

		public override void Load(LogicJSONObject jsonObject)
		{
			base.Load(jsonObject);

			LoadDeliverables(jsonObject);
			LoadClanGift(jsonObject);

			m_pricePoint = LogicJSONHelper.GetLogicData(jsonObject, "pricePoint", null) as LogicPricePointData;
			m_replacePricePoint = LogicJSONHelper.GetLogicData(jsonObject, "replacePricePoint", null) as LogicPricePointData;
			DoFieldAssert(m_pricePoint != null || m_replacePricePoint == null, "replacePricePoint",
							   "ReplacePricePoint cannot be set when PricePoint is empty");

			m_billingPackage = LogicJSONHelper.GetLogicData(jsonObject, "billingPackage", null) as LogicBillingPackageData;
			DoFieldAssert(m_pricePoint != null || m_billingPackage != null, "billingPackage", "Billing Package or price point must be set.");
			DoFieldAssert(m_pricePoint == null || m_billingPackage == null, "billingPackage", "You cannot set both billing package and price point.");

			m_replaceBillingPackage = LogicJSONHelper.GetLogicData(jsonObject, "replaceBillingPackage", null) as LogicBillingPackageData;
			DoFieldAssert(m_billingPackage != null || m_replaceBillingPackage == null, "replaceBillingPackage",
							   "ReplaceBillingPackage cannot be set when BillingPackage is empty");

			m_amountCanBePurchased = LogicJSONHelper.GetInt(jsonObject, "amountCanBePurchased", 0);
			DoFieldAssert(m_amountCanBePurchased > 0, "amountCanBePurchased", "Must set a limit on amountCanBePurchased");

			m_priority = LogicJSONHelper.GetInt(jsonObject, "priority", 0);
			LoadVillageType(jsonObject);

			m_availableTreasurePage = LogicJSONHelper.GetBool(jsonObject, "availableTreasurePage");
			m_availableFrontPage = LogicJSONHelper.GetBool(jsonObject, "availableFrontPage");
			m_availableCosmeticsPage = LogicJSONHelper.GetBool(jsonObject, "availableCosmeticsPage");
			m_gemShopOffer = LogicJSONHelper.GetBool(jsonObject, "isGemShopOffer");
			m_diamondCountOverride = LogicJSONHelper.GetInt(jsonObject, "diamondCountOverride", 0);

			LogicJSONObject scidObject = jsonObject.GetJSONObject("SupercellStore")?.GetJSONObject("Enabled");

			m_scidEnabled = scidObject != null;
			m_scidExclusive = scidObject != null && LogicJSONHelper.GetBool(scidObject, "Exclusive");

			m_tid = LogicJSONHelper.GetString(jsonObject, "tid", string.Empty, false);
			m_infoTid = LogicJSONHelper.GetString(jsonObject, "infoTid", string.Empty, false);
			m_addInfoTid = LogicJSONHelper.GetString(jsonObject, "addInfoTid", string.Empty, false);
			m_animatedTid = LogicJSONHelper.GetString(jsonObject, "animatedTid", string.Empty, false);
			m_shopItemExportName = LogicJSONHelper.GetString(jsonObject, "shopItemExportName", string.Empty, false);
			m_shopInfoItemExportName = LogicJSONHelper.GetString(jsonObject, "shopInfoItemExportName", string.Empty, false);
			m_value = LogicJSONHelper.GetInt(jsonObject, "value", 0);
			m_useGoldShopButton = LogicJSONHelper.GetBool(jsonObject, "useGoldShopButton");
			m_showSpecialShopNotification = LogicJSONHelper.GetBool(jsonObject, "showSpecialShopNotification");
			m_useRibbon = LogicJSONHelper.GetBool(jsonObject, "useRibbon");
			m_personallyTargeted = LogicJSONHelper.GetBool(jsonObject, "personallyTargeted");
			m_shopItemBGTheme = LogicJSONHelper.GetInt(jsonObject, "shopItemBGTheme", -1);
			m_shopItemBGColor = LogicJSONHelper.GetInt(jsonObject, "shopItemBGColor", -1);
			m_shopItemValueSticker = LogicJSONHelper.GetInt(jsonObject, "shopItemValueSticker", -1);
			m_linkedPackageId = LogicJSONHelper.GetInt(jsonObject, "linkedPackageId", 0);

			if (m_availableCosmeticsPage)
			{
				LogicDeliverable cosmetic = m_deliverableBundle.GetFirstDeliverableWithType(9) ?? m_deliverableBundle.GetFirstDeliverableWithType(12);

				DoFieldAssert(cosmetic != null && m_deliverableBundle.GetDeliverableCount() == 1, "availableCosmeticsPage",
								   "Cosmetic page offers must contain a single skin or scenery as their only deliverable");

				if (m_tid.Length == 0 && cosmetic != null)
				{
					m_tid = cosmetic.GetData().GetTID();
				}
			}

			if (m_scidEnabled)
			{
				CheckWebStoreDeliverables();
			}
		}

		private void LoadDeliverables(LogicJSONObject jsonObject)
		{
			m_deliverableBundle = new LogicDeliverableBundle();

			LogicJSONArray deliverableArray = jsonObject.GetJSONArray("deliverables");

			for (int i = 0; deliverableArray != null && i < deliverableArray.Size(); i++)
			{
				m_deliverableBundle.AddDeliverable(LogicJSONHelper.GetLogicDeliverable(deliverableArray.GetJSONObject(i)));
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
				m_deliverableBundle.AddDeliverable(clanGift);
			}
		}

		private void LoadVillageType(LogicJSONObject jsonObject)
		{
			bool availableInVillage = LogicJSONHelper.GetBool(jsonObject, "availableInVillage");
			bool availableInBuilderBase = LogicJSONHelper.GetBool(jsonObject, "availableInBuilderBase");

			DoAssert(availableInVillage || availableInBuilderBase, "Offer must be available in either Village or Builder Base.");

			if (availableInVillage && availableInBuilderBase)
			{
				m_villageType = LogicCalendarEventOffer.VILLAGE_TYPE_BOTH;
			}
			else
			{
				m_villageType = availableInBuilderBase ? 1 : 0;
			}
		}

		private void CheckWebStoreDeliverables()
		{
			int previousType = -1;

			for (int i = 0; i < m_deliverableBundle.GetDeliverableCount(); i++)
			{
				int type = m_deliverableBundle.GetDeliverable(i).GetDeliverableType();
				bool pass = type == 10 || type == 14 || type == 18 || type == 22;

				if (previousType != type && (pass ? previousType != -1 : previousType == 10 || previousType == 14))
				{
					RaiseFieldError("deliverables", "SC Store enabled offers can only contain single pass type as deliverable and cannot be bundled with any other deliverable type");
					return;
				}

				previousType = type;
			}
		}

		public override LogicJSONObject Save()
		{
			LogicJSONObject jsonObject = base.Save();

			SaveDeliverables(jsonObject);
			SaveClanGift(jsonObject);

			LogicCalendarEventOffer.SaveData(jsonObject, "billingPackage", m_billingPackage);
			LogicCalendarEventOffer.SaveData(jsonObject, "replaceBillingPackage", m_replaceBillingPackage);
			LogicCalendarEventOffer.SaveData(jsonObject, "pricePoint", m_pricePoint);
			LogicCalendarEventOffer.SaveData(jsonObject, "replacePricePoint", m_replacePricePoint);
			LogicCalendarEventOffer.SaveInt(jsonObject, "amountCanBePurchased", m_amountCanBePurchased, m_amountCanBePurchased != 0);
			LogicCalendarEventOffer.SaveInt(jsonObject, "priority", m_priority, m_priority != 0);
			LogicCalendarEventOffer.SaveFlag(jsonObject, "availableInVillage", m_villageType != 1);
			LogicCalendarEventOffer.SaveFlag(jsonObject, "availableInBuilderBase", m_villageType != 0);
			LogicCalendarEventOffer.SaveFlag(jsonObject, "availableTreasurePage", m_availableTreasurePage);
			LogicCalendarEventOffer.SaveFlag(jsonObject, "availableFrontPage", m_availableFrontPage);
			LogicCalendarEventOffer.SaveFlag(jsonObject, "availableCosmeticsPage", m_availableCosmeticsPage);
			LogicCalendarEventOffer.SaveFlag(jsonObject, "isGemShopOffer", m_gemShopOffer);
			LogicCalendarEventOffer.SaveInt(jsonObject, "diamondCountOverride", m_diamondCountOverride, m_diamondCountOverride >= 1);
			LogicCalendarEventOffer.SaveText(jsonObject, "tid", m_tid);
			LogicCalendarEventOffer.SaveText(jsonObject, "infoTid", m_infoTid);
			LogicCalendarEventOffer.SaveText(jsonObject, "animatedTid", m_animatedTid);
			LogicCalendarEventOffer.SaveText(jsonObject, "addInfoTid", m_addInfoTid);
			LogicCalendarEventOffer.SaveText(jsonObject, "shopItemExportName", m_shopItemExportName);
			LogicCalendarEventOffer.SaveText(jsonObject, "shopInfoItemExportName", m_shopInfoItemExportName);
			LogicCalendarEventOffer.SaveText(jsonObject, "shopItemBGTheme", m_shopItemBGTheme >= 0 ? m_shopItemBGTheme.ToString() : string.Empty);
			LogicCalendarEventOffer.SaveText(jsonObject, "shopItemBGColor", m_shopItemBGColor >= 0 ? m_shopItemBGColor.ToString() : string.Empty);
			LogicCalendarEventOffer.SaveText(jsonObject, "shopItemValueSticker", m_shopItemValueSticker >= 0 ? m_shopItemValueSticker.ToString() : string.Empty);
			LogicCalendarEventOffer.SaveInt(jsonObject, "value", m_value, m_value >= 1);
			LogicCalendarEventOffer.SaveInt(jsonObject, "linkedPackageId", m_linkedPackageId, m_linkedPackageId >= 1);
			LogicCalendarEventOffer.SaveFlag(jsonObject, "useGoldShopButton", m_useGoldShopButton);
			LogicCalendarEventOffer.SaveFlag(jsonObject, "showSpecialShopNotification", m_showSpecialShopNotification);
			LogicCalendarEventOffer.SaveFlag(jsonObject, "useRibbon", m_useRibbon);
			LogicCalendarEventOffer.SaveFlag(jsonObject, "personallyTargeted", m_personallyTargeted);

			if (m_scidEnabled)
			{
				LogicJSONObject storeObject = new LogicJSONObject(1);
				LogicJSONObject enabledObject = new LogicJSONObject(1);

				LogicCalendarEventOffer.SaveFlag(enabledObject, "Exclusive", m_scidExclusive);
				storeObject.Put("Enabled", enabledObject);
				jsonObject.Put("SupercellStore", storeObject);
			}

			return jsonObject;
		}

		private void SaveDeliverables(LogicJSONObject jsonObject)
		{
			LogicJSONArray deliverableArray = new LogicJSONArray();

			for (int i = 0; i < m_deliverableBundle.GetDeliverableCount(); i++)
			{
				LogicDeliverable deliverable = m_deliverableBundle.GetDeliverable(i);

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
			if (m_deliverableBundle.GetFirstDeliverableWithType(6) is LogicDeliverableClanGift clanGift && clanGift.GetDeliverableCount() > 0)
			{
				int gemAmount = ((LogicDeliverableResource)clanGift.GetDeliverable(0)).GetResourceAmount();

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
			return m_deliverableBundle;
		}

		public LogicBillingPackageData GetBillingPackage(int storeGroup)
		{
			return m_pricePoint != null ? m_pricePoint.GetBillingPackage(storeGroup) : m_billingPackage;
		}

		public int GetAmountCanBePurchased()
		{
			return m_amountCanBePurchased;
		}

		public int GetVillageType()
		{
			return m_villageType;
		}

		public int GetLinkedPackageId()
		{
			return m_linkedPackageId;
		}

		public bool IsAvailableFrontPage() => m_availableFrontPage;
		public bool IsAvailableTreasurePage() => m_availableTreasurePage;
		public bool IsAvailableCosmeticsPage() => m_availableCosmeticsPage;
		public bool IsPersonallyTargeted() => m_personallyTargeted;

		public LogicBillingPackageData GetReplaceBillingPackage(int storeGroup)
		{
			return m_replacePricePoint != null ? m_replacePricePoint.GetBillingPackage(storeGroup) : m_replaceBillingPackage;
		}

		public bool IsGemShopOffer()
		{
			return m_gemShopOffer;
		}

		public bool IsScidExclusive()
		{
			return m_scidExclusive;
		}
	}
}