using System.Collections.Generic;

using Supercell.Magic.Logic.Data;
using Supercell.Magic.Logic.Helper;
using Supercell.Magic.Titan.Debug;
using Supercell.Magic.Titan.Json;
using Supercell.Magic.Titan.Util;

namespace Supercell.Magic.Logic
{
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
		private int i_hvAttackStartOfDayOffset;
		private int i_currentSeasonEndTimestamp;
		private LogicArrayList<int> m_milestoneScoreChangeForLosing;
		private LogicArrayList<int> m_percentageScoreChangeForLosing;
		private LogicArrayList<int> m_milestoneStrengthRangeForScore;
		private LogicArrayList<int> m_percentageStrengthRangeForScore;

		private bool b_battleWaitForDieDamage;
		private bool b_battleWaitForProjectileDestruction;
		private bool b_enableHardModeForChallenge;
		private bool b_enableHardModeForWar;
		private bool b_enableArmyLoadouts;
		private bool b_enableWarSignupChatEntry;
		private bool b_skipRetargetingIfOldTargetIsValid;
		private bool b_destroyProjectilesOnStageComplete;
		private bool b_removeInvalidBlockingObstacles;

		private int i_autoRespawnHeroesSeconds;
		private int i_minRangeForAvoidingWallsInAttackPositionSelection;

		private int i_maxTownHallLevel;
		private int i_airWardenRetargetingDelay;
		private int i_wardenGroupRefreshInterval;
		private int i_siegeUnloadMaxTime;
		private int i_abortAttackAtRangeMultiplier;
		private int i_duelLootLimitCooldownInMinutes;
		private int i_duelBonusLimitWinsPerDay;
		private int i_duelBonusPercentWin;
		private int i_duelBonusPercentLose;
		private int i_duelBonusPercentDraw;
		private int i_duelBonusMaxDiamondCostPercent;
		// LogicLiveGlobalManager::load, 0x100800128..0x10080019C
		private int i_allianceNoticeExpireTimeInMinutes;
		private int i_allianceReservationTimeInSeconds;
		private int i_maxAllianceNoticeResults;
		private int i_allianceNoticeRequestCooldownInSeconds;
		private int i_allianceNoticePublishingCostInGold;
		private int i_allianceNoticeUnpublishCooldownInSeconds;

		private string s_giftPackExtension;

		private readonly Dictionary<string, bool> m_dynamicFeatureFlags = new Dictionary<string, bool>();

		public LogicConfiguration()
		{
			i_maxTownHallLevel = 8;
		}

		public LogicJSONObject GetJson()
		{
			return m_json;
		}

		public bool GetBattleWaitForProjectileDestruction()
		{
			return b_battleWaitForProjectileDestruction;
		}

		public bool GetBattleWaitForDieDamage()
		{
			return b_battleWaitForDieDamage;
		}

		public bool IsHardModeForChallengeEnabled()
		{
			return b_enableHardModeForChallenge;
		}

		public bool IsHardModeForWarEnabled()
		{
			return b_enableHardModeForWar;
		}

		public bool IsArmyLoadoutsEnabled()
		{
			return b_enableArmyLoadouts;
		}

		public bool IsWarSignupChatEntryEnabled()
		{
			return b_enableWarSignupChatEntry;
		}

		public int GetAllianceNoticeExpireTimeInMinutes() => i_allianceNoticeExpireTimeInMinutes;
		public int GetAllianceReservationTimeInSeconds() => i_allianceReservationTimeInSeconds;
		public int GetMaxAllianceNoticeResults() => i_maxAllianceNoticeResults;
		public int GetAllianceNoticeRequestCooldownInSeconds() => i_allianceNoticeRequestCooldownInSeconds;
		public int GetAllianceNoticePublishingCostInGold() => i_allianceNoticePublishingCostInGold;
		public int GetAllianceNoticeUnpublishCooldownInSeconds() => i_allianceNoticeUnpublishCooldownInSeconds;

		public int GetAirWardenRetargetingDelay()
		{
			return i_airWardenRetargetingDelay;
		}

		public int GetWardenGroupRefreshInterval()
		{
			return i_wardenGroupRefreshInterval;
		}

		public int GetSiegeUnloadMaxTime()
		{
			return i_siegeUnloadMaxTime;
		}

		public int GetAbortAttackAtRangeMultiplier()
		{
			return i_abortAttackAtRangeMultiplier;
		}

		public bool SkipRetargetingIfOldTargetIsValid()
		{
			return b_skipRetargetingIfOldTargetIsValid;
		}

		public bool GetDestroyProjectilesOnStageComplete()
		{
			return b_destroyProjectilesOnStageComplete;
		}

		public int GetAutoRespawnHeroesSeconds()
		{
			return i_autoRespawnHeroesSeconds;
		}

