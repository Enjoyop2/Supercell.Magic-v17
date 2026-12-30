using Supercell.Magic.Logic.Avatar;
using Supercell.Magic.Logic.Data;
using Supercell.Magic.Logic.Helper;
using Supercell.Magic.Logic.Level;
using Supercell.Magic.Logic.Manager;
using Supercell.Magic.Logic.Util;
using Supercell.Magic.Titan.Json;
using Supercell.Magic.Titan.Util;

namespace Supercell.Magic.Logic.Calendar
{
	/// <summary>v17.360.13 LogicCalendarEventProgressTrack: an event with its own resource, a track of rewards and a shop that stays open longer.</summary>
	public class LogicCalendarEventProgressTrack : LogicCalendarEvent
	{
		public const int EVENT_TYPE = 30;

		private const int DAY = 86400;
		private const int SEASON_BANK_VARIABLE = 39;
		private const int GEM_DONATION_VARIABLE = 40;
		private const int BUILDER_SEASON_BANK_VARIABLE = 122;

		private int m_progressTrackEndTime;
		private int m_minTownHallLevel;
		private int m_costForTierUnlock;
		private bool m_hasPremiumRewards;
		private int m_extraTokenRewardAmount;
		private int m_lootBonusTroopPercentage;
		private int m_bonusLootPctInLegendLeague;
		private int m_freeSuperTroopTrainingBoostPct;
		private int m_passiveEventResourcePerDay;
		private int m_passiveEventResourceMax;
		private int m_extraSoftCurrencyOnEventPassPurchase;
		private bool m_useMiniPass;
		private bool m_resourceScalingEnabled;

		private LogicData m_lootBonusTroop;
		private LogicData m_tombstoneClass;

		private LogicCalendarInlineFile m_tutorialCsv;
		private LogicCalendarFile m_trackProgressSound;
		private LogicCalendarFile m_trackMilestoneReachedSound;
		private LogicCalendarFile m_eventPassPurchaseSound;
		private LogicCalendarFile m_lootResourceSound;
		private LogicCalendarFile m_collectResourceSound;
		private LogicCalendarFile m_buildingSelectedSound;

		private readonly LogicArrayList<LogicData> m_shopItems = new LogicArrayList<LogicData>();
		private readonly LogicArrayList<int> m_shopItemAmounts = new LogicArrayList<int>();
		private readonly LogicArrayList<int> m_shopItemMaxBuys = new LogicArrayList<int>();
		private readonly LogicArrayList<int> m_shopItemCosts = new LogicArrayList<int>();

		private readonly LogicArrayList<int> m_tierScores = new LogicArrayList<int>();
		private readonly LogicArrayList<int> m_extraTokenResourceCosts = new LogicArrayList<int>();
		private readonly LogicArrayList<LogicDataSlot> m_freeTierRewards = new LogicArrayList<LogicDataSlot>();
		private readonly LogicArrayList<LogicDataSlot> m_premiumTierRewards = new LogicArrayList<LogicDataSlot>();

		// The units and super licences among the rewards, and where they are.
		private readonly LogicArrayList<LogicData> m_combatItemRewards = new LogicArrayList<LogicData>();
		private readonly LogicArrayList<int> m_combatItemRewardTiers = new LogicArrayList<int>();
		private readonly LogicArrayList<bool> m_combatItemRewardPremiums = new LogicArrayList<bool>();
		private readonly LogicArrayList<LogicSuperLicenceData> m_superLicenceRewards = new LogicArrayList<LogicSuperLicenceData>();
		private readonly LogicArrayList<int> m_superLicenceRewardTiers = new LogicArrayList<int>();
		private readonly LogicArrayList<bool> m_superLicenceRewardPremiums = new LogicArrayList<bool>();

		private readonly LogicArrayList<LogicData> m_lootableBuildingClasses = new LogicArrayList<LogicData>();
		private readonly LogicArrayList<LogicData> m_lootableBuildingTypes = new LogicArrayList<LogicData>();
		private readonly LogicArrayList<LogicData> m_lootableBuildingTypes2 = new LogicArrayList<LogicData>();

