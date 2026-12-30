using System.Collections.Generic;

using Supercell.Magic.Logic.Calendar;
using Supercell.Magic.Logic.Level;
using Supercell.Magic.Logic.Worker;
using Supercell.Magic.Titan.CSV;
using Supercell.Magic.Titan.Debug;
using Supercell.Magic.Titan.Math;

namespace Supercell.Magic.Logic.Data
{
	public class LogicGlobals : LogicDataTable
	{
		private int
			i_speedUpDiamondCostPerMin,
			i_speedUpDiamondCostPerHour,
			i_speedUpDiamondCostPerDay,
			i_speedUpDiamondCostPerWeek,
			i_speedUpDiamondCostPerMinVillage2,
			i_speedUpDiamondCostPerHourVillage2,
			i_speedUpDiamondCostPerDayVillage2,
			i_speedUpDiamondCostPerWeekVillage2,
			i_resourceDiamondCost100,
			i_resourceDiamondCost1000,
			i_resourceDiamondCost10000,
			i_resourceDiamondCost100000,
			i_resourceDiamondCost1000000,
			i_resourceDiamondCost10000000,
			i_village2ResourceDiamondCost100,
			i_village2ResourceDiamondCost1000,
			i_village2ResourceDiamondCost10000,
			i_village2resourceDiamondCost100000,
			i_village2resourceDiamondCost1000000,
			i_village2ResourceDiamondCost10000000,
			i_darkElixirDiamondCost1,
			i_darkElixirDiamondCost10,
			i_darkElixirDiamondCost100,
			i_darkElixirDiamondCost1000,
			i_darkElixirDiamondCost10000,
			i_darkElixirDiamondCost100000;

		private int i_freeUnitHousingCapPercentage;
		private int i_freeHeroHealthCap;
		private int i_startingDiamonds;
		private int i_startingElixir;
		private int i_startingElixir2;
		private int i_startingGold;
		private int i_startingGold2;
		private int i_liveReplayFrequencySecs;
		private int i_challengeBaseSaveCooldown;
		private int i_allianceTroopRequestCooldown;
		private int i_pauseBoostsThresholdSeconds;
		private int i_thUpgradeStarBonusBoostMultiplier;
		private int i_minTownHallLevelForTraderGemOffers;
		private int i_minTownHallLevelForTrader;
		private int i_minBuildingsForValidLegendLayout;
		private int i_shoveledObstacleMaxCount;
		private int i_nameChangeCooldownSeconds;
		private int[] ai_nameChangeGemCost;
		private int i_townHallUpgradeEasyAttackCount;
		private int i_supportCreatorValidSeconds;
		private int i_clanTagCount;
		private int i_recruitRecommenderOptInSeconds;
		private int i_arrangeWarCooldown;
		private int i_clanMailCooldown;
		private int i_replayShareCooldown;
		private int i_elderKickCooldown;
		private int i_challengeCooldown;
		private int i_allianceCreateCost;
		private int i_clockTowerBoostCooldownSecs;
		private int i_clampLongTimeStampsToDays;
		private int i_workerCostSecondBuildCost;
		private int i_workerCostThirdBuildCost;
		private int i_workerCostFourthBuildCost;
		private int i_workerCostFifthBuildCost;
		private int i_challengeBaseCooldownEnabledOnTh;
		private int i_obstacleRespawnSecs;
		private int i_builderBaseObstacleRespawnSecs;
		private int i_tallGrassRespawnSecs;
		private int i_obstacleMaxCount;
		private int i_resourceProductionLootPercentage;
		private int i_darkElixirProductionLootPercentage;
		private int i_village2MinTownHallLevelForDestructObstacle;
		private int i_attackVillage2PreparationLengthSecs;
		private int i_attackPreparationLengthSecs;
		private int i_attackLengthSecs;
		private int i_attackVillage2LengthSecs;
		private int i_village2StartUnitLevel;
		private int i_resourceProductionBoostSecs;
		private int i_barracksBoostSecs;
		private int i_spellFactoryBoostSecs;
		private int i_heroRestBoostSecs;
		private int i_boosterDiamondDivider;
		private int i_upgradingProductionBuildingSlowdownPercentage;
		private int i_maxArmyBoosterCost;
		private int i_maxArmyBoosterSecs;
		private int i_buildersBoosterSecs;
		private int i_buildersBoosterSpeedUp;
		private int i_clockTowerBoosterSecs;
		private int i_heroPotionBoosterSecs;
		private int i_laboratoryBoosterSecs;
		private int i_laboratoryBoosterSpeedUp;
		private int i_petShopBoosterSecs;
		private int i_petShopBoosterSpeedUp;
		private int i_troopTrainingSpeedUpCostTutorial;
		private int i_newTrainingBoostBarracksCost;
		private int i_newTrainingBoostLaboratoryCost;
		private int i_personalBreakLimitSeconds;
		private int i_enablePresetsTownHallLevel;
		private int i_maxAllianceFeedbackMessageLength;
		private int i_maxAllianceMailLength;
		private int i_maxMessageLength;
		private int i_newbieProtectionLevel;
		private int i_allianceLevelCapitalUnlocks;
		private int i_minTownHallLevelForCapital;
		private int i_maxMedals;
		private int i_progressTrackEventTokenMaxAmount;
		private int i_progressTrackEventResourceMaxAmount;
		private int i_darkElixirToElixirValueMultiplier;
		private int i_medalGemConversionPct;
		private int i_maxCapitalReward;
		private int i_defensiveCapitalRewardDenominator;
		private int i_oldCapitalScoreWeightPercentage;
		private int i_maxCapitalOffensiveRewardPerAttack;
		private int i_maxCapitalAverageLootPerAttack;
		private int i_capitalAttackBonusMultiplier;
		private bool b_capitalAttackBonusScaleByRemainingHitpoints;
		private int i_capitalRewardGemConversionPct;
		private bool b_useSiegeInPresets;
		private bool b_cleanUpPresetArmiesFromCalendarUnits;
		private bool b_cleanUpCalendarUnits;
		private bool b_cleanUpAllianceUnits;
		private int i_maxActiveSuperLicences;
		private int i_minTownHallLevelForSuperLicences;
		private int i_villagersCooldownTime;
		private bool b_npcChallengeTestEnabled;
		private bool b_useStarBonus;
		private int i_maxTroopDonationCount;
		private int i_maxSpellDonationCount;
		private int i_maxSiegeDonationCount;
		private int i_allianceWarNumAttacks;
		private int i_allianceWarPreparationDuration;
		private int i_allianceWarAttackDuration;
		private int i_allianceWarAttackWinExpMultiplier;
		private int i_allianceWarLootBonusPercentWin;
		private int i_allianceWarLootBonusPercentLose;
		private int i_allianceWarLootBonusPercentDraw;
		private int[] ai_allianceWarStarsBonusPercent;
		private int[] ai_allianceWarStarsBonusExp;
		private int i_allianceWarWinBonusExp;
		private bool b_allowWarPracticeAttacks;
		private int i_warTieBreakingMode;
		private bool b_warExpAvailable;
		private bool b_warBasesLockedDuringPreparation;
		private bool b_endWarIfNoAttacksLeft;
		private bool b_publishWarLogByDefault;
		private bool b_fixWarPrepBuildingVisibility;
		private bool b_useArrangedWars;
		private int i_arrangedWarItemsFirstXItemsNotInProduction;
		private int[] ai_arrangedWarDurationsMinutes;
		private int[] ai_arrangedWarPreparationDurationsMinutes;
		private bool b_useAllianceWarsXpByStrength;
		private int i_maxFriendlyWarOpenChallengesAtSameTime;
		private int i_maxWarCallsForPlayer;
		private int i_maxWarCallsForTarget;
		private bool b_enableWarDonationXp;
		private int i_darkSpellDonationXP;
		private int i_enableNameChangeTownHallLevel;
		private int i_starBonusCooldownMinutes;
		private int i_bunkerSearchTime;
		private int i_airWardenTargetedEffectOffset;
		private int i_maxSpawnDistance;
		private int i_maxSpawnDistanceCapital;
		private int i_tornadoSiegeForceTier;
		private bool b_applyActiveSpellsForDeployedTroops;
		private int i_forceNewTargetJumpMaxNoise;
		private int i_reviveMaxHitpoints;
		private int i_petSpawnDelay;
		private int i_clanCastleRadius;
		private int i_clanDefenderSearchRadius;
		private int i_lootCartReengagementMinSecs;
		private int i_lootCartReengagementMaxSecs;
		private int i_battlePassMinTownHall;
		private int i_progressTrackEventEndNotificationPeriodHours;
		private int i_progressTrackEventTokenGoldConversionMultiplier;
		private int i_clanGamesMinTownHall;
		private int i_clanGamesTrashCooldownSkipCostPercentage;
		private int i_clanGamesMaxTrashCooldown;
		private int i_clanGamesTrashCooldownIncrement;
		private int i_clanGamesInitialTrashCooldown;
		private int i_clanGamesTimeBeforeEndLastTask;
		private int i_clanGamesDelayAfterEndForScore;
		private bool b_clanGamesAutoExpireRewardsOnTimeLimit;
		private bool b_clanGamesAutoExpireRewardsOnNewGames;
		private int i_clanGamesMaxTimeAfterEventForRewards;
		private int i_battlePassTierSkipCost;
		private int i_battlePassStartingSeasonBankSize;
		private int i_battlePassStartingBuilderSeasonBankSize;
		private int i_battlePassRepurchaseRewardMaxDaysAfterLast;
		private int i_battlePassRepurchaseRewardExtraPoints;
		private bool b_battlePassAutoProgressImpossibleTasks;
		private int i_battlePassResourceRewardAltGems;
		private int i_battlePassStartBonusMinDaysLeft;
		private int i_battlePassStartBonusMaxDaysLeft;
		private int i_battlePassStartBonusMinPercentage;
		private int i_battlePassStartBonusMaxPercentage;
		private int i_minAbsenceTriggerReengagementSeconds;
		private int i_maxAbsenceReengagementScalingSeconds;
		private int i_minTimeTriggerReengagementSeconds;
		private int i_minReengagementScaling;
		private int i_minReengagementTownHall;
		private int i_reengagementTrainingBoostSeconds;
		private int i_reengagementStarBonusBoostSeconds;
		private int i_reengagementVillageGuardSeconds;
		private int i_reengagementTrophyDecayPercentage;
		private int i_reengagementPvpVeryEasyAttackCount;
		private int i_reengagementPvpEasyAttackCount;
		private int i_reengagementReinforcementCountdown;
		private int i_reengagementReinforcementMaxHousingFilled;
		private int i_autoReturnMainVillageSeconds;
		private bool b_useReengagementEvent;
		private bool b_useFallbackReengagement;
		private bool b_revokeAllowNegativeResources;
		private bool b_revokeAllowNegativeBoosters;
		private bool b_eventRewardOverflowAllowed;
		private bool b_canMemberEditWarToolsNotes;
		private bool b_canElderEditWarToolsNotes;
		private bool b_useWarTools;
		private bool b_enableTrader;
		private bool b_supportCreatorEnabled;
		private bool b_enableChatTagging;
		private int i_warMaxExcludeMembers;
		private int i_minerTargetRandPercentage;
		private int i_minerSpeedRandPercentage;
		private int i_minerHideTime;
		private int i_minerHideTimeRandom;
		private int i_townHallLootPercentage;
		private int i_charVsCharRandomDistanceLimit;
		private int i_charVsCharRadiusForAttacker;
		private int i_targetListSize;
		private int i_heroStopTime;
		private int i_delayBetweenStages;
		private int i_armyReadyCapacityLeft;
		private int i_minimumChangeForRealBattle;
		private int i_boosterHeroPotionAddLevels;
		private bool b_useOldReload;
		private bool b_saveSpellState;
		private bool b_useEffectForDefendingHeroIndicator;
		private bool b_liveReplayOnOwnBaseUnderAttack;
		private bool b_battlelogStoresClanCastleTroopsSeparately;
		private bool b_replayRemoveUntriggered;
		private bool b_builderBaseSnapshotSaveHome;
		private bool b_cleanUpBuilderBaseUnits;

		private int i_maxTargetListSize;
		private int i_extraTargetPathCostPenalty;
		private int i_infernoDragonBeamCooldownTime;
		private int i_allowRepairAfterDamageTicks;
		private int i_forceNewTargetDefaultMaxNoise;
		private int i_forceNewTargetTeslaMaxNoise;
		private int i_cloneHealerWeightPercent;
		private int i_movementOverrideCooldownMS;
		private bool b_constantHitBoxRadiusForFlyingUnits;
		private bool b_stickToTargetedBuildingWhenForcingRetarget;
		private bool b_wardenWaitsForGroupRetargeting;

		private int i_clockTowerBoostMultiplier;
		private int i_resourceProductionBoostMultiplier;
		private int i_spellTrainingCostMultiplier;
		private int i_spellSpeedUpCostMultiplier;
		private int i_heroHealthSpeedUpCostMultipler;
		private int i_troopRequestSpeedUpCostMultiplier;
		private int i_troopTrainingCostMultiplier;
		private int i_speedUpBoostCooldownCostMultiplier;
		private int i_spellHousingCostMultiplier;
		private int i_unitHousingCostMultiplier;
		private int i_heroHousingCostMultiplier;
		private int i_unitHousingCostMultiplierForTotal;
		private int i_spellHousingCostMultiplierForTotal;
		private int i_heroHousingCostMultiplierForTotal;
		private int i_allianceUnitHousingCostMultiplierForTotal;
		private int i_barracksBoostNewMultiplier;
		private int i_barracksBoostMultiplier;
		private int i_spellFactoryBoostNewMultiplier;
		private int i_spellFactoryBoostMultiplier;
		private int i_clockTowerSpeedUpMultiplier;
		private int i_heroRestBoostMultiplier;
		private int i_buildCancelMultiplier;
		private int i_heroUpgradeCancelMultiplier;
		private int i_village2FirstVictoryTrophies;
		private int i_village2FirstVictoryGold;
		private int i_village2FirstVictoryElixir;
		private int i_duelLootLimitFreeSpeedUps;
		private int i_newbieShieldHours;
		private int i_bookmarksMaxAlliances;
		private int i_layoutSlot2THLevel;
		private int i_layoutSlot3THLevel;
		private int i_layoutSlot2THLevelVillage2;
		private int i_layoutSlot3THLevelVillage2;
		private int i_scoreMultiplierOnAttackLose;
		private int i_eloOffsetDampeningFactor;
		private int i_eloOffsetDampeningLimit;
		private int i_eloOffsetDampeningScoreLimit;
		private int i_starBonusStarCount;
		private int i_lootCartEnabledForTH;
		private int i_lootCartDefensePercentage;
		private int i_shieldTriggerPercentageHousingSpace;
		private int i_defaultDefenseVillageGuard;
		private int i_wallCostBase;
		private int i_hiddenBuildingAppearDestructionPercentage;
		private int i_heroRageMultiplier;
		private int i_heroRageSpeedMultiplier;
		private int i_warLootPercentage;
		private int i_blockedAttackPositionPenalty;
		private int i_capitalBuildingNoDeployMargin;
		private int i_maybeBlockedAttackPositionPenalty;
		private int i_temperatureMapVisionMultiplier;
		private int i_temperatureMapVisionOffset;
		private int i_maxAttackPositionCircleRadius;
		private int i_undergroundUnitGroundSpeedPercentage;
		private int i_wallBreakerSmartCountLimit;
		private int i_wallBreakerSmartRadius;
		private int i_wallBreakerSmartRetargetLimit;
		private int i_selectedWallTime;
		private int i_forgetTargetTime;
		private int i_allianceAlertRadius;
		private int i_shrinkSpellDurationSeconds;

