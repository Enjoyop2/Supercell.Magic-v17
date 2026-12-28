namespace Supercell.Magic.Logic.Manager
{
    using Supercell.Magic.Logic.Avatar;
    using Supercell.Magic.Logic.Calendar;
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.GameObject;
    using Supercell.Magic.Logic.GameObject.Component;
    using Supercell.Magic.Logic.Helper;
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Logic.Mode;
    using Supercell.Magic.Logic.Util;
    using Supercell.Magic.Titan.Json;
    using Supercell.Magic.Titan.Math;
    using Supercell.Magic.Titan.Util;

    /// <summary>
    ///     v17.360.13 LogicReengagementManager: what a player who comes back after a long time gets. The parts of the flow
    ///     that are still open are bits of the ReengagementProgress variable; missions.csv links its missions to them.
    /// </summary>
    public class LogicReengagementManager
    {
        public const int PART_INTRO = 1;
        public const int PART_FIRST_ATTACK = 2;
        public const int PART_APOLOGY = 4;
        public const int PART_DAILY_LOGIN = 8;
        public const int PART_LOOT_CART = 16;
        public const int PART_BUILDERS = 32;
        public const int PART_LABORATORY = 64;
        public const int PART_TRAINING = 128;
        public const int PART_CHALLENGES_INTRO = 256;
        public const int PART_CHALLENGES = 512;
        public const int PART_CHALLENGES_FINISHED = 1024;
        public const int PART_BATTLE_PASS_BONUS = 2048;

        public const int REDUCED_DIFFICULTY_ATTACKS_LEFT = 99;
        public const int REDUCED_DIFFICULTY_ATTACKS_SOURCE = 100;

        private const int ALL_PARTS = 0xFFF;
        private const int VERSION = 2;
        private const int DAY = 86400;
        private const int DARK_ELIXIR_BUDGET_FACTOR = 50;
        private const int MISSION_CATEGORY = 5;

        // Rows of variables.csv.
        private const int REENGAGEMENT_PROGRESS = 38;
        private const int LAST_REENGAGED = 101;
        private const int SEEN_NEW_TOWN_HALL = 118;

        private readonly LogicLevel m_level;
        private readonly LogicArrayList<LogicDataSlot> m_builderUpgrades = new LogicArrayList<LogicDataSlot>();
        private readonly LogicArrayList<LogicDataSlot> m_labUpgrades = new LogicArrayList<LogicDataSlot>();

        private readonly LogicArrayList<LogicCharacterData> m_value72 = new LogicArrayList<LogicCharacterData>(); // the troops of the borrowed army
        private readonly LogicArrayList<LogicSpellData> m_value88 = new LogicArrayList<LogicSpellData>(); // the spells of the borrowed army

        private LogicJSONObject m_loadedObject;

        private int m_lastTime;
        private int m_numTimes;
        private int m_absence;
        private int m_trainingBoostTime;
        private int m_starBonusBoostTime;
        private int m_value28;
        private int m_value64; // how often reinforcements came
        private bool m_value113;
        private bool m_value114;
        private bool m_value116;
        private int m_value120;
        private int m_value124;
        private int m_value128;
        private int m_value132;

        public LogicReengagementManager(LogicLevel level)
        {
            this.m_level = level;
        }

        public bool GetValue113()
        {
            return this.m_value113;
        }

        public void SetValue113(bool value)
        {
            this.m_value113 = value;
        }

        public void SetValue114(bool value)
        {
            this.m_value114 = value;
        }

        public int GetValue120()
        {
            return this.m_value120;
        }

        public int GetValue124()
        {
            return this.m_value124;
        }

        public int GetValue128()
        {
            return this.m_value128;
        }

        public int GetValue132()
        {
            return this.m_value132;
        }

        public void Load(LogicJSONObject jsonObject, LogicAvatar avatar)
        {
            this.m_lastTime = LogicJSONHelper.GetInt(jsonObject, "last_time", 0);
            this.m_numTimes = LogicJSONHelper.GetInt(jsonObject, "num_times", 0);
            this.m_absence = LogicJSONHelper.GetInt(jsonObject, "absence", 0);
            LogicDataSlot.ReadFromJSON(jsonObject.GetJSONArray("builder_upgrades"), this.m_builderUpgrades);
            LogicDataSlot.ReadFromJSON(jsonObject.GetJSONArray("lab_upgrades"), this.m_labUpgrades);
            this.m_trainingBoostTime = LogicJSONHelper.GetInt(jsonObject, "tb", 0);
            this.m_starBonusBoostTime = LogicJSONHelper.GetInt(jsonObject, "sb", 0);
            this.m_value28 = LogicJSONHelper.GetInt(jsonObject, "tbm", 0);

            if (this.m_level.GetState() == 1)
            {
                LogicJSONObject seasonObject = jsonObject.GetJSONObject("season");

                if (seasonObject != null)
                {
                    LogicBattlePassSeason season = new LogicBattlePassSeason();
                    season.Load(seasonObject);
                    ((LogicClientAvatar) avatar).SetReengagementChallengesSeason(season);
                }
            }
            else
            {
                this.m_loadedObject = jsonObject;
            }

            this.m_value113 = LogicJSONHelper.GetBool(jsonObject, "bpsb");
            this.m_value114 = LogicJSONHelper.GetBool(jsonObject, "bpdsb");
            this.m_value120 = LogicJSONHelper.GetInt(jsonObject, "bpmnd", 0);
            this.m_value124 = LogicJSONHelper.GetInt(jsonObject, "bpmxd", 0);
            this.m_value128 = LogicJSONHelper.GetInt(jsonObject, "bpmnp", 0);
            this.m_value132 = LogicJSONHelper.GetInt(jsonObject, "bpmxp", 0);
            this.m_value116 = LogicJSONHelper.GetBool(jsonObject, "spl");

            if (this.m_level.GetState() == 1 && LogicJSONHelper.GetInt(jsonObject, "version", LogicReengagementManager.VERSION) <= 1)
            {
                LogicGlobals globals = LogicDataTables.GetGlobals();

                this.m_trainingBoostTime = globals.GetReengagementTrainingBoostSeconds();
                this.m_starBonusBoostTime = globals.GetReengagementStarBonusBoostSeconds();

                // Version 2 put the daily login between the apology and the loot cart.
                int progress = avatar.GetVariableById(LogicReengagementManager.REENGAGEMENT_PROGRESS);
                avatar.SetVariableById(LogicReengagementManager.REENGAGEMENT_PROGRESS, progress & 7 | ((progress >> 3) & 15) << 4);
            }
        }

        public LogicJSONObject Save()
        {
            if (this.m_loadedObject != null)
            {
                return this.m_loadedObject;
            }

            LogicJSONObject jsonObject = new LogicJSONObject();

            jsonObject.Put("last_time", new LogicJSONNumber(this.m_lastTime));
            jsonObject.Put("num_times", new LogicJSONNumber(this.m_numTimes));
            jsonObject.Put("absence", new LogicJSONNumber(this.m_absence));
            jsonObject.Put("builder_upgrades", LogicDataSlot.WriteToJSON(this.m_builderUpgrades, true));
            jsonObject.Put("lab_upgrades", LogicDataSlot.WriteToJSON(this.m_labUpgrades, true));

            if (this.m_trainingBoostTime != 0)
            {
                jsonObject.Put("tb", new LogicJSONNumber(this.m_trainingBoostTime));
            }

            if (this.m_starBonusBoostTime != 0)
            {
                jsonObject.Put("sb", new LogicJSONNumber(this.m_starBonusBoostTime));
            }

            if (this.m_value28 != 0)
            {
                jsonObject.Put("tbm", new LogicJSONNumber(this.m_value28));
            }

            int labResearchTimeDiscount = this.m_level.GetCalendar().GetLabResearchTimeDiscount();

            if (labResearchTimeDiscount >= 1)
            {
                jsonObject.Put("lrtd", new LogicJSONNumber(labResearchTimeDiscount));
            }

            int builderUpgradeTimeDiscount = this.m_level.GetCalendar().GetBuilderUpgradeTimeDiscount();

            if (builderUpgradeTimeDiscount >= 1)
            {
                jsonObject.Put("butd", new LogicJSONNumber(builderUpgradeTimeDiscount));
            }

            jsonObject.Put("version", new LogicJSONNumber(LogicReengagementManager.VERSION));

            LogicBattlePassSeason season = this.m_level.GetPlayerAvatar()?.GetReengagementChallengesSeason();

            if (season != null)
            {
                LogicJSONObject seasonObject = new LogicJSONObject();
                season.Save(seasonObject);
                jsonObject.Put("season", seasonObject);
            }

            if (this.m_value113)
            {
                jsonObject.Put("bpsb", new LogicJSONBoolean(true));
            }

            if (this.m_value114)
            {
                jsonObject.Put("bpdsb", new LogicJSONBoolean(true));
            }

            if (this.m_value120 != 0)
            {
                jsonObject.Put("bpmnd", new LogicJSONNumber(this.m_value120));
            }

            if (this.m_value124 != 0)
            {
                jsonObject.Put("bpmxd", new LogicJSONNumber(this.m_value124));
            }

            if (this.m_value128 != 0)
            {
                jsonObject.Put("bpmnp", new LogicJSONNumber(this.m_value128));
            }

            if (this.m_value132 != 0)
            {
                jsonObject.Put("bpmxp", new LogicJSONNumber(this.m_value132));
            }

            jsonObject.Put("spl", new LogicJSONBoolean(this.m_value116));

            return jsonObject;
        }

        public bool IsFlowActive()
        {
            LogicClientAvatar playerAvatar = this.m_level.GetPlayerAvatar();
            return playerAvatar != null && playerAvatar.GetVariableById(LogicReengagementManager.REENGAGEMENT_PROGRESS) != 0;
        }

        // LogicReengagementManager::canShowPopup (0x100E16258).
        public bool CanShowPopup()
        {
            return !this.IsFlowActive() || (this.HasFinishedPart(PART_DAILY_LOGIN) && this.HasFinishedPart(PART_APOLOGY));
        }

        public bool HasFinishedPart(int part)
        {
            return (this.m_level.GetPlayerAvatar().GetVariableById(LogicReengagementManager.REENGAGEMENT_PROGRESS) & part) == 0;
        }

        /// <summary>Whether the part is open and the one before it is done.</summary>
        public bool IsPartActive(int part)
        {
            if (this.HasFinishedPart(part))
            {
                return false;
            }

            switch (part)
            {
                case LogicReengagementManager.PART_INTRO:
                    return true;
                case LogicReengagementManager.PART_FIRST_ATTACK:
                    return this.HasFinishedPart(LogicReengagementManager.PART_INTRO);
                case LogicReengagementManager.PART_APOLOGY:
                    return this.HasFinishedPart(LogicReengagementManager.PART_FIRST_ATTACK);
                case LogicReengagementManager.PART_CHALLENGES:
                case LogicReengagementManager.PART_CHALLENGES_FINISHED:
                    return this.HasFinishedPart(LogicReengagementManager.PART_CHALLENGES_INTRO);
                default:
                    return this.HasFinishedPart(LogicReengagementManager.PART_APOLOGY);
            }
        }

        public int GetTrainingBoostMultiplier()
        {
            return this.m_value28;
        }

        public void ResetTrainingBoostMultiplier()
        {
            this.m_value28 = 0;
        }

        /// <summary>Starts the flow when the player was away long enough and the last time is long ago.</summary>
        public void CheckShouldActivateFlow()
        {
            if (this.m_level.GetState() != 1)
            {
                return;
            }

            LogicGlobals globals = LogicDataTables.GetGlobals();
            LogicGameMode gameMode = this.m_level.GetGameMode();

            int currentTime = gameMode.GetCurrentTime();
            int lastPlayed = this.m_level.GetLastPlayed();
            int absence = lastPlayed != 0 ? currentTime - lastPlayed : gameMode.GetReengagementSeconds();
            int secondsSinceLastTime = currentTime - this.m_lastTime;

            LogicCalendarEventReengagement reengagementEvent = globals.UseReengagementEvent()
                ? (LogicCalendarEventReengagement) this.m_level.GetCalendar().GetFirstActiveCalendarEventOfType(LogicCalendarEventReengagement.EVENT_TYPE)
                : null;

            bool activate = false;

            if (reengagementEvent != null)
            {
                activate = secondsSinceLastTime > LogicReengagementManager.DAY * reengagementEvent.GetCooldownDays() &&
                           absence > LogicReengagementManager.DAY * reengagementEvent.GetMinAbsenceDays();
            }
            else if (!globals.UseReengagementEvent() || globals.UseFallbackReengagement())
            {
                activate = secondsSinceLastTime > globals.GetMinTimeTriggerReengagementSeconds() &&
                           this.m_level.GetTownHallLevel(0) >= globals.GetMinReengagementTownHall() &&
                           absence > globals.GetMinAbsenceTriggerReengagementSeconds();
            }

            this.m_level.GiveReengagementLoot(absence);

            if (activate)
            {
                this.ActivateFlow(reengagementEvent, absence);
            }
            else if (this.IsFlowActive() && this.HasFinishedPart(LogicReengagementManager.PART_INTRO) &&
                     !this.HasFinishedPart(LogicReengagementManager.PART_FIRST_ATTACK))
            {
                LogicClientAvatar playerAvatar = this.m_level.GetPlayerAvatar();

                playerAvatar.SetVariableById(LogicReengagementManager.REENGAGEMENT_PROGRESS,
                                             playerAvatar.GetVariableById(LogicReengagementManager.REENGAGEMENT_PROGRESS) | LogicReengagementManager.PART_INTRO);
                this.m_level.GetMissionManager().DebugResetTutorials(LogicReengagementManager.MISSION_CATEGORY);
            }
        }

        private void ActivateFlow(LogicCalendarEventReengagement reengagementEvent, int absence)
        {
            this.CancelReengagement();

            LogicGlobals globals = LogicDataTables.GetGlobals();
            LogicGameMode gameMode = this.m_level.GetGameMode();
            LogicClientAvatar playerAvatar = this.m_level.GetPlayerAvatar();
            LogicGameObjectManager gameObjectManager = this.m_level.GetGameObjectManagerAt(0);
            int currentTime = gameMode.GetCurrentTime();

            this.m_numTimes += 1;
            this.m_absence = absence;
            this.m_lastTime = currentTime;
            playerAvatar.SetVariableById(LogicReengagementManager.LAST_REENGAGED, currentTime);

            if (reengagementEvent != null)
            {
                this.m_trainingBoostTime = 3600 * reengagementEvent.GetTrainingBoostHours();
                this.m_starBonusBoostTime = 3600 * reengagementEvent.GetStarBonusBoostHours();
                this.m_value28 = reengagementEvent.GetTrainingBoostMultiplier();
            }
            else
            {
                this.m_trainingBoostTime = gameMode.GetConfiguration().IsArmyLoadoutsEnabled() ? 0 : globals.GetReengagementTrainingBoostSeconds();
                this.m_starBonusBoostTime = globals.GetReengagementStarBonusBoostSeconds();
            }

            int skippedParts = 0;

            if (gameObjectManager.GetLaboratory() == null)
            {
                skippedParts |= LogicReengagementManager.PART_LABORATORY;
            }

            if (gameObjectManager.GetBarrackCount() == 0)
            {
                skippedParts |= LogicReengagementManager.PART_TRAINING;
            }

            LogicSafeResourceStorageComponent lootCart = gameObjectManager.GetLootCart()?.GetSafeResourceStorageComponent();

            if (lootCart == null || lootCart.IsEmpty())
            {
                skippedParts |= LogicReengagementManager.PART_LOOT_CART;
            }

            int townHallLevel = this.m_level.GetTownHallLevel(0);
            LogicBattlePassSeason season = null;

            if (townHallLevel >= globals.GetBattlePassMinTownHall())
            {
                season = this.InitChallengeSeason(reengagementEvent, townHallLevel);

                if (season == null)
                {
                    skippedParts |= LogicReengagementManager.PART_CHALLENGES_INTRO | LogicReengagementManager.PART_CHALLENGES;
                }

                if (reengagementEvent != null)
                {
                    this.m_value120 = reengagementEvent.GetBpMinBonusDaysLeft();
                    this.m_value124 = reengagementEvent.GetBpMaxBonusDaysLeft();
                    this.m_value128 = reengagementEvent.GetBpMinBonusPercentage();
                    this.m_value132 = reengagementEvent.GetBpMaxBonusPercentage();
                }
                else
                {
                    this.m_value120 = globals.GetBattlePassStartBonusMinDaysLeft();
                    this.m_value124 = globals.GetBattlePassStartBonusMaxDaysLeft();
                    this.m_value128 = globals.GetBattlePassStartBonusMinPercentage();
                    this.m_value132 = globals.GetBattlePassStartBonusMaxPercentage();
                }

                this.m_value113 = this.m_value132 > 0 && this.m_value120 > this.m_value124 && this.m_value128 <= this.m_value132;
            }

            if (season == null)
            {
                skippedParts |= LogicReengagementManager.PART_CHALLENGES | LogicReengagementManager.PART_CHALLENGES_FINISHED;
            }

            if (!this.m_level.GetDailyLoginManager().StartNewEventFromChronos(true))
            {
                skippedParts |= LogicReengagementManager.PART_DAILY_LOGIN;
            }

            if (!this.m_value113)
            {
                skippedParts |= LogicReengagementManager.PART_BATTLE_PASS_BONUS;
            }

            playerAvatar.SetVariableById(LogicReengagementManager.REENGAGEMENT_PROGRESS, skippedParts ^ LogicReengagementManager.ALL_PARTS);
            this.DoAutoUpgrades(absence, reengagementEvent);
            this.m_level.GetMissionManager().DebugResetTutorials(LogicReengagementManager.MISSION_CATEGORY);

            int guardSeconds = globals.GetReengagementVillageGuardSeconds();

            gameMode.SetVillageGuardRemainingSeconds(guardSeconds);
            gameMode.SetPersonalBreakRemainingSeconds(guardSeconds);
            this.m_level.GetHome().GetChangeListener().GuardActivated(guardSeconds);
            playerAvatar.SetCurrentDefenseCountSinceShield(0);
            playerAvatar.GetChangeListener().DefenseVillageGuardCounterChanged(0);

            playerAvatar.SetVariableById(LogicReengagementManager.REDUCED_DIFFICULTY_ATTACKS_LEFT, this.GetReducedDifficultyAttackCount(reengagementEvent, townHallLevel));
            playerAvatar.SetVariableById(LogicReengagementManager.REDUCED_DIFFICULTY_ATTACKS_SOURCE, 1);
            playerAvatar.SetVariableById(LogicReengagementManager.SEEN_NEW_TOWN_HALL, playerAvatar.GetTownHallLevel() - 1);

            int trophyDecayPercentage = globals.GetReengagementTrophyDecayPercentage();

            if (trophyDecayPercentage >= 1 && playerAvatar.GetMatchmakingType() == 0)
            {
                int lostScore = trophyDecayPercentage * playerAvatar.GetScore() / 100;

                playerAvatar.SetScore(playerAvatar.GetScore() - lostScore);
                playerAvatar.GetChangeListener().ScoreChanged(playerAvatar.GetCurrentHomeId(), -lostScore, 0, false, playerAvatar.GetLeagueTypeData(),
                                                              playerAvatar.GetLeagueTypeData(), 0);
            }
        }

        private int GetReducedDifficultyAttackCount(LogicCalendarEventReengagement reengagementEvent, int townHallLevel)
        {
            LogicArrayList<LogicReengagementReducedDifficulty> amounts = reengagementEvent?.GetThReducedDifficultyAmount();

            for (int i = 0; amounts != null && i < amounts.Size(); i++)
            {
                if (amounts[i].GetThLevel() == townHallLevel)
                {
                    return amounts[i].GetAttackCount();
                }
            }

            LogicGlobals globals = LogicDataTables.GetGlobals();
            return globals.GetReengagementPvpVeryEasyAttackCount() + globals.GetReengagementPvpEasyAttackCount();
        }

        /// <summary>Ends one part of the return of a player. Nothing is left of it after the last part.</summary>
        public void FinishPart(int part)
        {
            LogicClientAvatar playerAvatar = this.m_level.GetPlayerAvatar();

            playerAvatar.SetVariableById(LogicReengagementManager.REENGAGEMENT_PROGRESS,
                                         playerAvatar.GetVariableById(LogicReengagementManager.REENGAGEMENT_PROGRESS) & ~part);

            if (part == LogicReengagementManager.PART_INTRO)
            {
                this.m_level.GetGameListener().BeginReengagementBattleVersusOwnVillage();
            }
            else if (part == LogicReengagementManager.PART_CHALLENGES)
            {
                playerAvatar.SetReengagementChallengesSeason(null);
            }
            else if (part == LogicReengagementManager.PART_APOLOGY)
            {
                if (this.m_trainingBoostTime >= 1)
                {
                    LogicGamePlayUtil.BoostAllProduction(this.m_level, this.m_trainingBoostTime);
                    LogicGamePlayUtil.BoostAllHeroes(this.m_level, this.m_trainingBoostTime);
                }

                if (this.m_starBonusBoostTime >= 1)
                {
                    playerAvatar.StartStarBonusMultiplierTimer(this.m_starBonusBoostTime);
                    playerAvatar.SetStarBonusMultiplier(LogicDataTables.GetGlobals().GetThUpgradeStarBonusBoostMultiplier());
                }

                this.StartChallengeSeason();
            }

            if (!this.IsFlowActive())
            {
                this.ClearFlow();
            }
        }

        // v17.360.13 LogicReengagementManager::forceActivateFlow (0x100E13E2C).
        public void ForceActivateFlow(bool maximum)
        {
            LogicGlobals globals = LogicDataTables.GetGlobals();
            int absence = maximum ? globals.GetMaxAbsenceReengagementScalingSeconds() : globals.GetMinAbsenceTriggerReengagementSeconds();
            this.m_level.GiveReengagementLoot(absence);
            this.ActivateFlow(null, absence);
        }

        public void SetLastTimeReengaged(int timestamp)
        {
            this.m_lastTime = timestamp;
            this.m_level.GetPlayerAvatar().SetVariableById(LogicReengagementManager.LAST_REENGAGED, timestamp);
        }

        public void CancelReengagement()
        {
            LogicClientAvatar playerAvatar = this.m_level.GetPlayerAvatar();

            playerAvatar.SetVariableById(LogicReengagementManager.REENGAGEMENT_PROGRESS, 0);
            playerAvatar.SetVariableById(LogicReengagementManager.REDUCED_DIFFICULTY_ATTACKS_LEFT, 0);
            playerAvatar.SetVariableById(LogicReengagementManager.REDUCED_DIFFICULTY_ATTACKS_SOURCE, 0);
            this.ClearFlow();
        }

        /// <summary>The challenges start now, unless a season of the battle pass is running. Then the player does not get them.</summary>
        private void StartChallengeSeason()
        {
            LogicBattlePassManager battlePassManager = this.m_level.GetBattlePassManager();
            LogicClientAvatar playerAvatar = this.m_level.GetPlayerAvatar();
            LogicBattlePassSeason season = playerAvatar.GetReengagementChallengesSeason();

            if (season == null)
            {
                return;
            }

            if (battlePassManager.GetSeason() == null)
            {
                int currentTime = this.m_level.GetGameMode().GetCurrentTime();

                season.StartTime = currentTime;

                if (season.EndTime != LogicBattlePassSeason.NO_END)
                {
                    season.EndTime += currentTime;
                }

                battlePassManager.StartSeason(season, currentTime);
            }
            else if (battlePassManager.GetSeason() != season)
            {
                playerAvatar.SetReengagementChallengesSeason(null);
            }
        }

        private void ClearFlow()
        {
            this.m_builderUpgrades.Clear();
            this.m_labUpgrades.Clear();

            LogicBattlePassManager battlePassManager = this.m_level.GetBattlePassManager();
            LogicBattlePassSeason season = this.m_level.GetPlayerAvatar().GetReengagementChallengesSeason();

            if (season != null && battlePassManager.GetSeason() == season)
            {
                battlePassManager.EndSeason();
            }

            this.m_value113 = false;
            this.m_value114 = false;
            this.m_value116 = false;
            this.m_trainingBoostTime = 0;
            this.m_starBonusBoostTime = 0;
            this.m_value120 = 0;
            this.m_value124 = 0;
            this.m_value128 = 0;
            this.m_value132 = 0;
        }

        /// <summary>The challenges of the event, a pass of their own that starts after the apology.</summary>
        private LogicBattlePassSeason InitChallengeSeason(LogicCalendarEventReengagement reengagementEvent, int townHallLevel)
        {
            if (reengagementEvent == null || reengagementEvent.GetDays().Size() == 0)
            {
                return null;
            }

            LogicBattlePassSeason season = new LogicBattlePassSeason
            {
                Id = reengagementEvent.GetId(),
                Type = LogicBattlePassSeason.TYPE_REENGAGEMENT,
                MaximumTownHall = 999,
                SeasonValue140 = 0,
                SeasonValue144 = 0,
                TownHall = townHallLevel,
                BuilderHall = this.m_level.GetTownHallLevel(1)
            };

            if (reengagementEvent.GetSeasonEndDays() >= 1)
            {
                season.EndTime = LogicReengagementManager.DAY * reengagementEvent.GetSeasonEndDays();
            }

            for (int i = 0; i < reengagementEvent.GetDays().Size(); i++)
            {
                LogicArrayList<LogicData> taskSet = new LogicArrayList<LogicData>();
                taskSet.AddAll(reengagementEvent.GetDays()[i]);
                season.AddTaskSet(taskSet);
            }

            for (int i = 0; i < reengagementEvent.GetRewards().Size(); i++)
            {
                LogicReengagementRewardTier rewardTier = reengagementEvent.GetRewards()[i];
                LogicReengagementRewardType reward = rewardTier.GetRewardForTownHall(townHallLevel);

                season.AddRewardTier(rewardTier.GetPoints(), new LogicDataSlot(reward.GetReward(), reward.GetRewardAmount()), null);
            }

            this.m_level.GetPlayerAvatar().SetReengagementChallengesSeason(season);
            return season;
        }

        /// <summary>Upgrades for free. The longer the player was away, the bigger part of the town hall's budget he gets.</summary>
        private void DoAutoUpgrades(int absence, LogicCalendarEventReengagement reengagementEvent)
        {
            LogicGlobals globals = LogicDataTables.GetGlobals();

            int minAbsence = reengagementEvent != null ? LogicReengagementManager.DAY * reengagementEvent.GetMinAbsenceDays() : globals.GetMinAbsenceTriggerReengagementSeconds();
            int maxAbsence = reengagementEvent != null ? LogicReengagementManager.DAY * reengagementEvent.GetMaxAbsenceDays() : globals.GetMaxAbsenceReengagementScalingSeconds();
            int minScaling = reengagementEvent != null ? reengagementEvent.GetMinUpgradeScaling() : globals.GetMinReengagementScaling();
            int scaling = reengagementEvent != null ? reengagementEvent.GetMaxUpgradeScaling() : 100;

            if (maxAbsence > absence)
            {
                scaling = (scaling - minScaling) * (absence - minAbsence) / (maxAbsence - minAbsence) + minScaling;
            }

            LogicTownhallLevelData townHallLevelData = LogicDataTables.GetTownHallLevel(this.m_level.GetTownHallLevel(0));

            this.DoAutomaticBuildingUpgrades(false, townHallLevelData.GetReengagementBuildingBudget() * scaling / 100);
            this.DoAutomaticHeroUpgrades(townHallLevelData.GetReengagementHeroBudget() * scaling / 100);
            this.DoAutomaticBuildingUpgrades(true, townHallLevelData.GetReengagementWallBudget() * scaling / 100);
            this.DoAutomaticLaboratoryUpgrades(townHallLevelData.GetReengagementLabBudget() * scaling / 100);
        }

        private void DoAutomaticBuildingUpgrades(bool walls, int budget)
        {
            LogicArrayList<LogicGameObject> gameObjects = this.m_level.GetGameObjectManagerAt(0).GetGameObjects(LogicGameObjectType.BUILDING);
            LogicArrayList<LogicBuilding> buildings = new LogicArrayList<LogicBuilding>();

            for (int i = 0; i < gameObjects.Size(); i++)
            {
                LogicBuilding building = (LogicBuilding) gameObjects[i];

                if (!building.GetBuildingData().IsTownHall() && building.IsWall() == walls && building.CanUpgrade(false))
                {
                    buildings.Add(building);
                }
            }

            for (int i = 0; i < buildings.Size(); i++)
            {
                int first = i;

                for (int j = i + 1; j < buildings.Size(); j++)
                {
                    if (LogicReengagementManager.GetUpgradePriority(buildings[j]) < LogicReengagementManager.GetUpgradePriority(buildings[first]))
                    {
                        first = j;
                    }
                }

                LogicBuilding building = buildings[i];
                buildings[i] = buildings[first];
                buildings[first] = building;
            }

            this.UpgradeBuildings(buildings, budget);
        }

        /// <summary>Low levels go first, and the laboratory before everything.</summary>
        private static int GetUpgradePriority(LogicBuilding building)
        {
            return building.GetUnitUpgradeComponent() != null ? -1 : building.GetUpgradeLevel();
        }

        private void UpgradeBuildings(LogicArrayList<LogicBuilding> buildings, int budget)
        {
            LogicGameObjectManager gameObjectManager = this.m_level.GetGameObjectManagerAt(0);
            bool upgraded = true;

            while (upgraded && budget >= 1)
            {
                upgraded = false;

                for (int i = 0; i < buildings.Size(); i++)
                {
                    LogicBuilding building = buildings[i];

                    if (!building.CanUpgrade(false) || gameObjectManager.GetAvailableBuildingUpgradeCount(building) < 1)
                    {
                        continue;
                    }

                    LogicBuildingData data = building.GetBuildingData();
                    int upgradeLevel = building.GetUpgradeLevel() + 1;
                    int cost = LogicReengagementManager.GetBudgetCost(data.GetBuildResource(upgradeLevel), data.GetBuildCost(upgradeLevel, this.m_level));

                    if (budget >= cost)
                    {
                        building.StartUpgrading(false, false);

                        if (building.IsConstructing())
                        {
                            building.FinishConstruction(false, false);
                        }

                        this.m_builderUpgrades.Add(new LogicDataSlot(data, upgradeLevel));
                        budget -= cost;
                        upgraded = true;
                    }
                }
            }
        }

        private void DoAutomaticHeroUpgrades(int budget)
        {
            LogicClientAvatar playerAvatar = this.m_level.GetPlayerAvatar();
            LogicBuilding heroTavern = this.m_level.GetGameObjectManagerAt(0).GetHeroTavern();
            LogicHeroTavernComponent heroTavernComponent = heroTavern?.GetHeroTavernComponent();
            int heroTavernLevel = heroTavern != null ? heroTavern.GetUpgradeLevel() : playerAvatar.GetMigratedHeroTavernLevel(0);

            LogicDataTable heroTable = LogicDataTables.GetTable(LogicDataType.HERO);
            LogicArrayList<LogicCombatItemData> heroes = new LogicArrayList<LogicCombatItemData>();

            for (int i = 0; i < heroTable.GetItemCount(); i++)
            {
                LogicHeroData hero = (LogicHeroData) heroTable.GetItemAt(i);

                if (hero.GetVillageType() == 0 &&
                    (heroTavernComponent != null
                        ? heroTavernComponent.CanStartUpgradingHero(hero)
                        : playerAvatar.GetHeroState(hero) != 0 && playerAvatar.GetUnitUpgradeLevel(hero) < hero.GetMaxUpgradeLevelForHeroTavernLevel(heroTavernLevel)))
                {
                    heroes.Add(hero);
                }
            }

            this.Shuffle(heroes);
            bool upgraded = true;

            while (upgraded && budget >= 1)
            {
                upgraded = false;

                for (int i = 0; i < heroes.Size(); i++)
                {
                    LogicHeroData hero = (LogicHeroData) heroes[i];
                    int upgradeLevel = playerAvatar.GetUnitUpgradeLevel(hero);

                    if (upgradeLevel >= hero.GetMaxUpgradeLevelForHeroTavernLevel(heroTavernLevel))
                    {
                        continue;
                    }

                    // The native code reads the price of the level after the one it gives.
                    int cost = LogicReengagementManager.GetBudgetCost(hero.GetUpgradeResource(upgradeLevel + 1), hero.GetUpgradeCost(upgradeLevel + 1, this.m_level));

                    if (budget >= cost)
                    {
                        if (heroTavernComponent != null)
                        {
                            heroTavernComponent.StartUpgradingHero(hero);
                            heroTavernComponent.FinishUpgradingHero(hero);
                        }
                        else
                        {
                            playerAvatar.CommodityCountChangeHelper(1, hero, 1);
                            playerAvatar.SetHeroState(hero, 3);
                            playerAvatar.GetChangeListener().CommodityCountChanged(2, hero, 3);
                        }

                        budget -= cost;
                        upgraded = true;
                    }
                }
            }
        }

        private void DoAutomaticLaboratoryUpgrades(int budget)
        {
            LogicUnitUpgradeComponent unitUpgradeComponent = this.m_level.GetGameObjectManagerAt(0).GetLaboratory()?.GetUnitUpgradeComponent();

            if (unitUpgradeComponent == null)
            {
                return;
            }

            LogicArrayList<LogicCombatItemData> allCombatItems = LogicDataTables.GetAllCombatItems();
            LogicArrayList<LogicCombatItemData> combatItems = new LogicArrayList<LogicCombatItemData>();

            for (int i = 0; i < allCombatItems.Size(); i++)
            {
                if (unitUpgradeComponent.GetUpgradeSlot().CanUpgrade(allCombatItems[i]))
                {
                    combatItems.Add(allCombatItems[i]);
                }
            }

            this.Shuffle(combatItems);
            bool upgraded = true;

            while (upgraded && budget >= 1)
            {
                upgraded = false;

                for (int i = 0; i < combatItems.Size(); i++)
                {
                    LogicCombatItemData data = combatItems[i];

                    if (!unitUpgradeComponent.GetUpgradeSlot().CanUpgrade(data))
                    {
                        continue;
                    }

                    int upgradeLevel = this.m_level.GetHomeOwnerAvatar().GetUnitUpgradeLevel(data) + 1;
                    int cost = LogicReengagementManager.GetBudgetCost(data.GetUpgradeResource(upgradeLevel), data.GetUpgradeCost(upgradeLevel, this.m_level));

                    if (budget >= cost)
                    {
                        unitUpgradeComponent.StartUpgrading(data);
                        unitUpgradeComponent.FinishUpgrading(false);
                        LogicDataSlot.SetCount(this.m_labUpgrades, data, upgradeLevel);

                        budget -= cost;
                        upgraded = true;
                    }
                }
            }
        }

        private static int GetBudgetCost(LogicResourceData resourceData, int cost)
        {
            return resourceData == LogicDataTables.GetDarkElixirData() ? LogicReengagementManager.DARK_ELIXIR_BUDGET_FACTOR * cost : cost;
        }

        private void Shuffle(LogicArrayList<LogicCombatItemData> items)
        {
            LogicRandom random = new LogicRandom(this.m_lastTime);

            for (int i = items.Size() - 1; i > 0; i--)
            {
                int index = random.Rand(i + 1);
                LogicCombatItemData item = items[i];

                items[i] = items[index];
                items[index] = item;
            }
        }

        /// <summary>
        ///     The army for the first attack after the return: the player's own one, the one of the last battle or a random one. It fills all
        ///     the camps, and the reinforcements during the battle are made of its troops and spells.
        /// </summary>
        public void InitBattleArmy()
        {
            // v17.360.13 LogicReengagementManager::initBattleArmy (0x100E15244)
            LogicClientAvatar playerAvatar = this.m_level.GetPlayerAvatar();
            LogicArrayList<LogicCombatItemData> allCombatItems = LogicDataTables.GetAllCombatItems();
            int minHousing = 70 * this.m_level.GetComponentManager().GetTotalMaxHousing(0) / 100;

            if (playerAvatar.GetUnitsTotalCapacity() < minHousing || !LogicReengagementManager.HasEnoughBigTroops(playerAvatar.GetUnits()))
            {
                if (this.m_level.GetPreviousArmyTotalHousingCount() > minHousing && LogicReengagementManager.HasEnoughBigTroops(playerAvatar.GetPresetUnitList(0)))
                {
                    this.m_level.CopyPreviousArmyToCurrent();
                }
                else
                {
                    bool airArmy = LogicReengagementManager.IsAirArmy(playerAvatar.GetUnits());

                    for (int i = 0; i < allCombatItems.Size(); i++)
                    {
                        playerAvatar.SetUnitCount(allCombatItems[i], 0);
                    }

                    this.AddRandomReinforcements(100, airArmy, false);
                }
            }

            this.AddRandomReinforcements(100, LogicReengagementManager.IsAirArmy(playerAvatar.GetUnits()), true);

            for (int i = 0; i < allCombatItems.Size(); i++)
            {
                LogicCombatItemData data = allCombatItems[i];

                if (playerAvatar.GetUnitCount(data) >= 1)
                {
                    if (data.GetProductionQueueType() == LogicCombatItemData.COMBAT_ITEM_TYPE_CHARACTER)
                    {
                        this.m_value72.Add((LogicCharacterData) data);
                    }
                    else if (data.GetProductionQueueType() == LogicCombatItemData.COMBAT_ITEM_TYPE_SPELL)
                    {
                        this.m_value88.Add((LogicSpellData) data);
                    }
                }
            }

            this.AddReinforcements(100);
            this.m_level.GetGameListener().DebugUnitsAdded();
        }

        private static bool IsOrdinaryTroop(LogicDataSlot slot)
        {
            LogicCombatItemData data = (LogicCombatItemData) slot.GetData();
            return !data.IsEnableByCalendar() && !data.IsEnabledBySuperLicence() && data.IsProductionEnabled() && data.GetDataType() == LogicDataType.CHARACTER;
        }

        /// <summary>More than a quarter of the housing is for troops that are not small and do not heal.</summary>
        private static bool HasEnoughBigTroops(LogicArrayList<LogicDataSlot> units)
        {
            int small = 0;
            int big = 0;

            for (int i = 0; i < units.Size(); i++)
            {
                if (LogicReengagementManager.IsOrdinaryTroop(units[i]))
                {
                    LogicCharacterData data = (LogicCharacterData) units[i].GetData();
                    int housing = data.GetHousingSpace() * units[i].GetCount();

                    if (data.GetHousingSpace() < 3 || data.DoesHealing())
                    {
                        small += housing;
                    }
                    else
                    {
                        big += housing;
                    }
                }
            }

            return big != 0 && 100 * small / (small + big) < 75;
        }

        /// <summary>Healers fly with the troops on the ground.</summary>
        private static bool IsAirArmy(LogicArrayList<LogicDataSlot> units)
        {
            int ground = 0;
            int air = 0;

            for (int i = 0; i < units.Size(); i++)
            {
                if (LogicReengagementManager.IsOrdinaryTroop(units[i]))
                {
                    LogicCharacterData data = (LogicCharacterData) units[i].GetData();
                    int housing = data.GetHousingSpace() * units[i].GetCount();

                    if (data.IsFlying() && !data.DoesHealing())
                    {
                        air += housing;
                    }
                    else
                    {
                        ground += housing;
                    }
                }
            }

            return ground < air;
        }

        /// <summary>Reinforcements out of all that the village can train. Barbarians come when there is no troop for the army.</summary>
        private void AddRandomReinforcements(int percentage, bool airArmy, bool spellsOnly)
        {
            // v17.360.13 LogicReengagementManager::addRandomReinforcements (0x100E15944)
            LogicArrayList<LogicCombatItemData> allCombatItems = LogicDataTables.GetAllCombatItems();
            LogicArrayList<LogicCharacterData> characters = new LogicArrayList<LogicCharacterData>();
            LogicArrayList<LogicSpellData> spells = new LogicArrayList<LogicSpellData>();
            int townHallLevel = this.m_level.GetTownHallLevel(0);

            for (int i = 0; i < allCombatItems.Size(); i++)
            {
                LogicCombatItemData data = allCombatItems[i];

                if (data.IsEnableByCalendar() || data.IsEnabledBySuperLicence() || !data.IsProductionEnabled() || data.GetVillageType() != this.m_level.GetVillageType() ||
                    this.m_level.GetGameObjectManagerAt(data.GetVillageType()).GetHighestBuildingLevel(data.GetProductionHouseData()) < data.GetRequiredProductionHouseLevel())
                {
                    continue;
                }

                if (data.GetProductionQueueType() == LogicCombatItemData.COMBAT_ITEM_TYPE_SPELL)
                {
                    LogicSpellData spellData = (LogicSpellData) data;

                    if (spellData.GetPoisonDamage(0) <= 0 && (spellData.GetJumpBoostMS(0) < 1 || !airArmy))
                    {
                        spells.Add(spellData);
                    }
                }
                else if (data.GetProductionQueueType() == LogicCombatItemData.COMBAT_ITEM_TYPE_CHARACTER && !spellsOnly)
                {
                    LogicCharacterData characterData = (LogicCharacterData) data;

                    if ((characterData.IsFlying() && !characterData.DoesHealing()) != airArmy)
                    {
                        continue;
                    }

                    // From Town Hall 8 on nobody gets troops that only want the loot.
                    if (townHallLevel < 7 || !(characterData.GetAttackerItemData(0).GetPreferredTargetData() is LogicBuildingClassData buildingClassData) ||
                        !buildingClassData.IsShopCategoryResource())
                    {
                        characters.Add(characterData);
                    }
                }
            }

            if (characters.Size() == 0)
            {
                characters.Add(LogicDataTables.GetBarbarianData());
            }

            this.AddReinforcements(percentage, characters, spells);
        }

        /// <summary>More of the troops and spells that the borrowed army has.</summary>
        public void AddReinforcements(int percentage)
        {
            // v17.360.13 LogicReengagementManager::addReinforcements (0x100E15DF8)
            this.AddReinforcements(percentage, this.m_value72, this.m_value88);
        }

        private void AddReinforcements(int percentage, LogicArrayList<LogicCharacterData> characters, LogicArrayList<LogicSpellData> spells)
        {
            // v17.360.13 LogicReengagementManager::addReinforcements (0x100E15E04)
            this.m_value64 += 1;

            LogicClientAvatar playerAvatar = this.m_level.GetPlayerAvatar();
            int maxHousing = this.m_level.GetComponentManager().GetTotalMaxHousing(0);
            int maxSpellHousing = this.m_level.GetComponentManager().GetTotalMaxHousing(1);
            int housing = LogicMath.Min(maxHousing - playerAvatar.GetUnitsTotalCapacity(), maxHousing * percentage / 100);
            int spellHousing = LogicMath.Min(maxSpellHousing - playerAvatar.GetSpellsTotalCapacity(), maxSpellHousing * percentage / 100);
            LogicRandom random = new LogicRandom(this.m_value64 + this.m_level.GetGameMode().GetStartTime());

            for (int i = 0; i < 1000 && characters.Size() != 0 && housing >= 5; i++)
            {
                LogicCharacterData data = characters[random.Rand(characters.Size())];
                int count = LogicMath.Min(maxHousing / 5 / data.GetHousingSpace(), 14) + 1;

                if (data.GetAttackerItemData(0).GetPreferredTargetData() is LogicBuildingClassData buildingClassData && buildingClassData.IsWall())
                {
                    count = playerAvatar.GetUnitCount(data) <= 5 ? 6 : 0;
                }
                else if (data.DoesHealing())
                {
                    count = 2;
                }

                for (int j = 0; j < count && housing >= data.GetHousingSpace(); j++)
                {
                    playerAvatar.SetUnitCount(data, playerAvatar.GetUnitCount(data) + 1);
                    housing -= data.GetHousingSpace();
                }
            }

            for (int i = 0; i < 1000 && spells.Size() != 0 && spellHousing >= 1; i++)
            {
                LogicSpellData data = spells[random.Rand(spells.Size())];

                if (playerAvatar.GetUnitCount(data) <= 2)
                {
                    for (int j = 0; j < 2 && spellHousing >= data.GetHousingSpace(); j++)
                    {
                        playerAvatar.SetUnitCount(data, playerAvatar.GetUnitCount(data) + 1);
                        spellHousing -= data.GetHousingSpace();
                    }
                }
            }
        }

        public bool GetValue116()
        {
            return this.m_value116;
        }

        public void SetValue116(bool value)
        {
            this.m_value116 = value;
        }
    }
}