		private readonly LogicArrayList<int> m_lootCycleLengthDays = new LogicArrayList<int>();
		private readonly LogicArrayList<int> m_lootCycleNumLootableBuildings = new LogicArrayList<int>();
		private readonly LogicArrayList<int> m_lootCycleTotalResourceAmounts = new LogicArrayList<int>();
		private readonly LogicArrayList<int> m_lootCycleResourceAmountsStars1 = new LogicArrayList<int>();
		private readonly LogicArrayList<int> m_lootCycleResourceAmountsStars2 = new LogicArrayList<int>();
		private readonly LogicArrayList<int> m_lootCycleResourceAmountsStars3 = new LogicArrayList<int>();

		public override void Destruct()
		{
			base.Destruct();

			m_freeTierRewards.Clear();
			m_premiumTierRewards.Clear();
			m_tutorialCsv = null;
		}

		public override void Load(LogicJSONObject jsonObject)
		{
			base.Load(jsonObject);

			m_lootBonusTroopPercentage = LogicJSONHelper.GetInt(jsonObject, "lootBonusTroopPercentage", 0);
			m_bonusLootPctInLegendLeague = LogicJSONHelper.GetInt(jsonObject, "bonusLootPctInLegendLeague", 0);
			m_freeSuperTroopTrainingBoostPct = LogicJSONHelper.GetInt(jsonObject, "freeSuperTroopTrainingBoostPct", 0);
			m_passiveEventResourcePerDay = LogicJSONHelper.GetInt(jsonObject, "passiveEventResourcePerDay", 0);
			m_passiveEventResourceMax = LogicJSONHelper.GetInt(jsonObject, "passiveEventResourceMax", 0);
			m_useMiniPass = LogicJSONHelper.GetBool(jsonObject, "useMiniPass");
			m_resourceScalingEnabled = LogicJSONHelper.GetBool(jsonObject, "resourceScalingEnabled");

			LoadCustom(jsonObject);
		}

		private void LoadCustom(LogicJSONObject jsonObject)
		{
			int endNotificationHours = LogicDataTables.GetGlobals().GetProgressTrackEventEndNotificationPeriodHours();

			m_progressTrackEndTime = LogicCalendarEvent.ConvertStringToTimestamp(LogicJSONHelper.GetString(jsonObject, "progressTrackEndTime"), true);

			DoFieldAssert(GetStartTime() < m_progressTrackEndTime, "progressTrackEndTime", "Progress track end time must be after event start time.");
			DoFieldAssert(m_progressTrackEndTime <= GetEndTime(), "progressTrackEndTime",
							   "Progress track end time must be before or same as event end time.");
			DoFieldAssert(GetVisibleEndTime() >= GetEndTime() + 3600 * endNotificationHours, "visibleEndTime",
							   string.Format("Visible end time must be at least {0} hours after event end time.", endNotificationHours));

			m_minTownHallLevel = LogicJSONHelper.GetInt(jsonObject, "minTownHallLevel", 1) - 1;
			m_costForTierUnlock = LogicJSONHelper.GetInt(jsonObject, "costForTierUnlock", 100);

			LoadShopItems(jsonObject.GetJSONArray("shopItems"));
			LoadRewardTiers(jsonObject.GetJSONArray("rewardTiers"));
			LogicJSONHelper.CopyIntArray(jsonObject.GetJSONArray("extraTokenResourceCost"), m_extraTokenResourceCosts);

			AddCombatItemRewards(m_premiumTierRewards, LogicDataType.CHARACTER, true);
			AddCombatItemRewards(m_freeTierRewards, LogicDataType.CHARACTER, false);
			AddCombatItemRewards(m_premiumTierRewards, LogicDataType.SPELL, true);
			AddCombatItemRewards(m_freeTierRewards, LogicDataType.SPELL, false);

			for (int i = 0; i < m_combatItemRewards.Size(); i++)
			{
				AddEnabledData(m_combatItemRewards[i]);
			}

			AddSuperLicenceRewards(m_premiumTierRewards, true);
			AddSuperLicenceRewards(m_freeTierRewards, false);

			m_extraTokenRewardAmount = LogicJSONHelper.GetInt(jsonObject, "extraTokenRewardAmount", 0);

			LogicJSONObject tutorialObject = jsonObject.GetJSONObject("tutorialCsv");

			if (tutorialObject != null)
			{
				m_tutorialCsv = new LogicCalendarInlineFile(tutorialObject);
			}

			LogicCalendarEventProgressTrack.LoadDataList(jsonObject, "lootableBuildingClasses", m_lootableBuildingClasses);
			LogicCalendarEventProgressTrack.LoadDataList(jsonObject, "lootableBuildingTypes", m_lootableBuildingTypes);
			LogicCalendarEventProgressTrack.LoadDataList(jsonObject, "lootableBuildingTypes2", m_lootableBuildingTypes2);
			m_lootBonusTroop = LogicJSONHelper.GetLogicData(jsonObject, "lootBonusTroop", null);
			LoadLootCycles(jsonObject.GetJSONArray("lootCycles"));

			m_extraSoftCurrencyOnEventPassPurchase = LogicJSONHelper.GetInt(jsonObject, "extraSoftCurrencyOnEventPassPurchase", 0);

			m_trackProgressSound = ParseFile(jsonObject, "trackProgressSound", "ogg", null);
			m_trackMilestoneReachedSound = ParseFile(jsonObject, "trackMilestoneReachedSound", "ogg", null);
			m_eventPassPurchaseSound = ParseFile(jsonObject, "eventPassPurchaseSound", "ogg", null);
			m_lootResourceSound = ParseFile(jsonObject, "lootResourceSound", "ogg", null);
			m_collectResourceSound = ParseFile(jsonObject, "collectResourceSound", "ogg", null);
			m_buildingSelectedSound = ParseFile(jsonObject, "buildingSelectedSound", "ogg", null);

			m_tombstoneClass = LogicJSONHelper.GetLogicData(jsonObject, "tombstoneClass", null);

			if (m_tombstoneClass != null)
			{
				AddEnabledData(m_tombstoneClass);
			}
		}