		private bool b_alertOnlyWhenCloseEnough;
		private bool b_useTroopWalksOutFromTraining;
		private bool b_doMigrationFromOldTrainingToNew;
		private bool b_commandRateLimiterSupport;
		private bool b_useVillageObjects;
		private bool b_useVersusBattle;
		private bool b_dragInTraining;
		private bool b_liveReplayEnabled;
		private bool b_revertBrokenWarLayouts;
		private bool b_removeRevengeWhenBattleIsLoaded;
		private bool b_completeConstructionOnlyHome;
		private bool b_useNewSpeedUpCalculation;
		private bool b_clampBuildingTimes;
		private bool b_clampUpgradesTimes;
		private bool b_clampAvatarTimersToMax;
		private bool b_stopBoostPauseWhenBoostTimeZeroOnLoad;
		private bool b_fixClanPortalBattleNotEnding;
		private bool b_fixMergeOldBarrackBoostPausing;
		private bool b_saveVillageObjects;
		private bool b_startInLastUsedVillage;
		private bool b_workerForZeroBuildingTime;
		private bool b_requireAllBuildingsPlacedForTownHallUpgrade;
		private bool b_adjustEndSubtickUseCurrentTime;
		private bool b_collectAllResourcesAtOnce;
		private bool b_useSwapBuildings;
		private bool b_treasurySizeBasedOnTawnHall;
		private bool b_validateTroopUpgradeLevels;
		private bool b_allowCancelBuildingConstruction;
		private bool b_enableTroopDeletion;
		private bool b_enablePresets;
		private bool b_enableNameChange;
		private bool b_enableQuickDonate;
		private bool b_enableQuickDonateWar;
		private bool b_useTownHallLootPenaltyInWar;
		private bool b_allowClanCastleDeployOnObstacles;
		private bool b_boosterMaxOutHeroes;
		private bool b_siegeMachineUseDoubleTapDeployFix;
		private bool b_useDeployStep3StarsWarningPopup;
		private bool b_skeletonOpenClanCastle;
		private int i_elixirDonationPerGemMultiplier;
		private int i_darkElixirDonationPerGemMultiplier;
		private bool b_enableRequiredTroopRequest;
		private bool b_useTroopRequestSpeedUp;
		private bool b_eloOffsetDampeningEnabled;
		private bool b_enableLeagues;
		private bool b_revengeGiveLeagueBonus;
		private bool b_revengeGiveStarBonus;
		private bool b_allowStarsOverflowInStarBonus;
		private bool b_readyForWarAttackCheck;
		private bool b_useMoreAccurateLootCap;
		private bool b_showNpcLootInStorages;
		private bool b_showLegendLootInStorages;
		private bool b_useGoblinPracticeStarBugWorkaround;
		private bool b_enableDefendingAllianceTroopJump;
		private bool b_useWallWeightsForJumpSpell;
		private bool b_jumpWhenHitJumpable;
		private bool b_slideAlongObstacles;
		private bool b_siegeMachineSelfDestructOnReachingTarget;
		private bool b_pruneAttackPositionEvaluationPaths;
		private bool b_pruneMovementPaths;
		private bool b_retargetWhenExitingJumpSpell;
		private bool b_useHeatMapInAttackPositionSelection;
		private bool b_useAccurateRoundingForMovement;
		private bool b_useMoreAttackPositionsOnArcs;
		private bool b_useBlockedSegmentHandling;
		private bool b_guardPostNotFunctionalUnderUpgrade;
		private bool b_repathDuringFly;
		private bool b_useAttackPosRandomOn1stTarget;
		private bool b_valkyriePrefers4Buildings;
		private bool b_tighterAttackPosition;
		private bool b_allianceTroopsPatrol;
		private bool b_wallBreakerUseRooms;
		private bool b_rememberOriginalTarget;
		private bool b_ignoreAllianceAlertForNonValidTargets;
		private bool b_restartAttackTimerOnAreaDamageTurrets;
		private bool b_clearAlertStateIfNoTargetFound;
		private bool b_movingUnitsUseSimpleSelect;
		private bool b_morePreciseTargetSelection;
		private bool b_useSmarterHealer;
		private bool b_usePoisonAvoidance;
		private bool b_removeUntriggeredTesla;

		private int[] ai_village2TroopHousingBuildCost;
		private int[] ai_village2TroopHousingBuildTimeSecs;
		private int[] ai_reinforcementCampCost;
		private int[] ai_reinforcementCampBuildTimeSecs;
		private int[] ai_lootMultiplierByTownHallDifference;
		private int[] ai_clockTowerBoostSecs;
		private int[] ai_layoutGemPrices;
		private int[] ai_allianceScoreLimit;
		private int[] ai_leagueBonusPercentages;
		private int[] ai_leagueBonusAltPercentages;
		private int[] ai_forgeSlotsRequiredTownHall;
		private int[] ai_capitalResourceCaps;
		private int[] ai_capitalRewardCaps;

		private int i_battlePassAutoForgeSlotDiscountPercentage;

		private LogicGlobalData m_heroSlotCountData;
		private bool b_heroDefenceAutoHeal;
		private bool b_retargetAfterDestroyingWall;
		private bool b_useSmartSpringTraps;
		private int[] ai_destructionToShield;
		private int[] ai_shieldHours;
		private int[] ai_attackShieldReduceHours;
		private int[] ai_healStackPercent;
		private int[] ai_seasonalDefenseStrengthWeights;
		private int[] ai_attackerScaledKFactors;
		private int[] ai_defenderScaledKFactors;
		private int i_unscaledKFactor;
		private bool b_limitTrophiesOutsideLegends;
		private bool b_enableAutomaticTraining;
		private int i_allianceUnitHousingCostMultiplier;
		private int i_petHousingCostMultiplier;

		private LogicResourceData m_allianceCreateResourceData;
		private LogicCharacterData m_village2StartUnit;

		public LogicGlobals(CSVTable table, LogicDataType index) : base(table, index)
		{
		}

