namespace Supercell.Magic.Logic.Avatar.Change
{
    using Supercell.Magic.Logic.Util;
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.Message.Avatar.Stream;
    using Supercell.Magic.Logic.Offer;
    using Supercell.Magic.Titan.Math;
    using Supercell.Magic.Titan.Util;
    using Supercell.Magic.Titan.Json;
    using Supercell.Magic.Logic.Unit;

    public class LogicAvatarChangeListener
    {
        public virtual void Destruct()
        {
            // Destruct.
        }

        public virtual void FreeDiamondsAdded(int count, int mode, LogicData data)
        {
            this.FreeDiamondsAdded(count, mode);
        }

        public virtual void BuildingUpgradeLevelChanged(int id, int dataId, int level, LogicBuildingData data, int oldLevel, int newLevel)
        {
        }

        public virtual void UpgradeStarted(int unitId, int nextLevel)
        {
        }

        public virtual void GuardianUpgraded(int id, int dataId, int guardianId, int level, LogicGuardianData guardian, int oldLevel, int newLevel) { }
        public virtual void GuardianUpgradeCancelled(int guardianId, int level) { }
        public virtual void GuardianUpgradeBoosterUsed(LogicBoosterData booster, int source, int dataId, int level, int count, int total, int villageType) { }

        public virtual void ExpendableCombatItemCountChanged(LogicExpendableCombatItemData data, int source, int delta, int total, int expiresAt, int mask, int value)
        {
        }

        public virtual void FreeDiamondsAdded(int count, int mode)
        {
        }

        public virtual void DiamondsAdded(bool free, int count, int source, int packageId, int value48, int value52, int value56,
                                          string value64, int value80, int totalSpend, bool value96, long value104)
        {
        }

        public virtual void AllianceRoleChanged(LogicAvatarAllianceRole role) { }
        public virtual void ChallengeStateUpdated(LogicLong challengeId, LogicLong argsId, int state) { }

        public virtual void WarDonateOk(LogicCombatItemData data, int upgLevel, LogicLong streamId, bool quickDonate, LogicLong value24)
        {
            this.WarDonateOk(data, upgLevel, streamId, quickDonate);
        }

        public virtual void WarDonateFailed(LogicCombatItemData data, int upgLevel, LogicLong streamId, bool quickDonate, LogicLong value24)
        {
            this.WarDonateFailed(data, upgLevel, streamId, quickDonate);
        }

        public virtual void DiamondPurchaseMade(int type, int globalId, int level, int count, int villageType, int value6, int value7)
        {
            this.DiamondPurchaseMade(type, globalId, level, count, villageType);
        }

        public virtual void DiamondPurchaseMade(int type, int globalId, int level, int count, int villageType)
        {
        }

        public virtual void CommodityCountChanged(int commodityType, LogicData data, int count, int value4)
        {
            this.CommodityCountChanged(commodityType, data, count);
        }

        public virtual void CommodityCountChanged(int commodityType, LogicData data, int count)
        {
        }

        public virtual void WarPreferenceChanged(int preference)
        {
        }

        public virtual void WarPreferenceSelected(int preference)
        {
        }

        public virtual void RevengeUsed(LogicLong id)
        {
        }

        public virtual void ExpPointsGained(int count)
        {
        }

        public virtual void ExpLevelGained(int count)
        {
        }

        public virtual void AllianceJoined(LogicLong allianceId, string allianceName, int allianceBadgeId, int allianceExpLevel, LogicAvatarAllianceRole allianceRole)
        {
        }

        public virtual void AllianceLevelChanged(int expLevel)
        {
        }

        public virtual void AllianceLeft()
        {
        }

        public virtual void AllianceUnitDonateOk(LogicCombatItemData data, int upgLevel, LogicLong streamId, bool quickDonate)
        {
        }

        public virtual void AllianceUnitDonateFailed(LogicCombatItemData data, int upgLevel, LogicLong streamId, bool quickDonate)
        {
        }

        public virtual void WarDonateOk(LogicCombatItemData data, int upgLevel, LogicLong streamId, bool quickDonate)
        {
        }

        public virtual void WarDonateFailed(LogicCombatItemData data, int upgLevel, LogicLong streamId, bool quickDonate)
        {
        }

        public virtual void StartWar(LogicArrayList<LogicLong> excludedPlayerIds, LogicArrayList<LogicLong> includedPlayerIds)
        {
        }

        public virtual void CancelWar()
        {
        }

        public virtual void StartArrangedWar(LogicArrayList<LogicLong> excludedPlayerIds, LogicArrayList<LogicLong> includedPlayerIds, LogicLong enemyClanId, string message,
                                             int timeId1, int timeId2, int value56, LogicData battleModifier)
        {
        }

        public virtual void AllianceUnitRemoved(LogicCombatItemData data, int upgLevel)
        {
        }

