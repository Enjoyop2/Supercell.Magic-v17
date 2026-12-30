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
		private int m_darkSpellDonationXP;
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
		private int m_reengagementTrainingBoostSeconds;
		private int m_reengagementStarBonusBoostSeconds;
		private int m_reengagementVillageGuardSeconds;
		private int m_reengagementTrophyDecayPercentage;
		private int m_reengagementPvpVeryEasyAttackCount;
		private int m_reengagementPvpEasyAttackCount;
		private int m_reengagementReinforcementCountdown;
		private int m_reengagementReinforcementMaxHousingFilled;
		private int m_autoReturnMainVillageSeconds;
		private bool m_useReengagementEvent;
		private bool m_useFallbackReengagement;
		private bool m_revokeAllowNegativeResources;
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
		private bool m_constantHitBoxRadiusForFlyingUnits;
		private bool m_stickToTargetedBuildingWhenForcingRetarget;
		private bool m_wardenWaitsForGroupRetargeting;

		private int m_clockTowerBoostMultiplier;
		private int m_resourceProductionBoostMultiplier;
		private int m_spellTrainingCostMultiplier;
		private int m_spellSpeedUpCostMultiplier;
		private int m_heroHealthSpeedUpCostMultipler;
		private int m_troopRequestSpeedUpCostMultiplier;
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
		private int[] m_destructionToShield;
		private int[] m_shieldHours;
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

		public LogicGlobals(CSVTable table, LogicDataType index) : base(table, index)
		{
		}

		public override void CreateReferences()
		{
			base.CreateReferences();

			m_freeUnitHousingCapPercentage = GetIntValue("FREE_UNIT_HOUSING_CAP_PERCENTAGE");
			m_freeHeroHealthCap = GetIntValue("FREE_HERO_HEALTH_CAP");

			m_speedUpDiamondCostPerMin = GetIntValue("SPEED_UP_DIAMOND_COST_1_MIN");
			m_speedUpDiamondCostPerHour = GetIntValue("SPEED_UP_DIAMOND_COST_1_HOUR");
			m_speedUpDiamondCostPerDay = GetIntValue("SPEED_UP_DIAMOND_COST_24_HOURS");
			m_speedUpDiamondCostPerWeek = GetIntValue("SPEED_UP_DIAMOND_COST_1_WEEK");
			m_speedUpDiamondCostPerMinVillage2 = GetIntValue("VILLAGE2_SPEED_UP_DIAMOND_COST_1_MIN");
			m_speedUpDiamondCostPerHourVillage2 = GetIntValue("VILLAGE2_SPEED_UP_DIAMOND_COST_1_HOUR");
			m_speedUpDiamondCostPerDayVillage2 = GetIntValue("VILLAGE2_SPEED_UP_DIAMOND_COST_24_HOURS");
			m_speedUpDiamondCostPerWeekVillage2 = GetIntValue("VILLAGE2_SPEED_UP_DIAMOND_COST_1_WEEK");

			m_resourceDiamondCost100 = GetIntValue("RESOURCE_DIAMOND_COST_100");
			m_resourceDiamondCost1000 = GetIntValue("RESOURCE_DIAMOND_COST_1000");
			m_resourceDiamondCost10000 = GetIntValue("RESOURCE_DIAMOND_COST_10000");
			m_resourceDiamondCost100000 = GetIntValue("RESOURCE_DIAMOND_COST_100000");
			m_resourceDiamondCost1000000 = GetIntValue("RESOURCE_DIAMOND_COST_1000000");
			m_resourceDiamondCost10000000 = GetIntValue("RESOURCE_DIAMOND_COST_10000000");
			m_village2ResourceDiamondCost100 = GetIntValue("VILLAGE2_RESOURCE_DIAMOND_COST_100");
			m_village2ResourceDiamondCost1000 = GetIntValue("VILLAGE2_RESOURCE_DIAMOND_COST_1000");
			m_village2ResourceDiamondCost10000 = GetIntValue("VILLAGE2_RESOURCE_DIAMOND_COST_10000");
			m_village2resourceDiamondCost100000 = GetIntValue("VILLAGE2_RESOURCE_DIAMOND_COST_100000");
			m_village2resourceDiamondCost1000000 = GetIntValue("VILLAGE2_RESOURCE_DIAMOND_COST_1000000");
			m_village2ResourceDiamondCost10000000 = GetIntValue("VILLAGE2_RESOURCE_DIAMOND_COST_10000000");
			m_darkElixirDiamondCost1 = GetIntValue("DARK_ELIXIR_DIAMOND_COST_1");
			m_darkElixirDiamondCost10 = GetIntValue("DARK_ELIXIR_DIAMOND_COST_10");
			m_darkElixirDiamondCost100 = GetIntValue("DARK_ELIXIR_DIAMOND_COST_100");
			m_darkElixirDiamondCost1000 = GetIntValue("DARK_ELIXIR_DIAMOND_COST_1000");
			m_darkElixirDiamondCost10000 = GetIntValue("DARK_ELIXIR_DIAMOND_COST_10000");
			m_darkElixirDiamondCost100000 = GetIntValue("DARK_ELIXIR_DIAMOND_COST_100000");

			m_startingDiamonds = GetIntValue("STARTING_DIAMONDS");
			m_startingGold = GetIntValue("STARTING_GOLD");
			m_startingElixir = GetIntValue("STARTING_ELIXIR");
			m_startingGold2 = GetIntValue("STARTING_GOLD2");
			m_startingElixir2 = GetIntValue("STARTING_ELIXIR2");
			m_liveReplayFrequencySecs = GetIntValue("LIVE_REPLAY_UPDATE_FREQUENCY_SECONDS");
			m_challengeBaseSaveCooldown = GetIntValue("CHALLENGE_BASE_SAVE_COOLDOWN");
			m_allianceCreateCost = GetIntValue("ALLIANCE_CREATE_COST");
			m_clockTowerBoostCooldownSecs = 60 * GetIntValue("CLOCK_TOWER_BOOST_COOLDOWN_MINS");
			m_clampLongTimeStampsToDays = GetIntValue("CLAMP_LONG_TIME_STAMPS_TO_DAYS");
			m_workerCostSecondBuildCost = GetIntValue("WORKER_COST_2ND");
			m_workerCostThirdBuildCost = GetIntValue("WORKER_COST_3RD");
			m_workerCostFourthBuildCost = GetIntValue("WORKER_COST_4TH");
			m_workerCostFifthBuildCost = GetIntValue("WORKER_COST_5TH");
			m_challengeBaseCooldownEnabledOnTh = GetIntValue("CHALLENGE_BASE_COOLDOWN_ENABLED_ON_TH");
			m_obstacleRespawnSecs = GetIntValue("OBSTACLE_RESPAWN_SECONDS");

			if (m_obstacleRespawnSecs < 3600)
			{
				Debugger.Error("Globals.csv - OBSTACLE_RESPAWN_SECONDS is smaller than 3600");
			}

			m_builderBaseObstacleRespawnSecs = GetIntValue("BUILDER_BASE_OBSTACLE_RESPAWN_SECONDS");

			if (m_builderBaseObstacleRespawnSecs < 3600)
			{
				Debugger.Error("Globals.csv - BUILDER_BASE_OBSTACLE_RESPAWN_SECONDS is smaller than 3600");
			}

			m_obstacleMaxCount = GetIntValue("OBSTACLE_COUNT_MAX");
			m_resourceProductionLootPercentage = GetIntValue("RESOURCE_PRODUCTION_LOOT_PERCENTAGE");
			m_darkElixirProductionLootPercentage = GetIntValue("RESOURCE_PRODUCTION_LOOT_PERCENTAGE_DARK_ELIXIR");
			m_village2MinTownHallLevelForDestructObstacle = GetIntValue("VILLAGE2_DO_NOT_ALLOW_CLEAR_OBSTACLE_TH");
			m_attackVillage2PreparationLengthSecs = GetIntValue("ATTACK_PREPARATION_LENGTH_VILLAGE2_SEC");
			m_attackPreparationLengthSecs = GetIntValue("ATTACK_PREPARATION_LENGTH_SEC");
			m_attackLengthSecs = GetIntValue("ATTACK_LENGTH_SEC");
			m_attackVillage2LengthSecs = GetIntValue("ATTACK_LENGTH_VILLAGE2_SEC");
			m_village2StartUnitLevel = GetIntValue("VILLAGE2_START_UNIT_LEVEL");
			m_resourceProductionBoostSecs = 60 * GetIntValue("RESOURCE_PRODUCTION_BOOST_MINS");
			m_barracksBoostSecs = 60 * GetIntValue("BARRACKS_BOOST_MINS");
			m_spellFactoryBoostSecs = 60 * GetIntValue("SPELL_FACTORY_BOOST_MINS");
			m_heroRestBoostSecs = 60 * GetIntValue("HERO_REST_BOOST_MINS");
			m_boosterDiamondDivider = GetIntValue("BOOSTER_DIAMOND_DIVIDER");
			m_upgradingProductionBuildingSlowdownPercentage = GetIntValue("UPGRADING_PRODUCTION_BUILDING_SLOWDOWN_PERCENTAGE");
			m_maxArmyBoosterCost = GetIntValue("BOOSTER_MAX_OUT_ARMY_COST");
			m_maxArmyBoosterSecs = GetIntValue("BOOSTER_MAX_OUT_ARMY_DURATION");
			m_buildersBoosterSecs = GetIntValue("BOOSTER_BUILDERS_DURATION");
			m_buildersBoosterSpeedUp = GetIntValue("BOOSTER_BUILDERS_SPEEDUP");
			m_clockTowerBoosterSecs = GetIntValue("BOOSTER_CLOCKTOWER_DURATION");
			m_heroPotionBoosterSecs = GetIntValue("BOOSTER_HERO_POTION_DURATION");
			m_laboratoryBoosterSecs = GetIntValue("BOOSTER_LABORATORY_DURATION");
			m_laboratoryBoosterSpeedUp = GetIntValue("BOOSTER_LABORATORY_SPEEDUP");
			m_petShopBoosterSecs = GetIntValue("BOOSTER_PET_SHOP_DURATION");
			m_petShopBoosterSpeedUp = GetIntValue("BOOSTER_PET_SHOP_SPEEDUP");
			m_troopTrainingSpeedUpCostTutorial = GetIntValue("TROOP_TRAINING_SPEED_UP_COST_TUTORIAL");
			m_newTrainingBoostBarracksCost = GetIntValue("NEW_TRAINING_BOOST_BARRACKS_COST");
			m_newTrainingBoostLaboratoryCost = GetIntValue("NEW_TRAINING_BOOST_LABORATORY_COST");
			m_personalBreakLimitSeconds = GetIntValue("PERSONAL_BREAK_LIMIT_SECONDS");
			m_allianceTroopRequestCooldown = GetIntValue("ALLIANCE_TROOP_REQUEST_COOLDOWN");
			m_pauseBoostsThresholdSeconds = GetIntValue("PAUSE_BOOSTS_THRESHOLD_SECONDS");
			m_thUpgradeStarBonusBoostMultiplier = GetIntValue("TH_UPGRADE_STAR_BONUS_BOOST_MULTIPLIER");
			m_minTownHallLevelForTraderGemOffers = GetIntValue("MIN_TH_LEVEL_FOR_TRADER_GEM_OFERS");
			m_minTownHallLevelForTrader = GetIntValue("MIN_TH_LEVEL_FOR_TRADER");
			m_minBuildingsForValidLegendLayout = GetIntValue("MIN_BUILDINGS_FOR_VALID_LEGEND_LAYOUT");
			m_shoveledObstacleMaxCount = GetIntValue("SHOVELED_OBSTACLE_MAX_COUNT");
			m_nameChangeCooldownSeconds = 3600 * GetIntValue("NAME_CHANGE_COOLDOWN_HOURS");
			m_nameChangeGemCost = GetIntArray("NAME_CHANGE_GEM_COST");
			m_townHallUpgradeEasyAttackCount = GetIntValue("TH_UPGRADE_EASY_ATTACK_COUNT");
			m_supportCreatorValidSeconds = 86400 * GetIntValue("SUPPORT_CREATOR_VALID_DAYS");
			m_clanTagCount = GetIntValue("CLAN_TAG_COUNT");
			m_recruitRecommenderOptInSeconds = 3600 * GetIntValue("RECRUIT_RECOMMENDER_OPT_IN_HOURS");
			m_arrangeWarCooldown = GetIntValue("ARRANGE_WAR_COOLDOWN");
			m_clanMailCooldown = GetIntValue("CLAN_MAIL_COOLDOWN");
			m_replayShareCooldown = GetIntValue("REPLAY_SHARE_COOLDOWN");
			m_elderKickCooldown = GetIntValue("ELDER_KICK_COOLDOWN");
			m_challengeCooldown = GetIntValue("CHALLENGE_COOLDOWN");
			m_enablePresetsTownHallLevel = GetIntValue("ENABLE_PRESETS_TH_LEVEL") - 1;
			m_maxAllianceFeedbackMessageLength = GetIntValue("MAX_ALLIANCE_FEEDBACK_MESSAGE_LENGTH");
			m_maxAllianceMailLength = GetIntValue("MAX_ALLIANCE_MAIL_LENGTH");
			m_maxMessageLength = GetIntValue("MAX_MESSAGE_LENGTH");
			m_tallGrassRespawnSecs = GetIntValue("TALLGRASS_RESPAWN_SECONDS");
			m_enableNameChangeTownHallLevel = GetIntValue("ENABLE_NAME_CHANGE_TH_LEVEL") - 1;
			m_village2FirstVictoryTrophies = GetIntValue("VILLAGE2_FIRST_VICTORY_TROPHIES");
			m_village2FirstVictoryGold = GetIntValue("VILLAGE2_FIRST_VICTORY_GOLD");
			m_village2FirstVictoryElixir = GetIntValue("VILLAGE2_FIRST_VICTORY_ELIXIR");
			m_duelLootLimitFreeSpeedUps = GetIntValue("DUEL_LOOT_LIMIT_FREE_SPEEDUPS");
			m_newbieProtectionLevel = GetIntValue("NEWBIE_PROTECTION_LEVEL");
			m_allianceLevelCapitalUnlocks = GetIntValue("ALLIANCE_LEVEL_CAPITAL_UNLOCKS");
			m_minTownHallLevelForCapital = GetIntValue("MIN_TH_LEVEL_FOR_CAPITAL");
			m_maxMedals = GetIntValue("MAX_MEDALS");
			m_progressTrackEventTokenMaxAmount = GetIntValue("PROGRESS_TRACK_EVENT_TOKEN_MAX_AMOUNT");
			m_progressTrackEventResourceMaxAmount = GetIntValue("PROGRESS_TRACK_EVENT_RESOURCE_MAX_AMOUNT");
			m_darkElixirToElixirValueMultiplier = GetIntValue("DARK_ELIXIR_TO_ELIXIR_VALUE_MULTIPLIER");
			m_medalGemConversionPct = GetIntValue("MEDAL_GEM_CONVERSION_PCT");
			m_maxCapitalReward = GetIntValue("MAX_CAPITAL_REWARD");
			m_defensiveCapitalRewardDenominator = GetIntValue("DEFENSIVE_CAPITAL_REWARD_DENOMINATOR");
			m_oldCapitalScoreWeightPercentage = GetIntValue("OLD_CAPITAL_SCORE_WEIGHT_PERCENTAGE");
			m_maxCapitalOffensiveRewardPerAttack = GetIntValue("MAX_CAPITAL_OFFENSIVE_REWARD_PER_ATTACK");
			m_maxCapitalAverageLootPerAttack = GetIntValue("MAX_CAPITAL_AVERAGE_LOOT_PER_ATTACK");
			m_capitalAttackBonusMultiplier = GetIntValue("CAPITAL_ATTACK_BONUS_MULTIPLIER");
			m_capitalAttackBonusScaleByRemainingHitpoints = GetBoolValue("CAPITAL_ATTACK_BONUS_SCALE_BY_REMAINING_HITPOINTS");
			m_capitalRewardGemConversionPct = GetIntValue("CAPITAL_REWARD_GEM_CONVERSION_PCT");
			m_useSiegeInPresets = GetBoolValue("USE_SIEGE_IN_PRESETS");
			m_cleanUpPresetArmiesFromCalendarUnits = GetBoolValue("CLEAN_UP_PRESET_ARMIES_FROM_CALENDAR_UNITS");
			m_cleanUpCalendarUnits = GetBoolValue("CLEAN_UP_CALENDAR_UNITS");
			m_cleanUpAllianceUnits = GetBoolValue("CLEAN_UP_ALLIANCE_UNITS");
			m_maxActiveSuperLicences = GetIntValue("MAX_ACTIVE_SUPER_LICENCES");
			m_minTownHallLevelForSuperLicences = GetIntValue("MIN_TH_LEVEL_FOR_SUPER_LICENCES");
			m_villagersCooldownTime = GetIntValue("VILLAGERS_COOLDOWN_TIME");
			m_npcChallengeTestEnabled = GetBoolValue("NPC_CHALLENGE_TEST_ENABLED");
			m_useStarBonus = GetBoolValue("USE_STAR_BONUS");
			m_maxTroopDonationCount = GetIntValue("MAX_TROOP_DONATION_COUNT");
			m_maxSpellDonationCount = GetIntValue("MAX_SPELL_DONATION_COUNT");
			m_maxSiegeDonationCount = GetIntValue("MAX_SIEGE_DONATION_COUNT");
			// LogicGlobals::createReferencesCustom (0x100A39044). The duration tables are in minutes.
			m_allianceWarNumAttacks = GetIntValue("ALLIANCE_WAR_NUM_ATTACKS");
			m_allianceWarPreparationDuration = GetIntValue("ALLIANCE_WAR_PREPARATION_DURATION");
			m_allianceWarAttackDuration = GetIntValue("ALLIANCE_WAR_ATTACK_DURATION");
			m_allianceWarAttackWinExpMultiplier = GetIntValue("ALLIANCE_WAR_ATTACK_WIN_EXP_MULTIPLIER");
			m_allianceWarLootBonusPercentWin = GetIntValue("ALLIANCE_WAR_LOOT_BONUS_PERCENT_WIN");
			m_allianceWarLootBonusPercentLose = GetIntValue("ALLIANCE_WAR_LOOT_BONUS_PERCENT_LOSE");
			m_allianceWarLootBonusPercentDraw = GetIntValue("ALLIANCE_WAR_LOOT_BONUS_PERCENT_DRAW");
			m_allianceWarStarsBonusPercent = GetIntArray("ALLIANCE_WAR_STARS_BONUS_PERCENT");
			m_allianceWarStarsBonusExp = GetIntArray("ALLIANCE_WAR_STARS_BONUS_EXP");
			m_allianceWarWinBonusExp = GetIntValue("ALLIANCE_WAR_WIN_BONUS_EXP");
			m_allowWarPracticeAttacks = GetBoolValue("ALLOW_WAR_PRACTICE_ATTACKS");
			m_warTieBreakingMode = GetIntValue("WAR_TIE_BREAKING_MODE");
			m_warExpAvailable = GetBoolValue("WAR_EXP_AVAILABLE");
			m_warBasesLockedDuringPreparation = GetBoolValue("WAR_BASES_LOCKED_DURING_PREPARATION");
			m_endWarIfNoAttacksLeft = GetBoolValue("END_WAR_IF_NO_ATTACKS_LEFT");
			m_publishWarLogByDefault = GetBoolValue("PUBLISH_WAR_LOG_BY_DEFAULT");
			m_fixWarPrepBuildingVisibility = GetBoolValue("FIX_WAR_PREP_BUILDING_VISIBILITY");
			m_useArrangedWars = GetBoolValue("USE_ARRANGED_WARS");
			m_arrangedWarItemsFirstXItemsNotInProduction = GetIntValue("ARRANGED_WAR_ITEMS_FIRST_X_ITEMS_NOT_IN_PRODUCTION");
			m_arrangedWarDurationsMinutes = GetIntArray("ARRANGED_WAR_DURATIONS_MINUTES");
			m_arrangedWarPreparationDurationsMinutes = GetIntArray("ARRANGED_WAR_PREPARATION_DURATIONS_MINUTES");
			m_useAllianceWarsXpByStrength = GetBoolValue("USE_ALLIANCE_WARS_XP_BY_STRENGTH");
			m_maxFriendlyWarOpenChallengesAtSameTime = GetIntValue("MAX_FRIENDLY_WAR_OPEN_CHALLENGES_AT_SAME_TIME");
			m_maxWarCallsForPlayer = GetIntValue("MAX_WAR_CALLS_FOR_PLAYER");
			m_maxWarCallsForTarget = GetIntValue("MAX_WAR_CALLS_FOR_TARGET");
			m_enableWarDonationXp = GetBoolValue("ENABLE_WAR_DONATION_XP");

			if (m_arrangedWarDurationsMinutes.Length == 0)
				Debugger.Warning("ARRANGED_WAR_DURATIONS_MINUTES is not defined in Globals.csv");
			if (m_arrangedWarItemsFirstXItemsNotInProduction >= m_arrangedWarDurationsMinutes.Length)
				Debugger.Warning("ARRANGED_WAR_DURATIONS_MINUTES smaller than ARRANGED_WAR_ITEMS_FIRST_X_ITEMS_NOT_IN_PRODUCTION in Globals.csv");
			if (m_arrangedWarItemsFirstXItemsNotInProduction >= m_arrangedWarPreparationDurationsMinutes.Length)
				Debugger.Warning("ARRANGED_WAR_PREPARATION_DURATIONS_MINUTES smaller than ARRANGED_WAR_ITEMS_FIRST_X_ITEMS_NOT_IN_PRODUCTION in Globals.csv");
			if (m_arrangedWarPreparationDurationsMinutes.Length == 0)
				Debugger.Warning("ARRANGED_WAR_PREPARATION_DURATIONS_MINUTES is not defined in Globals.csv");

			m_darkSpellDonationXP = GetIntValue("DARK_SPELL_DONATION_XP");
			m_starBonusCooldownMinutes = GetIntValue("STAR_BONUS_COOLDOWN_MINUTES");
			m_clanCastleRadius = GetIntValue("CLAN_CASTLE_RADIUS") << 9;
			m_clanDefenderSearchRadius = GetIntValue("CASTLE_DEFENDER_SEARCH_RADIUS");
			m_bunkerSearchTime = GetIntValue("BUNKER_SEARCH_TIME");
			m_airWardenTargetedEffectOffset = (GetIntValue("AIR_WARDEN_TARGETED_EFFECT_OFFSET") << 9) / 100;
			m_maxSpawnDistance = (GetIntValue("MAX_SPAWN_DISTANCE") << 9) / 100;
			m_maxSpawnDistanceCapital = (GetIntValue("MAX_SPAWN_DISTANCE_CAPITAL") << 9) / 100;
			m_tornadoSiegeForceTier = GetIntValue("TORNADO_SIEGE_FORCE_TIER");
			m_applyActiveSpellsForDeployedTroops = GetBoolValue("APPLY_ACTIVE_SPELLS_FOR_DEPLOYED_TROOPS");
			m_forceNewTargetJumpMaxNoise = GetIntValue("FORCE_NEW_TARGET_JUMP_MAX_NOISE");
			m_reviveMaxHitpoints = GetIntValue("REVIVE_MAX_HITPOINTS");
			m_petSpawnDelay = GetIntValue("PET_SPAWN_DELAY");
			m_newbieShieldHours = GetIntValue("NEWBIE_SHIELD_HOURS");
			m_lootCartReengagementMinSecs = 60 * GetIntValue("LOOT_CART_REENGAGEMENT_MINUTES_MIN");
			m_lootCartReengagementMaxSecs = 60 * GetIntValue("LOOT_CART_REENGAGEMENT_MINUTES_MAX");
			m_battlePassMinTownHall = GetIntValue("BATTLE_PASS_MIN_TOWN_HALL");
			m_progressTrackEventEndNotificationPeriodHours = GetIntValue("PROGRESS_TRACK_EVENT_END_NOTIFICATION_PERIOD_HOURS");
			m_progressTrackEventTokenGoldConversionMultiplier = GetIntValue("PROGRESS_TRACK_EVENT_TOKEN_GOLD_CONVERSION_MULTIPLIER");
			m_clanGamesMinTownHall = GetIntValue("CLAN_GAMES_MIN_TOWN_HALL");
			m_clanGamesTrashCooldownSkipCostPercentage = GetIntValue("CLAN_GAMES_TRASH_COOLDOWN_SKIP_COST_PCT");
			m_clanGamesMaxTrashCooldown = GetIntValue("CLAN_GAMES_MAX_TRASH_COOLDOWN");
			m_clanGamesTrashCooldownIncrement = GetIntValue("CLAN_GAMES_TRASH_COOLDOWN_INCREMENT");
			m_clanGamesInitialTrashCooldown = GetIntValue("CLAN_GAMES_INITIAL_TRASH_COOLDOWN");
			m_clanGamesTimeBeforeEndLastTask = GetIntValue("CLAN_GAMES_TIME_BEFORE_END_LAST_TASK");
			m_clanGamesDelayAfterEndForScore = GetIntValue("CLAN_GAMES_DELAY_AFTER_END_FOR_SCORE");
			m_clanGamesAutoExpireRewardsOnTimeLimit = GetBoolValue("CLAN_GAMES_AUTO_EXPIRE_REWARDS_ON_TIME_LIMIT");
			m_clanGamesAutoExpireRewardsOnNewGames = GetBoolValue("CLAN_GAMES_AUTO_EXPIRE_REWARDS_ON_NEW_GAMES");
			m_clanGamesMaxTimeAfterEventForRewards = GetIntValue("CLAN_GAMES_MAX_TIME_AFTER_EVENT_FOR_REWARDS");
			m_battlePassTierSkipCost = GetIntValue("BATTLE_PASS_TIER_SKIP_COST");
			m_battlePassStartingSeasonBankSize = GetIntValue("BATTLE_PASS_STARTING_SEASON_BANK_SIZE");
			m_battlePassStartingBuilderSeasonBankSize = GetIntValue("BATTLE_PASS_STARTING_BUILDER_SEASON_BANK_SIZE");
			m_battlePassRepurchaseRewardMaxDaysAfterLast = GetIntValue("BATTLE_PASS_REPURCHASE_REWARD_MAX_DAYS_AFTER_LAST");
			m_battlePassRepurchaseRewardExtraPoints = GetIntValue("BATTLE_PASS_REPURCHASE_REWARD_EXTRA_POINTS");
			m_battlePassAutoProgressImpossibleTasks = GetBoolValue("BATTLE_PASS_AUTO_PROGRESS_IMPOSSIBLE_TASKS");
			m_battlePassResourceRewardAltGems = GetIntValue("BATTLE_PASS_RESOURCE_REWARD_ALT_GEMS");
			m_battlePassStartBonusMinDaysLeft = GetIntValue("BP_START_BONUS_MIN_DAYS_LEFT");
			m_battlePassStartBonusMaxDaysLeft = GetIntValue("BP_START_BONUS_MAX_DAYS_LEFT");
			m_battlePassStartBonusMinPercentage = GetIntValue("BP_START_BONUS_MIN_PERCENTAGE");
			m_battlePassStartBonusMaxPercentage = GetIntValue("BP_START_BONUS_MAX_PERCENTAGE");
			m_minAbsenceTriggerReengagementSeconds = 86400 * GetIntValue("MIN_ABSENCE_TRIGGER_REENGAGEMENT_DAYS");
			m_maxAbsenceReengagementScalingSeconds = 86400 * GetIntValue("MAX_ABSENCE_REENGAGEMENT_SCALING_DAYS");
			m_minTimeTriggerReengagementSeconds = 86400 * GetIntValue("MIN_TIME_TRIGGER_REENGAGEMENT_DAYS");
			m_minReengagementScaling = GetIntValue("MIN_REENGAGEMENT_SCALING");
			m_minReengagementTownHall = GetIntValue("MIN_REENGAGEMENT_TOWN_HALL");
			m_reengagementTrainingBoostSeconds = 3600 * GetIntValue("REENGAGEMENT_TRAINING_BOOST_HOURS");
			m_reengagementStarBonusBoostSeconds = 86400 * GetIntValue("REENGAGEMENT_STAR_BONUS_BOOST_DAYS");
			m_reengagementVillageGuardSeconds = 3600 * GetIntValue("REENGAGEMENT_VILLAGE_GUARD_HOURS");
			m_reengagementTrophyDecayPercentage = GetIntValue("REENGAGEMENT_TROPHY_DECAY_PERCENTAGE");
			m_reengagementPvpVeryEasyAttackCount = GetIntValue("REENGAGEMENT_PVP_VERY_EASY_ATTACK_COUNT");
			m_reengagementPvpEasyAttackCount = GetIntValue("REENGAGEMENT_PVP_EASY_ATTACK_COUNT");
			m_reengagementReinforcementCountdown = GetIntValue("REENGAGEMENT_REINFORCEMENT_COUNTDOWN");
			m_reengagementReinforcementMaxHousingFilled = GetIntValue("REENGAGEMENT_REINFORCEMENT_MAX_HOUSING_FILLED");
			m_autoReturnMainVillageSeconds = 86400 * GetIntValue("AUTO_RETURN_MAIN_VILLAGE_DAYS");
			m_useReengagementEvent = GetBoolValue("USE_REENGAGEMENT_EVENT");
			m_useFallbackReengagement = GetBoolValue("USE_FALLBACK_REENGAGEMENT");
			m_revokeAllowNegativeResources = GetBoolValue("REVOKE_ALLOW_NEGATIVE_RESOURCES");
			m_revokeAllowNegativeBoosters = GetBoolValue("REVOKE_ALLOW_NEGATIVE_BOOSTERS");
			m_eventRewardOverflowAllowed = GetBoolValue("EVENT_REWARD_OVERFLOW_ALLOWED");
			m_canMemberEditWarToolsNotes = GetBoolValue("CAN_MEMBER_EDIT_WAR_TOOLS_NOTES");
			m_canElderEditWarToolsNotes = GetBoolValue("CAN_ELDER_EDIT_WAR_TOOLS_NOTES");
			m_useWarTools = GetBoolValue("USE_WAR_TOOLS");
			m_enableTrader = GetBoolValue("ENABLE_TRADER");
			m_supportCreatorEnabled = GetBoolValue("SUPPORT_CREATOR_ENABLED");
			m_enableChatTagging = GetBoolValue("ENABLE_CHAT_TAGGING");
			m_warMaxExcludeMembers = GetIntValue("WAR_MAX_EXCLUDE_MEMBERS");
			m_shieldTriggerPercentageHousingSpace = GetIntValue("SHIELD_TRIGGER_PERCENTAGE_HOUSING_SPACE");
			m_defaultDefenseVillageGuard = GetIntValue("DEFAULT_DEFENSE_VILLAGE_GUARD");
			m_minerTargetRandPercentage = GetIntValue("MINER_TARGET_RAND_P");
			m_minerSpeedRandPercentage = GetIntValue("MINER_SPEED_RAND_P");
			m_minerHideTime = GetIntValue("MINER_HIDE_TIME");
			m_minerHideTimeRandom = GetIntValue("MINER_HIDE_TIME_RANDOM");

			if (m_minerHideTimeRandom <= 0)
			{
				m_minerHideTimeRandom = 1;
			}

			m_townHallLootPercentage = GetIntValue("TOWN_HALL_LOOT_PERCENTAGE");
			m_charVsCharRandomDistanceLimit = (GetIntValue("CHAR_VS_CHAR_RANDOM_DIST_LIMIT") << 9) / 100;
			m_charVsCharRadiusForAttacker = GetIntValue("CHAR_VS_CHAR_RADIUS_FOR_ATTACKER") << 9;
			m_hiddenBuildingAppearDestructionPercentage = GetIntValue("HIDDEN_BUILDING_APPEAR_DESTRUCTION_PERCENTAGE");
			m_heroRageMultiplier = GetIntValue("HERO_RAGE_MULTIPLIER");
			m_heroRageSpeedMultiplier = GetIntValue("HERO_RAGE_SPEED_MULTIPLIER");
			m_wallCostBase = GetIntValue("WALL_COST_BASE");

			if (m_wallCostBase > 1500)
			{
				Debugger.Warning("WALL_COST_BASE is too big");
				m_wallCostBase = 1500;
			}
			else if (m_wallCostBase < 100)
			{
				m_wallCostBase = 100;
			}

			if (m_bunkerSearchTime < 100)
			{
				Debugger.Warning("m_bunkerSearchTime too small");
			}

			if (m_townHallLootPercentage != -1 && m_townHallLootPercentage > 100)
			{
				Debugger.Error("globals.csv: Invalid loot percentage!");
			}

			m_clockTowerBoostMultiplier = GetIntValue("CLOCK_TOWER_BOOST_MULTIPLIER");
			m_resourceProductionBoostMultiplier = GetIntValue("RESOURCE_PRODUCTION_BOOST_MULTIPLIER");
			m_spellTrainingCostMultiplier = GetIntValue("SPELL_TRAINING_COST_MULTIPLIER");
			m_spellSpeedUpCostMultiplier = GetIntValue("SPELL_SPEED_UP_COST_MULTIPLIER");
			m_heroHealthSpeedUpCostMultipler = GetIntValue("HERO_HEALTH_SPEED_UP_COST_MULTIPLIER");
			m_troopRequestSpeedUpCostMultiplier = GetIntValue("TROOP_REQUEST_SPEED_UP_COST_MULTIPLIER");
			m_troopTrainingCostMultiplier = GetIntValue("TROOP_TRAINING_COST_MULTIPLIER");
			m_speedUpBoostCooldownCostMultiplier = GetIntValue("SPEEDUP_BOOST_COOLDOWN_COST_MULTIPLIER");
			m_clockTowerSpeedUpMultiplier = GetIntValue("CLOCK_TOWER_SPEEDUP_MULTIPLIER");
			m_barracksBoostMultiplier = GetIntValue("BARRACKS_BOOST_MULTIPLIER");
			m_barracksBoostNewMultiplier = GetIntValue("BARRACKS_BOOST_MULTIPLIER_NEW");
			m_spellFactoryBoostNewMultiplier = GetIntValue("SPELL_FACTORY_BOOST_MULTIPLIER_NEW");
			m_spellFactoryBoostMultiplier = GetIntValue("SPELL_FACTORY_BOOST_MULTIPLIER");
			m_heroRestBoostMultiplier = GetIntValue("HERO_REST_BOOST_MULTIPLIER");
			m_buildCancelMultiplier = GetIntValue("BUILD_CANCEL_MULTIPLIER");
			m_heroUpgradeCancelMultiplier = GetIntValue("HERO_UPGRADE_CANCEL_MULTIPLIER");
			m_spellHousingCostMultiplier = GetIntValue("SPELL_HOUSING_COST_MULTIPLIER");
			m_unitHousingCostMultiplier = GetIntValue("UNIT_HOUSING_COST_MULTIPLIER");
			m_heroHousingCostMultiplier = GetIntValue("HERO_HOUSING_COST_MULTIPLIER");
			m_allianceUnitHousingCostMultiplier = GetIntValue("ALLIANCE_UNIT_HOUSING_COST_MULTIPLIER");
			m_petHousingCostMultiplier = GetIntValue("PET_HOUSING_COST_MULTIPLIER");
			m_unitHousingCostMultiplierForTotal = GetIntValue("UNIT_HOUSING_COST_MULTIPLIER_FOR_TOTAL");
			m_spellHousingCostMultiplierForTotal = GetIntValue("SPELL_HOUSING_COST_MULTIPLIER_FOR_TOTAL");
			m_heroHousingCostMultiplierForTotal = GetIntValue("HERO_HOUSING_COST_MULTIPLIER_FOR_TOTAL");
			m_allianceUnitHousingCostMultiplierForTotal = GetIntValue("ALLIANCE_UNIT_HOUSING_COST_MULTIPLIER_FOR_TOTAL");
			m_bookmarksMaxAlliances = GetIntValue("BOOKMARKS_MAX_ALLIANCES");
			m_layoutSlot2THLevel = GetIntValue("LAYOUT_SLOT_2_TH_LEVEL") - 1;
			m_layoutSlot3THLevel = GetIntValue("LAYOUT_SLOT_3_TH_LEVEL") - 1;
			m_layoutSlot2THLevelVillage2 = GetIntValue("LAYOUT_SLOT_2_TH_LEVEL_VILLAGE2") - 1;
			m_layoutSlot3THLevelVillage2 = GetIntValue("LAYOUT_SLOT_3_TH_LEVEL_VILLAGE2") - 1;
			m_scoreMultiplierOnAttackLose = GetIntValue("SCORE_MULTIPLIER_ON_ATTACK_LOSE");
			m_eloOffsetDampeningFactor = GetIntValue("ELO_OFFSET_DAMPENING_FACTOR");
			m_eloOffsetDampeningLimit = GetIntValue("ELO_OFFSET_DAMPENING_LIMIT");
			m_eloOffsetDampeningScoreLimit = GetIntValue("ELO_OFFSET_DAMPENING_SCORE_LIMIT");
			m_starBonusStarCount = GetIntValue("STAR_BONUS_STAR_COUNT");
			m_lootCartEnabledForTH = GetIntValue("LOOT_CART_ENABLED_FOR_TH");
			m_lootCartDefensePercentage = GetIntValue("LOOT_CART_DEFENSE_PERCENTAGE");
			m_warLootPercentage = GetIntValue("WAR_LOOT_PERCENTAGE");
			if ((uint)m_warLootPercentage > 100)
				Debugger.Error("globals.csv: Invalid war loot percentage!");

			m_blockedAttackPositionPenalty = GetIntValue("BLOCKED_ATTACK_POSITION_PENALTY");
			m_capitalBuildingNoDeployMargin = GetIntValue("CAPITAL_BUILDING_NO_DEPLOY_MARGIN");
			m_maybeBlockedAttackPositionPenalty = GetIntValue("MAYBE_BLOCKED_ATTACK_POSITION_PENALTY");
			m_temperatureMapVisionMultiplier = GetIntValue("TEMPERATURE_MAP_VISION_MULTIPLIER");
			m_temperatureMapVisionOffset = GetIntValue("TEMPERATURE_MAP_VISION_OFFSET");
			m_maxAttackPositionCircleRadius = GetIntValue("MAX_ATTACK_POSITION_CIRCLE_RADIUS");
			m_undergroundUnitGroundSpeedPercentage = GetIntValue("UNDERGROUND_UNIT_GROUND_SPEED_PERCENTAGE");
			m_targetListSize = GetIntValue("TARGET_LIST_SIZE");

			if (m_targetListSize <= 2)
			{
				Debugger.Error("TARGET_LIST_SIZE too small");
			}

			m_heroStopTime = GetIntValue("HERO_STOP_TIME");
			m_delayBetweenStages = GetIntValue("DELAY_BETWEEN_STAGES");
			m_armyReadyCapacityLeft = GetIntValue("ARMY_READY_CAPACITY_LEFT");
			m_minimumChangeForRealBattle = GetIntValue("MINIMUM_CHANGE_FOR_REAL_BATTLE");
			m_boosterHeroPotionAddLevels = GetIntValue("BOOSTER_HERO_POTION_ADD_LEVELS");
			m_useOldReload = GetBoolValue("USE_OLD_RELOAD");
			m_saveSpellState = GetBoolValue("SAVE_SPELL_STATE");
			m_useEffectForDefendingHeroIndicator = GetBoolValue("USE_EFFECT_FOR_DEFENDING_HERO_INDICATOR");
			m_liveReplayOnOwnBaseUnderAttack = GetBoolValue("LIVE_REPLAY_ON_OWN_BASE_UNDER_ATTACK");
			m_battlelogStoresClanCastleTroopsSeparately = GetBoolValue("BATTLELOG_STORES_CLAN_CASTLE_TROOPS_SEPARATELY");
			m_replayRemoveUntriggered = GetBoolValue("REPLAY_REMOVE_UNTRIGGERED");
			m_builderBaseSnapshotSaveHome = GetBoolValue("BUILDER_BASE_SNAPSHOT_SAVE_HOME");
			m_cleanUpBuilderBaseUnits = GetBoolValue("CLEAN_UP_BUILDER_BASE_UNITS");

			m_maxTargetListSize = GetIntValue("MAX_TARGET_LIST_SIZE");

			if (m_maxTargetListSize < m_targetListSize)
			{
				Debugger.Error("MAX_TARGET_LIST_SIZE too small");
			}

			m_extraTargetPathCostPenalty = GetIntValue("EXTRA_TARGET_PATH_COST_PENALTY") << 9;
			m_infernoDragonBeamCooldownTime = GetIntValue("INFERNO_DRAGON_BEAM_COOLDOWN_TIME");
			m_allowRepairAfterDamageTicks = GetIntValue("ALLOW_REPAIR_AFTER_DAMAGE_TICKS");
			m_forceNewTargetDefaultMaxNoise = GetIntValue("FORCE_NEW_TARGET_DEFAULT_MAX_NOISE");
			m_forceNewTargetTeslaMaxNoise = GetIntValue("FORCE_NEW_TARGET_TESLA_MAX_NOISE");
			m_cloneHealerWeightPercent = GetIntValue("CLONE_HEALER_WEIGHT_PERCENT");
			m_movementOverrideCooldownMS = GetIntValue("MOVEMENT_OVERRIDE_COOLDOWN_MS");
			m_constantHitBoxRadiusForFlyingUnits = GetBoolValue("CONSTANT_HIT_BOX_RADIUS_FOR_FLYING_UNITS");
			m_stickToTargetedBuildingWhenForcingRetarget = GetBoolValue("STICK_TO_TARGETED_BUILDING_WHEN_FORCING_RETARGET");
			m_wardenWaitsForGroupRetargeting = GetBoolValue("WARDEN_WAITS_FOR_GROUP_RETARGETING");

			m_wallBreakerSmartCountLimit = GetIntValue("WALL_BREAKER_SMART_CNT_LIMIT");
			m_wallBreakerSmartRadius = (GetIntValue("WALL_BREAKER_SMART_RADIUS") << 9) / 100;
			m_wallBreakerSmartRetargetLimit = GetIntValue("WALL_BREAKER_SMART_RETARGET_LIMIT");
			m_selectedWallTime = GetIntValue("SELECTED_WALL_TIME");
			m_allianceAlertRadius = (GetIntValue("ALLIANCE_ALERT_RADIUS") << 9) / 100;
			m_alertOnlyWhenCloseEnough = GetBoolValue("ALERT_ONLY_WHEN_CLOSE_ENOUGH");
			m_forgetTargetTime = GetIntValue("FORGET_TARGET_TIME");

			if (m_forgetTargetTime < 5000)
			{
				Debugger.Warning("FORGET_TARGET_TIME is too small");
				m_forgetTargetTime = 5000;
			}

			m_shrinkSpellDurationSeconds = GetIntValue("SHRINK_SPELL_DURATION_SECONDS");

			m_useTroopWalksOutFromTraining = GetBoolValue("USE_TROOP_WALKS_OUT_FROM_TRAINING");
			m_doMigrationFromOldTrainingToNew = GetBoolValue("DO_MIGRATION_FROM_OLD_TRAINING_TO_NEW");
			m_commandRateLimiterSupport = GetBoolValue("CRL_SUPPORT");
			m_useVillageObjects = GetBoolValue("USE_VILLAGE_OBJECTS");
			m_useVersusBattle = GetBoolValue("USE_VERSUS_BATTLE");
			m_dragInTraining = GetBoolValue("DRAG_IN_TRAINING");
			m_revertBrokenWarLayouts = GetBoolValue("REVERT_BROKEN_WAR_LAYOUTS");
			m_liveReplayEnabled = GetBoolValue("LIVE_REPLAY_ENABLED");
			m_removeRevengeWhenBattleIsLoaded = GetBoolValue("REMOVE_REVENGE_WHEN_BATTLE_IS_LOADED");
			m_completeConstructionOnlyHome = GetBoolValue("COMPLETE_CONSTRUCTIONS_ONLY_HOME");
			m_useNewSpeedUpCalculation = GetBoolValue("USE_NEW_SPEEDUP_CALCULATION");
			m_clampBuildingTimes = GetBoolValue("CLAMP_BUILDING_TIMES");
			m_clampUpgradesTimes = GetBoolValue("CLAMP_UPGRADE_TIMES");
			m_clampAvatarTimersToMax = GetBoolValue("CLAMP_AVATAR_TIMERS_TO_MAX");
			m_stopBoostPauseWhenBoostTimeZeroOnLoad = GetBoolValue("STOP_BOOST_PAUSE_WHEN_BOOST_TIME_ZERO_ON_LOAD");
			m_fixClanPortalBattleNotEnding = GetBoolValue("FIX_CLAN_PORTAL_BATTLE_NOT_ENDING");
			m_fixMergeOldBarrackBoostPausing = GetBoolValue("FIX_MERGE_OLD_BARRACK_BOOST_PAUSING");
			m_saveVillageObjects = GetBoolValue("SAVE_VILLAGE_OBJECTS");
			m_workerForZeroBuildingTime = GetBoolValue("WORKER_FOR_ZERO_BUILD_TIME");
			m_requireAllBuildingsPlacedForTownHallUpgrade = GetBoolValue("REQUIRE_ALL_BUILDINGS_PLACED_FOR_TOWN_HALL_UPGRADE");
			m_adjustEndSubtickUseCurrentTime = GetBoolValue("ADJUST_END_SUBTICK_USE_CURRENT_TIME");
			m_collectAllResourcesAtOnce = GetBoolValue("COLLECT_ALL_RESOURCES_AT_ONCE");
			m_useSwapBuildings = GetBoolValue("USE_SWAP_BUILDINGS");
			m_treasurySizeBasedOnTawnHall = GetBoolValue("TREASURY_SIZE_BASED_ON_TH");
			m_startInLastUsedVillage = GetBoolValue("START_IN_LAST_USED_VILLAGE");
			m_validateTroopUpgradeLevels = GetBoolValue("VALIDATE_TROOP_UPGRADE_LEVELS");
			m_allowCancelBuildingConstruction = GetBoolValue("ALLOW_CANCEL_BUILDING_CONSTRUCTION");
			m_enableTroopDeletion = GetBoolValue("ENABLE_TROOP_DELETION");
			m_enablePresets = GetBoolValue("ENABLE_PRESETS");
			m_useTownHallLootPenaltyInWar = GetBoolValue("USE_TOWNHALL_LOOT_PENALTY_IN_WAR");
			m_enableNameChange = GetBoolValue("ENABLE_NAME_CHANGE");
			m_enableQuickDonate = GetBoolValue("ENABLE_QUICK_DONATE");
			m_enableQuickDonateWar = GetBoolValue("ENABLE_QUICK_DONATE_WAR");
			m_allowClanCastleDeployOnObstacles = GetBoolValue("ALLOW_CLANCASTLE_DEPLOY_ON_OBSTACLES");
			m_boosterMaxOutHeroes = GetBoolValue("BOOSTER_MAX_OUT_HEROES");
			m_siegeMachineUseDoubleTapDeployFix = GetBoolValue("SIEGE_MACHINE_USE_DOUBLE_TAP_DEPLOY_FIX");
			m_useDeployStep3StarsWarningPopup = GetBoolValue("USE_DEPLOY_STEP_3STARS_WARNING_POPUP");
			m_skeletonOpenClanCastle = GetBoolValue("SKELETON_OPEN_CC");
			m_useTroopRequestSpeedUp = GetBoolValue("USE_TROOP_REQUEST_SPEED_UP");
			m_elixirDonationPerGemMultiplier = GetIntValue("ELIXIR_DONATION_PER_GEM_MULTIPLIER");
			m_darkElixirDonationPerGemMultiplier = GetIntValue("DARK_ELIXIR_DONATION_PER_GEM_MULTIPLIER");
			m_enableRequiredTroopRequest = GetBoolValue("ENABLE_REQUIRED_TROOP_REQUEST");
			m_eloOffsetDampeningEnabled = GetBoolValue("ELO_OFFSET_DAMPENING_ENABLED");
			m_enableLeagues = GetBoolValue("ENABLE_LEAGUES");
			m_revengeGiveLeagueBonus = GetBoolValue("REVENGE_GIVE_LEAGUE_BONUS");
			m_revengeGiveStarBonus = GetBoolValue("REVENGE_GIVE_STAR_BONUS");
			m_allowStarsOverflowInStarBonus = GetBoolValue("ALLOW_STARS_OVERFLOW_IN_STAR_BONUS");
			m_readyForWarAttackCheck = GetBoolValue("READY_FOR_WAR_ATTACK_CHECK");
			m_useMoreAccurateLootCap = GetBoolValue("USE_MORE_ACCURATE_LOOT_CAP");
			m_showNpcLootInStorages = GetBoolValue("SHOW_NPC_LOOT_IN_STORAGES");
			m_showLegendLootInStorages = GetBoolValue("SHOW_LEGEND_LOOT_IN_STORAGES");
			m_useGoblinPracticeStarBugWorkaround = GetBoolValue("USE_GOBLIN_PRACTICE_STAR_BUG_WORKAROUND");
			m_enableDefendingAllianceTroopJump = GetBoolValue("ENABLE_DEFENDING_ALLIANCE_TROOP_JUMP");
			m_useWallWeightsForJumpSpell = GetBoolValue("USE_WALL_WEIGHTS_FOR_JUMP_SPELL");
			m_jumpWhenHitJumpable = GetBoolValue("JUMP_WHEN_HIT_JUMPABLE");
			m_slideAlongObstacles = GetBoolValue("SLIDE_ALONG_OBSTACLES");
			m_siegeMachineSelfDestructOnReachingTarget = GetBoolValue("SIEGE_MACHINE_SELF_DESTRUCT_ON_REACHING_TARGET");
			m_pruneAttackPositionEvaluationPaths = GetBoolValue("PRUNE_ATTACK_POSITION_EVALUATION_PATHS");
			m_pruneMovementPaths = GetBoolValue("PRUNE_MOVEMENT_PATHS");
			m_retargetWhenExitingJumpSpell = GetBoolValue("RETARGET_WHEN_EXITING_JUMP_SPELL");
			m_useHeatMapInAttackPositionSelection = GetBoolValue("USE_HEAT_MAP_IN_ATTACK_POSITION_SELECTION");
			m_useAccurateRoundingForMovement = GetBoolValue("USE_ACCURATE_ROUNDING_FOR_MOVEMENT");
			m_useMoreAttackPositionsOnArcs = GetBoolValue("USE_MORE_ATTACK_POSITIONS_ON_ARCS");
			m_useBlockedSegmentHandling = GetBoolValue("USE_BLOCKED_SEGMENT_HANDLING");
			m_guardPostNotFunctionalUnderUpgrade = GetBoolValue("GUARD_POST_NOT_FUNCTIONAL_UNDER_UGPRADE");
			m_repathDuringFly = GetBoolValue("REPATH_DURING_FLY");
			m_useAttackPosRandomOn1stTarget = GetBoolValue("USE_ATTACK_POS_RANDOM_ON_1ST_TARGET");
			m_valkyriePrefers4Buildings = GetBoolValue("VALKYRIE_PREFERS_4_BUILDINGS");
			m_tighterAttackPosition = GetBoolValue("TIGHTER_ATTACK_POSITION");
			m_allianceTroopsPatrol = GetBoolValue("ALLIANCE_TROOPS_PATROL");
			m_wallBreakerUseRooms = GetBoolValue("WALL_BREAKER_USE_ROOMS");
			m_rememberOriginalTarget = GetBoolValue("REMEMBER_ORIGINAL_TARGET");
			m_ignoreAllianceAlertForNonValidTargets = GetBoolValue("IGNORE_ALLIANCE_ALERT_FOR_NON_VALID_TARGETS");
			m_restartAttackTimerOnAreaDamageTurrets = GetBoolValue("RESTART_ATTACK_TIMER_ON_AREA_DAMAGE_TURRETS");
			m_clearAlertStateIfNoTargetFound = GetBoolValue("CLEAR_ALERT_STATE_IF_NO_TARGET_FOUND");
			m_morePreciseTargetSelection = GetBoolValue("MORE_PRECISE_TARGET_SELECTION");
			m_movingUnitsUseSimpleSelect = GetBoolValue("MOVING_UNITS_USE_SIMPLE_SELECT");
			m_useSmarterHealer = GetBoolValue("USE_SMARTER_HEALER");
			m_usePoisonAvoidance = GetBoolValue("USE_POISON_AVOIDANCE");
			m_removeUntriggeredTesla = GetBoolValue("REMOVE_UNTRIGGERED_TESLA");

			LogicGlobalData allianceCreateRes = GetGlobalData("ALLIANCE_CREATE_RESOURCE");
			m_allianceCreateResourceData = allianceCreateRes != null ? LogicDataTables.GetResourceByName(allianceCreateRes.GetTextValue(), null) : LogicDataTables.GetGoldData();
			LogicGlobalData v2StartUnit = GetGlobalData("VILLAGE2_START_UNIT");
			m_village2StartUnit = v2StartUnit != null ? LogicDataTables.GetCharacterByName(v2StartUnit.GetTextValue(), null) : null;

			m_village2TroopHousingBuildCost = GetIntArray("TROOP_HOUSING_V2_COST");
			m_village2TroopHousingBuildTimeSecs = GetIntArray("TROOP_HOUSING_V2_BUILD_TIME_SECONDS");
			m_reinforcementCampCost = GetIntArray("REINFORCEMENT_CAMP_COST");
			m_attackerScaledKFactors = GetIntArray("ATTACKER_SCALED_K_FACTORS");
			m_defenderScaledKFactors = GetIntArray("DEFENDER_SCALED_K_FACTORS");
			m_unscaledKFactor = GetIntValue("UNSCALED_K_FACTOR");
			m_limitTrophiesOutsideLegends = GetBoolValue("LIMIT_TROPHIES_OUTSIDE_LEGENDS");
			m_enableAutomaticTraining = GetBoolValue("ENABLE_AUTOMATIC_TRAINING");
			m_reinforcementCampBuildTimeSecs = GetIntArray("REINFORCEMENT_CAMP_BUILD_TIME_SECONDS");
			m_lootMultiplierByTownHallDifference = GetIntArray("LOOT_MULTIPLIER_BY_TH_DIFF");
			m_clockTowerBoostSecs = GetIntArray("CLOCK_TOWER_BOOST_MINS", 60);
			m_layoutGemPrices = GetIntArray("LAYOUT_GEM_PRICES");
			m_allianceScoreLimit = GetIntArray("ALLIANCE_SCORE_LIMIT");
			m_shieldHours = GetIntArray("SHIELD_HOURS");
			m_destructionToShield = GetIntArray("DESTRUCTION_TO_SHIELD");

			Debugger.DoAssert(m_shieldHours.Length == m_destructionToShield.Length, string.Empty);
			m_attackShieldReduceHours = GetIntArray("ATTACK_SHIELD_REDUCE_HOURS");
			m_healStackPercent = GetIntArray("HEAL_STACK_PERCENT");
			m_seasonalDefenseStrengthWeights = GetIntArray("SEASONAL_DEFENSE_STRENGTH_WEIGHTS");

			LogicGlobalData leagueBonusPercentageObject = GetGlobalData("LEAGUE_BONUS_PERCENTAGES");

			if (leagueBonusPercentageObject != null)
			{
				m_leagueBonusPercentages = new int[leagueBonusPercentageObject.GetNumberArraySize()];
				m_leagueBonusAltPercentages = new int[leagueBonusPercentageObject.GetNumberArraySize()];

				for (int i = 0; i < m_leagueBonusPercentages.Length; i++)
				{
					m_leagueBonusPercentages[i] = leagueBonusPercentageObject.GetNumberArray(i);
					m_leagueBonusAltPercentages[i] = leagueBonusPercentageObject.GetAltNumberArray(i);
				}
			}
			else
			{
				m_leagueBonusPercentages = new int[0];
				m_leagueBonusAltPercentages = new int[0];
			}

			m_forgeSlotsRequiredTownHall = GetIntArray("FORGE_SLOTS_REQUIRED_TH");
			m_capitalResourceCaps = GetIntArray("CAPITAL_RESOURCE_CAPS");
			m_capitalRewardCaps = GetIntArray("CAPITAL_REWARD_CAPS");
			m_battlePassAutoForgeSlotDiscountPercentage = GetIntValue("BATTLE_PASS_AUTO_FORGE_SLOT_DISCOUNT_PERCENTAGE");
			m_heroSlotCountData = GetGlobalData("TAVERN_LEVEL_TO_HERO_SLOT_COUNT");
			m_heroDefenceAutoHeal = GetBoolValue("HERO_DEFENCE_AUTO_HEAL");
			m_retargetAfterDestroyingWall = GetBoolValue("RETARGET_AFTER_DESTROYING_WALL");
			m_useSmartSpringTraps = GetBoolValue("USE_SMART_SPRING_TRAPS");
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
			return m_freeUnitHousingCapPercentage;
		}

		public int GetFreeHeroHealthCap()
		{
			return m_freeHeroHealthCap;
		}

		public int GetStartingDiamonds()
		{
			return m_startingDiamonds;
		}

		public int GetStartingGold()
		{
			return m_startingGold;
		}

		public int GetStartingElixir()
		{
			return m_startingElixir;
		}

		public int GetStartingGold2()
		{
			return m_startingGold2;
		}

		public int GetStartingElixir2()
		{
			return m_startingElixir2;
		}

		public int GetLiveReplayUpdateFrequencySecs()
		{
			return m_liveReplayFrequencySecs;
		}

		public int GetChallengeBaseSaveCooldown()
		{
			return m_challengeBaseSaveCooldown;
		}

		public int GetPauseBoostsThresholdSeconds()
		{
			return m_pauseBoostsThresholdSeconds;
		}

		public int GetThUpgradeStarBonusBoostMultiplier()
		{
			return m_thUpgradeStarBonusBoostMultiplier;
		}

		public int GetAllianceTroopRequestCooldown()
		{
			return m_allianceTroopRequestCooldown;
		}

		public int GetArrangeWarCooldown()
		{
			return m_arrangeWarCooldown;
		}

		public int GetClanMailCooldown()
		{
			return m_clanMailCooldown;
		}

		public int GetReplayShareCooldown()
		{
			return m_replayShareCooldown;
		}

		public int GetElderKickCooldown()
		{
			return m_elderKickCooldown;
		}

		public int GetAllianceCreateCost()
		{
			return m_allianceCreateCost;
		}

		public int GetClockTowerBoostMultiplier()
		{
			return m_clockTowerBoostMultiplier;
		}

		public int GetResourceProductionBoostMultiplier()
		{
			return m_resourceProductionBoostMultiplier;
		}

		public int GetBoosterDiamondDivider()
		{
			return m_boosterDiamondDivider;
		}

		public int GetUpgradingProductionBuildingSlowdownPercentage()
		{
			return m_upgradingProductionBuildingSlowdownPercentage;
		}

		public int GetMaxArmyBoosterCost()
		{
			return m_maxArmyBoosterCost;
		}

		public int GetMaxArmyBoosterSecs()
		{
			return m_maxArmyBoosterSecs;
		}

		public int GetBuildersBoosterSecs()
		{
			return m_buildersBoosterSecs;
		}

		public int GetBuildersBoosterSpeedUp()
		{
			return m_buildersBoosterSpeedUp;
		}

		/// <summary>The Town Hall level, counted from 0, that opens each slot of the forge.</summary>
		public int[] GetForgeSlotsRequiredTownHall()
		{
			return m_forgeSlotsRequiredTownHall;
		}

		public int GetBattlePassAutoForgeSlotDiscountPercentage()
		{
			return m_battlePassAutoForgeSlotDiscountPercentage;
		}

		public int[] GetCapitalResourceCaps()
		{
			return m_capitalResourceCaps;
		}

		public int[] GetCapitalRewardCaps()
		{
			return m_capitalRewardCaps;
		}

		public int GetClockTowerBoosterSecs()
		{
			return m_clockTowerBoosterSecs;
		}

		public int GetHeroPotionBoosterSecs()
		{
			return m_heroPotionBoosterSecs;
		}

		public int GetLaboratoryBoosterSecs()
		{
			return m_laboratoryBoosterSecs;
		}

		public int GetLaboratoryBoosterSpeedUp()
		{
			return m_laboratoryBoosterSpeedUp;
		}

		public int GetPetShopBoosterSecs()
		{
			return m_petShopBoosterSecs;
		}

		public int GetPetShopBoosterSpeedUp()
		{
			return m_petShopBoosterSpeedUp;
		}

		public int GetResourceProductionBoostSecs()
		{
			return m_resourceProductionBoostSecs;
		}

		public int GetSpellFactoryBoostMultiplier()
		{
			return m_spellFactoryBoostMultiplier;
		}

		public int GetSpellFactoryBoostNewMultiplier()
		{
			return m_spellFactoryBoostNewMultiplier;
		}

		public int GetSpellFactoryBoostSecs()
		{
			return m_spellFactoryBoostSecs;
		}

		public int GetBarracksBoostNewMultiplier()
		{
			return m_barracksBoostNewMultiplier;
		}

		public int GetBarracksBoostMultiplier()
		{
			return m_barracksBoostMultiplier;
		}

		public int GetBuildCancelMultiplier()
		{
			return m_buildCancelMultiplier;
		}

		public int GetHeroUpgradeCancelMultiplier()
		{
			return m_heroUpgradeCancelMultiplier;
		}

		public int GetBarracksBoostSecs()
		{
			return m_barracksBoostSecs;
		}

		public int GetClockTowerBoostCooldownSecs()
		{
			return m_clockTowerBoostCooldownSecs;
		}

		public int GetHeroRestBoostSecs()
		{
			return m_heroRestBoostSecs;
		}

		public int GetClampLongTimeStampsToDays()
		{
			return m_clampLongTimeStampsToDays;
		}

		public int GetObstacleRespawnSecs()
		{
			return m_obstacleRespawnSecs;
		}

		public int GetBuilderBaseObstacleRespawnSecs()
		{
			return m_builderBaseObstacleRespawnSecs;
		}

		public int GetTallGrassRespawnSecs()
		{
			return m_tallGrassRespawnSecs;
		}

		public int GetObstacleMaxCount()
		{
			return m_obstacleMaxCount;
		}

		public int GetNewTrainingBoostBarracksCost()
		{
			return m_newTrainingBoostBarracksCost;
		}

		public int GetNewTrainingBoostLaboratoryCost()
		{
			return m_newTrainingBoostLaboratoryCost;
		}

		public int GetUnitHousingCostMultiplierForTotal()
		{
			return m_unitHousingCostMultiplierForTotal;
		}

		public int GetSpellHousingCostMultiplierForTotal()
		{
			return m_spellHousingCostMultiplierForTotal;
		}

		public int GetHeroHousingCostMultiplierForTotal()
		{
			return m_heroHousingCostMultiplierForTotal;
		}

		public int GetAllianceUnitHousingCostMultiplierForTotal()
		{
			return m_allianceUnitHousingCostMultiplierForTotal;
		}

		public int GetPersonalBreakLimitSeconds()
		{
			return m_personalBreakLimitSeconds;
		}

		public int GetNewbieProtectionLevel()
		{
			return m_newbieProtectionLevel;
		}

		public int GetAllianceLevelCapitalUnlocks()
		{
			return m_allianceLevelCapitalUnlocks;
		}

		public int GetMinTownHallLevelForCapital()
		{
			return m_minTownHallLevelForCapital;
		}

		public int GetDarkElixirToElixirValueMultiplier()
		{
			return m_darkElixirToElixirValueMultiplier;
		}

		public int GetProgressTrackEventTokenMaxAmount()
		{
			return m_progressTrackEventTokenMaxAmount;
		}

		public int GetProgressTrackEventResourceMaxAmount()
		{
			return m_progressTrackEventResourceMaxAmount;
		}

		public int GetMaxMedals()
		{
			return m_maxMedals;
		}

		public int GetDefensiveCapitalRewardDenominator()
		{
			return m_defensiveCapitalRewardDenominator;
		}

		public int GetOldCapitalScoreWeightPercentage()
		{
			return m_oldCapitalScoreWeightPercentage;
		}

		public int GetMaxCapitalOffensiveRewardPerAttack()
		{
			return m_maxCapitalOffensiveRewardPerAttack;
		}

		public int GetMaxCapitalAverageLootPerAttack()
		{
			return m_maxCapitalAverageLootPerAttack;
		}

		public int GetCapitalAttackBonusMultiplier()
		{
			return m_capitalAttackBonusMultiplier;
		}

		public bool GetCapitalAttackBonusScaleByRemainingHitpoints()
		{
			return m_capitalAttackBonusScaleByRemainingHitpoints;
		}

		public int GetMaxCapitalReward()
		{
			return m_maxCapitalReward;
		}

		public bool CleanUpPresetArmiesFromCalendarUnits()
		{
			return m_cleanUpPresetArmiesFromCalendarUnits;
		}

		public bool CleanUpCalendarUnits()
		{
			return m_cleanUpCalendarUnits;
		}

		public bool CleanUpAllianceUnits()
		{
			return m_cleanUpAllianceUnits;
		}

		public int GetMaxActiveSuperLicences()
		{
			return m_maxActiveSuperLicences;
		}

		public int GetMinTownHallLevelForSuperLicences()
		{
			return m_minTownHallLevelForSuperLicences;
		}

		public int GetVillagersCooldownTime()
		{
			return m_villagersCooldownTime;
		}

		public bool UseSiegeInPresets()
		{
			return m_useSiegeInPresets;
		}

		public bool IsNpcChallengeTestEnabled()
		{
			return m_npcChallengeTestEnabled;
		}

		public bool UseStarBonus()
		{
			return m_useStarBonus;
		}

		public int GetMedalsConvertedToGems(int count)
		{
			int percentage = m_medalGemConversionPct * count;

			return count > 0 && percentage > -100 && percentage < 100 ? 1 : percentage / 100;
		}

		public int GetCapitalRewardConvertedToGems(int count)
		{
			int percentage = m_capitalRewardGemConversionPct * count;

			return count > 0 && percentage > -100 && percentage < 100 ? 1 : percentage / 100;
		}

		public int GetMaxTroopDonationCount()
		{
			return m_maxTroopDonationCount;
		}

		public int GetMaxSpellDonationCount()
		{
			return m_maxSpellDonationCount;
		}

		public int GetMaxSiegeDonationCount()
		{
			return m_maxSiegeDonationCount;
		}

		public int GetAllianceWarPreparationDuration()
		{
			return m_allianceWarPreparationDuration;
		}

		public int GetAllianceWarAttackDuration()
		{
			return m_allianceWarAttackDuration;
		}

		public int GetAllianceWarAttackWinExpMultiplier()
		{
			return m_allianceWarAttackWinExpMultiplier;
		}

		public int GetAllianceWarLootBonusPercentWin()
		{
			return m_allianceWarLootBonusPercentWin;
		}

		public int GetAllianceWarLootBonusPercentLose()
		{
			return m_allianceWarLootBonusPercentLose;
		}

		public int GetAllianceWarLootBonusPercentDraw()
		{
			return m_allianceWarLootBonusPercentDraw;
		}

		public IReadOnlyList<int> GetAllianceWarStarsBonusPercent()
		{
			return m_allianceWarStarsBonusPercent;
		}

		public IReadOnlyList<int> GetAllianceWarStarsBonusExp()
		{
			return m_allianceWarStarsBonusExp;
		}

		public int GetAllianceWarWinBonusExp()
		{
			return m_allianceWarWinBonusExp;
		}

		public bool GetAllowWarPracticeAttacks()
		{
			return m_allowWarPracticeAttacks;
		}

		public int GetWarTieBreakingMode()
		{
			return m_warTieBreakingMode;
		}

		public bool GetWarExpAvailable()
		{
			return m_warExpAvailable;
		}

		public bool GetWarBasesLockedDuringPreparation()
		{
			return m_warBasesLockedDuringPreparation;
		}

		public bool GetEndWarIfNoAttacksLeft()
		{
			return m_endWarIfNoAttacksLeft;
		}

		public bool GetPublishWarLogByDefault()
		{
			return m_publishWarLogByDefault;
		}

		public bool GetFixWarPrepBuildingVisibility()
		{
			return m_fixWarPrepBuildingVisibility;
		}

		public bool GetUseArrangedWars()
		{
			return m_useArrangedWars;
		}

		public int GetArrangedWarItemsFirstXItemsNotInProduction()
		{
			return m_arrangedWarItemsFirstXItemsNotInProduction;
		}

		public IReadOnlyList<int> GetArrangedWarDurationsMinutes()
		{
			return m_arrangedWarDurationsMinutes;
		}

		public IReadOnlyList<int> GetArrangedWarPreparationDurationsMinutes()
		{
			return m_arrangedWarPreparationDurationsMinutes;
		}

		public bool GetUseAllianceWarsXpByStrength()
		{
			return m_useAllianceWarsXpByStrength;
		}

		public int GetMaxFriendlyWarOpenChallengesAtSameTime()
		{
			return m_maxFriendlyWarOpenChallengesAtSameTime;
		}

		public int GetMaxWarCallsForPlayer()
		{
			return m_maxWarCallsForPlayer;
		}

		public int GetMaxWarCallsForTarget()
		{
			return m_maxWarCallsForTarget;
		}

		public bool GetEnableWarDonationXp()
		{
			return m_enableWarDonationXp;
		}

		public int GetAllianceWarNumAttacks()
		{
			return m_allianceWarNumAttacks;
		}

		public int GetDarkSpellDonationXP()
		{
			return m_darkSpellDonationXP;
		}

		public int GetStarBonusCooldownMinutes()
		{
			return m_starBonusCooldownMinutes;
		}

		public int GetChallengeCooldown()
		{
			return m_challengeCooldown;
		}

		public int GetNewbieShieldHours()
		{
			return m_newbieShieldHours;
		}

		public int GetLayoutTownHallLevelSlot2()
		{
			return m_layoutSlot2THLevel;
		}

		public int GetLayoutTownHallLevelSlot3()
		{
			return m_layoutSlot3THLevel;
		}

		public int GetLayoutTownHallLevelVillage2Slot2()
		{
			return m_layoutSlot2THLevelVillage2;
		}

		public int GetLayoutTownHallLevelVillage2Slot3()
		{
			return m_layoutSlot3THLevelVillage2;
		}

		public int GetScoreMultiplierOnAttackLose()
		{
			return m_scoreMultiplierOnAttackLose;
		}

		public int GetEloDampeningFactor()
		{
			return m_eloOffsetDampeningFactor;
		}

		public int GetEloDampeningLimit()
		{
			return m_eloOffsetDampeningLimit;
		}

		public int GetEloDampeningScoreLimit()
		{
			return m_eloOffsetDampeningScoreLimit;
		}

		public int GetShieldTriggerPercentageHousingSpace()
		{
			return m_shieldTriggerPercentageHousingSpace;
		}

		public int GetDefaultDefenseVillageGuard()
		{
			return m_defaultDefenseVillageGuard;
		}

		public int GetMinerTargetRandomPercentage()
		{
			return m_minerTargetRandPercentage;
		}

		public int GetMinerSpeedRandomPercentage()
		{
			return m_minerSpeedRandPercentage;
		}

		public int GetMinerHideTime()
		{
			return m_minerHideTime;
		}

		public int GetMinerHideTimeRandom()
		{
			return m_minerHideTimeRandom;
		}

		public int GetTownHallLootPercentage()
		{
			return m_townHallLootPercentage;
		}

		public int GetTargetListSize()
		{
			return m_targetListSize;
		}

		public int GetHeroStopTime()
		{
			return m_heroStopTime;
		}

		public int GetDelayBetweenStages()
		{
			return m_delayBetweenStages;
		}

		public int GetArmyReadyCapacityLeft()
		{
			return m_armyReadyCapacityLeft;
		}

		public int GetMinimumChangeForRealBattle()
		{
			return m_minimumChangeForRealBattle;
		}

		public int GetBoosterHeroPotionAddLevels()
		{
			return m_boosterHeroPotionAddLevels;
		}

		public bool GetUseOldReload()
		{
			return m_useOldReload;
		}

		public bool GetSaveSpellState()
		{
			return m_saveSpellState;
		}

		public bool GetUseEffectForDefendingHeroIndicator()
		{
			return m_useEffectForDefendingHeroIndicator;
		}

		public bool GetLiveReplayOnOwnBaseUnderAttack()
		{
			return m_liveReplayOnOwnBaseUnderAttack;
		}

		public bool GetBattlelogStoresClanCastleTroopsSeparately()
		{
			return m_battlelogStoresClanCastleTroopsSeparately;
		}

		public bool GetReplayRemoveUntriggered()
		{
			return m_replayRemoveUntriggered;
		}

		public bool GetBuilderBaseSnapshotSaveHome()
		{
			return m_builderBaseSnapshotSaveHome;
		}

		public bool GetCleanUpBuilderBaseUnits()
		{
			return m_cleanUpBuilderBaseUnits;
		}

		public int GetMaxTargetListSize()
		{
			return m_maxTargetListSize;
		}

		public int GetExtraTargetPathCostPenalty()
		{
			return m_extraTargetPathCostPenalty;
		}

		public int GetInfernoDragonBeamCooldownTime()
		{
			return m_infernoDragonBeamCooldownTime;
		}

		public int GetAllowRepairAfterDamageTicks()
		{
			return m_allowRepairAfterDamageTicks;
		}

		public int GetForceNewTargetDefaultMaxNoise()
		{
			return m_forceNewTargetDefaultMaxNoise;
		}

		public int GetForceNewTargetTeslaMaxNoise()
		{
			return m_forceNewTargetTeslaMaxNoise;
		}

		public int GetCloneHealerWeightPercent()
		{
			return m_cloneHealerWeightPercent;
		}

		public int GetMovementOverrideCooldownMS()
		{
			return m_movementOverrideCooldownMS;
		}

		public bool ConstantHitBoxRadiusForFlyingUnits()
		{
			return m_constantHitBoxRadiusForFlyingUnits;
		}

		public bool StickToTargetedBuildingWhenForcingRetarget()
		{
			return m_stickToTargetedBuildingWhenForcingRetarget;
		}

		public bool WardenWaitsForGroupRetargeting()
		{
			return m_wardenWaitsForGroupRetargeting;
		}

		public int GetWallBreakerSmartCountLimit()
		{
			return m_wallBreakerSmartCountLimit;
		}

		public int GetWallBreakerSmartRadius()
		{
			return m_wallBreakerSmartRadius;
		}

		public int GetWallBreakerSmartRetargetLimit()
		{
			return m_wallBreakerSmartRetargetLimit;
		}

		public int GetSelectedWallTime()
		{
			return m_selectedWallTime;
		}

		public int GetForgetTargetTime()
		{
			return m_forgetTargetTime;
		}

		public int GetAllianceAlertRadius()
		{
			return m_allianceAlertRadius;
		}

		public bool AlertOnlyWhenCloseEnough()
		{
			return m_alertOnlyWhenCloseEnough;
		}

		public int GetHiddenBuildingAppearDestructionPercentage()
		{
			return m_hiddenBuildingAppearDestructionPercentage;
		}

		public int GetWallCostBase()
		{
			return m_wallCostBase;
		}

		public int GetHeroRageMultiplier()
		{
			return m_heroRageMultiplier;
		}

		public int GetHeroRageSpeedMultiplier()
		{
			return m_heroRageSpeedMultiplier;
		}

		public int GetShrinkSpellDurationSeconds()
		{
			return m_shrinkSpellDurationSeconds;
		}

		public int GetResourceProductionLootPercentage(LogicResourceData data)
		{
			if (LogicDataTables.GetDarkElixirData() == data)
			{
				return m_darkElixirProductionLootPercentage;
			}

			return m_resourceProductionLootPercentage;
		}

		public int GetLootMultiplierByTownHallDiff(int townHallLevel1, int townHallLevel2)
		{
			return m_lootMultiplierByTownHallDifference[LogicMath.Clamp(townHallLevel1 + 4 - townHallLevel2, 0, m_lootMultiplierByTownHallDifference.Length - 1)];
		}

		public int GetWorkerCostForWorkerCount(int count)
		{
			switch (count)
			{
				case 2:
					return m_workerCostThirdBuildCost;
				case 3:
					return m_workerCostFourthBuildCost;
				default:
					return count < 2 ? m_workerCostSecondBuildCost : m_workerCostFifthBuildCost;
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
			return m_challengeBaseCooldownEnabledOnTh;
		}

		public int GetSpellTrainingCostMultiplier()
		{
			return m_spellTrainingCostMultiplier;
		}

		public int GetSpellSpeedUpCostMultiplier()
		{
			return m_spellSpeedUpCostMultiplier;
		}

		public int GetHeroHealthSpeedUpCostMultipler()
		{
			return m_heroHealthSpeedUpCostMultipler;
		}

		public int GetTroopRequestSpeedUpCostMultiplier()
		{
			return m_troopRequestSpeedUpCostMultiplier;
		}

		public int GetTroopTrainingCostMultiplier()
		{
			return m_troopTrainingCostMultiplier;
		}

		public int GetSpeedUpBoostCooldownCostMultiplier()
		{
			return m_speedUpBoostCooldownCostMultiplier;
		}

		public int GetClockTowerSpeedUpMultiplier()
		{
			return m_clockTowerSpeedUpMultiplier;
		}

		public int GetMinVillage2TownHallLevelForDestructObstacle()
		{
			return m_village2MinTownHallLevelForDestructObstacle;
		}

		public int GetAttackPreparationLengthForVillage(int villageType)
		{
			return villageType == 1 ? m_attackVillage2PreparationLengthSecs : m_attackPreparationLengthSecs;
		}

		public int GetAttackLength(int villageType)
		{
			return villageType == 1 ? m_attackVillage2LengthSecs : m_attackLengthSecs;
		}

		public int GetVillage2StartUnitLevel()
		{
			return m_village2StartUnitLevel;
		}

		public int GetHeroRestBoostMultiplier()
		{
			return m_heroRestBoostMultiplier;
		}

		public int GetEnablePresetsTownHallLevel()
		{
			return m_enablePresetsTownHallLevel;
		}

		public int GetMaxAllianceFeedbackMessageLength()
		{
			return m_maxAllianceFeedbackMessageLength;
		}

		public int GetMaxMessageLength()
		{
			return m_maxMessageLength;
		}

		public int GetAllianceMailLength()
		{
			return m_maxAllianceMailLength;
		}

		public int GetUnitHousingCostMultiplier()
		{
			return m_unitHousingCostMultiplier;
		}

		public int GetHeroHousingCostMultiplier()
		{
			return m_heroHousingCostMultiplier;
		}

		public int GetAllianceUnitHousingCostMultiplier()
		{
			return m_allianceUnitHousingCostMultiplier;
		}

		public int GetPetHousingCostMultiplier()
		{
			return m_petHousingCostMultiplier;
		}

		public int GetSpellHousingCostMultiplier()
		{
			return m_spellHousingCostMultiplier;
		}

		public int GetEnableNameChangeTownHallLevel()
		{
			return m_enableNameChangeTownHallLevel;
		}

		public int GetDuelLootLimitFreeSpeedUps()
		{
			return m_duelLootLimitFreeSpeedUps;
		}

		public int GetBunkerSearchTime()
		{
			return m_bunkerSearchTime;
		}

		public int GetClanCastleRadius()
		{
			return m_clanCastleRadius;
		}

		public int GetClanDefenderSearchRadius()
		{
			return m_clanDefenderSearchRadius;
		}

		public int GetLootCartReengagementMinSeconds()
		{
			return m_lootCartReengagementMinSecs;
		}

		public int GetLootCartReengagementMaxSeconds()
		{
			return m_lootCartReengagementMaxSecs;
		}

		public int GetBookmarksMaxAlliances()
		{
			return m_bookmarksMaxAlliances;
		}

		public int GetStarBonusStarCount()
		{
			return m_starBonusStarCount;
		}

		public int GetLootCartEnabledTownHall()
		{
			return m_lootCartEnabledForTH;
		}

		public int GetLootCartDefensePercentage()
		{
			return m_lootCartDefensePercentage;
		}

		public int GetWarMaxExcludeMembers()
		{
			return m_warMaxExcludeMembers;
		}

		public int GetCharVersusCharRandomDistanceLimit()
		{
			return m_charVsCharRandomDistanceLimit;
		}

		public int GetCharVersusCharRadiusForAttacker()
		{
			return m_charVsCharRadiusForAttacker;
		}

		public int GetWarLootPercentage()
		{
			return m_warLootPercentage;
		}

		public int GetBlockedAttackPositionPenalty()
		{
			return m_blockedAttackPositionPenalty;
		}

		public int GetCapitalBuildingNoDeployMargin()
		{
			return m_capitalBuildingNoDeployMargin;
		}

		public int GetMaybeBlockedAttackPositionPenalty()
		{
			return m_maybeBlockedAttackPositionPenalty;
		}

		public int GetTemperatureMapVisionMultiplier()
		{
			return m_temperatureMapVisionMultiplier;
		}

		public int GetTemperatureMapVisionOffset()
		{
			return m_temperatureMapVisionOffset;
		}

		public int GetMaxAttackPositionCircleRadius()
		{
			return m_maxAttackPositionCircleRadius;
		}

		public int GetForceNewTargetJumpMaxNoise()
		{
			return m_forceNewTargetJumpMaxNoise;
		}

		public int GetUndergroundUnitGroundSpeedPercentage()
		{
			return m_undergroundUnitGroundSpeedPercentage;
		}

		public bool IsCommandRateLimiterSupported()
		{
			return m_commandRateLimiterSupport;
		}

		public bool DoMigrationFromOldTrainingToNew()
		{
			return m_doMigrationFromOldTrainingToNew;
		}

		public bool UseTroopWalksOutFromTraining()
		{
			return m_useTroopWalksOutFromTraining;
		}

		public bool UseVillageObjects()
		{
			return m_useVillageObjects;
		}

		public bool UseTownHallLootPenaltyInWar()
		{
			return m_useTownHallLootPenaltyInWar;
		}

		public bool UseDragInTraining()
		{
			return m_dragInTraining;
		}

		public bool RevertBrokenWarLayouts()
		{
			return m_revertBrokenWarLayouts;
		}

		public bool LiveReplayEnabled()
		{
			return m_liveReplayEnabled;
		}

		public bool RemoveRevengeWhenBattleIsLoaded()
		{
			return m_removeRevengeWhenBattleIsLoaded;
		}

		public bool CompleteConstructionOnlyHome()
		{
			return m_completeConstructionOnlyHome;
		}

		public bool UseNewSpeedUpCalculation()
		{
			return m_useNewSpeedUpCalculation;
		}

		public bool ClampBuildingTimes()
		{
			return m_clampBuildingTimes;
		}

		public bool HeroDefenceAutoHeal()
		{
			return m_heroDefenceAutoHeal;
		}

		public bool RetargetAfterDestroyingWall()
		{
			return m_retargetAfterDestroyingWall;
		}

		public bool UseSmartSpringTraps()
		{
			return m_useSmartSpringTraps;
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
			return m_clampUpgradesTimes;
		}

		public bool ClampAvatarTimersToMax()
		{
			return m_clampAvatarTimersToMax;
		}

		public bool StopBoostPauseWhenBoostTimeZeroOnLoad()
		{
			return m_stopBoostPauseWhenBoostTimeZeroOnLoad;
		}

		public bool FixClanPortalBattleNotEnding()
		{
			return m_fixClanPortalBattleNotEnding;
		}

		public bool FixMergeOldBarrackBoostPausing()
		{
			return m_fixMergeOldBarrackBoostPausing;
		}

		public bool SaveSpellState()
		{
			return m_saveSpellState;
		}

		public bool SaveVillageObjects()
		{
			return m_saveVillageObjects;
		}

		public bool StartInLastUsedVillage()
		{
			return m_startInLastUsedVillage;
		}

		public bool RequireAllBuildingsPlacedForTownHallUpgrade()
		{
			return m_requireAllBuildingsPlacedForTownHallUpgrade;
		}

		public bool WorkerForZeroBuilTime()
		{
			return m_workerForZeroBuildingTime;
		}

		public bool AdjustEndSubtickUseCurrentTime()
		{
			return m_adjustEndSubtickUseCurrentTime;
		}

		public bool CollectAllResourcesAtOnce()
		{
			return m_collectAllResourcesAtOnce;
		}

		public bool UseSwapBuildings()
		{
			return m_useSwapBuildings;
		}

		public bool TreasurySizeBasedOnTownHall()
		{
			return m_treasurySizeBasedOnTawnHall;
		}

		public bool ValidateTroopUpgradeLevels()
		{
			return m_validateTroopUpgradeLevels;
		}

		public bool AllowCancelBuildingConstruction()
		{
			return m_allowCancelBuildingConstruction;
		}

		public bool EnableTroopDeletion()
		{
			return m_enableTroopDeletion;
		}

		public bool EnablePresets()
		{
			return m_enablePresets;
		}

		public bool EnableNameChange()
		{
			return m_enableNameChange;
		}

		public bool EnableQuickDonate()
		{
			return m_enableQuickDonate;
		}

		public bool EnableQuickDonateWar()
		{
			return m_enableQuickDonateWar;
		}

		public bool AllowClanCastleDeployOnObstacles()
		{
			return m_allowClanCastleDeployOnObstacles;
		}

		public bool SkeletonOpenClanCastle()
		{
			return m_skeletonOpenClanCastle;
		}

		public int GetElixirDonationPerGemMultiplier()
		{
			return m_elixirDonationPerGemMultiplier;
		}

		public int GetDarkElixirDonationPerGemMultiplier()
		{
			return m_darkElixirDonationPerGemMultiplier;
		}

		public bool EnableRequiredTroopRequest()
		{
			return m_enableRequiredTroopRequest;
		}

		public bool UseTroopRequestSpeedUp()
		{
			return m_useTroopRequestSpeedUp;
		}

		public bool UseVersusBattle()
		{
			return m_useVersusBattle;
		}

		public bool EloOffsetDampeningEnabled()
		{
			return m_eloOffsetDampeningEnabled;
		}

		/// <summary>How much an attack with one to three stars can change the trophies of the attacker.</summary>
		public int GetAttackerScaledKFactor(int stars)
		{
			return m_attackerScaledKFactors[stars - 1];
		}

		public int GetDefenderScaledKFactor(int stars)
		{
			return m_defenderScaledKFactors[stars - 1];
		}

		public int GetUnscaledKFactor()
		{
			return m_unscaledKFactor;
		}

		public bool LimitTrophiesOutsideLegends()
		{
			return m_limitTrophiesOutsideLegends;
		}

		public bool EnableAutomaticTraining()
		{
			return m_enableAutomaticTraining;
		}

		public bool EnableLeagues()
		{
			return m_enableLeagues;
		}

		public bool RevengeGiveLeagueBonus()
		{
			return m_revengeGiveLeagueBonus;
		}

		public bool RevengeGiveStarBonus()
		{
			return m_revengeGiveStarBonus;
		}

		public bool AllowStarsOverflowInStarBonus()
		{
			return m_allowStarsOverflowInStarBonus;
		}

		public bool ReadyForWarAttackCheck()
		{
			return m_readyForWarAttackCheck;
		}

		public bool UseGoblinPracticeStarBugWorkaround()
		{
			return m_useGoblinPracticeStarBugWorkaround;
		}

		public bool ShowNpcLootInStorages()
		{
			return m_showNpcLootInStorages;
		}

		public bool ShowLegendLootInStorages()
		{
			return m_showLegendLootInStorages;
		}

		public bool UseMoreAccurateLootCap()
		{
			return m_useMoreAccurateLootCap;
		}

		public bool EnableDefendingAllianceTroopJump()
		{
			return m_enableDefendingAllianceTroopJump;
		}

		public bool UseWallWeightsForJumpSpell()
		{
			return m_useWallWeightsForJumpSpell;
		}

		public bool JumpWhenHitJumpable()
		{
			return m_jumpWhenHitJumpable;
		}

		public bool SlideAlongObstacles()
		{
			return m_slideAlongObstacles;
		}

		public bool SiegeMachineSelfDestructOnReachingTarget()
		{
			return m_siegeMachineSelfDestructOnReachingTarget;
		}

		public bool PruneAttackPositionEvaluationPaths()
		{
			return m_pruneAttackPositionEvaluationPaths;
		}

		public bool PruneMovementPaths()
		{
			return m_pruneMovementPaths;
		}

		public bool RetargetWhenExitingJumpSpell()
		{
			return m_retargetWhenExitingJumpSpell;
		}

		public bool UseHeatMapInAttackPositionSelection()
		{
			return m_useHeatMapInAttackPositionSelection;
		}

		public bool UseAccurateRoundingForMovement()
		{
			return m_useAccurateRoundingForMovement;
		}

		public bool UseMoreAttackPositionsOnArcs()
		{
			return m_useMoreAttackPositionsOnArcs;
		}

		public bool UseBlockedSegmentHandling()
		{
			return m_useBlockedSegmentHandling;
		}

		public bool GuardPostNotFunctionalUnderUpgrade()
		{
			return m_guardPostNotFunctionalUnderUpgrade;
		}

		public bool RepathDuringFly()
		{
			return m_repathDuringFly;
		}

		public bool UseAttackPosRandomOn1stTarget()
		{
			return m_useAttackPosRandomOn1stTarget;
		}

		public bool ValkyriePrefers4Buildings()
		{
			return m_valkyriePrefers4Buildings;
		}

		public bool TighterAttackPosition()
		{
			return m_tighterAttackPosition;
		}

		public bool AllianceTroopsPatrol()
		{
			return m_allianceTroopsPatrol;
		}

		public bool WallBreakerUseRooms()
		{
			return m_wallBreakerUseRooms;
		}

		public bool RememberOriginalTarget()
		{
			return m_rememberOriginalTarget;
		}

		public bool IgnoreAllianceAlertForNonValidTargets()
		{
			return m_ignoreAllianceAlertForNonValidTargets;
		}

		public bool RestartAttackTimerOnAreaDamageTurrets()
		{
			return m_restartAttackTimerOnAreaDamageTurrets;
		}

		public bool ClearAlertStateIfNoTargetFound()
		{
			return m_clearAlertStateIfNoTargetFound;
		}

		public bool MorePreciseTargetSelection()
		{
			return m_morePreciseTargetSelection;
		}

		public bool MovingUnitsUseSimpleSelect()
		{
			return m_movingUnitsUseSimpleSelect;
		}

		public bool UseSmarterHealer()
		{
			return m_useSmarterHealer;
		}

		public bool UsePoisonAvoidance()
		{
			return m_usePoisonAvoidance;
		}

		public bool RemoveUntriggeredTesla()
		{
			return m_removeUntriggeredTesla;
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
			return m_village2FirstVictoryTrophies;
		}

		public int GetVillage2FirstVictoryGold()
		{
			return m_village2FirstVictoryGold;
		}

		public int GetVillage2FirstVictoryElixir()
		{
			return m_village2FirstVictoryElixir;
		}

		public int GetFriendlyBattleCost(int townHallLevel)
		{
			return LogicDataTables.GetTownHallLevel(townHallLevel).GetFriendlyCost();
		}

		public int GetVillage2HousingCost(int campCount)
		{
			return LogicGlobals.ByCampCount(m_village2TroopHousingBuildCost, campCount);
		}

		public int GetVillage2HousingBuildingTime(int campCount)
		{
			return LogicGlobals.ByCampCount(m_village2TroopHousingBuildTimeSecs, campCount);
		}

		public int GetReinforcementCampCost(int campCount)
		{
			return LogicGlobals.ByCampCount(m_reinforcementCampCost, campCount);
		}

		public int GetReinforcementCampBuildingTime(int campCount)
		{
			return LogicGlobals.ByCampCount(m_reinforcementCampBuildTimeSecs, campCount);
		}

		private static int ByCampCount(int[] values, int campCount)
		{
			return values[LogicMath.Clamp(campCount, 0, values.Length - 1)];
		}

		/// <summary>Layouts 8 and up are sold for gems.</summary>
		public int GetLayoutUnlockGemPrice(int layoutId)
		{
			return layoutId >= 8 ? m_layoutGemPrices[layoutId - 8] : 0;
		}

		public int GetLayoutCountWithGemPrice()
		{
			return m_layoutGemPrices.Length;
		}

		public int GetClockTowerBoostSecs(int upgLevel)
		{
			if (m_clockTowerBoostSecs.Length > upgLevel)
			{
				return m_clockTowerBoostSecs[upgLevel];
			}

			return m_clockTowerBoostSecs[m_clockTowerBoostSecs.Length - 1];
		}

		public int GetTutorialTrainingSpeedUpCost()
		{
			return m_troopTrainingSpeedUpCostTutorial;
		}

		public int GetHealStackPercent(int idx)
		{
			if (m_healStackPercent.Length != 0)
			{
				if (idx >= m_healStackPercent.Length)
				{
					idx = m_healStackPercent.Length - 1;
				}

				return m_healStackPercent[idx];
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
					resourceDiamondCost100 = m_village2ResourceDiamondCost100;
					resourceDiamondCost1000 = m_village2ResourceDiamondCost1000;
					resourceDiamondCost10000 = m_village2ResourceDiamondCost10000;
					resourceDiamondCost100000 = m_village2resourceDiamondCost100000;
					resourceDiamondCost1000000 = m_village2resourceDiamondCost1000000;
					resourceDiamondCost10000000 = m_village2ResourceDiamondCost10000000;
				}
				else
				{
					resourceDiamondCost100 = m_resourceDiamondCost100;
					resourceDiamondCost1000 = m_resourceDiamondCost1000;
					resourceDiamondCost10000 = m_resourceDiamondCost10000;
					resourceDiamondCost100000 = m_resourceDiamondCost100000;
					resourceDiamondCost1000000 = m_resourceDiamondCost1000000;
					resourceDiamondCost10000000 = m_resourceDiamondCost10000000;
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
								return m_darkElixirDiamondCost10000 +
									   ((m_darkElixirDiamondCost100000 - m_darkElixirDiamondCost10000) * (count - 10000) + 45000) / 90000;
							}

							return m_darkElixirDiamondCost1000 + ((m_darkElixirDiamondCost10000 - m_darkElixirDiamondCost1000) * (count - 1000) + 4500) / 9000;
						}

						return m_darkElixirDiamondCost100 + ((m_darkElixirDiamondCost1000 - m_darkElixirDiamondCost100) * (count - 100) + 450) / 900;
					}

					return m_darkElixirDiamondCost10 + ((m_darkElixirDiamondCost100 - m_darkElixirDiamondCost10) * (count - 10) + 45) / 90;
				}

				return m_darkElixirDiamondCost1 + ((m_darkElixirDiamondCost10 - m_darkElixirDiamondCost1) * (count - 1) + 4) / 9;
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
					speedUpDiamondCostPerMin = m_speedUpDiamondCostPerMinVillage2;
					speedUpDiamondCostPerHour = m_speedUpDiamondCostPerHourVillage2;
					speedUpDiamondCostPerDay = m_speedUpDiamondCostPerDayVillage2;
					speedUpDiamondCostPerWeek = m_speedUpDiamondCostPerWeekVillage2;
				}
				else
				{
					speedUpDiamondCostPerMin = m_speedUpDiamondCostPerMin;
					speedUpDiamondCostPerHour = m_speedUpDiamondCostPerHour;
					speedUpDiamondCostPerDay = m_speedUpDiamondCostPerDay;
					speedUpDiamondCostPerWeek = m_speedUpDiamondCostPerWeek;
				}

				int multiplier1 = multiplier;
				int multiplier2 = 100;

				if (m_useNewSpeedUpCalculation)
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
				else if (m_useNewSpeedUpCalculation)
				{
					cost = multiplier2 * speedUpDiamondCostPerMin * time / 6000;
				}

				return LogicMath.Max(cost * multiplier1 / 100, 1);
			}

			return 0;
		}

		public int GetLeagueBonusPercentage(int destructionPercentage)
		{
			if (m_leagueBonusPercentages.Length != 0 && m_leagueBonusAltPercentages.Length != 0)
			{
				for (int i = 0, j = 0, k = 0; i < m_leagueBonusPercentages.Length; i++)
				{
					if (m_leagueBonusPercentages[i] >= destructionPercentage)
					{
						return k + (m_leagueBonusAltPercentages[i] - k) * (destructionPercentage - j) / (m_leagueBonusPercentages[i] - j);
					}

					j = m_leagueBonusPercentages[i];
					k = m_leagueBonusAltPercentages[i];
				}
			}

			return 100;
		}

		public int GetAllianceScoreLimit(int idx)
		{
			return m_allianceScoreLimit[idx];
		}

		public int GetAllianceScoreLimitCount()
		{
			return m_allianceScoreLimit.Length;
		}

		public int GetShieldHours(int destructionPercentage)
		{
			int shield = 0;

			for (int i = 0; i < m_destructionToShield.Length; i++)
			{
				if (m_destructionToShield[i] <= destructionPercentage)
				{
					shield = m_shieldHours[i];
				}
			}

			return shield;
		}

		/// <summary>The strength of the platform for the levels that all modules of its best defense have together.</summary>
		public int GetSeasonalDefenseStrengthWeight(int totalModuleLevel)
		{
			return m_seasonalDefenseStrengthWeights[totalModuleLevel];
		}

		public int GetAttackShieldReduceHours(int idx)
		{
			if (idx >= m_attackShieldReduceHours.Length)
			{
				idx = m_attackShieldReduceHours.Length - 1;
			}

			return m_attackShieldReduceHours[idx];
		}

		public bool BattlePassAutoProgressImpossibleTasks()
		{
			return m_battlePassAutoProgressImpossibleTasks;
		}

		public int GetBattlePassRepurchaseRewardExtraPoints()
		{
			return m_battlePassRepurchaseRewardExtraPoints;
		}

		public int GetBattlePassRepurchaseRewardMaxDaysAfterLast()
		{
			return m_battlePassRepurchaseRewardMaxDaysAfterLast;
		}

		public int GetBattlePassStartingBuilderSeasonBankSize()
		{
			return m_battlePassStartingBuilderSeasonBankSize;
		}

		public int GetBattlePassStartingSeasonBankSize()
		{
			return m_battlePassStartingSeasonBankSize;
		}

		public int GetBattlePassTierSkipCost()
		{
			return m_battlePassTierSkipCost;
		}

		public int GetClanGamesMaxTimeAfterEventForRewards()
		{
			return m_clanGamesMaxTimeAfterEventForRewards;
		}

		public bool ClanGamesAutoExpireRewardsOnNewGames()
		{
			return m_clanGamesAutoExpireRewardsOnNewGames;
		}

		public bool ClanGamesAutoExpireRewardsOnTimeLimit()
		{
			return m_clanGamesAutoExpireRewardsOnTimeLimit;
		}

		public int GetClanGamesDelayAfterEndForScore()
		{
			return m_clanGamesDelayAfterEndForScore;
		}

		public int GetClanGamesTimeBeforeEndLastTask()
		{
			return m_clanGamesTimeBeforeEndLastTask;
		}

		public int GetClanGamesInitialTrashCooldown()
		{
			return m_clanGamesInitialTrashCooldown;
		}

		public int GetClanGamesTrashCooldownIncrement()
		{
			return m_clanGamesTrashCooldownIncrement;
		}

		public int GetClanGamesMaxTrashCooldown()
		{
			return m_clanGamesMaxTrashCooldown;
		}

		public int GetClanGamesTrashCooldownSkipCostPercentage()
		{
			return m_clanGamesTrashCooldownSkipCostPercentage;
		}

		public int GetClanGamesMinTownHall()
		{
			return m_clanGamesMinTownHall;
		}

		public int GetProgressTrackEventTokenGoldConversionMultiplier()
		{
			return m_progressTrackEventTokenGoldConversionMultiplier;
		}

		public int GetProgressTrackEventEndNotificationPeriodHours()
		{
			return m_progressTrackEventEndNotificationPeriodHours;
		}

		public int GetBattlePassMinTownHall()
		{
			return m_battlePassMinTownHall;
		}

		public int GetBattlePassResourceRewardAltGems()
		{
			return m_battlePassResourceRewardAltGems;
		}

		public int GetBattlePassStartBonusMinDaysLeft()
		{
			return m_battlePassStartBonusMinDaysLeft;
		}

		public int GetBattlePassStartBonusMaxDaysLeft()
		{
			return m_battlePassStartBonusMaxDaysLeft;
		}

		public int GetBattlePassStartBonusMinPercentage()
		{
			return m_battlePassStartBonusMinPercentage;
		}

		public int GetBattlePassStartBonusMaxPercentage()
		{
			return m_battlePassStartBonusMaxPercentage;
		}

		public int GetMinAbsenceTriggerReengagementSeconds()
		{
			return m_minAbsenceTriggerReengagementSeconds;
		}

		public int GetMaxAbsenceReengagementScalingSeconds()
		{
			return m_maxAbsenceReengagementScalingSeconds;
		}

		public int GetMinTimeTriggerReengagementSeconds()
		{
			return m_minTimeTriggerReengagementSeconds;
		}

		public int GetMinReengagementScaling()
		{
			return m_minReengagementScaling;
		}

		public int GetMinReengagementTownHall()
		{
			return m_minReengagementTownHall;
		}

		public int GetReengagementTrainingBoostSeconds()
		{
			return m_reengagementTrainingBoostSeconds;
		}

		public int GetReengagementStarBonusBoostSeconds()
		{
			return m_reengagementStarBonusBoostSeconds;
		}

		public int GetReengagementVillageGuardSeconds()
		{
			return m_reengagementVillageGuardSeconds;
		}

		public int GetReengagementTrophyDecayPercentage()
		{
			return m_reengagementTrophyDecayPercentage;
		}

		public int GetReengagementPvpVeryEasyAttackCount()
		{
			return m_reengagementPvpVeryEasyAttackCount;
		}

		public int GetReengagementPvpEasyAttackCount()
		{
			return m_reengagementPvpEasyAttackCount;
		}

		public int GetReengagementReinforcementCountdown()
		{
			return m_reengagementReinforcementCountdown;
		}

		public int GetReengagementReinforcementMaxHousingFilled()
		{
			return m_reengagementReinforcementMaxHousingFilled;
		}

		public int GetAutoReturnMainVillageSeconds()
		{
			return m_autoReturnMainVillageSeconds;
		}

		public bool UseReengagementEvent()
		{
			return m_useReengagementEvent;
		}

		public bool UseFallbackReengagement()
		{
			return m_useFallbackReengagement;
		}

		public bool RevokeAllowNegativeResources()
		{
			return m_revokeAllowNegativeResources;
		}

		public bool RevokeAllowNegativeBoosters()
		{
			return m_revokeAllowNegativeBoosters;
		}

		public bool EventRewardOverflowAllowed()
		{
			return m_eventRewardOverflowAllowed;
		}

		public int GetRecruitRecommenderOptInSeconds()
		{
			return m_recruitRecommenderOptInSeconds;
		}

		public int GetClanTagCount()
		{
			return m_clanTagCount;
		}

		public bool IsChatTaggingEnabled()
		{
			return m_enableChatTagging;
		}

		public bool IsSupportCreatorEnabled()
		{
			return m_supportCreatorEnabled;
		}

		public int GetSupportCreatorValidSeconds()
		{
			return m_supportCreatorValidSeconds;
		}

		public int GetTownHallUpgradeEasyAttackCount()
		{
			return m_townHallUpgradeEasyAttackCount;
		}

		public int GetNameChangeCooldownSeconds()
		{
			return m_nameChangeCooldownSeconds;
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

			return m_nameChangeGemCost.Length != 0 ? m_nameChangeGemCost[LogicMath.Min(nameChangeState, m_nameChangeGemCost.Length - 1)] : -1;
		}

		public int GetShoveledObstacleMaxCount()
		{
			return m_shoveledObstacleMaxCount;
		}

		public int GetMinBuildingsForValidLegendLayout()
		{
			return m_minBuildingsForValidLegendLayout;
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
			return m_enableTrader;
		}

		public int GetMinTownHallLevelForTrader()
		{
			return m_minTownHallLevelForTrader;
		}

		public int GetMinTownHallLevelForTraderGemOffers()
		{
			return m_minTownHallLevelForTraderGemOffers;
		}

		public bool IsWarToolsEnabled()
		{
			return m_useWarTools;
		}

		public bool CanElderEditWarToolsNotes()
		{
			return m_canElderEditWarToolsNotes;
		}

		public bool CanMemberEditWarToolsNotes()
		{
			return m_canMemberEditWarToolsNotes;
		}

		public int GetAirWardenTargetedEffectOffset()
		{
			return m_airWardenTargetedEffectOffset;
		}

		public int GetMaxSpawnDistance()
		{
			return m_maxSpawnDistance;
		}

		public int GetMaxSpawnDistanceCapital()
		{
			return m_maxSpawnDistanceCapital;
		}

		public int GetTornadoSiegeForceTier()
		{
			return m_tornadoSiegeForceTier;
		}

		public bool ApplyActiveSpellsForDeployedTroops()
		{
			return m_applyActiveSpellsForDeployedTroops;
		}

		public int GetReviveMaxHitpoints()
		{
			return m_reviveMaxHitpoints;
		}

		public int GetPetSpawnDelay()
		{
			return m_petSpawnDelay;
		}

		public bool BoosterMaxOutHeroes()
		{
			return m_boosterMaxOutHeroes;
		}

		public bool SiegeMachineUseDoubleTapDeployFix()
		{
			return m_siegeMachineUseDoubleTapDeployFix;
		}

		public bool UseDeployStep3StarsWarningPopup()
		{
			return m_useDeployStep3StarsWarningPopup;
		}
	}
}