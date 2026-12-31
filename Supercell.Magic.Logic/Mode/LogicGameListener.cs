namespace Supercell.Magic.Logic.Mode
{
    using Supercell.Magic.Logic.Calendar;
    using Supercell.Magic.Titan.Util;
    using Supercell.Magic.Logic.Avatar;
    using Supercell.Magic.Logic.Util;
    using Supercell.Magic.Logic.Command;
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.Helper;
    using Supercell.Magic.Logic.Offer;
    using Supercell.Magic.Titan.Json;
    using Supercell.Magic.Titan.Math;
    using Supercell.Magic.Logic.Message.Alliance;
    using Supercell.Magic.Logic.GameObject;
    using Supercell.Magic.Logic.Manager;
    using Supercell.Magic.Logic.Unit;

    public class LogicGameListener
    {
        public void Destruct()
        {
            // Destruct.
        }

        public virtual void BattleSpeedChanged(int subTick, int multiplier, bool value)
        {
        }

        public virtual void ReplayFailed()
        {
        }

        public virtual void NotEnoughWorkers(LogicCommand command, int villageType)
        {
        }

        public virtual void NotEnoughResources(LogicResourceData data, int count, LogicCommand command, bool unk)
        {
        }

        public virtual void NotEnoughResources(LogicArrayList<LogicDataSlot> missingResources, LogicCommand command)
        {
        }

        public virtual void NotEnoughBoosters(LogicBoosterData data)
        {
        }

        public virtual void OfferStatusRefreshed() { }
        public virtual void OffersReloaded() { }
        public virtual void ChainOfferStepClaimed(int eventId, int step) { }
        public virtual void LeagueGroupTimestampUpdated() { }
        public virtual void LeagueGroupUpdated() { }
        public virtual void LeagueSeasonTierChanged(int previousTier, int newTier) { }
        public virtual void LeagueGroupScoreUpdated() { }
        public virtual void ResourceGranted() { }
        public virtual void CollectionItemCountChanged(LogicCollectionItemData item, int delta, int source) { }
        public virtual void CollectionItemTradeCompleted(string name) { }
        public virtual void CraftingTradeResultReceived(int result, string name, LogicResourceData resource, int amount) { }

        public virtual void ContinueOfferPurchase(int offerId) { }
        public virtual void OfferPurchaseDelivered(int offerId, LogicDeliveryResult result, string transactionId) { }
        public virtual void OfferStatesInitialized() { }
        public virtual void OfferStateUpdated(LogicOffer offer) { }

        public virtual void AllianceUnitDonated(LogicLong streamId, LogicCombatItemData unit) { }
        public virtual void DiamondsAdded(int amount) { }
        public virtual void BillingPackageDiamondsAdded(int packageId, int amount) { }
        public virtual void WarLootAwarded() { }
        public virtual void PersonalWarPreferenceChanged(int preference) { }
        public virtual void AllianceGamesTaskReservationChanged(LogicTask task, bool expired, int gamesId, int expiration) { }
        public virtual void BuilderBaseStageLoaded(int stage) { }

        public virtual void NotEnoughDiamonds()
        {
        }

        public virtual void BuildingCapReached(LogicBuildingData data)
        {
        }

        public virtual void BuildingGearUpCapReached(LogicBuildingData data)
        {
        }

        public virtual void TrapCapReached(LogicTrapData data)
        {
        }

        public virtual void DecoCapReached(LogicDecoData data)
        {
        }

        public virtual void StartAllianceGamesTaskReservation(LogicLong allianceId, int taskId)
        {
        }

        public virtual void DiscardAllianceGamesTask(LogicTask task)
        {
        }

        public virtual void CompleteAllianceGamesTask(LogicTask task, int gamesId)
        {
        }

        public virtual void FinaliseAllianceGamesScore(LogicLong allianceId, int gamesId)
        {
        }

        public virtual void AllianceCreated()
        {
        }

        public virtual void AllianceJoined()
        {
        }

        public virtual void AllianceLeft()
        {
        }

        public virtual void AllianceSettingsChanged()
        {
        }

        public virtual void LevelUp(int expLevel)
        {
        }

        public virtual void ShowTroopPlacementTutorial(int data)
        {
        }

        public virtual void TownHallLevelTooLow(int lvl)
        {
        }

        public virtual void AchievementCompleted(LogicAchievementData data)
        {
        }

        public virtual void AchievementProgress(LogicAchievementData data)
        {
        }

        public virtual void DiamondsBought()
        {
        }

        public virtual void UnitUpgradeStarted(LogicCombatItemData data, int nextLevel)
        {
        }

        public virtual void UnitUpgradeCompleted(LogicCombatItemData data, int upgLevel, bool tick)
        {
        }

        public virtual void DebugUnitsAdded()
        {
        }

        public virtual void MatchmakingCommandExecuted()
        {
        }

        public virtual void SquadPlaced(LogicSquadData data, int id, int upgrade, int x, int y, LogicArrayList<LogicCharacter> troops)
        {
        }

        public virtual void AttackerPlaced(LogicData data)
        {
        }

        public virtual void BattleEndedByPlayer()
        {
        }

        public virtual void LegendSeasonScoreChanged(int seasonId, int score, int rank, int scoreChange, bool bestSeason, int villageType)
        {
            this.LegendSeasonScoreChanged(seasonId, score, scoreChange, bestSeason, villageType);
        }

        public virtual void LegendSeasonScoreChanged(int state, int score, int scoreChange, bool bestSeason, int villageType)
        {
        }

        public virtual void ChallengeStateChanged(LogicLong challengeId, LogicLong argsId, int challengeState)
        {
        }

        public virtual LogicDeliveryEntry CanDeliver(LogicDeliveryEntry entry)
        {
            return null;
        }

        public virtual void Delivered(LogicDeliveryEntry entry, LogicDeliveryResult result)
        {
        }

        public virtual void CancelFriendlyVersusBattle()
        {
        }

        public virtual void NameChanged(string name)
        {
        }

        public virtual void UnitReceivedFromAlliance(string name, LogicCombatItemData data, int upgLevel)
        {
        }

        public virtual LogicJSONObject ParseCompressedHomeJSON(byte[] compressed, int length)
        {
            return null;
        }

        public virtual void StarBonusResourceDelivered(LogicResourceData data, int count)
        {
        }

        public virtual void BuilderBaseStarBonusDelivered(int goldCount, int elixirCount, int addedGoldCount, int addedElixirCount)
        {
        }

        public virtual void BuilderBaseStarsAcquired(int stars)
        {
        }

        public virtual void DuelReplayShared(LogicLong replayId)
        {
        }

        public virtual void ShieldActivated(int hours)
        {
        }

        public virtual void RefreshRedState()
        {
        }

        public virtual void ChangedShopPersonalisationPreference(bool enabled)
        {
        }

        public virtual void ChiefsJourneyTownHallSeen(int villageType, int level, bool value)
        {
        }

        public virtual void OnHeroSelectionChanged(LogicHeroData heroData, int slot)
        {
        }

        public virtual void OnHeroModeChanged(LogicHeroData heroData, int mode)
        {
        }

        public virtual void AvailableForRecruitChanged(bool available)
        {
        }

        public virtual void OnPlayerTagsChanged()
        {
        }

        public virtual void PlayerAgeChanged()
        {
        }

        public virtual void StartSetCreatorTag(string creatorTag)
        {
        }

        public virtual void TacticalViewEnded()
        {
        }

        public virtual void BuyLegendShieldStarted(LogicShieldData data)
        {
        }

        public virtual void ShieldBroken()
        {
        }

        public virtual void BuyLegendShieldFinished(LogicShieldData data, bool success)
        {
        }

        public virtual void ShareReplayFailed(int errorCode)
        {
        }

        public virtual void StartAllianceWarFailed(int errorCode)
        {
        }

        public virtual void AllianceWarSnapShotFailed(int errorCode)
        {
        }

        public virtual void ChallengeFailed(int errorCode)
        {
        }

        public virtual void CapitalPlayerHouseChanged(LogicLong avatarId, int value)
        {
        }

        public virtual void FinishCompletingAllianceGamesTask(LogicTask task)
        {
        }

        public virtual void AllianceGameOperationFailed(int errorCode)
        {
        }

        public virtual void SendWarLeagueBonusesFailed(int errorCode)
        {
        }

        public virtual void ClanProgressEventRewardReceived(int tierIndex, LogicData data, int count, int value)
        {
        }

        public virtual void ClanProgressEventRewardClaimFailed(int tierIndex)
        {
        }

        public virtual void ClanProgressEventContributionFailed()
        {
        }

        public virtual void LegendLeagueSignUpFailed(int errorCode)
        {
        }

        public virtual void FinishSetCreatorTag(string creatorTag, int expirationTime)
        {
        }

        public virtual void SetCreatorTagFailed(int errorCode)
        {
        }

        public virtual void BeginReengagementBattleVersusOwnVillage()
        {
        }

        public virtual void ReengagementBattleVesusOwnVillageFailed(int errorCode)
        {
        }

        public virtual void CapitalInfoUpdated(AllianceCapitalInfo capitalInfo)
        {
        }

        public virtual void PublishAllianceNoticeFailed()
        {
        }

        public virtual void PublishAllianceNoticeFailed(int errorCode)
        {
        }

        public virtual void AvatarNameChanged(int nameChangeState, string name)
        {
        }

        public virtual void AvatarNameChangeFailed(int errorCode)
        {
        }

        public virtual void EnterCapital()
        {
        }

        public virtual void BuilderBaseUnitsChanged()
        {
        }

        public virtual void OnSkinPurchased(LogicSkinData data)
        {
        }

        public virtual void OnVillageBackgroundPurchased(LogicVillageBackgroundData data)
        {
        }

        public virtual void OnPetChanged(LogicHeroData heroData, LogicPetData petData)
        {
        }

        public virtual void OnCharacterItemEquipped(LogicCharacterData characterData, LogicCharacterItemData itemData, int slot)
        {
        }

        public virtual void CharacterItemUnequipped(LogicCharacterData characterData, LogicCharacterItemData itemData, int slot)
        {
        }

        public virtual void OnCharacterItemUpgraded(LogicCharacterItemData itemData, int upgradeLevel)
        {
        }

        public virtual void CharacterItemSeen(LogicCharacterItemData itemData)
        {
        }

        public virtual void OnCharacterItemInteracted(LogicCharacterItemData itemData)
        {
        }

        public virtual void MapUnlocked()
        {
        }

        public virtual void RemoveCrater(int x, int y, int stage, int width, int height)
        {
        }

        public virtual void TroopCapacityChanged(int capacity, int type)
        {
        }

        public virtual void StageUnlocked(int stage)
        {
        }

        public virtual void StageChanged(int previous, int stage)
        {
        }

        public virtual void MapChanged()
        {
        }

        public virtual void SetSelectedGO(LogicGameObject gameObject)
        {
        }

        public virtual void BuildingUpgradeStarted(LogicGameObject gameObject)
        {
        }

        public virtual void RefreshRoads()
        {
        }

        public virtual void LayoutShareCodeRequested(int villageType, int layoutId, bool draft, LogicData districtData)
        {
        }

        public virtual void UpdatedLegendaryDefenceSetup()
        {
        }

        public virtual void UpdatedFriendlyChallengeAllianceCastle()
        {
        }

        public virtual void NotEnoughResourceStorage(LogicResourceData data)
        {
        }

        public virtual void NotEnoughResourceStorageGeneric()
        {
        }

        public virtual void ResourcesBought(LogicArrayList<LogicDataSlot> resources)
        {
        }

        public virtual void StartScidOfferPurchase(int offerUid, string value1, string value2)
        {
        }

        public virtual void TraderOffersSeen(LogicCalendarEventTraderOffer cycle)
        {
        }

        public virtual void PurchasedTraderOffer(LogicCalendarEventTraderOffer cycle, int itemIndex)
        {
        }

        public virtual void PurchasedPrizeShopItem(LogicPrizeShopItem item)
        {
        }

        public virtual void OnCharacterItemClaimed(LogicCharacterItemData itemData)
        {
        }

        public virtual void StartArrangedWar()
        {
        }

        public virtual void ArrangedWarBaseSelected()
        {
        }

        public virtual void CloseChallengeDialog()
        {
        }

        public virtual void StartSendWarLeagueBonuses(LogicLong warLeagueId, LogicArrayList<LogicLong> playerIds)
        {
        }

        public virtual void AttackNpcCommandExecuted()
        {
        }

        public virtual void SignUpLegendaryMatchmaking()
        {
        }

        public virtual void PublishAllianceNotice(int cost)
        {
        }

        public virtual void WarNotesChanged(LogicLong id, string notes)
        {
        }

        public virtual void WarTargetCalled(LogicLong id, bool cancelReservation)
        {
        }

        public virtual void ArmyShared(LogicArmyLoadout loadout)
        {
        }

        public virtual void WrappedMessageExecuted(int messageType)
        {
        }

        public virtual bool CanSendWarSignupMessage(string message)
        {
            return true;
        }

        public virtual void AllianceUnitDeploymentMethodChanged(bool allianceUnits, LogicCombatItemData siegeMachineData)
        {
        }

        public virtual void AttackUnitsChanged(LogicCombatItemData data)
        {
        }

        public virtual void RestartNpcMatch()
        {
        }

        public virtual void AttackerPlaced(LogicBuilderBaseUnitSlot slot)
        {
        }

        public virtual void RefreshVillageLights()
        {
        }

        public virtual void StageCompleted()
        {
        }

        public virtual void ReadyForNextStageAttack()
        {
        }

        public virtual void NextStageAttackLoaded()
        {
        }

        public virtual void RecalledAttackerPlaced(LogicBuilderBaseUnitSlot slot)
        {
        }

        public virtual void ControlledUnitMoved(LogicCharacterData characterData, int x, int y, int stage, bool failed)
        {
        }

        public virtual void ControlledUnitTargetedObject(LogicCharacterData characterData, LogicGameObject target)
        {
        }

        public virtual void BuilderBaseUnitsChanged(LogicBuilderBaseUnitSlot slot, LogicData previousUnit)
        {
        }

        public virtual void DebugCompleteAllTutorials()
        {
        }

        public virtual void DebugResetWarTutorial()
        {
        }

        public virtual void OnVillageBackgroundChanged(LogicVillageBackgroundData scenery, int homeType, int stage)
        {
        }

        public virtual void ClockTowerBoostStateChanged()
        {
        }

        public virtual void AvailableTroopsChanged()
        {
        }

        public virtual void ReloadGame()
        {
        }

        public virtual void ReengagementTimeChanged(int lastPlayed, int absence)
        {
        }

        public virtual void HudPrint(string message, bool value)
        {
        }

        public virtual void AllianceExpEarned(int value1, int value2, int allianceLevel, bool value4)
        {
        }

        public virtual void FastForwardWar()
        {
        }

        public virtual void LeagueTierChanged(int oldTier, int newTier)
        {
        }

        public virtual void CollectionItemChanged(LogicCollectionItemData data, int amount, int source)
        {
        }

        public virtual void SeasonPassGranted()
        {
        }

        public virtual void BattleOptionCommodityGranted(int value) { }
        public virtual void SkinGranted(LogicSkinData skin) { }
        public virtual void VillageBackgroundGranted(LogicVillageBackgroundData data, int homeType, int stage) { }
        public virtual void ApprenticeJobStarted(LogicVillagerApprenticeData data) { }
        public virtual void ProspectorJobFinished(LogicVillagerApprenticeData data, int sourceId) { }
        public virtual void ApprenticeLevelChanged(LogicVillagerApprenticeData data) { }
        public virtual void ApprenticeUnlocked(LogicVillagerApprenticeData data) { }
        public virtual void BattleOptionsStarted() { }
        public virtual void BattleOptionsEnded() { }
        public virtual void BattleOptionGranted(LogicData data, int amount, int index, int eventId) { }
        public virtual void BattleOptionSelected(int option, int source) { }

        public virtual void CraftingEventStarted(int resourceId)
        {
        }

        public virtual void WarAttackDataInserted()
        {
        }

        public virtual void SeasonalDefenseSeasonEnded()
        {
        }

        public virtual void RankedPrestigeAdded()
        {
        }

        public virtual void EmoteUnlocked(LogicEmoteData emote, int source, int value1, int value2)
        {
        }

        public virtual void EmoteSetUnlocked(int setId)
        {
        }

        public virtual void ConsumablesChanged()
        {
        }

        public virtual void IntermediateStorageItemRemoved(int index)
        {
        }

        public virtual void WarLeagueTypeChanged(LogicLong allianceId, int change)
        {
        }

        public virtual void UpgradeTaskCompleted(LogicUpgradeTaskInfo info, LogicTaskInfo task)
        {
        }

        public virtual void ShowStreakProgressNotification()
        {
        }

        public virtual void DebugOpenDailyLoginPopup()
        {
        }

        public virtual void ActionEmoteChanged(int slot, LogicEmoteData emote) { }
        public virtual void TradeCollectionItem(long id, LogicCollectionItemData source, LogicCollectionItemData target, int cost) { }
        public virtual void InitiateCollectionItemTrade(LogicCollectionItemData source, LogicCollectionItemData target) { }
        public virtual void CollectionRequestSpedUp() { }
        public virtual void CollectionOfferPurchased() { }
        public virtual void CollectionItemGemCompleted(LogicCollectionItemData item, int cost) { }

        public virtual void HeroProgressionRewardClaimed(int index, LogicData reward, int count, int score) { }
        public virtual void HeroProgressionOverflowAllowed() { }
        public virtual void HeroProgressionRewardSold(int index, int score) { }
        public virtual void HeroProgressionRewardReactivated(int index, int cost) { }
        public virtual void HeroProgressionMigrationCompleted(int count, int score) { }
        public virtual void HeroProgressionQuestProgressChanged(LogicTask task, int previousProgress, int progress, int required) { }
        public virtual void HeroProgressionFallbackOreReceived(LogicHeroData hero, int count) { }
        public virtual void SignUpForLeagueGroup() { }

        public virtual void CraftingOrderCompleted(int slot, int first, int amount, int second, int amount2, int third, int amount3, int score, int cost) { }
        public virtual void CraftingOrderRefreshed(int slot) { }
        public virtual void CraftingResourcesCollected(int amount) { }
        public virtual void InitiateCraftingResourceTrade(LogicResourceData source, int count, LogicResourceData target, int requested) { }
        public virtual void TradeCraftingResources(long id, LogicResourceData source, int count, LogicResourceData target, int requested, int diamonds) { }

        public virtual void SceneryItemInteracted() { }
        public virtual void BuildingVariantChanged(LogicBuilding building) { }

        public virtual void CalendarEventStarted(Calendar.LogicCalendarEvent entry) { }

        public virtual void CraftingEventEnded() { }

        public virtual void SeasonBankPaidOut(int gold, int elixir, int darkElixir, int gold2, int elixir2, int multiplier,
                                     bool premium, LogicArrayList<LogicDataSlot> rewards, bool soldOverflow) { }

        public virtual void EventTrackRewardsGranted(LogicEventRewardTrack track, LogicArrayList<int> claimed) { }

        public virtual void SpecialObstacleSpawned() { }
        public virtual void EventTrackRewardClaimed(LogicDataSlot reward, int eventId, bool sell) { }

        public virtual void GuardianUpgradeStarted(LogicGuardianData guardian) { }
        public virtual void GuardianWorkerAllocated(LogicGameObject target) { }
        public virtual void GuardianWorkerReleased(LogicGameObject target) { }
        public virtual void GuardianHousingChanged() { }
    }
}
