namespace Supercell.Magic.Logic.Avatar.Change
{
    using Supercell.Magic.Logic.Util;
    using Supercell.Magic.Logic.Data;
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

        public virtual void FreeDiamondsAdded(int count, int mode)
        {
        }

        public virtual void DiamondPurchaseMade(int type, int globalId, int level, int count, int villageType)
        {
        }

        public virtual void CommodityCountChanged(int commodityType, LogicData data, int count)
        {
        }

        public virtual void WarPreferenceChanged(int preference)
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

        public virtual void LegendSeasonScoreChanged(int state, int score, int scoreChange, bool bestSeason, int villageType)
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

        public virtual void WarTroopRequestMessageChanged(string message)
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

        /// <summary>v17.360.13 slot +1000, its name is not proven: the avatar became available for recruiting or stopped to be.</summary>
        public virtual void Slot1000()
        {
        }

        /// <summary>v17.360.13 slot +1008, its name is not proven: the player tags changed.</summary>
        public virtual void Slot1008(LogicArrayList<LogicData> playerTags)
        {
        }

        /// <summary>v17.360.13 slot +1048, its name is not proven: the estimated birth date changed.</summary>
        public virtual void Slot1048(int birthDate)
        {
        }

        /// <summary>v17.360.13 slot +1112, its name is not proven: the player got Capital Gold, or spent some when the number is negative.</summary>
        public virtual void Slot1112(int count)
        {
        }

        /// <summary>v17.360.13 slot +1056, its name is not proven: the end of the time in the recruit recommender changed.</summary>
        public virtual void Slot1056(int endTime)
        {
        }

        /// <summary>v17.360.13 slot +1072, its name is not proven: the privacy preferences changed.</summary>
        public virtual void Slot1072(LogicAvatarPrivacyPreferences preferences)
        {
        }

        /// <summary>v17.360.13 slot +1200, its name is not proven: the notification settings changed.</summary>
        public virtual void Slot1200(LogicAvatarPushNotificationSettings settings)
        {
        }

        /// <summary>v17.360.13 slot +496, its name is not proven: the loot of a Builder Base defense is in the loot cart.</summary>
        public virtual void Slot496(LogicLong rewardId, int elixirCount)
        {
        }

        /// <summary>v17.360.13 slot +720, its name is not proven: a reward of the clan event was claimed.</summary>
        public virtual void Slot720(LogicLong allianceId, int eventId, int tierIndex, LogicDataSlot reward, int count)
        {
        }

        /// <summary>v17.360.13 slot +992, its name is not proven: the player attacks in another kind of matchmaking.</summary>
        public virtual void Slot992(int matchmakingType)
        {
        }

        /// <summary>v17.360.13 slot +1224, its name is not proven: the trophies of the Builder Base have changed.</summary>
        public virtual void Slot1224(int value1, int value2)
        {
        }

        /// <summary>v17.360.13 slot +32, its name is not proven: the player has changed the own name.</summary>
        public virtual void Slot32(int nameChangeState, string oldName, string newName, int cost, int villageType)
        {
        }

        /// <summary>v17.360.13 slot +1032, its name is not proven: a boost has started.</summary>
        public virtual void Slot1032(string reason, string boost, int seconds, int value)
        {
        }

        /// <summary>v17.360.13 slot +1160, its name is not proven: a hero wears an item.</summary>
        public virtual void Slot1160(LogicCharacterData characterData, LogicCharacterItemData itemData, int slot)
        {
        }

        /// <summary>v17.360.13 slot +1168, its name is not proven: a hero has taken off an item.</summary>
        public virtual void Slot1168(LogicCharacterData characterData, LogicCharacterItemData itemData, int slot)
        {
        }

        /// <summary>v17.360.13 slot +1176, its name is not proven: the blacksmith has upgraded an item.</summary>
        public virtual void Slot1176(LogicCharacterItemData itemData, int upgradeLevel)
        {
        }

        /// <summary>v17.360.13 slot +1184, its name is not proven: the player has seen a new item.</summary>
        public virtual void Slot1184(LogicCharacterItemData itemData)
        {
        }

        /// <summary>v17.360.13 slot +1192, its name is not proven: the player has used an item for the first time.</summary>
        public virtual void Slot1192(LogicCharacterItemData itemData)
        {
        }

        /// <summary>v17.360.13 slot +40, its name is not proven: false when the player cannot take the name.</summary>
        public virtual bool Slot40(string name)
        {
            return true;
        }

