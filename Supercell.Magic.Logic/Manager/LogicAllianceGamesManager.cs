namespace Supercell.Magic.Logic.Manager
{
    using Supercell.Magic.Logic.Avatar;
    using Supercell.Magic.Logic.Calendar;
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.Helper;
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Logic.Util;
    using Supercell.Magic.Titan.Json;
    using Supercell.Magic.Titan.Math;
    using Supercell.Magic.Titan.Util;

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

        private int m_lastSeen;
        internal int m_lastId = -1;
        private int m_lastEnd;
        private int m_personalScore;
        private int m_personalMaxScore;
        private int m_personalReward;
        private int m_allianceScore = -1;
        private int m_cooldown;
        private int m_nextCooldown;
        private int m_lastSeenId = -1;
        private int m_personalRewardThreshold = -1;
        private int m_personalRewardIndex = -1;
        private bool m_personalRewardAlternate;

        // The names are those of the save, but both are true until the player takes the reward.
        private bool m_rewardsClaimed;
        private bool m_personalRewardClaimed;

        private LogicLong m_allianceId;
        private string m_allianceName;

        private readonly LogicArrayList<int> m_thresholds = new LogicArrayList<int>();
        private readonly LogicArrayList<int> m_thresholdAllianceXP = new LogicArrayList<int>();
        private readonly LogicArrayList<int> m_chosenIndices = new LogicArrayList<int>();
        private readonly LogicArrayList<bool> m_chosenAlternates = new LogicArrayList<bool>();
        private readonly LogicArrayList<LogicArrayList<LogicDataSlot>> m_rewards = new LogicArrayList<LogicArrayList<LogicDataSlot>>();

        public LogicAllianceGamesManager(LogicLevel level)
        {
            this.m_level = level;
        }

        private int GetCurrentTime()
        {
            return this.m_level.GetGameMode().GetCurrentTime();
        }

        public LogicCalendarEventAllianceGames GetCurrentAllianceGames()
        {
            return LogicCalendarEventAllianceGames.GetFirstActiveAllianceGamesEvent(this.m_level.GetCalendar());
        }

        public int GetLastSeenGamesId()
        {
            return this.m_lastSeen;
        }

        public void SetLastSeenGamesId(int value)
        {
            this.m_lastSeen = value;
        }

        public LogicArrayList<int> GetRewardThresholdScoreTargets()
        {
            return this.m_thresholds;
        }

        public int GetLastParticipatedGamesId()
        {
            return this.m_lastId;
        }

        public int GetLastParticipatedGamesEndTime()
        {
            return this.m_lastEnd;
        }

        public void SetLastSeenFinishedTaskId(int value)
        {
            this.m_lastSeenId = value;
        }

        public int GetPersonalScore()
        {
            return this.m_personalScore;
        }

        public int GetPersonalMaxScore()
        {
            return this.m_personalMaxScore;
        }

        public LogicLong GetJoinedAllianceId()
        {
            return this.m_allianceId;
        }

        public void SetJoinedAllianceId(LogicLong allianceId)
        {
            this.m_allianceId = allianceId;
        }

        public void SetJoinedAllianceName(string allianceName)
        {
            this.m_allianceName = allianceName;
        }

        /// <summary>The games can change while the player is away: the score limits, the experience of the clan and the time.</summary>
        public void LoadingFinished()
        {
            if (this.m_level.GetState() != 1)
            {
                return;
            }

            LogicCalendarEventAllianceGames calendarEvent = this.GetCurrentAllianceGames();

            if (calendarEvent != null && calendarEvent.GetId() == this.m_lastId)
            {
                this.m_lastEnd = calendarEvent.GetEndTime();
                this.m_personalMaxScore = LogicMath.Max(this.m_personalMaxScore, calendarEvent.GetPointsPerPlayer());
                this.m_personalReward = calendarEvent.GetPersonalRewardPoints();

                if (this.m_thresholdAllianceXP.Size() == calendarEvent.GetNumRewardThresholds())
                {
                    for (int i = 0; i < this.m_thresholdAllianceXP.Size(); i++)
                    {
                        this.m_thresholdAllianceXP[i] = calendarEvent.GetRewardThresholdAllianceXP(i);
                    }
                }

                if (this.m_personalRewardClaimed && this.m_personalScore < this.m_personalReward)
                {
                    this.m_personalRewardClaimed = false;
                }
            }

            LogicGlobals globals = LogicDataTables.GetGlobals();

            if (globals.ClanGamesAutoExpireRewardsOnNewGames() && calendarEvent != null && calendarEvent.GetId() != this.m_lastId ||
                globals.ClanGamesAutoExpireRewardsOnTimeLimit() && this.GetCurrentTime() > this.m_lastEnd + globals.GetClanGamesMaxTimeAfterEventForRewards())
            {
                this.m_rewardsClaimed = false;
                this.m_personalRewardClaimed = false;
            }

            LogicClientAvatar playerAvatar = this.m_level.GetPlayerAvatar();

            if (playerAvatar.GetAllianceGamesTask() != null && playerAvatar.GetAllianceGamesTaskProgress() != null &&
                (calendarEvent == null || playerAvatar.GetAllianceGamesTaskProgress().GetExpirationTime() < calendarEvent.GetStartTime()))
            {
                playerAvatar.SetAllianceGamesTask(null);
            }
        }

        public void StartParticipatingInCurrentGames()
        {
            LogicCalendarEventAllianceGames calendarEvent = this.GetCurrentAllianceGames();

            this.m_lastId = calendarEvent.GetId();
            this.m_lastEnd = calendarEvent.GetEndTime();
            this.m_personalScore = 0;
            this.m_personalMaxScore = calendarEvent.GetPointsPerPlayer();
            this.m_personalReward = calendarEvent.GetPersonalRewardPoints();
            this.m_allianceScore = -1;
            this.m_cooldown = 0;
            this.m_nextCooldown = 0;
            this.m_lastSeenId = -1;
            this.m_allianceId = null;
            this.m_allianceName = null;
            this.m_rewardsClaimed = true;
            this.m_personalRewardClaimed = false;
            this.m_personalRewardThreshold = -1;
            this.m_personalRewardIndex = -1;
            this.m_personalRewardAlternate = false;
            this.m_thresholds.Clear();
            this.m_thresholdAllianceXP.Clear();
            this.m_rewards.Clear();
            this.m_chosenIndices.Clear();
            this.m_chosenAlternates.Clear();

            for (int i = 0; i < calendarEvent.GetNumRewardThresholds(); i++)
            {
                this.m_thresholds.Add(calendarEvent.GetRewardThresholdScore(i));
                this.m_thresholdAllianceXP.Add(calendarEvent.GetRewardThresholdAllianceXP(i));
                this.m_rewards.Add(this.CreatePersonalisedRewards(calendarEvent.GetRewardThresholdOptions(i)));
            }
        }

        /// <summary>
        ///     The three rewards of a threshold that the player can use, the guaranteed ones first. Resources are a percentage of what the storages hold.
        /// </summary>
        private LogicArrayList<LogicDataSlot> CreatePersonalisedRewards(LogicArrayList<LogicWeightedDataSlot> options)
        {
            LogicClientAvatar playerAvatar = this.m_level.GetPlayerAvatar();
            LogicArrayList<LogicDataSlot> rewards = new LogicArrayList<LogicDataSlot>(LogicAllianceGamesManager.OFFERED_REWARD_COUNT);
            LogicArrayList<LogicDataSlot> otherRewards = new LogicArrayList<LogicDataSlot>();

            for (int i = 0; i < options.Size(); i++)
            {
                LogicData data = options[i].GetData();
                int count = options[i].GetCount();

                if (LogicAllianceGamesManager.IsStoredResource(data))
                {
                    int resourceCap = playerAvatar.GetResourceCap((LogicResourceData) data);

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
            LogicClientAvatar playerAvatar = this.m_level.GetPlayerAvatar();
            LogicCalendarEventAllianceGames calendarEvent = this.GetCurrentAllianceGames();

            if (calendarEvent == null)
            {
                return LogicAllianceGamesManager.STATUS_NO_GAMES;
            }

            if (calendarEvent.GetId() == this.m_lastId && this.m_allianceId != null && !LogicLong.Equals(this.m_allianceId, playerAvatar.GetAllianceId()))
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

            return calendarEvent.GetId() == this.m_lastId ? LogicAllianceGamesManager.STATUS_PARTICIPATING : LogicAllianceGamesManager.STATUS_CAN_PARTICIPATE;
        }

        public void AddPersonalScore(int count)
        {
            int previousScore = this.m_personalScore;

            this.m_personalScore = LogicMath.Min(previousScore + count, this.m_personalMaxScore);

            if (this.m_personalScore != previousScore)
            {
                this.m_level.GetActionsTracker().EarnedAllianceGamesPoints(count, this.m_personalScore - previousScore);
                this.CheckPersonalReward();
            }
        }

        public void SetPersonalScore(int score)
        {
            this.m_personalScore = score;
            this.CheckPersonalReward();
        }

        private void CheckPersonalReward()
        {
            if (this.m_personalReward >= 1 && this.m_personalReward <= this.m_personalScore)
            {
                this.m_personalRewardClaimed = true;
            }
        }

        public void SetAllianceScore(int score)
        {
            this.m_allianceScore = score;
        }

        /// <summary>A player who gives up a task waits before the next one, longer each time.</summary>
        public void StartPersonalCooldown()
        {
            LogicGlobals globals = LogicDataTables.GetGlobals();

            this.m_cooldown = this.GetCurrentTime() + 60 * LogicMath.Min(globals.GetClanGamesInitialTrashCooldown() + globals.GetClanGamesTrashCooldownIncrement() * this.m_nextCooldown,
                                                                        globals.GetClanGamesMaxTrashCooldown());
            this.m_nextCooldown += 1;
        }

        public void SkipPersonalCooldown()
        {
            this.m_cooldown = this.GetCurrentTime();
        }

        public int GetGemCostToSkipPersonalCooldown()
        {
            return LogicDataTables.GetGlobals().GetClanGamesTrashCooldownSkipCostPercentage() *
                   LogicGamePlayUtil.GetSpeedUpCost(this.m_cooldown - this.GetCurrentTime(), 0, 0) / 100;
        }

        private int GetNumRewardsClaimable()
        {
            int count = 0;

            for (int i = 0; this.m_personalScore >= 1 && i < this.m_thresholds.Size(); i++)
            {
                if (this.m_allianceScore >= this.m_thresholds[i])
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
            LogicAvatar homeOwnerAvatar = this.m_level.GetHomeOwnerAvatar();
            bool fits = true;

            for (int i = 0; i < indices.Size(); i++)
            {
                if (indices[i] == -1 || alternates[i])
                {
                    continue;
                }

                LogicDataSlot reward = this.m_rewards[i][indices[i]];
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
                    int resourceCap = homeOwnerAvatar.GetResourceCap((LogicResourceData) data);
                    fits &= resourceCap < 0 || rewards[i].GetCount() + homeOwnerAvatar.GetResourceCount((LogicResourceData) data) <= resourceCap;
                }
            }

            return fits;
        }

        // Not in Game.i64: the claim would fail at a wrong choice after it paid the rewards before it, and the player could claim them again.
        private bool AreChoicesOffered(LogicArrayList<int> indices)
        {
            for (int i = 0; i < indices.Size(); i++)
            {
                if (indices[i] < 0 || indices[i] >= this.m_rewards[i].Size())
                {
                    return false;
                }
            }

            return true;
        }

        public bool ClaimRewards(LogicArrayList<int> indices, LogicArrayList<bool> alternates)
        {
            if (!this.m_rewardsClaimed || indices.Size() != this.GetNumRewardsClaimable() || indices.Size() != alternates.Size() ||
                !this.AreChoicesOffered(indices) || !this.CheckRewardsWouldFit(indices, alternates))
            {
                return false;
            }

            for (int i = 0; i < indices.Size(); i++)
            {
                this.ClaimReward(this.m_rewards[i][indices[i]], alternates[i], i);
            }

            this.m_rewardsClaimed = false;
            this.m_chosenIndices.AddAll(indices);
            this.m_chosenAlternates.AddAll(alternates);

            return true;
        }

        private void ClaimReward(LogicDataSlot reward, bool alternate, int threshold)
        {
            if (alternate)
            {
                reward = new LogicDataSlot(LogicDataTables.GetDiamondsData(), reward.GetData() is LogicBoosterData boosterData ? reward.GetCount() * boosterData.GetDiamondValue() : 0);
            }

            LogicClientAvatar homeOwnerAvatar = (LogicClientAvatar) this.m_level.GetHomeOwnerAvatar();

            homeOwnerAvatar.GetChangeListener().AllianceGamesRewardClaimed(this.m_lastId, this.m_allianceId, reward, threshold);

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
            return this.m_personalRewardClaimed;
        }

        /// <summary>A second reward of a threshold, after the rewards of the clan and not the one that was chosen there.</summary>
        public bool CheckCanClaimPersonalReward(int threshold, int index, bool alternate)
        {
            if (this.m_rewardsClaimed || !this.m_personalRewardClaimed || this.GetNumRewardsClaimable() <= threshold || this.m_chosenIndices[threshold] == index)
            {
                return false;
            }

            LogicArrayList<int> indices = new LogicArrayList<int>();
            LogicArrayList<bool> alternates = new LogicArrayList<bool>();

            for (int i = 0; i < this.m_rewards.Size(); i++)
            {
                indices.Add(i == threshold ? index : -1);
                alternates.Add(i == threshold && alternate);
            }

            return this.CheckRewardsWouldFit(indices, alternates);
        }

        public bool ClaimPersonalReward(int threshold, int index, bool alternate)
        {
            if (!this.CheckCanClaimPersonalReward(threshold, index, alternate))
            {
                return false;
            }

            this.ClaimReward(this.m_rewards[threshold][index], alternate, -1);
            this.m_personalRewardClaimed = false;
            this.m_personalRewardThreshold = threshold;
            this.m_personalRewardIndex = index;
            this.m_personalRewardAlternate = alternate;

            return true;
        }

        public bool CanFinaliseAllianceScore()
        {
            return this.m_lastId >= 1 && this.m_allianceScore < 0 && this.m_allianceId != null &&
                   this.GetCurrentTime() > this.m_lastEnd + LogicDataTables.GetGlobals().GetClanGamesDelayAfterEndForScore();
        }

        public void Load(LogicJSONObject jsonObject)
        {
            this.m_lastSeen = LogicJSONHelper.GetInt(jsonObject, "last_seen", -1);
            this.m_lastId = LogicJSONHelper.GetInt(jsonObject, "last_id", -1);
            this.m_lastEnd = LogicJSONHelper.GetInt(jsonObject, "last_end", -1);
            this.m_personalScore = LogicJSONHelper.GetInt(jsonObject, "p_score", 0);
            this.m_personalMaxScore = LogicJSONHelper.GetInt(jsonObject, "p_max", 0);
            this.m_personalReward = LogicJSONHelper.GetInt(jsonObject, "p_reward", 0);
            this.m_allianceScore = LogicJSONHelper.GetInt(jsonObject, "a_score", 0);
            this.m_cooldown = LogicJSONHelper.GetInt(jsonObject, "cooldown", 0);
            this.m_nextCooldown = LogicJSONHelper.GetInt(jsonObject, "n_cooldown", 0);
            this.m_lastSeenId = LogicJSONHelper.GetInt(jsonObject, "last_seen_id", -1);

            if (jsonObject.Get("a_id_hi") != null)
            {
                this.m_allianceId = new LogicLong(LogicJSONHelper.GetInt(jsonObject, "a_id_hi", -1), LogicJSONHelper.GetInt(jsonObject, "a_id_lo", -1));
            }

            this.m_allianceName = jsonObject.GetJSONString("a_name")?.GetStringValue();

            LogicJSONHelper.CopyIntArray(jsonObject.GetJSONArray("thresholds"), this.m_thresholds);
            this.LoadRewards(jsonObject.GetJSONArray("rewards"));
            LogicJSONHelper.CopyIntArray(jsonObject.GetJSONArray("thresholdXP"), this.m_thresholdAllianceXP);
            LogicJSONHelper.CopyIntArray(jsonObject.GetJSONArray("chosen_indices"), this.m_chosenIndices);

            LogicJSONArray rewardIndexArray = jsonObject.GetJSONArray("reward_indices");

            if (rewardIndexArray != null)
            {
                LogicArrayList<int> rewardIndices = new LogicArrayList<int>();
                LogicJSONHelper.CopyIntArray(rewardIndexArray, rewardIndices);
                this.MigrateLegacyRewardsData(rewardIndices);
            }

            LogicJSONHelper.CopyBoolArray(jsonObject.GetJSONArray("chosen_alternates"), this.m_chosenAlternates);

            if (this.m_chosenAlternates.Size() == 0)
            {
                for (int i = 0; i < this.m_chosenIndices.Size(); i++)
                {
                    this.m_chosenAlternates.Add(false);
                }
            }

            this.m_rewardsClaimed = LogicJSONHelper.GetBool(jsonObject, "rewards_claimed");
            this.m_personalRewardClaimed = LogicJSONHelper.GetBool(jsonObject, "personal_reward_claimed");
            this.m_personalRewardThreshold = LogicJSONHelper.GetInt(jsonObject, "personal_reward_threshold", -1);
            this.m_personalRewardIndex = LogicJSONHelper.GetInt(jsonObject, "personal_reward_index", -1);
            this.m_personalRewardAlternate = LogicJSONHelper.GetBool(jsonObject, "personal_reward_alt");
        }

        private void LoadRewards(LogicJSONArray rewardArray)
        {
            for (int i = 0; rewardArray != null && i < rewardArray.Size(); i++)
            {
                LogicArrayList<LogicDataSlot> rewards = new LogicArrayList<LogicDataSlot>();
                LogicDataSlot.ReadFromJSON(rewardArray.GetJSONArray(i), rewards);
                this.m_rewards.Add(rewards);
            }
        }

        /// <summary>
        ///     Homes used to keep all rewards of a threshold with the places of the offered ones. Only the offered ones stay.
        /// </summary>
        private void MigrateLegacyRewardsData(LogicArrayList<int> rewardIndices)
        {
            for (int i = 0; i < this.m_rewards.Size(); i++)
            {
                LogicArrayList<LogicDataSlot> allRewards = this.m_rewards[i];
                LogicArrayList<LogicDataSlot> offeredRewards = new LogicArrayList<LogicDataSlot>(LogicAllianceGamesManager.OFFERED_REWARD_COUNT);

                for (int j = 0; j < LogicAllianceGamesManager.OFFERED_REWARD_COUNT; j++)
                {
                    offeredRewards.Add(allRewards[rewardIndices[LogicAllianceGamesManager.OFFERED_REWARD_COUNT * i + j]]);
                }

                this.m_rewards[i] = offeredRewards;
            }
        }

        public LogicJSONObject Save()
        {
            LogicJSONObject jsonObject = new LogicJSONObject();

            jsonObject.Put("last_seen", new LogicJSONNumber(this.m_lastSeen));
            jsonObject.Put("last_id", new LogicJSONNumber(this.m_lastId));
            jsonObject.Put("last_end", new LogicJSONNumber(this.m_lastEnd));
            jsonObject.Put("p_score", new LogicJSONNumber(this.m_personalScore));
            jsonObject.Put("p_max", new LogicJSONNumber(this.m_personalMaxScore));
            jsonObject.Put("p_reward", new LogicJSONNumber(this.m_personalReward));
            jsonObject.Put("a_score", new LogicJSONNumber(this.m_allianceScore));
            jsonObject.Put("cooldown", new LogicJSONNumber(this.m_cooldown));
            jsonObject.Put("n_cooldown", new LogicJSONNumber(this.m_nextCooldown));
            jsonObject.Put("last_seen_id", new LogicJSONNumber(this.m_lastSeenId));

            if (this.m_allianceId != null)
            {
                jsonObject.Put("a_id_hi", new LogicJSONNumber(this.m_allianceId.GetHigherInt()));
                jsonObject.Put("a_id_lo", new LogicJSONNumber(this.m_allianceId.GetLowerInt()));
            }

            if (this.m_allianceName != null)
            {
                jsonObject.Put("a_name", new LogicJSONString(this.m_allianceName));
            }

            LogicJSONArray rewardArray = new LogicJSONArray(this.m_rewards.Size());

            for (int i = 0; i < this.m_rewards.Size(); i++)
            {
                rewardArray.Add(LogicDataSlot.WriteToJSON(this.m_rewards[i], false));
            }

            jsonObject.Put("thresholds", LogicJSONHelper.CreateJSONArray(this.m_thresholds));
            jsonObject.Put("rewards", rewardArray);
            jsonObject.Put("thresholdXP", LogicJSONHelper.CreateJSONArray(this.m_thresholdAllianceXP));
            jsonObject.Put("chosen_indices", LogicJSONHelper.CreateJSONArray(this.m_chosenIndices));
            jsonObject.Put("chosen_alternates", LogicJSONHelper.CreateJSONArray(this.m_chosenAlternates));
            jsonObject.Put("rewards_claimed", new LogicJSONBoolean(this.m_rewardsClaimed));
            jsonObject.Put("personal_reward_claimed", new LogicJSONBoolean(this.m_personalRewardClaimed));
            jsonObject.Put("personal_reward_threshold", new LogicJSONNumber(this.m_personalRewardThreshold));
            jsonObject.Put("personal_reward_index", new LogicJSONNumber(this.m_personalRewardIndex));
            jsonObject.Put("personal_reward_alt", new LogicJSONBoolean(this.m_personalRewardAlternate));

            return jsonObject;
        }
    }
}
