namespace Supercell.Magic.Logic.Calendar
{
    using Supercell.Magic.Logic.Avatar;
    using Supercell.Magic.Logic.Battle;
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.Helper;
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Logic.Manager;
    using Supercell.Magic.Logic.Util;
    using Supercell.Magic.Titan.Json;
    using Supercell.Magic.Titan.Math;
    using Supercell.Magic.Titan.Util;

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

        private LogicJSONObject m_selectionConfig;
        private LogicSelectionConfig m_selection;
        private LogicJSONArray m_battleOptionsTriggers;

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
        private readonly LogicArrayList<int> m_shopItemIds = new LogicArrayList<int>();
        private readonly LogicArrayList<int> m_shopItemAmounts = new LogicArrayList<int>();
        private readonly LogicArrayList<int> m_shopItemMaxBuys = new LogicArrayList<int>();
        private readonly LogicArrayList<int> m_shopItemCosts = new LogicArrayList<int>();

        private readonly LogicArrayList<int> m_tierScores = new LogicArrayList<int>();
        private readonly LogicArrayList<int> m_extraTokenResourceCosts = new LogicArrayList<int>();
        private readonly LogicArrayList<LogicDataSlot> m_freeTierRewards = new LogicArrayList<LogicDataSlot>();
        private readonly LogicArrayList<LogicDataSlot> m_premiumTierRewards = new LogicArrayList<LogicDataSlot>();

        private readonly LogicArrayList<LogicData> m_combatItemRewards = new LogicArrayList<LogicData>();
        private readonly LogicArrayList<int> m_combatItemRewardTiers = new LogicArrayList<int>();
        private readonly LogicArrayList<bool> m_combatItemRewardPremiums = new LogicArrayList<bool>();
        private readonly LogicArrayList<LogicSuperLicenceData> m_superLicenceRewards = new LogicArrayList<LogicSuperLicenceData>();
        private readonly LogicArrayList<int> m_superLicenceRewardTiers = new LogicArrayList<int>();
        private readonly LogicArrayList<bool> m_superLicenceRewardPremiums = new LogicArrayList<bool>();


        private readonly LogicArrayList<int> m_lootCycleLengthDays = new LogicArrayList<int>();
        private readonly LogicArrayList<int> m_lootCycleNumLootableBuildings = new LogicArrayList<int>();
        private readonly LogicArrayList<int> m_lootCycleTotalResourceAmounts = new LogicArrayList<int>();
        private readonly LogicArrayList<int> m_lootCycleResourceAmountsStars1 = new LogicArrayList<int>();
        private readonly LogicArrayList<int> m_lootCycleResourceAmountsStars2 = new LogicArrayList<int>();
        private readonly LogicArrayList<int> m_lootCycleResourceAmountsStars3 = new LogicArrayList<int>();
        private readonly LogicArrayList<int> m_lootCycleBattleOptionPercentIncreases = new LogicArrayList<int>();
        private int m_value912 = -1; // Loot cycle of the attack.

        public override void Destruct()
        {
            base.Destruct();

            this.m_freeTierRewards.Clear();
            this.m_premiumTierRewards.Clear();
            this.m_tutorialCsv = null;
        }

        public override void Load(LogicJSONObject jsonObject)
        {
            base.Load(jsonObject);

            this.m_lootBonusTroopPercentage = jsonObject.GetJSONNumber("lootBonusTroopPercentage")?.GetIntValue() ?? 0;
            this.m_bonusLootPctInLegendLeague = jsonObject.GetJSONNumber("bonusLootPctInLegendLeague")?.GetIntValue() ?? 0;
            this.m_freeSuperTroopTrainingBoostPct = jsonObject.GetJSONNumber("freeSuperTroopTrainingBoostPct")?.GetIntValue() ?? 0;
            this.m_passiveEventResourcePerDay = jsonObject.GetJSONNumber("passiveEventResourcePerDay")?.GetIntValue() ?? 0;
            this.m_passiveEventResourceMax = jsonObject.GetJSONNumber("passiveEventResourceMax")?.GetIntValue() ?? 0;
            this.m_useMiniPass = LogicJSONHelper.GetBool(jsonObject, "useMiniPass");
            this.m_resourceScalingEnabled = LogicJSONHelper.GetBool(jsonObject, "resourceScalingEnabled");
            this.m_selectionConfig = jsonObject.GetJSONObject("selectionConfig");

            if (this.m_selectionConfig != null)
            {
                this.m_selection = new LogicSelectionConfig();
                this.m_selection.Load(this.m_selectionConfig);
            }

            this.m_battleOptionsTriggers = jsonObject.GetJSONArray("battleOptionsTriggers");

            this.LoadCustom(jsonObject);
        }