		public override void CreateReferences()
		{
			base.CreateReferences();

			i_freeUnitHousingCapPercentage = GetIntValue("FREE_UNIT_HOUSING_CAP_PERCENTAGE");
			i_freeHeroHealthCap = GetIntValue("FREE_HERO_HEALTH_CAP");

			i_speedUpDiamondCostPerMin = GetIntValue("SPEED_UP_DIAMOND_COST_1_MIN");
			i_speedUpDiamondCostPerHour = GetIntValue("SPEED_UP_DIAMOND_COST_1_HOUR");
			i_speedUpDiamondCostPerDay = GetIntValue("SPEED_UP_DIAMOND_COST_24_HOURS");
			i_speedUpDiamondCostPerWeek = GetIntValue("SPEED_UP_DIAMOND_COST_1_WEEK");
			i_speedUpDiamondCostPerMinVillage2 = GetIntValue("VILLAGE2_SPEED_UP_DIAMOND_COST_1_MIN");
			i_speedUpDiamondCostPerHourVillage2 = GetIntValue("VILLAGE2_SPEED_UP_DIAMOND_COST_1_HOUR");
			i_speedUpDiamondCostPerDayVillage2 = GetIntValue("VILLAGE2_SPEED_UP_DIAMOND_COST_24_HOURS");
			i_speedUpDiamondCostPerWeekVillage2 = GetIntValue("VILLAGE2_SPEED_UP_DIAMOND_COST_1_WEEK");

			i_resourceDiamondCost100 = GetIntValue("RESOURCE_DIAMOND_COST_100");
			i_resourceDiamondCost1000 = GetIntValue("RESOURCE_DIAMOND_COST_1000");
			i_resourceDiamondCost10000 = GetIntValue("RESOURCE_DIAMOND_COST_10000");
			i_resourceDiamondCost100000 = GetIntValue("RESOURCE_DIAMOND_COST_100000");
			i_resourceDiamondCost1000000 = GetIntValue("RESOURCE_DIAMOND_COST_1000000");
			i_resourceDiamondCost10000000 = GetIntValue("RESOURCE_DIAMOND_COST_10000000");
			i_village2ResourceDiamondCost100 = GetIntValue("VILLAGE2_RESOURCE_DIAMOND_COST_100");
			i_village2ResourceDiamondCost1000 = GetIntValue("VILLAGE2_RESOURCE_DIAMOND_COST_1000");
			i_village2ResourceDiamondCost10000 = GetIntValue("VILLAGE2_RESOURCE_DIAMOND_COST_10000");
			i_village2resourceDiamondCost100000 = GetIntValue("VILLAGE2_RESOURCE_DIAMOND_COST_100000");
			i_village2resourceDiamondCost1000000 = GetIntValue("VILLAGE2_RESOURCE_DIAMOND_COST_1000000");
			i_village2ResourceDiamondCost10000000 = GetIntValue("VILLAGE2_RESOURCE_DIAMOND_COST_10000000");
			i_darkElixirDiamondCost1 = GetIntValue("DARK_ELIXIR_DIAMOND_COST_1");
			i_darkElixirDiamondCost10 = GetIntValue("DARK_ELIXIR_DIAMOND_COST_10");
			i_darkElixirDiamondCost100 = GetIntValue("DARK_ELIXIR_DIAMOND_COST_100");
			i_darkElixirDiamondCost1000 = GetIntValue("DARK_ELIXIR_DIAMOND_COST_1000");
			i_darkElixirDiamondCost10000 = GetIntValue("DARK_ELIXIR_DIAMOND_COST_10000");
			i_darkElixirDiamondCost100000 = GetIntValue("DARK_ELIXIR_DIAMOND_COST_100000");

			i_startingDiamonds = GetIntValue("STARTING_DIAMONDS");
			i_startingGold = GetIntValue("STARTING_GOLD");
			i_startingElixir = GetIntValue("STARTING_ELIXIR");
			i_startingGold2 = GetIntValue("STARTING_GOLD2");
			i_startingElixir2 = GetIntValue("STARTING_ELIXIR2");
			i_liveReplayFrequencySecs = GetIntValue("LIVE_REPLAY_UPDATE_FREQUENCY_SECONDS");
			i_challengeBaseSaveCooldown = GetIntValue("CHALLENGE_BASE_SAVE_COOLDOWN");
			i_allianceCreateCost = GetIntValue("ALLIANCE_CREATE_COST");
			i_clockTowerBoostCooldownSecs = 60 * GetIntValue("CLOCK_TOWER_BOOST_COOLDOWN_MINS");
			i_clampLongTimeStampsToDays = GetIntValue("CLAMP_LONG_TIME_STAMPS_TO_DAYS");
			i_workerCostSecondBuildCost = GetIntValue("WORKER_COST_2ND");
			i_workerCostThirdBuildCost = GetIntValue("WORKER_COST_3RD");
			i_workerCostFourthBuildCost = GetIntValue("WORKER_COST_4TH");
			i_workerCostFifthBuildCost = GetIntValue("WORKER_COST_5TH");
			i_challengeBaseCooldownEnabledOnTh = GetIntValue("CHALLENGE_BASE_COOLDOWN_ENABLED_ON_TH");
			i_obstacleRespawnSecs = GetIntValue("OBSTACLE_RESPAWN_SECONDS");

			if (i_obstacleRespawnSecs < 3600)
			{
				Debugger.Error("Globals.csv - OBSTACLE_RESPAWN_SECONDS is smaller than 3600");
			}

			i_builderBaseObstacleRespawnSecs = GetIntValue("BUILDER_BASE_OBSTACLE_RESPAWN_SECONDS");

			if (i_builderBaseObstacleRespawnSecs < 3600)
			{
				Debugger.Error("Globals.csv - BUILDER_BASE_OBSTACLE_RESPAWN_SECONDS is smaller than 3600");
			}

			i_obstacleMaxCount = GetIntValue("OBSTACLE_COUNT_MAX");
			i_resourceProductionLootPercentage = GetIntValue("RESOURCE_PRODUCTION_LOOT_PERCENTAGE");
			i_darkElixirProductionLootPercentage = GetIntValue("RESOURCE_PRODUCTION_LOOT_PERCENTAGE_DARK_ELIXIR");
			i_village2MinTownHallLevelForDestructObstacle = GetIntValue("VILLAGE2_DO_NOT_ALLOW_CLEAR_OBSTACLE_TH");
			i_attackVillage2PreparationLengthSecs = GetIntValue("ATTACK_PREPARATION_LENGTH_VILLAGE2_SEC");
			i_attackPreparationLengthSecs = GetIntValue("ATTACK_PREPARATION_LENGTH_SEC");
			i_attackLengthSecs = GetIntValue("ATTACK_LENGTH_SEC");
			i_attackVillage2LengthSecs = GetIntValue("ATTACK_LENGTH_VILLAGE2_SEC");
			i_village2StartUnitLevel = GetIntValue("VILLAGE2_START_UNIT_LEVEL");
			i_resourceProductionBoostSecs = 60 * GetIntValue("RESOURCE_PRODUCTION_BOOST_MINS");
			i_barracksBoostSecs = 60 * GetIntValue("BARRACKS_BOOST_MINS");
			i_spellFactoryBoostSecs = 60 * GetIntValue("SPELL_FACTORY_BOOST_MINS");
			i_heroRestBoostSecs = 60 * GetIntValue("HERO_REST_BOOST_MINS");
			i_boosterDiamondDivider = GetIntValue("BOOSTER_DIAMOND_DIVIDER");
			i_upgradingProductionBuildingSlowdownPercentage = GetIntValue("UPGRADING_PRODUCTION_BUILDING_SLOWDOWN_PERCENTAGE");
			i_maxArmyBoosterCost = GetIntValue("BOOSTER_MAX_OUT_ARMY_COST");
			i_maxArmyBoosterSecs = GetIntValue("BOOSTER_MAX_OUT_ARMY_DURATION");
			i_buildersBoosterSecs = GetIntValue("BOOSTER_BUILDERS_DURATION");
			i_buildersBoosterSpeedUp = GetIntValue("BOOSTER_BUILDERS_SPEEDUP");
			i_clockTowerBoosterSecs = GetIntValue("BOOSTER_CLOCKTOWER_DURATION");
			i_heroPotionBoosterSecs = GetIntValue("BOOSTER_HERO_POTION_DURATION");
			i_laboratoryBoosterSecs = GetIntValue("BOOSTER_LABORATORY_DURATION");
			i_laboratoryBoosterSpeedUp = GetIntValue("BOOSTER_LABORATORY_SPEEDUP");
			i_petShopBoosterSecs = GetIntValue("BOOSTER_PET_SHOP_DURATION");
			i_petShopBoosterSpeedUp = GetIntValue("BOOSTER_PET_SHOP_SPEEDUP");
			i_troopTrainingSpeedUpCostTutorial = GetIntValue("TROOP_TRAINING_SPEED_UP_COST_TUTORIAL");
			i_newTrainingBoostBarracksCost = GetIntValue("NEW_TRAINING_BOOST_BARRACKS_COST");
			i_newTrainingBoostLaboratoryCost = GetIntValue("NEW_TRAINING_BOOST_LABORATORY_COST");
			i_personalBreakLimitSeconds = GetIntValue("PERSONAL_BREAK_LIMIT_SECONDS");
			i_allianceTroopRequestCooldown = GetIntValue("ALLIANCE_TROOP_REQUEST_COOLDOWN");
			i_pauseBoostsThresholdSeconds = GetIntValue("PAUSE_BOOSTS_THRESHOLD_SECONDS");
			i_thUpgradeStarBonusBoostMultiplier = GetIntValue("TH_UPGRADE_STAR_BONUS_BOOST_MULTIPLIER");
			i_minTownHallLevelForTraderGemOffers = GetIntValue("MIN_TH_LEVEL_FOR_TRADER_GEM_OFERS");
			i_minTownHallLevelForTrader = GetIntValue("MIN_TH_LEVEL_FOR_TRADER");
			i_minBuildingsForValidLegendLayout = GetIntValue("MIN_BUILDINGS_FOR_VALID_LEGEND_LAYOUT");
			i_shoveledObstacleMaxCount = GetIntValue("SHOVELED_OBSTACLE_MAX_COUNT");
			i_nameChangeCooldownSeconds = 3600 * GetIntValue("NAME_CHANGE_COOLDOWN_HOURS");
			ai_nameChangeGemCost = GetIntArray("NAME_CHANGE_GEM_COST");
			i_townHallUpgradeEasyAttackCount = GetIntValue("TH_UPGRADE_EASY_ATTACK_COUNT");
			i_supportCreatorValidSeconds = 86400 * GetIntValue("SUPPORT_CREATOR_VALID_DAYS");
			i_clanTagCount = GetIntValue("CLAN_TAG_COUNT");
			i_recruitRecommenderOptInSeconds = 3600 * GetIntValue("RECRUIT_RECOMMENDER_OPT_IN_HOURS");
			i_arrangeWarCooldown = GetIntValue("ARRANGE_WAR_COOLDOWN");
			i_clanMailCooldown = GetIntValue("CLAN_MAIL_COOLDOWN");
			i_replayShareCooldown = GetIntValue("REPLAY_SHARE_COOLDOWN");
			i_elderKickCooldown = GetIntValue("ELDER_KICK_COOLDOWN");
			i_challengeCooldown = GetIntValue("CHALLENGE_COOLDOWN");
			i_enablePresetsTownHallLevel = GetIntValue("ENABLE_PRESETS_TH_LEVEL") - 1;
			i_maxAllianceFeedbackMessageLength = GetIntValue("MAX_ALLIANCE_FEEDBACK_MESSAGE_LENGTH");
			i_maxAllianceMailLength = GetIntValue("MAX_ALLIANCE_MAIL_LENGTH");
			i_maxMessageLength = GetIntValue("MAX_MESSAGE_LENGTH");
			i_tallGrassRespawnSecs = GetIntValue("TALLGRASS_RESPAWN_SECONDS");
			i_enableNameChangeTownHallLevel = GetIntValue("ENABLE_NAME_CHANGE_TH_LEVEL") - 1;
			i_village2FirstVictoryTrophies = GetIntValue("VILLAGE2_FIRST_VICTORY_TROPHIES");
			i_village2FirstVictoryGold = GetIntValue("VILLAGE2_FIRST_VICTORY_GOLD");
			i_village2FirstVictoryElixir = GetIntValue("VILLAGE2_FIRST_VICTORY_ELIXIR");
			i_duelLootLimitFreeSpeedUps = GetIntValue("DUEL_LOOT_LIMIT_FREE_SPEEDUPS");
			i_newbieProtectionLevel = GetIntValue("NEWBIE_PROTECTION_LEVEL");
			i_allianceLevelCapitalUnlocks = GetIntValue("ALLIANCE_LEVEL_CAPITAL_UNLOCKS");
			i_minTownHallLevelForCapital = GetIntValue("MIN_TH_LEVEL_FOR_CAPITAL");
			i_maxMedals = GetIntValue("MAX_MEDALS");
			i_progressTrackEventTokenMaxAmount = GetIntValue("PROGRESS_TRACK_EVENT_TOKEN_MAX_AMOUNT");
			i_progressTrackEventResourceMaxAmount = GetIntValue("PROGRESS_TRACK_EVENT_RESOURCE_MAX_AMOUNT");
			i_darkElixirToElixirValueMultiplier = GetIntValue("DARK_ELIXIR_TO_ELIXIR_VALUE_MULTIPLIER");
			i_medalGemConversionPct = GetIntValue("MEDAL_GEM_CONVERSION_PCT");
			i_maxCapitalReward = GetIntValue("MAX_CAPITAL_REWARD");
			i_defensiveCapitalRewardDenominator = GetIntValue("DEFENSIVE_CAPITAL_REWARD_DENOMINATOR");
			i_oldCapitalScoreWeightPercentage = GetIntValue("OLD_CAPITAL_SCORE_WEIGHT_PERCENTAGE");
			i_maxCapitalOffensiveRewardPerAttack = GetIntValue("MAX_CAPITAL_OFFENSIVE_REWARD_PER_ATTACK");
			i_maxCapitalAverageLootPerAttack = GetIntValue("MAX_CAPITAL_AVERAGE_LOOT_PER_ATTACK");
			i_capitalAttackBonusMultiplier = GetIntValue("CAPITAL_ATTACK_BONUS_MULTIPLIER");
			b_capitalAttackBonusScaleByRemainingHitpoints = GetBoolValue("CAPITAL_ATTACK_BONUS_SCALE_BY_REMAINING_HITPOINTS");
			i_capitalRewardGemConversionPct = GetIntValue("CAPITAL_REWARD_GEM_CONVERSION_PCT");
			b_useSiegeInPresets = GetBoolValue("USE_SIEGE_IN_PRESETS");
			b_cleanUpPresetArmiesFromCalendarUnits = GetBoolValue("CLEAN_UP_PRESET_ARMIES_FROM_CALENDAR_UNITS");
			b_cleanUpCalendarUnits = GetBoolValue("CLEAN_UP_CALENDAR_UNITS");
			b_cleanUpAllianceUnits = GetBoolValue("CLEAN_UP_ALLIANCE_UNITS");
			i_maxActiveSuperLicences = GetIntValue("MAX_ACTIVE_SUPER_LICENCES");
			i_minTownHallLevelForSuperLicences = GetIntValue("MIN_TH_LEVEL_FOR_SUPER_LICENCES");
			i_villagersCooldownTime = GetIntValue("VILLAGERS_COOLDOWN_TIME");
			b_npcChallengeTestEnabled = GetBoolValue("NPC_CHALLENGE_TEST_ENABLED");
			b_useStarBonus = GetBoolValue("USE_STAR_BONUS");
			i_maxTroopDonationCount = GetIntValue("MAX_TROOP_DONATION_COUNT");
			i_maxSpellDonationCount = GetIntValue("MAX_SPELL_DONATION_COUNT");
			i_maxSiegeDonationCount = GetIntValue("MAX_SIEGE_DONATION_COUNT");
			// LogicGlobals::createReferencesCustom (0x100A39044). The duration tables are in minutes.
			i_allianceWarNumAttacks = GetIntValue("ALLIANCE_WAR_NUM_ATTACKS");
			i_allianceWarPreparationDuration = GetIntValue("ALLIANCE_WAR_PREPARATION_DURATION");
			i_allianceWarAttackDuration = GetIntValue("ALLIANCE_WAR_ATTACK_DURATION");
			i_allianceWarAttackWinExpMultiplier = GetIntValue("ALLIANCE_WAR_ATTACK_WIN_EXP_MULTIPLIER");
			i_allianceWarLootBonusPercentWin = GetIntValue("ALLIANCE_WAR_LOOT_BONUS_PERCENT_WIN");
			i_allianceWarLootBonusPercentLose = GetIntValue("ALLIANCE_WAR_LOOT_BONUS_PERCENT_LOSE");
			i_allianceWarLootBonusPercentDraw = GetIntValue("ALLIANCE_WAR_LOOT_BONUS_PERCENT_DRAW");
			ai_allianceWarStarsBonusPercent = GetIntArray("ALLIANCE_WAR_STARS_BONUS_PERCENT");
			ai_allianceWarStarsBonusExp = GetIntArray("ALLIANCE_WAR_STARS_BONUS_EXP");
			i_allianceWarWinBonusExp = GetIntValue("ALLIANCE_WAR_WIN_BONUS_EXP");
			b_allowWarPracticeAttacks = GetBoolValue("ALLOW_WAR_PRACTICE_ATTACKS");
			i_warTieBreakingMode = GetIntValue("WAR_TIE_BREAKING_MODE");
			b_warExpAvailable = GetBoolValue("WAR_EXP_AVAILABLE");
			b_warBasesLockedDuringPreparation = GetBoolValue("WAR_BASES_LOCKED_DURING_PREPARATION");
			b_endWarIfNoAttacksLeft = GetBoolValue("END_WAR_IF_NO_ATTACKS_LEFT");
			b_publishWarLogByDefault = GetBoolValue("PUBLISH_WAR_LOG_BY_DEFAULT");
			b_fixWarPrepBuildingVisibility = GetBoolValue("FIX_WAR_PREP_BUILDING_VISIBILITY");
			b_useArrangedWars = GetBoolValue("USE_ARRANGED_WARS");
			i_arrangedWarItemsFirstXItemsNotInProduction = GetIntValue("ARRANGED_WAR_ITEMS_FIRST_X_ITEMS_NOT_IN_PRODUCTION");
			ai_arrangedWarDurationsMinutes = GetIntArray("ARRANGED_WAR_DURATIONS_MINUTES");
			ai_arrangedWarPreparationDurationsMinutes = GetIntArray("ARRANGED_WAR_PREPARATION_DURATIONS_MINUTES");
			b_useAllianceWarsXpByStrength = GetBoolValue("USE_ALLIANCE_WARS_XP_BY_STRENGTH");
			i_maxFriendlyWarOpenChallengesAtSameTime = GetIntValue("MAX_FRIENDLY_WAR_OPEN_CHALLENGES_AT_SAME_TIME");
			i_maxWarCallsForPlayer = GetIntValue("MAX_WAR_CALLS_FOR_PLAYER");
			i_maxWarCallsForTarget = GetIntValue("MAX_WAR_CALLS_FOR_TARGET");
			b_enableWarDonationXp = GetBoolValue("ENABLE_WAR_DONATION_XP");

			if (ai_arrangedWarDurationsMinutes.Length == 0)
				Debugger.Warning("ARRANGED_WAR_DURATIONS_MINUTES is not defined in Globals.csv");
			if (i_arrangedWarItemsFirstXItemsNotInProduction >= ai_arrangedWarDurationsMinutes.Length)
				Debugger.Warning("ARRANGED_WAR_DURATIONS_MINUTES smaller than ARRANGED_WAR_ITEMS_FIRST_X_ITEMS_NOT_IN_PRODUCTION in Globals.csv");
			if (i_arrangedWarItemsFirstXItemsNotInProduction >= ai_arrangedWarPreparationDurationsMinutes.Length)
				Debugger.Warning("ARRANGED_WAR_PREPARATION_DURATIONS_MINUTES smaller than ARRANGED_WAR_ITEMS_FIRST_X_ITEMS_NOT_IN_PRODUCTION in Globals.csv");
			if (ai_arrangedWarPreparationDurationsMinutes.Length == 0)
				Debugger.Warning("ARRANGED_WAR_PREPARATION_DURATIONS_MINUTES is not defined in Globals.csv");

			i_darkSpellDonationXP = GetIntValue("DARK_SPELL_DONATION_XP");
			i_starBonusCooldownMinutes = GetIntValue("STAR_BONUS_COOLDOWN_MINUTES");
			i_clanCastleRadius = GetIntValue("CLAN_CASTLE_RADIUS") << 9;
			i_clanDefenderSearchRadius = GetIntValue("CASTLE_DEFENDER_SEARCH_RADIUS");
			i_bunkerSearchTime = GetIntValue("BUNKER_SEARCH_TIME");
			i_airWardenTargetedEffectOffset = (GetIntValue("AIR_WARDEN_TARGETED_EFFECT_OFFSET") << 9) / 100;
			i_maxSpawnDistance = (GetIntValue("MAX_SPAWN_DISTANCE") << 9) / 100;
			i_maxSpawnDistanceCapital = (GetIntValue("MAX_SPAWN_DISTANCE_CAPITAL") << 9) / 100;
			i_tornadoSiegeForceTier = GetIntValue("TORNADO_SIEGE_FORCE_TIER");
			b_applyActiveSpellsForDeployedTroops = GetBoolValue("APPLY_ACTIVE_SPELLS_FOR_DEPLOYED_TROOPS");
			i_forceNewTargetJumpMaxNoise = GetIntValue("FORCE_NEW_TARGET_JUMP_MAX_NOISE");
			i_reviveMaxHitpoints = GetIntValue("REVIVE_MAX_HITPOINTS");
			i_petSpawnDelay = GetIntValue("PET_SPAWN_DELAY");
			i_newbieShieldHours = GetIntValue("NEWBIE_SHIELD_HOURS");
			i_lootCartReengagementMinSecs = 60 * GetIntValue("LOOT_CART_REENGAGEMENT_MINUTES_MIN");
			i_lootCartReengagementMaxSecs = 60 * GetIntValue("LOOT_CART_REENGAGEMENT_MINUTES_MAX");
			i_battlePassMinTownHall = GetIntValue("BATTLE_PASS_MIN_TOWN_HALL");
			i_progressTrackEventEndNotificationPeriodHours = GetIntValue("PROGRESS_TRACK_EVENT_END_NOTIFICATION_PERIOD_HOURS");
			i_progressTrackEventTokenGoldConversionMultiplier = GetIntValue("PROGRESS_TRACK_EVENT_TOKEN_GOLD_CONVERSION_MULTIPLIER");
			i_clanGamesMinTownHall = GetIntValue("CLAN_GAMES_MIN_TOWN_HALL");
			i_clanGamesTrashCooldownSkipCostPercentage = GetIntValue("CLAN_GAMES_TRASH_COOLDOWN_SKIP_COST_PCT");
			i_clanGamesMaxTrashCooldown = GetIntValue("CLAN_GAMES_MAX_TRASH_COOLDOWN");
			i_clanGamesTrashCooldownIncrement = GetIntValue("CLAN_GAMES_TRASH_COOLDOWN_INCREMENT");
			i_clanGamesInitialTrashCooldown = GetIntValue("CLAN_GAMES_INITIAL_TRASH_COOLDOWN");
			i_clanGamesTimeBeforeEndLastTask = GetIntValue("CLAN_GAMES_TIME_BEFORE_END_LAST_TASK");
			i_clanGamesDelayAfterEndForScore = GetIntValue("CLAN_GAMES_DELAY_AFTER_END_FOR_SCORE");
			b_clanGamesAutoExpireRewardsOnTimeLimit = GetBoolValue("CLAN_GAMES_AUTO_EXPIRE_REWARDS_ON_TIME_LIMIT");
			b_clanGamesAutoExpireRewardsOnNewGames = GetBoolValue("CLAN_GAMES_AUTO_EXPIRE_REWARDS_ON_NEW_GAMES");
			i_clanGamesMaxTimeAfterEventForRewards = GetIntValue("CLAN_GAMES_MAX_TIME_AFTER_EVENT_FOR_REWARDS");
			i_battlePassTierSkipCost = GetIntValue("BATTLE_PASS_TIER_SKIP_COST");
			i_battlePassStartingSeasonBankSize = GetIntValue("BATTLE_PASS_STARTING_SEASON_BANK_SIZE");
			i_battlePassStartingBuilderSeasonBankSize = GetIntValue("BATTLE_PASS_STARTING_BUILDER_SEASON_BANK_SIZE");
			i_battlePassRepurchaseRewardMaxDaysAfterLast = GetIntValue("BATTLE_PASS_REPURCHASE_REWARD_MAX_DAYS_AFTER_LAST");
			i_battlePassRepurchaseRewardExtraPoints = GetIntValue("BATTLE_PASS_REPURCHASE_REWARD_EXTRA_POINTS");
			b_battlePassAutoProgressImpossibleTasks = GetBoolValue("BATTLE_PASS_AUTO_PROGRESS_IMPOSSIBLE_TASKS");
			i_battlePassResourceRewardAltGems = GetIntValue("BATTLE_PASS_RESOURCE_REWARD_ALT_GEMS");
			i_battlePassStartBonusMinDaysLeft = GetIntValue("BP_START_BONUS_MIN_DAYS_LEFT");
			i_battlePassStartBonusMaxDaysLeft = GetIntValue("BP_START_BONUS_MAX_DAYS_LEFT");
			i_battlePassStartBonusMinPercentage = GetIntValue("BP_START_BONUS_MIN_PERCENTAGE");
			i_battlePassStartBonusMaxPercentage = GetIntValue("BP_START_BONUS_MAX_PERCENTAGE");
			i_minAbsenceTriggerReengagementSeconds = 86400 * GetIntValue("MIN_ABSENCE_TRIGGER_REENGAGEMENT_DAYS");
			i_maxAbsenceReengagementScalingSeconds = 86400 * GetIntValue("MAX_ABSENCE_REENGAGEMENT_SCALING_DAYS");
			i_minTimeTriggerReengagementSeconds = 86400 * GetIntValue("MIN_TIME_TRIGGER_REENGAGEMENT_DAYS");
			i_minReengagementScaling = GetIntValue("MIN_REENGAGEMENT_SCALING");
			i_minReengagementTownHall = GetIntValue("MIN_REENGAGEMENT_TOWN_HALL");
			i_reengagementTrainingBoostSeconds = 3600 * GetIntValue("REENGAGEMENT_TRAINING_BOOST_HOURS");
			i_reengagementStarBonusBoostSeconds = 86400 * GetIntValue("REENGAGEMENT_STAR_BONUS_BOOST_DAYS");
			i_reengagementVillageGuardSeconds = 3600 * GetIntValue("REENGAGEMENT_VILLAGE_GUARD_HOURS");
			i_reengagementTrophyDecayPercentage = GetIntValue("REENGAGEMENT_TROPHY_DECAY_PERCENTAGE");
			i_reengagementPvpVeryEasyAttackCount = GetIntValue("REENGAGEMENT_PVP_VERY_EASY_ATTACK_COUNT");
			i_reengagementPvpEasyAttackCount = GetIntValue("REENGAGEMENT_PVP_EASY_ATTACK_COUNT");
			i_reengagementReinforcementCountdown = GetIntValue("REENGAGEMENT_REINFORCEMENT_COUNTDOWN");
			i_reengagementReinforcementMaxHousingFilled = GetIntValue("REENGAGEMENT_REINFORCEMENT_MAX_HOUSING_FILLED");
			i_autoReturnMainVillageSeconds = 86400 * GetIntValue("AUTO_RETURN_MAIN_VILLAGE_DAYS");
			b_useReengagementEvent = GetBoolValue("USE_REENGAGEMENT_EVENT");
			b_useFallbackReengagement = GetBoolValue("USE_FALLBACK_REENGAGEMENT");
			b_revokeAllowNegativeResources = GetBoolValue("REVOKE_ALLOW_NEGATIVE_RESOURCES");
			b_revokeAllowNegativeBoosters = GetBoolValue("REVOKE_ALLOW_NEGATIVE_BOOSTERS");
			b_eventRewardOverflowAllowed = GetBoolValue("EVENT_REWARD_OVERFLOW_ALLOWED");
			b_canMemberEditWarToolsNotes = GetBoolValue("CAN_MEMBER_EDIT_WAR_TOOLS_NOTES");
			b_canElderEditWarToolsNotes = GetBoolValue("CAN_ELDER_EDIT_WAR_TOOLS_NOTES");
			b_useWarTools = GetBoolValue("USE_WAR_TOOLS");
			b_enableTrader = GetBoolValue("ENABLE_TRADER");
			b_supportCreatorEnabled = GetBoolValue("SUPPORT_CREATOR_ENABLED");
			b_enableChatTagging = GetBoolValue("ENABLE_CHAT_TAGGING");
			i_warMaxExcludeMembers = GetIntValue("WAR_MAX_EXCLUDE_MEMBERS");
			i_shieldTriggerPercentageHousingSpace = GetIntValue("SHIELD_TRIGGER_PERCENTAGE_HOUSING_SPACE");
			i_defaultDefenseVillageGuard = GetIntValue("DEFAULT_DEFENSE_VILLAGE_GUARD");
			i_minerTargetRandPercentage = GetIntValue("MINER_TARGET_RAND_P");
			i_minerSpeedRandPercentage = GetIntValue("MINER_SPEED_RAND_P");
			i_minerHideTime = GetIntValue("MINER_HIDE_TIME");
			i_minerHideTimeRandom = GetIntValue("MINER_HIDE_TIME_RANDOM");

			if (i_minerHideTimeRandom <= 0)
			{
				i_minerHideTimeRandom = 1;
			}

			i_townHallLootPercentage = GetIntValue("TOWN_HALL_LOOT_PERCENTAGE");
			i_charVsCharRandomDistanceLimit = (GetIntValue("CHAR_VS_CHAR_RANDOM_DIST_LIMIT") << 9) / 100;
			i_charVsCharRadiusForAttacker = GetIntValue("CHAR_VS_CHAR_RADIUS_FOR_ATTACKER") << 9;
			i_hiddenBuildingAppearDestructionPercentage = GetIntValue("HIDDEN_BUILDING_APPEAR_DESTRUCTION_PERCENTAGE");
			i_heroRageMultiplier = GetIntValue("HERO_RAGE_MULTIPLIER");
			i_heroRageSpeedMultiplier = GetIntValue("HERO_RAGE_SPEED_MULTIPLIER");
			i_wallCostBase = GetIntValue("WALL_COST_BASE");

			if (i_wallCostBase > 1500)
			{
				Debugger.Warning("WALL_COST_BASE is too big");
				i_wallCostBase = 1500;
			}
			else if (i_wallCostBase < 100)
			{
				i_wallCostBase = 100;
			}

			if (i_bunkerSearchTime < 100)
			{
				Debugger.Warning("m_bunkerSearchTime too small");
			}

			if (i_townHallLootPercentage != -1 && i_townHallLootPercentage > 100)
			{
				Debugger.Error("globals.csv: Invalid loot percentage!");
			}

			i_clockTowerBoostMultiplier = GetIntValue("CLOCK_TOWER_BOOST_MULTIPLIER");
			i_resourceProductionBoostMultiplier = GetIntValue("RESOURCE_PRODUCTION_BOOST_MULTIPLIER");
			i_spellTrainingCostMultiplier = GetIntValue("SPELL_TRAINING_COST_MULTIPLIER");
			i_spellSpeedUpCostMultiplier = GetIntValue("SPELL_SPEED_UP_COST_MULTIPLIER");
			i_heroHealthSpeedUpCostMultipler = GetIntValue("HERO_HEALTH_SPEED_UP_COST_MULTIPLIER");
			i_troopRequestSpeedUpCostMultiplier = GetIntValue("TROOP_REQUEST_SPEED_UP_COST_MULTIPLIER");
			i_troopTrainingCostMultiplier = GetIntValue("TROOP_TRAINING_COST_MULTIPLIER");
			i_speedUpBoostCooldownCostMultiplier = GetIntValue("SPEEDUP_BOOST_COOLDOWN_COST_MULTIPLIER");
			i_clockTowerSpeedUpMultiplier = GetIntValue("CLOCK_TOWER_SPEEDUP_MULTIPLIER");
			i_barracksBoostMultiplier = GetIntValue("BARRACKS_BOOST_MULTIPLIER");
			i_barracksBoostNewMultiplier = GetIntValue("BARRACKS_BOOST_MULTIPLIER_NEW");
			i_spellFactoryBoostNewMultiplier = GetIntValue("SPELL_FACTORY_BOOST_MULTIPLIER_NEW");
			i_spellFactoryBoostMultiplier = GetIntValue("SPELL_FACTORY_BOOST_MULTIPLIER");
			i_heroRestBoostMultiplier = GetIntValue("HERO_REST_BOOST_MULTIPLIER");
			i_buildCancelMultiplier = GetIntValue("BUILD_CANCEL_MULTIPLIER");
			i_heroUpgradeCancelMultiplier = GetIntValue("HERO_UPGRADE_CANCEL_MULTIPLIER");
			i_spellHousingCostMultiplier = GetIntValue("SPELL_HOUSING_COST_MULTIPLIER");
			i_unitHousingCostMultiplier = GetIntValue("UNIT_HOUSING_COST_MULTIPLIER");
			i_heroHousingCostMultiplier = GetIntValue("HERO_HOUSING_COST_MULTIPLIER");
			i_allianceUnitHousingCostMultiplier = GetIntValue("ALLIANCE_UNIT_HOUSING_COST_MULTIPLIER");
			i_petHousingCostMultiplier = GetIntValue("PET_HOUSING_COST_MULTIPLIER");
			i_unitHousingCostMultiplierForTotal = GetIntValue("UNIT_HOUSING_COST_MULTIPLIER_FOR_TOTAL");
			i_spellHousingCostMultiplierForTotal = GetIntValue("SPELL_HOUSING_COST_MULTIPLIER_FOR_TOTAL");
			i_heroHousingCostMultiplierForTotal = GetIntValue("HERO_HOUSING_COST_MULTIPLIER_FOR_TOTAL");
			i_allianceUnitHousingCostMultiplierForTotal = GetIntValue("ALLIANCE_UNIT_HOUSING_COST_MULTIPLIER_FOR_TOTAL");
			i_bookmarksMaxAlliances = GetIntValue("BOOKMARKS_MAX_ALLIANCES");
			i_layoutSlot2THLevel = GetIntValue("LAYOUT_SLOT_2_TH_LEVEL") - 1;
			i_layoutSlot3THLevel = GetIntValue("LAYOUT_SLOT_3_TH_LEVEL") - 1;
			i_layoutSlot2THLevelVillage2 = GetIntValue("LAYOUT_SLOT_2_TH_LEVEL_VILLAGE2") - 1;
			i_layoutSlot3THLevelVillage2 = GetIntValue("LAYOUT_SLOT_3_TH_LEVEL_VILLAGE2") - 1;
			i_scoreMultiplierOnAttackLose = GetIntValue("SCORE_MULTIPLIER_ON_ATTACK_LOSE");
			i_eloOffsetDampeningFactor = GetIntValue("ELO_OFFSET_DAMPENING_FACTOR");
			i_eloOffsetDampeningLimit = GetIntValue("ELO_OFFSET_DAMPENING_LIMIT");
			i_eloOffsetDampeningScoreLimit = GetIntValue("ELO_OFFSET_DAMPENING_SCORE_LIMIT");
			i_starBonusStarCount = GetIntValue("STAR_BONUS_STAR_COUNT");
			i_lootCartEnabledForTH = GetIntValue("LOOT_CART_ENABLED_FOR_TH");
			i_lootCartDefensePercentage = GetIntValue("LOOT_CART_DEFENSE_PERCENTAGE");
			i_warLootPercentage = GetIntValue("WAR_LOOT_PERCENTAGE");
			if ((uint)i_warLootPercentage > 100)
				Debugger.Error("globals.csv: Invalid war loot percentage!");

			i_blockedAttackPositionPenalty = GetIntValue("BLOCKED_ATTACK_POSITION_PENALTY");
			i_capitalBuildingNoDeployMargin = GetIntValue("CAPITAL_BUILDING_NO_DEPLOY_MARGIN");
			i_maybeBlockedAttackPositionPenalty = GetIntValue("MAYBE_BLOCKED_ATTACK_POSITION_PENALTY");
			i_temperatureMapVisionMultiplier = GetIntValue("TEMPERATURE_MAP_VISION_MULTIPLIER");
			i_temperatureMapVisionOffset = GetIntValue("TEMPERATURE_MAP_VISION_OFFSET");
			i_maxAttackPositionCircleRadius = GetIntValue("MAX_ATTACK_POSITION_CIRCLE_RADIUS");
			i_undergroundUnitGroundSpeedPercentage = GetIntValue("UNDERGROUND_UNIT_GROUND_SPEED_PERCENTAGE");
			i_targetListSize = GetIntValue("TARGET_LIST_SIZE");

			if (i_targetListSize <= 2)
			{
				Debugger.Error("TARGET_LIST_SIZE too small");
			}

			i_heroStopTime = GetIntValue("HERO_STOP_TIME");
			i_delayBetweenStages = GetIntValue("DELAY_BETWEEN_STAGES");
			i_armyReadyCapacityLeft = GetIntValue("ARMY_READY_CAPACITY_LEFT");
			i_minimumChangeForRealBattle = GetIntValue("MINIMUM_CHANGE_FOR_REAL_BATTLE");
			i_boosterHeroPotionAddLevels = GetIntValue("BOOSTER_HERO_POTION_ADD_LEVELS");
			b_useOldReload = GetBoolValue("USE_OLD_RELOAD");
			b_saveSpellState = GetBoolValue("SAVE_SPELL_STATE");
			b_useEffectForDefendingHeroIndicator = GetBoolValue("USE_EFFECT_FOR_DEFENDING_HERO_INDICATOR");
			b_liveReplayOnOwnBaseUnderAttack = GetBoolValue("LIVE_REPLAY_ON_OWN_BASE_UNDER_ATTACK");
			b_battlelogStoresClanCastleTroopsSeparately = GetBoolValue("BATTLELOG_STORES_CLAN_CASTLE_TROOPS_SEPARATELY");
			b_replayRemoveUntriggered = GetBoolValue("REPLAY_REMOVE_UNTRIGGERED");
			b_builderBaseSnapshotSaveHome = GetBoolValue("BUILDER_BASE_SNAPSHOT_SAVE_HOME");
			b_cleanUpBuilderBaseUnits = GetBoolValue("CLEAN_UP_BUILDER_BASE_UNITS");

			i_maxTargetListSize = GetIntValue("MAX_TARGET_LIST_SIZE");

			if (i_maxTargetListSize < i_targetListSize)
			{
				Debugger.Error("MAX_TARGET_LIST_SIZE too small");
			}

			i_extraTargetPathCostPenalty = GetIntValue("EXTRA_TARGET_PATH_COST_PENALTY") << 9;
			i_infernoDragonBeamCooldownTime = GetIntValue("INFERNO_DRAGON_BEAM_COOLDOWN_TIME");
			i_allowRepairAfterDamageTicks = GetIntValue("ALLOW_REPAIR_AFTER_DAMAGE_TICKS");
			i_forceNewTargetDefaultMaxNoise = GetIntValue("FORCE_NEW_TARGET_DEFAULT_MAX_NOISE");
			i_forceNewTargetTeslaMaxNoise = GetIntValue("FORCE_NEW_TARGET_TESLA_MAX_NOISE");
			i_cloneHealerWeightPercent = GetIntValue("CLONE_HEALER_WEIGHT_PERCENT");
			i_movementOverrideCooldownMS = GetIntValue("MOVEMENT_OVERRIDE_COOLDOWN_MS");
			b_constantHitBoxRadiusForFlyingUnits = GetBoolValue("CONSTANT_HIT_BOX_RADIUS_FOR_FLYING_UNITS");
			b_stickToTargetedBuildingWhenForcingRetarget = GetBoolValue("STICK_TO_TARGETED_BUILDING_WHEN_FORCING_RETARGET");
			b_wardenWaitsForGroupRetargeting = GetBoolValue("WARDEN_WAITS_FOR_GROUP_RETARGETING");

			i_wallBreakerSmartCountLimit = GetIntValue("WALL_BREAKER_SMART_CNT_LIMIT");
			i_wallBreakerSmartRadius = (GetIntValue("WALL_BREAKER_SMART_RADIUS") << 9) / 100;
			i_wallBreakerSmartRetargetLimit = GetIntValue("WALL_BREAKER_SMART_RETARGET_LIMIT");
			i_selectedWallTime = GetIntValue("SELECTED_WALL_TIME");
			i_allianceAlertRadius = (GetIntValue("ALLIANCE_ALERT_RADIUS") << 9) / 100;
			b_alertOnlyWhenCloseEnough = GetBoolValue("ALERT_ONLY_WHEN_CLOSE_ENOUGH");
			i_forgetTargetTime = GetIntValue("FORGET_TARGET_TIME");

			if (i_forgetTargetTime < 5000)
			{
				Debugger.Warning("FORGET_TARGET_TIME is too small");
				i_forgetTargetTime = 5000;
			}

			i_shrinkSpellDurationSeconds = GetIntValue("SHRINK_SPELL_DURATION_SECONDS");

			b_useTroopWalksOutFromTraining = GetBoolValue("USE_TROOP_WALKS_OUT_FROM_TRAINING");
			b_doMigrationFromOldTrainingToNew = GetBoolValue("DO_MIGRATION_FROM_OLD_TRAINING_TO_NEW");
			b_commandRateLimiterSupport = GetBoolValue("CRL_SUPPORT");
			b_useVillageObjects = GetBoolValue("USE_VILLAGE_OBJECTS");
			b_useVersusBattle = GetBoolValue("USE_VERSUS_BATTLE");
			b_dragInTraining = GetBoolValue("DRAG_IN_TRAINING");
			b_revertBrokenWarLayouts = GetBoolValue("REVERT_BROKEN_WAR_LAYOUTS");
			b_liveReplayEnabled = GetBoolValue("LIVE_REPLAY_ENABLED");
			b_removeRevengeWhenBattleIsLoaded = GetBoolValue("REMOVE_REVENGE_WHEN_BATTLE_IS_LOADED");
			b_completeConstructionOnlyHome = GetBoolValue("COMPLETE_CONSTRUCTIONS_ONLY_HOME");
			b_useNewSpeedUpCalculation = GetBoolValue("USE_NEW_SPEEDUP_CALCULATION");
			b_clampBuildingTimes = GetBoolValue("CLAMP_BUILDING_TIMES");
			b_clampUpgradesTimes = GetBoolValue("CLAMP_UPGRADE_TIMES");
			b_clampAvatarTimersToMax = GetBoolValue("CLAMP_AVATAR_TIMERS_TO_MAX");
			b_stopBoostPauseWhenBoostTimeZeroOnLoad = GetBoolValue("STOP_BOOST_PAUSE_WHEN_BOOST_TIME_ZERO_ON_LOAD");
			b_fixClanPortalBattleNotEnding = GetBoolValue("FIX_CLAN_PORTAL_BATTLE_NOT_ENDING");
			b_fixMergeOldBarrackBoostPausing = GetBoolValue("FIX_MERGE_OLD_BARRACK_BOOST_PAUSING");
			b_saveVillageObjects = GetBoolValue("SAVE_VILLAGE_OBJECTS");
			b_workerForZeroBuildingTime = GetBoolValue("WORKER_FOR_ZERO_BUILD_TIME");
			b_requireAllBuildingsPlacedForTownHallUpgrade = GetBoolValue("REQUIRE_ALL_BUILDINGS_PLACED_FOR_TOWN_HALL_UPGRADE");
			b_adjustEndSubtickUseCurrentTime = GetBoolValue("ADJUST_END_SUBTICK_USE_CURRENT_TIME");
			b_collectAllResourcesAtOnce = GetBoolValue("COLLECT_ALL_RESOURCES_AT_ONCE");
			b_useSwapBuildings = GetBoolValue("USE_SWAP_BUILDINGS");
			b_treasurySizeBasedOnTawnHall = GetBoolValue("TREASURY_SIZE_BASED_ON_TH");
			b_startInLastUsedVillage = GetBoolValue("START_IN_LAST_USED_VILLAGE");
			b_validateTroopUpgradeLevels = GetBoolValue("VALIDATE_TROOP_UPGRADE_LEVELS");
			b_allowCancelBuildingConstruction = GetBoolValue("ALLOW_CANCEL_BUILDING_CONSTRUCTION");
			b_enableTroopDeletion = GetBoolValue("ENABLE_TROOP_DELETION");
			b_enablePresets = GetBoolValue("ENABLE_PRESETS");
			b_useTownHallLootPenaltyInWar = GetBoolValue("USE_TOWNHALL_LOOT_PENALTY_IN_WAR");
			b_enableNameChange = GetBoolValue("ENABLE_NAME_CHANGE");
			b_enableQuickDonate = GetBoolValue("ENABLE_QUICK_DONATE");
			b_enableQuickDonateWar = GetBoolValue("ENABLE_QUICK_DONATE_WAR");
			b_allowClanCastleDeployOnObstacles = GetBoolValue("ALLOW_CLANCASTLE_DEPLOY_ON_OBSTACLES");
			b_boosterMaxOutHeroes = GetBoolValue("BOOSTER_MAX_OUT_HEROES");
			b_siegeMachineUseDoubleTapDeployFix = GetBoolValue("SIEGE_MACHINE_USE_DOUBLE_TAP_DEPLOY_FIX");
			b_useDeployStep3StarsWarningPopup = GetBoolValue("USE_DEPLOY_STEP_3STARS_WARNING_POPUP");
			b_skeletonOpenClanCastle = GetBoolValue("SKELETON_OPEN_CC");
			b_useTroopRequestSpeedUp = GetBoolValue("USE_TROOP_REQUEST_SPEED_UP");
			i_elixirDonationPerGemMultiplier = GetIntValue("ELIXIR_DONATION_PER_GEM_MULTIPLIER");
			i_darkElixirDonationPerGemMultiplier = GetIntValue("DARK_ELIXIR_DONATION_PER_GEM_MULTIPLIER");
			b_enableRequiredTroopRequest = GetBoolValue("ENABLE_REQUIRED_TROOP_REQUEST");
			b_eloOffsetDampeningEnabled = GetBoolValue("ELO_OFFSET_DAMPENING_ENABLED");
			b_enableLeagues = GetBoolValue("ENABLE_LEAGUES");
			b_revengeGiveLeagueBonus = GetBoolValue("REVENGE_GIVE_LEAGUE_BONUS");
			b_revengeGiveStarBonus = GetBoolValue("REVENGE_GIVE_STAR_BONUS");
			b_allowStarsOverflowInStarBonus = GetBoolValue("ALLOW_STARS_OVERFLOW_IN_STAR_BONUS");
			b_readyForWarAttackCheck = GetBoolValue("READY_FOR_WAR_ATTACK_CHECK");
			b_useMoreAccurateLootCap = GetBoolValue("USE_MORE_ACCURATE_LOOT_CAP");
			b_showNpcLootInStorages = GetBoolValue("SHOW_NPC_LOOT_IN_STORAGES");
			b_showLegendLootInStorages = GetBoolValue("SHOW_LEGEND_LOOT_IN_STORAGES");
			b_useGoblinPracticeStarBugWorkaround = GetBoolValue("USE_GOBLIN_PRACTICE_STAR_BUG_WORKAROUND");
			b_enableDefendingAllianceTroopJump = GetBoolValue("ENABLE_DEFENDING_ALLIANCE_TROOP_JUMP");
			b_useWallWeightsForJumpSpell = GetBoolValue("USE_WALL_WEIGHTS_FOR_JUMP_SPELL");
			b_jumpWhenHitJumpable = GetBoolValue("JUMP_WHEN_HIT_JUMPABLE");
			b_slideAlongObstacles = GetBoolValue("SLIDE_ALONG_OBSTACLES");
			b_siegeMachineSelfDestructOnReachingTarget = GetBoolValue("SIEGE_MACHINE_SELF_DESTRUCT_ON_REACHING_TARGET");
			b_pruneAttackPositionEvaluationPaths = GetBoolValue("PRUNE_ATTACK_POSITION_EVALUATION_PATHS");
			b_pruneMovementPaths = GetBoolValue("PRUNE_MOVEMENT_PATHS");
			b_retargetWhenExitingJumpSpell = GetBoolValue("RETARGET_WHEN_EXITING_JUMP_SPELL");
			b_useHeatMapInAttackPositionSelection = GetBoolValue("USE_HEAT_MAP_IN_ATTACK_POSITION_SELECTION");
			b_useAccurateRoundingForMovement = GetBoolValue("USE_ACCURATE_ROUNDING_FOR_MOVEMENT");
			b_useMoreAttackPositionsOnArcs = GetBoolValue("USE_MORE_ATTACK_POSITIONS_ON_ARCS");
			b_useBlockedSegmentHandling = GetBoolValue("USE_BLOCKED_SEGMENT_HANDLING");
			b_guardPostNotFunctionalUnderUpgrade = GetBoolValue("GUARD_POST_NOT_FUNCTIONAL_UNDER_UGPRADE");
			b_repathDuringFly = GetBoolValue("REPATH_DURING_FLY");
			b_useAttackPosRandomOn1stTarget = GetBoolValue("USE_ATTACK_POS_RANDOM_ON_1ST_TARGET");
			b_valkyriePrefers4Buildings = GetBoolValue("VALKYRIE_PREFERS_4_BUILDINGS");
			b_tighterAttackPosition = GetBoolValue("TIGHTER_ATTACK_POSITION");
			b_allianceTroopsPatrol = GetBoolValue("ALLIANCE_TROOPS_PATROL");
			b_wallBreakerUseRooms = GetBoolValue("WALL_BREAKER_USE_ROOMS");
			b_rememberOriginalTarget = GetBoolValue("REMEMBER_ORIGINAL_TARGET");
			b_ignoreAllianceAlertForNonValidTargets = GetBoolValue("IGNORE_ALLIANCE_ALERT_FOR_NON_VALID_TARGETS");
			b_restartAttackTimerOnAreaDamageTurrets = GetBoolValue("RESTART_ATTACK_TIMER_ON_AREA_DAMAGE_TURRETS");
			b_clearAlertStateIfNoTargetFound = GetBoolValue("CLEAR_ALERT_STATE_IF_NO_TARGET_FOUND");
			b_morePreciseTargetSelection = GetBoolValue("MORE_PRECISE_TARGET_SELECTION");
			b_movingUnitsUseSimpleSelect = GetBoolValue("MOVING_UNITS_USE_SIMPLE_SELECT");
			b_useSmarterHealer = GetBoolValue("USE_SMARTER_HEALER");
			b_usePoisonAvoidance = GetBoolValue("USE_POISON_AVOIDANCE");
			b_removeUntriggeredTesla = GetBoolValue("REMOVE_UNTRIGGERED_TESLA");

			LogicGlobalData allianceCreateRes = GetGlobalData("ALLIANCE_CREATE_RESOURCE");
			m_allianceCreateResourceData = allianceCreateRes != null ? LogicDataTables.GetResourceByName(allianceCreateRes.GetTextValue(), null) : LogicDataTables.GetGoldData();
			LogicGlobalData v2StartUnit = GetGlobalData("VILLAGE2_START_UNIT");
			m_village2StartUnit = v2StartUnit != null ? LogicDataTables.GetCharacterByName(v2StartUnit.GetTextValue(), null) : null;

			ai_village2TroopHousingBuildCost = GetIntArray("TROOP_HOUSING_V2_COST");
			ai_village2TroopHousingBuildTimeSecs = GetIntArray("TROOP_HOUSING_V2_BUILD_TIME_SECONDS");
			ai_reinforcementCampCost = GetIntArray("REINFORCEMENT_CAMP_COST");
			ai_attackerScaledKFactors = GetIntArray("ATTACKER_SCALED_K_FACTORS");
			ai_defenderScaledKFactors = GetIntArray("DEFENDER_SCALED_K_FACTORS");
			i_unscaledKFactor = GetIntValue("UNSCALED_K_FACTOR");
			b_limitTrophiesOutsideLegends = GetBoolValue("LIMIT_TROPHIES_OUTSIDE_LEGENDS");
			b_enableAutomaticTraining = GetBoolValue("ENABLE_AUTOMATIC_TRAINING");
			ai_reinforcementCampBuildTimeSecs = GetIntArray("REINFORCEMENT_CAMP_BUILD_TIME_SECONDS");
			ai_lootMultiplierByTownHallDifference = GetIntArray("LOOT_MULTIPLIER_BY_TH_DIFF");
			ai_clockTowerBoostSecs = GetIntArray("CLOCK_TOWER_BOOST_MINS", 60);
			ai_layoutGemPrices = GetIntArray("LAYOUT_GEM_PRICES");
			ai_allianceScoreLimit = GetIntArray("ALLIANCE_SCORE_LIMIT");
			ai_shieldHours = GetIntArray("SHIELD_HOURS");
			ai_destructionToShield = GetIntArray("DESTRUCTION_TO_SHIELD");

			Debugger.DoAssert(ai_shieldHours.Length == ai_destructionToShield.Length, string.Empty);
			ai_attackShieldReduceHours = GetIntArray("ATTACK_SHIELD_REDUCE_HOURS");
			ai_healStackPercent = GetIntArray("HEAL_STACK_PERCENT");
			ai_seasonalDefenseStrengthWeights = GetIntArray("SEASONAL_DEFENSE_STRENGTH_WEIGHTS");

			LogicGlobalData leagueBonusPercentageObject = GetGlobalData("LEAGUE_BONUS_PERCENTAGES");

			if (leagueBonusPercentageObject != null)
			{
				ai_leagueBonusPercentages = new int[leagueBonusPercentageObject.GetNumberArraySize()];
				ai_leagueBonusAltPercentages = new int[leagueBonusPercentageObject.GetNumberArraySize()];

				for (int i = 0; i < ai_leagueBonusPercentages.Length; i++)
				{
					ai_leagueBonusPercentages[i] = leagueBonusPercentageObject.GetNumberArray(i);
					ai_leagueBonusAltPercentages[i] = leagueBonusPercentageObject.GetAltNumberArray(i);
				}
			}
			else
			{
				ai_leagueBonusPercentages = new int[0];
				ai_leagueBonusAltPercentages = new int[0];
			}

			ai_forgeSlotsRequiredTownHall = GetIntArray("FORGE_SLOTS_REQUIRED_TH");
			ai_capitalResourceCaps = GetIntArray("CAPITAL_RESOURCE_CAPS");
			ai_capitalRewardCaps = GetIntArray("CAPITAL_REWARD_CAPS");
			i_battlePassAutoForgeSlotDiscountPercentage = GetIntValue("BATTLE_PASS_AUTO_FORGE_SLOT_DISCOUNT_PERCENTAGE");
			m_heroSlotCountData = GetGlobalData("TAVERN_LEVEL_TO_HERO_SLOT_COUNT");
			b_heroDefenceAutoHeal = GetBoolValue("HERO_DEFENCE_AUTO_HEAL");
			b_retargetAfterDestroyingWall = GetBoolValue("RETARGET_AFTER_DESTROYING_WALL");
			b_useSmartSpringTraps = GetBoolValue("USE_SMART_SPRING_TRAPS");
		}

