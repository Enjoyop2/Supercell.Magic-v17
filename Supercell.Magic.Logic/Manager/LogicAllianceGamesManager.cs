using Supercell.Magic.Logic.Avatar;
using Supercell.Magic.Logic.Calendar;
using Supercell.Magic.Logic.Data;
using Supercell.Magic.Logic.Helper;
using Supercell.Magic.Logic.Level;
using Supercell.Magic.Logic.Util;
using Supercell.Magic.Titan.Json;
using Supercell.Magic.Titan.Math;
using Supercell.Magic.Titan.Util;

namespace Supercell.Magic.Logic.Manager
{
	/// <summary>v17.360.13 LogicAllianceGamesManager: the clan games score of the player and the rewards to choose from.</summary>
	public class LogicAllianceGamesManager
	{
		public const int STATUS_PARTICIPATING = 0;
		public const int STATUS_CAN_PARTICIPATE = 1;
		public const int STATUS_TOWN_HALL_TOO_LOW = 2;
		public const int STATUS_NO_ALLIANCE = 3;
		public const int STATUS_OTHER_ALLIANCE = 4;
		public const int STATUS_NO_GAMES = 5;

		private const int OFFERED_REWARD_COUNT = 3;
		private const int FREE_DIAMOND_REASON = 9;

		private readonly LogicLevel m_level;

		private int i_lastSeen;
		internal int m_lastId = -1;
		private int i_lastEnd;
		private int i_personalScore;
		private int i_personalMaxScore;
		private int i_personalReward;
		private int m_allianceScore = -1;
		private int i_cooldown;
		private int i_nextCooldown;
		private int m_lastSeenId = -1;
		private int m_personalRewardThreshold = -1;
		private int m_personalRewardIndex = -1;
		private bool b_personalRewardAlternate;

		// The names are those of the save, but both are true until the player takes the reward.
		private bool b_rewardsClaimed;
		private bool b_personalRewardClaimed;

		private LogicLong m_allianceId;
		private string s_allianceName;

		private readonly LogicArrayList<int> m_thresholds = new LogicArrayList<int>();
		private readonly LogicArrayList<int> m_thresholdAllianceXP = new LogicArrayList<int>();
		private readonly LogicArrayList<int> m_chosenIndices = new LogicArrayList<int>();
		private readonly LogicArrayList<bool> m_chosenAlternates = new LogicArrayList<bool>();
		private readonly LogicArrayList<LogicArrayList<LogicDataSlot>> m_rewards = new LogicArrayList<LogicArrayList<LogicDataSlot>>();

		public LogicAllianceGamesManager(LogicLevel level)
		{
			m_level = level;
		}

		private int GetCurrentTime()
		{
			return m_level.GetGameMode().GetCurrentTime();
		}

		public LogicCalendarEventAllianceGames GetCurrentAllianceGames()
		{
			return LogicCalendarEventAllianceGames.GetFirstActiveAllianceGamesEvent(m_level.GetCalendar());
		}

		public int GetLastSeenGamesId()
		{
			return i_lastSeen;
		}

		public void SetLastSeenGamesId(int value)
		{
			i_lastSeen = value;
		}

		public LogicArrayList<int> GetRewardThresholdScoreTargets()
		{
			return m_thresholds;
		}

		public int GetLastParticipatedGamesId()
		{
			return m_lastId;
		}

		public int GetLastParticipatedGamesEndTime()
		{
			return i_lastEnd;
		}

		public void SetLastSeenFinishedTaskId(int value)
		{
			m_lastSeenId = value;
		}

		public int GetPersonalScore()
		{
			return i_personalScore;
		}

		public int GetPersonalMaxScore()
		{
			return i_personalMaxScore;
		}

		public LogicLong GetJoinedAllianceId()
		{
			return m_allianceId;
		}

		public void SetJoinedAllianceId(LogicLong allianceId)
		{
			m_allianceId = allianceId;
		}

		public void SetJoinedAllianceName(string allianceName)
		{
			s_allianceName = allianceName;
		}

