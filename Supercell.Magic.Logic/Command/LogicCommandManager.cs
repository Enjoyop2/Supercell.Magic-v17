namespace Supercell.Magic.Logic.Command
{
    using System;
    using Supercell.Magic.Logic.Command.Battle;
    using Supercell.Magic.Logic.Command.Home;
    using Supercell.Magic.Logic.Command.Listener;
    using Supercell.Magic.Logic.Command.Server;
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Logic.Mode;
    using Supercell.Magic.Titan.DataStream;
    using Supercell.Magic.Titan.Debug;
    using Supercell.Magic.Titan.Json;
    using Supercell.Magic.Titan.Util;
    using Supercell.Magic.Logic.Command.Debug;

    public class LogicCommandManager
    {
        // Limit nested commands to protect the stack.
        private const int MAX_NESTED_COMMANDS = 8;

        [ThreadStatic]
        private static int m_decodeDepth;

        private LogicLevel m_level;
        private LogicCommandManagerListener m_listener;
        private LogicArrayList<LogicCommand> m_commandList;

        private readonly LogicCommandRateLimiter m_rateLimiter;
        private readonly bool m_rateLimiterEnabled;

        public LogicCommandManager(LogicLevel level)
        {
            this.m_level = level;
            this.m_commandList = new LogicArrayList<LogicCommand>();
            this.m_rateLimiter = new LogicCommandRateLimiter(100, 30);
            this.m_rateLimiter.SetRate(70, 10);
            this.m_rateLimiterEnabled = LogicDataTables.GetGlobals().IsCommandRateLimiterSupported();
        }

        public void Destruct()
        {
            if (this.m_commandList != null)
            {
                for (int i = 0; i < this.m_commandList.Size(); i++)
                    this.m_commandList[i]?.Destruct();

                this.m_commandList.Clear();
                this.m_commandList = null;
            }

            this.SetListener(null);
            this.m_level = null;
        }

        public void SetListener(LogicCommandManagerListener listener)
        {
            this.m_listener?.Destruct();
            this.m_listener = listener;
        }

        public LogicArrayList<LogicCommand> GetCommandList()
        {
            return this.m_commandList;
        }

        public void AddCommand(LogicCommand command)
        {
            if (command != null)
            {
                if (this.m_level.GetState() != 4 || this.m_level.AllowLayoutChanges(false) && command.IsCapitalDistrictEditModeCommand())
                {
                    this.m_commandList.Add(command);
                }
                else
                {
                    command.Destruct();
                }
            }
        }

        public void Decode(ByteStream stream)
        {
            for (int i = this.m_commandList.Size() - 1; i >= 0; i--)
            {
                this.m_commandList[i].Destruct();
                this.m_commandList.Remove(i);
            }

            stream.EnableCheckSum(false);

            for (int i = 0, commandCount = stream.ReadInt(); i < commandCount; i++)
            {
                this.m_commandList.Add(LogicCommandManager.DecodeCommand(stream));
            }

            stream.EnableCheckSum(true);
        }

        public void Encode(ChecksumEncoder encoder)
        {
            encoder.EnableCheckSum(false);
            encoder.WriteInt(this.m_commandList.Size());

            for (int i = 0; i < this.m_commandList.Size(); i++)
            {
                LogicCommand command = this.m_commandList[i];

                encoder.WriteInt((int) command.GetCommandType());
                command.Encode(encoder);
            }

            encoder.EnableCheckSum(true);
        }

        public bool IsCommandAllowedInCurrentState(LogicCommand command)
        {
            int commandType = (int) command.GetCommandType();
            int state = this.m_level.GetState();

            if (commandType >= 5000 && commandType < 7000)
            {
                if (!this.m_level.AllowLayoutChanges(false))
                {
                    Debugger.Error("Execute command failed! Command is only allowed in home state. Code=" + commandType);
                    return false;
                }
            }
            else if (commandType >= 7000 && commandType < 8000)
            {
                if (state != 2 && state != 5)
                {
                    Debugger.Error("Execute command failed! Command is only allowed in attack state. Code=" + commandType);
                    return false;
                }
            }
            else if (commandType < 5000)
            {
                return state == 1 ||
                       state == 4 && this.m_level.GetGameMode().GetVisitType() == 9 ||
                       this.m_level.IsInCombatState() && commandType == (int) LogicCommandType.BUILDER_BASE_BATTLE_NEXT_STAGE && this.m_level.GetVillageType() == 1;
            }

            return true;
        }

        public void SubTick()
        {
            int subTick = this.m_level.GetLogicTime().GetTick();

            for (int i = 0; i < this.m_commandList.Size(); i++)
            {
                LogicCommand command = this.m_commandList[i];

                if (command.GetExecuteSubTick() < subTick)
                {
                    this.m_commandList.Remove(i--);

                    Debugger.Error(string.Format("Execute command failed! Command should have been executed already. (type={0} server_tick={1} command_tick={2})",
                                                 command.GetCommandType(),
                                                 subTick,
                                                 command.GetExecuteSubTick()));
                }
                else if (command.GetExecuteSubTick() == subTick)
                {
                    this.m_commandList.Remove(i--);

                    if (this.IsCommandAllowedInCurrentState(command) &&
                        (this.m_level.GetState() != 4 || this.m_level.AllowLayoutChanges(false) && command.IsCapitalDistrictEditModeCommand()) &&
                        (!this.IsWaitingForPauseResolve() || command.IsPauseResolveCommand()))
                    {
                        // The replay and listener still receive excess attack commands.
                        if (this.IsAboveRateLimit(command) || command.Execute(this.m_level) == 0)
                        {
                            this.m_listener?.CommandExecuted(command);
                            this.m_level.GetReplay()?.RecordCommand(command);
                        }
                    }
                    else if (this.m_level.GetState() == 5)
                    {
                        Debugger.Error(string.Format("Execute command failed! Command not allowed in current state. (type={0} current_state={1})",
                                                     command.GetCommandType(),
                                                     this.m_level.GetState()));
                    }
                }
            }
        }

        private bool IsWaitingForPauseResolve()
        {
            LogicGameMode gameMode = this.m_level.GetGameMode();
            return gameMode != null && gameMode.GetState() == 2 && gameMode.IsBattleFinalized() && !gameMode.IsBattleOver();
        }

        private bool IsAboveRateLimit(LogicCommand command)
        {
            int commandType = (int) command.GetCommandType();
            return this.m_rateLimiterEnabled && commandType >= 7000 && commandType < 8000 && !this.m_rateLimiter.ConsumeToken(command.GetExecuteSubTick(), 1);
        }

        public static LogicCommand CreateCommand(LogicCommandType type)
        {
            LogicCommand command = type switch
            {
                LogicCommandType.JOIN_ALLIANCE => new LogicJoinAllianceCommand(),
                LogicCommandType.LEAVE_ALLIANCE => new LogicLeaveAllianceCommand(),
                LogicCommandType.CHANGE_AVATAR_NAME => new LogicChangeAvatarNameCommand(),
                LogicCommandType.DONATE_ALLIANCE_UNIT => new LogicDonateAllianceUnitCommand(),
                LogicCommandType.ALLIANCE_UNIT_RECEIVED => new LogicAllianceUnitReceivedCommand(),
                LogicCommandType.ALLIANCE_SETTINGS_CHANGED => new LogicAllianceSettingsChangedCommand(),
                LogicCommandType.DIAMONDS_ADDED => new LogicDiamondsAddedCommand(),
                LogicCommandType.CHANGE_ALLIANCE_ROLE => new LogicChangeAllianceRoleCommand(),
                LogicCommandType.WAR_LOOT_AWARDED => new LogicWarLootAwardedCommand(),
                LogicCommandType.DONATE_ALLIANCE_WAR_UNIT => new LogicDonateAllianceWarUnitCommand(),
                LogicCommandType.PERSONAL_WAR_PREFERENCE_CHANGED => new LogicPersonalWarPreferenceChangedCommand(),
                LogicCommandType.ALLIANCE_EXP_EARNED => new LogicAllianceExpEarnedCommand(),
                LogicCommandType.RESET_AVATAR_NAME_CHANGE_STATE => new LogicResetAvatarNameChangeStateCommand(),
                LogicCommandType.AVATAR_TOURNAMENT_RESULT => new LogicAvatarTournamentResultCommand(),
                LogicCommandType.CHALLENGE_UPDATED => new LogicChallengeUpdatedCommand(),
                LogicCommandType.DUEL_LOOT_AWARDED => new LogicDuelLootAwardedCommand(),
                LogicCommandType.ALLIANCE_GAMES_TASK_RESERVED => new LogicAllianceGamesTaskReservedCommand(),
                LogicCommandType.ALLIANCE_GAMES_UPDATE_ALLIANCE_PROGRESS => new LogicAllianceGamesUpdateAllianceProgressCommand(),
                LogicCommandType.ALLIANCE_GAMES_TASK_COMPLETED => new LogicAllianceGamesTaskCompletedCommand(),
                LogicCommandType.ALLIANCE_GAMES_UPDATE_PLAYER_SCORE => new LogicAllianceGamesUpdatePlayerScoreCommand(),
                LogicCommandType.ALLIANCE_GAMES_TASK_END_CHANGED => new LogicAllianceGamesTaskEndChangedCommand(),
                LogicCommandType.SET_MATCHMAKING_TYPE => new LogicSetMatchmakingTypeCommand(),
                LogicCommandType.CHANGE_DEFENDER_SCORE => new LogicChangeDefenderScoreCommand(),
                LogicCommandType.BUY_LEGEND_SHIELD => new LogicBuyLegendShieldCommand(),
                LogicCommandType.BREAK_LEGEND_SHIELD => new LogicBreakLegendShieldCommand(),
                LogicCommandType.SET_LEGEND_MATCHMAKING_TIMESTAMPS => new LogicSetLegendMatchmakingTimestampsCommand(),
                LogicCommandType.SET_CREATOR_TAG => new LogicSetCreatorTagCommand(),
                LogicCommandType.UPDATE_HOUSE_PARTS => new LogicUpdateHousePartsCommand(),
                LogicCommandType.ALLIANCE_DISTRICT_MEMBER_LEAVE => new LogicAllianceDistrictMemberLeaveCommand(),
                LogicCommandType.BUILDER_BASE_SCORE_CHANGED => new LogicBuilderBaseScoreChangedCommand(),
                LogicCommandType.DELIVER_OFFER_PURCHASE => new LogicDeliverOfferPurchaseCommand(),
                LogicCommandType.BUILDER_BASE_DEFENSE_LOOT_AWARDED => new LogicBuilderBaseDefenseLootAwardedCommand(),
                LogicCommandType.ADD_AVATAR_BAN_INFO => new LogicAddAvatarBanInfoCommand(),
                LogicCommandType.REVOKE_AVATAR_BAN_INFO => new LogicRevokeAvatarBanInfoCommand(),
                LogicCommandType.GRANT_RESOURCE => new LogicGrantResourceCommand(),
                LogicCommandType.ALLIANCE_EVENT_PROGRESS_CONTRIBUTION_FAILED => new LogicAllianceEventProgressContributionFailedCommand(),
                LogicCommandType.UPDATE_LEAGUE_GROUP_TIMESTAMP => new LogicUpdateLeagueGroupTimestampCommand(),
                LogicCommandType.UPDATE_CALENDAR_EVENTS => new LogicUpdateCalendarEventsCommand(),
                LogicCommandType.UPDATE_LEAGUE_SEASON_RESULT => new LogicUpdateLeagueSeasonResultCommand(),
                LogicCommandType.UPDATE_LEAGUE_SCORE => new LogicUpdateLeagueScoreCommand(),
                LogicCommandType.UPDATE_LEAGUE_GROUP_SCORE => new LogicUpdateLeagueGroupScoreCommand(),
                LogicCommandType.PUBLISH_ALLIANCE_NOTICE_FAILED => new LogicPublishAllianceNoticeFailedCommand(),
                LogicCommandType.ALLIANCE_EVENT_PROGRESS_UPDATE_AVATAR_LOCKED_ALLIANCE => new LogicAllianceEventProgressUpdateAvatarLockedAllianceCommand(),
                LogicCommandType.UPDATE_CAPITAL_INFO => new LogicUpdateCapitalInfoCommand(),
                LogicCommandType.UPDATE_LAST_EVENT_BATTLE_PASS_SEASON_TYPE => new LogicUpdateLastEventBattlePassSeasonType(),
                LogicCommandType.TRANSACTIONS_REVOKED => new LogicTransactionsRevokedCommand(),
                LogicCommandType.APPLY_CRAFTING_TRADE_RESULT => new LogicApplyCraftingTradeResultCommand(),
                LogicCommandType.INITIALIZE_OFFER_STATES => new LogicInitializeOfferStatesCommand(),
                LogicCommandType.ALLIANCE_EVENT_PROGRESS_CLAIM_REWARD => new LogicAllianceEventProgressClaimRewardCommand(),
                LogicCommandType.APPLY_COLLECTION_ITEM_TRADE_RESULT => new LogicApplyCollectionItemTradeResultCommand(),
                LogicCommandType.OFFER_STATE_UPDATED => new LogicOfferStateUpdatedCommand(),
                LogicCommandType.CONTINUE_OFFER_PURCHASE => new LogicContinueOfferPurchaseCommand(),
                LogicCommandType.APPLY_CAPITAL_UPGRADE_DONATION => new LogicApplyCapitalUpgradeDonation(),
                LogicCommandType.TRANSFER_COLLECTION_ITEM => new LogicTransferCollectionItemCommand(),
                LogicCommandType.V2_HOME_DATA => new LogicV2HomeDataCommand(),
                LogicCommandType.UPDATE_PURCHASE_COUNT => new LogicUpdatePurchaseCountCommand(),
                LogicCommandType.UPDATE_PRICING_COUNTRY_SERVER => new LogicUpdatePricingCountryServerCommand(),
                LogicCommandType.UPDATE_LEAGUE_GROUP => new LogicUpdateLeagueGroupCommand(),
                LogicCommandType.ALLIANCE_EVENT_PROGRESS_UPDATE_PROGRESS => new LogicAllianceEventProgressUpdateProgressCommand(),
                LogicCommandType.BUILDER_BASE_BATTLE_NEXT_STAGE => new LogicBuilderBaseBattleNextStageCommand(),
                LogicCommandType.COMMAND_FAILED => new LogicCommandFailedCommand(),

                LogicCommandType.SELECT_RANDOM_SKINS => new LogicSelectRandomSkinsCommand(),
                LogicCommandType.SPEED_UP_CRAFTING_TRADE_REQUEST => new LogicSpeedUpCraftingTradeRequestCommand(),
                LogicCommandType.UPGRADE_WEAPON => new LogicUpgradeWeaponCommand(),
                LogicCommandType.SET_FRIENDLY_CHALLENGE_DIFFICULTY => new LogicSetFriendlyChallengeDifficultyCommand(),
                LogicCommandType.SPEED_UP_CONSTRUCTION => new LogicSpeedUpConstructionCommand(),
                LogicCommandType.CANCEL_CONSTRUCTION => new LogicCancelConstructionCommand(),
                LogicCommandType.SET_RANDOM_BACKGROUNDS_MODE => new LogicSetRandomBackgroundsModeCommand(),
                LogicCommandType.UPGRADE_SEASONAL_DEFENSE_MODULE => new LogicUpgradeSeasonalDefenseModuleCommand(),
                LogicCommandType.PURCHASE_SKIN => new LogicPurchaseSkinCommand(),
                LogicCommandType.COLLECT_RESOURCES => new LogicCollectResourcesCommand(),
                LogicCommandType.CHANGE_LAYOUT => new LogicSwitchLayoutCommand(),
                LogicCommandType.START_FORGE => new LogicStartForgeCommand(),
                LogicCommandType.TRAIN_UNIT => new LogicTrainUnitCommand(),
                LogicCommandType.TOGGLE_HERO_MODE => new LogicToggleHeroModeCommand(),
                LogicCommandType.CANCEL_UNIT_PRODUCTION => new LogicCancelUnitProductionCommand(),
                LogicCommandType.BOOST_BUILDING => new LogicBoostBuildingCommand(),
                LogicCommandType.CLAIM_CHALLENGE_CAMPAIGN_REWARD => new LogicClaimChallengeCampaignRewardCommand(),
                LogicCommandType.REQUEST_ALLIANCE_UNITS => new LogicRequestAllianceUnitsCommand(),
                LogicCommandType.BUY_TRADER_OFFER => new LogicBuyTraderOfferCommand(),
                LogicCommandType.SPEED_UP_FORGE => new LogicSpeedUpForgeCommand(),
                LogicCommandType.COMPLETE_CRAFTING_ORDER => new LogicCompleteCraftingOrderCommand(),
                LogicCommandType.SET_RANDOM_SKINS_MODE => new LogicSetRandomSkinsModeCommand(),
                LogicCommandType.INITIATE_CRAFTING_RESOURCE_TRADE => new LogicInitiateCraftingResourceTradeCommand(),
                LogicCommandType.SPEED_UP_UPGRADE_UNIT => new LogicSpeedUpUpgradeUnitCommand(),
                LogicCommandType.SAVE_ARMY_TO_LOADOUT => new LogicSaveArmyToLoadoutCommand(),
                LogicCommandType.CANCEL_FORGE => new LogicCancelForgeCommand(),
                LogicCommandType.UNLOCK_BUILDING => new LogicUnlockBuildingCommand(),
                LogicCommandType.SET_SHOW_LAST_RAID_SEASON_RESULTS_SCREEN => new LogicSetShowLastRaidSeasonResultsScreenCommand(),
                LogicCommandType.SHOVEL_OBSTACLE => new LogicShovelObstacleCommand(),
                LogicCommandType.PUBLISH_ALLIANCE_NOTICE => new LogicPublishAllianceNoticeCommand(),
                LogicCommandType.CLAIM_ACHIEVEMENT_REWARD => new LogicClaimAchievementRewardCommand(),
                LogicCommandType.UPDATE_PUSH_NOTIFICATION_SETTINGS => new LogicUpdatePushNotificationSettings(),
                LogicCommandType.SAVE_ACTIVE_ARMY_TO_LOADOUT => new LogicSaveActiveArmyToLoadoutCommand(),
                LogicCommandType.REMOVE_ALL_EDIT_MODE => new LogicRemoveAllEditModeCommand(),
                LogicCommandType.ARMY_LOADOUT_RENAME => new LogicArmyLoadoutRenameCommand(),
                LogicCommandType.MERGE_BUILDING => new LogicMergeBuildingCommand(),
                LogicCommandType.MARK_HERO_PROGRESSION_REWARD_SEEN => new LogicMarkHeroProgressionRewardSeenCommand(),
                LogicCommandType.RUSH_STREAK => new LogicRushStreakCommand(),
                LogicCommandType.TOGGLE_ATTACK_MODE => new LogicToggleAttackModeCommand(),
                LogicCommandType.SELF_DONATE_ALLIANCE_UNITS => new LogicSelfDonateAllianceUnitsCommand(),
                LogicCommandType.REORDER_PRESET_LOADOUT => new LogicReorderPresetLoadoutCommand(),
                LogicCommandType.PURCHASE_CHAIN_OFFER_STEP => new LogicPurchaseChainOfferStepCommand(),
                LogicCommandType.SWAP_BUILDING => new LogicSwapBuildingCommand(),
                LogicCommandType.OPEN_REWARD_BOX => new LogicOpenRewardBoxCommand(),
                LogicCommandType.UPGRADE_CHARACTER_ITEM => new LogicUpgradeCharacterItemCommand(),
                LogicCommandType.CLAIM_ANNIVERSARY_REWARD => new LogicClaimAnniversaryRewardCommand(),
                LogicCommandType.COLLECT_STREAK_BANK => new LogicCollectStreakBankCommand(),
                LogicCommandType.BREAK_SHIELD => new LogicBreakShieldCommand(),
                LogicCommandType.SEND_ALLIANCE_MAIL => new LogicSendAllianceMailCommand(),
                LogicCommandType.JOIN_ALLIANCE_WAR_LEAGUE => new LogicJoinAllianceWarLeagueCommand(),
                LogicCommandType.CLAIM_COLLECTION_TIER_REWARD => new LogicClaimCollectionTierRewardCommand(),
                LogicCommandType.EXECUTE_DELIVERY => new LogicExecuteDeliveryCommand(),
                LogicCommandType.SPEED_UP_TROOP_REQUEST => new LogicSpeedUpTroopRequestCommand(),
                LogicCommandType.SET_BUILDER_MENU_SETTINGS => new LogicSetBuilderMenuSettingsCommand(),
                LogicCommandType.SELECT_PET_IN_ARMY_LOADOUT => new LogicSelectPetInArmyLoadoutCommand(),
                LogicCommandType.SHARE_REPLAY => new LogicShareReplayCommand(),
                LogicCommandType.CLAIM_HERO_PROGRESSION_REWARD => new LogicClaimHeroProgressionRewardCommand(),
                LogicCommandType.VISIT_HERO_TAVERN => new LogicVisitHeroTavernCommand(),
                LogicCommandType.SET_ALCHEMIST_RESOURCE_AMOUNT => new LogicSetAlchemistResourceAmountCommand(),
                LogicCommandType.ELDER_KICK => new LogicElderKickCommand(),
                LogicCommandType.EDIT_MODE_SHOWN => new LogicEditModeShownCommand(),
                LogicCommandType.TOGGLE_AUTO_USE_VILLAGER => new LogicToggleAutoUseVillagerCommand(),
                LogicCommandType.ACTIVATE_MINI_LEVEL_BUILDING => new LogicActivateMiniLevelBuildingCommand(),
                LogicCommandType.UPGRADE_BUILDING => new LogicUpgradeBuildingCommand(),
                LogicCommandType.START_BUILDER_APPRENTICE_JOB => new LogicStartBuilderApprenticeJobCommand(),
                LogicCommandType.TOGGLE_CLAN_CASTLE_SLEEP => new LogicToggleClanCastleSleepCommand(),
                LogicCommandType.REMOVE_TROOP_VILLAGE2 => new LogicRemoveTroopVillage2Command(),
                LogicCommandType.REMOVE_ALL_TROOPS_VILLAGE2 => new LogicRemoveAllTroopsVillage2Command(),
                LogicCommandType.MOVE_BUILDING => new LogicMoveBuildingCommand(),
                LogicCommandType.REMOVE_UNIT => new LogicRemoveUnitCommand(),
                LogicCommandType.UNPAUSE_BOOST => new LogicUnpauseBoostCommand(),
                LogicCommandType.SET_LAYOUT_STATE => new LogicSetLayoutStateCommand(),
                LogicCommandType.SET_ACTIVE_ARMY_LOADOUT => new LogicSetActiveArmyLoadoutCommand(),
                LogicCommandType.SEEN_PROGRESS_TRACK_EVENT_SCORE => new LogicSeenProgressTrackEventScoreCommand(),
                LogicCommandType.COLLECT_PROGRESS_TRACK_EVENT_PASSIVE_RESOURCE => new LogicCollectProgressTrackEventPassiveResourceCommand(),
                LogicCommandType.SHARE_LAYOUT => new LogicShareLayoutCommand(),
                LogicCommandType.SET_INTRO_SEEN => new LogicSetIntroSeenCommand(),
                LogicCommandType.SEEN_PRACTICE_LEVELS => new LogicSeenPracticeLevelsCommand(),
                LogicCommandType.BUY_SUPER_LICENCE => new LogicBuySuperLicenceCommand(),
                LogicCommandType.SET_SEEN_VILLAGE_BACKGROUND => new LogicSetSeenVillageBackgroundCommand(),
                LogicCommandType.CANCEL_GUARDIAN_UPGRADE => new LogicCancelGuardianUpgradeCommand(),
                LogicCommandType.START_ALLIANCE_WAR => new LogicStartAllianceWarCommand(),
                LogicCommandType.SPEED_UP_GUARDIAN_UPGRADE => new LogicSpeedUpGuardianUpgradeCommand(),
                LogicCommandType.SELECT_HERO_ITEM_IN_ARMY_LOADOUT => new LogicSelectHeroItemInArmyLoadoutCommand(),
                LogicCommandType.CANCEL_ALLIANCE_WAR => new LogicCancelAllianceWarCommand(),
                LogicCommandType.TAKE_ALLIANCE_WAR_SNAP_SHOT => new LogicTakeAllianceWarSnapShotCommand(),
                LogicCommandType.SELECT_HERO_MODE_IN_ARMY_LOADOUT => new LogicSelectHeroModeInArmyLoadoutCommand(),
                LogicCommandType.TRANSFER_WAR_RESOURCES => new LogicTransferWarResourcesCommand(),
                LogicCommandType.INITIATE_COLLECTION_ITEM_TRADE => new LogicInitiateCollectionItemTradeCommand(),
                LogicCommandType.WAR_TROOP_REQUEST_MESSAGE => new LogicWarTroopRequestMessageCommand(),
                LogicCommandType.SWAP_DEFENSIVE_HERO => new LogicSwapDefensiveHeroCommand(),
                LogicCommandType.SET_RED_STATE => new LogicSetRedStateCommand(),
                LogicCommandType.HELP_OPENED => new LogicHelpOpenedCommand(),
                LogicCommandType.SET_COSMETIC_SHOP_ITEM_SEEN => new LogicSetCosmeticShopItemSeenCommand(),
                LogicCommandType.BUY_PRIZE_SHOP_ITEM => new LogicBuyPrizeShopItemCommand(),
                LogicCommandType.APPLY_ACTIVE_ARMY_HEROES => new LogicApplyActiveArmyHeroesCommand(),
                LogicCommandType.TRADE_COLLECTION_ITEM => new LogicTradeCollectionItemCommand(),
                LogicCommandType.COLLECT_CRAFTING_EVENT_RESOURCES => new LogicCollectCraftingEventResourcesCommand(),
                LogicCommandType.BUY_BUILDING => new LogicBuyBuildingCommand(),
                LogicCommandType.REFRESH_SEASONAL_DEFENSE => new LogicRefreshSeasonalDefenseCommand(),
                LogicCommandType.SET_PERSONAL_WAR_PREFERENCE => new LogicSetPersonalWarPreferenceCommand(),
                LogicCommandType.SEEN_MINI_LEVEL_REMOVED => new LogicSeenMiniLevelRemovedCommand(),
                LogicCommandType.CHANGE_VILLAGE_BACKGROUND => new LogicChangeVillageBackgroundCommand(),
                LogicCommandType.STREAK_EVENT_TRANSITION_SEEN => new LogicStreakEventTransitionSeen(),
                LogicCommandType.SET_ACCOUNT_FLAG_TO_LEVEL => new LogicSetAccountFlagToLevelCommand(),
                LogicCommandType.EQUIP_CHARACTER_ITEM => new LogicEquipCharacterItemCommand(),
                LogicCommandType.CHALLENGE => new LogicChallengeCommand(),
                LogicCommandType.STORE_DECO => new LogicStoreDecoCommand(),
                LogicCommandType.MOVE_VILLAGE_EDIT_MODE => new LogicMoveVillageEditModeCommand(),
                LogicCommandType.SWAP_BUILDING_EDIT_MODE => new LogicSwapBuildingEditModeCommand(),
                LogicCommandType.REORDER_TRAINING => new LogicReorderTrainingCommand(),
                LogicCommandType.SET_PERSISTENT_BOOL => new LogicSetPersistentBoolCommand(),
                LogicCommandType.ATTACK_NPC => new LogicAttackNpcCommand(),
                LogicCommandType.REFRESH_CRAFTING_ORDER => new LogicRefreshCraftingOrderCommand(),
                LogicCommandType.FRIENDS_LIST_OPENED => new LogicFriendsListOpenedCommand(),
                LogicCommandType.SET_TRIGGER_HERO_ABILITY_ON_DEATH_PREFERENCE => new LogicSetTriggerHeroAbilityOnDeathPreferenceCommand(),
                LogicCommandType.CHALLENGE_FRIEND_CANCEL => new LogicChallengeFriendCancelCommand(),
                LogicCommandType.START_LEGEND_LEAGUE_MATCHMAKING => new LogicStartLegendLeagueMatchmakingCommand(),
                LogicCommandType.SEND_ARRANGED_WAR_REQUEST => new LogicSendArrangedWarRequestCommand(),
                LogicCommandType.BUY_EMOTE => new LogicBuyEmoteCommand(),
                LogicCommandType.SPEED_UP_HERO_UPGRADE => new LogicSpeedUpHeroUpgradeCommand(),
                LogicCommandType.SET_EMOTE_SEEN => new LogicSetEmoteSeenCommand(),
                LogicCommandType.SELECT_WAR_BASE_FOR_ARRANGED_WAR => new LogicSelectWarBaseForArrangedWar(),
                LogicCommandType.SEEN_MINI_LEVEL_INFO => new LogicSeenMiniLevelInfoCommand(),
                LogicCommandType.MARK_LEAGUE_PLACEMENT_SEEN => new LogicMarkLeaguePlacementSeenCommand(),
                LogicCommandType.CANCEL_SEASONAL_DEFENSE_UPGRADE => new LogicCancelSeasonalDefenseUpgradeCommand(),
                LogicCommandType.SET_SCID_CAMPAIGN_ID => new LogicSetScidCampaignIdCommand(),
                LogicCommandType.SAVE_FRIENDLY_ARMY => new LogicSaveFriendlyArmyCommand(),
                LogicCommandType.MARK_GUARDIAN_MENU_SEEN => new LogicMarkGuardianMenuSeenCommand(),
                LogicCommandType.ROTATE_BUILDING => new LogicRotateBuildingCommand(),
                LogicCommandType.CHANGE_HERO_SELECTED => new LogicChangeHeroSelectedCommand(),
                LogicCommandType.NAME_PRESET => new LogicNamePresetCommand(),
                LogicCommandType.MOVE_MULTIPLE_BUILDING => new LogicMoveMultipleBuildingsCommand(),
                LogicCommandType.SET_DECO_SELECTED_ANIM_INDEX => new LogicSetDecoSelectedAnimIndexCommand(),
                LogicCommandType.CONFIRM_STREAK_BREAK => new LogicConfirmStreakBreakCommand(),
                LogicCommandType.SET_ITEM_SEEN => new LogicSetItemSeenCommand(),
                LogicCommandType.START_OFFER_PURCHASE => new LogicStartOfferPurchaseCommand(),
                LogicCommandType.HIRE_TEMPORARY_WORKER => new LogicHireTemporaryWorkerCommand(),
                LogicCommandType.MARK_SEASONAL_DEFENSE_RESET_SEEN => new LogicMarkSeasonalDefenseResetSeenCommand(),
                LogicCommandType.SPEED_UP_TRAINING_VILLAGE2 => new LogicSpeedUpTrainingVillage2Command(),
                LogicCommandType.SET_LAST_SEEN => new LogicSetLastSeenCommand(),
                LogicCommandType.SPEED_UP_BOOST_COOLDOWN => new LogicSpeedUpBoostCooldownCommand(),
                LogicCommandType.PURCHASE_EVENT_PASS_TIER => new LogicPurchaseEventPassTierCommand(),
                LogicCommandType.CLAIM_STREAK_EVENT_REWARD => new LogicClaimStreakEventRewardCommand(),
                LogicCommandType.SET_CURRENT_VILLAGE => new LogicSetCurrentVillageCommand(),
                LogicCommandType.SET_LEAGUE_MEDAL_SHOP_ITEM_SEEN => new LogicSetLeagueMedalShopItemSeenCommand(),
                LogicCommandType.START_SEASONAL_DEFENSE_SEASON => new LogicStartSeasonalDefenseSeasonCommand(),
                LogicCommandType.GEAR_UP_BUILDING => new LogicGearUpBuildingCommand(),
                LogicCommandType.ALLIANCE_LEVEL_SEEN => new LogicAllianceLevelSeenCommand(),
                LogicCommandType.REWARD_BOX_OPEN_SEEN => new LogicRewardBoxOpenSeenCommand(),
                LogicCommandType.CANCEL_HERO_UPGRADE => new LogicCancelHeroUpgradeCommand(),
                LogicCommandType.SPEED_UP_VILLAGE2_LOOT_TIMER => new LogicSpeedUpVillage2LootTimer(),
                LogicCommandType.TOGGLE_WALL_GATE => new LogicToggleWallGateCommand(),
                LogicCommandType.ACCOUNT_BOUND => new LogicAccountBoundCommand(),
                LogicCommandType.START_ESPORTS_ARRANGED_WAR => new LogicStartEsportsArrangedWar(),
                LogicCommandType.BUY_COLLECTION_OFFER => new LogicBuyCollectionOfferCommand(),
                LogicCommandType.START_SCID_OFFER_PURCHASE => new LogicStartScidOfferPurchaseCommand(),
                LogicCommandType.CLAIM_EVENT_TRACK_REWARD => new LogicClaimEventTrackRewardCommand(),
                LogicCommandType.UPGRADE_MINI_LEVEL => new LogicUpgradeMiniLevelCommand(),
                LogicCommandType.CANCEL_CHALLENGE => new LogicCancelChallengeCommand(),
                LogicCommandType.TRAIN_UNIT_VILLAGE2 => new LogicTrainUnitVillage2Command(),
                LogicCommandType.ALLIANCE_GAMES_START_TASK_RESERVATION => new LogicAllianceGamesStartTaskReservationCommand(),
                LogicCommandType.ALLIANCE_GAMES_COMPLETE_TASK => new LogicAllianceGamesCompleteTaskCommand(),
                LogicCommandType.CLAIM_DAILY_LOGIN_REWARD => new LogicClaimDailyLoginRewardCommand(),
                LogicCommandType.ALLIANCE_GAMES_DISCARD_TASK => new LogicAllianceGamesDiscardTaskCommand(),
                LogicCommandType.BUY_TRAP => new LogicBuyTrapCommand(),
                LogicCommandType.ALLIANCE_GAMES_PARTICIPATE => new LogicAllianceGamesParticipateCommand(),
                LogicCommandType.SET_CURRENT_STAGE => new LogicSetCurrentStageCommand(),
                LogicCommandType.ALLIANCE_GAMES_SPEED_UP_PERSONAL_COOLDOWN => new LogicAllianceGamesSpeedUpPersonalCooldownCommand(),
                LogicCommandType.UPGRADE_UNIT => new LogicUpgradeUnitCommand(),
                LogicCommandType.SELL_HERO_PROGRESSION_REWARD => new LogicSellHeroProgressionRewardCommand(),
                LogicCommandType.SELECT_ALCHEMIST_RESOURCE_TARGET => new LogicSelectAlchemistResourceTargetCommand(),
                LogicCommandType.ALLIANCE_GAMES_FINALISE_ALLIANCE_SCORE => new LogicAllianceGamesFinaliseAllianceScoreCommand(),
                LogicCommandType.MESSAGE_WRAPPER => new LogicMessageWrapperCommand(),
                LogicCommandType.SELL_BOOSTER => new LogicSellBoosterCommand(),
                LogicCommandType.SELECT_SKIN_INTERACTION_STATE => new LogicSelectSkinInteractionStateCommand(),
                LogicCommandType.SELECT_ALCHEMIST_RESOURCE_SOURCE => new LogicSelectAlchemistResourceSourceCommand(),
                LogicCommandType.SET_LAST_SEEN_FINISHED_TASK => new LogicSetLastSeenFinishedTaskCommand(),
                LogicCommandType.SPEED_UP_COLLECTION_ITEM_REQUEST => new LogicSpeedUpCollectionItemRequestCommand(),
                LogicCommandType.SET_SEEN_TRADER_OFFER => new LogicSetSeenTraderOfferCommand(),
                LogicCommandType.SEEN_STREAK_EVENT => new LogicSeenStreakEventCommand(),
                LogicCommandType.SET_WAR_NOTES => new LogicSetWarNotesCommand(),
                LogicCommandType.SWITCH_DEFENSIVE_LAYOUT => new LogicSwitchDefensiveLayoutCommand(),
                LogicCommandType.SET_SCENERY_EVENT_PROGRESS => new LogicSetSceneryEventProgressCommand(),
                LogicCommandType.WAR_CALL_FOR_TARGET => new LogicWarCallForTargetCommand(),
                LogicCommandType.UPGRADE_VILLAGER_APPRENTICE => new LogicUpgradeVillagerApprenticeCommand(),
                LogicCommandType.SET_SHOP_PERSONALISATION_PREFERENCE => new LogicSetShopPersonalisationPreferenceCommand(),
                LogicCommandType.UPDATE_REINFORCEMENT_UNITS => new LogicUpdateReinforcementUnitsCommand(),
                LogicCommandType.CHANGE_AVATAR_NAME_BY_USER => new LogicChangeAvatarNameByUserCommand(),
                LogicCommandType.SELECT_SEASONAL_DEFENSE => new LogicSelectSeasonalDefenseCommand(),
                LogicCommandType.REORDER_UNIT_IN_ARMY_LOADOUT => new LogicReorderUnitInArmyLoadoutCommand(),
                LogicCommandType.CLAIM_HERO_PROGRESSION_LEVEL_REWARD => new LogicClaimHeroProgressionLevelRewardCommand(),
                LogicCommandType.SET_SHOW_TROOP_REQUEST_PREFERENCE => new LogicSetShowTroopRequestPreferenceCommand(),
                LogicCommandType.BUY_SHIELD => new LogicBuyShieldCommand(),
                LogicCommandType.SEND_WAR_LEAGUE_BONUSES => new LogicSendWarLeagueBonusesCommand(),
                LogicCommandType.ADD_CLAN_PROGRESS_EVENT_CONTRIBUTION => new LogicAddClanProgressEventContributionCommand(),
                LogicCommandType.START_PROGRESS_TRACK_EVENT => new LogicStartProgressTrackEventCommand(),
                LogicCommandType.INTERACT_WITH_SCENERY_EVENT => new LogicInteractWithSceneryEventCommand(),
                LogicCommandType.SEEN_PROGRESS_TRACK_EVENT => new LogicSeenProgressTrackEventCommand(),
                LogicCommandType.ACCEPT_ARRANGED_WAR => new LogicAcceptArrangedWarCommand(),
                LogicCommandType.CLAIM_PROGRESS_TRACK_EVENT_REWARD => new LogicClaimProgressTrackEventRewardCommand(),
                LogicCommandType.COLLECT_LOOT_FROM_OBSTACLE => new LogicCollectLootFromObstacleCommand(),
                LogicCommandType.BUY_EVENT_SHOP_ITEM => new LogicBuyEventShopItemCommand(),
                LogicCommandType.CLAIM_TROOP_EVENT_REWARD => new LogicClaimTroopEventRewardCommand(),
                LogicCommandType.TOGGLE_MULTIPLE_WALL_GATES => new LogicToggleMultipleWallGatesCommand(),
                LogicCommandType.CLAIM_TASK_EVENT_REWARD => new LogicClaimTaskEventRewardCommand(),
                LogicCommandType.START_BATTLE_PASS_SEASON => new LogicStartBattlePassSeasonCommand(),
                LogicCommandType.CONFIRM_PARENTAL_CONSENT => new LogicConfirmParentalConsentCommand(),
                LogicCommandType.CLAIM_BATTLE_PASS_REWARD => new LogicClaimBattlePassRewardCommand(),
                LogicCommandType.FREE_WORKER => new LogicFreeWorkerCommand(),
                LogicCommandType.PURCHASE_BATTLE_PASS_TIER => new LogicPurchaseBattlePassTierCommand(),
                LogicCommandType.SEEN_BATTLE_PASS_TASK_COMPLETED => new LogicSeenBattlePassTaskCompletedCommand(),
                LogicCommandType.CANCEL_OFFER_PURCHASE => new LogicCancelOfferPurchaseCommand(),
                LogicCommandType.SEEN_BATTLE_PASS_SCORE => new LogicSeenBattlePassScoreCommand(),
                LogicCommandType.CHIEFS_JOURNEY_SEEN_NEW_TOWN_HALL => new LogicChiefsJourneySeenNewTownHallCommand(),
                LogicCommandType.SELECT_GUARDIAN => new LogicSelectGuardianCommand(),
                LogicCommandType.CLEAR_OBSTACLE => new LogicClearObstacleCommand(),
                LogicCommandType.UPDATE_LEGEND_LEAGUE_LAYOUT => new LogicUpdateLegendLeagueLayoutCommand(),
                LogicCommandType.START_CRAFTING_EVENT => new LogicStartCraftingEventCommand(),
                LogicCommandType.MOVE_BUILDING_EDIT_MODE => new LogicMoveBuildingEditModeCommand(),
                LogicCommandType.SIGN_UP_LEGENDARY_MATCHMAKING => new LogicSignUpLegendaryMatchmakingCommand(),
                LogicCommandType.CLAIM_ALLIANCE_GAMES_REWARDS => new LogicClaimAllianceGamesRewardsCommand(),
                LogicCommandType.COPY_LAYOUT => new LogicCopyLayoutCommand(),
                LogicCommandType.UPGRADE_BUILDING_WITH_UPGRADE_TASKS => new LogicUpgradeBuildingWithUpgradeTasksCommand(),
                LogicCommandType.SET_ACTION_EMOTE => new LogicSetActionEmoteCommand(),
                LogicCommandType.CLAIM_REWARD_FROM_INTERMEDIATE_STORAGE => new LogicClaimRewardFromIntermediateStorageCommand(),
                LogicCommandType.TRADE_CRAFTING_RESOURCES => new LogicTradeCraftingResourcesCommand(),
                LogicCommandType.NPC_UNLOCK_SEEN => new LogicNpcUnlockSeenCommand(),
                LogicCommandType.SIGN_UP_FOR_LEAGUE_GROUP => new LogicSignUpForLeagueGroupCommand(),
                LogicCommandType.COLLECT_LOOT_CART => new LogicCollectLootCartCommand(),
                LogicCommandType.REVIVE_GAMES_TASK => new LogicReviveGamesTaskCommand(),
                LogicCommandType.ACTIVATE_TOWN_HALL_UPGRADE_BOOSTS => new LogicActivateTownHallUpgradeBoostsCommand(),
                LogicCommandType.SAVE_BASE_LAYOUT => new LogicSaveBaseLayoutCommand(),
                LogicCommandType.CLAIM_GAMES_PERSONAL_REWARD => new LogicClaimGamesPersonalRewardCommand(),
                LogicCommandType.CREATE_WAR_SIGNUP_ENTRY => new LogicCreateWarSignupEntryCommand(),
                LogicCommandType.START_SET_CREATOR_TAG => new LogicStartSetCreatorTagCommand(),
                LogicCommandType.SWAP_OFFENSIVE_HERO => new LogicSwapOffensiveHeroCommand(),
                LogicCommandType.SET_PLAYER_AVAILABLE_FOR_RECRUITING => new LogicSetPlayerAvailableForRecruitingCommand(),
                LogicCommandType.BUY_DECO => new LogicBuyDecoCommand(),
                LogicCommandType.SET_PLAYER_TAGS => new LogicSetPlayerTagsCommand(),
                LogicCommandType.UPGRADE_MULTIPLE_BUILDINGS => new LogicUpgradeMultipleBuildingsCommand(),
                LogicCommandType.SEEN_BATTLE_PASS_SEASON => new LogicSeenBattlePassSeasonCommand(),
                LogicCommandType.CLAIM_EXPENDABLE_GRANT => new LogicClaimExpendableGrantCommand(),
                LogicCommandType.SET_REJECTED_INVITE_COUNT => new LogicSetRejectedInviteCountCommand(),
                LogicCommandType.MARK_CRAFTING_TRADE_REQUEST => new LogicMarkCraftingTradeRequestCommand(),
                LogicCommandType.START_RESEARCHER_APPRENTICE_JOB => new LogicStartResearcherApprenticeJobCommand(),
                LogicCommandType.REMOVE_UNIT_FROM_ARMY_LOADOUT => new LogicRemoveUnitFromArmyLoadoutCommand(),
                LogicCommandType.SEEN_VILLAGER_APPRENTICE => new LogicSeenVillagerApprenticeCommand(),
                LogicCommandType.CANCEL_SUPER_LICENCE => new LogicCancelSuperLicenceCommand(),
                LogicCommandType.SET_DONATION_TYPE_PREFERENCE => new LogicSetDonationTypePreferenceCommand(),
                LogicCommandType.NEW_SHOP_ITEMS_SEEN => new LogicNewShopItemsSeenCommand(),
                LogicCommandType.SELECT_BUILDING_VARIANT => new LogicSelectBuildingVariantCommand(),
                LogicCommandType.START_PLACING_BUILDING => new LogicStartPlacingBuildingCommand(),
                LogicCommandType.SET_FRIENDLY_ARMY_LOADOUT => new LogicSetFriendlyArmyLoadoutCommand(),
                LogicCommandType.CHANGE_PET => new LogicChangePetCommand(),
                LogicCommandType.PURCHASE_VILLAGE_BACKGROUND => new LogicPurchaseVillageBackgroundCommand(),
                LogicCommandType.TOGGLE_BUILDING_MODE => new LogicToggleBuildingModeCommand(),
                LogicCommandType.MOVE_MULTIPLE_BUILDINGS_EDIT_MODE => new LogicMoveMultipleBuildingsEditModeCommand(),
                LogicCommandType.ACCEPT_TOS => new LogicAcceptTosCommand(),
                LogicCommandType.ADD_UNIT_TO_ARMY_LOADOUT => new LogicAddUnitToArmyLoadoutCommand(),
                LogicCommandType.ASSIGN_RESOURCE_CONVERSION_JOB => new LogicAssignResourceConversionJobCommand(),
                LogicCommandType.SEEN_COMPLETED_UPGRADES => new LogicSeenCompletedUpgradesCommand(),
                LogicCommandType.SET_EVENT_SHOP_SEEN => new LogicSetEventShopSeenCommand(),
                LogicCommandType.SET_HERO_MODE_HOME => new LogicSetHeroModeHomeCommand(),
                LogicCommandType.SET_PLAYER_AGE => new LogicSetPlayerAgeCommand(),
                LogicCommandType.SET_BUILDER_BASE_DEFENSES_SEEN => new LogicSetBuilderBaseDefensesSeenCommand(),
                LogicCommandType.COLLECT_FORGE => new LogicCollectForgeCommand(),
                LogicCommandType.UPGRADE_HERO => new LogicUpgradeHeroCommand(),
                LogicCommandType.UPDATE_ALLIANCE_CASTLE => new LogicUpdateAllianceCastleCommand(),
                LogicCommandType.START_LEAGUE_GROUP_MATCHMAKING => new LogicStartLeagueGroupMatchmakingCommand(),
                LogicCommandType.CONFIRM_CALENDAR_EVENT => new LogicConfirmCalendarEventCommand(),
                LogicCommandType.REMOVE_CURRENT_WAR_SIGNUP_ENTRY => new LogicRemoveCurrentWarSignupEntryCommand(),
                LogicCommandType.DISCOUNT_BUBBLE_SEEN => new LogicDiscountBubbleSeenCommand(),
                LogicCommandType.CLAIM_CLAN_PROGRESS_EVENT_REWARD => new LogicClaimClanProgressEventRewardCommand(),
                LogicCommandType.APPLY_FRIENDLY_ARMY_HEROES => new LogicApplyFriendlyArmyHeroesCommand(),
                LogicCommandType.GOLD_PASS_INFO_SCREEN_TEASER_SEEN => new LogicGoldPassInfoScreenTeaserSeenCommand(),
                LogicCommandType.TOGGLE_HERO_SLEEP => new LogicToggleHeroSleepCommand(),
                LogicCommandType.PLACE_PENDING_BUILDING => new LogicPlacePendingBuildingCommand(),
                LogicCommandType.BUY_RESOURCES => new LogicBuyResourcesCommand(),
                LogicCommandType.SET_CHARACTER_ITEM_INTERACTION_STATE => new LogicSetCharacterItemInteractionStateCommand(),
                LogicCommandType.CLEAR_ARMY_LOADOUT => new LogicClearArmyLoadoutCommand(),
                LogicCommandType.TOGGLE_LEAGUE_AUTO_SIGNUP => new LogicToggleLeagueAutoSignupCommand(),
                LogicCommandType.PURCHASE_PROGRESS_TRACK_EVENT_TIER => new LogicPurchaseProgressTrackEventTierCommand(),
                LogicCommandType.SELECT_WEAPON_MODE => new LogicSelectWeaponModeCommand(),
                LogicCommandType.GEM_COMPLETE_COLLECTION_ITEM => new LogicGemCompleteCollectionItemCommand(),
                LogicCommandType.CHANGE_CHARACTER_SKIN => new LogicChangeCharacterSkinCommand(),
                LogicCommandType.UPGRADE_GUARDIAN => new LogicUpgradeGuardianCommand(),
                LogicCommandType.CLAIM_COLLECTION_RARITY_REWARD => new LogicClaimCollectionRarityRewardCommand(),
                LogicCommandType.CLAIM_PROGRESS_TRACK_EVENT_EXTRA_TOKENS => new LogicClaimProgressTrackEventExtraTokensCommand(),
                LogicCommandType.SET_NEWS_STORY_SEEN => new LogicSetNewsStorySeenCommand(),
                LogicCommandType.SET_SEEN_ALLIANCE_GAMES => new LogicSetSeenAllianceGamesCommand(),
                LogicCommandType.SELECT_RANDOM_BACKGROUNDS => new LogicSelectRandomBackgroundsCommand(),
                LogicCommandType.REORDER_LOADOUT_HEROES => new LogicReorderLoadoutHeroesCommand(),
                LogicCommandType.REMOVE_ALL_UNITS_FROM_ARMY_LOADOUT => new LogicRemoveAllUnitsFromArmyLoadoutCommand(),
                LogicCommandType.EVENT_SEEN => new LogicEventSeenCommand(),
                LogicCommandType.SELECT_HERO_IN_ARMY_LOADOUT => new LogicSelectHeroInArmyLoadoutCommand(),
                LogicCommandType.ENTER_CAPITAL => new LogicEnterCapitalCommand(),
                LogicCommandType.MARK_LEAGUE_NOTIFICATION_SEEN => new LogicMarkLeagueNotificationSeenCommand(),
                LogicCommandType.BUY_MULTIPLE_RESOURCES => new LogicBuyMultipleResourcesCommand(),
                LogicCommandType.REACTIVATE_HERO_PROGRESSION_REWARD => new LogicReactivateHeroProgressionRewardCommand(),
                LogicCommandType.REFRESH_DEFENSIVE_LAYOUT => new LogicRefreshDefensiveLayoutCommand(),
                LogicCommandType.BUY_LAYOUT_SLOT => new LogicBuyLayoutSlotCommand(),
                LogicCommandType.SHARE_ARMY => new LogicShareArmyCommand(),

                LogicCommandType.MOVE_CONTROLLED => new LogicMoveControlledCommand(),
                LogicCommandType.BUILDER_BASE_CHANGE_HERO => new LogicBuilderBaseChangeHeroCommand(),
                LogicCommandType.TRIGGER_HERO_ABILITY => new LogicTriggerHeroAbility(),
                LogicCommandType.WAR_REQUEST_ATTACK_DATA => new LogicWarRequestAttackDataCommand(),
                LogicCommandType.WAR_INSERT_ATTACK_DATA => new LogicWarInsertAttackDataCommand(),
                LogicCommandType.SET_ALLIANCE_UNIT_DEPLOYMENT_METHOD => new LogicSetAllianceUnitDeploymentMethodCommand(),
                LogicCommandType.UNPAUSE_MAX_ARMY_BOOST => new LogicUnpauseMaxArmyBoostCommand(),
                LogicCommandType.TOGGLE_DEPLOY_STEPS => new LogicToggleDeployStepsCommand(),
                LogicCommandType.SET_BATTLE_FAST_FORWARD => new LogicSetBattleFastForwardCommand(),
                LogicCommandType.SET_HERO_MODE_BATTLE => new LogicSetHeroModeBattleCommand(),
                LogicCommandType.BUILDER_BASE_PLACE_ATTACKER => new LogicBuilderBasePlaceAttackerCommand(),
                LogicCommandType.CAST_SPELL => new LogicCastSpellCommand(),
                LogicCommandType.END_COMBAT => new LogicEndCombatCommand(),
                LogicCommandType.SWITCH_CONTROL => new LogicSwitchControlCommand(),
                LogicCommandType.PLACE_HERO => new LogicPlaceHeroCommand(),
                LogicCommandType.BUILDER_BASE_CHANGE_UNIT => new LogicBuilderBaseChangeUnitCommand(),
                LogicCommandType.PLACE_RECALLED_UNITS => new LogicPlaceRecalledUnitsCommand(),
                LogicCommandType.PLACE_ALLIANCE_PORTAL => new LogicPlaceAlliancePortalCommand(),
                LogicCommandType.TRIGGER_UNIT_ABILITY => new LogicTriggerUnitAbility(),
                LogicCommandType.RESPOND_TO_BATTLE_ACTION => new LogicRespondToBattleActionCommand(),
                LogicCommandType.PLACE_ATTACKER => new LogicPlaceAttackerCommand(),

                LogicCommandType.MATCHMAKING => new LogicMatchmakingCommand(),
                LogicCommandType.USE_BOOSTER => new LogicUseBoosterCommand(),
                LogicCommandType.SET_ACCEPTED_CHAT_RULES_VERSION => new LogicSetAcceptedChatRulesVersionCommand(),
                LogicCommandType.MISSION_PROGRESS => new LogicMissionProgressCommand(),
                LogicCommandType.TACTICAL_VIEW_TIME_RECORD => new LogicTacticalViewTimeRecordCommand(),
                LogicCommandType.DEBUG => new LogicDebugCommand(),
                _ => null
            };

            if (command == null)
                Debugger.Warning("LogicCommandManager::createCommand() - Unknown command type: " + type);

            return command;
        }

        public static LogicCommand DecodeCommand(ByteStream stream)
        {
            LogicCommand command = LogicCommandManager.CreateCommand((LogicCommandType) stream.ReadInt());

            if (command == null)
            {
                Debugger.Warning("LogicCommandManager::decodeCommand() - command is null");
            }
            else
            {
                if (LogicCommandManager.m_decodeDepth >= LogicCommandManager.MAX_NESTED_COMMANDS)
                {
                    Debugger.Error("LogicCommandManager::decodeCommand() - too many nested commands");
                }

                LogicCommandManager.m_decodeDepth += 1;

                try
                {
                    command.Decode(stream);
                }
                finally
                {
                    LogicCommandManager.m_decodeDepth -= 1;
                }
            }

            return command;
        }

        public static void EncodeCommand(ChecksumEncoder encoder, LogicCommand command)
        {
            encoder.WriteInt((int) command.GetCommandType());
            command.Encode(encoder);
        }

        public static LogicCommand LoadCommandFromJSON(LogicJSONObject jsonObject)
        {
            LogicJSONNumber jsonNumber = jsonObject.GetJSONNumber("ct");

            if (jsonNumber == null)
            {
                Debugger.Error("loadCommandFromJSON - Unknown command type");
            }
            else
            {
                LogicCommand command = LogicCommandManager.CreateCommand((LogicCommandType) jsonNumber.GetIntValue());

                if (command != null)
                {
                    command.LoadFromJSON(jsonObject.GetJSONObject("c"));
                }

                return command;
            }

            return null;
        }

        public static void SaveCommandToJSON(LogicJSONObject jsonObject, LogicCommand command)
        {
            jsonObject.Put("ct", new LogicJSONNumber((int) command.GetCommandType()));
            jsonObject.Put("c", command.GetJSONForReplay());
        }
    }
}