		private LogicGlobalData GetGlobalData(string name)
		{
			return LogicDataTables.GetGlobalByName(name, null);
		}

		private bool GetBoolValue(string name)
		{
			LogicGlobalData data = GetGlobalData(name);
			return data != null && data.GetBooleanValue();
		}

		private int GetIntValue(string name)
		{
			LogicGlobalData data = GetGlobalData(name);
			return data != null ? data.GetNumberValue() : 0;
		}

		private int[] GetIntArray(string name, int multiplier = 1)
		{
			LogicGlobalData data = GetGlobalData(name);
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
			return i_freeUnitHousingCapPercentage;
		}

		public int GetFreeHeroHealthCap()
		{
			return i_freeHeroHealthCap;
		}

		public int GetStartingDiamonds()
		{
			return i_startingDiamonds;
		}

		public int GetStartingGold()
		{
			return i_startingGold;
		}

		public int GetStartingElixir()
		{
			return i_startingElixir;
		}

		public int GetStartingGold2()
		{
			return i_startingGold2;
		}

		public int GetStartingElixir2()
		{
			return i_startingElixir2;
		}

		public int GetLiveReplayUpdateFrequencySecs()
		{
			return i_liveReplayFrequencySecs;
		}

		public int GetChallengeBaseSaveCooldown()
		{
			return i_challengeBaseSaveCooldown;
		}