		/// <summary>The games can change while the player is away: the score limits, the experience of the clan and the time.</summary>
		public void LoadingFinished()
		{
			if (m_level.GetState() != 1)
			{
				return;
			}

			LogicCalendarEventAllianceGames calendarEvent = GetCurrentAllianceGames();

			if (calendarEvent != null && calendarEvent.GetId() == m_lastId)
			{
				i_lastEnd = calendarEvent.GetEndTime();
				i_personalMaxScore = LogicMath.Max(i_personalMaxScore, calendarEvent.GetPointsPerPlayer());
				i_personalReward = calendarEvent.GetPersonalRewardPoints();

				if (m_thresholdAllianceXP.Size() == calendarEvent.GetNumRewardThresholds())
				{
					for (int i = 0; i < m_thresholdAllianceXP.Size(); i++)
					{
						m_thresholdAllianceXP[i] = calendarEvent.GetRewardThresholdAllianceXP(i);
					}
				}

				if (b_personalRewardClaimed && i_personalScore < i_personalReward)
				{
					b_personalRewardClaimed = false;
				}
			}

			LogicGlobals globals = LogicDataTables.GetGlobals();

			if (globals.ClanGamesAutoExpireRewardsOnNewGames() && calendarEvent != null && calendarEvent.GetId() != m_lastId ||
				globals.ClanGamesAutoExpireRewardsOnTimeLimit() && GetCurrentTime() > i_lastEnd + globals.GetClanGamesMaxTimeAfterEventForRewards())
			{
				b_rewardsClaimed = false;
				b_personalRewardClaimed = false;
			}

			LogicClientAvatar playerAvatar = m_level.GetPlayerAvatar();

			if (playerAvatar.GetAllianceGamesTask() != null && playerAvatar.GetAllianceGamesTaskProgress() != null &&
				(calendarEvent == null || playerAvatar.GetAllianceGamesTaskProgress().GetExpirationTime() < calendarEvent.GetStartTime()))
			{
				playerAvatar.SetAllianceGamesTask(null);
			}
		}

		public void StartParticipatingInCurrentGames()
		{
			LogicCalendarEventAllianceGames calendarEvent = GetCurrentAllianceGames();

			m_lastId = calendarEvent.GetId();
			i_lastEnd = calendarEvent.GetEndTime();
			i_personalScore = 0;
			i_personalMaxScore = calendarEvent.GetPointsPerPlayer();
			i_personalReward = calendarEvent.GetPersonalRewardPoints();
			m_allianceScore = -1;
			i_cooldown = 0;
			i_nextCooldown = 0;
			m_lastSeenId = -1;
			m_allianceId = null;
			s_allianceName = null;
			b_rewardsClaimed = true;
			b_personalRewardClaimed = false;
			m_personalRewardThreshold = -1;
			m_personalRewardIndex = -1;
			b_personalRewardAlternate = false;
			m_thresholds.Clear();
			m_thresholdAllianceXP.Clear();
			m_rewards.Clear();
			m_chosenIndices.Clear();
			m_chosenAlternates.Clear();

			for (int i = 0; i < calendarEvent.GetNumRewardThresholds(); i++)
			{
				m_thresholds.Add(calendarEvent.GetRewardThresholdScore(i));
				m_thresholdAllianceXP.Add(calendarEvent.GetRewardThresholdAllianceXP(i));
				m_rewards.Add(CreatePersonalisedRewards(calendarEvent.GetRewardThresholdOptions(i)));
			}
		}

		/// <summary>
		///     The three rewards of a threshold that the player can use, the guaranteed ones first. Resources are a percentage of what the storages hold.
		/// </summary>
		private LogicArrayList<LogicDataSlot> CreatePersonalisedRewards(LogicArrayList<LogicWeightedDataSlot> options)
		{
			LogicClientAvatar playerAvatar = m_level.GetPlayerAvatar();
			LogicArrayList<LogicDataSlot> rewards = new LogicArrayList<LogicDataSlot>(LogicAllianceGamesManager.OFFERED_REWARD_COUNT);
			LogicArrayList<LogicDataSlot> otherRewards = new LogicArrayList<LogicDataSlot>();

			for (int i = 0; i < options.Size(); i++)
			{
				LogicData data = options[i].GetData();
				int count = options[i].GetCount();

				if (LogicAllianceGamesManager.IsStoredResource(data))
				{
					int resourceCap = playerAvatar.GetResourceCap((LogicResourceData)data);

					if (resourceCap < 1)
					{
						continue;
					}

					count = LogicMath.Min(resourceCap * count / 100, resourceCap);
				}

				(options[i].GetWeight() < 0 ? rewards : otherRewards).Add(new LogicDataSlot(data, count));
			}

			for (int i = 0; i < otherRewards.Size() && rewards.Size() < LogicAllianceGamesManager.OFFERED_REWARD_COUNT; i++)
			{
				rewards.Add(otherRewards[i]);
			}

			return rewards;
		}