		private void LoadShopItems(LogicJSONArray shopItemArray)
		{
			for (int i = 0; shopItemArray != null && i < shopItemArray.Size(); i++)
			{
				LogicJSONObject shopItemObject = shopItemArray.GetJSONObject(i);

				if (shopItemObject == null)
				{
					continue;
				}

				LogicData data = LogicJSONHelper.GetLogicData(shopItemObject, "item");
				int amount = LogicJSONHelper.GetInt(shopItemObject, "amount");
				int maxBuys = LogicJSONHelper.GetInt(shopItemObject, "maxBuys");
				int cost = LogicJSONHelper.GetInt(shopItemObject, "cost");

				DoFieldAssert(amount > 0, "amount", "Amount must be > 0");
				DoFieldAssert(maxBuys > 0, "maxBuys", "Max buys must be > 0");
				DoFieldAssert(cost >= 0, "cost", "Cost must be >= 0");

				m_shopItems.Add(data);
				m_shopItemAmounts.Add(amount);
				m_shopItemMaxBuys.Add(maxBuys);
				m_shopItemCosts.Add(cost);
				CheckReward(data, amount);
			}
		}

		private void LoadRewardTiers(LogicJSONArray rewardTierArray)
		{
			for (int i = 0; rewardTierArray != null && i < rewardTierArray.Size(); i++)
			{
				LogicJSONObject rewardTierObject = rewardTierArray.GetJSONObject(i);
				int points = LogicJSONHelper.GetInt(rewardTierObject, "points", 0);

				DoFieldAssert(points >= 0, "rewardTiers", "Points must be more than 0 in tier " + (i + 1));
				DoFieldAssert(i == 0 || points > m_tierScores[i - 1], "rewardTiers", "Points must be higher than previous in tier " + (i + 1));

				LogicDataSlot freeReward = LoadReward(rewardTierObject, "freeReward", i);
				LogicDataSlot premiumReward = LoadReward(rewardTierObject, "premiumReward", i);

				DoFieldAssert(freeReward != null || premiumReward != null, "rewardTiers", "Either a free or premium reward must be specified in tier " + (i + 1));

				m_hasPremiumRewards |= premiumReward != null;
				m_tierScores.Add(points);
				m_freeTierRewards.Add(freeReward);
				m_premiumTierRewards.Add(premiumReward);
			}
		}

		private LogicDataSlot LoadReward(LogicJSONObject rewardTierObject, string key, int tier)
		{
			LogicData data = LogicJSONHelper.GetLogicData(rewardTierObject, key, null);

			if (data == null)
			{
				return null;
			}

			LogicDataSlot reward = new LogicDataSlot(data, LogicJSONHelper.GetInt(rewardTierObject, key + "Amount", 0));

			DoFieldAssert(reward.GetCount() > 0, "rewardTiers", string.Format("{0} amount needs to be set in tier {1}", key, tier + 1));
			CheckReward(reward);

			return reward;
		}