		public int GetPauseBoostsThresholdSeconds()
		{
			return i_pauseBoostsThresholdSeconds;
		}

		public int GetThUpgradeStarBonusBoostMultiplier()
		{
			return i_thUpgradeStarBonusBoostMultiplier;
		}

		public int GetAllianceTroopRequestCooldown()
		{
			return i_allianceTroopRequestCooldown;
		}

		public int GetArrangeWarCooldown()
		{
			return i_arrangeWarCooldown;
		}

		public int GetClanMailCooldown()
		{
			return i_clanMailCooldown;
		}

		public int GetReplayShareCooldown()
		{
			return i_replayShareCooldown;
		}

		public int GetElderKickCooldown()
		{
			return i_elderKickCooldown;
		}

		public int GetAllianceCreateCost()
		{
			return i_allianceCreateCost;
		}

		public int GetClockTowerBoostMultiplier()
		{
			return i_clockTowerBoostMultiplier;
		}

		public int GetResourceProductionBoostMultiplier()
		{
			return i_resourceProductionBoostMultiplier;
		}

		public int GetBoosterDiamondDivider()
		{
			return i_boosterDiamondDivider;
		}

		public int GetUpgradingProductionBuildingSlowdownPercentage()
		{
			return i_upgradingProductionBuildingSlowdownPercentage;
		}

		public int GetMaxArmyBoosterCost()
		{
			return i_maxArmyBoosterCost;
		}

		public int GetMaxArmyBoosterSecs()
		{
			return i_maxArmyBoosterSecs;
		}

		public int GetBuildersBoosterSecs()
		{
			return i_buildersBoosterSecs;
		}

		public int GetBuildersBoosterSpeedUp()
		{
			return i_buildersBoosterSpeedUp;
		}

		/// <summary>The Town Hall level, counted from 0, that opens each slot of the forge.</summary>
		public int[] GetForgeSlotsRequiredTownHall()
		{
			return ai_forgeSlotsRequiredTownHall;
		}

		public int GetBattlePassAutoForgeSlotDiscountPercentage()
		{
			return i_battlePassAutoForgeSlotDiscountPercentage;
		}

		public int[] GetCapitalResourceCaps()
		{
			return ai_capitalResourceCaps;
		}

		public int[] GetCapitalRewardCaps()
		{
			return ai_capitalRewardCaps;
		}

		public int GetClockTowerBoosterSecs()
		{
			return i_clockTowerBoosterSecs;
		}

		public int GetHeroPotionBoosterSecs()
		{
			return i_heroPotionBoosterSecs;
		}

		public int GetLaboratoryBoosterSecs()
		{
			return i_laboratoryBoosterSecs;
		}

		public int GetLaboratoryBoosterSpeedUp()
		{
			return i_laboratoryBoosterSpeedUp;
		}

		public int GetPetShopBoosterSecs()
		{
			return i_petShopBoosterSecs;
		}

		public int GetPetShopBoosterSpeedUp()
		{
			return i_petShopBoosterSpeedUp;
		}

