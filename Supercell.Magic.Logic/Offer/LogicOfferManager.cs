using Supercell.Magic.Logic.Calendar;
using Supercell.Magic.Logic.Data;
using Supercell.Magic.Logic.Helper;
using Supercell.Magic.Logic.Level;
using Supercell.Magic.Titan.Debug;
using Supercell.Magic.Titan.Json;
using Supercell.Magic.Titan.Util;

namespace Supercell.Magic.Logic.Offer
{
	public class LogicOfferManager
	{
		private LogicLevel m_level;
		private LogicJSONObject m_offerObject;
		private bool b_enabled;
		private readonly LogicArrayList<LogicOffer> m_offers;
		private readonly LogicArrayList<LogicOffer>[] m_offersForShopFrontPage = { new(), new() };
		private readonly LogicArrayList<LogicOffer>[] m_offersForShopTreasurePage = { new(), new() };
		private readonly LogicArrayList<LogicOffer>[] m_offersForShopCosmeticsPage = { new(), new() };

		public LogicOfferManager(LogicLevel level)
		{
			m_level = level;
			m_offers = new LogicArrayList<LogicOffer>();
		}

		/// <summary>The price group of the player's country decides which billing package pays for a calendar offer.</summary>
		public void Init(int storeGroup)
		{
			LogicArrayList<LogicCalendarEvent> calendarEvents = m_level.GetCalendar().GetCalendarEvents();

			for (int i = 0; i < calendarEvents.Size(); i++)
			{
				if (calendarEvents[i] is LogicCalendarEventOffer calendarEvent)
				{
					m_offers.Add(new LogicOffer(new LogicOfferConfiguration(calendarEvent, storeGroup), m_level));
				}
			}

			LogicDataTable table = LogicDataTables.GetTable(LogicDataType.GEM_BUNDLE);

			for (int i = 0; i < table.GetItemCount(); i++)
			{
				LogicGemBundleData data = (LogicGemBundleData)table.GetItemAt(i);

				if (data.IsEnabled())
				{
					m_offers.Add(new LogicOffer(new LogicOfferConfiguration(data), m_level));
				}
			}
		}

		/// <summary>Builds the offers again for a new calendar. Purchase states come from the server again; purchase counts stay.</summary>
		public void ReloadOffers(int storeGroup)
		{
			LogicJSONObject jsonObject = new LogicJSONObject();

			Save(jsonObject);
			m_offers.Clear();
			Init(storeGroup);
			Load(jsonObject);
			RefreshStatus();
			UpdateOffersForShopFrontPage(0);
			UpdateOffersForShopFrontPage(1);
		}

		/// <summary>No offer is for sale before the server sent the purchase states.</summary>
		public void SetEnabled(bool enabled)
		{
			b_enabled = enabled;
		}

		public void RefreshStatus()
		{
			if (m_level.GetState() == 1 && b_enabled)
			{
				for (int i = 0; i < m_offers.Size(); i++)
				{
					m_offers[i].RefreshStatus();
				}
			}
		}

		public void Tick()
		{
			if (m_level?.GetState() == 1)
			{
				UpdateOffersForShopFrontPage(0);
				UpdateOffersForShopFrontPage(1);
			}
		}

		// 0x100E08058. These are exclusive buckets, in this order.
		public void UpdateOffersForShopFrontPage(int village)
		{
			var front = m_offersForShopFrontPage[village];
			var treasure = m_offersForShopTreasurePage[village];
			var cosmetics = m_offersForShopCosmeticsPage[village];
			front.Clear();
			treasure.Clear();
			cosmetics.Clear();

			for (int i = 0; i < m_offers.Size(); i++)
			{
				LogicOffer offer = m_offers[i];
				LogicOfferConfiguration config = offer.GetConfiguration();
				if (config.GetVillageType() != -1 && config.GetVillageType() != village || !ShouldShowOfferInShop(offer))
					continue;

				if (config.IsAvailableFrontPage())
					front.Add(offer);
				else if (config.IsAvailableTreasurePage())
					treasure.Add(offer);
				else if (config.IsAvailableCosmeticsPage())
					cosmetics.Add(offer);
			}
		}

		public bool ShouldShowOfferInShop(LogicOffer offer)
		{
			LogicOfferConfiguration config = offer.GetConfiguration();
			if (!offer.IsAvailable() || offer.GetState() == 3 || offer.GetState() == 4 || offer.IsScidExclusiveOffer() ||
				config.IsPersonallyTargeted() && !m_level.GetShopPersonalisation())
				return false;

			LogicDeliverableBundle bundle = offer.GetDeliverableBundle();
			if (bundle == null)
				return false;

			bool combined = bundle.GetFirstDeliverableWithType(18) != null;
			if (combined || bundle.GetFirstDeliverableWithType(10) != null)
			{
				var manager = m_level.GetBattlePassManager();
				if (!offer.IsChronosOffer() || manager.HasPremiumSeasonAccess() || !manager.ShouldShowPremiumSeasonPurchase() ||
					config.GetReplaceBillingPackage() == null && HasBattlePassDiscountOffer())
					return false;
			}

			if (combined || bundle.GetFirstDeliverableWithType(14) != null)
			{
				var manager = m_level.GetProgressTrackEventManager();
				if (!offer.IsChronosOffer() || !manager.ShouldShowPremiumEventPurchase())
					return false;
			}

			if (bundle.GetFirstDeliverableWithType(17)?.GetData() is LogicVillagerApprenticeData data)
			{
				var apprentice = m_level.GetVillagerApprenticeManager().GetApprentice(data.GetApprenticeType());
				if (apprentice == null || apprentice.GetLevel() >= 0 ||
					data.GetRequiredTownHallLevel(apprentice.GetLevel() + 1) > m_level.GetTownHallLevel(0))
					return false;
			}

			return true;
		}

