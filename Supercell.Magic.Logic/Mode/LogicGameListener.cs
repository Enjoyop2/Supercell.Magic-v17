namespace Supercell.Magic.Logic.Mode
{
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

        // What the clan games ask from the clan. The names are not in the native client, which leaves these four empty.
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

        public virtual void UnitUpgradeCompleted(LogicCombatItemData data, int upgLevel, bool tick)
        {
        }

        public virtual void DebugUnitsAdded()
        {
        }

        public virtual void MatchmakingCommandExecuted()
        {
        }

        public virtual void AttackerPlaced(LogicData data)
        {
        }

        public virtual void BattleEndedByPlayer()
        {
        }

        public virtual void LegendSeasonScoreChanged(int state, int score, int scoreChange, bool bestSeason, int villageType)
        {
        }

        public virtual void ChallengeStateChanged(LogicLong challengeId, LogicLong argsId, int challengeState)
        {
        }

        /// <summary>The entry that may be delivered now, or null. Players send the command themselves, so only return what really waits for them.</summary>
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

        /// <summary>v17.360.13 slot +1320, its name is not proven: the player has seen a new Town Hall or Builder Hall level.</summary>
        public virtual void Slot1320(int villageType, int level, bool value)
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

        /// <summary>v17.360.13 slot +1656, its name is not proven: the player asks to support a creator.</summary>
        public virtual void Slot1656(string creatorTag)
        {
        }

        public virtual void TacticalViewEnded()
        {
        }

        public virtual void BuyLegendShieldStarted(LogicShieldData data)
        {
        }

        // LogicBreakShieldCommand::execute, 0x100827bd8. No symbol for slot +464.
        public virtual void Slot464()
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

        // v17.360.13 GameListener::beginReengagementBattleVersusOwnVillage (0x10030ED6C), slot +1800.
        public virtual void BeginReengagementBattleVersusOwnVillage()
        {
        }

        public virtual void ReengagementBattleVesusOwnVillageFailed(int errorCode)
        {
        }

        /// <summary>v17.360.13 slot +1928, its name is not proven: the Clan Capital has changed.</summary>
        public virtual void Slot1928(AllianceCapitalInfo capitalInfo)
        {
        }

        public virtual void PublishAllianceNoticeFailed()
        {
        }

        public virtual void PublishAllianceNoticeFailed(int errorCode)
        {
        }

        /// <summary>The player has changed the own name.</summary>
        public virtual void AvatarNameChanged(int nameChangeState, string name)
        {
        }

        /// <summary>The name of the player stays as it is.</summary>
        public virtual void AvatarNameChangeFailed(int errorCode)
        {
        }

        /// <summary>The player goes to the Clan Capital.</summary>
        public virtual void EnterCapital()
        {
        }

        /// <summary>The army of the Builder Base has changed.</summary>
        public virtual void BuilderBaseUnitsChanged()
        {
        }

        /// <summary>The player has bought a skin with gems.</summary>
        public virtual void OnSkinPurchased(LogicSkinData data)
        {
        }

        /// <summary>The player has bought a scenery with gems.</summary>
        public virtual void OnVillageBackgroundPurchased(LogicVillageBackgroundData data)
        {
        }

        /// <summary>A hero has another pet, or null for none.</summary>
        public virtual void OnPetChanged(LogicHeroData heroData, LogicPetData petData)
        {
        }

        /// <summary>A hero wears an item.</summary>
        public virtual void OnCharacterItemEquipped(LogicCharacterData characterData, LogicCharacterItemData itemData, int slot)
        {
        }

        /// <summary>v17.360.13 slot +2120, its name is not proven: a hero has taken off an item.</summary>
        public virtual void Slot2120(LogicCharacterData characterData, LogicCharacterItemData itemData, int slot)
        {
        }

        /// <summary>The blacksmith has upgraded an item.</summary>
        public virtual void OnCharacterItemUpgraded(LogicCharacterItemData itemData, int upgradeLevel)
        {
        }

        /// <summary>v17.360.13 slot +2136, its name is not proven: the player has seen a new item.</summary>
        public virtual void Slot2136(LogicCharacterItemData itemData)
        {
        }

        /// <summary>The player has used an item for the first time.</summary>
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

        /// <summary>v17.360.13 slot +1288, its name is not proven: the player saw the offers of the trader.</summary>
        public virtual void Slot1288(ILogicTraderCycle cycle)
        {
        }

        public virtual void PurchasedTraderOffer(ILogicTraderCycle cycle, int itemIndex)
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

        /// <summary>v17.360.13 slot +1272, its name is not proven: somebody wrote notes for a target of the war.</summary>
        public virtual void Slot1272(LogicLong id, string notes)
        {
        }

        /// <summary>v17.360.13 slot +1280, its name is not proven: somebody calls a target of the war.</summary>
        public virtual void Slot1280(LogicLong id, bool value)
        {
        }

        /// <summary>v17.360.13 slot +1552, its name is not proven: the player shares an army.</summary>
        public virtual void Slot1552(LogicArmyLoadout loadout)
        {
        }

        /// <summary>v17.360.13 slot +1912, its name is not proven: the client sent a message inside of a command.</summary>
        public virtual void Slot1912(int messageType)
        {
        }

        /// <summary>v17.360.13 slot +2152, its name is not proven: may a player that is muted send this message?</summary>
        public virtual bool Slot2152(string message)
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

        /// <param name="failed">the hero stays where it is</param>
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

        public virtual void Slot2088(int lastPlayed, int absence)
        {
        }

        public virtual void HudPrint(string message, bool value)
        {
        }

        public virtual void AllianceExpEarned(int value1, int value2, int allianceLevel, bool value4)
        {
        }

        public virtual void Slot1344()
        {
        }

        public virtual void WarLeagueTypeChanged(LogicLong allianceId, int change)
        {
        }

        public virtual void Slot1608(LogicUpgradeTaskInfo info, LogicTaskInfo task)
        {
        }

        public virtual void ShowStreakProgressNotification()
        {
        }

        public virtual void DebugOpenDailyLoginPopup()
        {
        }
    }
}