		private static bool IsStoredResource(LogicData data)
		{
			return data.GetDataType() == LogicDataType.RESOURCE && data != LogicDataTables.GetDiamondsData() && data != LogicDataTables.GetMedalsData();
		}

		public int GetParticipationStatus()
		{
			LogicClientAvatar playerAvatar = m_level.GetPlayerAvatar();
			LogicCalendarEventAllianceGames calendarEvent = GetCurrentAllianceGames();

			if (calendarEvent == null)
			{
				return LogicAllianceGamesManager.STATUS_NO_GAMES;
			}

			if (calendarEvent.GetId() == m_lastId && m_allianceId != null && !LogicLong.Equals(m_allianceId, playerAvatar.GetAllianceId()))
			{
				return LogicAllianceGamesManager.STATUS_OTHER_ALLIANCE;
			}

			if (playerAvatar.GetTownHallLevel() < LogicDataTables.GetGlobals().GetClanGamesMinTownHall())
			{
				return LogicAllianceGamesManager.STATUS_TOWN_HALL_TOO_LOW;
			}

			if (!playerAvatar.IsInAlliance())
			{
				return LogicAllianceGamesManager.STATUS_NO_ALLIANCE;
			}

			return calendarEvent.GetId() == m_lastId ? LogicAllianceGamesManager.STATUS_PARTICIPATING : LogicAllianceGamesManager.STATUS_CAN_PARTICIPATE;
		}

		public void AddPersonalScore(int count)
		{
			int previousScore = i_personalScore;

			i_personalScore = LogicMath.Min(previousScore + count, i_personalMaxScore);

			if (i_personalScore != previousScore)
			{
				m_level.GetActionsTracker().EarnedAllianceGamesPoints(count, i_personalScore - previousScore);
				CheckPersonalReward();
			}
		}

		public void SetPersonalScore(int score)
		{
			i_personalScore = score;
			CheckPersonalReward();
		}

		private void CheckPersonalReward()
		{
			if (i_personalReward >= 1 && i_personalReward <= i_personalScore)
			{
				b_personalRewardClaimed = true;
			}
		}

		public void SetAllianceScore(int score)
		{
			m_allianceScore = score;
		}

		/// <summary>A player who gives up a task waits before the next one, longer each time.</summary>
		public void StartPersonalCooldown()
		{
			LogicGlobals globals = LogicDataTables.GetGlobals();

			i_cooldown = GetCurrentTime() + 60 * LogicMath.Min(globals.GetClanGamesInitialTrashCooldown() + globals.GetClanGamesTrashCooldownIncrement() * i_nextCooldown,
																		globals.GetClanGamesMaxTrashCooldown());
			i_nextCooldown += 1;
		}

		public void SkipPersonalCooldown()
		{
			i_cooldown = GetCurrentTime();
		}

		public int GetGemCostToSkipPersonalCooldown()
		{
			return LogicDataTables.GetGlobals().GetClanGamesTrashCooldownSkipCostPercentage() *
				   LogicGamePlayUtil.GetSpeedUpCost(i_cooldown - GetCurrentTime(), 0, 0) / 100;
		}

		private int GetNumRewardsClaimable()
		{
			int count = 0;

			for (int i = 0; i_personalScore >= 1 && i < m_thresholds.Size(); i++)
			{
				if (m_allianceScore >= m_thresholds[i])
				{
					count += 1;
				}
			}

			return count;
		}