		public bool RemoveInvalidBlockingObstacles()
		{
			return b_removeInvalidBlockingObstacles;
		}

		public int GetMinRangeForAvoidingWallsInAttackPositionSelection()
		{
			return i_minRangeForAvoidingWallsInAttackPositionSelection;
		}

		/// <summary>Switches that the servers can add by name. Without an entry they are off.</summary>
		public bool IsDynamicFeatureFlagOn(string name)
		{
			return m_dynamicFeatureFlags.TryGetValue(name, out bool on) && on;
		}

		public bool IsDynamicFeatureFlagOn(string name, bool defaultValue)
		{
			return m_dynamicFeatureFlags.TryGetValue(name, out bool on) ? on : defaultValue;
		}

		public int GetMaxTownHallLevel()
		{
			return i_maxTownHallLevel;
		}

		public int GetDuelBonusLimitWinsPerDay()
		{
			return i_duelBonusLimitWinsPerDay;
		}

		public int GetDuelLootLimitCooldownInMinutes()
		{
			return i_duelLootLimitCooldownInMinutes;
		}

		public int GetDuelBonusMaxDiamondCostPercent()
		{
			return i_duelBonusMaxDiamondCostPercent;
		}

		public LogicObstacleData GetSpecialObstacleData()
		{
			return m_specialObstacle;
		}