		private void CheckReward(LogicData data, int count)
		{
			int maxCount = int.MaxValue;

			if (data is LogicVariableData variableData)
			{
				maxCount = variableData.GetMaxValue();
				DoAssert(variableData.GetId() != LogicCalendarEventProgressTrack.GEM_DONATION_VARIABLE || count == 99, "Cannot give anything except 1 gem donation");
			}
			else if (data is LogicBoosterData boosterData)
			{
				maxCount = boosterData.GetMaxItems();
			}

			DoAssert(count <= maxCount, string.Format("Cannot give more than {0} for reward {1}", maxCount, data.GetName()));
		}

		private void CheckReward(LogicDataSlot reward)
		{
			CheckReward(reward.GetData(), reward.GetCount());

			if (reward.GetData() is LogicVariableData variableData)
			{
				DoAssert(variableData.GetId() != LogicCalendarEventProgressTrack.SEASON_BANK_VARIABLE ||
							  reward.GetCount() >= LogicDataTables.GetGlobals().GetBattlePassStartingSeasonBankSize(),
							  "Season Bank reward can't be smaller than starting season bank size");
				DoAssert(variableData.GetId() != LogicCalendarEventProgressTrack.BUILDER_SEASON_BANK_VARIABLE ||
							  reward.GetCount() >= LogicDataTables.GetGlobals().GetBattlePassStartingBuilderSeasonBankSize(),
							  "Builder Season Bank reward can't be smaller than starting season bank size");

				CheckPerkIncreases(m_freeTierRewards, reward);
				CheckPerkIncreases(m_premiumTierRewards, reward);
			}
		}

		private void CheckPerkIncreases(LogicArrayList<LogicDataSlot> previousRewards, LogicDataSlot reward)
		{
			for (int i = 0; i < previousRewards.Size(); i++)
			{
				LogicDataSlot previousReward = previousRewards[i];

				DoAssert(previousReward == null || previousReward.GetData() != reward.GetData() || reward.GetCount() > previousReward.GetCount(),
							  string.Format("Giving perk of {0} {1} when more or the same amount has been previously given", reward.GetData().GetName(), reward.GetCount()));
			}
		}

		private void AddCombatItemRewards(LogicArrayList<LogicDataSlot> rewards, LogicDataType dataType, bool premium)
		{
			for (int i = 0; i < rewards.Size(); i++)
			{
				if (rewards[i] != null && rewards[i].GetData().GetDataType() == dataType)
				{
					m_combatItemRewards.Add(rewards[i].GetData());
					m_combatItemRewardTiers.Add(i);
					m_combatItemRewardPremiums.Add(premium);
				}
			}
		}

		private void AddSuperLicenceRewards(LogicArrayList<LogicDataSlot> rewards, bool premium)
		{
			for (int i = 0; i < rewards.Size(); i++)
			{
				if (rewards[i]?.GetData() is LogicSuperLicenceData licence)
				{
					m_superLicenceRewards.Add(licence);
					m_superLicenceRewardTiers.Add(i);
					m_superLicenceRewardPremiums.Add(premium);
				}
			}
		}

		private void LoadLootCycles(LogicJSONArray lootCycleArray)
		{
			for (int i = 0; lootCycleArray != null && i < lootCycleArray.Size(); i++)
			{
				LogicJSONObject lootCycleObject = lootCycleArray.GetJSONObject(i);

				m_lootCycleLengthDays.Add(LogicJSONHelper.GetInt(lootCycleObject, "cycleLengthDays"));
				m_lootCycleNumLootableBuildings.Add(LogicJSONHelper.GetInt(lootCycleObject, "numLootableBuildings", 0));
				m_lootCycleTotalResourceAmounts.Add(LogicJSONHelper.GetInt(lootCycleObject, "totalResourceAmount", 0));
				m_lootCycleResourceAmountsStars1.Add(LogicJSONHelper.GetInt(lootCycleObject, "resourceAmountStars1", 0));
				m_lootCycleResourceAmountsStars2.Add(LogicJSONHelper.GetInt(lootCycleObject, "resourceAmountStars2", 0));
				m_lootCycleResourceAmountsStars3.Add(LogicJSONHelper.GetInt(lootCycleObject, "resourceAmountStars3", 0));
			}
		}