		/// <param name="indices">The place of the chosen reward of each threshold, or -1 for none.</param>
		/// <param name="alternates">Whether the player takes gems for it, which always fit.</param>
		private bool CheckRewardsWouldFit(LogicArrayList<int> indices, LogicArrayList<bool> alternates)
		{
			LogicArrayList<LogicDataSlot> rewards = new LogicArrayList<LogicDataSlot>();
			LogicAvatar homeOwnerAvatar = m_level.GetHomeOwnerAvatar();
			bool fits = true;

			for (int i = 0; i < indices.Size(); i++)
			{
				if (indices[i] == -1 || alternates[i])
				{
					continue;
				}

				LogicDataSlot reward = m_rewards[i][indices[i]];
				int index = 0;

				while (index < rewards.Size() && rewards[index].GetData() != reward.GetData())
				{
					index += 1;
				}

				if (index == rewards.Size())
				{
					rewards.Add(new LogicDataSlot(reward.GetData(), 0));
				}

				rewards[index].SetCount(rewards[index].GetCount() + reward.GetCount());
			}

			for (int i = 0; i < rewards.Size(); i++)
			{
				LogicData data = rewards[i].GetData();

				if (data is LogicBoosterData boosterData)
				{
					fits &= boosterData.GetMaxItems() < 0 || rewards[i].GetCount() + homeOwnerAvatar.GetBoosterCount(boosterData) <= boosterData.GetMaxItems();
				}
				else if (LogicAllianceGamesManager.IsStoredResource(data))
				{
					int resourceCap = homeOwnerAvatar.GetResourceCap((LogicResourceData)data);
					fits &= resourceCap < 0 || rewards[i].GetCount() + homeOwnerAvatar.GetResourceCount((LogicResourceData)data) <= resourceCap;
				}
			}

			return fits;
		}

		// Not in Game.i64: the claim would fail at a wrong choice after it paid the rewards before it, and the player could claim them again.
		private bool AreChoicesOffered(LogicArrayList<int> indices)
		{
			for (int i = 0; i < indices.Size(); i++)
			{
				if (indices[i] < 0 || indices[i] >= m_rewards[i].Size())
				{
					return false;
				}
			}

			return true;
		}

		public bool ClaimRewards(LogicArrayList<int> indices, LogicArrayList<bool> alternates)
		{
			if (!b_rewardsClaimed || indices.Size() != GetNumRewardsClaimable() || indices.Size() != alternates.Size() ||
				!AreChoicesOffered(indices) || !CheckRewardsWouldFit(indices, alternates))
			{
				return false;
			}

			for (int i = 0; i < indices.Size(); i++)
			{
				ClaimReward(m_rewards[i][indices[i]], alternates[i], i);
			}

			b_rewardsClaimed = false;
			m_chosenIndices.AddAll(indices);
			m_chosenAlternates.AddAll(alternates);

			return true;
		}

		private void ClaimReward(LogicDataSlot reward, bool alternate, int threshold)
		{
			if (alternate)
			{
				reward = new LogicDataSlot(LogicDataTables.GetDiamondsData(), reward.GetData() is LogicBoosterData boosterData ? reward.GetCount() * boosterData.GetDiamondValue() : 0);
			}

			LogicClientAvatar homeOwnerAvatar = (LogicClientAvatar)m_level.GetHomeOwnerAvatar();

			homeOwnerAvatar.GetChangeListener().AllianceGamesRewardClaimed(m_lastId, m_allianceId, reward, threshold);

			if (reward.GetData() == LogicDataTables.GetDiamondsData())
			{
				homeOwnerAvatar.AddFreeDiamonds(reward.GetCount(), LogicAllianceGamesManager.FREE_DIAMOND_REASON);
			}
			else
			{
				homeOwnerAvatar.CommodityCountChangeHelper(0, reward.GetData(), reward.GetCount());
			}
		}

		public bool HasEarnedPersonalReward()
		{
			return b_personalRewardClaimed;
		}

		/// <summary>A second reward of a threshold, after the rewards of the clan and not the one that was chosen there.</summary>
		public bool CheckCanClaimPersonalReward(int threshold, int index, bool alternate)
		{
			if (b_rewardsClaimed || !b_personalRewardClaimed || GetNumRewardsClaimable() <= threshold || m_chosenIndices[threshold] == index)
			{
				return false;
			}

			LogicArrayList<int> indices = new LogicArrayList<int>();
			LogicArrayList<bool> alternates = new LogicArrayList<bool>();

			for (int i = 0; i < m_rewards.Size(); i++)
			{
				indices.Add(i == threshold ? index : -1);
				alternates.Add(i == threshold && alternate);
			}

			return CheckRewardsWouldFit(indices, alternates);
		}