		public int GetResourceProductionBoostSecs()
		{
			return i_resourceProductionBoostSecs;
		}

		public int GetSpellFactoryBoostMultiplier()
		{
			return i_spellFactoryBoostMultiplier;
		}

		public int GetSpellFactoryBoostNewMultiplier()
		{
			return i_spellFactoryBoostNewMultiplier;
		}

		public int GetSpellFactoryBoostSecs()
		{
			return i_spellFactoryBoostSecs;
		}

		public int GetBarracksBoostNewMultiplier()
		{
			return i_barracksBoostNewMultiplier;
		}

		public int GetBarracksBoostMultiplier()
		{
			return i_barracksBoostMultiplier;
		}

		public int GetBuildCancelMultiplier()
		{
			return i_buildCancelMultiplier;
		}

		public int GetHeroUpgradeCancelMultiplier()
		{
			return i_heroUpgradeCancelMultiplier;
		}

		public int GetBarracksBoostSecs()
		{
			return i_barracksBoostSecs;
		}

		public int GetClockTowerBoostCooldownSecs()
		{
			return i_clockTowerBoostCooldownSecs;
		}

		public int GetHeroRestBoostSecs()
		{
			return i_heroRestBoostSecs;
		}

		public int GetClampLongTimeStampsToDays()
		{
			return i_clampLongTimeStampsToDays;
		}

		public int GetObstacleRespawnSecs()
		{
			return i_obstacleRespawnSecs;
		}

		public int GetBuilderBaseObstacleRespawnSecs()
		{
			return i_builderBaseObstacleRespawnSecs;
		}

		public int GetTallGrassRespawnSecs()
		{
			return i_tallGrassRespawnSecs;
		}

		public int GetObstacleMaxCount()
		{
			return i_obstacleMaxCount;
		}

		public int GetNewTrainingBoostBarracksCost()
		{
			return i_newTrainingBoostBarracksCost;
		}

		public int GetNewTrainingBoostLaboratoryCost()
		{
			return i_newTrainingBoostLaboratoryCost;
		}

		public int GetUnitHousingCostMultiplierForTotal()
		{
			return i_unitHousingCostMultiplierForTotal;
		}

		public int GetSpellHousingCostMultiplierForTotal()
		{
			return i_spellHousingCostMultiplierForTotal;
		}

		public int GetHeroHousingCostMultiplierForTotal()
		{
			return i_heroHousingCostMultiplierForTotal;
		}

		public int GetAllianceUnitHousingCostMultiplierForTotal()
		{
			return i_allianceUnitHousingCostMultiplierForTotal;
		}

		public int GetPersonalBreakLimitSeconds()
		{
			return i_personalBreakLimitSeconds;
		}

		public int GetNewbieProtectionLevel()
		{
			return i_newbieProtectionLevel;
		}

		public int GetAllianceLevelCapitalUnlocks()
		{
			return i_allianceLevelCapitalUnlocks;
		}

		public int GetMinTownHallLevelForCapital()
		{
			return i_minTownHallLevelForCapital;
		}

		public int GetDarkElixirToElixirValueMultiplier()
		{
			return i_darkElixirToElixirValueMultiplier;
		}

		public int GetProgressTrackEventTokenMaxAmount()
		{
			return i_progressTrackEventTokenMaxAmount;
		}

		public int GetProgressTrackEventResourceMaxAmount()
		{
			return i_progressTrackEventResourceMaxAmount;
		}

		public int GetMaxMedals()
		{
			return i_maxMedals;
		}

		public int GetDefensiveCapitalRewardDenominator()
		{
			return i_defensiveCapitalRewardDenominator;
		}

		public int GetOldCapitalScoreWeightPercentage()
		{
			return i_oldCapitalScoreWeightPercentage;
		}

		public int GetMaxCapitalOffensiveRewardPerAttack()
		{
			return i_maxCapitalOffensiveRewardPerAttack;
		}

		public int GetMaxCapitalAverageLootPerAttack()
		{
			return i_maxCapitalAverageLootPerAttack;
		}

		public int GetCapitalAttackBonusMultiplier()
		{
			return i_capitalAttackBonusMultiplier;
		}

		public bool GetCapitalAttackBonusScaleByRemainingHitpoints()
		{
			return b_capitalAttackBonusScaleByRemainingHitpoints;
		}

		public int GetMaxCapitalReward()
		{
			return i_maxCapitalReward;
		}

		public bool CleanUpPresetArmiesFromCalendarUnits()
		{
			return b_cleanUpPresetArmiesFromCalendarUnits;
		}

		public bool CleanUpCalendarUnits()
		{
			return b_cleanUpCalendarUnits;
		}

		public bool CleanUpAllianceUnits()
		{
			return b_cleanUpAllianceUnits;
		}

		public int GetMaxActiveSuperLicences()
		{
			return i_maxActiveSuperLicences;
		}

		public int GetMinTownHallLevelForSuperLicences()
		{
			return i_minTownHallLevelForSuperLicences;
		}

		public int GetVillagersCooldownTime()
		{
			return i_villagersCooldownTime;
		}

		public bool UseSiegeInPresets()
		{
			return b_useSiegeInPresets;
		}

		public bool IsNpcChallengeTestEnabled()
		{
			return b_npcChallengeTestEnabled;
		}

		public bool UseStarBonus()
		{
			return b_useStarBonus;
		}

		public int GetMedalsConvertedToGems(int count)
		{
			int percentage = i_medalGemConversionPct * count;

			return count > 0 && percentage > -100 && percentage < 100 ? 1 : percentage / 100;
		}

		public int GetCapitalRewardConvertedToGems(int count)
		{
			int percentage = i_capitalRewardGemConversionPct * count;

			return count > 0 && percentage > -100 && percentage < 100 ? 1 : percentage / 100;
		}

		public int GetMaxTroopDonationCount()
		{
			return i_maxTroopDonationCount;
		}

		public int GetMaxSpellDonationCount()
		{
			return i_maxSpellDonationCount;
		}

		public int GetMaxSiegeDonationCount()
		{
			return i_maxSiegeDonationCount;
		}

		public int GetAllianceWarPreparationDuration()
		{
			return i_allianceWarPreparationDuration;
		}

		public int GetAllianceWarAttackDuration()
		{
			return i_allianceWarAttackDuration;
		}

		public int GetAllianceWarAttackWinExpMultiplier()
		{
			return i_allianceWarAttackWinExpMultiplier;
		}

		public int GetAllianceWarLootBonusPercentWin()
		{
			return i_allianceWarLootBonusPercentWin;
		}

		public int GetAllianceWarLootBonusPercentLose()
		{
			return i_allianceWarLootBonusPercentLose;
		}

		public int GetAllianceWarLootBonusPercentDraw()
		{
			return i_allianceWarLootBonusPercentDraw;
		}

		public IReadOnlyList<int> GetAllianceWarStarsBonusPercent()
		{
			return ai_allianceWarStarsBonusPercent;
		}

		public IReadOnlyList<int> GetAllianceWarStarsBonusExp()
		{
			return ai_allianceWarStarsBonusExp;
		}

		public int GetAllianceWarWinBonusExp()
		{
			return i_allianceWarWinBonusExp;
		}

		public bool GetAllowWarPracticeAttacks()
		{
			return b_allowWarPracticeAttacks;
		}

		public int GetWarTieBreakingMode()
		{
			return i_warTieBreakingMode;
		}

		public bool GetWarExpAvailable()
		{
			return b_warExpAvailable;
		}

		public bool GetWarBasesLockedDuringPreparation()
		{
			return b_warBasesLockedDuringPreparation;
		}

		public bool GetEndWarIfNoAttacksLeft()
		{
			return b_endWarIfNoAttacksLeft;
		}

		public bool GetPublishWarLogByDefault()
		{
			return b_publishWarLogByDefault;
		}

		public bool GetFixWarPrepBuildingVisibility()
		{
			return b_fixWarPrepBuildingVisibility;
		}

		public bool GetUseArrangedWars()
		{
			return b_useArrangedWars;
		}

		public int GetArrangedWarItemsFirstXItemsNotInProduction()
		{
			return i_arrangedWarItemsFirstXItemsNotInProduction;
		}

		public IReadOnlyList<int> GetArrangedWarDurationsMinutes()
		{
			return ai_arrangedWarDurationsMinutes;
		}

		public IReadOnlyList<int> GetArrangedWarPreparationDurationsMinutes()
		{
			return ai_arrangedWarPreparationDurationsMinutes;
		}

		public bool GetUseAllianceWarsXpByStrength()
		{
			return b_useAllianceWarsXpByStrength;
		}

		public int GetMaxFriendlyWarOpenChallengesAtSameTime()
		{
			return i_maxFriendlyWarOpenChallengesAtSameTime;
		}

		public int GetMaxWarCallsForPlayer()
		{
			return i_maxWarCallsForPlayer;
		}

		public int GetMaxWarCallsForTarget()
		{
			return i_maxWarCallsForTarget;
		}

		public bool GetEnableWarDonationXp()
		{
			return b_enableWarDonationXp;
		}

		public int GetAllianceWarNumAttacks()
		{
			return i_allianceWarNumAttacks;
		}

		public int GetDarkSpellDonationXP()
		{
			return i_darkSpellDonationXP;
		}

		public int GetStarBonusCooldownMinutes()
		{
			return i_starBonusCooldownMinutes;
		}

		public int GetChallengeCooldown()
		{
			return i_challengeCooldown;
		}

		public int GetNewbieShieldHours()
		{
			return i_newbieShieldHours;
		}

		public int GetLayoutTownHallLevelSlot2()
		{
			return i_layoutSlot2THLevel;
		}

		public int GetLayoutTownHallLevelSlot3()
		{
			return i_layoutSlot3THLevel;
		}

		public int GetLayoutTownHallLevelVillage2Slot2()
		{
			return i_layoutSlot2THLevelVillage2;
		}

		public int GetLayoutTownHallLevelVillage2Slot3()
		{
			return i_layoutSlot3THLevelVillage2;
		}

		public int GetScoreMultiplierOnAttackLose()
		{
			return i_scoreMultiplierOnAttackLose;
		}

		public int GetEloDampeningFactor()
		{
			return i_eloOffsetDampeningFactor;
		}

		public int GetEloDampeningLimit()
		{
			return i_eloOffsetDampeningLimit;
		}

		public int GetEloDampeningScoreLimit()
		{
			return i_eloOffsetDampeningScoreLimit;
		}

		public int GetShieldTriggerPercentageHousingSpace()
		{
			return i_shieldTriggerPercentageHousingSpace;
		}

		public int GetDefaultDefenseVillageGuard()
		{
			return i_defaultDefenseVillageGuard;
		}

		public int GetMinerTargetRandomPercentage()
		{
			return i_minerTargetRandPercentage;
		}

		public int GetMinerSpeedRandomPercentage()
		{
			return i_minerSpeedRandPercentage;
		}

		public int GetMinerHideTime()
		{
			return i_minerHideTime;
		}

		public int GetMinerHideTimeRandom()
		{
			return i_minerHideTimeRandom;
		}

		public int GetTownHallLootPercentage()
		{
			return i_townHallLootPercentage;
		}

		public int GetTargetListSize()
		{
			return i_targetListSize;
		}

		public int GetHeroStopTime()
		{
			return i_heroStopTime;
		}

		public int GetDelayBetweenStages()
		{
			return i_delayBetweenStages;
		}

		public int GetArmyReadyCapacityLeft()
		{
			return i_armyReadyCapacityLeft;
		}

		public int GetMinimumChangeForRealBattle()
		{
			return i_minimumChangeForRealBattle;
		}

		public int GetBoosterHeroPotionAddLevels()
		{
			return i_boosterHeroPotionAddLevels;
		}

		public bool GetUseOldReload()
		{
			return b_useOldReload;
		}

		public bool GetSaveSpellState()
		{
			return b_saveSpellState;
		}

		public bool GetUseEffectForDefendingHeroIndicator()
		{
			return b_useEffectForDefendingHeroIndicator;
		}

		public bool GetLiveReplayOnOwnBaseUnderAttack()
		{
			return b_liveReplayOnOwnBaseUnderAttack;
		}

		public bool GetBattlelogStoresClanCastleTroopsSeparately()
		{
			return b_battlelogStoresClanCastleTroopsSeparately;
		}

		public bool GetReplayRemoveUntriggered()
		{
			return b_replayRemoveUntriggered;
		}

		public bool GetBuilderBaseSnapshotSaveHome()
		{
			return b_builderBaseSnapshotSaveHome;
		}

		public bool GetCleanUpBuilderBaseUnits()
		{
			return b_cleanUpBuilderBaseUnits;
		}

		public int GetMaxTargetListSize()
		{
			return i_maxTargetListSize;
		}

		public int GetExtraTargetPathCostPenalty()
		{
			return i_extraTargetPathCostPenalty;
		}

		public int GetInfernoDragonBeamCooldownTime()
		{
			return i_infernoDragonBeamCooldownTime;
		}

		public int GetAllowRepairAfterDamageTicks()
		{
			return i_allowRepairAfterDamageTicks;
		}

		public int GetForceNewTargetDefaultMaxNoise()
		{
			return i_forceNewTargetDefaultMaxNoise;
		}

		public int GetForceNewTargetTeslaMaxNoise()
		{
			return i_forceNewTargetTeslaMaxNoise;
		}

		public int GetCloneHealerWeightPercent()
		{
			return i_cloneHealerWeightPercent;
		}

		public int GetMovementOverrideCooldownMS()
		{
			return i_movementOverrideCooldownMS;
		}

		public bool ConstantHitBoxRadiusForFlyingUnits()
		{
			return b_constantHitBoxRadiusForFlyingUnits;
		}

		public bool StickToTargetedBuildingWhenForcingRetarget()
		{
			return b_stickToTargetedBuildingWhenForcingRetarget;
		}

		public bool WardenWaitsForGroupRetargeting()
		{
			return b_wardenWaitsForGroupRetargeting;
		}

		public int GetWallBreakerSmartCountLimit()
		{
			return i_wallBreakerSmartCountLimit;
		}

		public int GetWallBreakerSmartRadius()
		{
			return i_wallBreakerSmartRadius;
		}

		public int GetWallBreakerSmartRetargetLimit()
		{
			return i_wallBreakerSmartRetargetLimit;
		}

		public int GetSelectedWallTime()
		{
			return i_selectedWallTime;
		}

		public int GetForgetTargetTime()
		{
			return i_forgetTargetTime;
		}

		public int GetAllianceAlertRadius()
		{
			return i_allianceAlertRadius;
		}

		public bool AlertOnlyWhenCloseEnough()
		{
			return b_alertOnlyWhenCloseEnough;
		}

		public int GetHiddenBuildingAppearDestructionPercentage()
		{
			return i_hiddenBuildingAppearDestructionPercentage;
		}

		public int GetWallCostBase()
		{
			return i_wallCostBase;
		}

		public int GetHeroRageMultiplier()
		{
			return i_heroRageMultiplier;
		}

		public int GetHeroRageSpeedMultiplier()
		{
			return i_heroRageSpeedMultiplier;
		}

		public int GetShrinkSpellDurationSeconds()
		{
			return i_shrinkSpellDurationSeconds;
		}

		public int GetResourceProductionLootPercentage(LogicResourceData data)
		{
			if (LogicDataTables.GetDarkElixirData() == data)
			{
				return i_darkElixirProductionLootPercentage;
			}

			return i_resourceProductionLootPercentage;
		}

		public int GetLootMultiplierByTownHallDiff(int townHallLevel1, int townHallLevel2)
		{
			return ai_lootMultiplierByTownHallDifference[LogicMath.Clamp(townHallLevel1 + 4 - townHallLevel2, 0, ai_lootMultiplierByTownHallDifference.Length - 1)];
		}

		public int GetWorkerCostForWorkerCount(int count)
		{
			switch (count)
			{
				case 2:
					return i_workerCostThirdBuildCost;
				case 3:
					return i_workerCostFourthBuildCost;
				default:
					return count < 2 ? i_workerCostSecondBuildCost : i_workerCostFifthBuildCost;
			}
		}