        private void LoadCustom(LogicJSONObject jsonObject)
        {
            int endNotificationHours = LogicDataTables.GetGlobals().GetProgressTrackEventEndNotificationPeriodHours();

            this.m_progressTrackEndTime = LogicCalendarEvent.ConvertStringToTimestamp(LogicJSONHelper.GetString(jsonObject, "progressTrackEndTime"), true);

            this.DoFieldAssert(this.GetStartTime() < this.m_progressTrackEndTime, "progressTrackEndTime", "Progress track end time must be after event start time.");
            this.DoFieldAssert(this.m_progressTrackEndTime <= this.GetEndTime(), "progressTrackEndTime",
                               "Progress track end time must be before or same as event end time.");
            this.DoFieldAssert(this.GetVisibleEndTime() >= this.GetEndTime() + 3600 * endNotificationHours, "visibleEndTime",
                               string.Format("Visible end time must be at least {0} hours after event end time.", endNotificationHours));

            this.m_minTownHallLevel = LogicJSONHelper.GetInt(jsonObject, "minTownHallLevel", 1) - 1;
            this.m_costForTierUnlock = LogicJSONHelper.GetInt(jsonObject, "costForTierUnlock", 100);

            this.LoadShopItems(jsonObject.GetJSONArray("shopItems"));
            this.LoadRewardTiers(jsonObject.GetJSONArray("rewardTiers"));
            LogicJSONHelper.CopyIntArray(jsonObject.GetJSONArray("extraTokenResourceCost"), this.m_extraTokenResourceCosts);

            this.AddCombatItemRewards(this.m_premiumTierRewards, LogicDataType.CHARACTER, true);
            this.AddCombatItemRewards(this.m_freeTierRewards, LogicDataType.CHARACTER, false);
            this.AddCombatItemRewards(this.m_premiumTierRewards, LogicDataType.SPELL, true);
            this.AddCombatItemRewards(this.m_freeTierRewards, LogicDataType.SPELL, false);

            for (int i = 0; i < this.m_combatItemRewards.Size(); i++)
            {
                this.AddEnabledData(this.m_combatItemRewards[i]);
            }

            this.AddSuperLicenceRewards(this.m_premiumTierRewards, true);
            this.AddSuperLicenceRewards(this.m_freeTierRewards, false);

            this.m_extraTokenRewardAmount = LogicJSONHelper.GetInt(jsonObject, "extraTokenRewardAmount", 0);

            LogicJSONObject tutorialObject = jsonObject.GetJSONObject("tutorialCsv");

            if (tutorialObject != null)
            {
                this.m_tutorialCsv = new LogicCalendarInlineFile(tutorialObject);
            }

            this.m_lootBonusTroop = LogicJSONHelper.GetLogicData(jsonObject, "lootBonusTroop", null);
            this.LoadLootCycles(jsonObject.GetJSONArray("lootCycles"));

            this.m_extraSoftCurrencyOnEventPassPurchase = LogicJSONHelper.GetInt(jsonObject, "extraSoftCurrencyOnEventPassPurchase", 0);

            this.m_trackProgressSound = this.ParseFile(jsonObject, "trackProgressSound", "ogg", null);
            this.m_trackMilestoneReachedSound = this.ParseFile(jsonObject, "trackMilestoneReachedSound", "ogg", null);
            this.m_eventPassPurchaseSound = this.ParseFile(jsonObject, "eventPassPurchaseSound", "ogg", null);
            this.m_lootResourceSound = this.ParseFile(jsonObject, "lootResourceSound", "ogg", null);
            this.m_collectResourceSound = this.ParseFile(jsonObject, "collectResourceSound", "ogg", null);
            this.m_buildingSelectedSound = this.ParseFile(jsonObject, "buildingSelectedSound", "ogg", null);

            this.m_tombstoneClass = LogicJSONHelper.GetLogicData(jsonObject, "tombstoneClass", null);

            if (this.m_tombstoneClass != null)
            {
                this.AddEnabledData(this.m_tombstoneClass);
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

                LogicData data = this.LoadFieldData(shopItemObject, "item", "shopItems");

                if (data == null)
                {
                    continue;
                }

                int amount = LogicJSONHelper.GetInt(shopItemObject, "amount");
                int id = LogicJSONHelper.GetInt(shopItemObject, "id", -1);

                if (id == -1)
                {
                    id = i;
                }

                int maxBuys = LogicJSONHelper.GetInt(shopItemObject, "maxBuys");
                int cost = LogicJSONHelper.GetInt(shopItemObject, "cost");

                this.DoFieldAssert(amount > 0, "amount", "Amount must be > 0");
                this.DoFieldAssert(id >= 0, "id", "ID must be set");
                this.DoFieldAssert(maxBuys > 0, "maxBuys", "Max buys must be > 0");
                this.DoFieldAssert(cost >= 0, "cost", "Cost must be >= 0");

                this.m_shopItems.Add(data);
                this.m_shopItemIds.Add(id);
                this.m_shopItemAmounts.Add(amount);
                this.m_shopItemMaxBuys.Add(maxBuys);
                this.m_shopItemCosts.Add(cost);
                this.CheckReward(data, amount);
            }
        }