		public bool ClaimPersonalReward(int threshold, int index, bool alternate)
		{
			if (!CheckCanClaimPersonalReward(threshold, index, alternate))
			{
				return false;
			}

			ClaimReward(m_rewards[threshold][index], alternate, -1);
			b_personalRewardClaimed = false;
			m_personalRewardThreshold = threshold;
			m_personalRewardIndex = index;
			b_personalRewardAlternate = alternate;

			return true;
		}

		public bool CanFinaliseAllianceScore()
		{
			return m_lastId >= 1 && m_allianceScore < 0 && m_allianceId != null &&
				   GetCurrentTime() > i_lastEnd + LogicDataTables.GetGlobals().GetClanGamesDelayAfterEndForScore();
		}

		public void Load(LogicJSONObject jsonObject)
		{
			i_lastSeen = LogicJSONHelper.GetInt(jsonObject, "last_seen", -1);
			m_lastId = LogicJSONHelper.GetInt(jsonObject, "last_id", -1);
			i_lastEnd = LogicJSONHelper.GetInt(jsonObject, "last_end", -1);
			i_personalScore = LogicJSONHelper.GetInt(jsonObject, "p_score", 0);
			i_personalMaxScore = LogicJSONHelper.GetInt(jsonObject, "p_max", 0);
			i_personalReward = LogicJSONHelper.GetInt(jsonObject, "p_reward", 0);
			m_allianceScore = LogicJSONHelper.GetInt(jsonObject, "a_score", 0);
			i_cooldown = LogicJSONHelper.GetInt(jsonObject, "cooldown", 0);
			i_nextCooldown = LogicJSONHelper.GetInt(jsonObject, "n_cooldown", 0);
			m_lastSeenId = LogicJSONHelper.GetInt(jsonObject, "last_seen_id", -1);

			if (jsonObject.Get("a_id_hi") != null)
			{
				m_allianceId = new LogicLong(LogicJSONHelper.GetInt(jsonObject, "a_id_hi", -1), LogicJSONHelper.GetInt(jsonObject, "a_id_lo", -1));
			}

			s_allianceName = jsonObject.GetJSONString("a_name")?.GetStringValue();

			LogicJSONHelper.CopyIntArray(jsonObject.GetJSONArray("thresholds"), m_thresholds);
			LoadRewards(jsonObject.GetJSONArray("rewards"));
			LogicJSONHelper.CopyIntArray(jsonObject.GetJSONArray("thresholdXP"), m_thresholdAllianceXP);
			LogicJSONHelper.CopyIntArray(jsonObject.GetJSONArray("chosen_indices"), m_chosenIndices);

			LogicJSONArray rewardIndexArray = jsonObject.GetJSONArray("reward_indices");

			if (rewardIndexArray != null)
			{
				LogicArrayList<int> rewardIndices = new LogicArrayList<int>();
				LogicJSONHelper.CopyIntArray(rewardIndexArray, rewardIndices);
				MigrateLegacyRewardsData(rewardIndices);
			}

			LogicJSONHelper.CopyBoolArray(jsonObject.GetJSONArray("chosen_alternates"), m_chosenAlternates);

			if (m_chosenAlternates.Size() == 0)
			{
				for (int i = 0; i < m_chosenIndices.Size(); i++)
				{
					m_chosenAlternates.Add(false);
				}
			}

			b_rewardsClaimed = LogicJSONHelper.GetBool(jsonObject, "rewards_claimed");
			b_personalRewardClaimed = LogicJSONHelper.GetBool(jsonObject, "personal_reward_claimed");
			m_personalRewardThreshold = LogicJSONHelper.GetInt(jsonObject, "personal_reward_threshold", -1);
			m_personalRewardIndex = LogicJSONHelper.GetInt(jsonObject, "personal_reward_index", -1);
			b_personalRewardAlternate = LogicJSONHelper.GetBool(jsonObject, "personal_reward_alt");
		}

