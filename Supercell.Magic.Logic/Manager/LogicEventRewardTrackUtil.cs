namespace Supercell.Magic.Logic.Manager
{
    using Supercell.Magic.Logic.Avatar;
    using Supercell.Magic.Logic.Calendar;
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Logic.Unit;
    using Supercell.Magic.Logic.Util;
    using Supercell.Magic.Titan.Debug;
    using Supercell.Magic.Titan.Math;

    /// <summary>v17.360.13 LogicEventRewardTrackUtil: gives the rewards of the tracks.</summary>
    public static class LogicEventRewardTrackUtil
    {
        private const int DAY = 86400;
        private const int BOOSTED_TROOP_VARIABLE = 140;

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

        public static bool ClaimReward(int tierIndex, long progress, LogicEventRewardTrack track, LogicLevel level)
        {
            LogicDataSlot reward = track.GetRewardIfClaimable(tierIndex, progress);

            if (reward == null || !LogicEventRewardTrackUtil.CanClaimReward(reward, level))
            {
                return false;
            }

            LogicEventRewardTrackUtil.DeliverReward(reward, level, track.GetDiamondSource(), track.GetRewardBoxSource(), track.GetBoosterSource());

            if (reward.GetData().GetDataType() == LogicDataType.VARIABLE)
            {
                LogicEventRewardTrackUtil.ClaimWeakerRewards(reward, progress, track);
            }

            track.SetRewardClaimed(tierIndex, true);
            return true;
        }

        /// <summary>A better perk claims the weaker ones that the player left open.</summary>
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

        private static void DeliverReward(LogicDataSlot reward, LogicLevel level, int diamondSource, int rewardBoxSource, int boosterSource)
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
                case LogicDataType.CHARACTER_ITEM:
                    avatar.CommodityCountChangeHelper(0, data, reward.GetCount());
                    break;
                case LogicDataType.BUILDING_PART:
                    avatar.CommodityCountChangeHelper(0, data, 1);
                    break;
                case LogicDataType.VARIABLE:
                    avatar.SetVariable((LogicVariableData) data, reward.GetCount());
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

                    break;
                case LogicDataType.VILLAGE_BACKGROUND:
                    level.AddVillageBackground((LogicVillageBackgroundData) data);
                    break;
                case LogicDataType.CONSUMABLE:
                    level.GetIntermediateStorageManager().AddToIntermediateStorage(data, reward.GetCount(),
                                                                                   level.GetGameMode().GetCurrentTime() + LogicEventRewardTrackUtil.DAY, boosterSource);
                    break;
                case LogicDataType.RANDOM_REWARD_POOL:
                    level.GetRewardBoxManager().GiveBox(data.GetName(), reward.GetCount(), 0, 0, 0, rewardBoxSource);
                    break;
                default:
                    Debugger.Warning("LogicEventRewardTrackUtil::deliverReward unhandled reward type " + (int) data.GetDataType());
                    break;
            }
        }

        /// <summary>The part of a reward that the player gets for his halls, in percent.</summary>
        public static int GetRewardScaleFactor(LogicData data, int townHallLevel, int village2TownHallLevel)
        {
            if (!(data is LogicResourceData resourceData) || resourceData.IsPremiumCurrency() || resourceData.IsUncapped() || resourceData.IsCapitalResource())
            {
                return 100;
            }

            return resourceData.GetVillageType() == 1
                ? LogicDataTables.GetTownHallLevel(village2TownHallLevel).GetResourceScalingPercentage2()
                : LogicDataTables.GetTownHallLevel(townHallLevel).GetResourceScalingPercentage();
        }
    }
}
