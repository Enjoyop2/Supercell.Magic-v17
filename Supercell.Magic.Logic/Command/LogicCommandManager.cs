namespace Supercell.Magic.Logic.Command
{
    using System;
    using Supercell.Magic.Logic.Command.Battle;
    using Supercell.Magic.Logic.Command.Home;
    using Supercell.Magic.Logic.Command.Listener;
    using Supercell.Magic.Logic.Command.Server;
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Titan.DataStream;
    using Supercell.Magic.Titan.Debug;
    using Supercell.Magic.Titan.Json;
    using Supercell.Magic.Titan.Util;
    using Supercell.Magic.Logic.Command.Debug;

    public class LogicCommandManager
    {
        // Not in Game.i64: commands carry follow-up commands, and thousands inside each other overflow the stack of the server.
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
                for (int i = this.m_commandList.Size() - 1; i >= 0; i--)
                {
                    this.m_commandList[i].Destruct();
                    this.m_commandList.Remove(i);
                }

                this.m_commandList = null;
            }

            this.m_listener = null;
            this.m_level = null;
        }

        public void SetListener(LogicCommandManagerListener listener)
        {
            this.m_listener = listener;
        }

        public LogicArrayList<LogicCommand> GetCommandList()
        {
            return this.m_commandList;
        }

        public void AddCommand(LogicCommand command)
        {
            // v17.360.13 LogicCommandManager::addCommand (0x10086CD9C)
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
            // v17.360.13 LogicCommandManager::isCommandAllowedInCurrentState (0x10086D784)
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
                // Visit type 9 is the clan capital, command 1628 is LogicBuilderBaseBattleNextStageCommand.
                return state == 1 ||
                       state == 4 && this.m_level.GetGameMode().GetVisitType() == 9 ||
                       this.m_level.IsInCombatState() && commandType == 1628 && this.m_level.GetVillageType() == 1;
            }

            // Not in Game.i64: the release client refuses debug commands (10000 and above), but the admin tool sends them.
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
                        (this.m_level.GetState() != 4 || this.m_level.AllowLayoutChanges(false) && command.IsCapitalDistrictEditModeCommand()))
                    {
                        // The listener and the replay also get the attack commands above the limit, which do nothing.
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

        private bool IsAboveRateLimit(LogicCommand command)
        {
            int commandType = (int) command.GetCommandType();
            return this.m_rateLimiterEnabled && commandType >= 7000 && commandType < 8000 && !this.m_rateLimiter.ConsumeToken(command.GetExecuteSubTick(), 1);
        }

        public static LogicCommand CreateCommand(LogicCommandType type)
        {
            LogicCommand command = null;

            if ((int) type < 5000)
            {
                switch (type)
                {
                    case LogicCommandType.JOIN_ALLIANCE:
                        command = new LogicJoinAllianceCommand();
                        break;
                    case LogicCommandType.LEAVE_ALLIANCE:
                        command = new LogicLeaveAllianceCommand();
                        break;
                    case LogicCommandType.CHANGE_AVATAR_NAME:
                        command = new LogicChangeAvatarNameCommand();
                        break;
                    case LogicCommandType.DONATE_ALLIANCE_UNIT:
                        command = new LogicDonateAllianceUnitCommand();
                        break;
                    case LogicCommandType.ALLIANCE_UNIT_RECEIVED:
                        command = new LogicAllianceUnitReceivedCommand();
                        break;
                    case LogicCommandType.ALLIANCE_SETTINGS_CHANGED:
                        command = new LogicAllianceSettingsChangedCommand();
                        break;
                    case LogicCommandType.DIAMONDS_ADDED:
                        command = new LogicDiamondsAddedCommand();
                        break;
                    case LogicCommandType.CHANGE_ALLIANCE_ROLE:
                        command = new LogicChangeAllianceRoleCommand();
                        break;
                    case LogicCommandType.WAR_LOOT_AWARDED:
                        command = new LogicWarLootAwardedCommand();
                        break;
                    case LogicCommandType.DONATE_ALLIANCE_WAR_UNIT:
                        command = new LogicDonateAllianceWarUnitCommand();
                        break;
                    case LogicCommandType.CHANGE_LEAGUE:
                        command = new LogicChangeLeagueCommand();
                        break;
                    case LogicCommandType.DISBAND_LEAGUE:
                        command = new LogicDisbandLeagueCommand();
                        break;
                    case LogicCommandType.PERSONAL_WAR_PREFERENCE_CHANGED:
                        command = new LogicPersonalWarPreferenceChangedCommand();
                        break;
                    case LogicCommandType.ALLIANCE_EXP_EARNED:
                        command = new LogicAllianceExpEarnedCommand();
                        break;
                    case LogicCommandType.RESET_AVATAR_NAME_CHANGE_STATE:
                        command = new LogicResetAvatarNameChangeStateCommand();
                        break;
                    case LogicCommandType.AVATAR_TOURNAMENT_RESULT:
                        command = new LogicAvatarTournamentResultCommand();
                        break;
                    case LogicCommandType.TRANSACTIONS_REVOKED:
                        command = new LogicTransactionsRevokedCommand();
                        break;
                    case LogicCommandType.CHALLENGE_UPDATED:
                        command = new LogicChallengeUpdatedCommand();
                        break;
                    case LogicCommandType.CONTINUE_OFFER_PURCHASE:
                        command = new LogicContinueOfferPurchaseCommand();
                        break;
                    case LogicCommandType.UPDATE_CALENDAR_EVENTS:
                        command = new LogicUpdateCalendarEventsCommand();
                        break;
                    case LogicCommandType.UPDATE_LAST_EVENT_BATTLE_PASS_SEASON_TYPE:
                        command = new LogicUpdateLastEventBattlePassSeasonType();
                        break;
                    case LogicCommandType.ALLIANCE_GAMES_TASK_RESERVED:
                        command = new LogicAllianceGamesTaskReservedCommand();
                        break;
                    case LogicCommandType.ALLIANCE_GAMES_UPDATE_ALLIANCE_PROGRESS:
                        command = new LogicAllianceGamesUpdateAllianceProgressCommand();
                        break;
                    case LogicCommandType.ALLIANCE_GAMES_TASK_COMPLETED:
                        command = new LogicAllianceGamesTaskCompletedCommand();
                        break;
                    case LogicCommandType.ALLIANCE_GAMES_UPDATE_PLAYER_SCORE:
                        command = new LogicAllianceGamesUpdatePlayerScoreCommand();
                        break;
                    case LogicCommandType.ALLIANCE_GAMES_TASK_END_CHANGED:
                        command = new LogicAllianceGamesTaskEndChangedCommand();
                        break;
                    case LogicCommandType.OFFER_STATE_UPDATED:
                        command = new LogicOfferStateUpdatedCommand();
                        break;
                    case LogicCommandType.INITIALIZE_OFFER_STATES:
                        command = new LogicInitializeOfferStatesCommand();
                        break;
                    case LogicCommandType.UPDATE_PURCHASE_COUNT:
                        command = new LogicUpdatePurchaseCountCommand();
                        break;
                    case LogicCommandType.DELIVER_OFFER_PURCHASE:
                        command = new LogicDeliverOfferPurchaseCommand();
                        break;
                    case LogicCommandType.DUEL_LOOT_AWARDED:
                        command = new LogicDuelLootAwardedCommand();
                        break;
                    case LogicCommandType.COMMAND_FAILED:
                        command = new LogicCommandFailedCommand();
                        break;
                    case LogicCommandType.SET_MATCHMAKING_TYPE:
                        command = new LogicSetMatchmakingTypeCommand();
                        break;
                    case LogicCommandType.CHANGE_DEFENDER_SCORE:
                        command = new LogicChangeDefenderScoreCommand();
                        break;
                    case LogicCommandType.BUY_LEGEND_SHIELD:
                        command = new LogicBuyLegendShieldCommand();
                        break;
                    case LogicCommandType.BREAK_LEGEND_SHIELD:
                        command = new LogicBreakLegendShieldCommand();
                        break;
                    case LogicCommandType.SET_LEGEND_MATCHMAKING_TIMESTAMPS:
                        command = new LogicSetLegendMatchmakingTimestampsCommand();
                        break;
                    case LogicCommandType.SET_CREATOR_TAG:
                        command = new LogicSetCreatorTagCommand();
                        break;
                    case LogicCommandType.UPDATE_HOUSE_PARTS:
                        command = new LogicUpdateHousePartsCommand();
                        break;
                    case LogicCommandType.ALLIANCE_DISTRICT_MEMBER_LEAVE:
                        command = new LogicAllianceDistrictMemberLeaveCommand();
                        break;
                    case LogicCommandType.BUILDER_BASE_SCORE_CHANGED:
                        command = new LogicBuilderBaseScoreChangedCommand();
                        break;
                    case LogicCommandType.BUILDER_BASE_DEFENSE_LOOT_AWARDED:
                        command = new LogicBuilderBaseDefenseLootAwardedCommand();
                        break;
                    case LogicCommandType.ADD_AVATAR_BAN_INFO:
                        command = new LogicAddAvatarBanInfoCommand();
                        break;
                    case LogicCommandType.REVOKE_AVATAR_BAN_INFO:
                        command = new LogicRevokeAvatarBanInfoCommand();
                        break;
                    case LogicCommandType.UPDATE_CAPITAL_INFO:
                        command = new LogicUpdateCapitalInfoCommand();
                        break;
                    case LogicCommandType.BUILDER_BASE_BATTLE_NEXT_STAGE:
                        command = new LogicBuilderBaseBattleNextStageCommand();
                        break;
                    case LogicCommandType.UPDATE_PRICING_COUNTRY_SERVER:
                        command = new LogicUpdatePricingCountryServerCommand();
                        break;
                    case LogicCommandType.PUBLISH_ALLIANCE_NOTICE_FAILED:
                        command = new LogicPublishAllianceNoticeFailedCommand();
                        break;
                    case LogicCommandType.ALLIANCE_EVENT_PROGRESS_UPDATE_AVATAR_LOCKED_ALLIANCE:
                        command = new LogicAllianceEventProgressUpdateAvatarLockedAllianceCommand();
                        break;
                    case LogicCommandType.ALLIANCE_EVENT_PROGRESS_CONTRIBUTION_FAILED:
                        command = new LogicAllianceEventProgressContributionFailedCommand();
                        break;
                    case LogicCommandType.ALLIANCE_EVENT_PROGRESS_CLAIM_REWARD:
                        command = new LogicAllianceEventProgressClaimRewardCommand();
                        break;
                    case LogicCommandType.APPLY_CAPITAL_UPGRADE_DONATION:
                        command = new LogicApplyCapitalUpgradeDonation();
                        break;
                    case LogicCommandType.V2_HOME_DATA:
                        command = new LogicV2HomeDataCommand();
                        break;

                    default:
                    {
                        Debugger.Warning("LogicCommandManager::createCommand() - Unknown command type: " + type);
                        break;
                    }
                }
            }
            else
            {
                switch (type)
                {
                    case LogicCommandType.BUY_BUILDING:
                        command = new LogicBuyBuildingCommand();
                        break;

                    case LogicCommandType.MOVE_BUILDING:
                        command = new LogicMoveBuildingCommand();
                        break;

                    case LogicCommandType.UPGRADE_BUILDING:
                        command = new LogicUpgradeBuildingCommand();
                        break;

                    case LogicCommandType.SPEED_UP_CONSTRUCTION:
                        command = new LogicSpeedUpConstructionCommand();
                        break;

                    case LogicCommandType.CANCEL_CONSTRUCTION:
                        command = new LogicCancelConstructionCommand();
                        break;

                    case LogicCommandType.COLLECT_RESOURCES:
                        command = new LogicCollectResourcesCommand();
                        break;

                    case LogicCommandType.CLEAR_OBSTACLE:
                        command = new LogicClearObstacleCommand();
                        break;

                    case LogicCommandType.TRAIN_UNIT:
                        command = new LogicTrainUnitCommand();
                        break;

                    case LogicCommandType.CANCEL_UNIT_PRODUCTION:
                        command = new LogicCancelUnitProductionCommand();
                        break;

                    case LogicCommandType.BUY_TRAP:
                        command = new LogicBuyTrapCommand();
                        break;

                    case LogicCommandType.REQUEST_ALLIANCE_UNITS:
                        command = new LogicRequestAllianceUnitsCommand();
                        break;

                    case LogicCommandType.BUY_DECO:
                        command = new LogicBuyDecoCommand();
                        break;

                    case LogicCommandType.SPEED_UP_TRAINING:
                        command = new LogicSpeedUpTrainingCommand();
                        break;

                    case LogicCommandType.SPEED_UP_CLEARING:
                        command = new LogicSpeedUpClearingCommand();
                        break;


                    case LogicCommandType.UPGRADE_UNIT:
                        command = new LogicUpgradeUnitCommand();
                        break;

                    case LogicCommandType.SPEED_UP_UPGRADE_UNIT:
                        command = new LogicSpeedUpUpgradeUnitCommand();
                        break;

                    case LogicCommandType.BUY_RESOURCES:
                        command = new LogicBuyResourcesCommand();
                        break;

                    case LogicCommandType.MISSION_PROGRESS:
                        command = new LogicMissionProgressCommand();
                        break;

                    case LogicCommandType.UNLOCK_BUILDING:
                        command = new LogicUnlockBuildingCommand();
                        break;

                    case LogicCommandType.FREE_WORKER:
                        command = new LogicFreeWorkerCommand();
                        break;

                    case LogicCommandType.BUY_SHIELD:
                        command = new LogicBuyShieldCommand();
                        break;

                    case LogicCommandType.CLAIM_ACHIEVEMENT_REWARD:
                        command = new LogicClaimAchievementRewardCommand();
                        break;

                    case LogicCommandType.TOGGLE_ATTACK_MODE:
                        command = new LogicToggleAttackModeCommand();
                        break;

                    case LogicCommandType.BOOST_BUILDING:
                        command = new LogicBoostBuildingCommand();
                        break;

                    case LogicCommandType.UPGRADE_HERO:
                        command = new LogicUpgradeHeroCommand();
                        break;

                    case LogicCommandType.SPEED_UP_HERO_UPGRADE:
                        command = new LogicSpeedUpHeroUpgradeCommand();
                        break;

                    case LogicCommandType.SET_CURRENT_STAGE:
                        command = new LogicSetCurrentStageCommand();
                        break;

                    case LogicCommandType.SWITCH_DEFENSIVE_LAYOUT:
                        command = new LogicSwitchDefensiveLayoutCommand();
                        break;

                    case LogicCommandType.BUY_LAYOUT_SLOT:
                        command = new LogicBuyLayoutSlotCommand();
                        break;

                    case LogicCommandType.REMOVE_ALL_EDIT_MODE:
                        command = new LogicRemoveAllEditModeCommand();
                        break;

                    case LogicCommandType.SWAP_DEFENSIVE_HERO:
                        command = new LogicSwapDefensiveHeroCommand();
                        break;
                    case LogicCommandType.TOGGLE_CLAN_CASTLE_SLEEP:
                        command = new LogicToggleClanCastleSleepCommand();
                        break;
                    case LogicCommandType.TOGGLE_HERO_SLEEP:
                        command = new LogicToggleHeroSleepCommand();
                        break;

                    case LogicCommandType.SPEED_UP_HERO_HEALTH:
                        command = new LogicSpeedUpHeroHealthCommand();
                        break;

                    case LogicCommandType.CANCEL_HERO_UPGRADE:
                        command = new LogicCancelHeroUpgradeCommand();
                        break;

                    case LogicCommandType.NEW_SHOP_ITEMS_SEEN:
                        command = new LogicNewShopItemsSeenCommand();
                        break;

                    case LogicCommandType.MOVE_MULTIPLE_BUILDING:
                        command = new LogicMoveMultipleBuildingsCommand();
                        break;

                    case LogicCommandType.BREAK_SHIELD:
                        command = new LogicBreakShieldCommand();
                        break;

                    case LogicCommandType.SEND_ALLIANCE_MAIL:
                        command = new LogicSendAllianceMailCommand();
                        break;

                    case LogicCommandType.START_BATTLE_PASS_SEASON:
                        command = new LogicStartBattlePassSeasonCommand();
                        break;
                    case LogicCommandType.CLAIM_BATTLE_PASS_REWARD:
                        command = new LogicClaimBattlePassRewardCommand();
                        break;
                    case LogicCommandType.PURCHASE_BATTLE_PASS_TIER:
                        command = new LogicPurchaseBattlePassTierCommand();
                        break;
                    case LogicCommandType.SEEN_BATTLE_PASS_TASK_COMPLETED:
                        command = new LogicSeenBattlePassTaskCompletedCommand();
                        break;
                    case LogicCommandType.SEEN_BATTLE_PASS_SCORE:
                        command = new LogicSeenBattlePassScoreCommand();
                        break;
                    case LogicCommandType.SEEN_BATTLE_PASS_SEASON:
                        command = new LogicSeenBattlePassSeasonCommand();
                        break;
                    case LogicCommandType.ALLIANCE_GAMES_START_TASK_RESERVATION:
                        command = new LogicAllianceGamesStartTaskReservationCommand();
                        break;
                    case LogicCommandType.ALLIANCE_GAMES_COMPLETE_TASK:
                        command = new LogicAllianceGamesCompleteTaskCommand();
                        break;
                    case LogicCommandType.ALLIANCE_GAMES_DISCARD_TASK:
                        command = new LogicAllianceGamesDiscardTaskCommand();
                        break;
                    case LogicCommandType.ALLIANCE_GAMES_PARTICIPATE:
                        command = new LogicAllianceGamesParticipateCommand();
                        break;
                    case LogicCommandType.ALLIANCE_GAMES_SPEED_UP_PERSONAL_COOLDOWN:
                        command = new LogicAllianceGamesSpeedUpPersonalCooldownCommand();
                        break;
                    case LogicCommandType.ALLIANCE_GAMES_FINALISE_ALLIANCE_SCORE:
                        command = new LogicAllianceGamesFinaliseAllianceScoreCommand();
                        break;
                    case LogicCommandType.CLAIM_GAMES_PERSONAL_REWARD:
                        command = new LogicClaimGamesPersonalRewardCommand();
                        break;
                    case LogicCommandType.SET_SEEN_ALLIANCE_GAMES:
                        command = new LogicSetSeenAllianceGamesCommand();
                        break;
                    case LogicCommandType.SET_LAST_SEEN_FINISHED_TASK:
                        command = new LogicSetLastSeenFinishedTaskCommand();
                        break;
                    case LogicCommandType.CLAIM_ALLIANCE_GAMES_REWARDS:
                        command = new LogicClaimAllianceGamesRewardsCommand();
                        break;
                    case LogicCommandType.REVIVE_GAMES_TASK:
                        command = new LogicReviveGamesTaskCommand();
                        break;
                    case LogicCommandType.CLAIM_TASK_EVENT_REWARD:
                        command = new LogicClaimTaskEventRewardCommand();
                        break;
                    case LogicCommandType.CLAIM_TROOP_EVENT_REWARD:
                        command = new LogicClaimTroopEventRewardCommand();
                        break;
                    case LogicCommandType.CLAIM_STREAK_EVENT_REWARD:
                        command = new LogicClaimStreakEventRewardCommand();
                        break;
                    case LogicCommandType.COLLECT_STREAK_BANK:
                        command = new LogicCollectStreakBankCommand();
                        break;
                    case LogicCommandType.CONFIRM_STREAK_BREAK:
                        command = new LogicConfirmStreakBreakCommand();
                        break;
                    case LogicCommandType.RUSH_STREAK:
                        command = new LogicRushStreakCommand();
                        break;
                    case LogicCommandType.SEEN_STREAK_EVENT:
                        command = new LogicSeenStreakEventCommand();
                        break;
                    case LogicCommandType.STREAK_EVENT_TRANSITION_SEEN:
                        command = new LogicStreakEventTransitionSeen();
                        break;
                    case LogicCommandType.START_PROGRESS_TRACK_EVENT:
                        command = new LogicStartProgressTrackEventCommand();
                        break;
                    case LogicCommandType.CLAIM_PROGRESS_TRACK_EVENT_REWARD:
                        command = new LogicClaimProgressTrackEventRewardCommand();
                        break;
                    case LogicCommandType.CLAIM_PROGRESS_TRACK_EVENT_EXTRA_TOKENS:
                        command = new LogicClaimProgressTrackEventExtraTokensCommand();
                        break;
                    case LogicCommandType.PURCHASE_PROGRESS_TRACK_EVENT_TIER:
                        command = new LogicPurchaseProgressTrackEventTierCommand();
                        break;
                    case LogicCommandType.COLLECT_PROGRESS_TRACK_EVENT_PASSIVE_RESOURCE:
                        command = new LogicCollectProgressTrackEventPassiveResourceCommand();
                        break;
                    case LogicCommandType.SEEN_PROGRESS_TRACK_EVENT:
                        command = new LogicSeenProgressTrackEventCommand();
                        break;
                    case LogicCommandType.SEEN_PROGRESS_TRACK_EVENT_SCORE:
                        command = new LogicSeenProgressTrackEventScoreCommand();
                        break;
                    case LogicCommandType.SET_LAST_SEEN:
                        command = new LogicSetLastSeenCommand();
                        break;
                    case LogicCommandType.SET_LEAGUE_MEDAL_SHOP_ITEM_SEEN:
                        command = new LogicSetLeagueMedalShopItemSeenCommand();
                        break;
                    case LogicCommandType.CLAIM_EVENT_TRACK_REWARD:
                        command = new LogicClaimEventTrackRewardCommand();
                        break;
                    case LogicCommandType.CLAIM_ANNIVERSARY_REWARD:
                        command = new LogicClaimAnniversaryRewardCommand();
                        break;
                    case LogicCommandType.CLAIM_CHALLENGE_CAMPAIGN_REWARD:
                        command = new LogicClaimChallengeCampaignRewardCommand();
                        break;
                    case LogicCommandType.LEAGUE_NOTIFICATIONS_SEEN:
                        command = new LogicLeagueNotificationsSeenCommand();
                        break;

                    case LogicCommandType.CLAIM_REWARD_FROM_INTERMEDIATE_STORAGE:
                        command = new LogicClaimRewardFromIntermediateStorageCommand();
                        break;
                    case LogicCommandType.OPEN_REWARD_BOX:
                        command = new LogicOpenRewardBoxCommand();
                        break;
                    case LogicCommandType.REWARD_BOX_OPEN_SEEN:
                        command = new LogicRewardBoxOpenSeenCommand();
                        break;
                    case LogicCommandType.SELL_BOOSTER:
                        command = new LogicSellBoosterCommand();
                        break;
                    case LogicCommandType.UNPAUSE_MAX_ARMY_BOOST:
                        command = new LogicUnpauseMaxArmyBoostCommand();
                        break;
                    case LogicCommandType.USE_BOOSTER:
                        command = new LogicUseBoosterCommand();
                        break;
                    case LogicCommandType.CLAIM_DAILY_LOGIN_REWARD:
                        command = new LogicClaimDailyLoginRewardCommand();
                        break;
                    case LogicCommandType.EXECUTE_DELIVERY:
                        command = new LogicExecuteDeliveryCommand();
                        break;
                    case LogicCommandType.SET_NEWS_STORY_SEEN:
                        command = new LogicSetNewsStorySeenCommand();
                        break;


                    case LogicCommandType.SPEED_UP_TROOP_REQUEST:
                        command = new LogicSpeedUpTroopRequestCommand();
                        break;

                    case LogicCommandType.SHARE_REPLAY:
                        command = new LogicShareReplayCommand();
                        break;

                    case LogicCommandType.ELDER_KICK:
                        command = new LogicElderKickCommand();
                        break;

                    case LogicCommandType.EDIT_MODE_SHOWN:
                        command = new LogicEditModeShownCommand();
                        break;

                    case LogicCommandType.MOVE_BUILDING_EDIT_MODE:
                        command = new LogicMoveBuildingEditModeCommand();
                        break;

                    case LogicCommandType.SAVE_BASE_LAYOUT:
                        command = new LogicSaveBaseLayoutCommand();
                        break;

                    case LogicCommandType.UPGRADE_WEAPON:
                        command = new LogicUpgradeWeaponCommand();
                        break;

                    case LogicCommandType.SELECT_WEAPON_MODE:
                        command = new LogicSelectWeaponModeCommand();
                        break;

                    case LogicCommandType.UPGRADE_MINI_LEVEL:
                        command = new LogicUpgradeMiniLevelCommand();
                        break;

                    case LogicCommandType.SEEN_MINI_LEVEL_INFO:
                        command = new LogicSeenMiniLevelInfoCommand();
                        break;

                    case LogicCommandType.SEEN_MINI_LEVEL_REMOVED:
                        command = new LogicSeenMiniLevelRemovedCommand();
                        break;

                    case LogicCommandType.START_SEASONAL_DEFENSE_SEASON:
                        command = new LogicStartSeasonalDefenseSeasonCommand();
                        break;

                    case LogicCommandType.SELECT_SEASONAL_DEFENSE:
                        command = new LogicSelectSeasonalDefenseCommand();
                        break;

                    case LogicCommandType.REFRESH_SEASONAL_DEFENSE:
                        command = new LogicRefreshSeasonalDefenseCommand();
                        break;

                    case LogicCommandType.UPGRADE_SEASONAL_DEFENSE_MODULE:
                        command = new LogicUpgradeSeasonalDefenseModuleCommand();
                        break;

                    case LogicCommandType.CANCEL_SEASONAL_DEFENSE_UPGRADE:
                        command = new LogicCancelSeasonalDefenseUpgradeCommand();
                        break;

                    case LogicCommandType.UPGRADE_MULTIPLE_BUILDINGS:
                        command = new LogicUpgradeMultipleBuildingsCommand();
                        break;

                    case LogicCommandType.REMOVE_UNIT:
                        command = new LogicRemoveUnitCommand();
                        break;

                    case LogicCommandType.UNPAUSE_BOOST:
                        command = new LogicUnpauseBoostCommand();
                        break;

                    case LogicCommandType.SET_LAYOUT_STATE:
                        command = new LogicSetLayoutStateCommand();
                        break;

                    case LogicCommandType.ALLIANCE_LEVEL_SEEN:
                        command = new LogicAllianceLevelSeenCommand();
                        break;

                    case LogicCommandType.ROTATE_BUILDING:
                        command = new LogicRotateBuildingCommand();
                        break;

                    case LogicCommandType.MOVE_VILLAGE_EDIT_MODE:
                        command = new LogicMoveVillageEditModeCommand();
                        break;

                    case LogicCommandType.SAVE_UNIT_PRESET:
                        command = new LogicSaveUnitPresetCommand();
                        break;

                    case LogicCommandType.APPLY_UNIT_PRESET:
                        command = new LogicApplyUnitPresetCommand();
                        break;

                    case LogicCommandType.START_ALLIANCE_WAR:
                        command = new LogicStartAllianceWarCommand();
                        break;
                    case LogicCommandType.CANCEL_ALLIANCE_WAR:
                        command = new LogicCancelAllianceWarCommand();
                        break;

                    case LogicCommandType.TRANSFER_WAR_RESOURCES:
                        command = new LogicTransferWarResourcesCommand();
                        break;

                    case LogicCommandType.WAR_TROOP_REQUEST_MESSAGE:
                        command = new LogicWarTroopRequestMessageCommand();
                        break;

                    case LogicCommandType.HELP_OPENED:
                        command = new LogicHelpOpenedCommand();
                        break;

                    case LogicCommandType.CHANGE_LAYOUT:
                        command = new LogicSwitchLayoutCommand();
                        break;

                    case LogicCommandType.COPY_LAYOUT:
                        command = new LogicCopyLayoutCommand();
                        break;

                    case LogicCommandType.SET_PERSISTENT_BOOL:
                        command = new LogicSetPersistentBoolCommand();
                        break;

                    case LogicCommandType.SET_PERSONAL_WAR_PREFERENCE:
                        command = new LogicSetPersonalWarPreferenceCommand();
                        break;

                    case LogicCommandType.VISIT_HERO_TAVERN:
                        command = new LogicVisitHeroTavernCommand();
                        break;
                    case LogicCommandType.TOGGLE_HERO_MODE:
                        command = new LogicToggleHeroModeCommand();
                        break;

                    case LogicCommandType.SET_ACCOUNT_FLAG_TO_LEVEL:
                        command = new LogicSetAccountFlagToLevelCommand();
                        break;
                    case LogicCommandType.CHALLENGE:
                        command = new LogicChallengeCommand();
                        break;

                    case LogicCommandType.REORDER_TRAINING:
                        command = new LogicReorderTrainingCommand();
                        break;

                    case LogicCommandType.SWAP_BUILDING:
                        command = new LogicSwapBuildingCommand();
                        break;

                    case LogicCommandType.FRIENDS_LIST_OPENED:
                        command = new LogicFriendsListOpenedCommand();
                        break;

                    case LogicCommandType.SEND_ARRANGED_WAR_REQUEST:
                        command = new LogicSendArrangedWarRequestCommand();
                        break;

                    case LogicCommandType.BOOST_UNIT_PRODUCTION:
                        command = new LogicBoostUnitProduction();
                        break;

                    case LogicCommandType.PAUSE_TRAINING:
                        command = new LogicPauseTrainingCommand();
                        break;

                    case LogicCommandType.NAME_PRESET:
                        command = new LogicNamePresetCommand();
                        break;

                    case LogicCommandType.PLACE_PENDING_BUILDING:
                        command = new LogicPlacePendingBuildingCommand();
                        break;

                    case LogicCommandType.SET_CURRENT_VILLAGE:
                        command = new LogicSetCurrentVillageCommand();
                        break;

                    case LogicCommandType.TRAIN_UNIT_VILLAGE2:
                        command = new LogicTrainUnitVillage2Command();
                        break;

                    case LogicCommandType.SPEED_UP_TRAINING_VILLAGE2:
                        command = new LogicSpeedUpTrainingVillage2Command();
                        break;

                    case LogicCommandType.SPEED_UP_BOOST_COOLDOWN:
                        command = new LogicSpeedUpBoostCooldownCommand();
                        break;

                    case LogicCommandType.REMOVE_TROOP_VILLAGE2:
                        command = new LogicRemoveTroopVillage2Command();
                        break;

                    case LogicCommandType.EVENT_SEEN:
                        command = new LogicEventSeenCommand();
                        break;

                    case LogicCommandType.MOVE_MULTIPLE_BUILDINGS_EDIT_MODE:
                        command = new LogicMoveMultipleBuildingsEditModeCommand();
                        break;

                    case LogicCommandType.SWAP_BUILDING_EDIT_MODE:
                        command = new LogicSwapBuildingEditModeCommand();
                        break;

                    case LogicCommandType.GEAR_UP_BUILDING:
                        command = new LogicGearUpBuildingCommand();
                        break;

                    case LogicCommandType.SPEED_UP_VILLAGE2_LOOT_TIMER:
                        command = new LogicSpeedUpVillage2LootTimer();
                        break;

                    case LogicCommandType.ACCOUNT_BOUND:
                        command = new LogicAccountBoundCommand();
                        break;

                    case LogicCommandType.CANCEL_CHALLENGE:
                        command = new LogicCancelChallengeCommand();
                        break;

                    case LogicCommandType.ADD_UNIT_TO_ARMY_LOADOUT:
                        command = new LogicAddUnitToArmyLoadoutCommand();
                        break;

                    case LogicCommandType.REMOVE_UNIT_FROM_ARMY_LOADOUT:
                        command = new LogicRemoveUnitFromArmyLoadoutCommand();
                        break;

                    case LogicCommandType.REMOVE_ALL_UNITS_FROM_ARMY_LOADOUT:
                        command = new LogicRemoveAllUnitsFromArmyLoadoutCommand();
                        break;

                    case LogicCommandType.CLEAR_ARMY_LOADOUT:
                        command = new LogicClearArmyLoadoutCommand();
                        break;

                    case LogicCommandType.REORDER_UNIT_IN_ARMY_LOADOUT:
                        command = new LogicReorderUnitInArmyLoadoutCommand();
                        break;

                    case LogicCommandType.REORDER_LOADOUT_HEROES:
                        command = new LogicReorderLoadoutHeroesCommand();
                        break;

                    case LogicCommandType.REORDER_PRESET_LOADOUT:
                        command = new LogicReorderPresetLoadoutCommand();
                        break;

                    case LogicCommandType.ARMY_LOADOUT_RENAME:
                        command = new LogicArmyLoadoutRenameCommand();
                        break;

                    case LogicCommandType.SET_ACTIVE_ARMY_LOADOUT:
                        command = new LogicSetActiveArmyLoadoutCommand();
                        break;

                    case LogicCommandType.SET_FRIENDLY_ARMY_LOADOUT:
                        command = new LogicSetFriendlyArmyLoadoutCommand();
                        break;

                    case LogicCommandType.SAVE_ACTIVE_ARMY_TO_LOADOUT:
                        command = new LogicSaveActiveArmyToLoadoutCommand();
                        break;

                    case LogicCommandType.SAVE_ARMY_TO_LOADOUT:
                        command = new LogicSaveArmyToLoadoutCommand();
                        break;

                    case LogicCommandType.SAVE_FRIENDLY_ARMY:
                        command = new LogicSaveFriendlyArmyCommand();
                        break;

                    case LogicCommandType.SELECT_HERO_IN_ARMY_LOADOUT:
                        command = new LogicSelectHeroInArmyLoadoutCommand();
                        break;

                    case LogicCommandType.SELECT_HERO_ITEM_IN_ARMY_LOADOUT:
                        command = new LogicSelectHeroItemInArmyLoadoutCommand();
                        break;

                    case LogicCommandType.SELECT_HERO_MODE_IN_ARMY_LOADOUT:
                        command = new LogicSelectHeroModeInArmyLoadoutCommand();
                        break;

                    case LogicCommandType.SELECT_PET_IN_ARMY_LOADOUT:
                        command = new LogicSelectPetInArmyLoadoutCommand();
                        break;

                    case LogicCommandType.APPLY_ACTIVE_ARMY_HEROES:
                        command = new LogicApplyActiveArmyHeroesCommand();
                        break;

                    case LogicCommandType.APPLY_FRIENDLY_ARMY_HEROES:
                        command = new LogicApplyFriendlyArmyHeroesCommand();
                        break;

                    case LogicCommandType.UPDATE_REINFORCEMENT_UNITS:
                        command = new LogicUpdateReinforcementUnitsCommand();
                        break;

                    case LogicCommandType.BUY_SUPER_LICENCE:
                        command = new LogicBuySuperLicenceCommand();
                        break;

                    case LogicCommandType.CANCEL_SUPER_LICENCE:
                        command = new LogicCancelSuperLicenceCommand();
                        break;

                    case LogicCommandType.SELECT_RANDOM_SKINS:
                        command = new LogicSelectRandomSkinsCommand();
                        break;

                    case LogicCommandType.SET_RANDOM_SKINS_MODE:
                        command = new LogicSetRandomSkinsModeCommand();
                        break;

                    case LogicCommandType.SELECT_RANDOM_BACKGROUNDS:
                        command = new LogicSelectRandomBackgroundsCommand();
                        break;

                    case LogicCommandType.SET_RANDOM_BACKGROUNDS_MODE:
                        command = new LogicSetRandomBackgroundsModeCommand();
                        break;

                    case LogicCommandType.SET_SEEN_VILLAGE_BACKGROUND:
                        command = new LogicSetSeenVillageBackgroundCommand();
                        break;

                    case LogicCommandType.TOGGLE_AUTOMATIC_TRAINING:
                        command = new LogicToggleAutomaticTrainingCommand();
                        break;

                    case LogicCommandType.CHANGE_CHARACTER_SKIN:
                        command = new LogicChangeCharacterSkinCommand();
                        break;

                    case LogicCommandType.CHANGE_VILLAGE_BACKGROUND:
                        command = new LogicChangeVillageBackgroundCommand();
                        break;

                    case LogicCommandType.COLLECT_LOOT_CART:
                        command = new LogicCollectLootCartCommand();
                        break;

                    case LogicCommandType.CANCEL_FORGE:
                        command = new LogicCancelForgeCommand();
                        break;

                    case LogicCommandType.START_FORGE:
                        command = new LogicStartForgeCommand();
                        break;

                    case LogicCommandType.COLLECT_FORGE:
                        command = new LogicCollectForgeCommand();
                        break;

                    case LogicCommandType.SPEED_UP_FORGE:
                        command = new LogicSpeedUpForgeCommand();
                        break;
                    case LogicCommandType.START_ALCHEMIST_JOB:
                        command = new LogicStartAlchemistJobCommand();
                        break;
                    case LogicCommandType.START_BUILDER_APPRENTICE_JOB:
                        command = new LogicStartBuilderApprenticeJobCommand();
                        break;
                    case LogicCommandType.UPGRADE_BUILDING_WITH_UPGRADE_TASKS:
                        command = new LogicUpgradeBuildingWithUpgradeTasksCommand();
                        break;
                    case LogicCommandType.CANCEL_OFFER_PURCHASE:
                        command = new LogicCancelOfferPurchaseCommand();
                        break;
                    case LogicCommandType.START_OFFER_PURCHASE:
                        command = new LogicStartOfferPurchaseCommand();
                        break;
                    case LogicCommandType.UPGRADE_VILLAGER_APPRENTICE:
                        command = new LogicUpgradeVillagerApprenticeCommand();
                        break;
                    case LogicCommandType.SELECT_ALCHEMIST_RESOURCE_SOURCE:
                        command = new LogicSelectAlchemistResourceSourceCommand();
                        break;
                    case LogicCommandType.SET_ALCHEMIST_RESOURCE_AMOUNT:
                        command = new LogicSetAlchemistResourceAmountCommand();
                        break;
                    case LogicCommandType.SEEN_VILLAGER_APPRENTICE:
                        command = new LogicSeenVillagerApprenticeCommand();
                        break;
                    case LogicCommandType.SELECT_ALCHEMIST_RESOURCE_TARGET:
                        command = new LogicSelectAlchemistResourceTargetCommand();
                        break;
                    case LogicCommandType.TOGGLE_AUTO_USE_VILLAGER:
                        command = new LogicToggleAutoUseVillagerCommand();
                        break;
                    case LogicCommandType.START_RESEARCHER_APPRENTICE_JOB:
                        command = new LogicStartResearcherApprenticeJobCommand();
                        break;

                    case LogicCommandType.PLACE_ATTACKER:
                        command = new LogicPlaceAttackerCommand();
                        break;

                    case LogicCommandType.WAR_INSERT_ATTACK_DATA:
                        command = new LogicWarInsertAttackDataCommand();
                        break;

                    case LogicCommandType.PLACE_ALLIANCE_PORTAL:
                        command = new LogicPlaceAlliancePortalCommand();
                        break;

                    case LogicCommandType.END_COMBAT:
                        command = new LogicEndCombatCommand();
                        break;

                    case LogicCommandType.CAST_SPELL:
                        command = new LogicCastSpellCommand();
                        break;

                    case LogicCommandType.PLACE_HERO:
                        command = new LogicPlaceHeroCommand();
                        break;

                    case LogicCommandType.TRIGGER_HERO_ABILITY:
                        command = new LogicTriggerHeroAbility();
                        break;

                    case LogicCommandType.BUILDER_BASE_CHANGE_UNIT:
                        command = new LogicBuilderBaseChangeUnitCommand();
                        break;

                    case LogicCommandType.MATCHMAKING:
                        command = new LogicMatchmakingCommand();
                        break;

                    case LogicCommandType.SET_SHOW_LAST_RAID_SEASON_RESULTS_SCREEN:
                        command = new LogicSetShowLastRaidSeasonResultsScreenCommand();
                        break;
                    case LogicCommandType.SET_TRIGGER_HERO_ABILITY_ON_DEATH_PREFERENCE:
                        command = new LogicSetTriggerHeroAbilityOnDeathPreferenceCommand();
                        break;
                    case LogicCommandType.SET_SHOW_TROOP_REQUEST_PREFERENCE:
                        command = new LogicSetShowTroopRequestPreferenceCommand();
                        break;
                    case LogicCommandType.SET_DONATION_TYPE_PREFERENCE:
                        command = new LogicSetDonationTypePreferenceCommand();
                        break;
                    case LogicCommandType.SET_SHOP_PERSONALISATION_PREFERENCE:
                        command = new LogicSetShopPersonalisationPreferenceCommand();
                        break;
                    case LogicCommandType.CHIEFS_JOURNEY_SEEN_NEW_TOWN_HALL:
                        command = new LogicChiefsJourneySeenNewTownHallCommand();
                        break;
                    case LogicCommandType.CHANGE_HERO_SELECTED:
                        command = new LogicChangeHeroSelectedCommand();
                        break;
                    case LogicCommandType.DISCOUNT_BUBBLE_SEEN:
                        command = new LogicDiscountBubbleSeenCommand();
                        break;
                    case LogicCommandType.GOLD_PASS_INFO_SCREEN_TEASER_SEEN:
                        command = new LogicGoldPassInfoScreenTeaserSeenCommand();
                        break;
                    case LogicCommandType.SET_RED_STATE:
                        command = new LogicSetRedStateCommand();
                        break;
                    case LogicCommandType.ACCEPT_TOS:
                        command = new LogicAcceptTosCommand();
                        break;
                    case LogicCommandType.SET_ITEM_SEEN:
                        command = new LogicSetItemSeenCommand();
                        break;
                    case LogicCommandType.CONFIRM_PARENTAL_CONSENT:
                        command = new LogicConfirmParentalConsentCommand();
                        break;
                    case LogicCommandType.SET_SCID_CAMPAIGN_ID:
                        command = new LogicSetScidCampaignIdCommand();
                        break;
                    case LogicCommandType.SET_HERO_MODE_HOME:
                        command = new LogicSetHeroModeHomeCommand();
                        break;
                    case LogicCommandType.UPDATE_PRIVACY_PREFERENCES:
                        command = new LogicUpdatePrivacyPreferences();
                        break;
                    case LogicCommandType.UPDATE_PUSH_NOTIFICATION_SETTINGS:
                        command = new LogicUpdatePushNotificationSettings();
                        break;
                    case LogicCommandType.UPDATE_ADVISED_PRIVACY_SETTINGS:
                        command = new LogicUpdateAdvisedPrivacySettings();
                        break;
                    case LogicCommandType.SET_PLAYER_AVAILABLE_FOR_RECRUITING:
                        command = new LogicSetPlayerAvailableForRecruitingCommand();
                        break;
                    case LogicCommandType.SET_PLAYER_TAGS:
                        command = new LogicSetPlayerTagsCommand();
                        break;
                    case LogicCommandType.SET_REJECTED_INVITE_COUNT:
                        command = new LogicSetRejectedInviteCountCommand();
                        break;
                    case LogicCommandType.SEEN_COMPLETED_UPGRADES:
                        command = new LogicSeenCompletedUpgradesCommand();
                        break;
                    case LogicCommandType.SET_PLAYER_AGE:
                        command = new LogicSetPlayerAgeCommand();
                        break;
                    case LogicCommandType.NPC_UNLOCK_SEEN:
                        command = new LogicNpcUnlockSeenCommand();
                        break;
                    case LogicCommandType.SET_BUILDER_BASE_DEFENSES_SEEN:
                        command = new LogicSetBuilderBaseDefensesSeenCommand();
                        break;
                    case LogicCommandType.SEEN_PRACTICE_LEVELS:
                        command = new LogicSeenPracticeLevelsCommand();
                        break;
                    case LogicCommandType.SET_ACCEPTED_CHAT_RULES_VERSION:
                        command = new LogicSetAcceptedChatRulesVersionCommand();
                        break;
                    case LogicCommandType.TACTICAL_VIEW_TIME_RECORD:
                        command = new LogicTacticalViewTimeRecordCommand();
                        break;
                    case LogicCommandType.START_SET_CREATOR_TAG:
                        command = new LogicStartSetCreatorTagCommand();
                        break;
                    case LogicCommandType.CHANGE_PET:
                        command = new LogicChangePetCommand();
                        break;
                    case LogicCommandType.UPGRADE_CHARACTER_ITEM:
                        command = new LogicUpgradeCharacterItemCommand();
                        break;
                    case LogicCommandType.EQUIP_CHARACTER_ITEM:
                        command = new LogicEquipCharacterItemCommand();
                        break;
                    case LogicCommandType.SET_CHARACTER_ITEM_INTERACTION_STATE:
                        command = new LogicSetCharacterItemInteractionStateCommand();
                        break;
                    case LogicCommandType.SWAP_OFFENSIVE_HERO:
                        command = new LogicSwapOffensiveHeroCommand();
                        break;
                    case LogicCommandType.REMOVE_ALL_TROOPS_VILLAGE2:
                        command = new LogicRemoveAllTroopsVillage2Command();
                        break;
                    case LogicCommandType.PURCHASE_SKIN:
                        command = new LogicPurchaseSkinCommand();
                        break;
                    case LogicCommandType.PURCHASE_VILLAGE_BACKGROUND:
                        command = new LogicPurchaseVillageBackgroundCommand();
                        break;
                    case LogicCommandType.CHANGE_AVATAR_NAME_BY_USER:
                        command = new LogicChangeAvatarNameByUserCommand();
                        break;
                    case LogicCommandType.ACTIVATE_TOWN_HALL_UPGRADE_BOOSTS:
                        command = new LogicActivateTownHallUpgradeBoostsCommand();
                        break;
                    case LogicCommandType.START_PLACING_BUILDING:
                        command = new LogicStartPlacingBuildingCommand();
                        break;
                    case LogicCommandType.ENTER_CAPITAL:
                        command = new LogicEnterCapitalCommand();
                        break;
                    case LogicCommandType.STORE_DECO:
                        command = new LogicStoreDecoCommand();
                        break;
                    case LogicCommandType.UPDATE_LEGEND_LEAGUE_LAYOUT:
                        command = new LogicUpdateLegendLeagueLayoutCommand();
                        break;
                    case LogicCommandType.TOGGLE_WALL_GATE:
                        command = new LogicToggleWallGateCommand();
                        break;
                    case LogicCommandType.SHARE_LAYOUT:
                        command = new LogicShareLayoutCommand();
                        break;
                    case LogicCommandType.TOGGLE_MULTIPLE_WALL_GATES:
                        command = new LogicToggleMultipleWallGatesCommand();
                        break;
                    case LogicCommandType.SHOVEL_OBSTACLE:
                        command = new LogicShovelObstacleCommand();
                        break;
                    case LogicCommandType.COLLECT_LOOT_FROM_OBSTACLE:
                        command = new LogicCollectLootFromObstacleCommand();
                        break;
                    case LogicCommandType.SET_DECO_SELECTED_ANIM_INDEX:
                        command = new LogicSetDecoSelectedAnimIndexCommand();
                        break;
                    case LogicCommandType.MERGE_BUILDING:
                        command = new LogicMergeBuildingCommand();
                        break;
                    case LogicCommandType.UPDATE_ALLIANCE_CASTLE:
                        command = new LogicUpdateAllianceCastleCommand();
                        break;
                    case LogicCommandType.BUY_TRADER_OFFER:
                        command = new LogicBuyTraderOfferCommand();
                        break;
                    case LogicCommandType.SET_SEEN_TRADER_OFFER:
                        command = new LogicSetSeenTraderOfferCommand();
                        break;
                    case LogicCommandType.START_SCID_OFFER_PURCHASE:
                        command = new LogicStartScidOfferPurchaseCommand();
                        break;
                    case LogicCommandType.BUY_PRIZE_SHOP_ITEM:
                        command = new LogicBuyPrizeShopItemCommand();
                        break;
                    case LogicCommandType.BUY_EVENT_SHOP_ITEM:
                        command = new LogicBuyEventShopItemCommand();
                        break;
                    case LogicCommandType.BUY_MULTIPLE_RESOURCES:
                        command = new LogicBuyMultipleResourcesCommand();
                        break;
                    case LogicCommandType.SELF_DONATE_ALLIANCE_UNITS:
                        command = new LogicSelfDonateAllianceUnitsCommand();
                        break;
                    case LogicCommandType.CLAIM_CLAN_PROGRESS_EVENT_REWARD:
                        command = new LogicClaimClanProgressEventRewardCommand();
                        break;
                    case LogicCommandType.ADD_CLAN_PROGRESS_EVENT_CONTRIBUTION:
                        command = new LogicAddClanProgressEventContributionCommand();
                        break;
                    case LogicCommandType.HIRE_TEMPORARY_WORKER:
                        command = new LogicHireTemporaryWorkerCommand();
                        break;
                    case LogicCommandType.JOIN_ALLIANCE_WAR_LEAGUE:
                        command = new LogicJoinAllianceWarLeagueCommand();
                        break;
                    case LogicCommandType.TAKE_ALLIANCE_WAR_SNAP_SHOT:
                        command = new LogicTakeAllianceWarSnapShotCommand();
                        break;
                    case LogicCommandType.ACCEPT_ARRANGED_WAR:
                        command = new LogicAcceptArrangedWarCommand();
                        break;
                    case LogicCommandType.SHARE_ARMY:
                        command = new LogicShareArmyCommand();
                        break;
                    case LogicCommandType.CHALLENGE_FRIEND_CANCEL:
                        command = new LogicChallengeFriendCancelCommand();
                        break;
                    case LogicCommandType.SELECT_WAR_BASE_FOR_ARRANGED_WAR:
                        command = new LogicSelectWarBaseForArrangedWar();
                        break;
                    case LogicCommandType.PUBLISH_ALLIANCE_NOTICE:
                        command = new LogicPublishAllianceNoticeCommand();
                        break;
                    case LogicCommandType.SET_WAR_NOTES:
                        command = new LogicSetWarNotesCommand();
                        break;
                    case LogicCommandType.WAR_CALL_FOR_TARGET:
                        command = new LogicWarCallForTargetCommand();
                        break;
                    case LogicCommandType.MESSAGE_WRAPPER:
                        command = new LogicMessageWrapperCommand();
                        break;
                    case LogicCommandType.SEND_WAR_LEAGUE_BONUSES:
                        command = new LogicSendWarLeagueBonusesCommand();
                        break;
                    case LogicCommandType.SIGN_UP_LEGENDARY_MATCHMAKING:
                        command = new LogicSignUpLegendaryMatchmakingCommand();
                        break;
                    case LogicCommandType.CREATE_WAR_SIGNUP_ENTRY:
                        command = new LogicCreateWarSignupEntryCommand();
                        break;
                    case LogicCommandType.REMOVE_CURRENT_WAR_SIGNUP_ENTRY:
                        command = new LogicRemoveCurrentWarSignupEntryCommand();
                        break;
                    case LogicCommandType.ATTACK_NPC:
                        command = new LogicAttackNpcCommand();
                        break;
                    case LogicCommandType.START_ESPORTS_ARRANGED_WAR:
                        command = new LogicStartEsportsArrangedWar();
                        break;
                    case LogicCommandType.WAR_REQUEST_ATTACK_DATA:
                        command = new LogicWarRequestAttackDataCommand();
                        break;
                    case LogicCommandType.SET_ALLIANCE_UNIT_DEPLOYMENT_METHOD:
                        command = new LogicSetAllianceUnitDeploymentMethodCommand();
                        break;
                    case LogicCommandType.MOVE_CONTROLLED:
                        command = new LogicMoveControlledCommand();
                        break;
                    case LogicCommandType.SET_HERO_MODE_BATTLE:
                        command = new LogicSetHeroModeBattleCommand();
                        break;
                    case LogicCommandType.TOGGLE_DEPLOY_STEPS:
                        command = new LogicToggleDeployStepsCommand();
                        break;
                    case LogicCommandType.PLACE_RECALLED_UNITS:
                        command = new LogicPlaceRecalledUnitsCommand();
                        break;
                    case LogicCommandType.BUILDER_BASE_PLACE_ATTACKER:
                        command = new LogicBuilderBasePlaceAttackerCommand();
                        break;
                    case LogicCommandType.TRIGGER_UNIT_ABILITY:
                        command = new LogicTriggerUnitAbility();
                        break;
                    case LogicCommandType.SWITCH_CONTROL:
                        command = new LogicSwitchControlCommand();
                        break;
                    case LogicCommandType.BUILDER_BASE_CHANGE_HERO:
                        command = new LogicBuilderBaseChangeHeroCommand();
                        break;
                    case LogicCommandType.DEBUG:
                        command = new LogicDebugCommand();
                        break;

                    default:
                        Debugger.Warning("LogicCommandManager::createCommand() - Unknown command type: " + type);
                        break;
                }
            }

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