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
		private bool
			b_adjustEndSubtickUseCurrentTime,
			b_alertOnlyWhenCloseEnough,
			b_allianceTroopsPatrol,
			b_allowCancelBuildingConstruction,
			b_allowClanCastleDeployOnObstacles,
			b_allowStarsOverflowInStarBonus,
			b_allowWarPracticeAttacks,
			b_applyActiveSpellsForDeployedTroops,
			b_battlelogStoresClanCastleTroopsSeparately,
			b_battlePassAutoProgressImpossibleTasks,
			b_boosterMaxOutHeroes,
			b_builderBaseSnapshotSaveHome,
			b_canElderEditWarToolsNotes,
			b_canMemberEditWarToolsNotes,
			b_capitalAttackBonusScaleByRemainingHitpoints,
			b_clampAvatarTimersToMax,
			b_clampBuildingTimes,
			b_clampUpgradesTimes,
			b_clanGamesAutoExpireRewardsOnNewGames,
			b_clanGamesAutoExpireRewardsOnTimeLimit,
			b_cleanUpAllianceUnits,
			b_cleanUpBuilderBaseUnits,
			b_cleanUpCalendarUnits,
			b_cleanUpPresetArmiesFromCalendarUnits,
			b_clearAlertStateIfNoTargetFound,
			b_collectAllResourcesAtOnce,
			b_commandRateLimiterSupport,
			b_completeConstructionOnlyHome,
			b_constantHitBoxRadiusForFlyingUnits,
			b_doMigrationFromOldTrainingToNew,
			b_dragInTraining,
			b_eloOffsetDampeningEnabled,
			b_enableAutomaticTraining,
			b_enableChatTagging,
			b_enableDefendingAllianceTroopJump,
			b_enableLeagues,
			b_enableNameChange,
			b_enablePresets,
			b_enableQuickDonate,
			b_enableQuickDonateWar,
			b_enableRequiredTroopRequest,
			b_enableTrader,
			b_enableTroopDeletion,
			b_enableWarDonationXp,
			b_endWarIfNoAttacksLeft,
			b_eventRewardOverflowAllowed,
			b_fixClanPortalBattleNotEnding,
			b_fixMergeOldBarrackBoostPausing,
			b_fixWarPrepBuildingVisibility,
			b_guardPostNotFunctionalUnderUpgrade,
			b_heroDefenceAutoHeal,
			b_ignoreAllianceAlertForNonValidTargets,
			b_jumpWhenHitJumpable,
			b_limitTrophiesOutsideLegends,
			b_liveReplayEnabled,
			b_liveReplayOnOwnBaseUnderAttack,
			b_morePreciseTargetSelection,
			b_movingUnitsUseSimpleSelect,
			b_npcChallengeTestEnabled,
			b_pruneAttackPositionEvaluationPaths,
			b_pruneMovementPaths,
			b_publishWarLogByDefault,
			b_readyForWarAttackCheck,
			b_rememberOriginalTarget,
			b_removeRevengeWhenBattleIsLoaded,
			b_removeUntriggeredTesla,
			b_repathDuringFly,
			b_replayRemoveUntriggered,
			b_requireAllBuildingsPlacedForTownHallUpgrade,
			b_restartAttackTimerOnAreaDamageTurrets,
			b_retargetAfterDestroyingWall,
			b_retargetWhenExitingJumpSpell,
			b_revengeGiveLeagueBonus,
			b_revengeGiveStarBonus,
			b_revertBrokenWarLayouts,
			b_revokeAllowNegativeBoosters,
			b_revokeAllowNegativeResources,
			b_saveSpellState,
			b_saveVillageObjects,
			b_showLegendLootInStorages,
			b_showNpcLootInStorages,
			b_siegeMachineSelfDestructOnReachingTarget,
			b_siegeMachineUseDoubleTapDeployFix,
			b_skeletonOpenClanCastle,
			b_slideAlongObstacles,
			b_startInLastUsedVillage,
			b_stickToTargetedBuildingWhenForcingRetarget,
			b_stopBoostPauseWhenBoostTimeZeroOnLoad,
			b_supportCreatorEnabled,
			b_tighterAttackPosition,
			b_treasurySizeBasedOnTawnHall,
			b_useAccurateRoundingForMovement,
			b_useAllianceWarsXpByStrength,
			b_useArrangedWars,
			b_useAttackPosRandomOn1stTarget,
			b_useBlockedSegmentHandling,
			b_useDeployStep3StarsWarningPopup,
			b_useEffectForDefendingHeroIndicator,
			b_useFallbackReengagement,
			b_useGoblinPracticeStarBugWorkaround,
			b_useHeatMapInAttackPositionSelection,
			b_useMoreAccurateLootCap,
			b_useMoreAttackPositionsOnArcs,
			b_useNewSpeedUpCalculation,
			b_useOldReload,
			b_usePoisonAvoidance,
			b_useReengagementEvent,
			b_useSiegeInPresets,
			b_useSmarterHealer,
			b_useSmartSpringTraps,
			b_useStarBonus,
			b_useSwapBuildings,
			b_useTownHallLootPenaltyInWar,
			b_useTroopRequestSpeedUp,
			b_useTroopWalksOutFromTraining,
			b_useVersusBattle,
			b_useVillageObjects,
			b_useWallWeightsForJumpSpell,
			b_useWarTools,
			b_validateTroopUpgradeLevels,
			b_valkyriePrefers4Buildings,
			b_wallBreakerUseRooms,
			b_warBasesLockedDuringPreparation,
			b_wardenWaitsForGroupRetargeting,
			b_warExpAvailable,
			b_workerForZeroBuildingTime;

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
			i_darkElixirDiamondCost100000,
			i_freeUnitHousingCapPercentage,
			i_freeHeroHealthCap,
			i_startingDiamonds,
			i_startingElixir,
			i_startingElixir2,
			i_startingGold,
			i_startingGold2,
			i_liveReplayFrequencySecs,
			i_challengeBaseSaveCooldown,
			i_allianceTroopRequestCooldown,
			i_pauseBoostsThresholdSeconds,
			i_thUpgradeStarBonusBoostMultiplier,
			i_minTownHallLevelForTraderGemOffers,
			i_minTownHallLevelForTrader,
			i_minBuildingsForValidLegendLayout,
			i_shoveledObstacleMaxCount,
			i_nameChangeCooldownSeconds,
			i_townHallUpgradeEasyAttackCount,
			i_supportCreatorValidSeconds,
			i_clanTagCount,
			i_recruitRecommenderOptInSeconds,
			i_arrangeWarCooldown,
			i_clanMailCooldown,
			i_replayShareCooldown,
			i_elderKickCooldown,
			i_challengeCooldown,
			i_allianceCreateCost,
			i_clockTowerBoostCooldownSecs,
			i_clampLongTimeStampsToDays,
			i_workerCostSecondBuildCost,
			i_workerCostThirdBuildCost,
			i_workerCostFourthBuildCost,
			i_workerCostFifthBuildCost,
			i_challengeBaseCooldownEnabledOnTh,
			i_obstacleRespawnSecs,
			i_builderBaseObstacleRespawnSecs,
			i_tallGrassRespawnSecs,
			i_obstacleMaxCount,
			i_resourceProductionLootPercentage,
			i_darkElixirProductionLootPercentage,
			i_village2MinTownHallLevelForDestructObstacle,
			i_attackVillage2PreparationLengthSecs,
			i_attackPreparationLengthSecs,
			i_attackLengthSecs,
			i_attackVillage2LengthSecs,
			i_village2StartUnitLevel,
			i_resourceProductionBoostSecs,
			i_barracksBoostSecs,
			i_spellFactoryBoostSecs,
			i_heroRestBoostSecs,
			i_boosterDiamondDivider,
			i_upgradingProductionBuildingSlowdownPercentage,
			i_maxArmyBoosterCost,
			i_maxArmyBoosterSecs,
			i_buildersBoosterSecs,
			i_buildersBoosterSpeedUp,
			i_clockTowerBoosterSecs,
			i_heroPotionBoosterSecs,
			i_laboratoryBoosterSecs,
			i_laboratoryBoosterSpeedUp,
			i_petShopBoosterSecs,
			i_petShopBoosterSpeedUp,
			i_troopTrainingSpeedUpCostTutorial,
			i_newTrainingBoostBarracksCost,
			i_newTrainingBoostLaboratoryCost,
			i_personalBreakLimitSeconds,
			i_enablePresetsTownHallLevel,
			i_maxAllianceFeedbackMessageLength,
			i_maxAllianceMailLength,
			i_maxMessageLength,
			i_newbieProtectionLevel,
			i_allianceLevelCapitalUnlocks,
			i_minTownHallLevelForCapital,
			i_maxMedals,
			i_progressTrackEventTokenMaxAmount,
			i_progressTrackEventResourceMaxAmount,
			i_darkElixirToElixirValueMultiplier,
			i_medalGemConversionPct,
			i_maxCapitalReward,
			i_defensiveCapitalRewardDenominator,
			i_oldCapitalScoreWeightPercentage,
			i_maxCapitalOffensiveRewardPerAttack,
			i_maxCapitalAverageLootPerAttack,
			i_capitalAttackBonusMultiplier,
			i_capitalRewardGemConversionPct,
			i_maxActiveSuperLicences,
			i_minTownHallLevelForSuperLicences,
			i_villagersCooldownTime,
			i_maxTroopDonationCount,
			i_maxSpellDonationCount,
			i_maxSiegeDonationCount,
			i_allianceWarNumAttacks,
			i_allianceWarPreparationDuration,
			i_allianceWarAttackDuration,
			i_allianceWarAttackWinExpMultiplier,
			i_allianceWarLootBonusPercentWin,
			i_allianceWarLootBonusPercentLose,
			i_allianceWarLootBonusPercentDraw,
			i_allianceWarWinBonusExp,
			i_warTieBreakingMode,
			i_arrangedWarItemsFirstXItemsNotInProduction,
			i_maxFriendlyWarOpenChallengesAtSameTime,
			i_maxWarCallsForPlayer,
			i_maxWarCallsForTarget,
			i_darkSpellDonationXP,
			i_enableNameChangeTownHallLevel,
			i_starBonusCooldownMinutes,
			i_bunkerSearchTime,
			i_airWardenTargetedEffectOffset,
			i_maxSpawnDistance,
			i_maxSpawnDistanceCapital,
			i_tornadoSiegeForceTier,
			i_forceNewTargetJumpMaxNoise,
			i_reviveMaxHitpoints,
			i_petSpawnDelay,
			i_clanCastleRadius,
			i_clanDefenderSearchRadius,
			i_lootCartReengagementMinSecs,
			i_lootCartReengagementMaxSecs,
			i_battlePassMinTownHall,
			i_progressTrackEventEndNotificationPeriodHours,
			i_progressTrackEventTokenGoldConversionMultiplier,
			i_clanGamesMinTownHall,
			i_clanGamesTrashCooldownSkipCostPercentage,
			i_clanGamesMaxTrashCooldown,
			i_clanGamesTrashCooldownIncrement,
			i_clanGamesInitialTrashCooldown,
			i_clanGamesTimeBeforeEndLastTask,
			i_clanGamesDelayAfterEndForScore,
			i_clanGamesMaxTimeAfterEventForRewards,
			i_battlePassTierSkipCost,
			i_battlePassStartingSeasonBankSize,
			i_battlePassStartingBuilderSeasonBankSize,
			i_battlePassRepurchaseRewardMaxDaysAfterLast,
			i_battlePassRepurchaseRewardExtraPoints,
			i_battlePassResourceRewardAltGems,
			i_battlePassStartBonusMinDaysLeft,
			i_battlePassStartBonusMaxDaysLeft,
			i_battlePassStartBonusMinPercentage,
			i_battlePassStartBonusMaxPercentage,
			i_minAbsenceTriggerReengagementSeconds,
			i_maxAbsenceReengagementScalingSeconds,
			i_minTimeTriggerReengagementSeconds,
			i_minReengagementScaling,
			i_minReengagementTownHall,
			i_reengagementTrainingBoostSeconds,
			i_reengagementStarBonusBoostSeconds,
			i_reengagementVillageGuardSeconds,
			i_reengagementTrophyDecayPercentage,
			i_reengagementPvpVeryEasyAttackCount,
			i_reengagementPvpEasyAttackCount,
			i_reengagementReinforcementCountdown,
			i_reengagementReinforcementMaxHousingFilled,
			i_autoReturnMainVillageSeconds,
			i_warMaxExcludeMembers,
			i_minerTargetRandPercentage,
			i_minerSpeedRandPercentage,
			i_minerHideTime,
			i_minerHideTimeRandom,
			i_townHallLootPercentage,
			i_charVsCharRandomDistanceLimit,
			i_charVsCharRadiusForAttacker,
			i_targetListSize,
			i_heroStopTime,
			i_delayBetweenStages,
			i_armyReadyCapacityLeft,
			i_minimumChangeForRealBattle,
			i_boosterHeroPotionAddLevels,
			i_maxTargetListSize,
			i_extraTargetPathCostPenalty,
			i_infernoDragonBeamCooldownTime,
			i_allowRepairAfterDamageTicks,
			i_forceNewTargetDefaultMaxNoise,
			i_forceNewTargetTeslaMaxNoise,
			i_cloneHealerWeightPercent,
			i_movementOverrideCooldownMS,
			i_clockTowerBoostMultiplier,
			i_resourceProductionBoostMultiplier,
			i_spellTrainingCostMultiplier,
			i_spellSpeedUpCostMultiplier,
			i_heroHealthSpeedUpCostMultipler,
			i_troopRequestSpeedUpCostMultiplier,
			i_troopTrainingCostMultiplier,
			i_speedUpBoostCooldownCostMultiplier,
			i_spellHousingCostMultiplier,
			i_unitHousingCostMultiplier,
			i_heroHousingCostMultiplier,
			i_unitHousingCostMultiplierForTotal,
			i_spellHousingCostMultiplierForTotal,
			i_heroHousingCostMultiplierForTotal,
			i_allianceUnitHousingCostMultiplierForTotal,
			i_barracksBoostNewMultiplier,
			i_barracksBoostMultiplier,
			i_spellFactoryBoostNewMultiplier,
			i_spellFactoryBoostMultiplier,
			i_clockTowerSpeedUpMultiplier,
			i_heroRestBoostMultiplier,
			i_buildCancelMultiplier,
			i_heroUpgradeCancelMultiplier,
			i_village2FirstVictoryTrophies,
			i_village2FirstVictoryGold,
			i_village2FirstVictoryElixir,
			i_duelLootLimitFreeSpeedUps,
			i_newbieShieldHours,
			i_bookmarksMaxAlliances,
			i_layoutSlot2THLevel,
			i_layoutSlot3THLevel,
			i_layoutSlot2THLevelVillage2,
			i_layoutSlot3THLevelVillage2,
			i_scoreMultiplierOnAttackLose,
			i_eloOffsetDampeningFactor,
			i_eloOffsetDampeningLimit,
			i_eloOffsetDampeningScoreLimit,
			i_starBonusStarCount,
			i_lootCartEnabledForTH,
			i_lootCartDefensePercentage,
			i_shieldTriggerPercentageHousingSpace,
			i_defaultDefenseVillageGuard,
			i_wallCostBase,
			i_hiddenBuildingAppearDestructionPercentage,
			i_heroRageMultiplier,
			i_heroRageSpeedMultiplier,
			i_warLootPercentage,
			i_blockedAttackPositionPenalty,
			i_capitalBuildingNoDeployMargin,
			i_maybeBlockedAttackPositionPenalty,
			i_temperatureMapVisionMultiplier,
			i_temperatureMapVisionOffset,
			i_maxAttackPositionCircleRadius,
			i_undergroundUnitGroundSpeedPercentage,
			i_wallBreakerSmartCountLimit,
			i_wallBreakerSmartRadius,
			i_wallBreakerSmartRetargetLimit,
			i_selectedWallTime,
			i_forgetTargetTime,
			i_allianceAlertRadius,
			i_shrinkSpellDurationSeconds,
			i_elixirDonationPerGemMultiplier,
			i_darkElixirDonationPerGemMultiplier,
			i_battlePassAutoForgeSlotDiscountPercentage,
			i_unscaledKFactor,
			i_allianceUnitHousingCostMultiplier,
			i_petHousingCostMultiplier;

		private int[]
			ai_allianceScoreLimit,
			ai_allianceWarStarsBonusExp,
			ai_allianceWarStarsBonusPercent,
			ai_arrangedWarDurationsMinutes,
			ai_arrangedWarPreparationDurationsMinutes,
			ai_attackerScaledKFactors,
			ai_attackShieldReduceHours,
			ai_capitalResourceCaps,
			ai_capitalRewardCaps,
			ai_clockTowerBoostSecs,
			ai_defenderScaledKFactors,
			ai_destructionToShield,
			ai_forgeSlotsRequiredTownHall,
			ai_healStackPercent,
			ai_layoutGemPrices,
			ai_leagueBonusAltPercentages,
			ai_leagueBonusPercentages,
			ai_lootMultiplierByTownHallDifference,
			ai_nameChangeGemCost,
			ai_reinforcementCampBuildTimeSecs,
			ai_reinforcementCampCost,
			ai_seasonalDefenseStrengthWeights,
			ai_shieldHours,
			ai_village2TroopHousingBuildCost,
			ai_village2TroopHousingBuildTimeSecs;

		private LogicGlobalData m_heroSlotCountData;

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

		private LogicGlobalData GetGlobalData(string name) =>
			LogicDataTables.GetGlobalByName(name, null);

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

		public int GetFreeUnitHousingCapPercentage() =>
			i_freeUnitHousingCapPercentage;

		public int GetFreeHeroHealthCap() =>
			i_freeHeroHealthCap;

		public int GetStartingDiamonds() =>
			i_startingDiamonds;

		public int GetStartingGold() =>
			i_startingGold;

		public int GetStartingElixir() =>
			i_startingElixir;

		public int GetStartingGold2() =>
			i_startingGold2;

		public int GetStartingElixir2() =>
			i_startingElixir2;

		public int GetLiveReplayUpdateFrequencySecs() =>
			i_liveReplayFrequencySecs;

		public int GetChallengeBaseSaveCooldown() =>
			i_challengeBaseSaveCooldown;

		public int GetPauseBoostsThresholdSeconds() =>
			i_pauseBoostsThresholdSeconds;

		public int GetThUpgradeStarBonusBoostMultiplier() =>
			i_thUpgradeStarBonusBoostMultiplier;

		public int GetAllianceTroopRequestCooldown() =>
			i_allianceTroopRequestCooldown;

		public int GetArrangeWarCooldown() =>
			i_arrangeWarCooldown;

		public int GetClanMailCooldown() =>
			i_clanMailCooldown;

		public int GetReplayShareCooldown() =>
			i_replayShareCooldown;

		public int GetElderKickCooldown() =>
			i_elderKickCooldown;

		public int GetAllianceCreateCost() =>
			i_allianceCreateCost;

		public int GetClockTowerBoostMultiplier() =>
			i_clockTowerBoostMultiplier;

		public int GetResourceProductionBoostMultiplier() =>
			i_resourceProductionBoostMultiplier;

		public int GetBoosterDiamondDivider() =>
			i_boosterDiamondDivider;

		public int GetUpgradingProductionBuildingSlowdownPercentage() =>
			i_upgradingProductionBuildingSlowdownPercentage;

		public int GetMaxArmyBoosterCost() =>
			i_maxArmyBoosterCost;

		public int GetMaxArmyBoosterSecs() =>
			i_maxArmyBoosterSecs;

		public int GetBuildersBoosterSecs() =>
			i_buildersBoosterSecs;

		public int GetBuildersBoosterSpeedUp() =>
			i_buildersBoosterSpeedUp;

		/// <summary>The Town Hall level, counted from 0, that opens each slot of the forge.</summary>
		public int[] GetForgeSlotsRequiredTownHall() =>
			ai_forgeSlotsRequiredTownHall;

		public int GetBattlePassAutoForgeSlotDiscountPercentage() =>
			i_battlePassAutoForgeSlotDiscountPercentage;

		public int[] GetCapitalResourceCaps() =>
			ai_capitalResourceCaps;

		public int[] GetCapitalRewardCaps() =>
			ai_capitalRewardCaps;

		public int GetClockTowerBoosterSecs() =>
			i_clockTowerBoosterSecs;

		public int GetHeroPotionBoosterSecs() =>
			i_heroPotionBoosterSecs;

		public int GetLaboratoryBoosterSecs() =>
			i_laboratoryBoosterSecs;

		public int GetLaboratoryBoosterSpeedUp() =>
			i_laboratoryBoosterSpeedUp;

		public int GetPetShopBoosterSecs() =>
			i_petShopBoosterSecs;

		public int GetPetShopBoosterSpeedUp() =>
			i_petShopBoosterSpeedUp;

		public int GetResourceProductionBoostSecs() =>
			i_resourceProductionBoostSecs;

		public int GetSpellFactoryBoostMultiplier() =>
			i_spellFactoryBoostMultiplier;

		public int GetSpellFactoryBoostNewMultiplier() =>
			i_spellFactoryBoostNewMultiplier;

		public int GetSpellFactoryBoostSecs() =>
			i_spellFactoryBoostSecs;

		public int GetBarracksBoostNewMultiplier() =>
			i_barracksBoostNewMultiplier;

		public int GetBarracksBoostMultiplier() =>
			i_barracksBoostMultiplier;

		public int GetBuildCancelMultiplier() =>
			i_buildCancelMultiplier;

		public int GetHeroUpgradeCancelMultiplier() =>
			i_heroUpgradeCancelMultiplier;

		public int GetBarracksBoostSecs() =>
			i_barracksBoostSecs;

		public int GetClockTowerBoostCooldownSecs() =>
			i_clockTowerBoostCooldownSecs;

		public int GetHeroRestBoostSecs() =>
			i_heroRestBoostSecs;

		public int GetClampLongTimeStampsToDays() =>
			i_clampLongTimeStampsToDays;

		public int GetObstacleRespawnSecs() =>
			i_obstacleRespawnSecs;

		public int GetBuilderBaseObstacleRespawnSecs() =>
			i_builderBaseObstacleRespawnSecs;

		public int GetTallGrassRespawnSecs() =>
			i_tallGrassRespawnSecs;

		public int GetObstacleMaxCount() =>
			i_obstacleMaxCount;

		public int GetNewTrainingBoostBarracksCost() =>
			i_newTrainingBoostBarracksCost;

		public int GetNewTrainingBoostLaboratoryCost() =>
			i_newTrainingBoostLaboratoryCost;

		public int GetUnitHousingCostMultiplierForTotal() =>
			i_unitHousingCostMultiplierForTotal;

		public int GetSpellHousingCostMultiplierForTotal() =>
			i_spellHousingCostMultiplierForTotal;

		public int GetHeroHousingCostMultiplierForTotal() =>
			i_heroHousingCostMultiplierForTotal;

		public int GetAllianceUnitHousingCostMultiplierForTotal() =>
			i_allianceUnitHousingCostMultiplierForTotal;

		public int GetPersonalBreakLimitSeconds() =>
			i_personalBreakLimitSeconds;

		public int GetNewbieProtectionLevel() =>
			i_newbieProtectionLevel;

		public int GetAllianceLevelCapitalUnlocks() =>
			i_allianceLevelCapitalUnlocks;

		public int GetMinTownHallLevelForCapital() =>
			i_minTownHallLevelForCapital;

		public int GetDarkElixirToElixirValueMultiplier() =>
			i_darkElixirToElixirValueMultiplier;

		public int GetProgressTrackEventTokenMaxAmount() =>
			i_progressTrackEventTokenMaxAmount;

		public int GetProgressTrackEventResourceMaxAmount() =>
			i_progressTrackEventResourceMaxAmount;

		public int GetMaxMedals() =>
			i_maxMedals;

		public int GetDefensiveCapitalRewardDenominator() =>
			i_defensiveCapitalRewardDenominator;

		public int GetOldCapitalScoreWeightPercentage() =>
			i_oldCapitalScoreWeightPercentage;

		public int GetMaxCapitalOffensiveRewardPerAttack() =>
			i_maxCapitalOffensiveRewardPerAttack;

		public int GetMaxCapitalAverageLootPerAttack() =>
			i_maxCapitalAverageLootPerAttack;

		public int GetCapitalAttackBonusMultiplier() =>
			i_capitalAttackBonusMultiplier;

		public bool GetCapitalAttackBonusScaleByRemainingHitpoints() =>
			b_capitalAttackBonusScaleByRemainingHitpoints;

		public int GetMaxCapitalReward() =>
			i_maxCapitalReward;

		public bool CleanUpPresetArmiesFromCalendarUnits() =>
			b_cleanUpPresetArmiesFromCalendarUnits;

		public bool CleanUpCalendarUnits() =>
			b_cleanUpCalendarUnits;

		public bool CleanUpAllianceUnits() =>
			b_cleanUpAllianceUnits;

		public int GetMaxActiveSuperLicences() =>
			i_maxActiveSuperLicences;

		public int GetMinTownHallLevelForSuperLicences() =>
			i_minTownHallLevelForSuperLicences;

		public int GetVillagersCooldownTime() =>
			i_villagersCooldownTime;

		public bool UseSiegeInPresets() =>
			b_useSiegeInPresets;

		public bool IsNpcChallengeTestEnabled() =>
			b_npcChallengeTestEnabled;

		public bool UseStarBonus() =>
			b_useStarBonus;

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

		public int GetMaxTroopDonationCount() =>
			i_maxTroopDonationCount;

		public int GetMaxSpellDonationCount() =>
			i_maxSpellDonationCount;

		public int GetMaxSiegeDonationCount() =>
			i_maxSiegeDonationCount;

		public int GetAllianceWarPreparationDuration() =>
			i_allianceWarPreparationDuration;

		public int GetAllianceWarAttackDuration() =>
			i_allianceWarAttackDuration;

		public int GetAllianceWarAttackWinExpMultiplier() =>
			i_allianceWarAttackWinExpMultiplier;

		public int GetAllianceWarLootBonusPercentWin() =>
			i_allianceWarLootBonusPercentWin;

		public int GetAllianceWarLootBonusPercentLose() =>
			i_allianceWarLootBonusPercentLose;

		public int GetAllianceWarLootBonusPercentDraw() =>
			i_allianceWarLootBonusPercentDraw;

		public IReadOnlyList<int> GetAllianceWarStarsBonusPercent() =>
			ai_allianceWarStarsBonusPercent;

		public IReadOnlyList<int> GetAllianceWarStarsBonusExp() =>
			ai_allianceWarStarsBonusExp;

		public int GetAllianceWarWinBonusExp() =>
			i_allianceWarWinBonusExp;

		public bool GetAllowWarPracticeAttacks() =>
			b_allowWarPracticeAttacks;

		public int GetWarTieBreakingMode() =>
			i_warTieBreakingMode;

		public bool GetWarExpAvailable() =>
			b_warExpAvailable;

		public bool GetWarBasesLockedDuringPreparation() =>
			b_warBasesLockedDuringPreparation;

		public bool GetEndWarIfNoAttacksLeft() =>
			b_endWarIfNoAttacksLeft;

		public bool GetPublishWarLogByDefault() =>
			b_publishWarLogByDefault;

		public bool GetFixWarPrepBuildingVisibility() =>
			b_fixWarPrepBuildingVisibility;

		public bool GetUseArrangedWars() =>
			b_useArrangedWars;

		public int GetArrangedWarItemsFirstXItemsNotInProduction() =>
			i_arrangedWarItemsFirstXItemsNotInProduction;

		public IReadOnlyList<int> GetArrangedWarDurationsMinutes() =>
			ai_arrangedWarDurationsMinutes;

		public IReadOnlyList<int> GetArrangedWarPreparationDurationsMinutes() =>
			ai_arrangedWarPreparationDurationsMinutes;

		public bool GetUseAllianceWarsXpByStrength() =>
			b_useAllianceWarsXpByStrength;

		public int GetMaxFriendlyWarOpenChallengesAtSameTime() =>
			i_maxFriendlyWarOpenChallengesAtSameTime;

		public int GetMaxWarCallsForPlayer() =>
			i_maxWarCallsForPlayer;

		public int GetMaxWarCallsForTarget() =>
			i_maxWarCallsForTarget;

		public bool GetEnableWarDonationXp() =>
			b_enableWarDonationXp;

		public int GetAllianceWarNumAttacks() =>
			i_allianceWarNumAttacks;

		public int GetDarkSpellDonationXP() =>
			i_darkSpellDonationXP;

		public int GetStarBonusCooldownMinutes() =>
			i_starBonusCooldownMinutes;

		public int GetChallengeCooldown() =>
			i_challengeCooldown;

		public int GetNewbieShieldHours() =>
			i_newbieShieldHours;

		public int GetLayoutTownHallLevelSlot2() =>
			i_layoutSlot2THLevel;

		public int GetLayoutTownHallLevelSlot3() =>
			i_layoutSlot3THLevel;

		public int GetLayoutTownHallLevelVillage2Slot2() =>
			i_layoutSlot2THLevelVillage2;

		public int GetLayoutTownHallLevelVillage2Slot3() =>
			i_layoutSlot3THLevelVillage2;

		public int GetScoreMultiplierOnAttackLose() =>
			i_scoreMultiplierOnAttackLose;

		public int GetEloDampeningFactor() =>
			i_eloOffsetDampeningFactor;

		public int GetEloDampeningLimit() =>
			i_eloOffsetDampeningLimit;

		public int GetEloDampeningScoreLimit() =>
			i_eloOffsetDampeningScoreLimit;

		public int GetShieldTriggerPercentageHousingSpace() =>
			i_shieldTriggerPercentageHousingSpace;

		public int GetDefaultDefenseVillageGuard() =>
			i_defaultDefenseVillageGuard;

		public int GetMinerTargetRandomPercentage() =>
			i_minerTargetRandPercentage;

		public int GetMinerSpeedRandomPercentage() =>
			i_minerSpeedRandPercentage;

		public int GetMinerHideTime() =>
			i_minerHideTime;

		public int GetMinerHideTimeRandom() =>
			i_minerHideTimeRandom;

		public int GetTownHallLootPercentage() =>
			i_townHallLootPercentage;

		public int GetTargetListSize() =>
			i_targetListSize;

		public int GetHeroStopTime() =>
			i_heroStopTime;

		public int GetDelayBetweenStages() =>
			i_delayBetweenStages;

		public int GetArmyReadyCapacityLeft() =>
			i_armyReadyCapacityLeft;

		public int GetMinimumChangeForRealBattle() =>
			i_minimumChangeForRealBattle;

		public int GetBoosterHeroPotionAddLevels() =>
			i_boosterHeroPotionAddLevels;

		public bool GetUseOldReload() =>
			b_useOldReload;

		public bool GetSaveSpellState() =>
			b_saveSpellState;

		public bool GetUseEffectForDefendingHeroIndicator() =>
			b_useEffectForDefendingHeroIndicator;

		public bool GetLiveReplayOnOwnBaseUnderAttack() =>
			b_liveReplayOnOwnBaseUnderAttack;

		public bool GetBattlelogStoresClanCastleTroopsSeparately() =>
			b_battlelogStoresClanCastleTroopsSeparately;

		public bool GetReplayRemoveUntriggered() =>
			b_replayRemoveUntriggered;

		public bool GetBuilderBaseSnapshotSaveHome() =>
			b_builderBaseSnapshotSaveHome;

		public bool GetCleanUpBuilderBaseUnits() =>
			b_cleanUpBuilderBaseUnits;

		public int GetMaxTargetListSize() =>
			i_maxTargetListSize;

		public int GetExtraTargetPathCostPenalty() =>
			i_extraTargetPathCostPenalty;

		public int GetInfernoDragonBeamCooldownTime() =>
			i_infernoDragonBeamCooldownTime;

		public int GetAllowRepairAfterDamageTicks() =>
			i_allowRepairAfterDamageTicks;

		public int GetForceNewTargetDefaultMaxNoise() =>
			i_forceNewTargetDefaultMaxNoise;

		public int GetForceNewTargetTeslaMaxNoise() =>
			i_forceNewTargetTeslaMaxNoise;

		public int GetCloneHealerWeightPercent() =>
			i_cloneHealerWeightPercent;

		public int GetMovementOverrideCooldownMS() =>
			i_movementOverrideCooldownMS;

		public bool ConstantHitBoxRadiusForFlyingUnits() =>
			b_constantHitBoxRadiusForFlyingUnits;

		public bool StickToTargetedBuildingWhenForcingRetarget() =>
			b_stickToTargetedBuildingWhenForcingRetarget;

		public bool WardenWaitsForGroupRetargeting() =>
			b_wardenWaitsForGroupRetargeting;

		public int GetWallBreakerSmartCountLimit() =>
			i_wallBreakerSmartCountLimit;

		public int GetWallBreakerSmartRadius() =>
			i_wallBreakerSmartRadius;

		public int GetWallBreakerSmartRetargetLimit() =>
			i_wallBreakerSmartRetargetLimit;

		public int GetSelectedWallTime() =>
			i_selectedWallTime;

		public int GetForgetTargetTime() =>
			i_forgetTargetTime;

		public int GetAllianceAlertRadius() =>
			i_allianceAlertRadius;

		public bool AlertOnlyWhenCloseEnough() =>
			b_alertOnlyWhenCloseEnough;

		public int GetHiddenBuildingAppearDestructionPercentage() =>
			i_hiddenBuildingAppearDestructionPercentage;

		public int GetWallCostBase() =>
			i_wallCostBase;

		public int GetHeroRageMultiplier() =>
			i_heroRageMultiplier;

		public int GetHeroRageSpeedMultiplier() =>
			i_heroRageSpeedMultiplier;

		public int GetShrinkSpellDurationSeconds() =>
			i_shrinkSpellDurationSeconds;

		public int GetResourceProductionLootPercentage(LogicResourceData data)
		{
			if (LogicDataTables.GetDarkElixirData() == data)
			{
				return i_darkElixirProductionLootPercentage;
			}

			return i_resourceProductionLootPercentage;
		}

		public int GetLootMultiplierByTownHallDiff(int townHallLevel1, int townHallLevel2) =>
			ai_lootMultiplierByTownHallDifference[LogicMath.Clamp(townHallLevel1 + 4 - townHallLevel2, 0, ai_lootMultiplierByTownHallDifference.Length - 1)];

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

		public int GetChallengeBaseCooldownEnabledTownHall() =>
			i_challengeBaseCooldownEnabledOnTh;

		public int GetSpellTrainingCostMultiplier() =>
			i_spellTrainingCostMultiplier;

		public int GetSpellSpeedUpCostMultiplier() =>
			i_spellSpeedUpCostMultiplier;

		public int GetHeroHealthSpeedUpCostMultipler() =>
			i_heroHealthSpeedUpCostMultipler;

		public int GetTroopRequestSpeedUpCostMultiplier() =>
			i_troopRequestSpeedUpCostMultiplier;

		public int GetTroopTrainingCostMultiplier() =>
			i_troopTrainingCostMultiplier;

		public int GetSpeedUpBoostCooldownCostMultiplier() =>
			i_speedUpBoostCooldownCostMultiplier;

		public int GetClockTowerSpeedUpMultiplier() =>
			i_clockTowerSpeedUpMultiplier;

		public int GetMinVillage2TownHallLevelForDestructObstacle() =>
			i_village2MinTownHallLevelForDestructObstacle;

		public int GetAttackPreparationLengthForVillage(int villageType) =>
			villageType == 1 ? i_attackVillage2PreparationLengthSecs : i_attackPreparationLengthSecs;

		public int GetAttackLength(int villageType) =>
			villageType == 1 ? i_attackVillage2LengthSecs : i_attackLengthSecs;

		public int GetVillage2StartUnitLevel() =>
			i_village2StartUnitLevel;

		public int GetHeroRestBoostMultiplier() =>
			i_heroRestBoostMultiplier;

		public int GetEnablePresetsTownHallLevel() =>
			i_enablePresetsTownHallLevel;

		public int GetMaxAllianceFeedbackMessageLength() =>
			i_maxAllianceFeedbackMessageLength;

		public int GetMaxMessageLength() =>
			i_maxMessageLength;

		public int GetAllianceMailLength() =>
			i_maxAllianceMailLength;

		public int GetUnitHousingCostMultiplier() =>
			i_unitHousingCostMultiplier;

		public int GetHeroHousingCostMultiplier() =>
			i_heroHousingCostMultiplier;

		public int GetAllianceUnitHousingCostMultiplier() =>
			i_allianceUnitHousingCostMultiplier;

		public int GetPetHousingCostMultiplier() =>
			i_petHousingCostMultiplier;

		public int GetSpellHousingCostMultiplier() =>
			i_spellHousingCostMultiplier;

		public int GetEnableNameChangeTownHallLevel() =>
			i_enableNameChangeTownHallLevel;

		public int GetDuelLootLimitFreeSpeedUps() =>
			i_duelLootLimitFreeSpeedUps;

		public int GetBunkerSearchTime() =>
			i_bunkerSearchTime;

		public int GetClanCastleRadius() =>
			i_clanCastleRadius;

		public int GetClanDefenderSearchRadius() =>
			i_clanDefenderSearchRadius;

		public int GetLootCartReengagementMinSeconds() =>
			i_lootCartReengagementMinSecs;

		public int GetLootCartReengagementMaxSeconds() =>
			i_lootCartReengagementMaxSecs;

		public int GetBookmarksMaxAlliances() =>
			i_bookmarksMaxAlliances;

		public int GetStarBonusStarCount() =>
			i_starBonusStarCount;

		public int GetLootCartEnabledTownHall() =>
			i_lootCartEnabledForTH;

		public int GetLootCartDefensePercentage() =>
			i_lootCartDefensePercentage;

		public int GetWarMaxExcludeMembers() =>
			i_warMaxExcludeMembers;

		public int GetCharVersusCharRandomDistanceLimit() =>
			i_charVsCharRandomDistanceLimit;

		public int GetCharVersusCharRadiusForAttacker() =>
			i_charVsCharRadiusForAttacker;

		public int GetWarLootPercentage() =>
			i_warLootPercentage;

		public int GetBlockedAttackPositionPenalty() =>
			i_blockedAttackPositionPenalty;

		public int GetCapitalBuildingNoDeployMargin() =>
			i_capitalBuildingNoDeployMargin;

		public int GetMaybeBlockedAttackPositionPenalty() =>
			i_maybeBlockedAttackPositionPenalty;

		public int GetTemperatureMapVisionMultiplier() =>
			i_temperatureMapVisionMultiplier;

		public int GetTemperatureMapVisionOffset() =>
			i_temperatureMapVisionOffset;

		public int GetMaxAttackPositionCircleRadius() =>
			i_maxAttackPositionCircleRadius;

		public int GetForceNewTargetJumpMaxNoise() =>
			i_forceNewTargetJumpMaxNoise;

		public int GetUndergroundUnitGroundSpeedPercentage() =>
			i_undergroundUnitGroundSpeedPercentage;

		public bool IsCommandRateLimiterSupported() =>
			b_commandRateLimiterSupport;

		public bool DoMigrationFromOldTrainingToNew() =>
			b_doMigrationFromOldTrainingToNew;

		public bool UseTroopWalksOutFromTraining() =>
			b_useTroopWalksOutFromTraining;

		public bool UseVillageObjects() =>
			b_useVillageObjects;

		public bool UseTownHallLootPenaltyInWar() =>
			b_useTownHallLootPenaltyInWar;

		public bool UseDragInTraining() =>
			b_dragInTraining;

		public bool RevertBrokenWarLayouts() =>
			b_revertBrokenWarLayouts;

		public bool LiveReplayEnabled() =>
			b_liveReplayEnabled;

		public bool RemoveRevengeWhenBattleIsLoaded() =>
			b_removeRevengeWhenBattleIsLoaded;

		public bool CompleteConstructionOnlyHome() =>
			b_completeConstructionOnlyHome;

		public bool UseNewSpeedUpCalculation() =>
			b_useNewSpeedUpCalculation;

		public bool ClampBuildingTimes() =>
			b_clampBuildingTimes;

		public bool HeroDefenceAutoHeal() =>
			b_heroDefenceAutoHeal;

		public bool RetargetAfterDestroyingWall() =>
			b_retargetAfterDestroyingWall;

		public bool UseSmartSpringTraps() =>
			b_useSmartSpringTraps;

		public int GetHeroSlotCount(int heroTavernLevel)
		{
			int count = 0;

			for (int i = 0; i < m_heroSlotCountData.GetNumberArraySize() && m_heroSlotCountData.GetNumberArray(i) - 1 <= heroTavernLevel; i++)
			{
				count = m_heroSlotCountData.GetAltNumberArray(i);
			}

			return count;
		}

		public bool ClampUpgradeTimes() =>
			b_clampUpgradesTimes;

		public bool ClampAvatarTimersToMax() =>
			b_clampAvatarTimersToMax;

		public bool StopBoostPauseWhenBoostTimeZeroOnLoad() =>
			b_stopBoostPauseWhenBoostTimeZeroOnLoad;

		public bool FixClanPortalBattleNotEnding() =>
			b_fixClanPortalBattleNotEnding;

		public bool FixMergeOldBarrackBoostPausing() =>
			b_fixMergeOldBarrackBoostPausing;

		public bool SaveSpellState() =>
			b_saveSpellState;

		public bool SaveVillageObjects() =>
			b_saveVillageObjects;

		public bool StartInLastUsedVillage() =>
			b_startInLastUsedVillage;

		public bool RequireAllBuildingsPlacedForTownHallUpgrade() =>
			b_requireAllBuildingsPlacedForTownHallUpgrade;

		public bool WorkerForZeroBuilTime() =>
			b_workerForZeroBuildingTime;

		public bool AdjustEndSubtickUseCurrentTime() =>
			b_adjustEndSubtickUseCurrentTime;

		public bool CollectAllResourcesAtOnce() =>
			b_collectAllResourcesAtOnce;

		public bool UseSwapBuildings() =>
			b_useSwapBuildings;

		public bool TreasurySizeBasedOnTownHall() =>
			b_treasurySizeBasedOnTawnHall;

		public bool ValidateTroopUpgradeLevels() =>
			b_validateTroopUpgradeLevels;

		public bool AllowCancelBuildingConstruction() =>
			b_allowCancelBuildingConstruction;

		public bool EnableTroopDeletion() =>
			b_enableTroopDeletion;

		public bool EnablePresets() =>
			b_enablePresets;

		public bool EnableNameChange() =>
			b_enableNameChange;

		public bool EnableQuickDonate() =>
			b_enableQuickDonate;

		public bool EnableQuickDonateWar() =>
			b_enableQuickDonateWar;

		public bool AllowClanCastleDeployOnObstacles() =>
			b_allowClanCastleDeployOnObstacles;

		public bool SkeletonOpenClanCastle() =>
			b_skeletonOpenClanCastle;

		public int GetElixirDonationPerGemMultiplier() =>
			i_elixirDonationPerGemMultiplier;

		public int GetDarkElixirDonationPerGemMultiplier() =>
			i_darkElixirDonationPerGemMultiplier;

		public bool EnableRequiredTroopRequest() =>
			b_enableRequiredTroopRequest;

		public bool UseTroopRequestSpeedUp() =>
			b_useTroopRequestSpeedUp;

		public bool UseVersusBattle() =>
			b_useVersusBattle;

		public bool EloOffsetDampeningEnabled() =>
			b_eloOffsetDampeningEnabled;

		/// <summary>How much an attack with one to three stars can change the trophies of the attacker.</summary>
		public int GetAttackerScaledKFactor(int stars) =>
			ai_attackerScaledKFactors[stars - 1];

		public int GetDefenderScaledKFactor(int stars) =>
			ai_defenderScaledKFactors[stars - 1];

		public int GetUnscaledKFactor() =>
			i_unscaledKFactor;

		public bool LimitTrophiesOutsideLegends() =>
			b_limitTrophiesOutsideLegends;

		public bool EnableAutomaticTraining() =>
			b_enableAutomaticTraining;

		public bool EnableLeagues() =>
			b_enableLeagues;

		public bool RevengeGiveLeagueBonus() =>
			b_revengeGiveLeagueBonus;

		public bool RevengeGiveStarBonus() =>
			b_revengeGiveStarBonus;

		public bool AllowStarsOverflowInStarBonus() =>
			b_allowStarsOverflowInStarBonus;

		public bool ReadyForWarAttackCheck() =>
			b_readyForWarAttackCheck;

		public bool UseGoblinPracticeStarBugWorkaround() =>
			b_useGoblinPracticeStarBugWorkaround;

		public bool ShowNpcLootInStorages() =>
			b_showNpcLootInStorages;

		public bool ShowLegendLootInStorages() =>
			b_showLegendLootInStorages;

		public bool UseMoreAccurateLootCap() =>
			b_useMoreAccurateLootCap;

		public bool EnableDefendingAllianceTroopJump() =>
			b_enableDefendingAllianceTroopJump;

		public bool UseWallWeightsForJumpSpell() =>
			b_useWallWeightsForJumpSpell;

		public bool JumpWhenHitJumpable() =>
			b_jumpWhenHitJumpable;

		public bool SlideAlongObstacles() =>
			b_slideAlongObstacles;

		public bool SiegeMachineSelfDestructOnReachingTarget() =>
			b_siegeMachineSelfDestructOnReachingTarget;

		public bool PruneAttackPositionEvaluationPaths() =>
			b_pruneAttackPositionEvaluationPaths;

		public bool PruneMovementPaths() =>
			b_pruneMovementPaths;

		public bool RetargetWhenExitingJumpSpell() =>
			b_retargetWhenExitingJumpSpell;

		public bool UseHeatMapInAttackPositionSelection() =>
			b_useHeatMapInAttackPositionSelection;

		public bool UseAccurateRoundingForMovement() =>
			b_useAccurateRoundingForMovement;

		public bool UseMoreAttackPositionsOnArcs() =>
			b_useMoreAttackPositionsOnArcs;

		public bool UseBlockedSegmentHandling() =>
			b_useBlockedSegmentHandling;

		public bool GuardPostNotFunctionalUnderUpgrade() =>
			b_guardPostNotFunctionalUnderUpgrade;

		public bool RepathDuringFly() =>
			b_repathDuringFly;

		public bool UseAttackPosRandomOn1stTarget() =>
			b_useAttackPosRandomOn1stTarget;

		public bool ValkyriePrefers4Buildings() =>
			b_valkyriePrefers4Buildings;

		public bool TighterAttackPosition() =>
			b_tighterAttackPosition;

		public bool AllianceTroopsPatrol() =>
			b_allianceTroopsPatrol;

		public bool WallBreakerUseRooms() =>
			b_wallBreakerUseRooms;

		public bool RememberOriginalTarget() =>
			b_rememberOriginalTarget;

		public bool IgnoreAllianceAlertForNonValidTargets() =>
			b_ignoreAllianceAlertForNonValidTargets;

		public bool RestartAttackTimerOnAreaDamageTurrets() =>
			b_restartAttackTimerOnAreaDamageTurrets;

		public bool ClearAlertStateIfNoTargetFound() =>
			b_clearAlertStateIfNoTargetFound;

		public bool MorePreciseTargetSelection() =>
			b_morePreciseTargetSelection;

		public bool MovingUnitsUseSimpleSelect() =>
			b_movingUnitsUseSimpleSelect;

		public bool UseSmarterHealer() =>
			b_useSmarterHealer;

		public bool UsePoisonAvoidance() =>
			b_usePoisonAvoidance;

		public bool RemoveUntriggeredTesla() =>
			b_removeUntriggeredTesla;

		public LogicResourceData GetAllianceCreateResourceData() =>
			m_allianceCreateResourceData;

		public LogicCharacterData GetVillage2StartUnitData() =>
			m_village2StartUnit;

		public LogicResourceData GetAttackResource() =>
			LogicDataTables.GetGoldData();

		public int GetVillage2FirstVictoryTrophies() =>
			i_village2FirstVictoryTrophies;

		public int GetVillage2FirstVictoryGold() =>
			i_village2FirstVictoryGold;

		public int GetVillage2FirstVictoryElixir() =>
			i_village2FirstVictoryElixir;

		public int GetFriendlyBattleCost(int townHallLevel) =>
			LogicDataTables.GetTownHallLevel(townHallLevel).GetFriendlyCost();

		public int GetVillage2HousingCost(int campCount) =>
			LogicGlobals.ByCampCount(ai_village2TroopHousingBuildCost, campCount);

		public int GetVillage2HousingBuildingTime(int campCount) =>
			LogicGlobals.ByCampCount(ai_village2TroopHousingBuildTimeSecs, campCount);

		public int GetReinforcementCampCost(int campCount) =>
			LogicGlobals.ByCampCount(ai_reinforcementCampCost, campCount);

		public int GetReinforcementCampBuildingTime(int campCount) =>
			LogicGlobals.ByCampCount(ai_reinforcementCampBuildTimeSecs, campCount);

		private static int ByCampCount(int[] values, int campCount) =>
			values[LogicMath.Clamp(campCount, 0, values.Length - 1)];

		/// <summary>Layouts 8 and up are sold for gems.</summary>
		public int GetLayoutUnlockGemPrice(int layoutId) =>
			layoutId >= 8 ? ai_layoutGemPrices[layoutId - 8] : 0;

		public int GetLayoutCountWithGemPrice() =>
			ai_layoutGemPrices.Length;

		public int GetClockTowerBoostSecs(int upgLevel)
		{
			if (ai_clockTowerBoostSecs.Length > upgLevel)
			{
				return ai_clockTowerBoostSecs[upgLevel];
			}

			return ai_clockTowerBoostSecs[ai_clockTowerBoostSecs.Length - 1];
		}

		public int GetTutorialTrainingSpeedUpCost() =>
			i_troopTrainingSpeedUpCostTutorial;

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

		public int GetAllianceScoreLimit(int idx) =>
			ai_allianceScoreLimit[idx];

		public int GetAllianceScoreLimitCount() =>
			ai_allianceScoreLimit.Length;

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
		public int GetSeasonalDefenseStrengthWeight(int totalModuleLevel) =>
			ai_seasonalDefenseStrengthWeights[totalModuleLevel];

		public int GetAttackShieldReduceHours(int idx)
		{
			if (idx >= ai_attackShieldReduceHours.Length)
			{
				idx = ai_attackShieldReduceHours.Length - 1;
			}

			return ai_attackShieldReduceHours[idx];
		}

		public bool BattlePassAutoProgressImpossibleTasks() =>
			b_battlePassAutoProgressImpossibleTasks;

		public int GetBattlePassRepurchaseRewardExtraPoints() =>
			i_battlePassRepurchaseRewardExtraPoints;

		public int GetBattlePassRepurchaseRewardMaxDaysAfterLast() =>
			i_battlePassRepurchaseRewardMaxDaysAfterLast;

		public int GetBattlePassStartingBuilderSeasonBankSize() =>
			i_battlePassStartingBuilderSeasonBankSize;

		public int GetBattlePassStartingSeasonBankSize() =>
			i_battlePassStartingSeasonBankSize;

		public int GetBattlePassTierSkipCost() =>
			i_battlePassTierSkipCost;

		public int GetClanGamesMaxTimeAfterEventForRewards() =>
			i_clanGamesMaxTimeAfterEventForRewards;

		public bool ClanGamesAutoExpireRewardsOnNewGames() =>
			b_clanGamesAutoExpireRewardsOnNewGames;

		public bool ClanGamesAutoExpireRewardsOnTimeLimit() =>
			b_clanGamesAutoExpireRewardsOnTimeLimit;

		public int GetClanGamesDelayAfterEndForScore() =>
			i_clanGamesDelayAfterEndForScore;

		public int GetClanGamesTimeBeforeEndLastTask() =>
			i_clanGamesTimeBeforeEndLastTask;

		public int GetClanGamesInitialTrashCooldown() =>
			i_clanGamesInitialTrashCooldown;

		public int GetClanGamesTrashCooldownIncrement() =>
			i_clanGamesTrashCooldownIncrement;

		public int GetClanGamesMaxTrashCooldown() =>
			i_clanGamesMaxTrashCooldown;

		public int GetClanGamesTrashCooldownSkipCostPercentage() =>
			i_clanGamesTrashCooldownSkipCostPercentage;

		public int GetClanGamesMinTownHall() =>
			i_clanGamesMinTownHall;

		public int GetProgressTrackEventTokenGoldConversionMultiplier() =>
			i_progressTrackEventTokenGoldConversionMultiplier;

		public int GetProgressTrackEventEndNotificationPeriodHours() =>
			i_progressTrackEventEndNotificationPeriodHours;

		public int GetBattlePassMinTownHall() =>
			i_battlePassMinTownHall;

		public int GetBattlePassResourceRewardAltGems() =>
			i_battlePassResourceRewardAltGems;

		public int GetBattlePassStartBonusMinDaysLeft() =>
			i_battlePassStartBonusMinDaysLeft;

		public int GetBattlePassStartBonusMaxDaysLeft() =>
			i_battlePassStartBonusMaxDaysLeft;

		public int GetBattlePassStartBonusMinPercentage() =>
			i_battlePassStartBonusMinPercentage;

		public int GetBattlePassStartBonusMaxPercentage() =>
			i_battlePassStartBonusMaxPercentage;

		public int GetMinAbsenceTriggerReengagementSeconds() =>
			i_minAbsenceTriggerReengagementSeconds;

		public int GetMaxAbsenceReengagementScalingSeconds() =>
			i_maxAbsenceReengagementScalingSeconds;

		public int GetMinTimeTriggerReengagementSeconds() =>
			i_minTimeTriggerReengagementSeconds;

		public int GetMinReengagementScaling() =>
			i_minReengagementScaling;

		public int GetMinReengagementTownHall() =>
			i_minReengagementTownHall;

		public int GetReengagementTrainingBoostSeconds() =>
			i_reengagementTrainingBoostSeconds;

		public int GetReengagementStarBonusBoostSeconds() =>
			i_reengagementStarBonusBoostSeconds;

		public int GetReengagementVillageGuardSeconds() =>
			i_reengagementVillageGuardSeconds;

		public int GetReengagementTrophyDecayPercentage() =>
			i_reengagementTrophyDecayPercentage;

		public int GetReengagementPvpVeryEasyAttackCount() =>
			i_reengagementPvpVeryEasyAttackCount;

		public int GetReengagementPvpEasyAttackCount() =>
			i_reengagementPvpEasyAttackCount;

		public int GetReengagementReinforcementCountdown() =>
			i_reengagementReinforcementCountdown;

		public int GetReengagementReinforcementMaxHousingFilled() =>
			i_reengagementReinforcementMaxHousingFilled;

		public int GetAutoReturnMainVillageSeconds() =>
			i_autoReturnMainVillageSeconds;

		public bool UseReengagementEvent() =>
			b_useReengagementEvent;

		public bool UseFallbackReengagement() =>
			b_useFallbackReengagement;

		public bool RevokeAllowNegativeResources() =>
			b_revokeAllowNegativeResources;

		public bool RevokeAllowNegativeBoosters() =>
			b_revokeAllowNegativeBoosters;

		public bool EventRewardOverflowAllowed() =>
			b_eventRewardOverflowAllowed;

		public int GetRecruitRecommenderOptInSeconds() =>
			i_recruitRecommenderOptInSeconds;

		public int GetClanTagCount() =>
			i_clanTagCount;

		public bool IsChatTaggingEnabled() =>
			b_enableChatTagging;

		public bool IsSupportCreatorEnabled() =>
			b_supportCreatorEnabled;

		public int GetSupportCreatorValidSeconds() =>
			i_supportCreatorValidSeconds;

		public int GetTownHallUpgradeEasyAttackCount() =>
			i_townHallUpgradeEasyAttackCount;

		public int GetNameChangeCooldownSeconds() =>
			i_nameChangeCooldownSeconds;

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

		public int GetShoveledObstacleMaxCount() =>
			i_shoveledObstacleMaxCount;

		public int GetMinBuildingsForValidLegendLayout() =>
			i_minBuildingsForValidLegendLayout;

		public bool IsTemporaryResearcherAvailable(LogicLevel level) =>
			level.GetCalendar().GetFirstActiveCalendarEventOfType(LogicCalendarEventTemporaryResearcher.EVENT_TYPE) is LogicCalendarEventTemporaryResearcher researcher && level.GetTownHallLevel(0) >= researcher.GetRequiredTownHallLevel() - 1;

		public int GetTemporaryResearcherCost(LogicCombatItemData data, LogicLevel level) =>
			level.GetCalendar().GetFirstActiveCalendarEventOfType(LogicCalendarEventTemporaryResearcher.EVENT_TYPE) is LogicCalendarEventTemporaryResearcher researcher ? researcher.GetCost(data, level) : -1;

		public bool IsTraderEnabled() =>
			b_enableTrader;

		public int GetMinTownHallLevelForTrader() =>
			i_minTownHallLevelForTrader;

		public int GetMinTownHallLevelForTraderGemOffers() =>
			i_minTownHallLevelForTraderGemOffers;

		public bool IsWarToolsEnabled() =>
			b_useWarTools;

		public bool CanElderEditWarToolsNotes() =>
			b_canElderEditWarToolsNotes;

		public bool CanMemberEditWarToolsNotes() =>
			b_canMemberEditWarToolsNotes;

		public int GetAirWardenTargetedEffectOffset() =>
			i_airWardenTargetedEffectOffset;

		public int GetMaxSpawnDistance() =>
			i_maxSpawnDistance;

		public int GetMaxSpawnDistanceCapital() =>
			i_maxSpawnDistanceCapital;

		public int GetTornadoSiegeForceTier() =>
			i_tornadoSiegeForceTier;

		public bool ApplyActiveSpellsForDeployedTroops() =>
			b_applyActiveSpellsForDeployedTroops;

		public int GetReviveMaxHitpoints() =>
			i_reviveMaxHitpoints;

		public int GetPetSpawnDelay() =>
			i_petSpawnDelay;

		public bool BoosterMaxOutHeroes() =>
			b_boosterMaxOutHeroes;

		public bool SiegeMachineUseDoubleTapDeployFix() =>
			b_siegeMachineUseDoubleTapDeployFix;

		public bool UseDeployStep3StarsWarningPopup() =>
			b_useDeployStep3StarsWarningPopup;
	}
}