		private static void LoadDataList(LogicJSONObject jsonObject, string key, LogicArrayList<LogicData> list)
		{
			LogicJSONArray array = jsonObject.GetJSONArray(key);

			for (int i = 0; array != null && i < array.Size(); i++)
			{
				list.Add(LogicJSONHelper.GetDataFromArray(array, i));
			}
		}

		public override LogicJSONObject Save()
		{
			LogicJSONObject jsonObject = base.Save();

			jsonObject.Put("lootBonusTroopPercentage", new LogicJSONNumber(m_lootBonusTroopPercentage));
			jsonObject.Put("bonusLootPctInLegendLeague", new LogicJSONNumber(m_bonusLootPctInLegendLeague));
			jsonObject.Put("freeSuperTroopTrainingBoostPct", new LogicJSONNumber(m_freeSuperTroopTrainingBoostPct));
			jsonObject.Put("passiveEventResourcePerDay", new LogicJSONNumber(m_passiveEventResourcePerDay));
			jsonObject.Put("passiveEventResourceMax", new LogicJSONNumber(m_passiveEventResourceMax));
			jsonObject.Put("useMiniPass", new LogicJSONBoolean(m_useMiniPass));
			jsonObject.Put("resourceScalingEnabled", new LogicJSONBoolean(m_resourceScalingEnabled));

			SaveCustom(jsonObject);
			return jsonObject;
		}

		private void SaveCustom(LogicJSONObject jsonObject)
		{
			jsonObject.Put("progressTrackEndTime", new LogicJSONString(LogicCalendarEvent.ConvertTimestampToString(m_progressTrackEndTime)));
			jsonObject.Put("minTownHallLevel", new LogicJSONNumber(m_minTownHallLevel + 1));
			jsonObject.Put("costForTierUnlock", new LogicJSONNumber(m_costForTierUnlock));
			jsonObject.Put("shopItems", SaveShopItems());
			jsonObject.Put("rewardTiers", SaveRewardTiers());
			jsonObject.Put("extraTokenResourceCost", LogicJSONHelper.CreateJSONArray(m_extraTokenResourceCosts));
			jsonObject.Put("extraTokenRewardAmount", new LogicJSONNumber(m_extraTokenRewardAmount));

			if (m_tutorialCsv != null)
			{
				jsonObject.Put("tutorialCsv", m_tutorialCsv.Save());
			}

			LogicCalendarEventProgressTrack.SaveDataList(jsonObject, "lootableBuildingClasses", m_lootableBuildingClasses);
			LogicCalendarEventProgressTrack.SaveDataList(jsonObject, "lootableBuildingTypes", m_lootableBuildingTypes);
			LogicCalendarEventProgressTrack.SaveDataList(jsonObject, "lootableBuildingTypes2", m_lootableBuildingTypes2);

			if (m_lootBonusTroop != null)
			{
				LogicJSONHelper.SetLogicData(jsonObject, "lootBonusTroop", m_lootBonusTroop);
			}

			if (m_lootCycleLengthDays.Size() >= 1)
			{
				jsonObject.Put("lootCycles", SaveLootCycles());
			}

			LogicCalendarEvent.SaveFile(jsonObject, "trackProgressSound", m_trackProgressSound);
			LogicCalendarEvent.SaveFile(jsonObject, "trackMilestoneReachedSound", m_trackMilestoneReachedSound);
			LogicCalendarEvent.SaveFile(jsonObject, "eventPassPurchaseSound", m_eventPassPurchaseSound);
			LogicCalendarEvent.SaveFile(jsonObject, "lootResourceSound", m_lootResourceSound);
			LogicCalendarEvent.SaveFile(jsonObject, "collectResourceSound", m_collectResourceSound);
			LogicCalendarEvent.SaveFile(jsonObject, "buildingSelectedSound", m_buildingSelectedSound);

			jsonObject.Put("extraSoftCurrencyOnEventPassPurchase", new LogicJSONNumber(m_extraSoftCurrencyOnEventPassPurchase));

			if (m_tombstoneClass != null)
			{
				LogicJSONHelper.SetLogicData(jsonObject, "tombstoneClass", m_tombstoneClass);
			}
		}