		public void Load(LogicJSONObject jsonObject)
		{
			m_json = jsonObject;

			if (jsonObject != null)
			{
				LogicJSONObject village1Object = jsonObject.GetJSONObject("Village1");
				Debugger.DoAssert(village1Object != null, "pVillage1 = NULL!");

				LogicJSONString specialObstacleObject = village1Object.GetJSONString("SpecialObstacle");

				if (specialObstacleObject != null)
				{
					m_specialObstacle = LogicDataTables.GetObstacleByName(specialObstacleObject.GetStringValue(), null);
				}

				LogicJSONArray legendLeagueTrophyChangeArray = village1Object.GetJSONArray("LegendLeagueTrophyChange");
				Debugger.DoAssert(legendLeagueTrophyChangeArray != null, "LegendLeagueTrophyChange array is null");
				Debugger.DoAssert(legendLeagueTrophyChangeArray.Size() == LogicConfiguration.m_minPercentageForStars.Length,
								  "LegendLeagueTrophyChange array does not contain entries for all possible star counts");

				m_legendLeagueTrophyChangeMin = new LogicArrayList<int>(legendLeagueTrophyChangeArray.Size());
				m_legendLeagueTrophyChangeDPPerTrophy = new LogicArrayList<int>(legendLeagueTrophyChangeArray.Size());

				for (int i = 0; i < legendLeagueTrophyChangeArray.Size(); i++)
				{
					LogicJSONObject obj = legendLeagueTrophyChangeArray.GetJSONObject(i);

					m_legendLeagueTrophyChangeMin.Add(LogicJSONHelper.GetInt(obj, "Min"));
					m_legendLeagueTrophyChangeDPPerTrophy.Add(LogicJSONHelper.GetInt(obj, "DPPerTrophy"));
				}

				// LogicLiveGlobalManager::load (0x1007ff4b4), arrays at +16 and +24.
				LogicJSONArray attacks = village1Object.GetJSONArray("LegendLeagueDailyAttacks");
				Debugger.DoAssert(attacks != null, "LegendLeagueDailyAttakcs array is null");
				m_legendLeagueDailyAttacksTrophies = new LogicArrayList<int>(attacks.Size());
				m_legendLeagueDailyAttacksCount = new LogicArrayList<int>(attacks.Size());
				for (int i = 0; i < attacks.Size(); i++)
				{
					LogicJSONObject row = attacks.GetJSONObject(i);
					if (row?.GetJSONNumber("Trophies") != null && row.GetJSONNumber("Count") != null)
					{
						m_legendLeagueDailyAttacksTrophies.Add(LogicJSONHelper.GetInt(row, "Trophies"));
						m_legendLeagueDailyAttacksCount.Add(LogicJSONHelper.GetInt(row, "Count"));
					}
				}

				int threshold = 1;
				LogicDataTable leagues = LogicDataTables.GetTable(LogicDataType.LEAGUE);
				for (int i = 0; i < leagues.GetItemCount(); i++)
					threshold = System.Math.Max(threshold, LogicDataTables.GetLeagueDataById(i).GetDemoteLimit());

				int limit = 0;
				for (int i = 0; i < m_legendLeagueDailyAttacksCount.Size(); i++)
				{
					int count = m_legendLeagueDailyAttacksCount[i];
					if (m_legendLeagueDailyAttacksTrophies[i] <= threshold)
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

				i_maxTownHallLevel = LogicJSONHelper.GetInt(village2Object, "TownHallMaxLevel", 10, false);

				LogicJSONArray scoreChangeForLosingArray = village2Object.GetJSONArray("ScoreChangeForLosing");
				Debugger.DoAssert(scoreChangeForLosingArray != null, "ScoreChangeForLosing array is null");

				m_milestoneScoreChangeForLosing = new LogicArrayList<int>(scoreChangeForLosingArray.Size());
				m_percentageScoreChangeForLosing = new LogicArrayList<int>(scoreChangeForLosingArray.Size());

				for (int i = 0; i < scoreChangeForLosingArray.Size(); i++)
				{
					LogicJSONObject obj = scoreChangeForLosingArray.GetJSONObject(i);

					if (obj != null)
					{
						LogicJSONNumber milestoneObject = obj.GetJSONNumber("Milestone");
						LogicJSONNumber percentageObject = obj.GetJSONNumber("Percentage");

						if (milestoneObject != null && percentageObject != null)
						{
							m_milestoneScoreChangeForLosing.Add(milestoneObject.GetIntValue());
							m_percentageScoreChangeForLosing.Add(percentageObject.GetIntValue());
						}
					}
				}

				LogicJSONArray strengthRangeForScoreArray = village2Object.GetJSONArray("StrengthRangeForScore");
				Debugger.DoAssert(strengthRangeForScoreArray != null, "StrengthRangeForScore array is null");

				m_milestoneStrengthRangeForScore = new LogicArrayList<int>(strengthRangeForScoreArray.Size());
				m_percentageStrengthRangeForScore = new LogicArrayList<int>(strengthRangeForScoreArray.Size());

				for (int i = 0; i < strengthRangeForScoreArray.Size(); i++)
				{
					LogicJSONObject obj = strengthRangeForScoreArray.GetJSONObject(i);

					if (obj != null)
					{
						LogicJSONNumber milestoneObject = obj.GetJSONNumber("Milestone");
						LogicJSONNumber percentageObject = obj.GetJSONNumber("Percentage");

						if (milestoneObject != null && percentageObject != null)
						{
							m_milestoneStrengthRangeForScore.Add(milestoneObject.GetIntValue());
							m_percentageStrengthRangeForScore.Add(percentageObject.GetIntValue());
						}
					}
				}

				LogicJSONObject killSwitchesObject = jsonObject.GetJSONObject("KillSwitches");
				Debugger.DoAssert(killSwitchesObject != null, "pKillSwitches = NULL!");

				b_battleWaitForProjectileDestruction = LogicJSONHelper.GetBool(killSwitchesObject, "BattleWaitForProjectileDestruction");
				b_battleWaitForDieDamage = LogicJSONHelper.GetBool(killSwitchesObject, "BattleWaitForDieDamage");
				b_enableHardModeForChallenge = killSwitchesObject.GetJSONBoolean("EnableHardModeForChallenge")?.IsTrue() ?? true;
				b_enableHardModeForWar = killSwitchesObject.GetJSONBoolean("EnableHardModeForWar")?.IsTrue() ?? true;
				b_enableArmyLoadouts = LogicJSONHelper.GetBool(killSwitchesObject, "EnableArmyLoadouts");
				b_enableWarSignupChatEntry = killSwitchesObject.GetJSONBoolean("EnableWarSignupChatEntry")?.IsTrue() ?? true;
				i_airWardenRetargetingDelay = LogicJSONHelper.GetInt(killSwitchesObject, "AirWardenRetargetingDelay", 0);
				i_wardenGroupRefreshInterval = LogicJSONHelper.GetInt(killSwitchesObject, "WardenGroupRefreshInterval", 0);
				i_siegeUnloadMaxTime = LogicJSONHelper.GetInt(killSwitchesObject, "SiegeUnloadMaxTime", 1750);
				i_abortAttackAtRangeMultiplier = LogicJSONHelper.GetInt(killSwitchesObject, "AbortAttackAtRangeMultiplier", 150);
				b_skipRetargetingIfOldTargetIsValid = killSwitchesObject.GetJSONBoolean("SkipRetargetingIfOldTargetIsValid")?.IsTrue() ?? true;
				b_destroyProjectilesOnStageComplete = killSwitchesObject.GetJSONBoolean("DestroyProjectilesOnStageComplete")?.IsTrue() ?? true;
				i_autoRespawnHeroesSeconds = LogicJSONHelper.GetInt(killSwitchesObject, "AutoRespawnHeroesSeconds", 0, false);
				b_removeInvalidBlockingObstacles = killSwitchesObject.GetJSONBoolean("RemoveInvalidBlockingObstacles")?.IsTrue() ?? true;
				i_minRangeForAvoidingWallsInAttackPositionSelection =
					LogicJSONHelper.GetInt(killSwitchesObject, "MinRangeForAvoidingWallsInAttackPositionSelection", 0, false);

				LogicJSONArray dynamicFeatureFlagArray = killSwitchesObject.GetJSONArray("DynamicFeatureFlags");

				if (dynamicFeatureFlagArray != null)
				{
					m_dynamicFeatureFlags.Clear();

					for (int i = 0; i < dynamicFeatureFlagArray.Size(); i++)
					{
						LogicJSONObject obj = dynamicFeatureFlagArray.GetJSONObject(i);
						LogicJSONString nameObject = obj?.GetJSONString("FeatureFlagName");
						LogicJSONBoolean onObject = obj?.GetJSONBoolean("FeatureFlagOn");

						if (nameObject != null && onObject != null)
						{
							m_dynamicFeatureFlags[nameObject.GetStringValue()] = onObject.IsTrue();
						}
					}
				}

				LogicJSONObject globalsObject = jsonObject.GetJSONObject("Globals");
				Debugger.DoAssert(globalsObject != null, "pGlobals = NULL!");

				s_giftPackExtension = LogicJSONHelper.GetString(globalsObject, "GiftPackExtension");

				i_duelLootLimitCooldownInMinutes = LogicJSONHelper.GetInt(globalsObject, "DuelLootLimitCooldownInMinutes");
				i_duelBonusLimitWinsPerDay = LogicJSONHelper.GetInt(globalsObject, "DuelBonusLimitWinsPerDay");
				i_duelBonusPercentWin = LogicJSONHelper.GetInt(globalsObject, "DuelBonusPercentWin");
				i_duelBonusPercentLose = LogicJSONHelper.GetInt(globalsObject, "DuelBonusPercentLose");
				i_duelBonusPercentDraw = LogicJSONHelper.GetInt(globalsObject, "DuelBonusPercentDraw");
				i_duelBonusMaxDiamondCostPercent = LogicJSONHelper.GetInt(globalsObject, "DuelBonusMaxDiamondCostPercent");
				i_hvAttackStartOfDayOffset = LogicJSONHelper.GetInt(globalsObject, "HvAttackStartOfDayOffset");
				i_currentSeasonEndTimestamp = LogicJSONHelper.GetInt(globalsObject, "CurrentSeasonEndTimestamp", 0);
				i_allianceNoticeExpireTimeInMinutes = LogicJSONHelper.GetInt(globalsObject, "AllianceNoticeExpireTimeInMinutes");
				i_allianceReservationTimeInSeconds = LogicJSONHelper.GetInt(globalsObject, "AllianceReservationTimeInSeconds");
				i_maxAllianceNoticeResults = LogicJSONHelper.GetInt(globalsObject, "MaxAllianceNoticeResults");
				i_allianceNoticeRequestCooldownInSeconds = LogicJSONHelper.GetInt(globalsObject, "AllianceNoticeRequestCooldownInSeconds");
				i_allianceNoticePublishingCostInGold = LogicJSONHelper.GetInt(globalsObject, "AllianceNoticePublishingCostInGold");
				i_allianceNoticeUnpublishCooldownInSeconds = LogicJSONHelper.GetInt(globalsObject, "AllianceNoticeUnpublishCooldownInSeconds");
			}
			else
			{
				Debugger.Error("pConfiguration = NULL!");
			}
		}

		public int GetDuelBonusPercentWin()
		{
			return i_duelBonusPercentWin;
		}

		/// <returns>-1 for a destruction that does not go with the stars.</returns>
		public int GetLegendLeagueTrophyChange(int stars, int destructionPercentage)
		{
			if ((uint)stars > 3 || destructionPercentage < LogicConfiguration.m_minPercentageForStars[stars] || destructionPercentage > LogicConfiguration.m_maxPercentageForStars[stars])
			{
				return -1;
			}

			int percentage = destructionPercentage - LogicConfiguration.m_minPercentageForStars[stars];
			return m_legendLeagueTrophyChangeMin[stars] + (percentage > 0 ? percentage / m_legendLeagueTrophyChangeDPPerTrophy[stars] : 0);
		}

		public void SetDuelBonusPercentWin(int value)
		{
			i_duelBonusPercentWin = value;
		}

		public int GetDuelBonusPercentLose()
		{
			return i_duelBonusPercentLose;
		}

		public void SetDuelBonusPercentLose(int value)
		{
			i_duelBonusPercentLose = value;
		}

		public int GetDuelBonusPercentDraw()
		{
			return i_duelBonusPercentDraw;
		}

		public void SetDuelBonusPercentDraw(int value)
		{
			i_duelBonusPercentDraw = value;
		}
	}
}