		private void LoadRewards(LogicJSONArray rewardArray)
		{
			for (int i = 0; rewardArray != null && i < rewardArray.Size(); i++)
			{
				LogicArrayList<LogicDataSlot> rewards = new LogicArrayList<LogicDataSlot>();
				LogicDataSlot.ReadFromJSON(rewardArray.GetJSONArray(i), rewards);
				m_rewards.Add(rewards);
			}
		}

		/// <summary>
		///     Homes used to keep all rewards of a threshold with the places of the offered ones. Only the offered ones stay.
		/// </summary>
		private void MigrateLegacyRewardsData(LogicArrayList<int> rewardIndices)
		{
			for (int i = 0; i < m_rewards.Size(); i++)
			{
				LogicArrayList<LogicDataSlot> allRewards = m_rewards[i];
				LogicArrayList<LogicDataSlot> offeredRewards = new LogicArrayList<LogicDataSlot>(LogicAllianceGamesManager.OFFERED_REWARD_COUNT);

				for (int j = 0; j < LogicAllianceGamesManager.OFFERED_REWARD_COUNT; j++)
				{
					offeredRewards.Add(allRewards[rewardIndices[LogicAllianceGamesManager.OFFERED_REWARD_COUNT * i + j]]);
				}

				m_rewards[i] = offeredRewards;
			}
		}

		public LogicJSONObject Save()
		{
			LogicJSONObject jsonObject = new LogicJSONObject();

			jsonObject.Put("last_seen", new LogicJSONNumber(i_lastSeen));
			jsonObject.Put("last_id", new LogicJSONNumber(m_lastId));
			jsonObject.Put("last_end", new LogicJSONNumber(i_lastEnd));
			jsonObject.Put("p_score", new LogicJSONNumber(i_personalScore));
			jsonObject.Put("p_max", new LogicJSONNumber(i_personalMaxScore));
			jsonObject.Put("p_reward", new LogicJSONNumber(i_personalReward));
			jsonObject.Put("a_score", new LogicJSONNumber(m_allianceScore));
			jsonObject.Put("cooldown", new LogicJSONNumber(i_cooldown));
			jsonObject.Put("n_cooldown", new LogicJSONNumber(i_nextCooldown));
			jsonObject.Put("last_seen_id", new LogicJSONNumber(m_lastSeenId));

			if (m_allianceId != null)
			{
				jsonObject.Put("a_id_hi", new LogicJSONNumber(m_allianceId.GetHigherInt()));
				jsonObject.Put("a_id_lo", new LogicJSONNumber(m_allianceId.GetLowerInt()));
			}

			if (s_allianceName != null)
			{
				jsonObject.Put("a_name", new LogicJSONString(s_allianceName));
			}

			LogicJSONArray rewardArray = new LogicJSONArray(m_rewards.Size());

			for (int i = 0; i < m_rewards.Size(); i++)
			{
				rewardArray.Add(LogicDataSlot.WriteToJSON(m_rewards[i], false));
			}

			jsonObject.Put("thresholds", LogicJSONHelper.CreateJSONArray(m_thresholds));
			jsonObject.Put("rewards", rewardArray);
			jsonObject.Put("thresholdXP", LogicJSONHelper.CreateJSONArray(m_thresholdAllianceXP));
			jsonObject.Put("chosen_indices", LogicJSONHelper.CreateJSONArray(m_chosenIndices));
			jsonObject.Put("chosen_alternates", LogicJSONHelper.CreateJSONArray(m_chosenAlternates));
			jsonObject.Put("rewards_claimed", new LogicJSONBoolean(b_rewardsClaimed));
			jsonObject.Put("personal_reward_claimed", new LogicJSONBoolean(b_personalRewardClaimed));
			jsonObject.Put("personal_reward_threshold", new LogicJSONNumber(m_personalRewardThreshold));
			jsonObject.Put("personal_reward_index", new LogicJSONNumber(m_personalRewardIndex));
			jsonObject.Put("personal_reward_alt", new LogicJSONBoolean(b_personalRewardAlternate));

			return jsonObject;
		}
	}
}