		private LogicJSONArray SaveShopItems()
		{
			LogicJSONArray shopItemArray = new LogicJSONArray(m_shopItems.Size());

			for (int i = 0; i < m_shopItems.Size(); i++)
			{
				LogicJSONObject shopItemObject = new LogicJSONObject();

				LogicJSONHelper.SetLogicData(shopItemObject, "item", m_shopItems[i]);
				shopItemObject.Put("amount", new LogicJSONNumber(m_shopItemAmounts[i]));
				shopItemObject.Put("maxBuys", new LogicJSONNumber(m_shopItemMaxBuys[i]));
				shopItemObject.Put("cost", new LogicJSONNumber(m_shopItemCosts[i]));
				shopItemArray.Add(shopItemObject);
			}

			return shopItemArray;
		}

		private LogicJSONArray SaveRewardTiers()
		{
			LogicJSONArray rewardTierArray = new LogicJSONArray(m_tierScores.Size());

			for (int i = 0; i < m_tierScores.Size(); i++)
			{
				LogicJSONObject rewardTierObject = new LogicJSONObject();

				rewardTierObject.Put("points", new LogicJSONNumber(m_tierScores[i]));
				LogicCalendarEventProgressTrack.SaveReward(rewardTierObject, "freeReward", m_freeTierRewards[i]);
				LogicCalendarEventProgressTrack.SaveReward(rewardTierObject, "premiumReward", m_premiumTierRewards[i]);
				rewardTierArray.Add(rewardTierObject);
			}

			return rewardTierArray;
		}

		private static void SaveReward(LogicJSONObject rewardTierObject, string key, LogicDataSlot reward)
		{
			if (reward != null)
			{
				LogicJSONHelper.SetLogicData(rewardTierObject, key, reward.GetData());
				rewardTierObject.Put(key + "Amount", new LogicJSONNumber(reward.GetCount()));
			}
		}

		private LogicJSONArray SaveLootCycles()
		{
			LogicJSONArray lootCycleArray = new LogicJSONArray(m_lootCycleLengthDays.Size());

			for (int i = 0; i < m_lootCycleLengthDays.Size(); i++)
			{
				LogicJSONObject lootCycleObject = new LogicJSONObject();

				lootCycleObject.Put("cycleLengthDays", new LogicJSONNumber(m_lootCycleLengthDays[i]));
				lootCycleObject.Put("numLootableBuildings", new LogicJSONNumber(m_lootCycleNumLootableBuildings[i]));
				lootCycleObject.Put("totalResourceAmount", new LogicJSONNumber(m_lootCycleTotalResourceAmounts[i]));
				lootCycleObject.Put("resourceAmountStars1", new LogicJSONNumber(m_lootCycleResourceAmountsStars1[i]));
				lootCycleObject.Put("resourceAmountStars2", new LogicJSONNumber(m_lootCycleResourceAmountsStars2[i]));
				lootCycleObject.Put("resourceAmountStars3", new LogicJSONNumber(m_lootCycleResourceAmountsStars3[i]));
				lootCycleArray.Add(lootCycleObject);
			}

			return lootCycleArray;
		}

		private static void SaveDataList(LogicJSONObject jsonObject, string key, LogicArrayList<LogicData> list)
		{
			if (list.Size() >= 1)
			{
				LogicJSONArray array = new LogicJSONArray(list.Size());

				for (int i = 0; i < list.Size(); i++)
				{
					LogicJSONHelper.AddDataToArray(array, list[i]);
				}

				jsonObject.Put(key, array);
			}
		}

		public override bool IsNeededForReplay()
		{
			return true;
		}

		public override int GetCalendarEventType()
		{
			return LogicCalendarEventProgressTrack.EVENT_TYPE;
		}

		public int GetProgressTrackEndTime()
		{
			return m_progressTrackEndTime;
		}

		public int GetCostForTierUnlock()
		{
			return m_costForTierUnlock;
		}

		public bool HasPremiumRewards()
		{
			return m_hasPremiumRewards;
		}

		public int GetExtraTokenRewardAmount()
		{
			return m_extraTokenRewardAmount;
		}

		public LogicArrayList<int> GetTierScores()
		{
			return m_tierScores;
		}

		public LogicArrayList<int> GetExtraTokenResourceCosts()
		{
			return m_extraTokenResourceCosts;
		}

		public LogicArrayList<LogicDataSlot> GetFreeTierRewards()
		{
			return m_freeTierRewards;
		}

		public LogicArrayList<LogicDataSlot> GetPremiumTierRewards()
		{
			return m_premiumTierRewards;
		}

		public LogicArrayList<LogicSuperLicenceData> GetSuperLicenceRewards()
		{
			return m_superLicenceRewards;
		}

		public LogicData GetTombstoneClass()
		{
			return m_tombstoneClass;
		}