		/// <summary>v17.360.13 LogicGlobals::getWorkerCost (0x100A3EA44). The builder of the sixth hut does not raise the price.</summary>
		public int GetWorkerCost(LogicLevel level)
		{
			LogicWorkerManager workerManager = level.GetWorkerManagerById(level.GetVillageType());

			return GetWorkerCostForWorkerCount(workerManager.GetTotalWorkers() + level.GetUnplacedBuildingCountPerData(LogicDataTables.GetWorkerData()) -
													workerManager.GetWorkersByType(4));
		}

		public int GetChallengeBaseCooldownEnabledTownHall()
		{
			return i_challengeBaseCooldownEnabledOnTh;
		}

		public int GetSpellTrainingCostMultiplier()
		{
			return i_spellTrainingCostMultiplier;
		}

		public int GetSpellSpeedUpCostMultiplier()
		{
			return i_spellSpeedUpCostMultiplier;
		}

		public int GetHeroHealthSpeedUpCostMultipler()
		{
			return i_heroHealthSpeedUpCostMultipler;
		}

		public int GetTroopRequestSpeedUpCostMultiplier()
		{
			return i_troopRequestSpeedUpCostMultiplier;
		}

		public int GetTroopTrainingCostMultiplier()
		{
			return i_troopTrainingCostMultiplier;
		}

		public int GetSpeedUpBoostCooldownCostMultiplier()
		{
			return i_speedUpBoostCooldownCostMultiplier;
		}

		public int GetClockTowerSpeedUpMultiplier()
		{
			return i_clockTowerSpeedUpMultiplier;
		}

		public int GetMinVillage2TownHallLevelForDestructObstacle()
		{
			return i_village2MinTownHallLevelForDestructObstacle;
		}

		public int GetAttackPreparationLengthForVillage(int villageType)
		{
			return villageType == 1 ? i_attackVillage2PreparationLengthSecs : i_attackPreparationLengthSecs;
		}

		public int GetAttackLength(int villageType)
		{
			return villageType == 1 ? i_attackVillage2LengthSecs : i_attackLengthSecs;
		}

		public int GetVillage2StartUnitLevel()
		{
			return i_village2StartUnitLevel;
		}

		public int GetHeroRestBoostMultiplier()
		{
			return i_heroRestBoostMultiplier;
		}

		public int GetEnablePresetsTownHallLevel()
		{
			return i_enablePresetsTownHallLevel;
		}

		public int GetMaxAllianceFeedbackMessageLength()
		{
			return i_maxAllianceFeedbackMessageLength;
		}

		public int GetMaxMessageLength()
		{
			return i_maxMessageLength;
		}

		public int GetAllianceMailLength()
		{
			return i_maxAllianceMailLength;
		}

		public int GetUnitHousingCostMultiplier()
		{
			return i_unitHousingCostMultiplier;
		}

		public int GetHeroHousingCostMultiplier()
		{
			return i_heroHousingCostMultiplier;
		}

		public int GetAllianceUnitHousingCostMultiplier()
		{
			return i_allianceUnitHousingCostMultiplier;
		}

		public int GetPetHousingCostMultiplier()
		{
			return i_petHousingCostMultiplier;
		}

		public int GetSpellHousingCostMultiplier()
		{
			return i_spellHousingCostMultiplier;
		}

		public int GetEnableNameChangeTownHallLevel()
		{
			return i_enableNameChangeTownHallLevel;
		}

		public int GetDuelLootLimitFreeSpeedUps()
		{
			return i_duelLootLimitFreeSpeedUps;
		}

		public int GetBunkerSearchTime()
		{
			return i_bunkerSearchTime;
		}

		public int GetClanCastleRadius()
		{
			return i_clanCastleRadius;
		}

		public int GetClanDefenderSearchRadius()
		{
			return i_clanDefenderSearchRadius;
		}

		public int GetLootCartReengagementMinSeconds()
		{
			return i_lootCartReengagementMinSecs;
		}

		public int GetLootCartReengagementMaxSeconds()
		{
			return i_lootCartReengagementMaxSecs;
		}

		public int GetBookmarksMaxAlliances()
		{
			return i_bookmarksMaxAlliances;
		}

		public int GetStarBonusStarCount()
		{
			return i_starBonusStarCount;
		}

		public int GetLootCartEnabledTownHall()
		{
			return i_lootCartEnabledForTH;
		}

		public int GetLootCartDefensePercentage()
		{
			return i_lootCartDefensePercentage;
		}

		public int GetWarMaxExcludeMembers()
		{
			return i_warMaxExcludeMembers;
		}

		public int GetCharVersusCharRandomDistanceLimit()
		{
			return i_charVsCharRandomDistanceLimit;
		}

		public int GetCharVersusCharRadiusForAttacker()
		{
			return i_charVsCharRadiusForAttacker;
		}

		public int GetWarLootPercentage()
		{
			return i_warLootPercentage;
		}

		public int GetBlockedAttackPositionPenalty()
		{
			return i_blockedAttackPositionPenalty;
		}

		public int GetCapitalBuildingNoDeployMargin()
		{
			return i_capitalBuildingNoDeployMargin;
		}

		public int GetMaybeBlockedAttackPositionPenalty()
		{
			return i_maybeBlockedAttackPositionPenalty;
		}

		public int GetTemperatureMapVisionMultiplier()
		{
			return i_temperatureMapVisionMultiplier;
		}

		public int GetTemperatureMapVisionOffset()
		{
			return i_temperatureMapVisionOffset;
		}

		public int GetMaxAttackPositionCircleRadius()
		{
			return i_maxAttackPositionCircleRadius;
		}

		public int GetForceNewTargetJumpMaxNoise()
		{
			return i_forceNewTargetJumpMaxNoise;
		}

		public int GetUndergroundUnitGroundSpeedPercentage()
		{
			return i_undergroundUnitGroundSpeedPercentage;
		}

		public bool IsCommandRateLimiterSupported()
		{
			return b_commandRateLimiterSupport;
		}

		public bool DoMigrationFromOldTrainingToNew()
		{
			return b_doMigrationFromOldTrainingToNew;
		}

		public bool UseTroopWalksOutFromTraining()
		{
			return b_useTroopWalksOutFromTraining;
		}

		public bool UseVillageObjects()
		{
			return b_useVillageObjects;
		}

		public bool UseTownHallLootPenaltyInWar()
		{
			return b_useTownHallLootPenaltyInWar;
		}

		public bool UseDragInTraining()
		{
			return b_dragInTraining;
		}

		public bool RevertBrokenWarLayouts()
		{
			return b_revertBrokenWarLayouts;
		}

		public bool LiveReplayEnabled()
		{
			return b_liveReplayEnabled;
		}

		public bool RemoveRevengeWhenBattleIsLoaded()
		{
			return b_removeRevengeWhenBattleIsLoaded;
		}

		public bool CompleteConstructionOnlyHome()
		{
			return b_completeConstructionOnlyHome;
		}

		public bool UseNewSpeedUpCalculation()
		{
			return b_useNewSpeedUpCalculation;
		}

		public bool ClampBuildingTimes()
		{
			return b_clampBuildingTimes;
		}

		public bool HeroDefenceAutoHeal()
		{
			return b_heroDefenceAutoHeal;
		}

		public bool RetargetAfterDestroyingWall()
		{
			return b_retargetAfterDestroyingWall;
		}

		public bool UseSmartSpringTraps()
		{
			return b_useSmartSpringTraps;
		}

		public int GetHeroSlotCount(int heroTavernLevel)
		{
			int count = 0;

			for (int i = 0; i < m_heroSlotCountData.GetNumberArraySize() && m_heroSlotCountData.GetNumberArray(i) - 1 <= heroTavernLevel; i++)
			{
				count = m_heroSlotCountData.GetAltNumberArray(i);
			}

			return count;
		}

		public bool ClampUpgradeTimes()
		{
			return b_clampUpgradesTimes;
		}

		public bool ClampAvatarTimersToMax()
		{
			return b_clampAvatarTimersToMax;
		}

		public bool StopBoostPauseWhenBoostTimeZeroOnLoad()
		{
			return b_stopBoostPauseWhenBoostTimeZeroOnLoad;
		}

		public bool FixClanPortalBattleNotEnding()
		{
			return b_fixClanPortalBattleNotEnding;
		}

		public bool FixMergeOldBarrackBoostPausing()
		{
			return b_fixMergeOldBarrackBoostPausing;
		}

		public bool SaveSpellState()
		{
			return b_saveSpellState;
		}

		public bool SaveVillageObjects()
		{
			return b_saveVillageObjects;
		}

		public bool StartInLastUsedVillage()
		{
			return b_startInLastUsedVillage;
		}

		public bool RequireAllBuildingsPlacedForTownHallUpgrade()
		{
			return b_requireAllBuildingsPlacedForTownHallUpgrade;
		}

		public bool WorkerForZeroBuilTime()
		{
			return b_workerForZeroBuildingTime;
		}

		public bool AdjustEndSubtickUseCurrentTime()
		{
			return b_adjustEndSubtickUseCurrentTime;
		}

		public bool CollectAllResourcesAtOnce()
		{
			return b_collectAllResourcesAtOnce;
		}

		public bool UseSwapBuildings()
		{
			return b_useSwapBuildings;
		}

		public bool TreasurySizeBasedOnTownHall()
		{
			return b_treasurySizeBasedOnTawnHall;
		}

		public bool ValidateTroopUpgradeLevels()
		{
			return b_validateTroopUpgradeLevels;
		}

		public bool AllowCancelBuildingConstruction()
		{
			return b_allowCancelBuildingConstruction;
		}

		public bool EnableTroopDeletion()
		{
			return b_enableTroopDeletion;
		}

		public bool EnablePresets()
		{
			return b_enablePresets;
		}

		public bool EnableNameChange()
		{
			return b_enableNameChange;
		}

		public bool EnableQuickDonate()
		{
			return b_enableQuickDonate;
		}

		public bool EnableQuickDonateWar()
		{
			return b_enableQuickDonateWar;
		}

		public bool AllowClanCastleDeployOnObstacles()
		{
			return b_allowClanCastleDeployOnObstacles;
		}

		public bool SkeletonOpenClanCastle()
		{
			return b_skeletonOpenClanCastle;
		}

		public int GetElixirDonationPerGemMultiplier()
		{
			return i_elixirDonationPerGemMultiplier;
		}

		public int GetDarkElixirDonationPerGemMultiplier()
		{
			return i_darkElixirDonationPerGemMultiplier;
		}

		public bool EnableRequiredTroopRequest()
		{
			return b_enableRequiredTroopRequest;
		}

		public bool UseTroopRequestSpeedUp()
		{
			return b_useTroopRequestSpeedUp;
		}

		public bool UseVersusBattle()
		{
			return b_useVersusBattle;
		}

		public bool EloOffsetDampeningEnabled()
		{
			return b_eloOffsetDampeningEnabled;
		}

		/// <summary>How much an attack with one to three stars can change the trophies of the attacker.</summary>
		public int GetAttackerScaledKFactor(int stars)
		{
			return ai_attackerScaledKFactors[stars - 1];
		}

		public int GetDefenderScaledKFactor(int stars)
		{
			return ai_defenderScaledKFactors[stars - 1];
		}

		public int GetUnscaledKFactor()
		{
			return i_unscaledKFactor;
		}

		public bool LimitTrophiesOutsideLegends()
		{
			return b_limitTrophiesOutsideLegends;
		}

		public bool EnableAutomaticTraining()
		{
			return b_enableAutomaticTraining;
		}

		public bool EnableLeagues()
		{
			return b_enableLeagues;
		}

		public bool RevengeGiveLeagueBonus()
		{
			return b_revengeGiveLeagueBonus;
		}

		public bool RevengeGiveStarBonus()
		{
			return b_revengeGiveStarBonus;
		}

		public bool AllowStarsOverflowInStarBonus()
		{
			return b_allowStarsOverflowInStarBonus;
		}

		public bool ReadyForWarAttackCheck()
		{
			return b_readyForWarAttackCheck;
		}

		public bool UseGoblinPracticeStarBugWorkaround()
		{
			return b_useGoblinPracticeStarBugWorkaround;
		}

		public bool ShowNpcLootInStorages()
		{
			return b_showNpcLootInStorages;
		}

		public bool ShowLegendLootInStorages()
		{
			return b_showLegendLootInStorages;
		}

		public bool UseMoreAccurateLootCap()
		{
			return b_useMoreAccurateLootCap;
		}

		public bool EnableDefendingAllianceTroopJump()
		{
			return b_enableDefendingAllianceTroopJump;
		}

		public bool UseWallWeightsForJumpSpell()
		{
			return b_useWallWeightsForJumpSpell;
		}

		public bool JumpWhenHitJumpable()
		{
			return b_jumpWhenHitJumpable;
		}

		public bool SlideAlongObstacles()
		{
			return b_slideAlongObstacles;
		}

		public bool SiegeMachineSelfDestructOnReachingTarget()
		{
			return b_siegeMachineSelfDestructOnReachingTarget;
		}

		public bool PruneAttackPositionEvaluationPaths()
		{
			return b_pruneAttackPositionEvaluationPaths;
		}

		public bool PruneMovementPaths()
		{
			return b_pruneMovementPaths;
		}

		public bool RetargetWhenExitingJumpSpell()
		{
			return b_retargetWhenExitingJumpSpell;
		}

		public bool UseHeatMapInAttackPositionSelection()
		{
			return b_useHeatMapInAttackPositionSelection;
		}

		public bool UseAccurateRoundingForMovement()
		{
			return b_useAccurateRoundingForMovement;
		}

		public bool UseMoreAttackPositionsOnArcs()
		{
			return b_useMoreAttackPositionsOnArcs;
		}

		public bool UseBlockedSegmentHandling()
		{
			return b_useBlockedSegmentHandling;
		}

		public bool GuardPostNotFunctionalUnderUpgrade()
		{
			return b_guardPostNotFunctionalUnderUpgrade;
		}

		public bool RepathDuringFly()
		{
			return b_repathDuringFly;
		}

		public bool UseAttackPosRandomOn1stTarget()
		{
			return b_useAttackPosRandomOn1stTarget;
		}

		public bool ValkyriePrefers4Buildings()
		{
			return b_valkyriePrefers4Buildings;
		}

		public bool TighterAttackPosition()
		{
			return b_tighterAttackPosition;
		}

		public bool AllianceTroopsPatrol()
		{
			return b_allianceTroopsPatrol;
		}

		public bool WallBreakerUseRooms()
		{
			return b_wallBreakerUseRooms;
		}

		public bool RememberOriginalTarget()
		{
			return b_rememberOriginalTarget;
		}

		public bool IgnoreAllianceAlertForNonValidTargets()
		{
			return b_ignoreAllianceAlertForNonValidTargets;
		}

		public bool RestartAttackTimerOnAreaDamageTurrets()
		{
			return b_restartAttackTimerOnAreaDamageTurrets;
		}

		public bool ClearAlertStateIfNoTargetFound()
		{
			return b_clearAlertStateIfNoTargetFound;
		}

		public bool MorePreciseTargetSelection()
		{
			return b_morePreciseTargetSelection;
		}

		public bool MovingUnitsUseSimpleSelect()
		{
			return b_movingUnitsUseSimpleSelect;
		}

		public bool UseSmarterHealer()
		{
			return b_useSmarterHealer;
		}

		public bool UsePoisonAvoidance()
		{
			return b_usePoisonAvoidance;
		}

		public bool RemoveUntriggeredTesla()
		{
			return b_removeUntriggeredTesla;
		}

		public LogicResourceData GetAllianceCreateResourceData()
		{
			return m_allianceCreateResourceData;
		}

		public LogicCharacterData GetVillage2StartUnitData()
		{
			return m_village2StartUnit;
		}

		public LogicResourceData GetAttackResource()
		{
			return LogicDataTables.GetGoldData();
		}

		public int GetVillage2FirstVictoryTrophies()
		{
			return i_village2FirstVictoryTrophies;
		}

		public int GetVillage2FirstVictoryGold()
		{
			return i_village2FirstVictoryGold;
		}

		public int GetVillage2FirstVictoryElixir()
		{
			return i_village2FirstVictoryElixir;
		}

		public int GetFriendlyBattleCost(int townHallLevel)
		{
			return LogicDataTables.GetTownHallLevel(townHallLevel).GetFriendlyCost();
		}

		public int GetVillage2HousingCost(int campCount)
		{
			return LogicGlobals.ByCampCount(ai_village2TroopHousingBuildCost, campCount);
		}