        public virtual void AllianceUnitAdded(LogicCombatItemData data, int upgLevel)
        {
        }

        public virtual void AllianceUnitCountChanged(LogicCombatItemData data, int upgLevel, int count)
        {
        }

        public virtual void RequestAllianceUnits(int upgLevel, int usedCapacity, int maxCapacity, int spellUsedCapacity, int maxSpellCapacity, int siegeMachineUsedCapacity,
                                                 int maxSiegeMachineCapacity, LogicArrayList<LogicUnitSlot> allianceUnits, string message, LogicArrayList<LogicDataSlot> requiredUnits,
                                                 bool maxLevel)
        {
        }

        public virtual void SetAllianceCastleLevel(int count)
        {
        }

        public virtual void KickPlayer(LogicLong playerId, string message)
        {
        }

        public virtual void SetTownHallLevel(int count)
        {
        }

        public virtual void SetVillage2TownHallLevel(int count)
        {
        }

        public virtual void DeliverableAllianceGift(LogicDeliverableClanGift deliverableGift)
        {
        }

        public virtual void AvatarTournamentResultReceived(int seasonId)
        {
        }

        public virtual void LegendSeasonScoreChanged(int state, int score, int scoreChange, bool bestSeason, int villageType)
        {
        }

        public virtual void ScoreChanged(LogicLong allianceId, int gain, int result, bool attacker, int leagueTier,
                                         int value48, int value56, bool value64, int state)
        {
        }

        public virtual void ChainOfferRewardClaimed(int eventId, int step, int source, LogicData data, int count, int index) { }

        public virtual void LeagueSeasonResultReceived(int tier, bool value)
        {
        }

        public virtual void ScoreChanged(LogicLong allianceId, int scoreGain, int minScoreGain, bool attacker, LogicLeagueData leagueData, LogicLeagueData prevLeagueData,
                                         int destructionPercentage)
        {
        }

        public virtual void DuelScoreChanged(LogicLong allianceId, int duelScoreGain, int resultType, bool attacker)
        {
        }

        public virtual void SendClanMail(string message)
        {
        }

        public virtual void ShareReplay(LogicLong replayId, string message)
        {
        }

        public virtual void ShareDuelReplay(LogicLong replayId, string message)
        {
        }

        public virtual void SendChallengeRequest(string message, int layoutId, bool warLayout, int villageType, LogicData battleModifier)
        {
        }

        public virtual void SendFriendlyBattleRequest(string message, LogicLong id, int layoutId, bool warLayout, int villageType)
        {
        }

        public virtual void StarBonusAdded(LogicArrayList<LogicDataSlot> resources)
        {
        }

        public virtual void StarBonusAdded(StarBonusDeliveryData deliveryData)
        {
        }

        public virtual void WarTroopRequestMessageChanged(string message)
        {
        }

        public virtual void LeagueTierChanged(int tier, int value)
        {
        }

        public virtual void LeagueChanged(int leagueType, LogicLong leagueInstanceId)
        {
        }

        public virtual void AllianceXpGained(int count)
        {
        }

        public virtual void AllianceGamesTaskChanged(LogicTask task, int progress, int expirationTime)
        {
        }

        public virtual void AllianceGamesRewardClaimed(int gamesId, LogicLong allianceId, LogicDataSlot reward, int threshold)
        {
        }

        public virtual void HeroProgressionQuestCompleted(int taskId)
        {
        }

        public virtual void HeroProgressionRewardReceived(int dataId, int threshold, int count, int rewardType, int eventId)
        {
        }

        public virtual void HeroProgressionStarsEarned(int stars, LogicArrayList<int> heroIds, LogicArrayList<int> equipmentIds)
        {
        }

        public virtual void AttackStarted()
        {
        }

        public virtual void AttackShieldReduceCounterChanged(int count)
        {
        }

        public virtual void DefenseVillageGuardCounterChanged(int count)
        {
        }

        public virtual void BattleFeedback(int type, int stars)
        {
        }

        public virtual void REDPackageStateChanged(int value)
        {
        }

        public virtual int GetCurrentTimestamp()
        {
            return -1;
        }

        public virtual void RecruitingAvailabilityChanged()
        {
        }

        public virtual void PlayerTagsChanged(LogicArrayList<LogicData> playerTags)
        {
        }

        public virtual void EstimatedBirthDateChanged(int birthDate)
        {
        }

        public virtual void CapitalResourceChanged(int count)
        {
        }

        public virtual void RecruitingEndTimeChanged(int endTime)
        {
        }

        public virtual void PrivacyPreferencesChanged(LogicAvatarPrivacyPreferences preferences)
        {
        }

        public virtual void PushNotificationSettingsChanged(LogicAvatarPushNotificationSettings settings)
        {
        }

