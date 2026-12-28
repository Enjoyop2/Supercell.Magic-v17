namespace Supercell.Magic.Logic
{
    using System.Collections.Generic;
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.Helper;
    using Supercell.Magic.Titan.Debug;
    using Supercell.Magic.Titan.Json;
    using Supercell.Magic.Titan.Util;

    public class LogicConfiguration
    {
        private LogicJSONObject m_json;
        private LogicObstacleData m_specialObstacle;
        // The destruction that a number of stars needs, and the most that it can have.
        private static readonly int[] m_minPercentageForStars = { 0, 1, 50, 100 };
        private static readonly int[] m_maxPercentageForStars = { 49, 99, 99, 100 };

        private LogicArrayList<int> m_legendLeagueTrophyChangeMin;
        private LogicArrayList<int> m_legendLeagueTrophyChangeDPPerTrophy;
        private LogicArrayList<int> m_legendLeagueDailyAttacksTrophies;
        private LogicArrayList<int> m_legendLeagueDailyAttacksCount;
        private int m_hvAttackStartOfDayOffset;
        private int m_currentSeasonEndTimestamp;
        private LogicArrayList<int> m_milestoneScoreChangeForLosing;
        private LogicArrayList<int> m_percentageScoreChangeForLosing;
        private LogicArrayList<int> m_milestoneStrengthRangeForScore;
        private LogicArrayList<int> m_percentageStrengthRangeForScore;

        private bool m_battleWaitForDieDamage;
        private bool m_battleWaitForProjectileDestruction;
        private bool m_enableHardModeForChallenge;
        private bool m_enableHardModeForWar;
        private bool m_enableArmyLoadouts;
        private bool m_enableWarSignupChatEntry;
        private bool m_skipRetargetingIfOldTargetIsValid;
        private bool m_destroyProjectilesOnStageComplete;
        private bool m_removeInvalidBlockingObstacles;

        private int m_autoRespawnHeroesSeconds;
        private int m_minRangeForAvoidingWallsInAttackPositionSelection;

        private int m_maxTownHallLevel;
        private int m_airWardenRetargetingDelay;
        private int m_wardenGroupRefreshInterval;
        private int m_siegeUnloadMaxTime;
        private int m_abortAttackAtRangeMultiplier;
        private int m_duelLootLimitCooldownInMinutes;
        private int m_duelBonusLimitWinsPerDay;
        private int m_duelBonusPercentWin;
        private int m_duelBonusPercentLose;
        private int m_duelBonusPercentDraw;
        private int m_duelBonusMaxDiamondCostPercent;
        // LogicLiveGlobalManager::load, 0x100800128..0x10080019C
        private int m_allianceNoticeExpireTimeInMinutes;
        private int m_allianceReservationTimeInSeconds;
        private int m_maxAllianceNoticeResults;
        private int m_allianceNoticeRequestCooldownInSeconds;
        private int m_allianceNoticePublishingCostInGold;
        private int m_allianceNoticeUnpublishCooldownInSeconds;

        private string m_giftPackExtension;

        private readonly Dictionary<string, bool> m_dynamicFeatureFlags = new Dictionary<string, bool>();

        public LogicConfiguration()
        {
            this.m_maxTownHallLevel = 8;
        }

        public LogicJSONObject GetJson()
        {
            return this.m_json;
        }

        public bool GetBattleWaitForProjectileDestruction()
        {
            return this.m_battleWaitForProjectileDestruction;
        }

        public bool GetBattleWaitForDieDamage()
        {
            return this.m_battleWaitForDieDamage;
        }

        public bool IsHardModeForChallengeEnabled()
        {
            return this.m_enableHardModeForChallenge;
        }

        public bool IsHardModeForWarEnabled()
        {
            return this.m_enableHardModeForWar;
        }

        public bool IsArmyLoadoutsEnabled()
        {
            return this.m_enableArmyLoadouts;
        }

        public bool IsWarSignupChatEntryEnabled()
        {
            return this.m_enableWarSignupChatEntry;
        }

        public int GetAllianceNoticeExpireTimeInMinutes() => this.m_allianceNoticeExpireTimeInMinutes;
        public int GetAllianceReservationTimeInSeconds() => this.m_allianceReservationTimeInSeconds;
        public int GetMaxAllianceNoticeResults() => this.m_maxAllianceNoticeResults;
        public int GetAllianceNoticeRequestCooldownInSeconds() => this.m_allianceNoticeRequestCooldownInSeconds;
        public int GetAllianceNoticePublishingCostInGold() => this.m_allianceNoticePublishingCostInGold;
        public int GetAllianceNoticeUnpublishCooldownInSeconds() => this.m_allianceNoticeUnpublishCooldownInSeconds;

        public int GetAirWardenRetargetingDelay()
        {
            return this.m_airWardenRetargetingDelay;
        }

        public int GetWardenGroupRefreshInterval()
        {
            return this.m_wardenGroupRefreshInterval;
        }

        public int GetSiegeUnloadMaxTime()
        {
            return this.m_siegeUnloadMaxTime;
        }

        public int GetAbortAttackAtRangeMultiplier()
        {
            return this.m_abortAttackAtRangeMultiplier;
        }

        public bool SkipRetargetingIfOldTargetIsValid()
        {
            return this.m_skipRetargetingIfOldTargetIsValid;
        }

        public bool GetDestroyProjectilesOnStageComplete()
        {
            return this.m_destroyProjectilesOnStageComplete;
        }

        public int GetAutoRespawnHeroesSeconds()
        {
            return this.m_autoRespawnHeroesSeconds;
        }

        public bool RemoveInvalidBlockingObstacles()
        {
            return this.m_removeInvalidBlockingObstacles;
        }

        public int GetMinRangeForAvoidingWallsInAttackPositionSelection()
        {
            return this.m_minRangeForAvoidingWallsInAttackPositionSelection;
        }

        /// <summary>Switches that the servers can add by name. Without an entry they are off.</summary>
        public bool IsDynamicFeatureFlagOn(string name)
        {
            return this.m_dynamicFeatureFlags.TryGetValue(name, out bool on) && on;
        }

        public bool IsDynamicFeatureFlagOn(string name, bool defaultValue)
        {
            return this.m_dynamicFeatureFlags.TryGetValue(name, out bool on) ? on : defaultValue;
        }

        public int GetMaxTownHallLevel()
        {
            return this.m_maxTownHallLevel;
        }

        public int GetDuelBonusLimitWinsPerDay()
        {
            return this.m_duelBonusLimitWinsPerDay;
        }

        public int GetDuelLootLimitCooldownInMinutes()
        {
            return this.m_duelLootLimitCooldownInMinutes;
        }

        public int GetDuelBonusMaxDiamondCostPercent()
        {
            return this.m_duelBonusMaxDiamondCostPercent;
        }

        public LogicObstacleData GetSpecialObstacleData()
        {
            return this.m_specialObstacle;
        }

        public void Load(LogicJSONObject jsonObject)
        {
            this.m_json = jsonObject;

            if (jsonObject != null)
            {
                LogicJSONObject village1Object = jsonObject.GetJSONObject("Village1");
                Debugger.DoAssert(village1Object != null, "pVillage1 = NULL!");

                LogicJSONString specialObstacleObject = village1Object.GetJSONString("SpecialObstacle");

                if (specialObstacleObject != null)
                {
                    this.m_specialObstacle = LogicDataTables.GetObstacleByName(specialObstacleObject.GetStringValue(), null);
                }

                LogicJSONArray legendLeagueTrophyChangeArray = village1Object.GetJSONArray("LegendLeagueTrophyChange");
                Debugger.DoAssert(legendLeagueTrophyChangeArray != null, "LegendLeagueTrophyChange array is null");
                Debugger.DoAssert(legendLeagueTrophyChangeArray.Size() == LogicConfiguration.m_minPercentageForStars.Length,
                                  "LegendLeagueTrophyChange array does not contain entries for all possible star counts");

                this.m_legendLeagueTrophyChangeMin = new LogicArrayList<int>(legendLeagueTrophyChangeArray.Size());
                this.m_legendLeagueTrophyChangeDPPerTrophy = new LogicArrayList<int>(legendLeagueTrophyChangeArray.Size());

                for (int i = 0; i < legendLeagueTrophyChangeArray.Size(); i++)
                {
                    LogicJSONObject obj = legendLeagueTrophyChangeArray.GetJSONObject(i);

                    this.m_legendLeagueTrophyChangeMin.Add(LogicJSONHelper.GetInt(obj, "Min"));
                    this.m_legendLeagueTrophyChangeDPPerTrophy.Add(LogicJSONHelper.GetInt(obj, "DPPerTrophy"));
                }

                // LogicLiveGlobalManager::load (0x1007ff4b4), arrays at +16 and +24.
                LogicJSONArray attacks = village1Object.GetJSONArray("LegendLeagueDailyAttacks");
                Debugger.DoAssert(attacks != null, "LegendLeagueDailyAttakcs array is null");
                this.m_legendLeagueDailyAttacksTrophies = new LogicArrayList<int>(attacks.Size());
                this.m_legendLeagueDailyAttacksCount = new LogicArrayList<int>(attacks.Size());
                for (int i = 0; i < attacks.Size(); i++)
                {
                    LogicJSONObject row = attacks.GetJSONObject(i);
                    if (row?.GetJSONNumber("Trophies") != null && row.GetJSONNumber("Count") != null)
                    {
                        this.m_legendLeagueDailyAttacksTrophies.Add(LogicJSONHelper.GetInt(row, "Trophies"));
                        this.m_legendLeagueDailyAttacksCount.Add(LogicJSONHelper.GetInt(row, "Count"));
                    }
                }

                int threshold = 1;
                LogicDataTable leagues = LogicDataTables.GetTable(LogicDataType.LEAGUE);
                for (int i = 0; i < leagues.GetItemCount(); i++)
                    threshold = System.Math.Max(threshold, LogicDataTables.GetLeagueDataById(i).GetDemoteLimit());

                int limit = 0;
                for (int i = 0; i < this.m_legendLeagueDailyAttacksCount.Size(); i++)
                {
                    int count = this.m_legendLeagueDailyAttacksCount[i];
                    if (this.m_legendLeagueDailyAttacksTrophies[i] <= threshold)
                    {
                        limit = count;
                        break;
                    }
                    if (i == 0 || count < limit)
                        limit = count;
                }
                Debugger.DoAssert(limit > 0, "LegendLeagueDailyAttacks should return valid match count for Legend League players");

                LogicJSONObject village2Object = jsonObject.GetJSONObject("Village2");
                Debugger.DoAssert(village2Object != null, "pVillage2 = NULL!");

                this.m_maxTownHallLevel = LogicJSONHelper.GetInt(village2Object, "TownHallMaxLevel", 10, false);

                LogicJSONArray scoreChangeForLosingArray = village2Object.GetJSONArray("ScoreChangeForLosing");
                Debugger.DoAssert(scoreChangeForLosingArray != null, "ScoreChangeForLosing array is null");

                this.m_milestoneScoreChangeForLosing = new LogicArrayList<int>(scoreChangeForLosingArray.Size());
                this.m_percentageScoreChangeForLosing = new LogicArrayList<int>(scoreChangeForLosingArray.Size());

                for (int i = 0; i < scoreChangeForLosingArray.Size(); i++)
                {
                    LogicJSONObject obj = scoreChangeForLosingArray.GetJSONObject(i);

                    if (obj != null)
                    {
                        LogicJSONNumber milestoneObject = obj.GetJSONNumber("Milestone");
                        LogicJSONNumber percentageObject = obj.GetJSONNumber("Percentage");

                        if (milestoneObject != null && percentageObject != null)
                        {
                            this.m_milestoneScoreChangeForLosing.Add(milestoneObject.GetIntValue());
                            this.m_percentageScoreChangeForLosing.Add(percentageObject.GetIntValue());
                        }
                    }
                }

                LogicJSONArray strengthRangeForScoreArray = village2Object.GetJSONArray("StrengthRangeForScore");
                Debugger.DoAssert(strengthRangeForScoreArray != null, "StrengthRangeForScore array is null");

                this.m_milestoneStrengthRangeForScore = new LogicArrayList<int>(strengthRangeForScoreArray.Size());
                this.m_percentageStrengthRangeForScore = new LogicArrayList<int>(strengthRangeForScoreArray.Size());

                for (int i = 0; i < strengthRangeForScoreArray.Size(); i++)
                {
                    LogicJSONObject obj = strengthRangeForScoreArray.GetJSONObject(i);

                    if (obj != null)
                    {
                        LogicJSONNumber milestoneObject = obj.GetJSONNumber("Milestone");
                        LogicJSONNumber percentageObject = obj.GetJSONNumber("Percentage");

                        if (milestoneObject != null && percentageObject != null)
                        {
                            this.m_milestoneStrengthRangeForScore.Add(milestoneObject.GetIntValue());
                            this.m_percentageStrengthRangeForScore.Add(percentageObject.GetIntValue());
                        }
                    }
                }

                LogicJSONObject killSwitchesObject = jsonObject.GetJSONObject("KillSwitches");
                Debugger.DoAssert(killSwitchesObject != null, "pKillSwitches = NULL!");

                this.m_battleWaitForProjectileDestruction = LogicJSONHelper.GetBool(killSwitchesObject, "BattleWaitForProjectileDestruction");
                this.m_battleWaitForDieDamage = LogicJSONHelper.GetBool(killSwitchesObject, "BattleWaitForDieDamage");
                this.m_enableHardModeForChallenge = killSwitchesObject.GetJSONBoolean("EnableHardModeForChallenge")?.IsTrue() ?? true;
                this.m_enableHardModeForWar = killSwitchesObject.GetJSONBoolean("EnableHardModeForWar")?.IsTrue() ?? true;
                this.m_enableArmyLoadouts = LogicJSONHelper.GetBool(killSwitchesObject, "EnableArmyLoadouts");
                this.m_enableWarSignupChatEntry = killSwitchesObject.GetJSONBoolean("EnableWarSignupChatEntry")?.IsTrue() ?? true;
                this.m_airWardenRetargetingDelay = LogicJSONHelper.GetInt(killSwitchesObject, "AirWardenRetargetingDelay", 0);
                this.m_wardenGroupRefreshInterval = LogicJSONHelper.GetInt(killSwitchesObject, "WardenGroupRefreshInterval", 0);
                this.m_siegeUnloadMaxTime = LogicJSONHelper.GetInt(killSwitchesObject, "SiegeUnloadMaxTime", 1750);
                this.m_abortAttackAtRangeMultiplier = LogicJSONHelper.GetInt(killSwitchesObject, "AbortAttackAtRangeMultiplier", 150);
                this.m_skipRetargetingIfOldTargetIsValid = killSwitchesObject.GetJSONBoolean("SkipRetargetingIfOldTargetIsValid")?.IsTrue() ?? true;
                this.m_destroyProjectilesOnStageComplete = killSwitchesObject.GetJSONBoolean("DestroyProjectilesOnStageComplete")?.IsTrue() ?? true;
                this.m_autoRespawnHeroesSeconds = LogicJSONHelper.GetInt(killSwitchesObject, "AutoRespawnHeroesSeconds", 0, false);
                this.m_removeInvalidBlockingObstacles = killSwitchesObject.GetJSONBoolean("RemoveInvalidBlockingObstacles")?.IsTrue() ?? true;
                this.m_minRangeForAvoidingWallsInAttackPositionSelection =
                    LogicJSONHelper.GetInt(killSwitchesObject, "MinRangeForAvoidingWallsInAttackPositionSelection", 0, false);

                LogicJSONArray dynamicFeatureFlagArray = killSwitchesObject.GetJSONArray("DynamicFeatureFlags");

                if (dynamicFeatureFlagArray != null)
                {
                    this.m_dynamicFeatureFlags.Clear();

                    for (int i = 0; i < dynamicFeatureFlagArray.Size(); i++)
                    {
                        LogicJSONObject obj = dynamicFeatureFlagArray.GetJSONObject(i);
                        LogicJSONString nameObject = obj?.GetJSONString("FeatureFlagName");
                        LogicJSONBoolean onObject = obj?.GetJSONBoolean("FeatureFlagOn");

                        if (nameObject != null && onObject != null)
                        {
                            this.m_dynamicFeatureFlags[nameObject.GetStringValue()] = onObject.IsTrue();
                        }
                    }
                }

                LogicJSONObject globalsObject = jsonObject.GetJSONObject("Globals");
                Debugger.DoAssert(globalsObject != null, "pGlobals = NULL!");

                this.m_giftPackExtension = LogicJSONHelper.GetString(globalsObject, "GiftPackExtension");

                this.m_duelLootLimitCooldownInMinutes = LogicJSONHelper.GetInt(globalsObject, "DuelLootLimitCooldownInMinutes");
                this.m_duelBonusLimitWinsPerDay = LogicJSONHelper.GetInt(globalsObject, "DuelBonusLimitWinsPerDay");
                this.m_duelBonusPercentWin = LogicJSONHelper.GetInt(globalsObject, "DuelBonusPercentWin");
                this.m_duelBonusPercentLose = LogicJSONHelper.GetInt(globalsObject, "DuelBonusPercentLose");
                this.m_duelBonusPercentDraw = LogicJSONHelper.GetInt(globalsObject, "DuelBonusPercentDraw");
                this.m_duelBonusMaxDiamondCostPercent = LogicJSONHelper.GetInt(globalsObject, "DuelBonusMaxDiamondCostPercent");
                this.m_hvAttackStartOfDayOffset = LogicJSONHelper.GetInt(globalsObject, "HvAttackStartOfDayOffset");
                this.m_currentSeasonEndTimestamp = LogicJSONHelper.GetInt(globalsObject, "CurrentSeasonEndTimestamp", 0);
                this.m_allianceNoticeExpireTimeInMinutes = LogicJSONHelper.GetInt(globalsObject, "AllianceNoticeExpireTimeInMinutes");
                this.m_allianceReservationTimeInSeconds = LogicJSONHelper.GetInt(globalsObject, "AllianceReservationTimeInSeconds");
                this.m_maxAllianceNoticeResults = LogicJSONHelper.GetInt(globalsObject, "MaxAllianceNoticeResults");
                this.m_allianceNoticeRequestCooldownInSeconds = LogicJSONHelper.GetInt(globalsObject, "AllianceNoticeRequestCooldownInSeconds");
                this.m_allianceNoticePublishingCostInGold = LogicJSONHelper.GetInt(globalsObject, "AllianceNoticePublishingCostInGold");
                this.m_allianceNoticeUnpublishCooldownInSeconds = LogicJSONHelper.GetInt(globalsObject, "AllianceNoticeUnpublishCooldownInSeconds");
            }
            else
            {
                Debugger.Error("pConfiguration = NULL!");
            }
        }

        public int GetDuelBonusPercentWin()
        {
            return this.m_duelBonusPercentWin;
        }

        /// <returns>-1 for a destruction that does not go with the stars.</returns>
        public int GetLegendLeagueTrophyChange(int stars, int destructionPercentage)
        {
            if ((uint)stars > 3 || destructionPercentage < LogicConfiguration.m_minPercentageForStars[stars] || destructionPercentage > LogicConfiguration.m_maxPercentageForStars[stars])
            {
                return -1;
            }

            int percentage = destructionPercentage - LogicConfiguration.m_minPercentageForStars[stars];
            return this.m_legendLeagueTrophyChangeMin[stars] + (percentage > 0 ? percentage / this.m_legendLeagueTrophyChangeDPPerTrophy[stars] : 0);
        }

        public void SetDuelBonusPercentWin(int value)
        {
            this.m_duelBonusPercentWin = value;
        }

        public int GetDuelBonusPercentLose()
        {
            return this.m_duelBonusPercentLose;
        }

        public void SetDuelBonusPercentLose(int value)
        {
            this.m_duelBonusPercentLose = value;
        }

        public int GetDuelBonusPercentDraw()
        {
            return this.m_duelBonusPercentDraw;
        }

        public void SetDuelBonusPercentDraw(int value)
        {
            this.m_duelBonusPercentDraw = value;
        }
    }
}