		public int GetVillage2HousingBuildingTime(int campCount)
		{
			return LogicGlobals.ByCampCount(ai_village2TroopHousingBuildTimeSecs, campCount);
		}

		public int GetReinforcementCampCost(int campCount)
		{
			return LogicGlobals.ByCampCount(ai_reinforcementCampCost, campCount);
		}

		public int GetReinforcementCampBuildingTime(int campCount)
		{
			return LogicGlobals.ByCampCount(ai_reinforcementCampBuildTimeSecs, campCount);
		}

		private static int ByCampCount(int[] values, int campCount)
		{
			return values[LogicMath.Clamp(campCount, 0, values.Length - 1)];
		}

		/// <summary>Layouts 8 and up are sold for gems.</summary>
		public int GetLayoutUnlockGemPrice(int layoutId)
		{
			return layoutId >= 8 ? ai_layoutGemPrices[layoutId - 8] : 0;
		}

		public int GetLayoutCountWithGemPrice()
		{
			return ai_layoutGemPrices.Length;
		}

		public int GetClockTowerBoostSecs(int upgLevel)
		{
			if (ai_clockTowerBoostSecs.Length > upgLevel)
			{
				return ai_clockTowerBoostSecs[upgLevel];
			}

			return ai_clockTowerBoostSecs[ai_clockTowerBoostSecs.Length - 1];
		}

		public int GetTutorialTrainingSpeedUpCost()
		{
			return i_troopTrainingSpeedUpCostTutorial;
		}

		public int GetHealStackPercent(int idx)
		{
			if (ai_healStackPercent.Length != 0)
			{
				if (idx >= ai_healStackPercent.Length)
				{
					idx = ai_healStackPercent.Length - 1;
				}

				return ai_healStackPercent[idx];
			}

			return 100;
		}

		public int GetResourceDiamondCost(int count, LogicResourceData data)
		{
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
					resourceDiamondCost100 = i_village2ResourceDiamondCost100;
					resourceDiamondCost1000 = i_village2ResourceDiamondCost1000;
					resourceDiamondCost10000 = i_village2ResourceDiamondCost10000;
					resourceDiamondCost100000 = i_village2resourceDiamondCost100000;
					resourceDiamondCost1000000 = i_village2resourceDiamondCost1000000;
					resourceDiamondCost10000000 = i_village2ResourceDiamondCost10000000;
				}
				else
				{
					resourceDiamondCost100 = i_resourceDiamondCost100;
					resourceDiamondCost1000 = i_resourceDiamondCost1000;
					resourceDiamondCost10000 = i_resourceDiamondCost10000;
					resourceDiamondCost100000 = i_resourceDiamondCost100000;
					resourceDiamondCost1000000 = i_resourceDiamondCost1000000;
					resourceDiamondCost10000000 = i_resourceDiamondCost10000000;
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

			return GetDarkElixirDiamondCost(count);
		}

		public int GetDarkElixirDiamondCost(int count)
		{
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
								return i_darkElixirDiamondCost10000 +
									   ((i_darkElixirDiamondCost100000 - i_darkElixirDiamondCost10000) * (count - 10000) + 45000) / 90000;
							}

							return i_darkElixirDiamondCost1000 + ((i_darkElixirDiamondCost10000 - i_darkElixirDiamondCost1000) * (count - 1000) + 4500) / 9000;
						}

						return i_darkElixirDiamondCost100 + ((i_darkElixirDiamondCost1000 - i_darkElixirDiamondCost100) * (count - 100) + 450) / 900;
					}

					return i_darkElixirDiamondCost10 + ((i_darkElixirDiamondCost100 - i_darkElixirDiamondCost10) * (count - 10) + 45) / 90;
				}

				return i_darkElixirDiamondCost1 + ((i_darkElixirDiamondCost10 - i_darkElixirDiamondCost1) * (count - 1) + 4) / 9;
			}

			return 0;
		}

		public int GetSpeedUpCost(int time, int multiplier, int villageType)
		{
			if (time > 0)
			{
				int speedUpDiamondCostPerMin;
				int speedUpDiamondCostPerHour;
				int speedUpDiamondCostPerDay;
				int speedUpDiamondCostPerWeek;

				if (villageType == 1)
				{
					speedUpDiamondCostPerMin = i_speedUpDiamondCostPerMinVillage2;
					speedUpDiamondCostPerHour = i_speedUpDiamondCostPerHourVillage2;
					speedUpDiamondCostPerDay = i_speedUpDiamondCostPerDayVillage2;
					speedUpDiamondCostPerWeek = i_speedUpDiamondCostPerWeekVillage2;
				}
				else
				{
					speedUpDiamondCostPerMin = i_speedUpDiamondCostPerMin;
					speedUpDiamondCostPerHour = i_speedUpDiamondCostPerHour;
					speedUpDiamondCostPerDay = i_speedUpDiamondCostPerDay;
					speedUpDiamondCostPerWeek = i_speedUpDiamondCostPerWeek;
				}

				int multiplier1 = multiplier;
				int multiplier2 = 100;

				if (b_useNewSpeedUpCalculation)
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
				else if (b_useNewSpeedUpCalculation)
				{
					cost = multiplier2 * speedUpDiamondCostPerMin * time / 6000;
				}

				return LogicMath.Max(cost * multiplier1 / 100, 1);
			}

			return 0;
		}

		public int GetLeagueBonusPercentage(int destructionPercentage)
		{
			if (ai_leagueBonusPercentages.Length != 0 && ai_leagueBonusAltPercentages.Length != 0)
			{
				for (int i = 0, j = 0, k = 0; i < ai_leagueBonusPercentages.Length; i++)
				{
					if (ai_leagueBonusPercentages[i] >= destructionPercentage)
					{
						return k + (ai_leagueBonusAltPercentages[i] - k) * (destructionPercentage - j) / (ai_leagueBonusPercentages[i] - j);
					}

					j = ai_leagueBonusPercentages[i];
					k = ai_leagueBonusAltPercentages[i];
				}
			}

			return 100;
		}

		public int GetAllianceScoreLimit(int idx)
		{
			return ai_allianceScoreLimit[idx];
		}

		public int GetAllianceScoreLimitCount()
		{
			return ai_allianceScoreLimit.Length;
		}

		public int GetShieldHours(int destructionPercentage)
		{
			int shield = 0;

			for (int i = 0; i < ai_destructionToShield.Length; i++)
			{
				if (ai_destructionToShield[i] <= destructionPercentage)
				{
					shield = ai_shieldHours[i];
				}
			}

			return shield;
		}

		/// <summary>The strength of the platform for the levels that all modules of its best defense have together.</summary>
		public int GetSeasonalDefenseStrengthWeight(int totalModuleLevel)
		{
			return ai_seasonalDefenseStrengthWeights[totalModuleLevel];
		}

		public int GetAttackShieldReduceHours(int idx)
		{
			if (idx >= ai_attackShieldReduceHours.Length)
			{
				idx = ai_attackShieldReduceHours.Length - 1;
			}

			return ai_attackShieldReduceHours[idx];
		}

		public bool BattlePassAutoProgressImpossibleTasks()
		{
			return b_battlePassAutoProgressImpossibleTasks;
		}

		public int GetBattlePassRepurchaseRewardExtraPoints()
		{
			return i_battlePassRepurchaseRewardExtraPoints;
		}

		public int GetBattlePassRepurchaseRewardMaxDaysAfterLast()
		{
			return i_battlePassRepurchaseRewardMaxDaysAfterLast;
		}

		public int GetBattlePassStartingBuilderSeasonBankSize()
		{
			return i_battlePassStartingBuilderSeasonBankSize;
		}

		public int GetBattlePassStartingSeasonBankSize()
		{
			return i_battlePassStartingSeasonBankSize;
		}

		public int GetBattlePassTierSkipCost()
		{
			return i_battlePassTierSkipCost;
		}

		public int GetClanGamesMaxTimeAfterEventForRewards()
		{
			return i_clanGamesMaxTimeAfterEventForRewards;
		}

		public bool ClanGamesAutoExpireRewardsOnNewGames()
		{
			return b_clanGamesAutoExpireRewardsOnNewGames;
		}

		public bool ClanGamesAutoExpireRewardsOnTimeLimit()
		{
			return b_clanGamesAutoExpireRewardsOnTimeLimit;
		}

		public int GetClanGamesDelayAfterEndForScore()
		{
			return i_clanGamesDelayAfterEndForScore;
		}

		public int GetClanGamesTimeBeforeEndLastTask()
		{
			return i_clanGamesTimeBeforeEndLastTask;
		}

		public int GetClanGamesInitialTrashCooldown()
		{
			return i_clanGamesInitialTrashCooldown;
		}

		public int GetClanGamesTrashCooldownIncrement()
		{
			return i_clanGamesTrashCooldownIncrement;
		}

		public int GetClanGamesMaxTrashCooldown()
		{
			return i_clanGamesMaxTrashCooldown;
		}

		public int GetClanGamesTrashCooldownSkipCostPercentage()
		{
			return i_clanGamesTrashCooldownSkipCostPercentage;
		}

		public int GetClanGamesMinTownHall()
		{
			return i_clanGamesMinTownHall;
		}

		public int GetProgressTrackEventTokenGoldConversionMultiplier()
		{
			return i_progressTrackEventTokenGoldConversionMultiplier;
		}

		public int GetProgressTrackEventEndNotificationPeriodHours()
		{
			return i_progressTrackEventEndNotificationPeriodHours;
		}

		public int GetBattlePassMinTownHall()
		{
			return i_battlePassMinTownHall;
		}

		public int GetBattlePassResourceRewardAltGems()
		{
			return i_battlePassResourceRewardAltGems;
		}

		public int GetBattlePassStartBonusMinDaysLeft()
		{
			return i_battlePassStartBonusMinDaysLeft;
		}

		public int GetBattlePassStartBonusMaxDaysLeft()
		{
			return i_battlePassStartBonusMaxDaysLeft;
		}

		public int GetBattlePassStartBonusMinPercentage()
		{
			return i_battlePassStartBonusMinPercentage;
		}

		public int GetBattlePassStartBonusMaxPercentage()
		{
			return i_battlePassStartBonusMaxPercentage;
		}

		public int GetMinAbsenceTriggerReengagementSeconds()
		{
			return i_minAbsenceTriggerReengagementSeconds;
		}

		public int GetMaxAbsenceReengagementScalingSeconds()
		{
			return i_maxAbsenceReengagementScalingSeconds;
		}

		public int GetMinTimeTriggerReengagementSeconds()
		{
			return i_minTimeTriggerReengagementSeconds;
		}

		public int GetMinReengagementScaling()
		{
			return i_minReengagementScaling;
		}

		public int GetMinReengagementTownHall()
		{
			return i_minReengagementTownHall;
		}

		public int GetReengagementTrainingBoostSeconds()
		{
			return i_reengagementTrainingBoostSeconds;
		}

		public int GetReengagementStarBonusBoostSeconds()
		{
			return i_reengagementStarBonusBoostSeconds;
		}

		public int GetReengagementVillageGuardSeconds()
		{
			return i_reengagementVillageGuardSeconds;
		}

		public int GetReengagementTrophyDecayPercentage()
		{
			return i_reengagementTrophyDecayPercentage;
		}

		public int GetReengagementPvpVeryEasyAttackCount()
		{
			return i_reengagementPvpVeryEasyAttackCount;
		}

		public int GetReengagementPvpEasyAttackCount()
		{
			return i_reengagementPvpEasyAttackCount;
		}

		public int GetReengagementReinforcementCountdown()
		{
			return i_reengagementReinforcementCountdown;
		}

		public int GetReengagementReinforcementMaxHousingFilled()
		{
			return i_reengagementReinforcementMaxHousingFilled;
		}

		public int GetAutoReturnMainVillageSeconds()
		{
			return i_autoReturnMainVillageSeconds;
		}

		public bool UseReengagementEvent()
		{
			return b_useReengagementEvent;
		}

		public bool UseFallbackReengagement()
		{
			return b_useFallbackReengagement;
		}

		public bool RevokeAllowNegativeResources()
		{
			return b_revokeAllowNegativeResources;
		}

		public bool RevokeAllowNegativeBoosters()
		{
			return b_revokeAllowNegativeBoosters;
		}

		public bool EventRewardOverflowAllowed()
		{
			return b_eventRewardOverflowAllowed;
		}

		public int GetRecruitRecommenderOptInSeconds()
		{
			return i_recruitRecommenderOptInSeconds;
		}

		public int GetClanTagCount()
		{
			return i_clanTagCount;
		}

		public bool IsChatTaggingEnabled()
		{
			return b_enableChatTagging;
		}

		public bool IsSupportCreatorEnabled()
		{
			return b_supportCreatorEnabled;
		}

		public int GetSupportCreatorValidSeconds()
		{
			return i_supportCreatorValidSeconds;
		}

		public int GetTownHallUpgradeEasyAttackCount()
		{
			return i_townHallUpgradeEasyAttackCount;
		}

		public int GetNameChangeCooldownSeconds()
		{
			return i_nameChangeCooldownSeconds;
		}

		/// <param name="nameChangeState">-1 while the player has the name of a new account.</param>
		/// <returns>-1 when the name cannot be changed.</returns>
		public int GetNameChangeGemCost(int nameChangeState)
		{
			// v17.360.13 LogicGlobals::getNameChangeGemCost (0x100A3EEF4)
			if (nameChangeState == -1)
			{
				return 0;
			}

			if (nameChangeState < 0)
			{
				Debugger.Error("Invalid name change state value");
				return -1;
			}

			return ai_nameChangeGemCost.Length != 0 ? ai_nameChangeGemCost[LogicMath.Min(nameChangeState, ai_nameChangeGemCost.Length - 1)] : -1;
		}

		public int GetShoveledObstacleMaxCount()
		{
			return i_shoveledObstacleMaxCount;
		}

		public int GetMinBuildingsForValidLegendLayout()
		{
			return i_minBuildingsForValidLegendLayout;
		}

		public bool IsTemporaryResearcherAvailable(LogicLevel level)
		{
			return level.GetCalendar().GetFirstActiveCalendarEventOfType(LogicCalendarEventTemporaryResearcher.EVENT_TYPE) is LogicCalendarEventTemporaryResearcher researcher &&
				   level.GetTownHallLevel(0) >= researcher.GetRequiredTownHallLevel() - 1;
		}

		public int GetTemporaryResearcherCost(LogicCombatItemData data, LogicLevel level)
		{
			return level.GetCalendar().GetFirstActiveCalendarEventOfType(LogicCalendarEventTemporaryResearcher.EVENT_TYPE) is LogicCalendarEventTemporaryResearcher researcher
				? researcher.GetCost(data, level)
				: -1;
		}

		public bool IsTraderEnabled()
		{
			return b_enableTrader;
		}

		public int GetMinTownHallLevelForTrader()
		{
			return i_minTownHallLevelForTrader;
		}

		public int GetMinTownHallLevelForTraderGemOffers()
		{
			return i_minTownHallLevelForTraderGemOffers;
		}

		public bool IsWarToolsEnabled()
		{
			return b_useWarTools;
		}

		public bool CanElderEditWarToolsNotes()
		{
			return b_canElderEditWarToolsNotes;
		}

		public bool CanMemberEditWarToolsNotes()
		{
			return b_canMemberEditWarToolsNotes;
		}

		public int GetAirWardenTargetedEffectOffset()
		{
			return i_airWardenTargetedEffectOffset;
		}

		public int GetMaxSpawnDistance()
		{
			return i_maxSpawnDistance;
		}

		public int GetMaxSpawnDistanceCapital()
		{
			return i_maxSpawnDistanceCapital;
		}

		public int GetTornadoSiegeForceTier()
		{
			return i_tornadoSiegeForceTier;
		}

		public bool ApplyActiveSpellsForDeployedTroops()
		{
			return b_applyActiveSpellsForDeployedTroops;
		}

		public int GetReviveMaxHitpoints()
		{
			return i_reviveMaxHitpoints;
		}

		public int GetPetSpawnDelay()
		{
			return i_petSpawnDelay;
		}

		public bool BoosterMaxOutHeroes()
		{
			return b_boosterMaxOutHeroes;
		}

		public bool SiegeMachineUseDoubleTapDeployFix()
		{
			return b_siegeMachineUseDoubleTapDeployFix;
		}

		public bool UseDeployStep3StarsWarningPopup()
		{
			return b_useDeployStep3StarsWarningPopup;
		}
	}
}