        /// <summary>v17.360.13 slot +136, its name is not proven: a building was used up by a merge.</summary>
        public virtual void Slot136(int globalId, int dataId, int upgradeLevel)
        {
        }

        /// <summary>v17.360.13 slot +864, its name is not proven: the player used up a magic item.</summary>
        public virtual void Slot864(LogicData data, int type, int globalId, int value1, int count, int newCount, int villageType)
        {
        }

        /// <summary>v17.360.13 slot +312, its name is not proven: a troop came to the Clan Castle without a clan mate.</summary>
        public virtual void Slot312(LogicCombatItemData data, int upgradeLevel)
        {
        }

        public virtual void Slot664()
        {
        }

        public virtual void Slot672()
        {
        }

        /// <summary>v17.360.13 slot +704, its name is not proven: the player gave the collected resources to the event of the clan.</summary>
        public virtual void Slot704(int eventId, int count)
        {
        }

        /// <summary>v17.360.13 slot +712, its name is not proven: the player claims a reward of the event of the clan.</summary>
        /// <param name="progress">the progress that the reward needs</param>
        public virtual void Slot712(LogicLong allianceId, int eventId, int tierIndex, long progress)
        {
        }

        /// <summary>v17.360.13 slot +856, its name is not proven: the player got a magic item.</summary>
        public virtual void Slot856(LogicData data, int type, int count, int newCount, LogicResourceData costResource, int cost)
        {
        }

        /// <summary>v17.360.13 slot +952, its name is not proven: the player bought something in the shop of an event.</summary>
        public virtual void Slot952(int eventId, int variantId, int cost, int newCount, LogicData data, int count)
        {
        }

        /// <summary>v17.360.13 slot +1136, its name is not proven: the player paid for troops in the Clan Castle.</summary>
        public virtual void Slot1136(LogicResourceData costResource, int count, LogicCombatItemData data, int upgradeLevel, int unitCount)
        {
        }

        /// <summary>v17.360.13 slot +1152, its name is not proven: the player claimed an item of a hero.</summary>
        public virtual void Slot1152(LogicCharacterItemData itemData)
        {
        }

        /// <summary>v17.360.13 slot +464, its name is not proven: the clan accepts a friendly war.</summary>
        public virtual void Slot464(LogicArrayList<LogicLong> excludedPlayerIds, LogicArrayList<LogicLong> includedPlayerIds, LogicLong enemyAllianceId, LogicLong streamEntryId, LogicData battleModifierData)
        {
        }

        /// <summary>v17.360.13 slot +472, its name is not proven: the clan starts a war of a tournament.</summary>
        public virtual void Slot472(LogicArrayList<LogicLong> playerIds, LogicLong enemyAllianceId, int eventId, string message)
        {
        }

        /// <summary>v17.360.13 slot +480, its name is not proven: the war of the clan is saved for later.</summary>
        public virtual void Slot480()
        {
        }

        /// <summary>v17.360.13 slot +744, its name is not proven: the leaders ask who takes part in the next war.</summary>
        public virtual void Slot744(string message)
        {
        }

        /// <summary>v17.360.13 slot +752, its name is not proven: the leaders end the question who takes part in the next war.</summary>
        public virtual void Slot752()
        {
        }

        /// <summary>v17.360.13 slot +776, its name is not proven: the player withdraws the friendly challenge.</summary>
        public virtual void Slot776()
        {
        }

        /// <summary>v17.360.13 slot +808, its name is not proven: the player has a layout for friendly wars.</summary>
        public virtual void Slot808()
        {
        }

        /// <summary>v17.360.13 slot +872, its name is not proven: the clan joins the war league.</summary>
        public virtual void Slot872(int value32, LogicArrayList<LogicLong> excludedPlayerIds, LogicArrayList<LogicLong> includedPlayerIds)
        {
        }

        /// <summary>v17.360.13 slot +984, its name is not proven: the player attacks a goblin village.</summary>
        public virtual void Slot984(LogicNpcData npcData)
        {
        }

        /// <summary>v17.360.13 slot +616, its name is not proven: the attacker of a war asks for the hidden objects of the base.</summary>
        public virtual void Slot616(LogicJSONArray warBuildings, LogicJSONArray warTraps, LogicArrayList<LogicUnitSlot> warCastleUnits)
        {
        }

        // LogicStreakEventManager::advanceStreak and ::resetStreak report the tier change here.
        public virtual void Slot976(int eventId, int variantId, int change, int tier, int value5, int value6)
        {
        }

        public virtual void Slot208()
        {
        }

        public virtual void Slot216(long delayMillis)
        {
        }
    }
}