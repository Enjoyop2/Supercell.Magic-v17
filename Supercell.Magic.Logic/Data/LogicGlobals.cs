namespace Supercell.Magic.Logic.Data
{
    using System.Collections.Generic;
    using Supercell.Magic.Logic.Calendar;
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Logic.Worker;
    using Supercell.Magic.Titan.CSV;
    using Supercell.Magic.Titan.Debug;
    using Supercell.Magic.Titan.Math;
    using Supercell.Magic.Titan.Util;

    public class LogicGlobals : LogicDataTable
    {
        private int m_speedUpDiamondCostPerMin;
        private int m_speedUpDiamondCostPerHour;
        private int m_speedUpDiamondCostPerDay;
        private int m_speedUpDiamondCostPerWeek;
        private int m_speedUpDiamondCostPerMinVillage2;
        private int m_speedUpDiamondCostPerHourVillage2;
        private int m_speedUpDiamondCostPerDayVillage2;
        private int m_speedUpDiamondCostPerWeekVillage2;

        private int m_resourceDiamondCost100;
        private int m_resourceDiamondCost1000;
        private int m_resourceDiamondCost10000;
        private int m_resourceDiamondCost100000;
        private int m_resourceDiamondCost1000000;
        private int m_resourceDiamondCost10000000;
        private int m_village2ResourceDiamondCost100;
        private int m_village2ResourceDiamondCost1000;
        private int m_village2ResourceDiamondCost10000;
        private int m_village2resourceDiamondCost100000;
        private int m_village2resourceDiamondCost1000000;
        private int m_village2ResourceDiamondCost10000000;
        private int m_darkElixirDiamondCost1;
        private int m_commonOreDiamondCost1;
        private int m_commonOreDiamondCost10;
        private int m_commonOreDiamondCost100;
        private int m_rareOreDiamondCost;
        private int m_epicOreDiamondCost;
        private int m_darkElixirDiamondCost10;
        private int m_darkElixirDiamondCost100;
        private int m_darkElixirDiamondCost1000;
        private int m_darkElixirDiamondCost10000;
        private int m_darkElixirDiamondCost100000;

        private int m_freeUnitHousingCapPercentage;
        private int m_freeHeroHealthCap;
        private int m_startingDiamonds;
        private int m_startingElixir;
        private int m_startingElixir2;
        private int m_startingGold;
        private int m_startingGold2;
        private int m_liveReplayFrequencySecs;
        private int m_challengeBaseSaveCooldown;
        private int m_allianceTroopRequestCooldown;
        private int m_pauseBoostsThresholdSeconds;
        private int m_thUpgradeStarBonusBoostMultiplier;
        private int m_minTownHallLevelForTraderGemOffers;
        private int m_minTownHallLevelForTrader;
        private int m_minBuildingsForValidLegendLayout;
        private int m_shoveledObstacleMaxCount;
        private int m_nameChangeCooldownSeconds;
        private int[] m_nameChangeGemCost;
        private int m_townHallUpgradeEasyAttackCount;
        private int m_supportCreatorValidSeconds;
        private int m_clanTagCount;
        private int m_recruitRecommenderOptInSeconds;
        private int m_arrangeWarCooldown;
        private int m_clanMailCooldown;
        private int m_replayShareCooldown;
        private int m_elderKickCooldown;
        private int m_challengeCooldown;
        private int m_allianceCreateCost;
        private int m_clockTowerBoostCooldownSecs;
        private int m_clampLongTimeStampsToDays;
        private int m_workerCostSecondBuildCost;
        private int m_workerCostThirdBuildCost;
        private int m_workerCostFourthBuildCost;
        private int m_workerCostFifthBuildCost;
        private int m_challengeBaseCooldownEnabledOnTh;
        private int m_obstacleRespawnSecs;
        private int m_builderBaseObstacleRespawnSecs;
        private int m_tallGrassRespawnSecs;
        private int m_obstacleMaxCount;
        private int m_resourceProductionLootPercentage;
        private int m_darkElixirProductionLootPercentage;
        private int m_village2MinTownHallLevelForDestructObstacle;
        private int m_attackVillage2PreparationLengthSecs;
        private int m_attackPreparationLengthSecs;
        private int m_attackLengthSecs;
        private int m_attackVillage2LengthSecs;
        private int m_village2StartUnitLevel;
        private int m_resourceProductionBoostSecs;
        private int m_barracksBoostSecs;
        private int m_spellFactoryBoostSecs;
        private int m_heroRestBoostSecs;
        private int m_boosterDiamondDivider;
        private int m_upgradingProductionBuildingSlowdownPercentage;
        private int m_maxArmyBoosterCost;
        private int m_maxArmyBoosterSecs;
        private int m_buildersBoosterSecs;
        private int m_buildersBoosterSpeedUp;
        private int m_clockTowerBoosterSecs;
        private int m_heroPotionBoosterSecs;
        private int m_laboratoryBoosterSecs;
        private int m_laboratoryBoosterSpeedUp;
        private int m_petShopBoosterSecs;
        private int m_petShopBoosterSpeedUp;
        private int m_troopTrainingSpeedUpCostTutorial;
        private int m_newTrainingBoostBarracksCost;
        private int m_newTrainingBoostLaboratoryCost;
        private int m_personalBreakLimitSeconds;
        private int m_enablePresetsTownHallLevel;
        private int m_minTownHallLevelForEmotes;
        private int m_maxAllianceFeedbackMessageLength;
        private int m_maxAllianceMailLength;
        private int m_maxMessageLength;
        private int m_newbieProtectionLevel;
        private int m_allianceLevelCapitalUnlocks;
        private int m_minTownHallLevelForCapital;
        private int m_maxMedals;
        private int m_progressTrackEventTokenMaxAmount;
        private int m_progressTrackEventResourceMaxAmount;
        private int m_darkElixirToElixirValueMultiplier;
        private int m_medalGemConversionPct;
        private int m_maxCapitalReward;
        private int m_superchargeUpgradeReward;
        private int m_craftedDefenseUpgradeReward;
        private int m_maxPrestigeResourceAmount;
        private int m_defensiveCapitalRewardDenominator;
        private int m_oldCapitalScoreWeightPercentage;
        private int m_maxCapitalOffensiveRewardPerAttack;
        private int m_maxCapitalAverageLootPerAttack;
        private int m_capitalAttackBonusMultiplier;
        private bool m_capitalAttackBonusScaleByRemainingHitpoints;
        private int m_capitalRewardGemConversionPct;
        private bool m_useSiegeInPresets;
        private bool m_cleanUpPresetArmiesFromCalendarUnits;
        private bool m_cleanUpCalendarUnits;
        private bool m_cleanUpAllianceUnits;
        private int m_maxActiveSuperLicences;
        private int m_minTownHallLevelForSuperLicences;
        private int m_villagersCooldownTime;
        private bool m_npcChallengeTestEnabled;
        private bool m_useStarBonus;
        private int m_maxTroopDonationCount;
        private int m_maxSpellDonationCount;
        private int m_maxSiegeDonationCount;
        private int m_allianceWarNumAttacks;
        private int m_allianceWarPreparationDuration;
        private int m_allianceWarAttackDuration;
        private int m_allianceWarAttackWinExpMultiplier;
        private int m_allianceWarLootBonusPercentWin;
        private int m_allianceWarLootBonusPercentLose;
        private int m_allianceWarLootBonusPercentDraw;
        private int[] m_allianceWarStarsBonusPercent;
        private int[] m_allianceWarStarsBonusExp;
        private int m_allianceWarWinBonusExp;
        private bool m_allowWarPracticeAttacks;
        private int m_warTieBreakingMode;
        private bool m_warExpAvailable;
        private bool m_warBasesLockedDuringPreparation;
        private bool m_endWarIfNoAttacksLeft;
        private bool m_publishWarLogByDefault;
        private bool m_fixWarPrepBuildingVisibility;
        private bool m_useArrangedWars;
        private int m_arrangedWarItemsFirstXItemsNotInProduction;
        private int[] m_arrangedWarDurationsMinutes;
        private int[] m_arrangedWarPreparationDurationsMinutes;
        private bool m_useAllianceWarsXpByStrength;
        private int m_maxFriendlyWarOpenChallengesAtSameTime;
        private int m_maxWarCallsForPlayer;
        private int m_maxWarCallsForTarget;
        private bool m_enableWarDonationXp;
        private int m_spellDonateXPMultiplier;
        private int m_siegeDonateXPMultiplier;
        private int m_spellDonateCostMultiplier;
        private int m_siegeDonateCostMultiplier;
        private int m_enableNameChangeTownHallLevel;
        private int m_starBonusCooldownMinutes;
        private int m_bunkerSearchTime;
        private int m_airWardenTargetedEffectOffset;
        private int m_maxSpawnDistance;
        private int m_maxSpawnDistanceCapital;
        private int m_tornadoSiegeForceTier;
        private bool m_applyActiveSpellsForDeployedTroops;
        private int m_forceNewTargetJumpMaxNoise;
        private int m_reviveMaxHitpoints;
        private int m_petSpawnDelay;
        private int m_clanCastleRadius;
        private int m_clanDefenderSearchRadius;
        private int m_lootCartReengagementMinSecs;
        private int m_lootCartReengagementMaxSecs;
        private int m_battlePassMinTownHall;
        private int m_progressTrackEventEndNotificationPeriodHours;
        private int m_progressTrackEventTokenGoldConversionMultiplier;
        private int m_clanGamesMinTownHall;
        private int m_clanGamesTrashCooldownSkipCostPercentage;
        private int m_clanGamesMaxTrashCooldown;
        private int m_clanGamesTrashCooldownIncrement;
        private int m_clanGamesInitialTrashCooldown;
        private int m_clanGamesTimeBeforeEndLastTask;
        private int m_clanGamesDelayAfterEndForScore;
        private bool m_clanGamesAutoExpireRewardsOnTimeLimit;
        private bool m_clanGamesAutoExpireRewardsOnNewGames;
        private int m_clanGamesMaxTimeAfterEventForRewards;
        private int m_battlePassTierSkipCost;
        private int m_battlePassStartingSeasonBankSize;
        private int m_battlePassStartingBuilderSeasonBankSize;
        private int m_battlePassRepurchaseRewardMaxDaysAfterLast;
        private int m_battlePassRepurchaseRewardExtraPoints;
        private bool m_battlePassAutoProgressImpossibleTasks;
        private int m_battlePassResourceRewardAltGems;
        private int m_battlePassStartBonusMinDaysLeft;
        private int m_battlePassStartBonusMaxDaysLeft;
        private int m_battlePassStartBonusMinPercentage;
        private int m_battlePassStartBonusMaxPercentage;
        private int m_minAbsenceTriggerReengagementSeconds;
        private int m_maxAbsenceReengagementScalingSeconds;
        private int m_minTimeTriggerReengagementSeconds;
        private int m_minReengagementScaling;
        private int m_minReengagementTownHall;
        private int m_reengagementStarBonusBoostSeconds;
        private int m_reengagementVillageGuardSeconds;
        private int m_reengagementTrophyDecayPercentage;
        private int m_reengagementPvpVeryEasyAttackCount;
        private int m_reengagementPvpEasyAttackCount;
        private int m_reengagementStaleFlowSeconds;
        private int m_reengagementReinforcementCountdown;
        private int m_reengagementReinforcementMaxHousingFilled;
        private int m_autoReturnMainVillageSeconds;
        private bool m_useReengagementEvent;
        private bool m_useFallbackReengagement;
        private bool m_revokeAllowNegativeResources;
        private bool m_negativeResourcesEnabled;
        private bool m_revokeAllowNegativeBoosters;
        private bool m_eventRewardOverflowAllowed;
        private bool m_canMemberEditWarToolsNotes;
        private bool m_canElderEditWarToolsNotes;
        private bool m_useWarTools;
        private bool m_enableTrader;
        private bool m_supportCreatorEnabled;
        private bool m_enableChatTagging;
        private int m_warMaxExcludeMembers;
        private int m_minerTargetRandPercentage;
        private int m_minerSpeedRandPercentage;
        private int m_minerHideTime;
        private int m_minerHideTimeRandom;
        private int m_townHallLootPercentage;
        private int m_charVsCharRandomDistanceLimit;
        private int m_charVsCharRadiusForAttacker;
        private int m_targetListSize;
        private int m_heroStopTime;
        private int m_delayBetweenStages;
        private int m_armyReadyCapacityLeft;
        private int m_minimumChangeForRealBattle;
        private int m_boosterHeroPotionAddLevels;
        private bool m_useOldReload;
        private bool m_saveSpellState;
        private bool m_useEffectForDefendingHeroIndicator;
        private bool m_liveReplayOnOwnBaseUnderAttack;
        private bool m_battlelogStoresClanCastleTroopsSeparately;
        private bool m_replayRemoveUntriggered;
        private bool m_builderBaseSnapshotSaveHome;
        private bool m_cleanUpBuilderBaseUnits;

        private int m_maxTargetListSize;
        private int m_extraTargetPathCostPenalty;
        private int m_infernoDragonBeamCooldownTime;
        private int m_allowRepairAfterDamageTicks;
        private int m_forceNewTargetDefaultMaxNoise;
        private int m_forceNewTargetTeslaMaxNoise;
        private int m_cloneHealerWeightPercent;
        private int m_movementOverrideCooldownMS;
        private int m_triggerModulo;
        private int m_proximityTickModulo;
        private bool m_alwaysSearchPassablePushEnd;
        private bool m_rescueStuckOnUnpassable;
        private int m_guardianTickModulo;
        private bool m_constantHitBoxRadiusForFlyingUnits;
        private bool m_stickToTargetedBuildingWhenForcingRetarget;
        private bool m_wardenWaitsForGroupRetargeting;

        private int m_clockTowerBoostMultiplier;
        private int m_resourceProductionBoostMultiplier;
        private int m_spellTrainingCostMultiplier;
        private int m_spellSpeedUpCostMultiplier;
        private int m_heroHealthSpeedUpCostMultipler;
        private int m_troopRequestSpeedUpCostMultiplier;
        private int m_cardCollectionRequestSpeedUpCostMultiplier;
        private int m_troopTrainingCostMultiplier;
        private int m_speedUpBoostCooldownCostMultiplier;
        private int m_spellHousingCostMultiplier;
        private int m_unitHousingCostMultiplier;
        private int m_heroHousingCostMultiplier;
        private int m_unitHousingCostMultiplierForTotal;
        private int m_spellHousingCostMultiplierForTotal;
        private int m_heroHousingCostMultiplierForTotal;
        private int m_allianceUnitHousingCostMultiplierForTotal;
        private int m_barracksBoostNewMultiplier;
        private int m_barracksBoostMultiplier;
        private int m_spellFactoryBoostNewMultiplier;
        private int m_spellFactoryBoostMultiplier;
        private int m_clockTowerSpeedUpMultiplier;
        private int m_heroRestBoostMultiplier;
        private int m_buildCancelMultiplier;
        private int m_heroUpgradeCancelMultiplier;
        private int m_village2FirstVictoryTrophies;
        private int m_village2FirstVictoryGold;
        private int m_village2FirstVictoryElixir;
        private int m_duelLootLimitFreeSpeedUps;
        private int m_newbieShieldHours;
        private int m_bookmarksMaxAlliances;
        private int m_layoutSlot2THLevel;
        private int m_layoutSlot3THLevel;
        private int m_layoutSlot2THLevelVillage2;
        private int m_layoutSlot3THLevelVillage2;
        private int m_scoreMultiplierOnAttackLose;
        private int m_eloOffsetDampeningFactor;
        private int m_eloOffsetDampeningLimit;
        private int m_eloOffsetDampeningScoreLimit;
        private int m_starBonusStarCount;
        private int m_starBonusSmallRewardCount;
        private int m_siegeDonateCountMultiplier;
        private int m_guardianPoisonAttackSpeedMultiplier;
        private int m_guardianPoisonSpeedMultiplier;
        private int m_lootCartEnabledForTH;
        private int m_lootCartDefensePercentage;
        private int m_shieldTriggerPercentageHousingSpace;
        private int m_defaultDefenseVillageGuard;
        private int m_wallCostBase;
        private int m_hiddenBuildingAppearDestructionPercentage;
        private int m_heroRageMultiplier;
        private int m_heroRageSpeedMultiplier;
        private int m_warLootPercentage;
        private int m_blockedAttackPositionPenalty;
        private int m_capitalBuildingNoDeployMargin;
        private int m_maybeBlockedAttackPositionPenalty;
        private int m_temperatureMapVisionMultiplier;
        private int m_temperatureMapVisionOffset;
        private int m_maxAttackPositionCircleRadius;
        private int m_undergroundUnitGroundSpeedPercentage;
        private int m_wallBreakerSmartCountLimit;
        private int m_wallBreakerSmartRadius;
        private int m_wallBreakerSmartRetargetLimit;
        private int m_selectedWallTime;
        private int m_forgetTargetTime;
        private int m_allianceAlertRadius;
        private int m_shrinkSpellDurationSeconds;

        private bool m_alertOnlyWhenCloseEnough;
        private bool m_useTroopWalksOutFromTraining;
        private bool m_doMigrationFromOldTrainingToNew;
        private bool m_commandRateLimiterSupport;
        private bool m_useVillageObjects;
        private bool m_useVersusBattle;
        private bool m_dragInTraining;
        private bool m_liveReplayEnabled;
        private bool m_revertBrokenWarLayouts;
        private bool m_removeRevengeWhenBattleIsLoaded;
        private bool m_completeConstructionOnlyHome;
        private bool m_useNewSpeedUpCalculation;
        private bool m_clampBuildingTimes;
        private bool m_clampUpgradesTimes;
        private bool m_clampAvatarTimersToMax;
        private bool m_stopBoostPauseWhenBoostTimeZeroOnLoad;
        private bool m_fixClanPortalBattleNotEnding;
        private bool m_fixMergeOldBarrackBoostPausing;
        private bool m_saveVillageObjects;
        private bool m_startInLastUsedVillage;
        private bool m_workerForZeroBuildingTime;
        private bool m_requireAllBuildingsPlacedForTownHallUpgrade;
        private bool m_adjustEndSubtickUseCurrentTime;
        private bool m_collectAllResourcesAtOnce;
        private bool m_useSwapBuildings;
        private bool m_treasurySizeBasedOnTawnHall;
        private bool m_validateTroopUpgradeLevels;
        private bool m_allowCancelBuildingConstruction;
        private bool m_enableTroopDeletion;
        private bool m_enablePresets;
        private bool m_enableNameChange;
        private bool m_enableQuickDonate;
        private bool m_enableQuickDonateWar;
        private bool m_useTownHallLootPenaltyInWar;
        private bool m_allowClanCastleDeployOnObstacles;
        private bool m_boosterMaxOutHeroes;
        private bool m_siegeMachineUseDoubleTapDeployFix;
        private bool m_useDeployStep3StarsWarningPopup;
        private bool m_skeletonOpenClanCastle;
        private int m_elixirDonationPerGemMultiplier;
        private int m_darkElixirDonationPerGemMultiplier;
        private bool m_enableRequiredTroopRequest;
        private bool m_useTroopRequestSpeedUp;
        private bool m_eloOffsetDampeningEnabled;
        private bool m_enableLeagues;
        private bool m_revengeGiveLeagueBonus;
        private bool m_revengeGiveStarBonus;
        private bool m_allowStarsOverflowInStarBonus;
        private bool m_magicShieldUnlocked;
        private bool m_readyForWarAttackCheck;
        private bool m_useMoreAccurateLootCap;
        private bool m_showNpcLootInStorages;
        private bool m_showLegendLootInStorages;
        private bool m_useGoblinPracticeStarBugWorkaround;
        private bool m_enableDefendingAllianceTroopJump;
        private bool m_useWallWeightsForJumpSpell;
        private bool m_jumpWhenHitJumpable;
        private bool m_slideAlongObstacles;
        private bool m_siegeMachineSelfDestructOnReachingTarget;
        private bool m_pruneAttackPositionEvaluationPaths;
        private bool m_pruneMovementPaths;
        private bool m_retargetWhenExitingJumpSpell;
        private bool m_useHeatMapInAttackPositionSelection;
        private bool m_useAccurateRoundingForMovement;
        private bool m_useMoreAttackPositionsOnArcs;
        private bool m_useBlockedSegmentHandling;
        private bool m_guardPostNotFunctionalUnderUpgrade;
        private bool m_repathDuringFly;
        private bool m_useAttackPosRandomOn1stTarget;
        private bool m_valkyriePrefers4Buildings;
        private bool m_tighterAttackPosition;
        private bool m_allianceTroopsPatrol;
        private bool m_wallBreakerUseRooms;
        private bool m_rememberOriginalTarget;
        private bool m_ignoreAllianceAlertForNonValidTargets;
        private bool m_restartAttackTimerOnAreaDamageTurrets;
        private bool m_clearAlertStateIfNoTargetFound;
        private bool m_movingUnitsUseSimpleSelect;
        private bool m_morePreciseTargetSelection;
        private bool m_useSmarterHealer;
        private bool m_usePoisonAvoidance;
        private bool m_removeUntriggeredTesla;

        private int[] m_village2TroopHousingBuildCost;
        private int[] m_village2TroopHousingBuildTimeSecs;
        private int[] m_reinforcementCampCost;
        private int[] m_reinforcementCampBuildTimeSecs;
        private int m_builderBaseTroopTypeWeightMultiplier;
        private int m_builderBaseReinforcementCampWeightMultiplier;
        private int[] m_lootMultiplierByTownHallDifference;
        private int[] m_clockTowerBoostSecs;
        private int[] m_layoutGemPrices;
        private int[] m_allianceScoreLimit;
        private int[] m_leagueBonusPercentages;
        private int[] m_leagueBonusAltPercentages;
        private int[] m_forgeSlotsRequiredTownHall;
        private int[] m_capitalResourceCaps;
        private int[] m_capitalRewardCaps;

        private int m_battlePassAutoForgeSlotDiscountPercentage;

        private LogicGlobalData m_heroSlotCountData;
        private bool m_heroDefenceAutoHeal;
        private bool m_retargetAfterDestroyingWall;
        private bool m_useSmartSpringTraps;
        private int[] m_shieldHours;
        private int[] m_lostLootToShield;
        private int[] m_attackShieldReduceHours;
        private int[] m_healStackPercent;
        private int[] m_seasonalDefenseStrengthWeights;
        private int[] m_attackerScaledKFactors;
        private int[] m_defenderScaledKFactors;
        private int m_unscaledKFactor;
        private bool m_limitTrophiesOutsideLegends;
        private bool m_enableAutomaticTraining;
        private int m_allianceUnitHousingCostMultiplier;
        private int m_petHousingCostMultiplier;

        private LogicResourceData m_allianceCreateResourceData;
        private LogicCharacterData m_village2StartUnit;
        private LogicResourceData m_builderSkinResourceData;
        private int m_builderSkinCost;

        public LogicGlobals(CSVTable table, LogicDataType index) : base(table, index)
        {
        }

        public override void CreateReferences()
        {
            base.CreateReferences();

            this.m_freeUnitHousingCapPercentage = this.GetIntValue("FREE_UNIT_HOUSING_CAP_PERCENTAGE");
            this.m_freeHeroHealthCap = this.GetIntValue("FREE_HERO_HEALTH_CAP");

            this.m_speedUpDiamondCostPerMin = this.GetIntValue("SPEED_UP_DIAMOND_COST_1_MIN");
            this.m_speedUpDiamondCostPerHour = this.GetIntValue("SPEED_UP_DIAMOND_COST_1_HOUR");
            this.m_speedUpDiamondCostPerDay = this.GetIntValue("SPEED_UP_DIAMOND_COST_24_HOURS");
            this.m_speedUpDiamondCostPerWeek = this.GetIntValue("SPEED_UP_DIAMOND_COST_1_WEEK");
            this.m_speedUpDiamondCostPerMinVillage2 = this.GetIntValue("VILLAGE2_SPEED_UP_DIAMOND_COST_1_MIN");
            this.m_speedUpDiamondCostPerHourVillage2 = this.GetIntValue("VILLAGE2_SPEED_UP_DIAMOND_COST_1_HOUR");
            this.m_speedUpDiamondCostPerDayVillage2 = this.GetIntValue("VILLAGE2_SPEED_UP_DIAMOND_COST_24_HOURS");
            this.m_speedUpDiamondCostPerWeekVillage2 = this.GetIntValue("VILLAGE2_SPEED_UP_DIAMOND_COST_1_WEEK");

            this.m_resourceDiamondCost100 = this.GetIntValue("RESOURCE_DIAMOND_COST_100");
            this.m_resourceDiamondCost1000 = this.GetIntValue("RESOURCE_DIAMOND_COST_1000");
            this.m_resourceDiamondCost10000 = this.GetIntValue("RESOURCE_DIAMOND_COST_10000");
            this.m_resourceDiamondCost100000 = this.GetIntValue("RESOURCE_DIAMOND_COST_100000");
            this.m_resourceDiamondCost1000000 = this.GetIntValue("RESOURCE_DIAMOND_COST_1000000");
            this.m_resourceDiamondCost10000000 = this.GetIntValue("RESOURCE_DIAMOND_COST_10000000");
            this.m_village2ResourceDiamondCost100 = this.GetIntValue("VILLAGE2_RESOURCE_DIAMOND_COST_100");
            this.m_village2ResourceDiamondCost1000 = this.GetIntValue("VILLAGE2_RESOURCE_DIAMOND_COST_1000");
            this.m_village2ResourceDiamondCost10000 = this.GetIntValue("VILLAGE2_RESOURCE_DIAMOND_COST_10000");
            this.m_village2resourceDiamondCost100000 = this.GetIntValue("VILLAGE2_RESOURCE_DIAMOND_COST_100000");
            this.m_village2resourceDiamondCost1000000 = this.GetIntValue("VILLAGE2_RESOURCE_DIAMOND_COST_1000000");
            this.m_village2ResourceDiamondCost10000000 = this.GetIntValue("VILLAGE2_RESOURCE_DIAMOND_COST_10000000");
            this.m_darkElixirDiamondCost1 = this.GetIntValue("DARK_ELIXIR_DIAMOND_COST_1");
            this.m_darkElixirDiamondCost10 = this.GetIntValue("DARK_ELIXIR_DIAMOND_COST_10");
            this.m_darkElixirDiamondCost100 = this.GetIntValue("DARK_ELIXIR_DIAMOND_COST_100");
            this.m_darkElixirDiamondCost1000 = this.GetIntValue("DARK_ELIXIR_DIAMOND_COST_1000");
            this.m_darkElixirDiamondCost10000 = this.GetIntValue("DARK_ELIXIR_DIAMOND_COST_10000");
            this.m_darkElixirDiamondCost100000 = this.GetIntValue("DARK_ELIXIR_DIAMOND_COST_100000");

            this.m_startingDiamonds = this.GetIntValue("STARTING_DIAMONDS");
            this.m_startingGold = this.GetIntValue("STARTING_GOLD");
            this.m_startingElixir = this.GetIntValue("STARTING_ELIXIR");
            this.m_startingGold2 = this.GetIntValue("STARTING_GOLD2");
            this.m_startingElixir2 = this.GetIntValue("STARTING_ELIXIR2");
            this.m_liveReplayFrequencySecs = this.GetIntValue("LIVE_REPLAY_UPDATE_FREQUENCY_SECONDS");
            this.m_challengeBaseSaveCooldown = this.GetIntValue("CHALLENGE_BASE_SAVE_COOLDOWN");
            this.m_allianceCreateCost = this.GetIntValue("ALLIANCE_CREATE_COST");
            this.m_clockTowerBoostCooldownSecs = 60 * this.GetIntValue("CLOCK_TOWER_BOOST_COOLDOWN_MINS");
            this.m_clampLongTimeStampsToDays = this.GetIntValue("CLAMP_LONG_TIME_STAMPS_TO_DAYS");
            int commonOreDiamondCost = this.GetIntValue("COMMON_ORE_DIAMOND_COST");
            this.m_commonOreDiamondCost1 = this.GetGlobalData("COMMON_ORE_DIAMOND_COST_1")?.GetNumberValue() ?? commonOreDiamondCost;
            this.m_commonOreDiamondCost10 = this.GetGlobalData("COMMON_ORE_DIAMOND_COST_10")?.GetNumberValue() ?? 10 * commonOreDiamondCost;
            this.m_commonOreDiamondCost100 = this.GetGlobalData("COMMON_ORE_DIAMOND_COST_100")?.GetNumberValue() ?? 100 * commonOreDiamondCost;
            this.m_rareOreDiamondCost = this.GetIntValue("RARE_ORE_DIAMOND_COST");
            this.m_epicOreDiamondCost = this.GetIntValue("EPIC_ORE_DIAMOND_COST");
            this.m_workerCostSecondBuildCost = this.GetIntValue("WORKER_COST_2ND");
            this.m_workerCostThirdBuildCost = this.GetIntValue("WORKER_COST_3RD");
            this.m_workerCostFourthBuildCost = this.GetIntValue("WORKER_COST_4TH");
            this.m_workerCostFifthBuildCost = this.GetIntValue("WORKER_COST_5TH");
            this.m_challengeBaseCooldownEnabledOnTh = this.GetIntValue("CHALLENGE_BASE_COOLDOWN_ENABLED_ON_TH") - 1;
            this.m_obstacleRespawnSecs = this.GetIntValue("OBSTACLE_RESPAWN_SECONDS");

            if (this.m_obstacleRespawnSecs < 3600)
            {
                Debugger.Error("Globals.csv - OBSTACLE_RESPAWN_SECONDS is smaller than 3600");
            }

            this.m_builderBaseObstacleRespawnSecs = this.GetIntValue("BUILDER_BASE_OBSTACLE_RESPAWN_SECONDS");

            if (this.m_builderBaseObstacleRespawnSecs < 3600)
            {
                Debugger.Error("Globals.csv - BUILDER_BASE_OBSTACLE_RESPAWN_SECONDS is smaller than 3600");
            }

            this.m_obstacleMaxCount = this.GetIntValue("OBSTACLE_COUNT_MAX");
            this.m_resourceProductionLootPercentage = this.GetIntValue("RESOURCE_PRODUCTION_LOOT_PERCENTAGE");
            this.m_darkElixirProductionLootPercentage = this.GetIntValue("RESOURCE_PRODUCTION_LOOT_PERCENTAGE_DARK_ELIXIR");
            this.m_village2MinTownHallLevelForDestructObstacle = this.GetIntValue("VILLAGE2_DO_NOT_ALLOW_CLEAR_OBSTACLE_TH");
            this.m_attackVillage2PreparationLengthSecs = this.GetIntValue("ATTACK_PREPARATION_LENGTH_VILLAGE2_SEC");
            this.m_attackPreparationLengthSecs = this.GetIntValue("ATTACK_PREPARATION_LENGTH_SEC");
            this.m_attackLengthSecs = this.GetIntValue("ATTACK_LENGTH_SEC");
            this.m_attackVillage2LengthSecs = this.GetIntValue("ATTACK_LENGTH_VILLAGE2_SEC");
            this.m_village2StartUnitLevel = this.GetIntValue("VILLAGE2_START_UNIT_LEVEL");
            this.m_resourceProductionBoostSecs = 60 * this.GetIntValue("RESOURCE_PRODUCTION_BOOST_MINS");
            this.m_barracksBoostSecs = 60 * this.GetIntValue("BARRACKS_BOOST_MINS");
            this.m_spellFactoryBoostSecs = 60 * this.GetIntValue("SPELL_FACTORY_BOOST_MINS");
            this.m_heroRestBoostSecs = 60 * this.GetIntValue("HERO_REST_BOOST_MINS");
            this.m_boosterDiamondDivider = this.GetIntValue("BOOSTER_DIAMOND_DIVIDER");
            this.m_upgradingProductionBuildingSlowdownPercentage = this.GetIntValue("UPGRADING_PRODUCTION_BUILDING_SLOWDOWN_PERCENTAGE");
            this.m_maxArmyBoosterCost = this.GetIntValue("BOOSTER_MAX_OUT_ARMY_COST");
            this.m_maxArmyBoosterSecs = this.GetIntValue("BOOSTER_MAX_OUT_ARMY_DURATION");
            this.m_buildersBoosterSecs = this.GetIntValue("BOOSTER_BUILDERS_DURATION");
            this.m_buildersBoosterSpeedUp = this.GetIntValue("BOOSTER_BUILDERS_SPEEDUP");
            this.m_clockTowerBoosterSecs = this.GetIntValue("BOOSTER_CLOCKTOWER_DURATION");
            this.m_heroPotionBoosterSecs = this.GetIntValue("BOOSTER_HERO_POTION_DURATION");
            this.m_laboratoryBoosterSecs = this.GetIntValue("BOOSTER_LABORATORY_DURATION");
            this.m_laboratoryBoosterSpeedUp = this.GetIntValue("BOOSTER_LABORATORY_SPEEDUP");
            this.m_petShopBoosterSecs = this.GetIntValue("BOOSTER_PET_SHOP_DURATION");
            this.m_petShopBoosterSpeedUp = this.GetIntValue("BOOSTER_PET_SHOP_SPEEDUP");
            this.m_troopTrainingSpeedUpCostTutorial = this.GetIntValue("TROOP_TRAINING_SPEED_UP_COST_TUTORIAL");
            this.m_newTrainingBoostBarracksCost = this.GetIntValue("NEW_TRAINING_BOOST_BARRACKS_COST");
            this.m_newTrainingBoostLaboratoryCost = this.GetIntValue("NEW_TRAINING_BOOST_LABORATORY_COST");
            this.m_personalBreakLimitSeconds = this.GetIntValue("PERSONAL_BREAK_LIMIT_SECONDS");
            this.m_allianceTroopRequestCooldown = this.GetIntValue("ALLIANCE_TROOP_REQUEST_COOLDOWN");
            this.m_pauseBoostsThresholdSeconds = this.GetIntValue("PAUSE_BOOSTS_THRESHOLD_SECONDS");
            this.m_thUpgradeStarBonusBoostMultiplier = this.GetIntValue("TH_UPGRADE_STAR_BONUS_BOOST_MULTIPLIER");
            this.m_minTownHallLevelForTraderGemOffers = this.GetIntValue("MIN_TH_LEVEL_FOR_TRADER_GEM_OFERS");
            this.m_minTownHallLevelForTrader = this.GetIntValue("MIN_TH_LEVEL_FOR_TRADER");
            this.m_minBuildingsForValidLegendLayout = this.GetIntValue("MIN_BUILDINGS_FOR_VALID_LEGEND_LAYOUT");
            this.m_shoveledObstacleMaxCount = this.GetIntValue("SHOVELED_OBSTACLE_MAX_COUNT");
            this.m_nameChangeCooldownSeconds = 3600 * this.GetIntValue("NAME_CHANGE_COOLDOWN_HOURS");
            this.m_nameChangeGemCost = this.GetIntArray("NAME_CHANGE_GEM_COST");
            this.m_townHallUpgradeEasyAttackCount = this.GetIntValue("TH_UPGRADE_EASY_ATTACK_COUNT");
            this.m_supportCreatorValidSeconds = 86400 * this.GetIntValue("SUPPORT_CREATOR_VALID_DAYS");
            this.m_clanTagCount = this.GetIntValue("CLAN_TAG_COUNT");
            this.m_recruitRecommenderOptInSeconds = 3600 * this.GetIntValue("RECRUIT_RECOMMENDER_OPT_IN_HOURS");
            this.m_arrangeWarCooldown = this.GetIntValue("ARRANGE_WAR_COOLDOWN");
            this.m_clanMailCooldown = this.GetIntValue("CLAN_MAIL_COOLDOWN");
            this.m_replayShareCooldown = this.GetIntValue("REPLAY_SHARE_COOLDOWN");
            this.m_elderKickCooldown = this.GetIntValue("ELDER_KICK_COOLDOWN");
            this.m_challengeCooldown = this.GetIntValue("CHALLENGE_COOLDOWN");
            this.m_enablePresetsTownHallLevel = this.GetIntValue("ENABLE_PRESETS_TH_LEVEL");
            this.m_minTownHallLevelForEmotes = this.GetIntValue("EMOTES_MIN_TH") - 1;
            this.m_maxAllianceFeedbackMessageLength = this.GetIntValue("MAX_ALLIANCE_FEEDBACK_MESSAGE_LENGTH");
            this.m_maxAllianceMailLength = this.GetIntValue("MAX_ALLIANCE_MAIL_LENGTH");
            this.m_maxMessageLength = this.GetIntValue("MAX_MESSAGE_LENGTH");
            this.m_tallGrassRespawnSecs = this.GetIntValue("TALLGRASS_RESPAWN_SECONDS");
            this.m_enableNameChangeTownHallLevel = this.GetIntValue("ENABLE_NAME_CHANGE_TH_LEVEL");
            this.m_village2FirstVictoryTrophies = this.GetIntValue("VILLAGE2_FIRST_VICTORY_TROPHIES");
            this.m_village2FirstVictoryGold = this.GetIntValue("VILLAGE2_FIRST_VICTORY_GOLD");
            this.m_village2FirstVictoryElixir = this.GetIntValue("VILLAGE2_FIRST_VICTORY_ELIXIR");
            this.m_duelLootLimitFreeSpeedUps = this.GetIntValue("DUEL_LOOT_LIMIT_FREE_SPEEDUPS");
            this.m_newbieProtectionLevel = this.GetIntValue("NEWBIE_PROTECTION_LEVEL") - 1;
            this.m_allianceLevelCapitalUnlocks = this.GetIntValue("ALLIANCE_LEVEL_CAPITAL_UNLOCKS");
            this.m_minTownHallLevelForCapital = this.GetIntValue("MIN_TH_LEVEL_FOR_CAPITAL");
            this.m_maxMedals = this.GetIntValue("MAX_MEDALS");
            this.m_progressTrackEventTokenMaxAmount = this.GetIntValue("PROGRESS_TRACK_EVENT_TOKEN_MAX_AMOUNT");
            this.m_progressTrackEventResourceMaxAmount = this.GetIntValue("PROGRESS_TRACK_EVENT_RESOURCE_MAX_AMOUNT");
            this.m_darkElixirToElixirValueMultiplier = this.GetIntValue("DARK_ELIXIR_TO_ELIXIR_VALUE_MULTIPLIER");
            this.m_medalGemConversionPct = this.GetIntValue("MEDAL_GEM_CONVERSION_PCT");
            this.m_maxCapitalReward = this.GetIntValue("MAX_CAPITAL_REWARD");
            this.m_superchargeUpgradeReward = this.GetIntValue("SUPERCHARGE_UPGRADE_REWARD");
            this.m_craftedDefenseUpgradeReward = this.GetIntValue("CRAFTED_DEFENSE_UPGRADE_REWARD");
            this.m_maxPrestigeResourceAmount = this.GetIntValue("MAX_PRESTIGE_RESOURCE_AMOUNT");
            this.m_defensiveCapitalRewardDenominator = this.GetIntValue("DEFENSIVE_CAPITAL_REWARD_DENOMINATOR");
            this.m_oldCapitalScoreWeightPercentage = this.GetIntValue("OLD_CAPITAL_SCORE_WEIGHT_PERCENTAGE");
            this.m_maxCapitalOffensiveRewardPerAttack = this.GetIntValue("MAX_CAPITAL_OFFENSIVE_REWARD_PER_ATTACK");
            this.m_maxCapitalAverageLootPerAttack = this.GetIntValue("MAX_CAPITAL_AVERAGE_LOOT_PER_ATTACK");
            this.m_capitalAttackBonusMultiplier = this.GetIntValue("CAPITAL_ATTACK_BONUS_MULTIPLIER");
            this.m_capitalAttackBonusScaleByRemainingHitpoints = this.GetBoolValue("CAPITAL_ATTACK_BONUS_SCALE_BY_REMAINING_HITPOINTS");
            this.m_capitalRewardGemConversionPct = this.GetIntValue("CAPITAL_REWARD_GEM_CONVERSION_PCT");
            this.m_useSiegeInPresets = this.GetBoolValue("USE_SIEGE_IN_PRESETS");
            this.m_cleanUpPresetArmiesFromCalendarUnits = this.GetBoolValue("CLEAN_UP_PRESET_ARMIES_FROM_CALENDAR_UNITS");
            this.m_cleanUpCalendarUnits = this.GetBoolValue("CLEAN_UP_CALENDAR_UNITS");
            this.m_cleanUpAllianceUnits = this.GetBoolValue("CLEAN_UP_ALLIANCE_UNITS");
            this.m_maxActiveSuperLicences = this.GetIntValue("MAX_ACTIVE_SUPER_LICENCES");
            this.m_minTownHallLevelForSuperLicences = this.GetIntValue("MIN_TH_LEVEL_FOR_SUPER_LICENCES");
            this.m_villagersCooldownTime = this.GetIntValue("VILLAGERS_COOLDOWN_TIME");
            this.m_npcChallengeTestEnabled = this.GetBoolValue("NPC_CHALLENGE_TEST_ENABLED");
            this.m_useStarBonus = this.GetBoolValue("USE_STAR_BONUS");
            this.m_maxTroopDonationCount = this.GetIntValue("MAX_TROOP_DONATION_COUNT");
            this.m_maxSpellDonationCount = this.GetIntValue("MAX_SPELL_DONATION_COUNT");
            this.m_maxSiegeDonationCount = this.GetIntValue("MAX_SIEGE_DONATION_COUNT");
            this.m_allianceWarNumAttacks = this.GetIntValue("ALLIANCE_WAR_NUM_ATTACKS");
            this.m_allianceWarPreparationDuration = this.GetIntValue("ALLIANCE_WAR_PREPARATION_DURATION");
            this.m_allianceWarAttackDuration = this.GetIntValue("ALLIANCE_WAR_ATTACK_DURATION");
            this.m_allianceWarAttackWinExpMultiplier = this.GetIntValue("ALLIANCE_WAR_ATTACK_WIN_EXP_MULTIPLIER");
            this.m_allianceWarLootBonusPercentWin = this.GetIntValue("ALLIANCE_WAR_LOOT_BONUS_PERCENT_WIN");
            this.m_allianceWarLootBonusPercentLose = this.GetIntValue("ALLIANCE_WAR_LOOT_BONUS_PERCENT_LOSE");
            this.m_allianceWarLootBonusPercentDraw = this.GetIntValue("ALLIANCE_WAR_LOOT_BONUS_PERCENT_DRAW");
            this.m_allianceWarStarsBonusPercent = this.GetIntArray("ALLIANCE_WAR_STARS_BONUS_PERCENT");
            this.m_allianceWarStarsBonusExp = this.GetIntArray("ALLIANCE_WAR_STARS_BONUS_EXP");
            this.m_allianceWarWinBonusExp = this.GetIntValue("ALLIANCE_WAR_WIN_BONUS_EXP");
            this.m_allowWarPracticeAttacks = this.GetBoolValue("ALLOW_WAR_PRACTICE_ATTACKS");
            this.m_warTieBreakingMode = this.GetIntValue("WAR_TIE_BREAKING_MODE");
            this.m_warExpAvailable = this.GetBoolValue("WAR_EXP_AVAILABLE");
            this.m_warBasesLockedDuringPreparation = this.GetBoolValue("WAR_BASES_LOCKED_DURING_PREPARATION");
            this.m_endWarIfNoAttacksLeft = this.GetBoolValue("END_WAR_IF_NO_ATTACKS_LEFT");
            this.m_publishWarLogByDefault = this.GetBoolValue("PUBLISH_WAR_LOG_BY_DEFAULT");
            this.m_fixWarPrepBuildingVisibility = this.GetBoolValue("FIX_WAR_PREP_BUILDING_VISIBILITY");
            this.m_useArrangedWars = this.GetBoolValue("USE_ARRANGED_WARS");
            this.m_arrangedWarItemsFirstXItemsNotInProduction = this.GetIntValue("ARRANGED_WAR_ITEMS_FIRST_X_ITEMS_NOT_IN_PRODUCTION");
            this.m_arrangedWarDurationsMinutes = this.GetIntArray("ARRANGED_WAR_DURATIONS_MINUTES");
            this.m_arrangedWarPreparationDurationsMinutes = this.GetIntArray("ARRANGED_WAR_PREPARATION_DURATIONS_MINUTES");
            this.m_useAllianceWarsXpByStrength = this.GetBoolValue("USE_ALLIANCE_WARS_XP_BY_STRENGTH");
            this.m_maxFriendlyWarOpenChallengesAtSameTime = this.GetIntValue("MAX_FRIENDLY_WAR_OPEN_CHALLENGES_AT_SAME_TIME");
            this.m_maxWarCallsForPlayer = this.GetIntValue("MAX_WAR_CALLS_FOR_PLAYER");
            this.m_maxWarCallsForTarget = this.GetIntValue("MAX_WAR_CALLS_FOR_TARGET");
            this.m_enableWarDonationXp = this.GetBoolValue("ENABLE_WAR_DONATION_XP");

            if (this.m_arrangedWarDurationsMinutes.Length == 0)
                Debugger.Warning("ARRANGED_WAR_DURATIONS_MINUTES is not defined in Globals.csv");
            if (this.m_arrangedWarItemsFirstXItemsNotInProduction >= this.m_arrangedWarDurationsMinutes.Length)
                Debugger.Warning("ARRANGED_WAR_DURATIONS_MINUTES smaller than ARRANGED_WAR_ITEMS_FIRST_X_ITEMS_NOT_IN_PRODUCTION in Globals.csv");
            if (this.m_arrangedWarItemsFirstXItemsNotInProduction >= this.m_arrangedWarPreparationDurationsMinutes.Length)
                Debugger.Warning("ARRANGED_WAR_PREPARATION_DURATIONS_MINUTES smaller than ARRANGED_WAR_ITEMS_FIRST_X_ITEMS_NOT_IN_PRODUCTION in Globals.csv");
            if (this.m_arrangedWarPreparationDurationsMinutes.Length == 0)
                Debugger.Warning("ARRANGED_WAR_PREPARATION_DURATIONS_MINUTES is not defined in Globals.csv");

            this.m_spellDonateXPMultiplier = this.GetGlobalData("SPELL_DONATE_XP_MULTIPLIER")?.GetNumberValue() ?? this.GetIntValue("DARK_SPELL_DONATION_XP");
            this.m_siegeDonateXPMultiplier = this.GetIntValue("SIEGE_DONATE_XP_MULTIPLIER");
            this.m_spellDonateCostMultiplier = this.GetIntValue("SPELL_DONATE_COST_MULTIPLIER");
            this.m_siegeDonateCostMultiplier = this.GetIntValue("SIEGE_DONATE_COST_MULTIPLIER");
            this.m_starBonusCooldownMinutes = this.GetIntValue("STAR_BONUS_COOLDOWN_MINUTES");
            this.m_clanCastleRadius = this.GetIntValue("CLAN_CASTLE_RADIUS") << 9;
            this.m_clanDefenderSearchRadius = this.GetIntValue("CASTLE_DEFENDER_SEARCH_RADIUS");
            this.m_bunkerSearchTime = this.GetIntValue("BUNKER_SEARCH_TIME");
            this.m_airWardenTargetedEffectOffset = (this.GetIntValue("AIR_WARDEN_TARGETED_EFFECT_OFFSET") << 9) / 100;
            this.m_maxSpawnDistance = (this.GetIntValue("MAX_SPAWN_DISTANCE") << 9) / 100;
            this.m_maxSpawnDistanceCapital = (this.GetIntValue("MAX_SPAWN_DISTANCE_CAPITAL") << 9) / 100;
            this.m_tornadoSiegeForceTier = this.GetIntValue("TORNADO_SIEGE_FORCE_TIER");
            this.m_applyActiveSpellsForDeployedTroops = this.GetBoolValue("APPLY_ACTIVE_SPELLS_FOR_DEPLOYED_TROOPS");
            this.m_forceNewTargetJumpMaxNoise = this.GetIntValue("FORCE_NEW_TARGET_JUMP_MAX_NOISE");
            this.m_reviveMaxHitpoints = this.GetIntValue("REVIVE_MAX_HITPOINTS");
            this.m_petSpawnDelay = this.GetIntValue("PET_SPAWN_DELAY");
            this.m_newbieShieldHours = this.GetIntValue("NEWBIE_SHIELD_HOURS");
            this.m_lootCartReengagementMinSecs = 60 * this.GetIntValue("LOOT_CART_REENGAGEMENT_MINUTES_MIN");
            this.m_lootCartReengagementMaxSecs = 60 * this.GetIntValue("LOOT_CART_REENGAGEMENT_MINUTES_MAX");
            this.m_battlePassMinTownHall = this.GetIntValue("BATTLE_PASS_MIN_TOWN_HALL");
            this.m_progressTrackEventEndNotificationPeriodHours = this.GetIntValue("PROGRESS_TRACK_EVENT_END_NOTIFICATION_PERIOD_HOURS");
            this.m_progressTrackEventTokenGoldConversionMultiplier = this.GetIntValue("PROGRESS_TRACK_EVENT_TOKEN_GOLD_CONVERSION_MULTIPLIER");
            this.m_clanGamesMinTownHall = this.GetIntValue("CLAN_GAMES_MIN_TOWN_HALL");
            this.m_clanGamesTrashCooldownSkipCostPercentage = this.GetIntValue("CLAN_GAMES_TRASH_COOLDOWN_SKIP_COST_PCT");
            this.m_clanGamesMaxTrashCooldown = this.GetIntValue("CLAN_GAMES_MAX_TRASH_COOLDOWN");
            this.m_clanGamesTrashCooldownIncrement = this.GetIntValue("CLAN_GAMES_TRASH_COOLDOWN_INCREMENT");
            this.m_clanGamesInitialTrashCooldown = this.GetIntValue("CLAN_GAMES_INITIAL_TRASH_COOLDOWN");
            this.m_clanGamesTimeBeforeEndLastTask = this.GetIntValue("CLAN_GAMES_TIME_BEFORE_END_LAST_TASK");
            this.m_clanGamesDelayAfterEndForScore = this.GetIntValue("CLAN_GAMES_DELAY_AFTER_END_FOR_SCORE");
            this.m_clanGamesAutoExpireRewardsOnTimeLimit = this.GetBoolValue("CLAN_GAMES_AUTO_EXPIRE_REWARDS_ON_TIME_LIMIT");
            this.m_clanGamesAutoExpireRewardsOnNewGames = this.GetBoolValue("CLAN_GAMES_AUTO_EXPIRE_REWARDS_ON_NEW_GAMES");
            this.m_clanGamesMaxTimeAfterEventForRewards = this.GetIntValue("CLAN_GAMES_MAX_TIME_AFTER_EVENT_FOR_REWARDS");
            this.m_battlePassTierSkipCost = this.GetIntValue("BATTLE_PASS_TIER_SKIP_COST");
            this.m_battlePassStartingSeasonBankSize = this.GetIntValue("BATTLE_PASS_STARTING_SEASON_BANK_SIZE");
            this.m_battlePassStartingBuilderSeasonBankSize = this.GetIntValue("BATTLE_PASS_STARTING_BUILDER_SEASON_BANK_SIZE");
            this.m_battlePassRepurchaseRewardMaxDaysAfterLast = this.GetIntValue("BATTLE_PASS_REPURCHASE_REWARD_MAX_DAYS_AFTER_LAST");
            this.m_battlePassRepurchaseRewardExtraPoints = this.GetIntValue("BATTLE_PASS_REPURCHASE_REWARD_EXTRA_POINTS");
            this.m_battlePassAutoProgressImpossibleTasks = this.GetBoolValue("BATTLE_PASS_AUTO_PROGRESS_IMPOSSIBLE_TASKS");
            this.m_battlePassResourceRewardAltGems = this.GetIntValue("BATTLE_PASS_RESOURCE_REWARD_ALT_GEMS");
            this.m_battlePassStartBonusMinDaysLeft = this.GetIntValue("BP_START_BONUS_MIN_DAYS_LEFT");
            this.m_battlePassStartBonusMaxDaysLeft = this.GetIntValue("BP_START_BONUS_MAX_DAYS_LEFT");
            this.m_battlePassStartBonusMinPercentage = this.GetIntValue("BP_START_BONUS_MIN_PERCENTAGE");
            this.m_battlePassStartBonusMaxPercentage = this.GetIntValue("BP_START_BONUS_MAX_PERCENTAGE");
            this.m_minAbsenceTriggerReengagementSeconds = 86400 * this.GetIntValue("MIN_ABSENCE_TRIGGER_REENGAGEMENT_DAYS");
            this.m_maxAbsenceReengagementScalingSeconds = 86400 * this.GetIntValue("MAX_ABSENCE_REENGAGEMENT_SCALING_DAYS");
            this.m_minTimeTriggerReengagementSeconds = 86400 * this.GetIntValue("MIN_TIME_TRIGGER_REENGAGEMENT_DAYS");
            this.m_minReengagementScaling = this.GetIntValue("MIN_REENGAGEMENT_SCALING");
            this.m_minReengagementTownHall = this.GetIntValue("MIN_REENGAGEMENT_TOWN_HALL");
            this.m_reengagementStarBonusBoostSeconds = 86400 * this.GetIntValue("REENGAGEMENT_STAR_BONUS_BOOST_DAYS");
            this.m_reengagementVillageGuardSeconds = 3600 * this.GetIntValue("REENGAGEMENT_VILLAGE_GUARD_HOURS");
            this.m_reengagementTrophyDecayPercentage = this.GetIntValue("REENGAGEMENT_TROPHY_DECAY_PERCENTAGE");
            this.m_reengagementPvpVeryEasyAttackCount = this.GetIntValue("REENGAGEMENT_PVP_VERY_EASY_ATTACK_COUNT");
            this.m_reengagementPvpEasyAttackCount = this.GetIntValue("REENGAGEMENT_PVP_EASY_ATTACK_COUNT");
            this.m_reengagementStaleFlowSeconds = this.GetGlobalData("REENGAGEMENT_STALE_FLOW_DAYS") != null ? 86400 * this.GetIntValue("REENGAGEMENT_STALE_FLOW_DAYS") : int.MaxValue;
            this.m_reengagementReinforcementCountdown = this.GetIntValue("REENGAGEMENT_REINFORCEMENT_COUNTDOWN");
            this.m_reengagementReinforcementMaxHousingFilled = this.GetIntValue("REENGAGEMENT_REINFORCEMENT_MAX_HOUSING_FILLED");
            this.m_autoReturnMainVillageSeconds = 86400 * this.GetIntValue("AUTO_RETURN_MAIN_VILLAGE_DAYS");
            this.m_useReengagementEvent = this.GetBoolValue("USE_REENGAGEMENT_EVENT");
            this.m_useFallbackReengagement = this.GetBoolValue("USE_FALLBACK_REENGAGEMENT");
            this.m_revokeAllowNegativeResources = this.GetBoolValue("REVOKE_ALLOW_NEGATIVE_RESOURCES");
            this.m_negativeResourcesEnabled = this.GetBoolValue("NEGATIVE_RESOURCES_ENABLED");
            this.m_revokeAllowNegativeBoosters = this.GetBoolValue("REVOKE_ALLOW_NEGATIVE_BOOSTERS");
            this.m_eventRewardOverflowAllowed = this.GetBoolValue("EVENT_REWARD_OVERFLOW_ALLOWED");
            this.m_canMemberEditWarToolsNotes = this.GetBoolValue("CAN_MEMBER_EDIT_WAR_TOOLS_NOTES");
            this.m_canElderEditWarToolsNotes = this.GetBoolValue("CAN_ELDER_EDIT_WAR_TOOLS_NOTES");
            this.m_useWarTools = this.GetBoolValue("USE_WAR_TOOLS");
            this.m_enableTrader = this.GetBoolValue("ENABLE_TRADER");
            this.m_supportCreatorEnabled = this.GetBoolValue("SUPPORT_CREATOR_ENABLED");
            this.m_enableChatTagging = this.GetBoolValue("ENABLE_CHAT_TAGGING");
            this.m_warMaxExcludeMembers = this.GetIntValue("WAR_MAX_EXCLUDE_MEMBERS");
            this.m_shieldTriggerPercentageHousingSpace = this.GetIntValue("SHIELD_TRIGGER_PERCENTAGE_HOUSING_SPACE");
            this.m_defaultDefenseVillageGuard = this.GetIntValue("DEFAULT_DEFENSE_VILLAGE_GUARD");
            this.m_minerTargetRandPercentage = this.GetIntValue("MINER_TARGET_RAND_P");
            this.m_minerSpeedRandPercentage = this.GetIntValue("MINER_SPEED_RAND_P");
            this.m_minerHideTime = this.GetIntValue("MINER_HIDE_TIME");
            this.m_minerHideTimeRandom = this.GetIntValue("MINER_HIDE_TIME_RANDOM");

            if (this.m_minerHideTimeRandom <= 0)
            {
                this.m_minerHideTimeRandom = 1;
            }

            this.m_townHallLootPercentage = this.GetIntValue("TOWN_HALL_LOOT_PERCENTAGE");
            this.m_charVsCharRandomDistanceLimit = (this.GetIntValue("CHAR_VS_CHAR_RANDOM_DIST_LIMIT") << 9) / 100;
            this.m_charVsCharRadiusForAttacker = this.GetIntValue("CHAR_VS_CHAR_RADIUS_FOR_ATTACKER") << 9;
            this.m_hiddenBuildingAppearDestructionPercentage = this.GetIntValue("HIDDEN_BUILDING_APPEAR_DESTRUCTION_PERCENTAGE");
            this.m_heroRageMultiplier = this.GetIntValue("HERO_RAGE_MULTIPLIER");
            this.m_heroRageSpeedMultiplier = this.GetIntValue("HERO_RAGE_SPEED_MULTIPLIER");
            this.m_wallCostBase = this.GetIntValue("WALL_COST_BASE");

            if (this.m_wallCostBase > 1500)
            {
                Debugger.Warning("WALL_COST_BASE is too big");
                this.m_wallCostBase = 1500;
            }
            else if (this.m_wallCostBase < 100)
            {
                this.m_wallCostBase = 100;
            }

            if (this.m_bunkerSearchTime < 100)
            {
                Debugger.Warning("m_bunkerSearchTime too small");
            }

            if (this.m_townHallLootPercentage != -1 && this.m_townHallLootPercentage > 100)
            {
                Debugger.Error("globals.csv: Invalid loot percentage!");
            }

            this.m_clockTowerBoostMultiplier = this.GetIntValue("CLOCK_TOWER_BOOST_MULTIPLIER");
            this.m_resourceProductionBoostMultiplier = this.GetIntValue("RESOURCE_PRODUCTION_BOOST_MULTIPLIER");
            this.m_spellTrainingCostMultiplier = this.GetIntValue("SPELL_TRAINING_COST_MULTIPLIER");
            this.m_spellSpeedUpCostMultiplier = this.GetIntValue("SPELL_SPEED_UP_COST_MULTIPLIER");
            this.m_heroHealthSpeedUpCostMultipler = this.GetIntValue("HERO_HEALTH_SPEED_UP_COST_MULTIPLIER");
            this.m_troopRequestSpeedUpCostMultiplier = this.GetIntValue("TROOP_REQUEST_SPEED_UP_COST_MULTIPLIER");
            this.m_cardCollectionRequestSpeedUpCostMultiplier = this.GetIntValue("CARD_COLLECTION_REQUEST_SPEED_UP_COST_MULTIPLIER");
            this.m_troopTrainingCostMultiplier = this.GetIntValue("TROOP_TRAINING_COST_MULTIPLIER");
            this.m_speedUpBoostCooldownCostMultiplier = this.GetIntValue("SPEEDUP_BOOST_COOLDOWN_COST_MULTIPLIER");
            this.m_clockTowerSpeedUpMultiplier = this.GetIntValue("CLOCK_TOWER_SPEEDUP_MULTIPLIER");
            this.m_barracksBoostMultiplier = this.GetIntValue("BARRACKS_BOOST_MULTIPLIER");
            this.m_barracksBoostNewMultiplier = this.GetIntValue("BARRACKS_BOOST_MULTIPLIER_NEW");
            this.m_spellFactoryBoostNewMultiplier = this.GetIntValue("SPELL_FACTORY_BOOST_MULTIPLIER_NEW");
            this.m_spellFactoryBoostMultiplier = this.GetIntValue("SPELL_FACTORY_BOOST_MULTIPLIER");
            this.m_heroRestBoostMultiplier = this.GetIntValue("HERO_REST_BOOST_MULTIPLIER");
            this.m_buildCancelMultiplier = this.GetIntValue("BUILD_CANCEL_MULTIPLIER");
            this.m_heroUpgradeCancelMultiplier = this.GetIntValue("HERO_UPGRADE_CANCEL_MULTIPLIER");
            this.m_spellHousingCostMultiplier = this.GetIntValue("SPELL_HOUSING_COST_MULTIPLIER");
            this.m_unitHousingCostMultiplier = this.GetIntValue("UNIT_HOUSING_COST_MULTIPLIER");
            this.m_heroHousingCostMultiplier = this.GetIntValue("HERO_HOUSING_COST_MULTIPLIER");
            this.m_allianceUnitHousingCostMultiplier = this.GetIntValue("ALLIANCE_UNIT_HOUSING_COST_MULTIPLIER");
            this.m_petHousingCostMultiplier = this.GetIntValue("PET_HOUSING_COST_MULTIPLIER");
            this.m_unitHousingCostMultiplierForTotal = this.GetIntValue("UNIT_HOUSING_COST_MULTIPLIER_FOR_TOTAL");
            this.m_spellHousingCostMultiplierForTotal = this.GetIntValue("SPELL_HOUSING_COST_MULTIPLIER_FOR_TOTAL");
            this.m_heroHousingCostMultiplierForTotal = this.GetIntValue("HERO_HOUSING_COST_MULTIPLIER_FOR_TOTAL");
            this.m_allianceUnitHousingCostMultiplierForTotal = this.GetIntValue("ALLIANCE_UNIT_HOUSING_COST_MULTIPLIER_FOR_TOTAL");
            this.m_bookmarksMaxAlliances = this.GetIntValue("BOOKMARKS_MAX_ALLIANCES");
            this.m_layoutSlot2THLevel = this.GetIntValue("LAYOUT_SLOT_2_TH_LEVEL") - 1;
            this.m_layoutSlot3THLevel = this.GetIntValue("LAYOUT_SLOT_3_TH_LEVEL") - 1;
            this.m_layoutSlot2THLevelVillage2 = this.GetIntValue("LAYOUT_SLOT_2_TH_LEVEL_VILLAGE2") - 1;
            this.m_layoutSlot3THLevelVillage2 = this.GetIntValue("LAYOUT_SLOT_3_TH_LEVEL_VILLAGE2") - 1;
            this.m_scoreMultiplierOnAttackLose = this.GetIntValue("SCORE_MULTIPLIER_ON_ATTACK_LOSE");
            this.m_eloOffsetDampeningFactor = this.GetIntValue("ELO_OFFSET_DAMPENING_FACTOR");
            this.m_eloOffsetDampeningLimit = this.GetIntValue("ELO_OFFSET_DAMPENING_LIMIT");
            this.m_eloOffsetDampeningScoreLimit = this.GetIntValue("ELO_OFFSET_DAMPENING_SCORE_LIMIT");
            this.m_starBonusStarCount = this.GetIntValue("STAR_BONUS_STAR_COUNT");
            this.m_starBonusSmallRewardCount = this.GetIntValue("STAR_BONUS_SMALL_REWARD_COUNT");
            this.m_siegeDonateCountMultiplier = this.GetIntValue("SIEGE_DONATE_COUNT_MULTIPLIER");
            this.m_guardianPoisonAttackSpeedMultiplier = this.GetGlobalData("GUARDIAN_POISON_ATTACK_SPEED_MULTIPLIER") != null
                ? this.GetIntValue("GUARDIAN_POISON_ATTACK_SPEED_MULTIPLIER") : 100;
            this.m_guardianPoisonSpeedMultiplier = this.GetGlobalData("GUARDIAN_POISON_SPEED_MULTIPLIER") != null
                ? this.GetIntValue("GUARDIAN_POISON_SPEED_MULTIPLIER") : 100;
            this.m_lootCartEnabledForTH = this.GetIntValue("LOOT_CART_ENABLED_FOR_TH");
            this.m_lootCartDefensePercentage = this.GetIntValue("LOOT_CART_DEFENSE_PERCENTAGE");
            this.m_warLootPercentage = this.GetIntValue("WAR_LOOT_PERCENTAGE");
            if ((uint) this.m_warLootPercentage > 100)
                Debugger.Error("globals.csv: Invalid war loot percentage!");

            this.m_blockedAttackPositionPenalty = this.GetIntValue("BLOCKED_ATTACK_POSITION_PENALTY");
            this.m_capitalBuildingNoDeployMargin = this.GetIntValue("CAPITAL_BUILDING_NO_DEPLOY_MARGIN");
            this.m_maybeBlockedAttackPositionPenalty = this.GetIntValue("MAYBE_BLOCKED_ATTACK_POSITION_PENALTY");
            this.m_temperatureMapVisionMultiplier = this.GetIntValue("TEMPERATURE_MAP_VISION_MULTIPLIER");
            this.m_temperatureMapVisionOffset = this.GetIntValue("TEMPERATURE_MAP_VISION_OFFSET");
            this.m_maxAttackPositionCircleRadius = this.GetIntValue("MAX_ATTACK_POSITION_CIRCLE_RADIUS");
            this.m_undergroundUnitGroundSpeedPercentage = this.GetIntValue("UNDERGROUND_UNIT_GROUND_SPEED_PERCENTAGE");
            this.m_targetListSize = this.GetIntValue("TARGET_LIST_SIZE");

            if (this.m_targetListSize <= 2)
            {
                Debugger.Error("TARGET_LIST_SIZE too small");
            }

            this.m_heroStopTime = this.GetIntValue("HERO_STOP_TIME");
            this.m_delayBetweenStages = this.GetIntValue("DELAY_BETWEEN_STAGES");
            this.m_armyReadyCapacityLeft = this.GetIntValue("ARMY_READY_CAPACITY_LEFT");
            this.m_minimumChangeForRealBattle = this.GetIntValue("MINIMUM_CHANGE_FOR_REAL_BATTLE");
            this.m_boosterHeroPotionAddLevels = this.GetIntValue("BOOSTER_HERO_POTION_ADD_LEVELS");
            this.m_useOldReload = this.GetBoolValue("USE_OLD_RELOAD");
            this.m_saveSpellState = this.GetBoolValue("SAVE_SPELL_STATE");
            this.m_useEffectForDefendingHeroIndicator = this.GetBoolValue("USE_EFFECT_FOR_DEFENDING_HERO_INDICATOR");
            this.m_liveReplayOnOwnBaseUnderAttack = this.GetBoolValue("LIVE_REPLAY_ON_OWN_BASE_UNDER_ATTACK");
            this.m_battlelogStoresClanCastleTroopsSeparately = this.GetBoolValue("BATTLELOG_STORES_CLAN_CASTLE_TROOPS_SEPARATELY");
            this.m_replayRemoveUntriggered = this.GetBoolValue("REPLAY_REMOVE_UNTRIGGERED");
            this.m_builderBaseSnapshotSaveHome = this.GetBoolValue("BUILDER_BASE_SNAPSHOT_SAVE_HOME");
            this.m_cleanUpBuilderBaseUnits = this.GetBoolValue("CLEAN_UP_BUILDER_BASE_UNITS");

            this.m_maxTargetListSize = this.GetIntValue("MAX_TARGET_LIST_SIZE");

            if (this.m_maxTargetListSize < this.m_targetListSize)
            {
                Debugger.Error("MAX_TARGET_LIST_SIZE too small");
            }

            this.m_extraTargetPathCostPenalty = this.GetIntValue("EXTRA_TARGET_PATH_COST_PENALTY") << 9;
            this.m_infernoDragonBeamCooldownTime = this.GetIntValue("INFERNO_DRAGON_BEAM_COOLDOWN_TIME");
            this.m_allowRepairAfterDamageTicks = this.GetIntValue("ALLOW_REPAIR_AFTER_DAMAGE_TICKS");
            this.m_forceNewTargetDefaultMaxNoise = this.GetIntValue("FORCE_NEW_TARGET_DEFAULT_MAX_NOISE");
            this.m_forceNewTargetTeslaMaxNoise = this.GetIntValue("FORCE_NEW_TARGET_TESLA_MAX_NOISE");
            this.m_cloneHealerWeightPercent = this.GetIntValue("CLONE_HEALER_WEIGHT_PERCENT");
            this.m_movementOverrideCooldownMS = this.GetIntValue("MOVEMENT_OVERRIDE_COOLDOWN_MS");
            this.m_triggerModulo = this.GetIntValue("TRIGGER_MODULO");
            this.m_proximityTickModulo = this.GetIntValue("PROXIMITY_TICK_MODULO");
            this.m_alwaysSearchPassablePushEnd = this.GetBoolValue("ALWAYS_SEARCH_PASSABLE_PUSH_END");
            this.m_rescueStuckOnUnpassable = this.GetBoolValue("RESCUE_STUCK_ON_UNPASSABLE");
            this.m_guardianTickModulo = this.GetIntValue("GUARDIAN_TICK_MODULO");
            this.m_constantHitBoxRadiusForFlyingUnits = this.GetBoolValue("CONSTANT_HIT_BOX_RADIUS_FOR_FLYING_UNITS");
            this.m_stickToTargetedBuildingWhenForcingRetarget = this.GetBoolValue("STICK_TO_TARGETED_BUILDING_WHEN_FORCING_RETARGET");
            this.m_wardenWaitsForGroupRetargeting = this.GetBoolValue("WARDEN_WAITS_FOR_GROUP_RETARGETING");

            this.m_wallBreakerSmartCountLimit = this.GetIntValue("WALL_BREAKER_SMART_CNT_LIMIT");
            this.m_wallBreakerSmartRadius = (this.GetIntValue("WALL_BREAKER_SMART_RADIUS") << 9) / 100;
            this.m_wallBreakerSmartRetargetLimit = this.GetIntValue("WALL_BREAKER_SMART_RETARGET_LIMIT");
            this.m_selectedWallTime = this.GetIntValue("SELECTED_WALL_TIME");
            this.m_allianceAlertRadius = (this.GetIntValue("ALLIANCE_ALERT_RADIUS") << 9) / 100;
            this.m_alertOnlyWhenCloseEnough = this.GetBoolValue("ALERT_ONLY_WHEN_CLOSE_ENOUGH");
            this.m_forgetTargetTime = this.GetIntValue("FORGET_TARGET_TIME");

            if (this.m_forgetTargetTime < 5000)
            {
                Debugger.Warning("FORGET_TARGET_TIME is too small");
                this.m_forgetTargetTime = 5000;
            }

            this.m_shrinkSpellDurationSeconds = this.GetIntValue("SHRINK_SPELL_DURATION_SECONDS");

            this.m_useTroopWalksOutFromTraining = this.GetBoolValue("USE_TROOP_WALKS_OUT_FROM_TRAINING");
            this.m_doMigrationFromOldTrainingToNew = this.GetBoolValue("DO_MIGRATION_FROM_OLD_TRAINING_TO_NEW");
            this.m_commandRateLimiterSupport = this.GetBoolValue("CRL_SUPPORT");
            this.m_useVillageObjects = this.GetBoolValue("USE_VILLAGE_OBJECTS");
            this.m_useVersusBattle = this.GetBoolValue("USE_VERSUS_BATTLE");
            this.m_dragInTraining = this.GetBoolValue("DRAG_IN_TRAINING");
            this.m_revertBrokenWarLayouts = this.GetBoolValue("REVERT_BROKEN_WAR_LAYOUTS");
            this.m_liveReplayEnabled = this.GetBoolValue("LIVE_REPLAY_ENABLED");
            this.m_removeRevengeWhenBattleIsLoaded = this.GetBoolValue("REMOVE_REVENGE_WHEN_BATTLE_IS_LOADED");
            this.m_completeConstructionOnlyHome = this.GetBoolValue("COMPLETE_CONSTRUCTIONS_ONLY_HOME");
            this.m_useNewSpeedUpCalculation = this.GetBoolValue("USE_NEW_SPEEDUP_CALCULATION");
            this.m_clampBuildingTimes = this.GetBoolValue("CLAMP_BUILDING_TIMES");
            this.m_clampUpgradesTimes = this.GetBoolValue("CLAMP_UPGRADE_TIMES");
            this.m_clampAvatarTimersToMax = this.GetBoolValue("CLAMP_AVATAR_TIMERS_TO_MAX");
            this.m_stopBoostPauseWhenBoostTimeZeroOnLoad = this.GetBoolValue("STOP_BOOST_PAUSE_WHEN_BOOST_TIME_ZERO_ON_LOAD");
            this.m_fixClanPortalBattleNotEnding = this.GetBoolValue("FIX_CLAN_PORTAL_BATTLE_NOT_ENDING");
            this.m_fixMergeOldBarrackBoostPausing = this.GetBoolValue("FIX_MERGE_OLD_BARRACK_BOOST_PAUSING");
            this.m_saveVillageObjects = this.GetBoolValue("SAVE_VILLAGE_OBJECTS");
            this.m_workerForZeroBuildingTime = this.GetBoolValue("WORKER_FOR_ZERO_BUILD_TIME");
            this.m_requireAllBuildingsPlacedForTownHallUpgrade = this.GetBoolValue("REQUIRE_ALL_BUILDINGS_PLACED_FOR_TOWN_HALL_UPGRADE");
            this.m_adjustEndSubtickUseCurrentTime = this.GetBoolValue("ADJUST_END_SUBTICK_USE_CURRENT_TIME");
            this.m_collectAllResourcesAtOnce = this.GetBoolValue("COLLECT_ALL_RESOURCES_AT_ONCE");
            this.m_useSwapBuildings = this.GetBoolValue("USE_SWAP_BUILDINGS");
            this.m_treasurySizeBasedOnTawnHall = this.GetBoolValue("TREASURY_SIZE_BASED_ON_TH");
            this.m_startInLastUsedVillage = this.GetBoolValue("START_IN_LAST_USED_VILLAGE");
            this.m_validateTroopUpgradeLevels = this.GetBoolValue("VALIDATE_TROOP_UPGRADE_LEVELS");
            this.m_allowCancelBuildingConstruction = this.GetBoolValue("ALLOW_CANCEL_BUILDING_CONSTRUCTION");
            this.m_enableTroopDeletion = this.GetBoolValue("ENABLE_TROOP_DELETION");
            this.m_enablePresets = this.GetBoolValue("ENABLE_PRESETS");
            this.m_useTownHallLootPenaltyInWar = this.GetBoolValue("USE_TOWNHALL_LOOT_PENALTY_IN_WAR");
            this.m_enableNameChange = this.GetBoolValue("ENABLE_NAME_CHANGE");
            this.m_enableQuickDonate = this.GetBoolValue("ENABLE_QUICK_DONATE");
            this.m_enableQuickDonateWar = this.GetBoolValue("ENABLE_QUICK_DONATE_WAR");
            this.m_allowClanCastleDeployOnObstacles = this.GetBoolValue("ALLOW_CLANCASTLE_DEPLOY_ON_OBSTACLES");
            this.m_boosterMaxOutHeroes = this.GetBoolValue("BOOSTER_MAX_OUT_HEROES");
            this.m_siegeMachineUseDoubleTapDeployFix = this.GetBoolValue("SIEGE_MACHINE_USE_DOUBLE_TAP_DEPLOY_FIX");
            this.m_useDeployStep3StarsWarningPopup = this.GetBoolValue("USE_DEPLOY_STEP_3STARS_WARNING_POPUP");
            this.m_skeletonOpenClanCastle = this.GetBoolValue("SKELETON_OPEN_CC");
            this.m_useTroopRequestSpeedUp = this.GetBoolValue("USE_TROOP_REQUEST_SPEED_UP");
            this.m_elixirDonationPerGemMultiplier = this.GetIntValue("ELIXIR_DONATION_PER_GEM_MULTIPLIER");
            this.m_darkElixirDonationPerGemMultiplier = this.GetIntValue("DARK_ELIXIR_DONATION_PER_GEM_MULTIPLIER");
            this.m_enableRequiredTroopRequest = this.GetBoolValue("ENABLE_REQUIRED_TROOP_REQUEST");
            this.m_eloOffsetDampeningEnabled = this.GetBoolValue("ELO_OFFSET_DAMPENING_ENABLED");
            this.m_enableLeagues = this.GetBoolValue("ENABLE_LEAGUES");
            this.m_revengeGiveLeagueBonus = this.GetBoolValue("REVENGE_GIVE_LEAGUE_BONUS");
            this.m_revengeGiveStarBonus = this.GetBoolValue("REVENGE_GIVE_STAR_BONUS");
            this.m_allowStarsOverflowInStarBonus = this.GetBoolValue("ALLOW_STARS_OVERFLOW_IN_STAR_BONUS");
            this.m_magicShieldUnlocked = this.GetBoolValue("MAGIC_SHIELD_UNLOCKED");
            this.m_readyForWarAttackCheck = this.GetBoolValue("READY_FOR_WAR_ATTACK_CHECK");
            this.m_useMoreAccurateLootCap = this.GetBoolValue("USE_MORE_ACCURATE_LOOT_CAP");
            this.m_showNpcLootInStorages = this.GetBoolValue("SHOW_NPC_LOOT_IN_STORAGES");
            this.m_showLegendLootInStorages = this.GetBoolValue("SHOW_LEGEND_LOOT_IN_STORAGES");
            this.m_useGoblinPracticeStarBugWorkaround = this.GetBoolValue("USE_GOBLIN_PRACTICE_STAR_BUG_WORKAROUND");
            this.m_enableDefendingAllianceTroopJump = this.GetBoolValue("ENABLE_DEFENDING_ALLIANCE_TROOP_JUMP");
            this.m_useWallWeightsForJumpSpell = this.GetBoolValue("USE_WALL_WEIGHTS_FOR_JUMP_SPELL");
            this.m_jumpWhenHitJumpable = this.GetBoolValue("JUMP_WHEN_HIT_JUMPABLE");
            this.m_slideAlongObstacles = this.GetBoolValue("SLIDE_ALONG_OBSTACLES");
            this.m_siegeMachineSelfDestructOnReachingTarget = this.GetBoolValue("SIEGE_MACHINE_SELF_DESTRUCT_ON_REACHING_TARGET");
            this.m_pruneAttackPositionEvaluationPaths = this.GetBoolValue("PRUNE_ATTACK_POSITION_EVALUATION_PATHS");
            this.m_pruneMovementPaths = this.GetBoolValue("PRUNE_MOVEMENT_PATHS");
            this.m_retargetWhenExitingJumpSpell = this.GetBoolValue("RETARGET_WHEN_EXITING_JUMP_SPELL");
            this.m_useHeatMapInAttackPositionSelection = this.GetBoolValue("USE_HEAT_MAP_IN_ATTACK_POSITION_SELECTION");
            this.m_useAccurateRoundingForMovement = this.GetBoolValue("USE_ACCURATE_ROUNDING_FOR_MOVEMENT");
            this.m_useMoreAttackPositionsOnArcs = this.GetBoolValue("USE_MORE_ATTACK_POSITIONS_ON_ARCS");
            this.m_useBlockedSegmentHandling = this.GetBoolValue("USE_BLOCKED_SEGMENT_HANDLING");
            this.m_guardPostNotFunctionalUnderUpgrade = this.GetBoolValue("GUARD_POST_NOT_FUNCTIONAL_UNDER_UGPRADE");
            this.m_repathDuringFly = this.GetBoolValue("REPATH_DURING_FLY");
            this.m_useAttackPosRandomOn1stTarget = this.GetBoolValue("USE_ATTACK_POS_RANDOM_ON_1ST_TARGET");
            this.m_valkyriePrefers4Buildings = this.GetBoolValue("VALKYRIE_PREFERS_4_BUILDINGS");
            this.m_tighterAttackPosition = this.GetBoolValue("TIGHTER_ATTACK_POSITION");
            this.m_allianceTroopsPatrol = this.GetBoolValue("ALLIANCE_TROOPS_PATROL");
            this.m_wallBreakerUseRooms = this.GetBoolValue("WALL_BREAKER_USE_ROOMS");
            this.m_rememberOriginalTarget = this.GetBoolValue("REMEMBER_ORIGINAL_TARGET");
            this.m_ignoreAllianceAlertForNonValidTargets = this.GetBoolValue("IGNORE_ALLIANCE_ALERT_FOR_NON_VALID_TARGETS");
            this.m_restartAttackTimerOnAreaDamageTurrets = this.GetBoolValue("RESTART_ATTACK_TIMER_ON_AREA_DAMAGE_TURRETS");
            this.m_clearAlertStateIfNoTargetFound = this.GetBoolValue("CLEAR_ALERT_STATE_IF_NO_TARGET_FOUND");
            this.m_morePreciseTargetSelection = this.GetBoolValue("MORE_PRECISE_TARGET_SELECTION");
            this.m_movingUnitsUseSimpleSelect = this.GetBoolValue("MOVING_UNITS_USE_SIMPLE_SELECT");
            this.m_useSmarterHealer = this.GetBoolValue("USE_SMARTER_HEALER");
            this.m_usePoisonAvoidance = this.GetBoolValue("USE_POISON_AVOIDANCE");
            this.m_removeUntriggeredTesla = this.GetBoolValue("REMOVE_UNTRIGGERED_TESLA");

            LogicGlobalData allianceCreateRes = this.GetGlobalData("ALLIANCE_CREATE_RESOURCE");
            this.m_allianceCreateResourceData = allianceCreateRes != null ? LogicDataTables.GetResourceByName(allianceCreateRes.GetTextValue(), null) : LogicDataTables.GetGoldData();
            LogicGlobalData builderSkinResource = this.GetGlobalData("BUILDER_SKIN_RESOURCE");
            this.m_builderSkinResourceData = builderSkinResource != null ? LogicDataTables.GetResourceByName(builderSkinResource.GetTextValue(), null) : null;
            this.m_builderSkinCost = this.GetIntValue("BUILDER_SKIN_COST");
            LogicGlobalData v2StartUnit = this.GetGlobalData("VILLAGE2_START_UNIT");
            this.m_village2StartUnit = v2StartUnit != null ? LogicDataTables.GetCharacterByName(v2StartUnit.GetTextValue(), null) : null;

            this.m_village2TroopHousingBuildCost = this.GetIntArray("TROOP_HOUSING_V2_COST");
            this.m_village2TroopHousingBuildTimeSecs = this.GetIntArray("TROOP_HOUSING_V2_BUILD_TIME_SECONDS");
            this.m_reinforcementCampCost = this.GetIntArray("REINFORCEMENT_CAMP_COST");
            this.m_attackerScaledKFactors = this.GetIntArray("ATTACKER_SCALED_K_FACTORS");
            this.m_defenderScaledKFactors = this.GetIntArray("DEFENDER_SCALED_K_FACTORS");
            this.m_unscaledKFactor = this.GetIntValue("UNSCALED_K_FACTOR");
            this.m_limitTrophiesOutsideLegends = this.GetBoolValue("LIMIT_TROPHIES_OUTSIDE_LEGENDS");
            this.m_enableAutomaticTraining = this.GetBoolValue("ENABLE_AUTOMATIC_TRAINING");
            this.m_reinforcementCampBuildTimeSecs = this.GetIntArray("REINFORCEMENT_CAMP_BUILD_TIME_SECONDS");
            this.m_builderBaseTroopTypeWeightMultiplier = this.GetIntValue("BB_TROOP_TYPE_WEIGHT_MULTIPLIER");
            this.m_builderBaseReinforcementCampWeightMultiplier = this.GetIntValue("BB_REINFORCEMENT_CAMP_WEIGHT_MULTIPLIER");
            this.m_lootMultiplierByTownHallDifference = this.GetIntArray("LOOT_MULTIPLIER_BY_TH_DIFF");
            this.m_clockTowerBoostSecs = this.GetIntArray("CLOCK_TOWER_BOOST_MINS", 60);
            this.m_layoutGemPrices = this.GetIntArray("LAYOUT_GEM_PRICES");
            this.m_allianceScoreLimit = this.GetIntArray("ALLIANCE_SCORE_LIMIT");
            this.m_shieldHours = this.GetIntArray("SHIELD_HOURS");
            this.m_lostLootToShield = this.GetIntArray(this.GetGlobalData("LOST_LOOT_TO_SHIELD") != null ? "LOST_LOOT_TO_SHIELD" : "DESTRUCTION_TO_SHIELD");

            Debugger.DoAssert(this.m_shieldHours.Length == this.m_lostLootToShield.Length, string.Empty);
            this.m_attackShieldReduceHours = this.GetIntArray("ATTACK_SHIELD_REDUCE_HOURS");
            this.m_healStackPercent = this.GetIntArray("HEAL_STACK_PERCENT");
            this.m_seasonalDefenseStrengthWeights = this.GetIntArray("SEASONAL_DEFENSE_STRENGTH_WEIGHTS");

            LogicGlobalData leagueBonusPercentageObject = this.GetGlobalData("LEAGUE_BONUS_PERCENTAGES");

            if (leagueBonusPercentageObject != null)
            {
                this.m_leagueBonusPercentages = new int[leagueBonusPercentageObject.GetNumberArraySize()];
                this.m_leagueBonusAltPercentages = new int[leagueBonusPercentageObject.GetNumberArraySize()];

                for (int i = 0; i < this.m_leagueBonusPercentages.Length; i++)
                {
                    this.m_leagueBonusPercentages[i] = leagueBonusPercentageObject.GetNumberArray(i);
                    this.m_leagueBonusAltPercentages[i] = leagueBonusPercentageObject.GetAltNumberArray(i);
                }
            }
            else
            {
                this.m_leagueBonusPercentages = new int[0];
                this.m_leagueBonusAltPercentages = new int[0];
            }

            this.m_forgeSlotsRequiredTownHall = this.GetIntArray("FORGE_SLOTS_REQUIRED_TH");
            this.m_capitalResourceCaps = this.GetIntArray("CAPITAL_RESOURCE_CAPS");
            this.m_capitalRewardCaps = this.GetIntArray("CAPITAL_REWARD_CAPS");
            this.m_battlePassAutoForgeSlotDiscountPercentage = this.GetIntValue("BATTLE_PASS_AUTO_FORGE_SLOT_DISCOUNT_PERCENTAGE");
            this.m_heroSlotCountData = this.GetGlobalData("TAVERN_LEVEL_TO_HERO_SLOT_COUNT");
            this.m_heroDefenceAutoHeal = this.GetBoolValue("HERO_DEFENCE_AUTO_HEAL");
            this.m_retargetAfterDestroyingWall = this.GetBoolValue("RETARGET_AFTER_DESTROYING_WALL");
            this.m_useSmartSpringTraps = this.GetBoolValue("USE_SMART_SPRING_TRAPS");
        }

        private LogicGlobalData GetGlobalData(string name)
        {
            return LogicDataTables.GetGlobalByName(name, null);
        }

        private bool GetBoolValue(string name)
        {
            LogicGlobalData data = this.GetGlobalData(name);
            return data != null && data.GetBooleanValue();
        }

        private int GetIntValue(string name)
        {
            LogicGlobalData data = this.GetGlobalData(name);
            return data != null ? data.GetNumberValue() : 0;
        }

        private int[] GetIntArray(string name, int multiplier = 1)
        {
            LogicGlobalData data = this.GetGlobalData(name);
            if (data == null)
                return new int[0];

            int[] result = new int[data.GetNumberArraySize()];
            for (int i = 0; i < result.Length; i++)
            {
                result[i] = data.GetNumberArray(i) * multiplier;
            }
            return result;
        }

        public int GetFreeUnitHousingCapPercentage()
        {
            return this.m_freeUnitHousingCapPercentage;
        }

        public int GetFreeHeroHealthCap()
        {
            return this.m_freeHeroHealthCap;
        }

        public int GetStartingDiamonds()
        {
            return this.m_startingDiamonds;
        }

        public int GetStartingGold()
        {
            return this.m_startingGold;
        }

        public int GetStartingElixir()
        {
            return this.m_startingElixir;
        }

        public int GetStartingGold2()
        {
            return this.m_startingGold2;
        }

        public int GetStartingElixir2()
        {
            return this.m_startingElixir2;
        }

        public int GetLiveReplayUpdateFrequencySecs()
        {
            return this.m_liveReplayFrequencySecs;
        }

        public int GetChallengeBaseSaveCooldown()
        {
            return this.m_challengeBaseSaveCooldown;
        }

        public int GetPauseBoostsThresholdSeconds()
        {
            return this.m_pauseBoostsThresholdSeconds;
        }

        public int GetThUpgradeStarBonusBoostMultiplier()
        {
            return this.m_thUpgradeStarBonusBoostMultiplier;
        }

        public int GetAllianceTroopRequestCooldown()
        {
            return this.m_allianceTroopRequestCooldown;
        }

        public int GetArrangeWarCooldown()
        {
            return this.m_arrangeWarCooldown;
        }

        public int GetClanMailCooldown()
        {
            return this.m_clanMailCooldown;
        }

        public int GetReplayShareCooldown()
        {
            return this.m_replayShareCooldown;
        }

        public int GetElderKickCooldown()
        {
            return this.m_elderKickCooldown;
        }

        public int GetAllianceCreateCost()
        {
            return this.m_allianceCreateCost;
        }

        public int GetClockTowerBoostMultiplier()
        {
            return this.m_clockTowerBoostMultiplier;
        }

        public int GetResourceProductionBoostMultiplier()
        {
            return this.m_resourceProductionBoostMultiplier;
        }

        public int GetBoosterDiamondDivider()
        {
            return this.m_boosterDiamondDivider;
        }

        public int GetUpgradingProductionBuildingSlowdownPercentage()
        {
            return this.m_upgradingProductionBuildingSlowdownPercentage;
        }

        public int GetMaxArmyBoosterCost()
        {
            return this.m_maxArmyBoosterCost;
        }

        public int GetMaxArmyBoosterSecs()
        {
            return this.m_maxArmyBoosterSecs;
        }

        public int GetBuildersBoosterSecs()
        {
            return this.m_buildersBoosterSecs;
        }

        public int GetBuildersBoosterSpeedUp()
        {
            return this.m_buildersBoosterSpeedUp;
        }

        public int[] GetForgeSlotsRequiredTownHall()
        {
            return this.m_forgeSlotsRequiredTownHall;
        }

        public int GetBattlePassAutoForgeSlotDiscountPercentage()
        {
            return this.m_battlePassAutoForgeSlotDiscountPercentage;
        }

        public int[] GetCapitalResourceCaps()
        {
            return this.m_capitalResourceCaps;
        }

        public int[] GetCapitalRewardCaps()
        {
            return this.m_capitalRewardCaps;
        }

        public int GetClockTowerBoosterSecs()
        {
            return this.m_clockTowerBoosterSecs;
        }

        public int GetHeroPotionBoosterSecs()
        {
            return this.m_heroPotionBoosterSecs;
        }

        public int GetLaboratoryBoosterSecs()
        {
            return this.m_laboratoryBoosterSecs;
        }

        public int GetLaboratoryBoosterSpeedUp()
        {
            return this.m_laboratoryBoosterSpeedUp;
        }

        public int GetPetShopBoosterSecs()
        {
            return this.m_petShopBoosterSecs;
        }

        public int GetPetShopBoosterSpeedUp()
        {
            return this.m_petShopBoosterSpeedUp;
        }

        public int GetResourceProductionBoostSecs()
        {
            return this.m_resourceProductionBoostSecs;
        }

        public int GetSpellFactoryBoostMultiplier()
        {
            return this.m_spellFactoryBoostMultiplier;
        }

        public int GetSpellFactoryBoostNewMultiplier()
        {
            return this.m_spellFactoryBoostNewMultiplier;
        }

        public int GetSpellFactoryBoostSecs()
        {
            return this.m_spellFactoryBoostSecs;
        }

        public int GetBarracksBoostNewMultiplier()
        {
            return this.m_barracksBoostNewMultiplier;
        }

        public int GetBarracksBoostMultiplier()
        {
            return this.m_barracksBoostMultiplier;
        }

        public int GetBuildCancelMultiplier()
        {
            return this.m_buildCancelMultiplier;
        }

        public int GetHeroUpgradeCancelMultiplier()
        {
            return this.m_heroUpgradeCancelMultiplier;
        }

        public int GetBarracksBoostSecs()
        {
            return this.m_barracksBoostSecs;
        }

        public int GetClockTowerBoostCooldownSecs()
        {
            return this.m_clockTowerBoostCooldownSecs;
        }

        public int GetHeroRestBoostSecs()
        {
            return this.m_heroRestBoostSecs;
        }

        public int GetClampLongTimeStampsToDays()
        {
            return this.m_clampLongTimeStampsToDays;
        }

        public int GetObstacleRespawnSecs()
        {
            return this.m_obstacleRespawnSecs;
        }

        public int GetBuilderBaseObstacleRespawnSecs()
        {
            return this.m_builderBaseObstacleRespawnSecs;
        }

        public int GetTallGrassRespawnSecs()
        {
            return this.m_tallGrassRespawnSecs;
        }

        public int GetObstacleMaxCount()
        {
            return this.m_obstacleMaxCount;
        }

        public int GetNewTrainingBoostBarracksCost()
        {
            return this.m_newTrainingBoostBarracksCost;
        }

        public int GetNewTrainingBoostLaboratoryCost()
        {
            return this.m_newTrainingBoostLaboratoryCost;
        }

        public int GetUnitHousingCostMultiplierForTotal()
        {
            return this.m_unitHousingCostMultiplierForTotal;
        }

        public int GetSpellHousingCostMultiplierForTotal()
        {
            return this.m_spellHousingCostMultiplierForTotal;
        }

        public int GetHeroHousingCostMultiplierForTotal()
        {
            return this.m_heroHousingCostMultiplierForTotal;
        }

        public int GetAllianceUnitHousingCostMultiplierForTotal()
        {
            return this.m_allianceUnitHousingCostMultiplierForTotal;
        }

        public int GetPersonalBreakLimitSeconds()
        {
            return this.m_personalBreakLimitSeconds;
        }

        public int GetNewbieProtectionLevel()
        {
            return this.m_newbieProtectionLevel;
        }

        public int GetAllianceLevelCapitalUnlocks()
        {
            return this.m_allianceLevelCapitalUnlocks;
        }

        public int GetMinTownHallLevelForCapital()
        {
            return this.m_minTownHallLevelForCapital;
        }

        public int GetDarkElixirToElixirValueMultiplier()
        {
            return this.m_darkElixirToElixirValueMultiplier;
        }

        public int GetProgressTrackEventTokenMaxAmount()
        {
            return this.m_progressTrackEventTokenMaxAmount;
        }

        public int GetProgressTrackEventResourceMaxAmount()
        {
            return this.m_progressTrackEventResourceMaxAmount;
        }

        public int GetMaxMedals()
        {
            return this.m_maxMedals;
        }

        public int GetDefensiveCapitalRewardDenominator()
        {
            return this.m_defensiveCapitalRewardDenominator;
        }

        public int GetOldCapitalScoreWeightPercentage()
        {
            return this.m_oldCapitalScoreWeightPercentage;
        }

        public int GetMaxCapitalOffensiveRewardPerAttack()
        {
            return this.m_maxCapitalOffensiveRewardPerAttack;
        }

        public int GetMaxCapitalAverageLootPerAttack()
        {
            return this.m_maxCapitalAverageLootPerAttack;
        }

        public int GetCapitalAttackBonusMultiplier()
        {
            return this.m_capitalAttackBonusMultiplier;
        }

        public bool GetCapitalAttackBonusScaleByRemainingHitpoints()
        {
            return this.m_capitalAttackBonusScaleByRemainingHitpoints;
        }

        public int GetMaxCapitalReward()
        {
            return this.m_maxCapitalReward;
        }

        public int GetSuperchargeUpgradeReward()
        {
            return this.m_superchargeUpgradeReward;
        }

        public int GetCraftedDefenseUpgradeReward()
        {
            return this.m_craftedDefenseUpgradeReward;
        }

        public int GetMaxPrestigeResourceAmount()
        {
            return this.m_maxPrestigeResourceAmount;
        }

        public bool CleanUpPresetArmiesFromCalendarUnits()
        {
            return this.m_cleanUpPresetArmiesFromCalendarUnits;
        }

        public bool CleanUpCalendarUnits()
        {
            return this.m_cleanUpCalendarUnits;
        }

        public bool CleanUpAllianceUnits()
        {
            return this.m_cleanUpAllianceUnits;
        }

        public int GetMaxActiveSuperLicences()
        {
            return this.m_maxActiveSuperLicences;
        }

        public int GetMinTownHallLevelForSuperLicences()
        {
            return this.m_minTownHallLevelForSuperLicences;
        }

        public int GetVillagersCooldownTime()
        {
            return this.m_villagersCooldownTime;
        }

        public bool UseSiegeInPresets()
        {
            return this.m_useSiegeInPresets;
        }

        public bool IsNpcChallengeTestEnabled()
        {
            return this.m_npcChallengeTestEnabled;
        }

        public bool UseStarBonus()
        {
            return this.m_useStarBonus;
        }

        public int GetMedalsConvertedToGems(int count)
        {
            int percentage = this.m_medalGemConversionPct * count;

            return count > 0 && percentage > -100 && percentage < 100 ? 1 : percentage / 100;
        }

        public int GetCapitalRewardConvertedToGems(int count)
        {
            int percentage = this.m_capitalRewardGemConversionPct * count;

            return count > 0 && percentage > -100 && percentage < 100 ? 1 : percentage / 100;
        }

        public int GetMaxTroopDonationCount()
        {
            return this.m_maxTroopDonationCount;
        }

        public int GetMaxSpellDonationCount()
        {
            return this.m_maxSpellDonationCount;
        }

        public int GetMaxSiegeDonationCount()
        {
            return this.m_maxSiegeDonationCount;
        }

        public int GetAllianceWarPreparationDuration()
        {
            return this.m_allianceWarPreparationDuration;
        }

        public int GetAllianceWarAttackDuration()
        {
            return this.m_allianceWarAttackDuration;
        }

        public int GetAllianceWarAttackWinExpMultiplier()
        {
            return this.m_allianceWarAttackWinExpMultiplier;
        }

        public int GetAllianceWarLootBonusPercentWin()
        {
            return this.m_allianceWarLootBonusPercentWin;
        }

        public int GetAllianceWarLootBonusPercentLose()
        {
            return this.m_allianceWarLootBonusPercentLose;
        }

        public int GetAllianceWarLootBonusPercentDraw()
        {
            return this.m_allianceWarLootBonusPercentDraw;
        }

        public IReadOnlyList<int> GetAllianceWarStarsBonusPercent()
        {
            return this.m_allianceWarStarsBonusPercent;
        }

        public IReadOnlyList<int> GetAllianceWarStarsBonusExp()
        {
            return this.m_allianceWarStarsBonusExp;
        }

        public int GetAllianceWarWinBonusExp()
        {
            return this.m_allianceWarWinBonusExp;
        }

        public bool GetAllowWarPracticeAttacks()
        {
            return this.m_allowWarPracticeAttacks;
        }

        public int GetWarTieBreakingMode()
        {
            return this.m_warTieBreakingMode;
        }

        public bool GetWarExpAvailable()
        {
            return this.m_warExpAvailable;
        }

        public bool GetWarBasesLockedDuringPreparation()
        {
            return this.m_warBasesLockedDuringPreparation;
        }

        public bool GetEndWarIfNoAttacksLeft()
        {
            return this.m_endWarIfNoAttacksLeft;
        }

        public bool GetPublishWarLogByDefault()
        {
            return this.m_publishWarLogByDefault;
        }

        public bool GetFixWarPrepBuildingVisibility()
        {
            return this.m_fixWarPrepBuildingVisibility;
        }

        public bool GetUseArrangedWars()
        {
            return this.m_useArrangedWars;
        }

        public int GetArrangedWarItemsFirstXItemsNotInProduction()
        {
            return this.m_arrangedWarItemsFirstXItemsNotInProduction;
        }

        public IReadOnlyList<int> GetArrangedWarDurationsMinutes()
        {
            return this.m_arrangedWarDurationsMinutes;
        }

        public IReadOnlyList<int> GetArrangedWarPreparationDurationsMinutes()
        {
            return this.m_arrangedWarPreparationDurationsMinutes;
        }

        public bool GetUseAllianceWarsXpByStrength()
        {
            return this.m_useAllianceWarsXpByStrength;
        }

        public int GetMaxFriendlyWarOpenChallengesAtSameTime()
        {
            return this.m_maxFriendlyWarOpenChallengesAtSameTime;
        }

        public int GetMaxWarCallsForPlayer()
        {
            return this.m_maxWarCallsForPlayer;
        }

        public int GetMaxWarCallsForTarget()
        {
            return this.m_maxWarCallsForTarget;
        }

        public bool GetEnableWarDonationXp()
        {
            return this.m_enableWarDonationXp;
        }

        public int GetAllianceWarNumAttacks()
        {
            return this.m_allianceWarNumAttacks;
        }

        public int GetSpellDonateXPMultiplier()
        {
            return this.m_spellDonateXPMultiplier;
        }

        public int GetSiegeDonateXPMultiplier()
        {
            return this.m_siegeDonateXPMultiplier;
        }

        public int GetSpellDonateCostMultiplier()
        {
            return this.m_spellDonateCostMultiplier;
        }

        public int GetSiegeDonateCostMultiplier()
        {
            return this.m_siegeDonateCostMultiplier;
        }

        public int GetStarBonusCooldownMinutes()
        {
            return this.m_starBonusCooldownMinutes;
        }

        public int GetChallengeCooldown()
        {
            return this.m_challengeCooldown;
        }

        public int GetNewbieShieldHours()
        {
            return this.m_newbieShieldHours;
        }

        public int GetLayoutTownHallLevelSlot2()
        {
            return this.m_layoutSlot2THLevel;
        }

        public int GetLayoutTownHallLevelSlot3()
        {
            return this.m_layoutSlot3THLevel;
        }

        public int GetLayoutTownHallLevelVillage2Slot2()
        {
            return this.m_layoutSlot2THLevelVillage2;
        }

        public int GetLayoutTownHallLevelVillage2Slot3()
        {
            return this.m_layoutSlot3THLevelVillage2;
        }

        public int GetScoreMultiplierOnAttackLose()
        {
            return this.m_scoreMultiplierOnAttackLose;
        }

        public int GetEloDampeningFactor()
        {
            return this.m_eloOffsetDampeningFactor;
        }

        public int GetEloDampeningLimit()
        {
            return this.m_eloOffsetDampeningLimit;
        }

        public int GetEloDampeningScoreLimit()
        {
            return this.m_eloOffsetDampeningScoreLimit;
        }

        public int GetShieldTriggerPercentageHousingSpace()
        {
            return this.m_shieldTriggerPercentageHousingSpace;
        }

        public int GetDefaultDefenseVillageGuard()
        {
            return this.m_defaultDefenseVillageGuard;
        }

        public int GetMinerTargetRandomPercentage()
        {
            return this.m_minerTargetRandPercentage;
        }

        public int GetMinerSpeedRandomPercentage()
        {
            return this.m_minerSpeedRandPercentage;
        }

        public int GetMinerHideTime()
        {
            return this.m_minerHideTime;
        }

        public int GetMinerHideTimeRandom()
        {
            return this.m_minerHideTimeRandom;
        }

        public int GetTownHallLootPercentage()
        {
            return this.m_townHallLootPercentage;
        }

        public int GetTargetListSize()
        {
            return this.m_targetListSize;
        }

        public int GetHeroStopTime()
        {
            return this.m_heroStopTime;
        }

        public int GetDelayBetweenStages()
        {
            return this.m_delayBetweenStages;
        }

        public int GetArmyReadyCapacityLeft()
        {
            return this.m_armyReadyCapacityLeft;
        }

        public int GetMinimumChangeForRealBattle()
        {
            return this.m_minimumChangeForRealBattle;
        }

        public int GetBoosterHeroPotionAddLevels()
        {
            return this.m_boosterHeroPotionAddLevels;
        }

        public bool GetUseOldReload()
        {
            return this.m_useOldReload;
        }

        public bool GetSaveSpellState()
        {
            return this.m_saveSpellState;
        }

        public bool GetUseEffectForDefendingHeroIndicator()
        {
            return this.m_useEffectForDefendingHeroIndicator;
        }

        public bool GetLiveReplayOnOwnBaseUnderAttack()
        {
            return this.m_liveReplayOnOwnBaseUnderAttack;
        }

        public bool GetBattlelogStoresClanCastleTroopsSeparately()
        {
            return this.m_battlelogStoresClanCastleTroopsSeparately;
        }

        public bool GetReplayRemoveUntriggered()
        {
            return this.m_replayRemoveUntriggered;
        }

        public bool GetBuilderBaseSnapshotSaveHome()
        {
            return this.m_builderBaseSnapshotSaveHome;
        }

        public bool GetCleanUpBuilderBaseUnits()
        {
            return this.m_cleanUpBuilderBaseUnits;
        }

        public int GetMaxTargetListSize()
        {
            return this.m_maxTargetListSize;
        }

        public int GetExtraTargetPathCostPenalty()
        {
            return this.m_extraTargetPathCostPenalty;
        }

        public int GetInfernoDragonBeamCooldownTime()
        {
            return this.m_infernoDragonBeamCooldownTime;
        }

        public int GetAllowRepairAfterDamageTicks()
        {
            return this.m_allowRepairAfterDamageTicks;
        }

        public int GetForceNewTargetDefaultMaxNoise()
        {
            return this.m_forceNewTargetDefaultMaxNoise;
        }

        public int GetForceNewTargetTeslaMaxNoise()
        {
            return this.m_forceNewTargetTeslaMaxNoise;
        }

        public int GetCloneHealerWeightPercent()
        {
            return this.m_cloneHealerWeightPercent;
        }

        public int GetMovementOverrideCooldownMS()
        {
            return this.m_movementOverrideCooldownMS;
        }

        public int GetTriggerModulo()
        {
            return this.m_triggerModulo;
        }

        public int GetProximityTickModulo()
        {
            return this.m_proximityTickModulo;
        }

        public bool AlwaysSearchPassablePushEnd()
        {
            return this.m_alwaysSearchPassablePushEnd;
        }

        public bool RescueStuckOnUnpassable()
        {
            return this.m_rescueStuckOnUnpassable;
        }

        public int GetGuardianTickModulo()
        {
            return this.m_guardianTickModulo;
        }

        public bool ConstantHitBoxRadiusForFlyingUnits()
        {
            return this.m_constantHitBoxRadiusForFlyingUnits;
        }

        public bool StickToTargetedBuildingWhenForcingRetarget()
        {
            return this.m_stickToTargetedBuildingWhenForcingRetarget;
        }

        public bool WardenWaitsForGroupRetargeting()
        {
            return this.m_wardenWaitsForGroupRetargeting;
        }

        public int GetWallBreakerSmartCountLimit()
        {
            return this.m_wallBreakerSmartCountLimit;
        }

        public int GetWallBreakerSmartRadius()
        {
            return this.m_wallBreakerSmartRadius;
        }

        public int GetWallBreakerSmartRetargetLimit()
        {
            return this.m_wallBreakerSmartRetargetLimit;
        }

        public int GetSelectedWallTime()
        {
            return this.m_selectedWallTime;
        }

        public int GetForgetTargetTime()
        {
            return this.m_forgetTargetTime;
        }

        public int GetAllianceAlertRadius()
        {
            return this.m_allianceAlertRadius;
        }

        public bool AlertOnlyWhenCloseEnough()
        {
            return this.m_alertOnlyWhenCloseEnough;
        }

        public int GetHiddenBuildingAppearDestructionPercentage()
        {
            return this.m_hiddenBuildingAppearDestructionPercentage;
        }

        public int GetWallCostBase()
        {
            return this.m_wallCostBase;
        }

        public int GetHeroRageMultiplier()
        {
            return this.m_heroRageMultiplier;
        }

        public int GetHeroRageSpeedMultiplier()
        {
            return this.m_heroRageSpeedMultiplier;
        }

        public int GetShrinkSpellDurationSeconds()
        {
            return this.m_shrinkSpellDurationSeconds;
        }

        public int GetResourceProductionLootPercentage(LogicResourceData data)
        {
            if (LogicDataTables.GetSourElixirData() == data)
            {
                return 0;
            }

            if (LogicDataTables.GetDarkElixirData() == data)
            {
                return this.m_darkElixirProductionLootPercentage;
            }

            return this.m_resourceProductionLootPercentage;
        }

        public int GetLootMultiplierByTownHallDiff(int townHallLevel1, int townHallLevel2)
        {
            return this.m_lootMultiplierByTownHallDifference[LogicMath.Clamp(townHallLevel1 + 4 - townHallLevel2, 0, this.m_lootMultiplierByTownHallDifference.Length - 1)];
        }

        public int GetWorkerCostForWorkerCount(int count)
        {
            switch (count)
            {
                case 2: return this.m_workerCostThirdBuildCost;
                case 3: return this.m_workerCostFourthBuildCost;
                default: return count < 2 ? this.m_workerCostSecondBuildCost : this.m_workerCostFifthBuildCost;
            }
        }

        // The sixth hut does not raise the cost.
        public int GetWorkerCost(LogicLevel level)
        {
            LogicWorkerManager workerManager = level.GetWorkerManagerById(level.GetVillageType());

            int count = workerManager.GetTotalWorkers() + level.GetUnplacedBuildingCountPerData(LogicDataTables.GetWorkerData()) -
                        workerManager.GetWorkersByType(4);
            string target = (LogicMath.Clamp(count, 1, 4) + 1).ToString();
            LogicArrayList<LogicCalendarEvent> events = LogicGlobals.GetEconomyValueOverrides(level);

            // The first event with this worker decides.
            for (int i = 0; i < events.Size(); i++)
            {
                LogicCalendarEventEconomyValueOverride valueOverride = (LogicCalendarEventEconomyValueOverride) events[i];

                if (valueOverride.GetOverrideType() == "WorkerCost")
                {
                    for (int j = 0; j < valueOverride.GetOverrideCount(); j++)
                    {
                        if (valueOverride.GetUpdateTarget(j) == target)
                        {
                            return valueOverride.GetUpdatedValue(j);
                        }
                    }
                }
            }

            return this.GetWorkerCostForWorkerCount(count);
        }

        private static LogicArrayList<LogicCalendarEvent> GetEconomyValueOverrides(LogicLevel level)
        {
            LogicArrayList<LogicCalendarEvent> events = new LogicArrayList<LogicCalendarEvent>();
            level?.GetCalendar()?.GetActiveCalendarEventsOfType(LogicCalendarEventEconomyValueOverride.EVENT_TYPE, events);
            return events;
        }

        private static int GetOverriddenValue(LogicArrayList<LogicCalendarEvent> events, string overrideType, string target, int value, bool firstInEvent = false)
        {
            for (int i = 0; i < events.Size(); i++)
            {
                LogicCalendarEventEconomyValueOverride valueOverride = (LogicCalendarEventEconomyValueOverride) events[i];

                if (valueOverride.GetOverrideType() == overrideType)
                {
                    for (int j = 0; j < valueOverride.GetOverrideCount(); j++)
                    {
                        if (valueOverride.GetUpdateTarget(j) == target)
                        {
                            value = valueOverride.GetUpdatedValue(j);

                            if (firstInEvent)
                            {
                                break;
                            }
                        }
                    }
                }
            }

            return value;
        }

        public int GetChallengeBaseCooldownEnabledTownHall()
        {
            return this.m_challengeBaseCooldownEnabledOnTh;
        }

        public int GetSpellTrainingCostMultiplier()
        {
            return this.m_spellTrainingCostMultiplier;
        }

        public int GetSpellSpeedUpCostMultiplier()
        {
            return this.m_spellSpeedUpCostMultiplier;
        }

        public int GetHeroHealthSpeedUpCostMultipler()
        {
            return this.m_heroHealthSpeedUpCostMultipler;
        }

        public int GetTroopRequestSpeedUpCostMultiplier()
        {
            return this.m_troopRequestSpeedUpCostMultiplier;
        }

        public int GetCardCollectionRequestSpeedUpCostMultiplier()
        {
            return this.m_cardCollectionRequestSpeedUpCostMultiplier;
        }

        public int GetTroopTrainingCostMultiplier()
        {
            return this.m_troopTrainingCostMultiplier;
        }

        public int GetSpeedUpBoostCooldownCostMultiplier()
        {
            return this.m_speedUpBoostCooldownCostMultiplier;
        }

        public int GetClockTowerSpeedUpMultiplier()
        {
            return this.m_clockTowerSpeedUpMultiplier;
        }

        public int GetMinVillage2TownHallLevelForDestructObstacle()
        {
            return this.m_village2MinTownHallLevelForDestructObstacle;
        }

        public int GetAttackPreparationLengthForVillage(int villageType)
        {
            return villageType == 1 ? this.m_attackVillage2PreparationLengthSecs : this.m_attackPreparationLengthSecs;
        }

        public int GetAttackLength(int villageType)
        {
            return villageType == 1 ? this.m_attackVillage2LengthSecs : this.m_attackLengthSecs;
        }

        public int GetVillage2StartUnitLevel()
        {
            return this.m_village2StartUnitLevel;
        }

        public int GetHeroRestBoostMultiplier()
        {
            return this.m_heroRestBoostMultiplier;
        }

        public int GetMinTownHallLevelForEmotes()
        {
            return this.m_minTownHallLevelForEmotes;
        }

        public int GetEnablePresetsTownHallLevel()
        {
            return this.m_enablePresetsTownHallLevel;
        }

        public int GetMaxAllianceFeedbackMessageLength()
        {
            return this.m_maxAllianceFeedbackMessageLength;
        }

        public int GetMaxMessageLength()
        {
            return this.m_maxMessageLength;
        }

        public int GetAllianceMailLength()
        {
            return this.m_maxAllianceMailLength;
        }

        public int GetUnitHousingCostMultiplier()
        {
            return this.m_unitHousingCostMultiplier;
        }

        public int GetHeroHousingCostMultiplier()
        {
            return this.m_heroHousingCostMultiplier;
        }

        public int GetAllianceUnitHousingCostMultiplier()
        {
            return this.m_allianceUnitHousingCostMultiplier;
        }

        public int GetPetHousingCostMultiplier()
        {
            return this.m_petHousingCostMultiplier;
        }

        public int GetSpellHousingCostMultiplier()
        {
            return this.m_spellHousingCostMultiplier;
        }

        public int GetEnableNameChangeTownHallLevel()
        {
            return this.m_enableNameChangeTownHallLevel;
        }

        public int GetDuelLootLimitFreeSpeedUps()
        {
            return this.m_duelLootLimitFreeSpeedUps;
        }

        public int GetBunkerSearchTime()
        {
            return this.m_bunkerSearchTime;
        }

        public int GetClanCastleRadius()
        {
            return this.m_clanCastleRadius;
        }

        public int GetClanDefenderSearchRadius()
        {
            return this.m_clanDefenderSearchRadius;
        }

        public int GetLootCartReengagementMinSeconds()
        {
            return this.m_lootCartReengagementMinSecs;
        }

        public int GetLootCartReengagementMaxSeconds()
        {
            return this.m_lootCartReengagementMaxSecs;
        }

        public int GetBookmarksMaxAlliances()
        {
            return this.m_bookmarksMaxAlliances;
        }

        public int GetStarBonusStarCount()
        {
            return this.m_starBonusStarCount;
        }

        public int GetStarBonusSmallRewardCount()
        {
            return this.m_starBonusSmallRewardCount;
        }

        public int GetSiegeDonateCountMultiplier()
        {
            return this.m_siegeDonateCountMultiplier;
        }

        public int GetGuardianPoisonAttackSpeedMultiplier()
        {
            return this.m_guardianPoisonAttackSpeedMultiplier;
        }

        public int GetGuardianPoisonSpeedMultiplier()
        {
            return this.m_guardianPoisonSpeedMultiplier;
        }

        public int GetLootCartEnabledTownHall()
        {
            return this.m_lootCartEnabledForTH;
        }

        public int GetLootCartDefensePercentage()
        {
            return this.m_lootCartDefensePercentage;
        }

        public int GetWarMaxExcludeMembers()
        {
            return this.m_warMaxExcludeMembers;
        }

        public int GetCharVersusCharRandomDistanceLimit()
        {
            return this.m_charVsCharRandomDistanceLimit;
        }

        public int GetCharVersusCharRadiusForAttacker()
        {
            return this.m_charVsCharRadiusForAttacker;
        }

        public int GetWarLootPercentage()
        {
            return this.m_warLootPercentage;
        }

        public int GetBlockedAttackPositionPenalty()
        {
            return this.m_blockedAttackPositionPenalty;
        }

        public int GetCapitalBuildingNoDeployMargin()
        {
            return this.m_capitalBuildingNoDeployMargin;
        }

        public int GetMaybeBlockedAttackPositionPenalty()
        {
            return this.m_maybeBlockedAttackPositionPenalty;
        }

        public int GetTemperatureMapVisionMultiplier()
        {
            return this.m_temperatureMapVisionMultiplier;
        }

        public int GetTemperatureMapVisionOffset()
        {
            return this.m_temperatureMapVisionOffset;
        }

        public int GetMaxAttackPositionCircleRadius()
        {
            return this.m_maxAttackPositionCircleRadius;
        }

        public int GetForceNewTargetJumpMaxNoise()
        {
            return this.m_forceNewTargetJumpMaxNoise;
        }

        public int GetUndergroundUnitGroundSpeedPercentage()
        {
            return this.m_undergroundUnitGroundSpeedPercentage;
        }

        public bool IsCommandRateLimiterSupported()
        {
            return this.m_commandRateLimiterSupport;
        }

        public bool DoMigrationFromOldTrainingToNew()
        {
            return this.m_doMigrationFromOldTrainingToNew;
        }

        public bool UseTroopWalksOutFromTraining()
        {
            return this.m_useTroopWalksOutFromTraining;
        }

        public bool UseVillageObjects()
        {
            return this.m_useVillageObjects;
        }

        public bool UseTownHallLootPenaltyInWar()
        {
            return this.m_useTownHallLootPenaltyInWar;
        }

        public bool UseDragInTraining()
        {
            return this.m_dragInTraining;
        }

        public bool RevertBrokenWarLayouts()
        {
            return this.m_revertBrokenWarLayouts;
        }

        public bool LiveReplayEnabled()
        {
            return this.m_liveReplayEnabled;
        }

        public bool RemoveRevengeWhenBattleIsLoaded()
        {
            return this.m_removeRevengeWhenBattleIsLoaded;
        }

        public bool CompleteConstructionOnlyHome()
        {
            return this.m_completeConstructionOnlyHome;
        }

        public bool UseNewSpeedUpCalculation()
        {
            return this.m_useNewSpeedUpCalculation;
        }

        public bool ClampBuildingTimes()
        {
            return this.m_clampBuildingTimes;
        }

        public bool HeroDefenceAutoHeal()
        {
            return this.m_heroDefenceAutoHeal;
        }

        public bool RetargetAfterDestroyingWall()
        {
            return this.m_retargetAfterDestroyingWall;
        }

        public bool UseSmartSpringTraps()
        {
            return this.m_useSmartSpringTraps;
        }

        public int GetHeroSlotCount(int heroTavernLevel)
        {
            int count = 0;

            for (int i = 0; i < this.m_heroSlotCountData.GetNumberArraySize() && this.m_heroSlotCountData.GetNumberArray(i) - 1 <= heroTavernLevel; i++)
            {
                count = this.m_heroSlotCountData.GetAltNumberArray(i);
            }

            return count;
        }

        public bool ClampUpgradeTimes()
        {
            return this.m_clampUpgradesTimes;
        }

        public bool ClampAvatarTimersToMax()
        {
            return this.m_clampAvatarTimersToMax;
        }

        public bool StopBoostPauseWhenBoostTimeZeroOnLoad()
        {
            return this.m_stopBoostPauseWhenBoostTimeZeroOnLoad;
        }

        public bool FixClanPortalBattleNotEnding()
        {
            return this.m_fixClanPortalBattleNotEnding;
        }

        public bool FixMergeOldBarrackBoostPausing()
        {
            return this.m_fixMergeOldBarrackBoostPausing;
        }

        public bool SaveSpellState()
        {
            return this.m_saveSpellState;
        }

        public bool SaveVillageObjects()
        {
            return this.m_saveVillageObjects;
        }

        public bool StartInLastUsedVillage()
        {
            return this.m_startInLastUsedVillage;
        }

        public bool RequireAllBuildingsPlacedForTownHallUpgrade()
        {
            return this.m_requireAllBuildingsPlacedForTownHallUpgrade;
        }

        public bool WorkerForZeroBuilTime()
        {
            return this.m_workerForZeroBuildingTime;
        }

        public bool AdjustEndSubtickUseCurrentTime()
        {
            return this.m_adjustEndSubtickUseCurrentTime;
        }

        public bool CollectAllResourcesAtOnce()
        {
            return this.m_collectAllResourcesAtOnce;
        }

        public bool UseSwapBuildings()
        {
            return this.m_useSwapBuildings;
        }

        public bool TreasurySizeBasedOnTownHall()
        {
            return this.m_treasurySizeBasedOnTawnHall;
        }

        public bool ValidateTroopUpgradeLevels()
        {
            return this.m_validateTroopUpgradeLevels;
        }

        public bool AllowCancelBuildingConstruction()
        {
            return this.m_allowCancelBuildingConstruction;
        }

        public bool EnableTroopDeletion()
        {
            return this.m_enableTroopDeletion;
        }

        public bool EnablePresets()
        {
            return this.m_enablePresets;
        }

        public bool EnableNameChange()
        {
            return this.m_enableNameChange;
        }

        public bool EnableQuickDonate()
        {
            return this.m_enableQuickDonate;
        }

        public bool EnableQuickDonateWar()
        {
            return this.m_enableQuickDonateWar;
        }

        public bool AllowClanCastleDeployOnObstacles()
        {
            return this.m_allowClanCastleDeployOnObstacles;
        }

        public bool SkeletonOpenClanCastle()
        {
            return this.m_skeletonOpenClanCastle;
        }

        public int GetElixirDonationPerGemMultiplier()
        {
            return this.m_elixirDonationPerGemMultiplier;
        }

        public int GetDarkElixirDonationPerGemMultiplier()
        {
            return this.m_darkElixirDonationPerGemMultiplier;
        }

        public bool EnableRequiredTroopRequest()
        {
            return this.m_enableRequiredTroopRequest;
        }

        public bool UseTroopRequestSpeedUp()
        {
            return this.m_useTroopRequestSpeedUp;
        }

        public bool UseVersusBattle()
        {
            return this.m_useVersusBattle;
        }

        public bool EloOffsetDampeningEnabled()
        {
            return this.m_eloOffsetDampeningEnabled;
        }

        public int GetAttackerScaledKFactor(int stars)
        {
            return this.m_attackerScaledKFactors[stars - 1];
        }

        public int GetDefenderScaledKFactor(int stars)
        {
            return this.m_defenderScaledKFactors[stars - 1];
        }

        public int GetUnscaledKFactor()
        {
            return this.m_unscaledKFactor;
        }

        public bool LimitTrophiesOutsideLegends()
        {
            return this.m_limitTrophiesOutsideLegends;
        }

        public bool EnableAutomaticTraining()
        {
            return this.m_enableAutomaticTraining;
        }

        public bool EnableLeagues()
        {
            return this.m_enableLeagues;
        }

        public bool RevengeGiveLeagueBonus()
        {
            return this.m_revengeGiveLeagueBonus;
        }

        public bool RevengeGiveStarBonus()
        {
            return this.m_revengeGiveStarBonus;
        }

        public bool AllowStarsOverflowInStarBonus()
        {
            return this.m_allowStarsOverflowInStarBonus;
        }

        public bool IsMagicShieldUnlocked()
        {
            return this.m_magicShieldUnlocked;
        }

        public bool ReadyForWarAttackCheck()
        {
            return this.m_readyForWarAttackCheck;
        }

        public bool UseGoblinPracticeStarBugWorkaround()
        {
            return this.m_useGoblinPracticeStarBugWorkaround;
        }

        public bool ShowNpcLootInStorages()
        {
            return this.m_showNpcLootInStorages;
        }

        public bool ShowLegendLootInStorages()
        {
            return this.m_showLegendLootInStorages;
        }

        public bool UseMoreAccurateLootCap()
        {
            return this.m_useMoreAccurateLootCap;
        }

        public bool EnableDefendingAllianceTroopJump()
        {
            return this.m_enableDefendingAllianceTroopJump;
        }

        public bool UseWallWeightsForJumpSpell()
        {
            return this.m_useWallWeightsForJumpSpell;
        }

        public bool JumpWhenHitJumpable()
        {
            return this.m_jumpWhenHitJumpable;
        }

        public bool SlideAlongObstacles()
        {
            return this.m_slideAlongObstacles;
        }

        public bool SiegeMachineSelfDestructOnReachingTarget()
        {
            return this.m_siegeMachineSelfDestructOnReachingTarget;
        }

        public bool PruneAttackPositionEvaluationPaths()
        {
            return this.m_pruneAttackPositionEvaluationPaths;
        }

        public bool PruneMovementPaths()
        {
            return this.m_pruneMovementPaths;
        }

        public bool RetargetWhenExitingJumpSpell()
        {
            return this.m_retargetWhenExitingJumpSpell;
        }

        public bool UseHeatMapInAttackPositionSelection()
        {
            return this.m_useHeatMapInAttackPositionSelection;
        }

        public bool UseAccurateRoundingForMovement()
        {
            return this.m_useAccurateRoundingForMovement;
        }

        public bool UseMoreAttackPositionsOnArcs()
        {
            return this.m_useMoreAttackPositionsOnArcs;
        }

        public bool UseBlockedSegmentHandling()
        {
            return this.m_useBlockedSegmentHandling;
        }

        public bool GuardPostNotFunctionalUnderUpgrade()
        {
            return this.m_guardPostNotFunctionalUnderUpgrade;
        }

        public bool RepathDuringFly()
        {
            return this.m_repathDuringFly;
        }

        public bool UseAttackPosRandomOn1stTarget()
        {
            return this.m_useAttackPosRandomOn1stTarget;
        }

        public bool ValkyriePrefers4Buildings()
        {
            return this.m_valkyriePrefers4Buildings;
        }

        public bool TighterAttackPosition()
        {
            return this.m_tighterAttackPosition;
        }

        public bool AllianceTroopsPatrol()
        {
            return this.m_allianceTroopsPatrol;
        }

        public bool WallBreakerUseRooms()
        {
            return this.m_wallBreakerUseRooms;
        }

        public bool RememberOriginalTarget()
        {
            return this.m_rememberOriginalTarget;
        }

        public bool IgnoreAllianceAlertForNonValidTargets()
        {
            return this.m_ignoreAllianceAlertForNonValidTargets;
        }

        public bool RestartAttackTimerOnAreaDamageTurrets()
        {
            return this.m_restartAttackTimerOnAreaDamageTurrets;
        }

        public bool ClearAlertStateIfNoTargetFound()
        {
            return this.m_clearAlertStateIfNoTargetFound;
        }

        public bool MorePreciseTargetSelection()
        {
            return this.m_morePreciseTargetSelection;
        }

        public bool MovingUnitsUseSimpleSelect()
        {
            return this.m_movingUnitsUseSimpleSelect;
        }

        public bool UseSmarterHealer()
        {
            return this.m_useSmarterHealer;
        }

        public bool UsePoisonAvoidance()
        {
            return this.m_usePoisonAvoidance;
        }

        public bool RemoveUntriggeredTesla()
        {
            return this.m_removeUntriggeredTesla;
        }

        public LogicResourceData GetAllianceCreateResourceData()
        {
            return this.m_allianceCreateResourceData;
        }

        public LogicResourceData GetBuilderSkinResourceData()
        {
            return this.m_builderSkinResourceData;
        }

        public int GetBuilderSkinCost()
        {
            return this.m_builderSkinCost;
        }

        public LogicCharacterData GetVillage2StartUnitData()
        {
            return this.m_village2StartUnit;
        }

        public LogicResourceData GetAttackResource()
        {
            return LogicDataTables.GetGoldData();
        }

        public int GetVillage2FirstVictoryTrophies()
        {
            return this.m_village2FirstVictoryTrophies;
        }

        public int GetVillage2FirstVictoryGold()
        {
            return this.m_village2FirstVictoryGold;
        }

        public int GetVillage2FirstVictoryElixir()
        {
            return this.m_village2FirstVictoryElixir;
        }

        public int GetFriendlyBattleCost(int townHallLevel)
        {
            return LogicDataTables.GetTownHallLevel(townHallLevel).GetFriendlyCost();
        }

        public int GetVillage2HousingCost(int campCount)
        {
            return LogicGlobals.ByCampCount(this.m_village2TroopHousingBuildCost, campCount);
        }

        public int GetVillage2HousingBuildingTime(int campCount)
        {
            return LogicGlobals.ByCampCount(this.m_village2TroopHousingBuildTimeSecs, campCount);
        }

        public int GetReinforcementCampCost(int campCount)
        {
            return LogicGlobals.ByCampCount(this.m_reinforcementCampCost, campCount);
        }

        public int GetReinforcementCampBuildingTime(int campCount)
        {
            return LogicGlobals.ByCampCount(this.m_reinforcementCampBuildTimeSecs, campCount);
        }

        public int GetBuilderBaseTroopTypeWeightMultiplier()
        {
            return this.m_builderBaseTroopTypeWeightMultiplier;
        }

        public int GetBuilderBaseReinforcementCampWeightMultiplier()
        {
            return this.m_builderBaseReinforcementCampWeightMultiplier;
        }

        private static int ByCampCount(int[] values, int campCount)
        {
            return values[LogicMath.Clamp(campCount, 0, values.Length - 1)];
        }

        public int GetLayoutUnlockGemPrice(int layoutId)
        {
            return layoutId >= 8 ? this.m_layoutGemPrices[layoutId - 8] : 0;
        }

        public int GetLayoutCountWithGemPrice()
        {
            return this.m_layoutGemPrices.Length;
        }

        public int GetClockTowerBoostSecs(int upgLevel)
        {
            if (this.m_clockTowerBoostSecs.Length > upgLevel)
            {
                return this.m_clockTowerBoostSecs[upgLevel];
            }

            return this.m_clockTowerBoostSecs[this.m_clockTowerBoostSecs.Length - 1];
        }

        public int GetTutorialTrainingSpeedUpCost()
        {
            return this.m_troopTrainingSpeedUpCostTutorial;
        }

        public int GetHealStackPercent(int idx)
        {
            if (this.m_healStackPercent.Length != 0)
            {
                if (idx >= this.m_healStackPercent.Length)
                {
                    idx = this.m_healStackPercent.Length - 1;
                }

                return this.m_healStackPercent[idx];
            }

            return 100;
        }

        public int GetResourceDiamondCost(int count, LogicResourceData data, LogicLevel level = null)
        {
            if (LogicDataTables.IsOre(data))
            {
                return this.GetOreDiamondCost(count, data, level);
            }

            if (LogicDataTables.GetDarkElixirData() != data)
            {
                int resourceDiamondCost100;
                int resourceDiamondCost1000;
                int resourceDiamondCost10000;
                int resourceDiamondCost100000;
                int resourceDiamondCost1000000;
                int resourceDiamondCost10000000;

                if (data.GetVillageType() == 1)
                {
                    resourceDiamondCost100 = this.m_village2ResourceDiamondCost100;
                    resourceDiamondCost1000 = this.m_village2ResourceDiamondCost1000;
                    resourceDiamondCost10000 = this.m_village2ResourceDiamondCost10000;
                    resourceDiamondCost100000 = this.m_village2resourceDiamondCost100000;
                    resourceDiamondCost1000000 = this.m_village2resourceDiamondCost1000000;
                    resourceDiamondCost10000000 = this.m_village2ResourceDiamondCost10000000;
                }
                else
                {
                    resourceDiamondCost100 = this.m_resourceDiamondCost100;
                    resourceDiamondCost1000 = this.m_resourceDiamondCost1000;
                    resourceDiamondCost10000 = this.m_resourceDiamondCost10000;
                    resourceDiamondCost100000 = this.m_resourceDiamondCost100000;
                    resourceDiamondCost1000000 = this.m_resourceDiamondCost1000000;
                    resourceDiamondCost10000000 = this.m_resourceDiamondCost10000000;

                    LogicArrayList<LogicCalendarEvent> events = LogicGlobals.GetEconomyValueOverrides(level);
                    resourceDiamondCost100 = LogicGlobals.GetOverriddenValue(events, "ResourceDiamondCost", "100", resourceDiamondCost100);
                    resourceDiamondCost1000 = LogicGlobals.GetOverriddenValue(events, "ResourceDiamondCost", "1000", resourceDiamondCost1000);
                    resourceDiamondCost10000 = LogicGlobals.GetOverriddenValue(events, "ResourceDiamondCost", "10000", resourceDiamondCost10000);
                    resourceDiamondCost100000 = LogicGlobals.GetOverriddenValue(events, "ResourceDiamondCost", "100000", resourceDiamondCost100000);
                    resourceDiamondCost1000000 = LogicGlobals.GetOverriddenValue(events, "ResourceDiamondCost", "1000000", resourceDiamondCost1000000);
                    resourceDiamondCost10000000 = LogicGlobals.GetOverriddenValue(events, "ResourceDiamondCost", "10000000", resourceDiamondCost10000000);
                }

                if (count >= 1)
                {
                    if (count >= 100)
                    {
                        if (count >= 1000)
                        {
                            if (count >= 10000)
                            {
                                if (count >= 100000)
                                {
                                    if (count >= 1000000)
                                    {
                                        return resourceDiamondCost1000000 + ((resourceDiamondCost10000000 - resourceDiamondCost1000000) * (count / 1000 - 1000) + 4500) / 9000;
                                    }

                                    return resourceDiamondCost100000 + ((resourceDiamondCost1000000 - resourceDiamondCost100000) * (count / 100 - 1000) + 4500) / 9000;
                                }

                                return resourceDiamondCost10000 + ((resourceDiamondCost100000 - resourceDiamondCost10000) * (count / 10 - 1000) + 4500) / 9000;
                            }

                            return resourceDiamondCost1000 + ((resourceDiamondCost10000 - resourceDiamondCost1000) * (count - 1000) + 4500) / 9000;
                        }

                        return resourceDiamondCost100 + ((resourceDiamondCost1000 - resourceDiamondCost100) * (count - 100) + 450) / 900;
                    }

                    return resourceDiamondCost100;
                }

                return 0;
            }

            return this.GetDarkElixirDiamondCost(count, level);
        }

        private int GetOreDiamondCost(int count, LogicResourceData data, LogicLevel level)
        {
            if (count < 1)
            {
                return 0;
            }

            LogicArrayList<LogicCalendarEvent> events = LogicGlobals.GetEconomyValueOverrides(level);

            if (data == LogicDataTables.GetRareOreData())
            {
                return count * LogicGlobals.GetOverriddenValue(events, "OreDiamondCost", "RARE_ORE", this.m_rareOreDiamondCost, true);
            }

            if (data == LogicDataTables.GetEpicOreData())
            {
                return count * LogicGlobals.GetOverriddenValue(events, "OreDiamondCost", "EPIC_ORE", this.m_epicOreDiamondCost, true);
            }

            int cost1 = LogicGlobals.GetOverriddenValue(events, "OreDiamondCost", "COMMON_ORE_1", this.m_commonOreDiamondCost1);
            int cost10 = LogicGlobals.GetOverriddenValue(events, "OreDiamondCost", "COMMON_ORE_10", this.m_commonOreDiamondCost10);
            int cost100 = LogicGlobals.GetOverriddenValue(events, "OreDiamondCost", "COMMON_ORE_100", this.m_commonOreDiamondCost100);

            if (count >= 10)
            {
                if (count >= 100)
                {
                    return cost100 * count / 100;
                }

                return cost10 + ((cost100 - cost10) * (count - 10) + 45) / 90;
            }

            return cost1 + ((cost10 - cost1) * (count - 1) + 4) / 9;
        }

        public int GetDarkElixirDiamondCost(int count, LogicLevel level = null)
        {
            LogicArrayList<LogicCalendarEvent> events = LogicGlobals.GetEconomyValueOverrides(level);
            int cost1 = LogicGlobals.GetOverriddenValue(events, "DarkElixirDiamondCost", "1", this.m_darkElixirDiamondCost1);
            int cost10 = LogicGlobals.GetOverriddenValue(events, "DarkElixirDiamondCost", "10", this.m_darkElixirDiamondCost10);
            int cost100 = LogicGlobals.GetOverriddenValue(events, "DarkElixirDiamondCost", "100", this.m_darkElixirDiamondCost100);
            int cost1000 = LogicGlobals.GetOverriddenValue(events, "DarkElixirDiamondCost", "1000", this.m_darkElixirDiamondCost1000);
            int cost10000 = LogicGlobals.GetOverriddenValue(events, "DarkElixirDiamondCost", "10000", this.m_darkElixirDiamondCost10000);
            int cost100000 = LogicGlobals.GetOverriddenValue(events, "DarkElixirDiamondCost", "100000", this.m_darkElixirDiamondCost100000);

            if (count >= 1)
            {
                if (count >= 10)
                {
                    if (count >= 100)
                    {
                        if (count >= 1000)
                        {
                            if (count >= 10000)
                            {
                                return cost10000 + ((cost100000 - cost10000) * (count - 10000) + 45000) / 90000;
                            }

                            return cost1000 + ((cost10000 - cost1000) * (count - 1000) + 4500) / 9000;
                        }

                        return cost100 + ((cost1000 - cost100) * (count - 100) + 450) / 900;
                    }

                    return cost10 + ((cost100 - cost10) * (count - 10) + 45) / 90;
                }

                return cost1 + ((cost10 - cost1) * (count - 1) + 4) / 9;
            }

            return 0;
        }

        public int GetSpeedUpCost(int time, int multiplier, int villageType, LogicLevel level = null)
        {
            if (time > 0)
            {
                int speedUpDiamondCostPerMin;
                int speedUpDiamondCostPerHour;
                int speedUpDiamondCostPerDay;
                int speedUpDiamondCostPerWeek;

                if (villageType == 1)
                {
                    speedUpDiamondCostPerMin = this.m_speedUpDiamondCostPerMinVillage2;
                    speedUpDiamondCostPerHour = this.m_speedUpDiamondCostPerHourVillage2;
                    speedUpDiamondCostPerDay = this.m_speedUpDiamondCostPerDayVillage2;
                    speedUpDiamondCostPerWeek = this.m_speedUpDiamondCostPerWeekVillage2;
                }
                else
                {
                    speedUpDiamondCostPerMin = this.m_speedUpDiamondCostPerMin;
                    speedUpDiamondCostPerHour = this.m_speedUpDiamondCostPerHour;
                    speedUpDiamondCostPerDay = this.m_speedUpDiamondCostPerDay;
                    speedUpDiamondCostPerWeek = this.m_speedUpDiamondCostPerWeek;
                }

                LogicArrayList<LogicCalendarEvent> events = LogicGlobals.GetEconomyValueOverrides(level);
                speedUpDiamondCostPerMin = LogicGlobals.GetOverriddenValue(events, "SpeedUpDiamondCost", "1_MIN", speedUpDiamondCostPerMin);
                speedUpDiamondCostPerHour = LogicGlobals.GetOverriddenValue(events, "SpeedUpDiamondCost", "1_HOUR", speedUpDiamondCostPerHour);
                speedUpDiamondCostPerDay = LogicGlobals.GetOverriddenValue(events, "SpeedUpDiamondCost", "24_HOURS", speedUpDiamondCostPerDay);
                speedUpDiamondCostPerWeek = LogicGlobals.GetOverriddenValue(events, "SpeedUpDiamondCost", "1_WEEK", speedUpDiamondCostPerWeek);

                int multiplier1 = multiplier;
                int multiplier2 = 100;

                if (this.m_useNewSpeedUpCalculation)
                {
                    multiplier1 = 100;
                    multiplier2 = multiplier;
                }

                int cost = speedUpDiamondCostPerMin;

                if (time >= 60)
                {
                    if (time >= 3600)
                    {
                        if (time >= 86400)
                        {
                            int tmp1 = (speedUpDiamondCostPerWeek - speedUpDiamondCostPerDay) * (time - 86400);

                            cost = multiplier2 * speedUpDiamondCostPerDay / 100 + tmp1 / 100 * multiplier2 / 518400;

                            if (cost < 0 || tmp1 / 100 > 0x7FFFFFFF / multiplier2)
                            {
                                cost = multiplier2 * (speedUpDiamondCostPerDay + tmp1 / 518400) / 100;
                            }
                        }
                        else
                        {
                            cost = multiplier2 * speedUpDiamondCostPerHour / 100 +
                                   (speedUpDiamondCostPerDay - speedUpDiamondCostPerHour) * (time - 3600) / 100 * multiplier2 / 82800;
                        }
                    }
                    else
                    {
                        cost = multiplier2 * speedUpDiamondCostPerMin / 100 + (speedUpDiamondCostPerHour - speedUpDiamondCostPerMin) * (time - 60) * multiplier2 / 354000;
                    }
                }
                else if (this.m_useNewSpeedUpCalculation)
                {
                    cost = multiplier2 * speedUpDiamondCostPerMin * time / 6000;
                }

                return LogicMath.Max(cost * multiplier1 / 100, 1);
            }

            return 0;
        }

        public int GetLeagueBonusPercentage(int destructionPercentage)
        {
            if (this.m_leagueBonusPercentages.Length != 0 && this.m_leagueBonusAltPercentages.Length != 0)
            {
                for (int i = 0, j = 0, k = 0; i < this.m_leagueBonusPercentages.Length; i++)
                {
                    if (this.m_leagueBonusPercentages[i] >= destructionPercentage)
                    {
                        return k + (this.m_leagueBonusAltPercentages[i] - k) * (destructionPercentage - j) / (this.m_leagueBonusPercentages[i] - j);
                    }

                    j = this.m_leagueBonusPercentages[i];
                    k = this.m_leagueBonusAltPercentages[i];
                }
            }

            return 100;
        }

        public int GetAllianceScoreLimit(int idx)
        {
            return this.m_allianceScoreLimit[idx];
        }

        public int GetAllianceScoreLimitCount()
        {
            return this.m_allianceScoreLimit.Length;
        }

        public int GetShieldHours(int lostLootPercentage)
        {
            int shield = 0;

            for (int i = 0; i < this.m_lostLootToShield.Length; i++)
            {
                if (this.m_lostLootToShield[i] <= lostLootPercentage)
                {
                    shield = this.m_shieldHours[i];
                }
            }

            return shield;
        }

        public int GetSeasonalDefenseStrengthWeight(int totalModuleLevel)
        {
            return this.m_seasonalDefenseStrengthWeights[totalModuleLevel];
        }

        public int GetAttackShieldReduceHours(int idx)
        {
            if (idx >= this.m_attackShieldReduceHours.Length)
            {
                idx = this.m_attackShieldReduceHours.Length - 1;
            }

            return this.m_attackShieldReduceHours[idx];
        }

        public bool BattlePassAutoProgressImpossibleTasks()
        {
            return this.m_battlePassAutoProgressImpossibleTasks;
        }

        public int GetBattlePassRepurchaseRewardExtraPoints()
        {
            return this.m_battlePassRepurchaseRewardExtraPoints;
        }

        public int GetBattlePassRepurchaseRewardMaxDaysAfterLast()
        {
            return this.m_battlePassRepurchaseRewardMaxDaysAfterLast;
        }

        public int GetBattlePassStartingBuilderSeasonBankSize()
        {
            return this.m_battlePassStartingBuilderSeasonBankSize;
        }

        public int GetBattlePassStartingSeasonBankSize()
        {
            return this.m_battlePassStartingSeasonBankSize;
        }

        public int GetBattlePassTierSkipCost()
        {
            return this.m_battlePassTierSkipCost;
        }

        public int GetClanGamesMaxTimeAfterEventForRewards()
        {
            return this.m_clanGamesMaxTimeAfterEventForRewards;
        }

        public bool ClanGamesAutoExpireRewardsOnNewGames()
        {
            return this.m_clanGamesAutoExpireRewardsOnNewGames;
        }

        public bool ClanGamesAutoExpireRewardsOnTimeLimit()
        {
            return this.m_clanGamesAutoExpireRewardsOnTimeLimit;
        }

        public int GetClanGamesDelayAfterEndForScore()
        {
            return this.m_clanGamesDelayAfterEndForScore;
        }

        public int GetClanGamesTimeBeforeEndLastTask()
        {
            return this.m_clanGamesTimeBeforeEndLastTask;
        }

        public int GetClanGamesInitialTrashCooldown()
        {
            return this.m_clanGamesInitialTrashCooldown;
        }

        public int GetClanGamesTrashCooldownIncrement()
        {
            return this.m_clanGamesTrashCooldownIncrement;
        }

        public int GetClanGamesMaxTrashCooldown()
        {
            return this.m_clanGamesMaxTrashCooldown;
        }

        public int GetClanGamesTrashCooldownSkipCostPercentage()
        {
            return this.m_clanGamesTrashCooldownSkipCostPercentage;
        }

        public int GetClanGamesMinTownHall()
        {
            return this.m_clanGamesMinTownHall;
        }

        public int GetProgressTrackEventTokenGoldConversionMultiplier()
        {
            return this.m_progressTrackEventTokenGoldConversionMultiplier;
        }

        public int GetProgressTrackEventEndNotificationPeriodHours()
        {
            return this.m_progressTrackEventEndNotificationPeriodHours;
        }

        public int GetBattlePassMinTownHall()
        {
            return this.m_battlePassMinTownHall;
        }

        public int GetBattlePassResourceRewardAltGems()
        {
            return this.m_battlePassResourceRewardAltGems;
        }

        public int GetBattlePassStartBonusMinDaysLeft()
        {
            return this.m_battlePassStartBonusMinDaysLeft;
        }

        public int GetBattlePassStartBonusMaxDaysLeft()
        {
            return this.m_battlePassStartBonusMaxDaysLeft;
        }

        public int GetBattlePassStartBonusMinPercentage()
        {
            return this.m_battlePassStartBonusMinPercentage;
        }

        public int GetBattlePassStartBonusMaxPercentage()
        {
            return this.m_battlePassStartBonusMaxPercentage;
        }

        public int GetMinAbsenceTriggerReengagementSeconds()
        {
            return this.m_minAbsenceTriggerReengagementSeconds;
        }

        public int GetMaxAbsenceReengagementScalingSeconds()
        {
            return this.m_maxAbsenceReengagementScalingSeconds;
        }

        public int GetMinTimeTriggerReengagementSeconds()
        {
            return this.m_minTimeTriggerReengagementSeconds;
        }

        public int GetMinReengagementScaling()
        {
            return this.m_minReengagementScaling;
        }

        public int GetMinReengagementTownHall()
        {
            return this.m_minReengagementTownHall;
        }

        public int GetReengagementStarBonusBoostSeconds()
        {
            return this.m_reengagementStarBonusBoostSeconds;
        }

        public int GetReengagementVillageGuardSeconds()
        {
            return this.m_reengagementVillageGuardSeconds;
        }

        public int GetReengagementTrophyDecayPercentage()
        {
            return this.m_reengagementTrophyDecayPercentage;
        }

        public int GetReengagementPvpVeryEasyAttackCount()
        {
            return this.m_reengagementPvpVeryEasyAttackCount;
        }

        public int GetReengagementPvpEasyAttackCount()
        {
            return this.m_reengagementPvpEasyAttackCount;
        }

        public int GetReengagementStaleFlowSeconds()
        {
            return this.m_reengagementStaleFlowSeconds;
        }

        public int GetReengagementReinforcementCountdown()
        {
            return this.m_reengagementReinforcementCountdown;
        }

        public int GetReengagementReinforcementMaxHousingFilled()
        {
            return this.m_reengagementReinforcementMaxHousingFilled;
        }

        public int GetAutoReturnMainVillageSeconds()
        {
            return this.m_autoReturnMainVillageSeconds;
        }

        public bool UseReengagementEvent()
        {
            return this.m_useReengagementEvent;
        }

        public bool UseFallbackReengagement()
        {
            return this.m_useFallbackReengagement;
        }

        public bool RevokeAllowNegativeResources()
        {
            return this.m_revokeAllowNegativeResources;
        }

        public bool NegativeResourcesEnabled()
        {
            return this.m_negativeResourcesEnabled;
        }

        public bool RevokeAllowNegativeBoosters()
        {
            return this.m_revokeAllowNegativeBoosters;
        }

        public bool EventRewardOverflowAllowed()
        {
            return this.m_eventRewardOverflowAllowed;
        }

        public int GetRecruitRecommenderOptInSeconds()
        {
            return this.m_recruitRecommenderOptInSeconds;
        }

        public int GetClanTagCount()
        {
            return this.m_clanTagCount;
        }

        public bool IsChatTaggingEnabled()
        {
            return this.m_enableChatTagging;
        }

        public bool IsSupportCreatorEnabled()
        {
            return this.m_supportCreatorEnabled;
        }

        public int GetSupportCreatorValidSeconds()
        {
            return this.m_supportCreatorValidSeconds;
        }

        public int GetTownHallUpgradeEasyAttackCount()
        {
            return this.m_townHallUpgradeEasyAttackCount;
        }

        public int GetNameChangeCooldownSeconds()
        {
            return this.m_nameChangeCooldownSeconds;
        }

        public int GetNameChangeGemCost(int nameChangeState)
        {
            if (nameChangeState == -1)
            {
                return 0;
            }

            if (nameChangeState < 0)
            {
                Debugger.Error("Invalid name change state value");
                return -1;
            }

            return this.m_nameChangeGemCost.Length != 0 ? this.m_nameChangeGemCost[LogicMath.Min(nameChangeState, this.m_nameChangeGemCost.Length - 1)] : -1;
        }

        public int GetShoveledObstacleMaxCount()
        {
            return this.m_shoveledObstacleMaxCount;
        }

        public int GetMinBuildingsForValidLegendLayout()
        {
            return this.m_minBuildingsForValidLegendLayout;
        }

        public bool IsTemporaryResearcherAvailable(LogicLevel level)
        {
            return level.GetCalendar().GetFirstActiveCalendarEventOfType(LogicCalendarEventTemporaryResearcher.EVENT_TYPE) is LogicCalendarEventTemporaryResearcher researcher &&
                   level.GetTownHallLevel(0) >= researcher.GetRequiredTownHallLevel() - 1;
        }

        public int GetTemporaryResearcherCost(LogicCombatItemData data, LogicLevel level, int costType)
        {
            return level.GetCalendar().GetFirstActiveCalendarEventOfType(LogicCalendarEventTemporaryResearcher.EVENT_TYPE) is LogicCalendarEventTemporaryResearcher researcher
                ? researcher.GetCost(data, level, costType)
                : -1;
        }

        public bool IsTraderEnabled()
        {
            return this.m_enableTrader;
        }

        public int GetMinTownHallLevelForTrader()
        {
            return this.m_minTownHallLevelForTrader;
        }

        public int GetMinTownHallLevelForTraderGemOffers()
        {
            return this.m_minTownHallLevelForTraderGemOffers;
        }

        public bool IsWarToolsEnabled()
        {
            return this.m_useWarTools;
        }

        public bool CanElderEditWarToolsNotes()
        {
            return this.m_canElderEditWarToolsNotes;
        }

        public bool CanMemberEditWarToolsNotes()
        {
            return this.m_canMemberEditWarToolsNotes;
        }

        public int GetAirWardenTargetedEffectOffset()
        {
            return this.m_airWardenTargetedEffectOffset;
        }

        public int GetMaxSpawnDistance()
        {
            return this.m_maxSpawnDistance;
        }

        public int GetMaxSpawnDistanceCapital()
        {
            return this.m_maxSpawnDistanceCapital;
        }

        public int GetTornadoSiegeForceTier()
        {
            return this.m_tornadoSiegeForceTier;
        }

        public bool ApplyActiveSpellsForDeployedTroops()
        {
            return this.m_applyActiveSpellsForDeployedTroops;
        }

        public int GetReviveMaxHitpoints()
        {
            return this.m_reviveMaxHitpoints;
        }

        public int GetPetSpawnDelay()
        {
            return this.m_petSpawnDelay;
        }

        public bool BoosterMaxOutHeroes()
        {
            return this.m_boosterMaxOutHeroes;
        }

        public bool SiegeMachineUseDoubleTapDeployFix()
        {
            return this.m_siegeMachineUseDoubleTapDeployFix;
        }

        public bool UseDeployStep3StarsWarningPopup()
        {
            return this.m_useDeployStep3StarsWarningPopup;
        }
    }
}