        private void LoadRewardTiers(LogicJSONArray rewardTierArray)
        {
            for (int i = 0; rewardTierArray != null && i < rewardTierArray.Size(); i++)
            {
                LogicJSONObject rewardTierObject = rewardTierArray.GetJSONObject(i);
                int points = LogicJSONHelper.GetInt(rewardTierObject, "points", 0);

                this.DoFieldAssert(points >= 0, "rewardTiers", "Points must be more than 0 in tier " + (i + 1));
                this.DoFieldAssert(i == 0 || points > this.m_tierScores[i - 1], "rewardTiers", "Points must be higher than previous in tier " + (i + 1));

                LogicDataSlot freeReward = this.LoadReward(rewardTierObject, "freeReward", i);
                LogicDataSlot premiumReward = this.LoadReward(rewardTierObject, "premiumReward", i);

                this.m_hasPremiumRewards |= premiumReward != null;
                this.m_tierScores.Add(points);
                this.m_freeTierRewards.Add(freeReward);
                this.m_premiumTierRewards.Add(premiumReward);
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

            this.DoFieldAssert(reward.GetCount() > 0, "rewardTiers", string.Format("{0} amount needs to be set in tier {1}", key, tier + 1));
            this.CheckReward(reward);

            return reward;
        }

        private void CheckReward(LogicData data, int count)
        {
            int maxCount = int.MaxValue;

            if (data is LogicVariableData variableData)
            {
                maxCount = variableData.GetMaxValue();
                this.DoAssert(variableData.GetId() != LogicCalendarEventProgressTrack.GEM_DONATION_VARIABLE || count == 99, "Cannot give anything except 1 gem donation");
            }
            else if (data is LogicBoosterData boosterData)
            {
                maxCount = boosterData.GetMaxItems();
            }

            this.DoAssert(count <= maxCount, string.Format("Cannot give more than {0} for reward {1}", maxCount, data.GetName()));
        }

        private void CheckReward(LogicDataSlot reward)
        {
            this.CheckReward(reward.GetData(), reward.GetCount());

            if (reward.GetData() is LogicVariableData variableData)
            {
                this.DoAssert(variableData.GetId() != LogicCalendarEventProgressTrack.SEASON_BANK_VARIABLE ||
                              reward.GetCount() >= LogicDataTables.GetGlobals().GetBattlePassStartingSeasonBankSize(),
                              "Season Bank reward can't be smaller than starting season bank size");
                this.DoAssert(variableData.GetId() != LogicCalendarEventProgressTrack.BUILDER_SEASON_BANK_VARIABLE ||
                              reward.GetCount() >= LogicDataTables.GetGlobals().GetBattlePassStartingBuilderSeasonBankSize(),
                              "Builder Season Bank reward can't be smaller than starting season bank size");

                this.CheckPerkIncreases(this.m_freeTierRewards, reward);
                this.CheckPerkIncreases(this.m_premiumTierRewards, reward);
            }
        }

        private void CheckPerkIncreases(LogicArrayList<LogicDataSlot> previousRewards, LogicDataSlot reward)
        {
            for (int i = 0; i < previousRewards.Size(); i++)
            {
                LogicDataSlot previousReward = previousRewards[i];

                this.DoAssert(previousReward == null || previousReward.GetData() != reward.GetData() || reward.GetCount() > previousReward.GetCount(),
                              string.Format("Giving perk of {0} {1} when more or the same amount has been previously given", reward.GetData().GetName(), reward.GetCount()));
            }
        }

        private void AddCombatItemRewards(LogicArrayList<LogicDataSlot> rewards, LogicDataType dataType, bool premium)
        {
            for (int i = 0; i < rewards.Size(); i++)
            {
                if (rewards[i] != null && rewards[i].GetData().GetDataType() == dataType)
                {
                    this.m_combatItemRewards.Add(rewards[i].GetData());
                    this.m_combatItemRewardTiers.Add(i);
                    this.m_combatItemRewardPremiums.Add(premium);
                }
            }
        }

        private void AddSuperLicenceRewards(LogicArrayList<LogicDataSlot> rewards, bool premium)
        {
            for (int i = 0; i < rewards.Size(); i++)
            {
                if (rewards[i]?.GetData() is LogicSuperLicenceData licence)
                {
                    this.m_superLicenceRewards.Add(licence);
                    this.m_superLicenceRewardTiers.Add(i);
                    this.m_superLicenceRewardPremiums.Add(premium);
                }
            }
        }

        private void LoadLootCycles(LogicJSONArray lootCycleArray)
        {
            for (int i = 0; lootCycleArray != null && i < lootCycleArray.Size(); i++)
            {
                LogicJSONObject lootCycleObject = lootCycleArray.GetJSONObject(i);

                this.m_lootCycleLengthDays.Add(LogicJSONHelper.GetInt(lootCycleObject, "cycleLengthDays"));
                this.m_lootCycleNumLootableBuildings.Add(LogicJSONHelper.GetInt(lootCycleObject, "numLootableBuildings", 0));
                this.m_lootCycleTotalResourceAmounts.Add(LogicJSONHelper.GetInt(lootCycleObject, "totalResourceAmount", 0));
                this.m_lootCycleResourceAmountsStars1.Add(LogicJSONHelper.GetInt(lootCycleObject, "resourceAmountStars1", 0));
                this.m_lootCycleResourceAmountsStars2.Add(LogicJSONHelper.GetInt(lootCycleObject, "resourceAmountStars2", 0));
                this.m_lootCycleResourceAmountsStars3.Add(LogicJSONHelper.GetInt(lootCycleObject, "resourceAmountStars3", 0));

                int battleOptionPercentIncrease = LogicJSONHelper.GetInt(lootCycleObject, "battleOptionPercentIncrease", 0);

                this.DoFieldAssert(battleOptionPercentIncrease >= 0 && battleOptionPercentIncrease <= 500, "battleOptionPercentIncrease",
                                   "Battle option percent increase must be in [0, 500].");
                this.m_lootCycleBattleOptionPercentIncreases.Add(battleOptionPercentIncrease);
            }
        }

        public override LogicJSONObject Save()
        {
            LogicJSONObject jsonObject = base.Save();

            jsonObject.Put("lootBonusTroopPercentage", new LogicJSONNumber(this.m_lootBonusTroopPercentage));
            jsonObject.Put("bonusLootPctInLegendLeague", new LogicJSONNumber(this.m_bonusLootPctInLegendLeague));
            jsonObject.Put("freeSuperTroopTrainingBoostPct", new LogicJSONNumber(this.m_freeSuperTroopTrainingBoostPct));
            jsonObject.Put("passiveEventResourcePerDay", new LogicJSONNumber(this.m_passiveEventResourcePerDay));
            jsonObject.Put("passiveEventResourceMax", new LogicJSONNumber(this.m_passiveEventResourceMax));
            jsonObject.Put("useMiniPass", new LogicJSONBoolean(this.m_useMiniPass));
            jsonObject.Put("resourceScalingEnabled", new LogicJSONBoolean(this.m_resourceScalingEnabled));

            if (this.m_selectionConfig != null)
            {
                jsonObject.Put("selectionConfig", this.m_selectionConfig);
            }

            this.SaveCustom(jsonObject);
            return jsonObject;
        }

        private void SaveCustom(LogicJSONObject jsonObject)
        {
            jsonObject.Put("progressTrackEndTime", new LogicJSONString(LogicCalendarEvent.ConvertTimestampToString(this.m_progressTrackEndTime)));
            jsonObject.Put("minTownHallLevel", new LogicJSONNumber(this.m_minTownHallLevel + 1));
            jsonObject.Put("costForTierUnlock", new LogicJSONNumber(this.m_costForTierUnlock));
            jsonObject.Put("shopItems", this.SaveShopItems());
            jsonObject.Put("rewardTiers", this.SaveRewardTiers());
            jsonObject.Put("extraTokenResourceCost", LogicJSONHelper.CreateJSONArray(this.m_extraTokenResourceCosts));
            jsonObject.Put("extraTokenRewardAmount", new LogicJSONNumber(this.m_extraTokenRewardAmount));

            if (this.m_tutorialCsv != null)
            {
                jsonObject.Put("tutorialCsv", this.m_tutorialCsv.Save());
            }

            if (this.m_lootBonusTroop != null)
            {
                LogicJSONHelper.SetLogicData(jsonObject, "lootBonusTroop", this.m_lootBonusTroop);
            }

            if (this.m_lootCycleLengthDays.Size() >= 1)
            {
                jsonObject.Put("lootCycles", this.SaveLootCycles());
            }

            LogicCalendarEvent.SaveFile(jsonObject, "trackProgressSound", this.m_trackProgressSound);
            LogicCalendarEvent.SaveFile(jsonObject, "trackMilestoneReachedSound", this.m_trackMilestoneReachedSound);
            LogicCalendarEvent.SaveFile(jsonObject, "eventPassPurchaseSound", this.m_eventPassPurchaseSound);
            LogicCalendarEvent.SaveFile(jsonObject, "lootResourceSound", this.m_lootResourceSound);
            LogicCalendarEvent.SaveFile(jsonObject, "collectResourceSound", this.m_collectResourceSound);
            LogicCalendarEvent.SaveFile(jsonObject, "buildingSelectedSound", this.m_buildingSelectedSound);

            jsonObject.Put("extraSoftCurrencyOnEventPassPurchase", new LogicJSONNumber(this.m_extraSoftCurrencyOnEventPassPurchase));

            if (this.m_tombstoneClass != null)
            {
                LogicJSONHelper.SetLogicData(jsonObject, "tombstoneClass", this.m_tombstoneClass);
            }

            if (this.m_battleOptionsTriggers != null && this.m_battleOptionsTriggers.Size() >= 1)
            {
                jsonObject.Put("battleOptionsTriggers", this.m_battleOptionsTriggers);
            }
        }

        private LogicJSONArray SaveShopItems()
        {
            LogicJSONArray shopItemArray = new LogicJSONArray(this.m_shopItems.Size());

            for (int i = 0; i < this.m_shopItems.Size(); i++)
            {
                LogicJSONObject shopItemObject = new LogicJSONObject();

                LogicJSONHelper.SetLogicData(shopItemObject, "item", this.m_shopItems[i]);
                shopItemObject.Put("amount", new LogicJSONNumber(this.m_shopItemAmounts[i]));
                shopItemObject.Put("id", new LogicJSONNumber(this.m_shopItemIds[i]));
                shopItemObject.Put("maxBuys", new LogicJSONNumber(this.m_shopItemMaxBuys[i]));
                shopItemObject.Put("cost", new LogicJSONNumber(this.m_shopItemCosts[i]));
                shopItemArray.Add(shopItemObject);
            }

            return shopItemArray;
        }

        private LogicJSONArray SaveRewardTiers()
        {
            LogicJSONArray rewardTierArray = new LogicJSONArray(this.m_tierScores.Size());

            for (int i = 0; i < this.m_tierScores.Size(); i++)
            {
                LogicJSONObject rewardTierObject = new LogicJSONObject();

                rewardTierObject.Put("points", new LogicJSONNumber(this.m_tierScores[i]));
                LogicCalendarEventProgressTrack.SaveReward(rewardTierObject, "freeReward", this.m_freeTierRewards[i]);
                LogicCalendarEventProgressTrack.SaveReward(rewardTierObject, "premiumReward", this.m_premiumTierRewards[i]);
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
            LogicJSONArray lootCycleArray = new LogicJSONArray(this.m_lootCycleLengthDays.Size());

            for (int i = 0; i < this.m_lootCycleLengthDays.Size(); i++)
            {
                LogicJSONObject lootCycleObject = new LogicJSONObject();

                lootCycleObject.Put("cycleLengthDays", new LogicJSONNumber(this.m_lootCycleLengthDays[i]));
                lootCycleObject.Put("numLootableBuildings", new LogicJSONNumber(this.m_lootCycleNumLootableBuildings[i]));
                lootCycleObject.Put("totalResourceAmount", new LogicJSONNumber(this.m_lootCycleTotalResourceAmounts[i]));
                lootCycleObject.Put("resourceAmountStars1", new LogicJSONNumber(this.m_lootCycleResourceAmountsStars1[i]));
                lootCycleObject.Put("resourceAmountStars2", new LogicJSONNumber(this.m_lootCycleResourceAmountsStars2[i]));
                lootCycleObject.Put("resourceAmountStars3", new LogicJSONNumber(this.m_lootCycleResourceAmountsStars3[i]));
                lootCycleObject.Put("battleOptionPercentIncrease", new LogicJSONNumber(this.m_lootCycleBattleOptionPercentIncreases[i]));
                lootCycleArray.Add(lootCycleObject);
            }

            return lootCycleArray;
        }

        public override LogicJSONArray GetBattleOptionsSlots(int pull)
        {
            for (int i = 0; this.m_battleOptionsTriggers != null && i < this.m_battleOptionsTriggers.Size(); i++)
            {
                LogicJSONObject triggerObject = this.m_battleOptionsTriggers.GetJSONObject(i);

                if (triggerObject != null && LogicJSONHelper.GetInt(triggerObject, "targetTrigger", 0) == pull)
                {
                    return triggerObject.GetJSONArray("slots");
                }
            }

            return null;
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
            return this.m_progressTrackEndTime;
        }

        public int GetCostForTierUnlock()
        {
            return this.m_costForTierUnlock;
        }

        public bool HasPremiumRewards()
        {
            return this.m_hasPremiumRewards;
        }

        public int GetExtraTokenRewardAmount()
        {
            return this.m_extraTokenRewardAmount;
        }

        public LogicArrayList<int> GetTierScores()
        {
            return this.m_tierScores;
        }

        public LogicArrayList<int> GetExtraTokenResourceCosts()
        {
            return this.m_extraTokenResourceCosts;
        }

        public LogicArrayList<LogicDataSlot> GetFreeTierRewards()
        {
            return this.m_freeTierRewards;
        }

        public LogicArrayList<LogicDataSlot> GetPremiumTierRewards()
        {
            return this.m_premiumTierRewards;
        }

        public LogicArrayList<LogicSuperLicenceData> GetSuperLicenceRewards()
        {
            return this.m_superLicenceRewards;
        }

        public LogicData GetTombstoneClass()
        {
            return this.m_tombstoneClass;
        }

        public LogicData GetLootBonusTroop()
        {
            return this.m_lootBonusTroop;
        }

        public int GetLootBonusTroopPercentage()
        {
            return this.m_lootBonusTroopPercentage;
        }

        public int GetBonusLootPctInLegendLeague()
        {
            return this.m_bonusLootPctInLegendLeague;
        }

        private int GetLootCycle(int timestamp)
        {
            if (this.m_lootCycleLengthDays.Size() == 0)
            {
                return -1;
            }

            int day = (timestamp - this.GetStartTime()) / LogicCalendarEventProgressTrack.DAY;
            int cycle = 0;

            for (int days = this.m_lootCycleLengthDays[0]; days <= day && cycle < this.m_lootCycleLengthDays.Size() - 1; days += this.m_lootCycleLengthDays[cycle])
            {
                cycle += 1;
            }

            return cycle;
        }

        public void InitLootCycle(int timestamp)
        {
            this.m_value912 = this.GetLootCycle(timestamp);
        }

        public override int GetBattleOptionPercentIncrease(int matchType, LogicBattleLog battleLog)
        {
            if ((uint) this.m_value912 >= this.m_lootCycleBattleOptionPercentIncreases.Size())
            {
                return 0;
            }

            int percent = LogicMath.Clamp(this.m_lootCycleBattleOptionPercentIncreases[this.m_value912], 0, 500);

            if (matchType is 10 or 15)
            {
                percent += (LogicMath.Clamp(this.m_bonusLootPctInLegendLeague, 0, 1000) * (percent + 100) + 50) / 100;
            }

            if (this.m_lootBonusTroop != null && this.m_lootBonusTroopPercentage >= 1 && battleLog != null && battleLog.IsDeployed(this.m_lootBonusTroop))
            {
                percent += (LogicMath.Clamp(this.m_lootBonusTroopPercentage, 0, 1000) * (percent + 100) + 50) / 100;
            }

            return percent;
        }

        public int GetTotalResourceAmount(int timestamp)
        {
            int cycle = this.GetLootCycle(timestamp);
            return cycle != -1 && this.m_lootCycleNumLootableBuildings[cycle] >= 1 ? this.m_lootCycleTotalResourceAmounts[cycle] : 0;
        }

        public LogicSelectionConfig GetSelectionConfig()
        {
            return this.m_selection;
        }

        public int GetLootForStars(int stars, int timestamp)
        {
            int cycle = this.GetLootCycle(timestamp);

            if (stars < 1 || cycle == -1)
            {
                return 0;
            }

            switch (stars)
            {
                case 1:
                    return this.m_lootCycleResourceAmountsStars1[cycle];
                case 2:
                    return this.m_lootCycleResourceAmountsStars2[cycle];
                default:
                    return this.m_lootCycleResourceAmountsStars3[cycle];
            }
        }

        public int GetFreeSuperTroopTrainingBoostPct()
        {
            return this.m_freeSuperTroopTrainingBoostPct;
        }

        public int GetPassiveEventResourcePerDay()
        {
            return this.m_passiveEventResourcePerDay;
        }

        public int GetPassiveEventResourceMax()
        {
            return this.m_passiveEventResourceMax;
        }

        public int GetExtraSoftCurrencyOnEventPassPurchase()
        {
            return this.m_extraSoftCurrencyOnEventPassPurchase;
        }

        public bool UseMiniPass()
        {
            return this.m_useMiniPass;
        }

        public bool IsResourceScalingEnabled()
        {
            return this.m_resourceScalingEnabled;
        }

        public bool IsActiveForPlayer(int timestamp, int townHallLevel)
        {
            return this.m_minTownHallLevel <= townHallLevel && this.GetStartTime() <= timestamp && this.GetEndTime() >= timestamp;
        }

        public override bool IsCombatItemLockedByCalendarEvent(LogicCombatItemData data, LogicLevel level)
        {
            LogicProgressTrackEventManager manager = level.GetProgressTrackEventManager();

            if (manager.IsDebugUnlockAllCombatItems())
            {
                return false;
            }

            bool locked = false;

            for (int i = 0; i < this.m_combatItemRewards.Size(); i++)
            {
                if (this.m_combatItemRewards[i] == data)
                {
                    if (manager.HasClaimedReward(this.m_combatItemRewardTiers[i], this.m_combatItemRewardPremiums[i]))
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

            for (int i = 0; manager.IsEventTrackActive() && i < this.m_superLicenceRewards.Size(); i++)
            {
                if (this.m_superLicenceRewards[i].GetReplacement() == data && manager.HasClaimedReward(this.m_superLicenceRewardTiers[i], this.m_superLicenceRewardPremiums[i]))
                {
                    return true;
                }
            }

            return false;
        }

        public override int GetFreeSuperLicenceGrantedForCombatItemEndTime(LogicCombatItemData data, LogicLevel level)
        {
            return this.IsFreeSuperLicenceGrantedForCombatItem(data, level) ? this.m_progressTrackEndTime : 0;
        }

        public LogicData GetEventShopItem(int id)
        {
            int idx = this.GetEventShopItemIndex(id);
            return idx != -1 ? this.m_shopItems[idx] : null;
        }

        public int GetEventShopItemAmount(int id)
        {
            int idx = this.GetEventShopItemIndex(id);
            return idx != -1 ? this.m_shopItemAmounts[idx] : 0;
        }

        public int GetEventShopItemPurchaseCount(int id)
        {
            int idx = this.GetEventShopItemIndex(id);
            return idx != -1 ? this.m_shopItemMaxBuys[idx] : 0;
        }

        public int GetEventShopItemCost(int id)
        {
            int idx = this.GetEventShopItemIndex(id);
            return idx != -1 ? this.m_shopItemCosts[idx] : 0;
        }

        private int GetEventShopItemIndex(int id)
        {
            for (int i = 0; i < this.m_shopItemIds.Size(); i++)
            {
                if (this.m_shopItemIds[i] == id)
                {
                    return i;
                }
            }

            return -1;
        }
    }
}