        public virtual void BuilderBaseDefenseLootAwarded(LogicLong rewardId, int elixirCount)
        {
        }

        public virtual void ClanProgressEventRewardDelivered(LogicLong allianceId, int eventId, int tierIndex, LogicDataSlot reward, int count)
        {
        }

        public virtual void MatchmakingTypeChanged(int matchmakingType)
        {
        }

        public virtual void BuilderBaseScoreChanged(int value1, int value2)
        {
        }

        public virtual void AvatarNameChangedByUser(int nameChangeState, string oldName, string newName, int cost, int villageType)
        {
        }

        public virtual void TownHallUpgradeBoostActivated(string reason, string boost, int seconds, int value)
        {
        }

        public virtual void CharacterItemEquipped(LogicCharacterData characterData, LogicCharacterItemData itemData, int slot)
        {
        }

        public virtual void CharacterItemUnequipped(LogicCharacterData characterData, LogicCharacterItemData itemData, int slot)
        {
        }

        public virtual void CharacterItemUpgraded(LogicCharacterItemData itemData, int upgradeLevel)
        {
        }

        public virtual void CharacterItemSeen(LogicCharacterItemData itemData)
        {
        }

        public virtual void CharacterItemInteracted(LogicCharacterItemData itemData)
        {
        }

        public virtual bool CanChangeAvatarName(string name)
        {
            return true;
        }

        public virtual void BuildingMerged(int globalId, int dataId, int upgradeLevel)
        {
        }

        public virtual void BoosterUsed(LogicData data, int type, int globalId, int value1, int count, int newCount, int villageType)
        {
        }

        public virtual void AllianceUnitSelfDonated(LogicCombatItemData data, int upgradeLevel)
        {
        }

        public virtual void BuilderBaseAttackCountIncreased()
        {
        }

        public virtual void BuilderBaseDefenseCountIncreased()
        {
        }

        public virtual void ClanProgressEventContributionAdded(int eventId, int count)
        {
        }

        public virtual void ClanProgressEventRewardClaimed(LogicLong allianceId, int eventId, int tierIndex, long progress)
        {
        }

        public virtual void BoosterAdded(LogicData data, int type, int count, int newCount, LogicResourceData costResource, int cost)
        {
        }

        public virtual void EventShopItemPurchased(int eventId, int variantId, int cost, int newCount, LogicData data, int count)
        {
        }

        public virtual void AllianceUnitsSelfDonationPaid(LogicResourceData costResource, int count, LogicCombatItemData data, int upgradeLevel, int unitCount)
        {
        }

        public virtual void CharacterItemReceived(LogicCharacterItemData itemData)
        {
        }

        public virtual void AcceptArrangedWar(LogicArrayList<LogicLong> excludedPlayerIds, LogicArrayList<LogicLong> includedPlayerIds, LogicLong enemyAllianceId, LogicLong streamEntryId, LogicData battleModifierData)
        {
        }

        public virtual void StartEsportsArrangedWar(LogicArrayList<LogicLong> playerIds, LogicLong enemyAllianceId, int eventId, string message)
        {
        }

        public virtual void TakeAllianceWarSnapshot()
        {
        }

        public virtual void CreateWarSignupEntry(string message)
        {
        }

        public virtual void RemoveCurrentWarSignupEntry()
        {
        }

        public virtual void CancelFriendChallenge()
        {
        }

        public virtual void WarBaseSelectedForArrangedWar()
        {
        }

        public virtual void DebugAvatarNotification()
        {
        }

        public virtual void DebugAvatarNotificationWithArgument(int value)
        {
        }

        public virtual void JoinAllianceWarLeague(int warSize, LogicArrayList<LogicLong> excludedPlayerIds, LogicArrayList<LogicLong> includedPlayerIds)
        {
        }

        public virtual void NpcDeployStepsChanged(LogicNpcData npcData)
        {
        }

        public virtual void WarAttackDataRequested(LogicJSONArray warBuildings, LogicJSONArray warTraps, LogicArrayList<LogicUnitSlot> warCastleUnits)
        {
        }

        public virtual void StreakTierChanged(int eventId, int variantId, int change, int tier, int value5, int value6)
        {
        }

        public virtual void StreakResetTimeChanged()
        {
        }

        public virtual void StreakUnlockScheduled(long delayMillis)
        {
        }

        public virtual void SendCustomChallengeRequest(string message, string customChallengeName, int layout, bool warLayout, int value48, int value52, int maxTownHallLevel, LogicData battleModifier) { }
        public virtual void StartLeagueGroupMatchmaking() { }
        public virtual void StartLegendLeagueMatchmaking() { }
        public virtual void LeagueAutoSignupChanged(bool enabled) { }

        public virtual void EventPassRewardClaimed(int eventId, LogicData data, int count, long tierProgress, bool premium, int rewardIndex, int rewardCount) { }
    }
}