		public LogicOffer GetTownHallUpgradeOffer()
		{
			LogicCalendarEventGenericTest test = m_level.GetCalendar().GetActiveTestForKey("test-highlight-th-upgrade-offer");
			if (test == null)
				return null;

			for (int i = 0; i < m_offers.Size(); i++)
			{
				LogicOffer offer = m_offers[i];
				if (ShouldShowOfferInShop(offer))
				{
					int id = offer.IsChronosOffer() ? offer.GetOriginalId() : offer.GetBillingPackageGlobalId();
					if (test.HasBooleanConfigProperty(id.ToString(System.Globalization.CultureInfo.InvariantCulture)))
						return offer;
				}
			}

			return null;
		}

		public bool HasBattlePassDiscountOffer()
		{
			for (int i = 0; i < m_offers.Size(); i++)
			{
				LogicOffer offer = m_offers[i];
				LogicDeliverableBundle bundle = offer.GetDeliverableBundle();
				if (bundle?.GetDeliverableCount() == 1 && offer.GetConfiguration().GetReplaceBillingPackage() != null &&
					(bundle.GetFirstDeliverableWithType(10) != null || bundle.GetFirstDeliverableWithType(22) != null))
					return true;
			}

			return false;
		}

		public bool HasChronosOffersForShopFrontPage(int village)
		{
			var offers = GetOffersForShopFrontPage(village);
			for (int i = 0; offers != null && i < offers.Size(); i++)
				if (offers[i].IsChronosOffer())
					return true;

			return false;
		}

		public LogicArrayList<LogicOffer> GetOffersForShopFrontPage(int village) => b_enabled ? m_offersForShopFrontPage[village] : null;
		public LogicArrayList<LogicOffer> GetOffersForShopTreasurePage(int village) => b_enabled ? m_offersForShopTreasurePage[village] : null;
		public LogicArrayList<LogicOffer> GetOffersForShopCosmeticsPage(int village) => b_enabled ? m_offersForShopCosmeticsPage[village] : null;

		public LogicArrayList<LogicOffer> GetActiveOffers()
		{
			return b_enabled ? m_offers : null;
		}

		public LogicArrayList<LogicOffer> GetOffers()
		{
			return m_offers;
		}

		/// <summary>Linked offers replace each other. Once one of them is bought out, the whole group is gone.</summary>
		public bool GetLinkedPackagesBoughtOut(int linkedPackageId)
		{
			for (int i = 0; i < m_offers.Size(); i++)
			{
				if (m_offers[i].GetConfiguration().GetLinkedPackageId() == linkedPackageId && m_offers[i].GetRemainingNumberAvailable() == 0)
				{
					return true;
				}
			}

			return false;
		}

		public bool IsEarliestAvailableLinkedPackage(LogicOffer offer)
		{
			for (int i = 0; i < m_offers.Size(); i++)
			{
				if (m_offers[i] == offer)
				{
					return true;
				}

				if (m_offers[i].GetConfiguration().GetLinkedPackageId() == offer.GetConfiguration().GetLinkedPackageId() && m_offers[i].IsAvailable())
				{
					return false;
				}
			}

			return false;
		}

		public void Destruct()
		{
			m_level = null;
		}

		public void Load(LogicJSONObject root)
		{
			LogicJSONObject jsonObject = root.GetJSONObject("offer");

			if (jsonObject != null)
			{
				m_offerObject = jsonObject;

				LogicJSONArray offerArray = jsonObject.GetJSONArray("offers");

				if (offerArray != null)
				{
					for (int i = 0; i < offerArray.Size(); i++)
					{
						LogicJSONObject obj = offerArray.Get(i) as LogicJSONObject;

						if (obj != null)
						{
							int data = LogicJSONHelper.GetInt(obj, "data", -1);

							if (data != -1)
							{
								LogicOffer offer = GetOffer(data);

								if (offer != null)
								{
									offer.Load(obj);
								}
							}
						}
						else
						{
							Debugger.Warning("LogicOfferManager::load - Offer is nullptr!");
						}
					}
				}
			}
		}

		public void Save(LogicJSONObject root)
		{
			if (m_offerObject != null && m_level.GetState() != 1)
			{
				root.Put("offer", m_offerObject);
			}
			else
			{
				LogicJSONObject jsonObject = new LogicJSONObject();
				LogicJSONArray offerArray = new LogicJSONArray();

				for (int i = 0; i < m_offers.Size(); i++)
				{
					LogicJSONObject obj = m_offers[i].Save();

					if (obj != null)
					{
						offerArray.Add(obj);
					}
				}

				if (m_offerObject != null)
				{
					LogicJSONArray oldArray = m_offerObject.GetJSONArray("offers");

					if (oldArray != null)
					{
						for (int i = 0; i < oldArray.Size(); i++)
						{
							LogicJSONObject obj = oldArray.Get(i) as LogicJSONObject;

							if (obj != null)
							{
								int data = LogicJSONHelper.GetInt(obj, "data", -1);

								if (GetOffer(data) == null)
								{
									offerArray.Add(obj);
								}
							}
						}
					}
				}

				jsonObject.Put("offers", offerArray);
				root.Put("offer", jsonObject);
			}
		}

		public LogicOffer GetOffer(int uid)
		{
			for (int i = 0; i < m_offers.Size(); i++)
			{
				if (m_offers[i].GetUid() == uid)
				{
					return m_offers[i];
				}
			}

			return null;
		}
	}
}