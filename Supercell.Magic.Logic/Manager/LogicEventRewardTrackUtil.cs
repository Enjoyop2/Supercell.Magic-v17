namespace Supercell.Magic.Logic.Manager
{
    using Supercell.Magic.Logic.Avatar;
    using Supercell.Magic.Logic.Calendar;
    using Supercell.Magic.Logic.Command.Home;
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.GameObject;
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Logic.Unit;
    using Supercell.Magic.Logic.Util;
    using Supercell.Magic.Titan.Debug;
    using Supercell.Magic.Titan.Math;
    using Supercell.Magic.Titan.Util;

    public static class LogicEventRewardTrackUtil
    {
        private const int DAY = 86400;
        private const int BOOSTED_TROOP_VARIABLE = 140;
        internal const int PROSPECTOR_VARIABLE = 167;

        public static LogicClientAvatar GetClientAvatar(LogicLevel level)
        {
            LogicAvatar homeOwnerAvatar = level.GetHomeOwnerAvatar();
            return homeOwnerAvatar != null && homeOwnerAvatar.IsClientAvatar() ? (LogicClientAvatar) homeOwnerAvatar : null;
        }

        public static bool CanClaimReward(LogicDataSlot reward, LogicLevel level)
        {
            LogicData data = reward.GetData();
            LogicClientAvatar avatar = LogicEventRewardTrackUtil.GetClientAvatar(level);

            if (data == null || avatar == null)
            {
                return false;
            }

            switch (data.GetDataType())
            {
                case LogicDataType.CHARACTER:
                case LogicDataType.SPELL:
                case LogicDataType.VARIABLE:
                case LogicDataType.SKIN:
                case LogicDataType.SUPER_LICENCE:
                case LogicDataType.VILLAGE_BACKGROUND:
                case LogicDataType.BUILDING_PART:
                case LogicDataType.CHARACTER_ITEM:
                case LogicDataType.CONSUMABLE:
                case LogicDataType.RANDOM_REWARD_POOL:
                    return true;
                case LogicDataType.RANDOM_REWARD_BOX:
                    var box = (LogicRandomRewardBoxData) data;
                    if (box.GetRewardCount() == 1 && box.GetReward(0) is LogicRandomRewardData item &&
                        item.GetRewardType() == (int) LogicDataType.RESOURCE &&
                        LogicDataTables.GetResourceByName(item.GetRewardId(), null) is LogicResourceData resource && LogicDataTables.IsOre(resource))
                        return avatar.GetResourceCount(resource) <= avatar.GetResourceCap(resource);
                    return true;
                case LogicDataType.DECO:
                    LogicDecoData decoData = (LogicDecoData) data;
                    return level.GetPurchasedDecoCountPerData(decoData, decoData.GetVillageType()) < decoData.GetMaxCount();
                case LogicDataType.BOOSTER:
                    LogicBoosterData boosterData = (LogicBoosterData) data;
                    return reward.GetCount() + avatar.GetBoosterCount(boosterData) <= boosterData.GetMaxItems();
                case LogicDataType.RESOURCE:
                    LogicResourceData resourceData = (LogicResourceData) data;
                    return resourceData.IsPremiumCurrency() || resourceData.IsUncapped() || reward.GetCount() <= avatar.GetUnusedResourceCap(resourceData);
                default:
                    return false;
            }
        }

        private static void ClaimWeakerRewards(LogicDataSlot reward, long progress, LogicEventRewardTrack track)
        {
            for (int i = 0; i < track.GetTiers().Size(); i++)
            {
                LogicDataSlot otherReward = track.GetRewardIfClaimable(i, progress);

                if (otherReward != null && otherReward.GetData() == reward.GetData() && otherReward.GetCount() <= reward.GetCount())
                {
                    track.SetRewardClaimed(i, true);
                }
            }
        }

        internal static bool ShouldUseFallback(LogicData data, LogicLevel level)
        {
            var avatar = GetClientAvatar(level);
            if (avatar == null)
                return false;
            return data switch
            {
                LogicBoosterData => avatar.GetTownHallLevel() < 3,
                LogicCharacterItemData item => item.GetRequiredBlacksmithLevel(0) - 1 > avatar.GetBlacksmithLevel(),
                LogicSkinData skin => level.HasSkin(skin),
                LogicDecoData deco => deco.GetMaxCount() > 0 && level.GetPurchasedDecoCountPerData(deco, deco.GetVillageType()) >= deco.GetMaxCount(),
                LogicResourceData resource => LogicDataTables.IsOre(resource) && avatar.GetBlacksmithLevel() < 0,
                _ => false
            };
        }

        internal static void DeliverReward(LogicDataSlot reward, LogicLevel level, int diamondSource, int rewardBoxSource, int boosterSource,
                                           int calendarEventId = 0, int calendarEventVariantId = 0, bool premium = false,
                                           int equipmentLevel = 0, int boxOverrideAmount = 0)
        {
            LogicClientAvatar avatar = LogicEventRewardTrackUtil.GetClientAvatar(level);
            LogicData data = reward.GetData();

            switch (data.GetDataType())
            {
                case LogicDataType.CHARACTER:
                case LogicDataType.SPELL:
                    break;
                case LogicDataType.RESOURCE:
                    if (data == LogicDataTables.GetDiamondsData())
                    {
                        if (premium)
                            avatar.AddPaidDiamonds(reward.GetCount());
                        else
                            avatar.AddFreeDiamonds(reward.GetCount(), diamondSource);
                    }
                    else if (data == LogicDataTables.GetCapitalResourceData())
                    {
                        avatar.AddCapitalResource(reward.GetCount());
                    }
                    else
                    {
                        avatar.CommodityCountChangeHelper(0, data, reward.GetCount());
                    }

                    break;
                case LogicDataType.BOOSTER:
                    avatar.CommodityCountChangeHelper(0, data, reward.GetCount());
                    break;
                case LogicDataType.CHARACTER_ITEM:
                    avatar.CommodityCountChangeHelper(0, data, reward.GetCount());
                    var item = (LogicCharacterItemData) data;
                    if (equipmentLevel > 0)
                    {
                        int current = avatar.GetCharacterItemUpgradeLevel(item);
                        RefundUpgradeCosts(avatar, item, LogicMath.Min(current, equipmentLevel));
                        if (current < equipmentLevel)
                            avatar.CommodityCountChangeHelper(1, data, equipmentLevel - current);
                    }
                    avatar.GetChangeListener()?.CharacterItemReceived(item);
                    level.GetGameListener()?.OnCharacterItemClaimed(item);
                    break;
                case LogicDataType.BUILDING_PART:
                    avatar.CommodityCountChangeHelper(0, data, 1);
                    break;
                case LogicDataType.VARIABLE:
                    LogicVariableData variableData = (LogicVariableData) data;
                    avatar.SetVariable(variableData, reward.GetCount());

                    if (variableData.GetId() is 39 or 122)
                    {
                        LogicEventRewardTrackUtil.RefreshBankCapacity(avatar);
                    }

                    if (variableData.GetId() == LogicEventRewardTrackUtil.PROSPECTOR_VARIABLE)
                    {
                        LogicEventRewardTrackUtil.RefreshProspector(level);
                    }

                    break;
                case LogicDataType.DECO:
                    LogicDecoData decoData = (LogicDecoData) data;
                    int decoCount = LogicMath.Min(decoData.GetMaxCount() - level.GetPurchasedDecoCountPerData(decoData, decoData.GetVillageType()), reward.GetCount());

                    for (int i = 0; i < decoCount; i++)
                    {
                        level.AddUnplacedBuilding(new LogicDataSlot(decoData, 0));
                    }

                    break;
                case LogicDataType.SKIN:
                    level.AddSkin((LogicSkinData) data);
                    break;
                case LogicDataType.SUPER_LICENCE:
                    LogicSuperLicenceData licence = (LogicSuperLicenceData) data;
                    LogicSuperLicencesManager superLicencesManager = level.GetSuperLicencesManager();

                    avatar.SetVariableById(LogicEventRewardTrackUtil.BOOSTED_TROOP_VARIABLE, licence.GetReplacement().GetGlobalID());

                    if (superLicencesManager.HasActiveLicence(licence))
                    {
                        superLicencesManager.RemoveLicence(licence);
                    }

                    LogicEventRewardTrackUtil.FillLoadoutUnits(level, licence.GetReplacement());
                    break;
                case LogicDataType.VILLAGE_BACKGROUND:
                    level.AddVillageBackground((LogicVillageBackgroundData) data);
                    break;
                case LogicDataType.CONSUMABLE:
                    level.GetIntermediateStorageManager().AddToIntermediateStorage(data, reward.GetCount(),
                                                                                   level.GetGameMode().GetCurrentTime() + LogicEventRewardTrackUtil.DAY, boosterSource);
                    break;
                case LogicDataType.RANDOM_REWARD_BOX:
                    level.GetRewardBoxManager().GiveSpecificBox(data.GetName(), reward.GetCount(), calendarEventId, calendarEventVariantId, 0, rewardBoxSource, boxOverrideAmount);
                    break;
                case LogicDataType.RANDOM_REWARD_POOL:
                    level.GetRewardBoxManager().GiveBox(data.GetName(), reward.GetCount(), calendarEventId, calendarEventVariantId, 0, rewardBoxSource);
                    break;
                default:
                    Debugger.Warning("LogicEventRewardTrackUtil::deliverReward unhandled reward type " + (int) data.GetDataType());
                    break;
            }
        }

        internal static void FillLoadoutUnits(LogicLevel level, LogicCombatItemData data)
        {
            LogicArrayList<LogicArmySlot> slots = level.GetActiveArmyLoadout().GetSlots(LogicArmySlotType.TROOP);

            for (int i = 0; i < slots.Size(); i++)
            {
                if (slots[i].GetCombatItemData() != data)
                {
                    continue;
                }

                LogicAvatar avatar = level.GetHomeOwnerAvatar();
                int count = slots[i].GetCount() - avatar.GetUnitCount(data);

                if (count != 0)
                {
                    avatar.CommodityCountChangeHelper(0, data, count);

                    LogicGameObjectManager gameObjectManager = level.GetGameObjectManagerAt(data.GetVillageType());
                    LogicBuilding building = count >= 1 ? gameObjectManager.GetHighestBuilding(data.GetProductionHouseData()) : null;

                    for (int j = 0; building != null && j < count; j++)
                    {
                        gameObjectManager.UnitFinished(data, building);
                    }
                }

                break;
            }
        }

        public static int GetRewardScaleFactor(LogicData data, int townHallLevel, int village2TownHallLevel)
        {
            if (!(data is LogicResourceData resourceData) || !resourceData.GetUseResourceScaling())
            {
                return 100;
            }

            return resourceData.GetVillageType() == 1
                ? LogicDataTables.GetTownHallLevel(village2TownHallLevel).GetResourceScalingPercentage2()
                : LogicDataTables.GetTownHallLevel(townHallLevel).GetResourceScalingPercentage();
        }

        internal static int ScaleRewardCount(int count, int percentage)
        {
            return LogicMath.Max(percentage * count / 100, 1);
        }

        internal static bool HasGemAlternative(LogicData data)
        {
            return data is LogicResourceData or LogicBoosterData or LogicCharacterItemData;
        }

        internal static int GetFittingCount(LogicDataSlot reward, LogicClientAvatar avatar)
        {
            switch (reward.GetData())
            {
                case LogicCharacterItemData itemData:
                    return avatar.IsCharacterItemClaimed(itemData) ? 0 : 1;
                case LogicBoosterData boosterData:
                    return LogicMath.Max(LogicMath.Min(boosterData.GetMaxItems() - avatar.GetBoosterCount(boosterData), reward.GetCount()), 0);
                case LogicResourceData resourceData:
                    if (resourceData.IsPremiumCurrency() || resourceData.IsUncapped())
                    {
                        return reward.GetCount();
                    }

                    return resourceData.GetVillageType() != 1 || avatar.GetVillage2TownHallLevel() >= 1 ? LogicMath.Max(avatar.GetUnusedResourceCap(resourceData), 0) : 0;
                default:
                    return 0;
            }
        }

        internal static int GetAlternativeDiamonds(LogicData data, int count, int totalCount)
        {
            switch (data)
            {
                case LogicCharacterItemData itemData:
                    return itemData.GetDiamondValue() * count;
                case LogicBoosterData boosterData:
                    return boosterData.GetDiamondValue() * count;
                case LogicResourceData when count != 0 && totalCount != 0:
                    return LogicMath.Max(LogicDataTables.GetGlobals().GetBattlePassResourceRewardAltGems() * (int) (100L * count / totalCount) / 100, 1);
                default:
                    return 0;
            }
        }

        internal static int ScaleReward(LogicData data, int count, int home, int builder, bool season)
        {
            if (data is not LogicResourceData resource || !resource.GetUseResourceScaling())
                return count;
            bool second = resource.GetVillageType() != 0;
            int hall = second ? builder : home;
            if ((uint) hall >= LogicDataTables.GetTable(LogicDataType.TOWNHALL_LEVEL).GetItemCount())
                return count;
            var row = LogicDataTables.GetTownHallLevel(hall);
            int percent = season
                ? second ? row.GetSeasonPassResourceScalingPercentage2() : row.GetSeasonPassResourceScalingPercentage()
                : second ? row.GetResourceScalingPercentage2() : row.GetResourceScalingPercentage();
            return LogicMath.Max(1, count * percent / 100);
        }

        internal static int ValidateReward(LogicDataSlot reward, LogicLevel level, bool sell, bool checkAvailability)
        {
            if (reward?.GetData() is not LogicData data || GetClientAvatar(level) == null)
                return -100;
            if (sell)
                return HasGemAlternative(data) ? 0 : -101;
            if (data is LogicSkinData skin && level.HasSkin(skin) ||
                data is LogicVillageBackgroundData background && level.HasVillageBackground(background, false))
                return -103;
            if (checkAvailability && data is (LogicRandomRewardBoxData or LogicRandomRewardPoolData) &&
                LogicCollectionItemAvailability.HasUnavailableCollectionItem(data, level))
                return -104;
            if (CanClaimReward(reward, level))
                return 0;
            return data is LogicResourceData or LogicBoosterData or LogicDecoData or LogicRandomRewardBoxData ? -102 : -110;
        }

        // Truncate the percentage first.
        internal static bool SellOverflow(LogicDataSlot reward, LogicLevel level, bool premium, int diamondSource)
        {
            var player = GetClientAvatar(level);
            if (!HasGemAlternative(reward.GetData()))
                return false;
            int count = reward.GetCount();
            int fits = GetFittingCount(reward, player);
            int diamonds = GetAlternativeDiamonds(reward.GetData(), count - fits, count);
            if (fits > 0)
                player.CommodityCountChangeHelper(0, reward.GetData(), fits);
            if (premium)
                player.AddPaidDiamonds(diamonds);
            else
                player.AddFreeDiamonds(diamonds, diamondSource);
            return true;
        }

        internal static bool ClaimReward(int tier, long progress, LogicEventRewardTrack track, LogicLevel level, bool sell, int index)
        {
            var reward = track.GetRewardIfClaimable(tier, index, progress);
            if (ValidateReward(reward, level, sell, true) != 0)
                return false;
            if (sell && ValidateReward(reward, level, false, true) != 0)
            {
                if (!SellOverflow(reward, level, track.IsPremium(), track.GetDiamondSource()))
                    return false;
            }
            else
            {
                DeliverReward(reward, level, track.GetDiamondSource(), track.GetRewardBoxSource(), track.GetBoosterSource(),
                    track.GetEventId(), track.GetEventVariantId(), track.IsPremium(),
                    track.GetTiers()[tier].GetEquipmentLevel(), track.GetTiers()[tier].GetBoxOverrideAmount());
                if (reward.GetData() is LogicVariableData)
                    ClaimWeakerRewards(reward, progress, track);
            }
            track.SetClaimedReward(tier, index);
            if (reward.GetData() is LogicCharacterItemData)
                level.GetCraftingEventManager().ClaimOwnedEquipment();
            if (reward.GetData() is LogicSuperLicenceData)
                level.UpdateAvailableTempTroops();
            return true;
        }

        internal static LogicVariableData GetProspectorVariableData()
        {
            return (LogicVariableData) LogicDataTables.GetTable(LogicDataType.VARIABLE).GetItemAt(LogicEventRewardTrackUtil.PROSPECTOR_VARIABLE);
        }

        internal static void RefreshProspector(LogicLevel level)
        {
            LogicVillagerApprentice prospector = level.GetVillagerApprenticeManager().GetApprentice(LogicVillagerApprenticeData.TYPE_PROSPECTOR);

            if (prospector == null)
            {
                return;
            }

            bool unlocked = LogicEventRewardTrackUtil.GetClientAvatar(level).GetVariableById(LogicEventRewardTrackUtil.PROSPECTOR_VARIABLE) >= 1;

            prospector.SetLevel(unlocked ? 0 : -1);

            if (!unlocked)
            {
                prospector.SetState(LogicVillagerApprentice.STATE_LOCKED);
            }
            else if (prospector.GetState() == LogicVillagerApprentice.STATE_LOCKED)
            {
                prospector.SetState(LogicVillagerApprentice.STATE_READY);
                level.GetGameListener()?.ApprenticeUnlocked(prospector.GetData());
            }
        }

        internal static void RefreshBankCapacity(LogicClientAvatar player)
        {
            int bank = player.GetVariableById(LogicBattlePassManager.SEASON_BANK_VARIABLE);
            int builder = player.GetVariableById(LogicBattlePassManager.BUILDER_SEASON_BANK_VARIABLE);
            Refresh(LogicDataTables.GetBankedGoldData(), bank);
            Refresh(LogicDataTables.GetBankedElixirData(), bank);
            Refresh(LogicDataTables.GetBankedDarkElixirData(), bank);
            Refresh(LogicDataTables.GetBankedGold2Data(), builder);
            Refresh(LogicDataTables.GetBankedElixir2Data(), builder);

            void Refresh(LogicResourceData resource, int amount)
            {
                int capacity = LogicBattlePassManager.GetBankedResourceCapacityAtPerkAmount(resource, amount);
                if (player.GetResourceCap(resource) != capacity)
                    player.SetResourceCap(resource, capacity);
            }
        }

        private static void RefundUpgradeCosts(LogicClientAvatar avatar, LogicCharacterItemData item, int levels)
        {
            if (levels <= 0)
                return;
            var totals = new System.Collections.Generic.Dictionary<LogicResourceData, int>();
            for (int i = 0; i < levels; i++)
            {
                var resources = item.GetUpgradeResources(i);
                var costs = item.GetUpgradeCosts(i);
                if (resources == null || costs == null)
                    continue;
                for (int j = 0; j < resources.Size() && j < costs.Size(); j++)
                {
                    if (resources[j] == null || costs[j] <= 0)
                        continue;
                    totals.TryGetValue(resources[j], out int amount);
                    totals[resources[j]] = amount + costs[j];
                }
            }
            foreach (var pair in totals)
                avatar.CommodityCountChangeHelper(0, pair.Key, pair.Value, ignoreCap: true);
        }
    }
}
