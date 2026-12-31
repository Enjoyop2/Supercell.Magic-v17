namespace Supercell.Magic.Logic.Helper
{
    using Supercell.Magic.Logic.Avatar;
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Logic.Util;
    using Supercell.Magic.Titan.Debug;
    using Supercell.Magic.Titan.Math;

    public static class RewardHelper
    {
        public static bool IsSupportedRewardType(Reward reward)
        {
            switch (reward.GetRewardType())
            {
                case LogicDataType.RESOURCE:
                case LogicDataType.DECO:
                case LogicDataType.BOOSTER:
                case LogicDataType.SKIN:
                case LogicDataType.VILLAGE_BACKGROUND:
                case LogicDataType.BUILDING_PART:
                case LogicDataType.CHARACTER_ITEM:
                case LogicDataType.CONSUMABLE:
                case LogicDataType.RANDOM_REWARD_POOL:
                case LogicDataType.EMOTE:
                    return true;
                default:
                    return false;
            }
        }

        public static int GetMaxClaimable(LogicLevel level, Reward reward)
        {
            if (reward.IsAllowOverflow())
            {
                return reward.GetAmount();
            }

            switch (reward.GetRewardType())
            {
                case LogicDataType.SKIN:
                case LogicDataType.VILLAGE_BACKGROUND:
                case LogicDataType.CONSUMABLE:
                case LogicDataType.RANDOM_REWARD_POOL:
                case LogicDataType.EMOTE:
                    return reward.GetAmount();

                case LogicDataType.RESOURCE:
                {
                    LogicResourceData resourceData = (LogicResourceData) reward.GetData();

                    if (resourceData.IsPremiumCurrency() || resourceData.IsUncapped())
                    {
                        return reward.GetAmount();
                    }

                    break;
                }

                case LogicDataType.DECO:
                case LogicDataType.BOOSTER:
                case LogicDataType.BUILDING_PART:
                case LogicDataType.CHARACTER_ITEM:
                    break;

                default:
                    Debugger.Warning("RewardHelper::isCappedReward - Unknown reward type");
                    return reward.GetAmount();
            }

            return LogicMath.Max(LogicMath.Min(RewardHelper.GetRewardCap(level, reward) - RewardHelper.GetCurrentRewardAmount(level, reward), reward.GetAmount()), 0);
        }

        public static int GetRewardCap(LogicLevel level, Reward reward)
        {
            switch (reward.GetRewardType())
            {
                case LogicDataType.RESOURCE:
                    return level.GetPlayerAvatar().GetResourceCap((LogicResourceData) reward.GetData());
                case LogicDataType.DECO:
                    return ((LogicDecoData) reward.GetData()).GetMaxCount();
                case LogicDataType.BOOSTER:
                    return ((LogicBoosterData) reward.GetData()).GetMaxItems();
                case LogicDataType.BUILDING_PART:
                    return 1;
                case LogicDataType.CHARACTER_ITEM:
                    return ((LogicCharacterItemData) reward.GetData()).IsClaimable() ? 1 : 0;
                default:
                    Debugger.Warning("RewardHelper::getRewardCap - Unknown reward type");
                    return 0;
            }
        }

        public static int GetCurrentRewardAmount(LogicLevel level, Reward reward)
        {
            LogicClientAvatar playerAvatar = level.GetPlayerAvatar();

            switch (reward.GetRewardType())
            {
                case LogicDataType.RESOURCE:
                    return playerAvatar.GetResourceCount((LogicResourceData) reward.GetData());
                case LogicDataType.DECO:
                    return level.GetPurchasedDecoCountPerData((LogicDecoData) reward.GetData(), ((LogicDecoData) reward.GetData()).GetVillageType());
                case LogicDataType.BOOSTER:
                    return playerAvatar.GetBoosterCount((LogicBoosterData) reward.GetData());
                case LogicDataType.BUILDING_PART:
                    return playerAvatar.IsBuildingPartOwned((LogicBuildingPartData) reward.GetData()) ? 1 : 0;
                case LogicDataType.CHARACTER_ITEM:
                    return playerAvatar.IsCharacterItemUnlocked((LogicCharacterItemData) reward.GetData()) ? 1 : 0;
                default:
                    return 0;
            }
        }

        public static int CalculateGemAlternative(LogicLevel level, Reward reward)
        {
            int overflow = reward.GetAmount() - RewardHelper.GetMaxClaimable(level, reward);

            switch (reward.GetRewardType())
            {
                case LogicDataType.RESOURCE:
                    // Division by zero gives zero.
                    int percentage = reward.GetAmount() != 0 ? 100 * overflow / reward.GetAmount() : 0;
                    return LogicMath.Max(LogicDataTables.GetGlobals().GetBattlePassResourceRewardAltGems() * percentage / 100, 1);
                case LogicDataType.BOOSTER:
                    return ((LogicBoosterData) reward.GetData()).GetDiamondValue() * overflow;
                case LogicDataType.CHARACTER_ITEM:
                    return ((LogicCharacterItemData) reward.GetData()).GetDiamondValue() * overflow;
                default:
                    return 0;
            }
        }

        public static bool CanTakeReward(LogicLevel level, Reward reward)
        {
            if (!RewardHelper.IsSupportedRewardType(reward))
            {
                return false;
            }

            if (RewardHelper.GetMaxClaimable(level, reward) == reward.GetAmount())
            {
                return true;
            }

            LogicDataType rewardType = reward.GetRewardType();
            return reward.IsSellOverflow() && (rewardType == LogicDataType.RESOURCE || rewardType == LogicDataType.BOOSTER || rewardType == LogicDataType.CHARACTER_ITEM);
        }

        public static bool TakeReward(LogicLevel level, Reward reward, int calendarEventId, int calendarEventVariantId, int source)
        {
            if (!RewardHelper.CanTakeReward(level, reward))
            {
                return false;
            }

            int maxClaimable = RewardHelper.GetMaxClaimable(level, reward);
            int gemAlternative = reward.IsSellOverflow() ? RewardHelper.CalculateGemAlternative(level, reward) : 0;
            bool diamondsAdded = false;

            LogicClientAvatar playerAvatar = level.GetPlayerAvatar();
            LogicData data = reward.GetData();

            switch (reward.GetRewardType())
            {
                case LogicDataType.RESOURCE:
                    if (data == LogicDataTables.GetDiamondsData())
                    {
                        playerAvatar.AddFreeDiamonds(maxClaimable, reward.GetDiamondSource());
                        diamondsAdded = true;
                    }
                    else if (data == LogicDataTables.GetCapitalResourceData())
                    {
                        playerAvatar.AddCapitalResource(reward.GetAmount());
                    }
                    else
                    {
                        playerAvatar.CommodityCountChangeHelper(0, data, maxClaimable, reward.IsAllowOverflow());
                    }

                    break;
                case LogicDataType.BOOSTER:
                case LogicDataType.BUILDING_PART:
                case LogicDataType.CHARACTER_ITEM:
                    playerAvatar.CommodityCountChangeHelper(0, data, maxClaimable, reward.IsAllowOverflow());
                    break;
                case LogicDataType.DECO:
                    for (int i = 0; i < maxClaimable; i++)
                    {
                        level.AddUnplacedBuilding(new LogicDataSlot(data, 0));
                    }

                    break;
                case LogicDataType.SKIN:
                    level.AddSkin((LogicSkinData) data);
                    break;
                case LogicDataType.VILLAGE_BACKGROUND:
                    level.AddVillageBackground((LogicVillageBackgroundData) data);
                    break;
                case LogicDataType.CONSUMABLE:
                    level.GetIntermediateStorageManager().AddToIntermediateStorage(data, reward.GetAmount(), level.GetGameMode().GetCurrentTime() + 86400, source);
                    break;
                case LogicDataType.EMOTE:
                    level.GetEmoteManager().AddEmote((LogicEmoteData) data, 5, null, 0);
                    break;
                case LogicDataType.RANDOM_REWARD_POOL:
                    level.GetRewardBoxManager().GiveBox(data.GetName(), reward.GetAmount(), calendarEventId, calendarEventVariantId, 0, source);
                    break;
            }

            if (gemAlternative >= 1)
            {
                playerAvatar.AddFreeDiamonds(gemAlternative, reward.GetDiamondSource());
                diamondsAdded = true;
            }

            return diamondsAdded;
        }
    }
}
