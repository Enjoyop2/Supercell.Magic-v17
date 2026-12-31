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
        public const int LOOT_BATTLES_SINCE_REENGAGED = 174;

        private const int ALL_PARTS = 0xFFF;
        private const int VERSION = 2;
        private const int DAY = 86400;
        private const int DARK_ELIXIR_BUDGET_FACTOR = 50;
        private const int MISSION_CATEGORY = 5;
        private const int MAX_LOOT_BATTLES = 10;

        private const int REENGAGEMENT_PROGRESS = 38;
        private const int LAST_REENGAGED = 101;
        private const int SEEN_NEW_TOWN_HALL = 118;

        private readonly LogicLevel m_level;
        private readonly LogicArrayList<LogicDataSlot> m_builderUpgrades = new LogicArrayList<LogicDataSlot>();
        private readonly LogicArrayList<LogicDataSlot> m_labUpgrades = new LogicArrayList<LogicDataSlot>();

        private readonly LogicArrayList<LogicCharacterData> m_borrowedTroops = new LogicArrayList<LogicCharacterData>();
        private readonly LogicArrayList<LogicSpellData> m_borrowedSpells = new LogicArrayList<LogicSpellData>();

        private LogicJSONObject m_loadedObject;

        private int m_lastTime;
        private int m_numTimes;
        private int m_absence;
        private int m_starBonusBoostTime;
        private int m_es;
        private int m_sts;
        private int m_tbc;
        private int m_reinforcementCount;
        private bool m_battlePassStartBonusEnabled;
        private bool m_battlePassStartBonusDelivered;
        private bool m_practiceLevelsSeen;
        private int m_battlePassStartBonusMinDaysLeft;
        private int m_battlePassStartBonusMaxDaysLeft;
        private int m_battlePassStartBonusMinPercentage;
        private int m_battlePassStartBonusMaxPercentage;

        public LogicReengagementManager(LogicLevel level)
        {
            this.m_level = level;
        }

        public void Load(LogicJSONObject jsonObject, LogicAvatar avatar)
        {
            this.m_lastTime = LogicJSONHelper.GetInt(jsonObject, "last_time", 0);
            this.m_numTimes = LogicJSONHelper.GetInt(jsonObject, "num_times", 0);
            this.m_absence = LogicJSONHelper.GetInt(jsonObject, "absence", 0);
            LogicDataSlot.ReadFromJSON(jsonObject.GetJSONArray("builder_upgrades"), this.m_builderUpgrades);
            LogicDataSlot.ReadFromJSON(jsonObject.GetJSONArray("lab_upgrades"), this.m_labUpgrades);
            this.m_starBonusBoostTime = LogicJSONHelper.GetInt(jsonObject, "sb", 0);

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

            this.m_battlePassStartBonusEnabled = LogicJSONHelper.GetBool(jsonObject, "bpsb");
            this.m_battlePassStartBonusDelivered = LogicJSONHelper.GetBool(jsonObject, "bpdsb");
            this.m_battlePassStartBonusMinDaysLeft = LogicJSONHelper.GetInt(jsonObject, "bpmnd", 0);
            this.m_battlePassStartBonusMaxDaysLeft = LogicJSONHelper.GetInt(jsonObject, "bpmxd", 0);
            this.m_battlePassStartBonusMinPercentage = LogicJSONHelper.GetInt(jsonObject, "bpmnp", 0);
            this.m_battlePassStartBonusMaxPercentage = LogicJSONHelper.GetInt(jsonObject, "bpmxp", 0);
            this.m_practiceLevelsSeen = LogicJSONHelper.GetBool(jsonObject, "spl");
            this.m_tbc = LogicJSONHelper.GetInt(jsonObject, "tbc", 0);
            this.m_es = LogicJSONHelper.GetInt(jsonObject, "es", 0);
            this.m_sts = LogicJSONHelper.GetInt(jsonObject, "sts", 0);

            if (this.m_level.GetState() == 1 && LogicJSONHelper.GetInt(jsonObject, "version", LogicReengagementManager.VERSION) <= 1)
            {
                this.m_starBonusBoostTime = LogicDataTables.GetGlobals().GetReengagementStarBonusBoostSeconds();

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

            if (this.m_starBonusBoostTime != 0)
            {
                jsonObject.Put("sb", new LogicJSONNumber(this.m_starBonusBoostTime));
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

            if (this.m_battlePassStartBonusEnabled)
            {
                jsonObject.Put("bpsb", new LogicJSONBoolean(true));
            }

            if (this.m_battlePassStartBonusDelivered)
            {
                jsonObject.Put("bpdsb", new LogicJSONBoolean(true));
            }

            if (this.m_battlePassStartBonusMinDaysLeft != 0)
            {
                jsonObject.Put("bpmnd", new LogicJSONNumber(this.m_battlePassStartBonusMinDaysLeft));
            }

            if (this.m_battlePassStartBonusMaxDaysLeft != 0)
            {
                jsonObject.Put("bpmxd", new LogicJSONNumber(this.m_battlePassStartBonusMaxDaysLeft));
            }

            if (this.m_battlePassStartBonusMinPercentage != 0)
            {
                jsonObject.Put("bpmnp", new LogicJSONNumber(this.m_battlePassStartBonusMinPercentage));
            }

            if (this.m_battlePassStartBonusMaxPercentage != 0)
            {
                jsonObject.Put("bpmxp", new LogicJSONNumber(this.m_battlePassStartBonusMaxPercentage));
            }

            jsonObject.Put("spl", new LogicJSONBoolean(this.m_practiceLevelsSeen));

            if (this.m_tbc != 0)
            {
                jsonObject.Put("tbc", new LogicJSONNumber(this.m_tbc));
            }

            if (this.m_es != 0)
            {
                jsonObject.Put("es", new LogicJSONNumber(this.m_es));
            }

            if (this.m_sts != 0)
            {
                jsonObject.Put("sts", new LogicJSONNumber(this.m_sts));
            }

            return jsonObject;
        }

        public bool IsFlowActive()
        {
            LogicClientAvatar playerAvatar = this.m_level.GetPlayerAvatar();
            return playerAvatar != null && playerAvatar.GetVariableById(LogicReengagementManager.REENGAGEMENT_PROGRESS) != 0;
        }

        public bool CanShowPopup()
        {
            return !this.IsFlowActive() || (this.HasFinishedPart(PART_DAILY_LOGIN) && this.HasFinishedPart(PART_APOLOGY));
        }

        public bool HasFinishedPart(int part)
        {
            return (this.m_level.GetPlayerAvatar().GetVariableById(LogicReengagementManager.REENGAGEMENT_PROGRESS) & part) == 0;
        }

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

        public void LoadingFinished(LogicClientAvatar avatar)
        {
            if (this.m_level.GetState() != 1)
            {
                return;
            }

            if (this.IsFlowActive() && this.m_level.GetGameMode().GetCurrentTime() - this.m_lastTime > LogicDataTables.GetGlobals().GetReengagementStaleFlowSeconds())
            {
                this.CancelReengagement();
                this.m_level.GetMissionManager().DebugResetTutorials(LogicReengagementManager.MISSION_CATEGORY);
            }

            if (!this.IsFlowActive())
            {
                return;
            }

            if (this.HasFinishedPart(LogicReengagementManager.PART_CHALLENGES))
            {
                LogicBattlePassSeason season = this.m_level.GetBattlePassManager().GetSeason();

                if (!this.HasFinishedPart(LogicReengagementManager.PART_CHALLENGES_INTRO) &&
                    (season == null || season.GetSeasonType() != LogicBattlePassSeason.TYPE_STARTER_PASS))
                {
                    this.RemoveParts(LogicReengagementManager.PART_CHALLENGES_INTRO | LogicReengagementManager.PART_CHALLENGES_FINISHED);
                }

                if (avatar.GetReengagementChallengesSeason() != season)
                {
                    avatar.SetReengagementChallengesSeason(null);
                }
            }

            if (!this.IsFlowActive())
            {
                this.ClearFlow();
            }
        }

        private void RemoveParts(int parts)
        {
            LogicClientAvatar playerAvatar = this.m_level.GetPlayerAvatar();
            playerAvatar.SetVariableById(LogicReengagementManager.REENGAGEMENT_PROGRESS,
                                         playerAvatar.GetVariableById(LogicReengagementManager.REENGAGEMENT_PROGRESS) & ~parts);
        }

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

            LogicCalendarEventReengagement reengagementEvent = this.GetReengagementEvent();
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

            int skippedParts = 0;

            if (reengagementEvent != null)
            {
                this.m_starBonusBoostTime = 3600 * reengagementEvent.GetStarBonusBoostHours();

                if (!reengagementEvent.IsIntroEnabled())
                {
                    skippedParts |= LogicReengagementManager.PART_INTRO;
                }

                if (!reengagementEvent.IsBattleEnabled())
                {
                    skippedParts |= LogicReengagementManager.PART_FIRST_ATTACK;
                }

                if (!reengagementEvent.IsApologyEnabled())
                {
                    skippedParts |= LogicReengagementManager.PART_APOLOGY;
                }

                if (!reengagementEvent.IsLootCartEnabled())
                {
                    this.m_sts |= LogicReengagementManager.PART_LOOT_CART;
                }

                if (!reengagementEvent.IsBuilderEnabled())
                {
                    this.m_sts |= LogicReengagementManager.PART_BUILDERS;
                }

                if (!reengagementEvent.IsLaboratoryEnabled())
                {
                    this.m_sts |= LogicReengagementManager.PART_LABORATORY;
                }
            }
            else
            {
                this.m_starBonusBoostTime = globals.GetReengagementStarBonusBoostSeconds();
            }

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
                    this.m_battlePassStartBonusMinDaysLeft = reengagementEvent.GetBpMinBonusDaysLeft();
                    this.m_battlePassStartBonusMaxDaysLeft = reengagementEvent.GetBpMaxBonusDaysLeft();
                    this.m_battlePassStartBonusMinPercentage = reengagementEvent.GetBpMinBonusPercentage();
                    this.m_battlePassStartBonusMaxPercentage = reengagementEvent.GetBpMaxBonusPercentage();
                }
                else
                {
                    this.m_battlePassStartBonusMinDaysLeft = globals.GetBattlePassStartBonusMinDaysLeft();
                    this.m_battlePassStartBonusMaxDaysLeft = globals.GetBattlePassStartBonusMaxDaysLeft();
                    this.m_battlePassStartBonusMinPercentage = globals.GetBattlePassStartBonusMinPercentage();
                    this.m_battlePassStartBonusMaxPercentage = globals.GetBattlePassStartBonusMaxPercentage();
                }

                this.m_battlePassStartBonusEnabled = this.m_battlePassStartBonusMaxPercentage > 0 && this.m_battlePassStartBonusMinDaysLeft > this.m_battlePassStartBonusMaxDaysLeft && this.m_battlePassStartBonusMinPercentage <= this.m_battlePassStartBonusMaxPercentage;
            }

            if (season == null)
            {
                skippedParts |= LogicReengagementManager.PART_CHALLENGES | LogicReengagementManager.PART_CHALLENGES_FINISHED;
            }

            if (!this.m_level.GetDailyLoginManager().StartNewEventFromChronos(true))
            {
                skippedParts |= LogicReengagementManager.PART_DAILY_LOGIN;
            }

            if (!this.m_battlePassStartBonusEnabled)
            {
                skippedParts |= LogicReengagementManager.PART_BATTLE_PASS_BONUS;
            }

            playerAvatar.SetReengagementChallengesSeason(season);
            this.m_es = skippedParts ^ LogicReengagementManager.ALL_PARTS;
            playerAvatar.SetVariableById(LogicReengagementManager.REENGAGEMENT_PROGRESS, this.m_es);

            if (this.HasFinishedPart(LogicReengagementManager.PART_APOLOGY))
            {
                this.GiveApology();
            }

            this.DoAutoUpgrades(absence, reengagementEvent);
            this.m_level.GetMissionManager().DebugResetTutorials(LogicReengagementManager.MISSION_CATEGORY);

            int guardSeconds = globals.GetReengagementVillageGuardSeconds();

            gameMode.SetVillageGuardRemainingSeconds(guardSeconds);
            gameMode.SetPersonalBreakRemainingSeconds(guardSeconds);
            this.m_level.GetHome().GetChangeListener().GuardActivated(guardSeconds);
            playerAvatar.SetCurrentDefenseCountSinceShield(0);
            playerAvatar.GetChangeListener().DefenseVillageGuardCounterChanged(0);

            if (reengagementEvent != null)
            {
                this.SetLootBattlesSinceReengaged(reengagementEvent.GetLootBattlesToUnlockRanked());
            }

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

        public void FinishPart(int part)
        {
            if (this.HasFinishedPart(part))
            {
                return;
            }

            this.RemoveParts(part);

            if (part == LogicReengagementManager.PART_INTRO)
            {
                if (!this.HasFinishedPart(LogicReengagementManager.PART_FIRST_ATTACK))
                {
                    this.m_level.GetGameListener().BeginReengagementBattleVersusOwnVillage();
                }
            }
            else if (part == LogicReengagementManager.PART_CHALLENGES)
            {
                this.m_level.GetPlayerAvatar().SetReengagementChallengesSeason(null);

                if (!this.HasFinishedPart(LogicReengagementManager.PART_CHALLENGES_INTRO))
                {
                    this.RemoveParts(LogicReengagementManager.PART_CHALLENGES_INTRO | LogicReengagementManager.PART_CHALLENGES_FINISHED);
                }
            }
            else if (part == LogicReengagementManager.PART_APOLOGY)
            {
                this.GiveApology();
            }

            if (!this.IsFlowActive())
            {
                this.ClearFlow();
            }
        }

        private void GiveApology()
        {
            LogicClientAvatar playerAvatar = this.m_level.GetPlayerAvatar();

            if (this.m_starBonusBoostTime >= 1)
            {
                playerAvatar.StartStarBonusMultiplierTimer(this.m_starBonusBoostTime);
                playerAvatar.SetStarBonusMultiplier(LogicDataTables.GetGlobals().GetThUpgradeStarBonusBoostMultiplier());
            }

            this.StartChallengeSeason();
        }

        public void CheckBattlePassStartBonus()
        {
            if (!this.m_battlePassStartBonusEnabled)
            {
                return;
            }

            LogicBattlePassManager battlePassManager = this.m_level.GetBattlePassManager();
            LogicSeasonPassManager seasonPassManager = this.m_level.GetSeasonPassManager();
            bool battlePass = battlePassManager.GetSeason() != null && battlePassManager.GetSeason().GetSeasonType() == LogicBattlePassSeason.TYPE_BATTLE_PASS;

            if (!battlePass && !(seasonPassManager.IsActive() && seasonPassManager.IsEligibleForStartBonus()))
            {
                return;
            }

            int endTime = battlePass ? battlePassManager.GetSeason().GetEndTime() : seasonPassManager.GetEndTime();
            int daysLeft = (endTime - this.m_level.GetGameMode().GetCurrentTime()) / LogicReengagementManager.DAY;
            int percentage = this.m_battlePassStartBonusMaxPercentage;

            if (daysLeft <= this.m_battlePassStartBonusMinDaysLeft && percentage >= this.m_battlePassStartBonusMinPercentage && percentage >= 1)
            {
                if (daysLeft > this.m_battlePassStartBonusMaxDaysLeft)
                {
                    percentage = (this.m_battlePassStartBonusMinDaysLeft - daysLeft) *
                                 (this.m_battlePassStartBonusMaxPercentage - this.m_battlePassStartBonusMinPercentage) /
                                 (this.m_battlePassStartBonusMinDaysLeft - this.m_battlePassStartBonusMaxDaysLeft) + this.m_battlePassStartBonusMinPercentage;
                }

                int maxScore = battlePass ? battlePassManager.GetMaximumScore() : seasonPassManager.GetMaximumPoints();
                int score = battlePass ? battlePassManager.GetScore() : seasonPassManager.GetPoints();
                int bonus = 10 * ((maxScore * percentage / 100 - score) / 10);

                if (bonus >= 1)
                {
                    if (battlePass)
                    {
                        battlePassManager.AddScore(bonus);
                    }
                    else
                    {
                        seasonPassManager.AddPoints(bonus, true);
                    }

                    this.m_battlePassStartBonusDelivered = true;
                }
            }

            this.m_battlePassStartBonusEnabled = false;
        }

        public void ForceActivateFlow(bool maximum)
        {
            LogicGlobals globals = LogicDataTables.GetGlobals();
            int absence = maximum ? globals.GetMaxAbsenceReengagementScalingSeconds() : globals.GetMinAbsenceTriggerReengagementSeconds();
            this.m_level.GiveReengagementLoot(absence);
            this.ActivateFlow(this.GetReengagementEvent(), absence);
        }

        private LogicCalendarEventReengagement GetReengagementEvent()
        {
            return LogicDataTables.GetGlobals().UseReengagementEvent()
                ? (LogicCalendarEventReengagement) this.m_level.GetCalendar().GetFirstActiveCalendarEventOfType(LogicCalendarEventReengagement.EVENT_TYPE)
                : null;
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
            this.m_es = 0;
            this.m_sts = 0;
            playerAvatar.SetVariableById(LogicReengagementManager.REDUCED_DIFFICULTY_ATTACKS_LEFT, 0);
            playerAvatar.SetVariableById(LogicReengagementManager.REDUCED_DIFFICULTY_ATTACKS_SOURCE, 0);
            this.ClearFlow();
        }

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

                season.SetStartTime(currentTime);

                if (season.GetEndTime() != LogicBattlePassSeason.NO_END)
                {
                    season.SetEndTime(season.GetEndTime() + currentTime);
                }

                battlePassManager.StartSeason(season, currentTime);
            }
            else if (battlePassManager.GetSeason() != season)
            {
                playerAvatar.SetReengagementChallengesSeason(null);
                this.RemoveParts(LogicReengagementManager.PART_CHALLENGES_INTRO | LogicReengagementManager.PART_CHALLENGES | LogicReengagementManager.PART_CHALLENGES_FINISHED);
            }
        }

        private void ClearFlow()
        {
            this.m_builderUpgrades.Clear();
            this.m_labUpgrades.Clear();

            LogicClientAvatar playerAvatar = this.m_level.GetPlayerAvatar();
            LogicBattlePassManager battlePassManager = this.m_level.GetBattlePassManager();
            LogicBattlePassSeason season = playerAvatar.GetReengagementChallengesSeason();

            if (season != null)
            {
                if (battlePassManager.GetSeason() == season)
                {
                    battlePassManager.EndSeason();
                }

                playerAvatar.SetReengagementChallengesSeason(null);
            }

            playerAvatar.SetVariableById(LogicReengagementManager.LOOT_BATTLES_SINCE_REENGAGED, 0);

            this.m_battlePassStartBonusEnabled = false;
            this.m_battlePassStartBonusDelivered = false;
            this.m_practiceLevelsSeen = false;
            this.m_starBonusBoostTime = 0;
            this.m_battlePassStartBonusMinDaysLeft = 0;
            this.m_battlePassStartBonusMaxDaysLeft = 0;
            this.m_battlePassStartBonusMinPercentage = 0;
            this.m_battlePassStartBonusMaxPercentage = 0;
            this.m_tbc = 0;
        }

        public void SetLootBattlesSinceReengaged(int count)
        {
            this.m_tbc = LogicMath.Clamp(count, 0, LogicReengagementManager.MAX_LOOT_BATTLES);
            this.m_level.GetPlayerAvatar().SetVariableById(LogicReengagementManager.LOOT_BATTLES_SINCE_REENGAGED, this.m_tbc);
        }

        private LogicBattlePassSeason InitChallengeSeason(LogicCalendarEventReengagement reengagementEvent, int townHallLevel)
        {
            if (reengagementEvent == null || reengagementEvent.GetDays().Size() == 0)
            {
                return null;
            }

            LogicBattlePassSeason season = new LogicBattlePassSeason();
            season.SetId(reengagementEvent.GetId());
            season.SetSeasonType(LogicBattlePassSeason.TYPE_REENGAGEMENT);
            season.SetMaximumTownHall(999);
            season.SetStartingSeasonBankSize(0);
            season.SetStartingBuilderSeasonBankSize(0);
            season.SetTownHall(townHallLevel);
            season.SetBuilderHall(this.m_level.GetTownHallLevel(1));

            if (reengagementEvent.GetSeasonEndDays() >= 1)
            {
                season.SetEndTime(LogicReengagementManager.DAY * reengagementEvent.GetSeasonEndDays());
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

            return season;
        }

        private void DoAutoUpgrades(int absence, LogicCalendarEventReengagement reengagementEvent)
        {
            LogicGlobals globals = LogicDataTables.GetGlobals();

            int minAbsence = reengagementEvent != null ? LogicReengagementManager.DAY * reengagementEvent.GetMinAbsenceDays() : globals.GetMinAbsenceTriggerReengagementSeconds();
            int maxAbsence = reengagementEvent != null ? LogicReengagementManager.DAY * reengagementEvent.GetMaxAbsenceDays() : globals.GetMaxAbsenceReengagementScalingSeconds();
            int minScaling = reengagementEvent != null ? reengagementEvent.GetMinUpgradeScaling() : globals.GetMinReengagementScaling();
            int scaling = reengagementEvent != null ? reengagementEvent.GetMaxUpgradeScaling() : 100;

            if (absence < minAbsence)
            {
                scaling = 0;
            }
            else if (maxAbsence > absence)
            {
                scaling = (scaling - minScaling) * (absence - minAbsence) / (maxAbsence - minAbsence) + minScaling;
            }

            LogicTownhallLevelData townHallLevelData = LogicDataTables.GetTownHallLevel(this.m_level.GetTownHallLevel(0));

            this.DoAutomaticBuildingUpgrades(false, (int) ((long) townHallLevelData.GetReengagementBuildingBudget() * scaling / 100));
            this.DoAutomaticHeroUpgrades((int) ((long) townHallLevelData.GetReengagementHeroBudget() * scaling / 100));
            this.DoAutomaticBuildingUpgrades(true, (int) ((long) townHallLevelData.GetReengagementWallBudget() * scaling / 100));
            this.DoAutomaticLaboratoryUpgrades((int) ((long) townHallLevelData.GetReengagementLabBudget() * scaling / 100));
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

                    // Use the price of the following level.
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

        public void InitBattleArmy()
        {
            LogicClientAvatar playerAvatar = this.m_level.GetPlayerAvatar();
            LogicArrayList<LogicCombatItemData> allCombatItems = LogicDataTables.GetAllCombatItems();
            int minHousing = 70 * this.m_level.GetComponentManager().GetTotalMaxHousing(0) / 100;

            if (playerAvatar.GetUnitsTotalCapacity() < minHousing || !this.HasEnoughBigTroops(playerAvatar.GetUnits()))
            {
                if (this.m_level.GetPreviousArmyTotalHousingCount() > minHousing && this.HasEnoughBigTroops(playerAvatar.GetPresetUnitList(0)))
                {
                    this.m_level.CopyPreviousArmyToCurrent();
                    this.LimitWallAndResourceTroops();
                }
                else
                {
                    bool airArmy = this.IsAirArmy(playerAvatar.GetUnits());

                    for (int i = 0; i < allCombatItems.Size(); i++)
                    {
                        playerAvatar.SetUnitCount(allCombatItems[i], 0);
                    }

                    this.AddRandomReinforcements(100, airArmy, false);
                }
            }

            this.AddRandomReinforcements(100, this.IsAirArmy(playerAvatar.GetUnits()), true);

            for (int i = 0; i < allCombatItems.Size(); i++)
            {
                LogicCombatItemData data = allCombatItems[i];

                if (playerAvatar.GetUnitCount(data) >= 1)
                {
                    if (data.GetProductionQueueType() == LogicCombatItemData.COMBAT_ITEM_TYPE_CHARACTER)
                    {
                        this.m_borrowedTroops.Add((LogicCharacterData) data);
                    }
                    else if (data.GetProductionQueueType() == LogicCombatItemData.COMBAT_ITEM_TYPE_SPELL)
                    {
                        this.m_borrowedSpells.Add((LogicSpellData) data);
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

        private bool HasEnoughBigTroops(LogicArrayList<LogicDataSlot> units)
        {
            int small = 0;
            int big = 0;

            for (int i = 0; i < units.Size(); i++)
            {
                if (LogicReengagementManager.IsOrdinaryTroop(units[i]))
                {
                    LogicCharacterData data = (LogicCharacterData) units[i].GetData();
                    int housingSpace = LogicGamePlayUtil.GetHousingSpace(data, this.m_level.GetPlayerAvatar().GetUnitUpgradeLevel(data));
                    int housing = housingSpace * units[i].GetCount();

                    if (housingSpace < 3 || data.DoesHealing())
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

        private bool IsAirArmy(LogicArrayList<LogicDataSlot> units)
        {
            int ground = 0;
            int air = 0;

            for (int i = 0; i < units.Size(); i++)
            {
                if (LogicReengagementManager.IsOrdinaryTroop(units[i]))
                {
                    LogicCharacterData data = (LogicCharacterData) units[i].GetData();
                    int housing = LogicGamePlayUtil.GetHousingSpace(data, this.m_level.GetPlayerAvatar().GetUnitUpgradeLevel(data)) * units[i].GetCount();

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

        private void LimitWallAndResourceTroops()
        {
            LogicClientAvatar playerAvatar = this.m_level.GetPlayerAvatar();
            LogicArrayList<LogicCombatItemData> allCombatItems = LogicDataTables.GetAllCombatItems();
            int maxCount = LogicMath.Clamp(this.m_level.GetComponentManager().GetTotalMaxHousing(0) / 35, 2, 6);

            for (int i = 0; i < allCombatItems.Size(); i++)
            {
                if (allCombatItems[i].GetProductionQueueType() == LogicCombatItemData.COMBAT_ITEM_TYPE_CHARACTER && playerAvatar.GetUnitCount(allCombatItems[i]) > maxCount &&
                    LogicReengagementManager.PrefersWallsOrResources((LogicCharacterData) allCombatItems[i]))
                {
                    playerAvatar.SetUnitCount(allCombatItems[i], maxCount);
                }
            }
        }

        private static bool PrefersWallsOrResources(LogicCharacterData data)
        {
            return data.GetAttackerItemData(0).GetPreferredTargetData() is LogicBuildingClassData buildingClassData &&
                   (buildingClassData.IsWall() || buildingClassData.IsShopCategoryResource());
        }

        private void AddRandomReinforcements(int percentage, bool airArmy, bool spellsOnly)
        {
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

        public void AddReinforcements(int percentage)
        {
            this.AddReinforcements(percentage, this.m_borrowedTroops, this.m_borrowedSpells);
        }

        private void AddReinforcements(int percentage, LogicArrayList<LogicCharacterData> characters, LogicArrayList<LogicSpellData> spells)
        {
            this.m_reinforcementCount += 1;

            LogicClientAvatar playerAvatar = this.m_level.GetPlayerAvatar();
            int maxHousing = this.m_level.GetComponentManager().GetTotalMaxHousing(0);
            int maxSpellHousing = this.m_level.GetComponentManager().GetTotalMaxHousing(1);
            int housing = LogicMath.Min(maxHousing - playerAvatar.GetUnitsTotalCapacity(), maxHousing * percentage / 100);
            int spellHousing = LogicMath.Min(maxSpellHousing - playerAvatar.GetSpellsTotalCapacity(), maxSpellHousing * percentage / 100);
            LogicRandom random = new LogicRandom(this.m_reinforcementCount + this.m_level.GetGameMode().GetStartTime());

            int minHousingSpace = 0;
            int limitedCount = LogicMath.Clamp(maxHousing / 35, 2, 6);
            int limitedHousing = maxHousing / 4;

            for (int i = 0; i < characters.Size(); i++)
            {
                int housingSpace = LogicGamePlayUtil.GetHousingSpace(characters[i], playerAvatar.GetUnitUpgradeLevel(characters[i]));

                if (i == 0 || housingSpace < minHousingSpace)
                {
                    minHousingSpace = housingSpace;
                }
            }

            for (int i = 0; i < 1000 && characters.Size() != 0 && housing >= minHousingSpace; i++)
            {
                LogicCharacterData data = characters[random.Rand(characters.Size())];
                int housingSpace = LogicGamePlayUtil.GetHousingSpace(data, playerAvatar.GetUnitUpgradeLevel(data));

                if (housing < housingSpace)
                {
                    continue;
                }

                bool limited = LogicReengagementManager.PrefersWallsOrResources(data);
                int count = limited ? limitedCount - playerAvatar.GetUnitCount(data) : data.DoesHealing() ? 2 : LogicMath.Min(maxHousing / 5 / housingSpace, 14) + 1;

                for (int j = 0; j < count && housing >= housingSpace && (!limited || limitedHousing > 0); j++)
                {
                    playerAvatar.SetUnitCount(data, playerAvatar.GetUnitCount(data) + 1);
                    housing -= housingSpace;

                    if (limited)
                    {
                        limitedHousing -= housingSpace;
                    }
                }
            }

            for (int i = 0; i < 1000 && spells.Size() != 0 && spellHousing >= 1; i++)
            {
                LogicSpellData data = spells[random.Rand(spells.Size())];

                if (data.GetRecallHousing(0) <= 0 && playerAvatar.GetUnitCount(data) <= 2)
                {
                    int housingSpace = LogicGamePlayUtil.GetHousingSpace(data, playerAvatar.GetUnitUpgradeLevel(data));

                    for (int j = 0; j < 2 && spellHousing >= housingSpace; j++)
                    {
                        playerAvatar.SetUnitCount(data, playerAvatar.GetUnitCount(data) + 1);
                        spellHousing -= housingSpace;
                    }
                }
            }
        }

        public bool IsPracticeLevelsSeen()
        {
            return this.m_practiceLevelsSeen;
        }

        public void SetPracticeLevelsSeen(bool value)
        {
            this.m_practiceLevelsSeen = value;
        }
    }
}