		public LogicData GetLootBonusTroop()
		{
			return m_lootBonusTroop;
		}

		public int GetLootBonusTroopPercentage()
		{
			return m_lootBonusTroopPercentage;
		}

		public int GetBonusLootPctInLegendLeague()
		{
			return m_bonusLootPctInLegendLeague;
		}

		/// <summary>What an attack brings in the loot cycle of the day. The last cycle goes on until the event ends.</summary>
		public int GetLootForStars(int stars, int timestamp)
		{
			if (stars < 1 || m_lootCycleLengthDays.Size() == 0)
			{
				return 0;
			}

			int day = (timestamp - GetStartTime()) / LogicCalendarEventProgressTrack.DAY;
			int cycle = 0;

			for (int days = m_lootCycleLengthDays[0]; days <= day && cycle < m_lootCycleLengthDays.Size() - 1; days += m_lootCycleLengthDays[cycle])
			{
				cycle += 1;
			}

			switch (stars)
			{
				case 1:
					return m_lootCycleResourceAmountsStars1[cycle];
				case 2:
					return m_lootCycleResourceAmountsStars2[cycle];
				default:
					return m_lootCycleResourceAmountsStars3[cycle];
			}
		}

		public int GetFreeSuperTroopTrainingBoostPct()
		{
			return m_freeSuperTroopTrainingBoostPct;
		}

		public int GetPassiveEventResourcePerDay()
		{
			return m_passiveEventResourcePerDay;
		}

		public int GetPassiveEventResourceMax()
		{
			return m_passiveEventResourceMax;
		}

		public int GetExtraSoftCurrencyOnEventPassPurchase()
		{
			return m_extraSoftCurrencyOnEventPassPurchase;
		}

		public bool UseMiniPass()
		{
			return m_useMiniPass;
		}

		public bool IsResourceScalingEnabled()
		{
			return m_resourceScalingEnabled;
		}

		public bool IsActiveForPlayer(int timestamp, int townHallLevel)
		{
			return m_minTownHallLevel <= townHallLevel && GetStartTime() <= timestamp && GetEndTime() >= timestamp;
		}

		/// <summary>The units of the event stay locked until the player claims them on the track.</summary>
		public override bool IsCombatItemLockedByCalendarEvent(LogicCombatItemData data, LogicLevel level)
		{
			LogicProgressTrackEventManager manager = level.GetProgressTrackEventManager();

			if (manager.IsDebugUnlockAllCombatItems())
			{
				return false;
			}

			bool locked = false;

			for (int i = 0; i < m_combatItemRewards.Size(); i++)
			{
				if (m_combatItemRewards[i] == data)
				{
					if (manager.HasClaimedReward(m_combatItemRewardTiers[i], m_combatItemRewardPremiums[i]))
					{
						return false;
					}

					locked = true;
				}
			}

			return locked;
		}

		public override bool IsEnabled(LogicData data, LogicClientAvatar avatar = null, LogicLevel level = null)
		{
			return (level == null || level.GetProgressTrackEventManager().IsEventTrackActive()) && base.IsEnabled(data, avatar, level);
		}

		public override bool IsFreeSuperLicenceGrantedForCombatItem(LogicCombatItemData data, LogicLevel level)
		{
			LogicProgressTrackEventManager manager = level.GetProgressTrackEventManager();

			for (int i = 0; manager.IsEventTrackActive() && i < m_superLicenceRewards.Size(); i++)
			{
				if (m_superLicenceRewards[i].GetReplacement() == data && manager.HasClaimedReward(m_superLicenceRewardTiers[i], m_superLicenceRewardPremiums[i]))
				{
					return true;
				}
			}

			return false;
		}

		public override int GetFreeSuperLicenceGrantedForCombatItemEndTime(LogicCombatItemData data, LogicLevel level)
		{
			return IsFreeSuperLicenceGrantedForCombatItem(data, level) ? m_progressTrackEndTime : 0;
		}

		public LogicArrayList<LogicData> GetShopItems()
		{
			return m_shopItems;
		}

		public LogicArrayList<int> GetShopItemAmounts()
		{
			return m_shopItemAmounts;
		}

		public LogicArrayList<int> GetShopItemMaxBuys()
		{
			return m_shopItemMaxBuys;
		}

		public LogicArrayList<int> GetShopItemCosts()
		{
			return m_shopItemCosts;
		}
	}
}