namespace Supercell.Magic.Logic.Avatar
{
    using Supercell.Magic.Logic.Battle;
    using Supercell.Magic.Logic.Calendar;
    using Supercell.Magic.Logic.Command;
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.Helper;
    using Supercell.Magic.Logic.Manager;
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Logic.Message.Avatar.Stream;
    using Supercell.Magic.Logic.Time;
    using Supercell.Magic.Logic.Util;
    using Supercell.Magic.Titan.DataStream;
    using Supercell.Magic.Titan.Debug;
    using Supercell.Magic.Titan.Json;
    using Supercell.Magic.Titan.Math;
    using Supercell.Magic.Titan.Util;

    public sealed class LogicClientAvatar : LogicAvatar
    {
        private static readonly string[] UPGRADE_KEYS = { "unit_upgrades", "spell_upgrades", "hero_upgrade", "sieges_upgrades", "pet_upgrades" };

        private const int FLAG_STAR_BONUS_MIGRATED = 2048;

        private LogicLong m_avatarId;
        private LogicLong m_currentHomeId;
        private LogicLong m_allianceId;
        private LogicLong m_challengeId;
        private LogicLong m_newWarLootDate;

        private int m_allianceUnitTroopVisitCapacity;
        private int m_allianceUnitSpellVisitCapacity;
        private int m_allianceUnitSiegeMachineVisitCapacity;
        private int m_allianceBadgeInfo;
        private LogicLong m_leagueGroupId;
        private long m_debugLeagueGroupId;
        private long m_debugLeagueSeasonId;
        private long m_debugLeaguePreviousSeasonId;
        private long m_debugLeagueSignUp;
        private int m_leagueType;
        private int m_redPackageState;

        private bool m_nameSetByUser;
        private bool m_allianceChatFilterEnabled;

        private LogicAvatarAllianceRole m_allianceRole;
        private int m_allianceExpLevel;
        private int m_prestigeScore;
        private int m_duelPrestigeScore;
        private int m_expLevel;
        private int m_expPoints;
        private int m_diamonds;
        private int m_freeDiamonds;
        private int m_cumulativePurchasedDiamonds;
        private int m_score;
        private int m_duelScore;
        private int m_personalWarPreference;
        private int m_attackRating;
        private int m_attackKFactor;
        private int m_attackWinCount;
        private int m_attackLoseCount;
        private int m_defenseWinCount;
        private int m_defenseLoseCount;
        private int m_bestHvAttackStars;
        private int m_bestHvAttackDestructionPercentage;
        private int m_nameChangeState;
        private int m_currentAttackCountSinceShield;
        private int m_currentDefenseCountSinceShield;
        private int m_duelWinCount;
        private int m_duelLoseCount;
        private int m_duelDrawCount;
        private int m_challengeState;
        private int m_matchmakingType;

        private string m_facebookId;
        private string m_allianceName;
        private string m_name;

        private int m_builderBaseAttackCount;
        private int m_builderBaseDefenseCount;
        private int m_newWarLootGold;
        private int m_newWarLootElixir;
        private int m_newWarLootDarkElixir;
        private int m_newWarLootCommonOre;
        private int m_newWarLootRareOre;
        private int m_newWarLootEpicOre;
        private int m_newArrangedWarType;
        private int m_estimatedBirthDate;
        private int m_availableInRecruitRecommenderEndTime;
        private int m_openIdType;
        private int m_totalSpend;
        private int m_totalSpendScid;
        private int m_appStore;
        private int m_capitalReputation;
        private int m_capitalReputationLevel;
        private int m_capitalResources;
        private int m_lockedEventId;
        private bool m_restricted;
        private bool m_availableForRecruitment;
        private bool m_leased;
        private bool m_isEventBonusUnitsAdded;
        private bool m_showOnlyRelevantTroopRequests;
        private bool m_randomSkinsModeEnabled;
        private bool m_showLastRaidSeasonResultsScreen;
        private string m_createCountry;
        private string m_pricingCountry;
        private string m_openId;
        private LogicLong m_accountId;
        private LogicLong m_lockedAllianceId;
        private LogicLong m_previousGroupId;
        private bool m_starBonusStackedByBeingAway;
        private int m_leagueTier;
        private int m_leagueChangeReason;
        private long m_leagueSeasonId;
        private long m_leaguePreviousSeasonId;
        private long m_previousLegendPrestigeSeasonId;
        private long m_leagueSignUp;
        private long m_lastLegendKickTime;
        private int m_bestLeagueTier;
        private int m_bestLeagueRank;
        private long m_bestLeagueTime;
        private int m_bestReachedLeagueTier;
        private int m_legacyBestAvatarTournamentRank;
        private int m_legacyBestAvatarTournamentScore;
        private int m_legacyBestAvatarTournamentPrestige;
        private int m_legacyBestAvatarTournamentMonth;
        private int m_legacyBestAvatarTournamentYear;
        private bool m_autoGroupOptOut;
        private long m_bestHvAttackTimestamp;
        private LogicArrayList<LogicData> m_playerTags;
        private LogicAvatarTournamentStats m_avatarTournamentStats;
        private LogicAvatarTournamentStats m_avatarDuelTournamentStats;
        private LogicAvatarPrivacyPreferences m_privacyPreferences;
        private LogicAvatarPushNotificationSettings m_pushNotificationSettings;
        private LogicBanInfoContainer m_banInformation;
        private LogicBattlePassSeason m_reengagementChallengesSeason;
        private LogicTask m_allianceGamesTask;
        private LogicVariableTimer m_maxArmyTimer;
        private LogicVariableTimer m_heroPotionTimer;
        private LogicVariableTimer m_starBonusMultiplierTimer;
        private LogicTaskProgress m_allianceGamesTaskProgress;
        private LogicPendingHeroProgressionAttack m_pendingHeroProgressionAttack;
        private readonly LogicArrayList<LogicExpendableItem> m_expendableItems = new();
        private readonly LogicArrayList<LogicPendingExpendableConsumption> m_pendingExpendableConsumptions = new();

        public LogicClientAvatar()
        {
            this.m_expLevel = 1;
            this.m_lockedEventId = -1;
            this.m_capitalReputationLevel = 1;
            this.m_availableForRecruitment = true;
            this.m_showOnlyRelevantTroopRequests = true;
            this.m_pricingCountry = string.Empty;
            this.m_allianceBadgeInfo = -1;
            this.m_nameChangeState = -1;
            this.m_allianceExpLevel = 1;

            this.InitBase();
        }

        public override void Destruct()
        {
            base.Destruct();

            this.m_avatarId = null;
            this.m_currentHomeId = null;
            this.m_leagueGroupId = null;
            this.m_allianceId = null;
            this.m_previousGroupId = null;
            this.m_pendingHeroProgressionAttack = null;
            this.m_expendableItems.Clear();
            this.m_pendingExpendableConsumptions.Clear();
            this.m_allianceName = null;
            this.m_facebookId = null;
            this.m_name = null;
        }

        public override void InitBase()
        {
            base.InitBase();

            this.m_name = string.Empty;

            this.m_avatarId = new LogicLong();
            this.m_currentHomeId = new LogicLong();
            this.m_newWarLootDate = new LogicLong();
            this.m_accountId = new LogicLong();
            this.m_playerTags = new LogicArrayList<LogicData>();
            this.m_avatarTournamentStats = new LogicAvatarTournamentStats();
            this.m_avatarDuelTournamentStats = new LogicAvatarTournamentStats();
            this.m_privacyPreferences = new LogicAvatarPrivacyPreferences();
            this.m_pushNotificationSettings = new LogicAvatarPushNotificationSettings();
            this.m_banInformation = new LogicBanInfoContainer();
            this.m_maxArmyTimer = new LogicVariableTimer(this, 20, 21, 22);
            this.m_heroPotionTimer = new LogicVariableTimer(this, 25, 26, 27);
            this.m_starBonusMultiplierTimer = new LogicVariableTimer(this, 97, 98, -1);
        }

        // Pending consumption leaves inventory counts unchanged.
        public override void GetChecksum(ChecksumHelper checksumHelper)
        {
            checksumHelper.StartObject("LogicClientAvatar");
            base.GetChecksum(checksumHelper);
            checksumHelper.WriteValue("m_expPoints", this.m_expPoints);
            checksumHelper.WriteValue("m_expLevel", this.m_expLevel);
            if (!this.m_leased)
            {
                checksumHelper.WriteValue("m_diamonds", this.m_diamonds);
                checksumHelper.WriteValue("m_freeDiamonds", this.m_freeDiamonds);
            }
            checksumHelper.WriteValue("m_score", this.m_score);
            checksumHelper.WriteValue("m_duelScore", this.m_duelScore);

            if (this.IsInAlliance())
            {
                checksumHelper.WriteValue("isInAlliance", 13);
            }

            checksumHelper.StartArray("expendableItems");
            for (int i = 0; i < this.m_expendableItems.Size(); i++)
            {
                checksumHelper.StartObject(string.Empty);
                this.m_expendableItems[i].GetChecksum(checksumHelper);
                checksumHelper.EndObject();
            }
            checksumHelper.EndArray();

            checksumHelper.EndObject();
        }

        public static LogicClientAvatar GetDefaultAvatar()
        {
            LogicClientAvatar defaultAvatar = new LogicClientAvatar();
            LogicGlobals globalsInstance = LogicDataTables.GetGlobals();

            defaultAvatar.m_diamonds = globalsInstance.GetStartingDiamonds();
            defaultAvatar.m_freeDiamonds = globalsInstance.GetStartingDiamonds();

            defaultAvatar.SetResourceCount(LogicDataTables.GetGoldData(), globalsInstance.GetStartingGold());
            defaultAvatar.SetResourceCount(LogicDataTables.GetGold2Data(), globalsInstance.GetStartingGold2());
            defaultAvatar.SetResourceCount(LogicDataTables.GetElixirData(), globalsInstance.GetStartingElixir());
            defaultAvatar.SetResourceCount(LogicDataTables.GetElixir2Data(), globalsInstance.GetStartingElixir2());

            return defaultAvatar;
        }

        public override bool IsClientAvatar()
        {
            return true;
        }

        public override LogicLong GetAllianceId()
        {
            return this.m_allianceId;
        }

        public void SetAllianceId(LogicLong value)
        {
            this.m_allianceId = value;
        }

        public override string GetAllianceName()
        {
            return this.m_allianceName;
        }

        public void SetAllianceName(string value)
        {
            this.m_allianceName = value;
        }

        public override LogicAvatarAllianceRole GetAllianceRole()
        {
            return this.m_allianceRole;
        }

        public void SetAllianceRole(LogicAvatarAllianceRole value)
        {
            this.m_allianceRole = value;
        }

        public override int GetAllianceBadgeInfo()
        {
            return this.m_allianceBadgeInfo;
        }

        public void SetAllianceBadgeInfo(int value)
        {
            this.m_allianceBadgeInfo = value;
        }

        public int GetAllianceExpLevel()
        {
            return this.m_allianceExpLevel;
        }

        public void SetAllianceExpLevel(int value)
        {
            this.m_allianceExpLevel = value;
        }

        public int GetPersonalWarPreference()
        {
            return this.m_personalWarPreference;
        }

        public void SetPersonalWarPreference(int preference)
        {
            this.m_personalWarPreference = preference;
        }

        public override bool IsInAlliance()
        {
            return this.m_allianceId != null;
        }

        public override int GetExpLevel()
        {
            return this.m_expLevel;
        }

        public void SetExpLevel(int expLevel)
        {
            this.m_expLevel = expLevel;
        }

        public int GetExpPoints()
        {
            return this.m_expPoints;
        }

        public void SetExpPoints(int expPoints)
        {
            this.m_expPoints = expPoints;
        }

        public LogicLong GetId()
        {
            return this.m_avatarId;
        }

        public void SetId(LogicLong id)
        {
            this.m_avatarId = id;
        }

        public LogicLong GetCurrentHomeId()
        {
            return this.m_currentHomeId;
        }

        public void SetCurrentHomeId(LogicLong id)
        {
            this.m_currentHomeId = id;
        }

        public bool GetNameSetByUser()
        {
            return this.m_nameSetByUser;
        }

        public void SetNameSetByUser(bool set)
        {
            this.m_nameSetByUser = set;
        }

        public int GetNameChangeState()
        {
            return this.m_nameChangeState;
        }

        public void SetNameChangeState(int state)
        {
            this.m_nameChangeState = state;
        }

        public override string GetName()
        {
            return this.m_name;
        }

        public void SetName(string name)
        {
            this.m_name = name;
        }

        public bool IsRandomSkinsModeEnabled()
        {
            return this.m_randomSkinsModeEnabled;
        }

        public void SetRandomSkinsModeEnabled(bool enabled)
        {
            this.m_randomSkinsModeEnabled = enabled;
        }

        public string GetFacebookId()
        {
            return this.m_facebookId;
        }

        public void SetFacebookId(string facebookId)
        {
            this.m_facebookId = facebookId;
        }

        public bool GetAllianceChatFilterEnabled()
        {
            return this.m_allianceChatFilterEnabled;
        }

        public void SetAllianceChatFilterEnabled(bool enabled)
        {
            this.m_allianceChatFilterEnabled = enabled;
        }

        public bool HasEnoughDiamonds(int count, bool callListener, LogicLevel level)
        {
            bool enough = count == 0 || this.m_diamonds >= count;

            if (!enough && callListener)
            {
                level.GetGameListener().NotEnoughDiamonds();
            }

            return enough;
        }

        public bool HasEnoughBoosters(LogicBoosterData data, int count, bool callListener, LogicLevel level)
        {
            bool enough = this.GetBoosterCount(data) >= count;

            if (!enough && callListener && level != null)
            {
                level.GetGameListener().NotEnoughBoosters(data);
            }

            return enough;
        }

        public bool HasEnoughResources(LogicResourceData data, int count, bool callListener, LogicCommand command, bool unk)
        {
            bool enough = count == 0 || this.GetResourceCount(data) >= count;

            if (callListener && !enough)
            {
                if (this.m_level != null)
                {
                    this.m_level.GetGameListener().NotEnoughResources(data, count, command, unk);
                }
            }

            return enough;
        }

        public bool HasEnoughResources(LogicArrayList<LogicDataSlot> resources, bool callListener, LogicCommand command, bool unk)
        {
            LogicArrayList<LogicDataSlot> missingResources = new LogicArrayList<LogicDataSlot>();

            for (int i = 0; i < resources.Size(); i++)
            {
                int count = resources[i].GetCount();

                if (count != 0 && this.GetResourceCount((LogicResourceData) resources[i].GetData()) < count)
                {
                    missingResources.Add(resources[i].Clone());
                }
            }

            if (callListener && this.m_level != null)
            {
                if (missingResources.Size() == 1)
                {
                    this.m_level.GetGameListener().NotEnoughResources((LogicResourceData) missingResources[0].GetData(), missingResources[0].GetCount(), command, unk);
                }
                else if (missingResources.Size() > 1)
                {
                    for (int i = 0; i < missingResources.Size(); i++)
                    {
                        LogicDataSlot slot = missingResources[i];
                        slot.SetCount(slot.GetCount() - this.GetResourceCount((LogicResourceData) slot.GetData()));
                    }

                    this.m_level.GetGameListener().NotEnoughResources(missingResources, command);
                }
            }

            return missingResources.Size() == 0;
        }

        public int GetDiamonds()
        {
            return this.m_diamonds;
        }

        public void SetDiamonds(int count)
        {
            this.m_diamonds = count;
        }

        public void UseDiamonds(int count)
        {
            this.m_diamonds -= count;

            if (this.m_freeDiamonds > this.m_diamonds)
            {
                this.m_freeDiamonds = this.m_diamonds;
            }
        }

        public int GetFreeDiamonds()
        {
            return this.m_freeDiamonds;
        }

        public void SetFreeDiamonds(int count)
        {
            this.m_freeDiamonds = count;
        }

        public void AddCumulativePurchasedDiamonds(int count)
        {
            this.m_cumulativePurchasedDiamonds += count;
        }

        public int GetCumulativePurchasedDiamonds()
        {
            return this.m_cumulativePurchasedDiamonds;
        }

        public override int GetLeagueTier()
        {
            return this.m_leagueTier;
        }

        public void SetLeagueTier(int value)
        {
            this.m_leagueTier = value;
            this.m_bestReachedLeagueTier = LogicMath.Max(this.m_bestReachedLeagueTier, value);
        }

        public int GetLeagueChangeReason() => this.m_leagueChangeReason;
        public void SetLeagueChangeReason(int value) => this.m_leagueChangeReason = value;
        public LogicLong GetLeagueGroupId() => this.m_leagueGroupId;
        public void SetLeagueGroupId(LogicLong value) => this.m_leagueGroupId = value;
        public long GetLeagueSeasonId() => this.m_leagueSeasonId;
        public void SetLeagueSeasonId(long value) => this.m_leagueSeasonId = value;
        public long GetLeaguePreviousSeasonId() => this.m_leaguePreviousSeasonId;
        public void SetLeaguePreviousSeasonId(long value) => this.m_leaguePreviousSeasonId = value;
        public long GetLeagueSignUp() => this.m_leagueSignUp;
        public void SetLeagueSignUp(long value) => this.m_leagueSignUp = value;
        public LogicLong GetPreviousGroupId() => this.m_previousGroupId;
        public void SetPreviousGroupId(LogicLong value) => this.m_previousGroupId = value;
        public int GetBestReachedLeagueTier() => this.m_bestReachedLeagueTier;
        public void SetBestReachedLeagueTier(int value) => this.m_bestReachedLeagueTier = value;
        public int GetBestLeagueTier() => this.m_bestReachedLeagueTier;
        public long GetDebugLeagueGroupId() => this.m_debugLeagueGroupId;
        public long GetDebugLeagueSeasonId() => this.m_debugLeagueSeasonId;
        public long GetDebugLeagueSignUp() => this.m_debugLeagueSignUp;
        public void SetDebugLeaguePreviousSeasonId(long value) => this.m_debugLeaguePreviousSeasonId = value;

        public int GetLeagueType()
        {
            return LogicMath.Clamp(this.m_leagueType, 0, LogicDataTables.GetTable(LogicDataType.LEAGUE).GetItemCount() - 1);
        }

        public void SetLeagueType(int value)
        {
            this.m_leagueType = value;
        }

        public int GetAttackWinCount()
        {
            return this.m_attackWinCount;
        }

        public void SetAttackWinCount(int value)
        {
            this.m_attackWinCount = value;
        }

        public int GetAttackLoseCount()
        {
            return this.m_attackLoseCount;
        }

        public void SetAttackLoseCount(int value)
        {
            this.m_attackLoseCount = value;
        }

        public int GetDefenseWinCount()
        {
            return this.m_defenseWinCount;
        }

        public void SetDefenseWinCount(int value)
        {
            this.m_defenseWinCount = value;
        }

        public int GetDefenseLoseCount()
        {
            return this.m_defenseLoseCount;
        }

        public void SetDefenseLoseCount(int value)
        {
            this.m_defenseLoseCount = value;
        }

        public int GetDuelWinCount()
        {
            return this.m_duelWinCount;
        }

        public void SetDuelWinCount(int value)
        {
            this.m_duelWinCount = value;
        }

        public int GetDuelLoseCount()
        {
            return this.m_duelLoseCount;
        }

        public void SetDuelLoseCount(int value)
        {
            this.m_duelLoseCount = value;
        }

        public int GetDuelDrawCount()
        {
            return this.m_duelDrawCount;
        }

        public void SetDuelDrawCount(int value)
        {
            this.m_duelDrawCount = value;
        }

        public LogicLong GetLeagueInstanceId()
        {
            return this.m_leagueGroupId;
        }

        public void SetLeagueInstanceId(LogicLong id)
        {
            this.m_leagueGroupId = id;
        }

        public int GetCurrentAttackCountSinceShield()
        {
            return this.m_currentAttackCountSinceShield;
        }

        public void SetCurrentAttackCountSinceShield(int value)
        {
            this.m_currentAttackCountSinceShield = value;
        }

        public int GetCurrentDefenseCountSinceShield()
        {
            return this.m_currentDefenseCountSinceShield;
        }

        public void SetCurrentDefenseCountSinceShield(int value)
        {
            this.m_currentDefenseCountSinceShield = value;
        }

        public int GetScore()
        {
            return this.m_score;
        }

        public int GetBuilderBaseTrophies()
        {
            return this.m_duelScore;
        }

        public void SetBuilderBaseTrophies(int score)
        {
            this.m_duelScore = score;
        }

        public void SetScore(int value)
        {
            this.m_score = value;
        }

        public int GetPrestigeScore()
        {
            return this.m_prestigeScore;
        }

        public void SetPrestigeScore(int value)
        {
            this.m_prestigeScore = value;
        }

        public int GetDuelPrestigeScore()
        {
            return this.m_duelPrestigeScore;
        }

        public void SetDuelPrestigeScore(int value)
        {
            this.m_duelPrestigeScore = value;
        }

        public int GetChallengeState()
        {
            return this.m_challengeState;
        }

        public void SetChallengeState(int value)
        {
            this.m_challengeState = value;
        }

        public LogicLong GetChallengeId()
        {
            return this.m_challengeId;
        }

        public void SetChallengeId(LogicLong value)
        {
            this.m_challengeId = value;
        }

        public override int GetResourceCount(LogicResourceData data)
        {
            if (data.IsPremiumCurrency())
            {
                return this.m_diamonds;
            }

            if (data == LogicDataTables.GetCapitalResourceData())
            {
                return this.m_capitalResources;
            }

            return base.GetResourceCount(data);
        }

        public override LogicLeagueData GetLeagueTypeData()
        {
            LogicDataTable table = LogicDataTables.GetTable(LogicDataType.LEAGUE);
            Debugger.DoAssert(this.m_leagueType > -1 && table.GetItemCount() > this.m_leagueType, "Player league ranking out of bounds");
            return (LogicLeagueData) table.GetItemAt(this.m_leagueType);
        }

        public override void XpGainHelper(int count)
        {
            if (count > 0)
            {
                int maxExpPoints = LogicDataTables.GetExperienceLevel(this.m_expLevel).GetMaxExpPoints();

                if (this.m_expLevel < LogicExperienceLevelData.GetLevelCap())
                {
                    int gainExpPoints = this.m_expPoints + count;

                    if (gainExpPoints >= maxExpPoints)
                    {
                        if (this.m_expLevel + 1 == LogicExperienceLevelData.GetLevelCap())
                        {
                            gainExpPoints = maxExpPoints;
                        }

                        gainExpPoints -= maxExpPoints;

                        this.m_expLevel += 1;
                        this.m_listener.ExpLevelGained(gainExpPoints);

                        if (this.m_level != null)
                        {
                            if (this.m_level.GetPlayerAvatar() == this)
                            {
                                this.m_level.GetGameListener().LevelUp(this.m_expLevel);
                            }

                            if (this.m_level.GetHomeOwnerAvatar() == this)
                            {
                                this.m_level.RefreshNewShopUnlocksExp();
                            }
                        }
                    }
                    else
                    {
                        this.m_listener.ExpPointsGained(gainExpPoints);
                    }

                    this.m_expPoints = gainExpPoints;
                }
            }
        }

        public void AddMissionResourceReward(LogicResourceData resourceData, int count)
        {
            if (resourceData != null)
            {
                if (count > 0)
                {
                    if (resourceData == LogicDataTables.GetCapitalResourceData())
                    {
                        this.AddCapitalResource(count);
                    }
                    else
                    {
                        this.SetResourceCount(resourceData, this.GetResourceCount(resourceData) + count);
                        this.m_listener.CommodityCountChanged(0, resourceData, this.GetResourceCount(resourceData));
                    }
                }
            }
        }

        public override bool DeliverBuilderBaseAttackReward(int goldCount, int elixirCount, int bonusGoldCount, int bonusElixirCount, int stars, int requiredStars)
        {
            this.m_level.RefreshResourceCaps();
            bool starBonusDelivered = this.DeliverBuilderBaseStarBonus(bonusGoldCount, bonusElixirCount, stars, requiredStars);

            LogicResourceData[] resourceDatas = { LogicDataTables.GetGold2Data(), LogicDataTables.GetElixir2Data() };
            LogicResourceData[] bankedResourceDatas = { LogicDataTables.GetBankedGold2Data(), LogicDataTables.GetBankedElixir2Data() };
            int[] counts = { goldCount, elixirCount };

            for (int i = 0; i < counts.Length; i++)
            {
                if (counts[i] >= 1)
                {
                    int previousCount = this.GetResourceCount(resourceDatas[i]);

                    this.AddResource(0, resourceDatas[i], counts[i], this.GetResourceCap(resourceDatas[i]));

                    int bankedCount = (this.GetResourceCount(resourceDatas[i]) - previousCount) * this.GetVariableByName("PassPerkSavingsBBMultiplier");

                    this.AddResource(0, bankedResourceDatas[i], bankedCount, this.GetResourceCap(bankedResourceDatas[i]));
                }
            }

            if (starBonusDelivered)
            {
                this.m_level.GetActionsTracker().ReceivedBuilderStarBonus();
            }

            return true;
        }

        public override bool DeliverStarBonus(LogicArrayList<LogicDataSlot> resources)
        {
            this.DeliverStarBonusResources(resources);
            this.m_listener.StarBonusAdded(resources);
            this.StarBonusReceived();

            return true;
        }

        public void DeliverStarBonus(StarBonusDeliveryData deliveryData)
        {
            for (int i = 0; i < deliveryData.GetRewards().Size(); i++)
            {
                StarBonusDeliveryReward reward = deliveryData.GetRewards()[i];

                this.DeliverStarBonusResources(reward.GetResources());

                if (!string.IsNullOrEmpty(reward.GetChest()))
                {
                    this.m_level.GetRewardBoxManager().GiveSpecificBox(reward.GetChest(), 1, 0, 0, 0, 17);
                }
            }
        }

        private void DeliverStarBonusResources(LogicArrayList<LogicDataSlot> resources)
        {
            int[] previousCaps = new int[resources.Size()];

            for (int i = 0; i < resources.Size(); i++)
            {
                previousCaps[i] = this.GetResourceCap((LogicResourceData) resources[i].GetData());
            }

            this.m_level.RefreshResourceCaps();

            for (int i = 0; i < resources.Size(); i++)
            {
                LogicResourceData data = (LogicResourceData) resources[i].GetData();
                LogicResourceData referenceData = data.GetResourceReferenceData();

                int count = resources[i].GetCount();
                int cap = LogicMath.Max(previousCaps[i], this.GetResourceCap(data));

                if (count >= 1 && cap >= 1 && (referenceData == null || this.GetResourceCap(referenceData) > 0))
                {
                    this.AddResource(0, data, count, cap);
                    this.m_level.GetGameListener().StarBonusResourceDelivered(data, count);
                }
            }
        }

        public override bool AwardWarLoot(int gold, int elixir, int darkElixir, int commonOre, int rareOre, int epicOre, int arrangedWar, LogicLong warInstanceId)
        {
            if (warInstanceId != null && !LogicLong.Equals(this.m_newWarLootDate, warInstanceId))
            {
                this.m_newWarLootGold += gold;
                this.m_newWarLootElixir += elixir;
                this.m_newWarLootDarkElixir += darkElixir;
                this.m_newWarLootCommonOre += commonOre;
                this.m_newWarLootRareOre += rareOre;
                this.m_newWarLootEpicOre += epicOre;
                this.m_newArrangedWarType += arrangedWar;

                this.m_newWarLootDate = warInstanceId;

                return true;
            }

            return false;
        }

        public override bool DeliverWarLoot(LogicLevel level)
        {
            if (this.m_newWarLootGold + this.m_newWarLootElixir + this.m_newWarLootDarkElixir + this.m_newWarLootCommonOre + this.m_newWarLootRareOre + this.m_newWarLootEpicOre +
                this.m_newArrangedWarType == 0)
            {
                return false;
            }

            LogicResourceData[] resources =
            {
                LogicDataTables.GetWarGoldData(), LogicDataTables.GetWarElixirData(), LogicDataTables.GetWarDarkElixirData(),
                LogicDataTables.GetCommonOreData(), LogicDataTables.GetRareOreData(), LogicDataTables.GetEpicOreData()
            };
            int[] counts = { this.m_newWarLootGold, this.m_newWarLootElixir, this.m_newWarLootDarkElixir, this.m_newWarLootCommonOre, this.m_newWarLootRareOre, this.m_newWarLootEpicOre };
            int[] caps = new int[resources.Length];

            for (int i = 0; i < resources.Length; i++)
            {
                caps[i] = this.GetResourceCap(resources[i]);
            }

            this.m_level.RefreshResourceCaps();

            for (int i = 0; i < resources.Length; i++)
            {
                if (counts[i] >= 1 && (resources[i] != LogicDataTables.GetWarDarkElixirData() || this.IsDarkElixirUnlocked()))
                {
                    this.AddResource(0, resources[i], counts[i], LogicMath.Max(caps[i], this.GetResourceCap(resources[i])));
                }
            }

            bool arrangedWar = this.m_newArrangedWarType >= 1;

            this.m_newWarLootGold = 0;
            this.m_newWarLootElixir = 0;
            this.m_newWarLootDarkElixir = 0;
            this.m_newWarLootCommonOre = 0;
            this.m_newWarLootRareOre = 0;
            this.m_newWarLootEpicOre = 0;
            this.m_newArrangedWarType = 0;

            if (!this.GetHasBeenInArrangedWar() && arrangedWar)
            {
                this.SetVariableByName("BeenInArrangedWar", 1);
                level.SaveLayoutForArrangedWar(this);
            }

            return true;
        }

        public void SetAllianceGamesTask(LogicTask task)
        {
            this.m_allianceGamesTask = task;
            this.m_allianceGamesTaskProgress = task != null ? new LogicTaskProgress() : null;
            this.m_allianceGamesTaskProgress?.InitWithTask(task);
        }

        public override void FastForwardBuilderBaseStarBonusTimerSeconds(int secs)
        {
            int remainingSecs = this.GetBuilderBaseStarBonusResetSecondsLeft();

            if (remainingSecs <= secs)
            {
                if (this.GetVariableByName("LootLimitCooldown") == 1)
                {
                    this.StartLootLimitTimer(secs - remainingSecs, this.m_level.GetHomeOwnerAvatarChangeListener().GetCurrentTimestamp());
                    this.SetVariableByName("LootLimitCooldown", 0);
                    this.SetVariableByName("LootLimitWinCount", 0);
                }
                else
                {
                    this.SetVariableByName("LootLimitTimerEndSubTick", this.m_level.GetLogicTime().GetTick());
                }
            }
            else
            {
                int endSubtick = this.GetVariableByName("LootLimitTimerEndSubTick");
                int endTimestamp = this.GetVariableByName("LootLimitTimerEndTimestamp");
                int logicTime = this.m_level.GetLogicTime().GetTick();
                int currentTimestamp = this.m_level.GetGameMode().GetStartTime();
                int remainingTime = 60 * LogicMath.Clamp(endTimestamp - currentTimestamp, -35791394, 35791394);

                if (endTimestamp < 1 || currentTimestamp == -1)
                {
                    logicTime = endSubtick;
                    remainingTime = -60 * secs;
                }

                endSubtick = logicTime + remainingTime;

                if (LogicDataTables.GetGlobals().ClampAvatarTimersToMax())
                {
                    remainingSecs = LogicMath.Clamp((endSubtick - this.m_level.GetLogicTime().GetTick()) / 60, 1,
                                                    60 * LogicCalendar.GetDuelLootLimitCooldownInMinutes(this.m_level.GetGameMode().GetCalendar(),
                                                                                                         this.m_level.GetGameMode().GetConfiguration()));
                    endSubtick = this.m_level.GetLogicTime().GetTick() + 60 * remainingSecs;
                    this.SetVariableByName("LootLimitTimerEndTimestamp", currentTimestamp + remainingSecs);
                }

                this.SetVariableByName("LootLimitTimerEndSubTick", endSubtick);
            }
        }

        public override void FastForwardStarBonusTimerSeconds(int secs)
        {
            int remainingSecs = this.GetStarBonusCooldownSeconds();

            if (remainingSecs <= secs)
            {
                if (this.GetVariableByName("StarBonusCooldown") == 1)
                {
                    this.RestartStartBonusLimitTimer(secs - remainingSecs, this.m_level.GetHomeOwnerAvatarChangeListener().GetCurrentTimestamp());
                    this.SetVariableByName("StarBonusCooldown", 0);
                }
                else
                {
                    this.SetVariableByName("StarBonusTimerEndSubTick", this.m_level.GetLogicTime().GetTick());
                }
            }
            else
            {
                int endSubtick = this.GetVariableByName("StarBonusTimerEndSubTick");
                int endTimestamp = this.GetVariableByName("StarBonusTimerEndTimestep");
                int logicTime = this.m_level.GetLogicTime().GetTick();
                int currentTimestamp = this.m_level.GetGameMode().GetStartTime();
                int remainingTime = 60 * LogicMath.Clamp(endTimestamp - currentTimestamp, -35791394, 35791394);

                if (endTimestamp < 1 || currentTimestamp == -1)
                {
                    logicTime = endSubtick;
                    remainingTime = -60 * secs;
                }

                endSubtick = logicTime + remainingTime;

                if (LogicDataTables.GetGlobals().ClampAvatarTimersToMax())
                {
                    endSubtick = this.m_level.GetLogicTime().GetTick() + 60 * LogicMath.Clamp((endSubtick - this.m_level.GetLogicTime().GetTick()) / 60, 1,
                                     60 * LogicDataTables.GetGlobals().GetStarBonusCooldownMinutes());
                }

                this.SetVariableByName("StarBonusTimerEndSubTick", endSubtick);
            }

            this.RefreshStarBonusStackedByBeingAway();
        }

        private void AddResource(int commodityType, LogicResourceData resourceData, int gainCount, int resourceCap)
        {
            int resourceCount = this.GetResourceCount(resourceData);
            int newCount = resourceCount + gainCount;

            if (!resourceData.GetSupportNegativeBalances())
            {
                newCount = LogicMath.Max(newCount, 0);
            }

            if (gainCount <= 0)
            {
                this.SetResourceCount(resourceData, newCount);
                this.GetChangeListener().CommodityCountChanged(commodityType, resourceData, newCount);
            }
            else
            {
                newCount = LogicMath.Min(newCount, resourceCap);
                resourceCount = LogicMath.Min(resourceCount, resourceCap);

                if (newCount > resourceCount)
                {
                    this.SetResourceCount(resourceData, newCount);
                    this.GetChangeListener().CommodityCountChanged(commodityType, resourceData, newCount);
                }
            }
        }

        // Excess stars carry over until cooldown starts.
        public void BuilderBaseStarBonusFilled(int overflowStars)
        {
            int lootLimitFreeSpeedUp = this.GetVariableByName("LootLimitFreeSpeedUp");

            if (lootLimitFreeSpeedUp >= LogicDataTables.GetGlobals().GetDuelLootLimitFreeSpeedUps())
            {
                if (this.GetBuilderBaseStarBonusResetSecondsLeft() <= 0)
                {
                    this.StartLootLimitTimer(0, this.m_level.GetHomeOwnerAvatarChangeListener().GetCurrentTimestamp());
                    this.SetVariableByName("LootLimitWinCount", overflowStars);
                }
                else
                {
                    this.SetVariableByName("LootLimitCooldown", 1);
                }
            }
            else
            {
                this.StartLootLimitTimer(0, this.m_level.GetHomeOwnerAvatarChangeListener().GetCurrentTimestamp());
                this.SetVariableByName("LootLimitWinCount", overflowStars);
                this.SetVariableByName("LootLimitFreeSpeedUp", lootLimitFreeSpeedUp + 1);
            }
        }

        // These timers count 60 sub-ticks per second.
        public int GetBuilderBaseStarBonusResetSecondsLeft()
        {
            int remainingSubtick = this.GetVariableByName("LootLimitTimerEndSubTick") - this.m_level.GetLogicTime().GetTick();

            return remainingSubtick < 1 ? 0 : (remainingSubtick + 59) / 60;
        }

        public int GetStarBonusCooldownSeconds()
        {
            int remainingSubtick = this.GetVariableByName("StarBonusTimerEndSubTick") - this.m_level.GetLogicTime().GetTick();

            return remainingSubtick < 1 ? 0 : (remainingSubtick + 59) / 60;
        }

        public void StartLootLimitTimer(int passedSecs, int timestamp)
        {
            int secs = LogicCalendar.GetDuelLootLimitCooldownInMinutes(this.m_level.GetGameMode().GetCalendar(), this.m_level.GetGameMode().GetConfiguration()) * 60 - passedSecs;

            if (secs < 1)
            {
                this.SetVariableByName("LootLimitTimerEndSubTick", this.m_level.GetLogicTime().GetTick());
            }
            else
            {
                this.SetVariableByName("LootLimitTimerEndSubTick", this.m_level.GetLogicTime().GetTick() + 60 * secs);

                if (timestamp != -1)
                {
                    this.SetVariableByName("LootLimitTimerEndTimestamp", timestamp + secs);
                }
            }
        }

        public void RestartStartBonusLimitTimer(int passedSecs, int timestamp)
        {
            int secs = LogicDataTables.GetGlobals().GetStarBonusCooldownMinutes() * 60 - passedSecs;

            if (secs < 1)
            {
                this.SetVariableByName("StarBonusTimerEndSubTick", this.m_level.GetLogicTime().GetTick());
            }
            else
            {
                this.SetVariableByName("StarBonusTimerEndSubTick", this.m_level.GetLogicTime().GetTick() + 60 * secs);

                if (timestamp != -1)
                {
                    this.SetVariableByName("StarBonusTimerEndTimestep", timestamp + secs);
                }
            }
        }

        public override void BuilderBaseStarBonusTickSecond()
        {
            if (this.GetBuilderBaseStarBonusResetSecondsLeft() <= 0)
            {
                if (this.GetVariableByName("LootLimitCooldown") == 1)
                {
                    this.StartLootLimitTimer(0, this.m_level.GetHomeOwnerAvatarChangeListener().GetCurrentTimestamp());
                    this.SetVariableByName("LootLimitCooldown", 0);
                    this.SetVariableByName("LootLimitWinCount", 0);
                }
            }
        }

        public override void StarBonusTickSecond()
        {
            if (this.GetStarBonusCooldownSeconds() <= 0)
            {
                if (this.GetVariableByName("StarBonusCooldown") == 1)
                {
                    this.RestartStartBonusLimitTimer(0, this.m_level.GetHomeOwnerAvatarChangeListener().GetCurrentTimestamp());
                    this.SetVariableByName("StarBonusCooldown", 0);
                }
            }

            this.RefreshStarBonusStackedByBeingAway();
        }

        // Starts the star bonus over, once per account.
        public void MigrateStarBonus()
        {
            if (this.GetVariableFlag(LogicClientAvatar.FLAG_STAR_BONUS_MIGRATED))
            {
                return;
            }

            if (this.m_allianceCastleLevel >= 0)
            {
                this.SetVariableByName("StarBonusCounter", 0);
                this.SetVariableByName("StarBonusCooldown", 0);
                this.SetVariableByName("StarBonusTimerEndSubTick", 0);
                this.SetVariableByName("StarBonusTimerEndTimestep", 0);
                this.SetVariableByName("StarBonusTimesCollected", LogicMath.Max(this.GetVariableByName("StarBonusTimesCollected"), 1));
                this.RefreshStarBonusStackedByBeingAway();
            }

            this.SetVariableFlag(LogicClientAvatar.FLAG_STAR_BONUS_MIGRATED, true);
        }

        private void RefreshStarBonusStackedByBeingAway()
        {
            if (this.m_level.GetState() == 1)
            {
                this.m_starBonusStackedByBeingAway = !this.IsStarBonusCooldownActive() && this.GetVariableByName("StarBonusTimesCollected") >= 1 &&
                                                     this.GetStarBonusCooldownSeconds() <= 0;
            }
        }

        public int GetStarBonusStarCount()
        {
            return this.GetVariableByName("StarBonusCounter");
        }

        public int GetBuilderBaseStarBonusProgress()
        {
            return this.GetVariableByName("LootLimitWinCount");
        }

        public void SetStarBonusStarCount(int count)
        {
            this.SetVariableByName("StarBonusCounter", count);
        }

        public bool IsStarBonusCooldownActive()
        {
            return this.GetVariableByName("StarBonusCooldown") == 1;
        }

        public bool IsBuilderBaseStarBonusCooldownActive()
        {
            return this.GetVariableByName("LootLimitCooldown") == 1;
        }

        public int GetAllianceTroopRequestCooldown()
        {
            int percent = 100 - this.GetVariableByName("PassPerkClanCastleRequestCooldown");

            if (this.IsInAlliance() && this.m_allianceExpLevel > 0)
            {
                LogicAllianceLevelData allianceLevelData = LogicDataTables.GetAllianceLevel(this.m_allianceExpLevel);

                if (allianceLevelData != null)
                {
                    return 60 * percent * allianceLevelData.GetTroopRequestCooldown() / 100;
                }
            }

            return percent * LogicDataTables.GetGlobals().GetAllianceTroopRequestCooldown() / 100;
        }

        public void SaveUsedArmyToLastUsed(LogicArrayList<LogicDataSlot> unitCount, LogicArrayList<LogicDataSlot> spellCount)
        {
            LogicArrayList<LogicDataSlot> usedArmy = new LogicArrayList<LogicDataSlot>();

            for (int i = 0; i < this.m_previousArmy.Size(); i++)
            {
                if (this.m_previousArmy[i].GetCount() >= 1)
                {
                    usedArmy.Add(new LogicDataSlot(this.m_previousArmy[i].GetData(), 0));
                }
            }

            for (int i = 0; i < unitCount.Size(); i++)
            {
                LogicCombatItemData data = (LogicCombatItemData) unitCount[i].GetData();
                int combatItemType = data.GetCombatItemType();

                if (combatItemType != LogicCombatItemData.COMBAT_ITEM_TYPE_HERO && combatItemType != LogicCombatItemData.COMBAT_ITEM_TYPE_PET &&
                    (combatItemType != LogicCombatItemData.COMBAT_ITEM_TYPE_SIEGE_MACHINE || LogicDataTables.GetGlobals().UseSiegeInPresets()))
                {
                    LogicDataSlot.AddCount(usedArmy, data, unitCount[i].GetCount());
                }
            }

            for (int i = 0; i < spellCount.Size(); i++)
            {
                LogicDataSlot.AddCount(usedArmy, spellCount[i].GetData(), spellCount[i].GetCount());
            }

            for (int i = 0; i < usedArmy.Size(); i++)
            {
                LogicCombatItemData data = (LogicCombatItemData) usedArmy[i].GetData();
                int count = usedArmy[i].GetCount();

                if (this.GetPresetUnitCount(data, 0) != count)
                {
                    this.SetCommodityCount(2, data, count);
                    this.m_listener.CommodityCountChanged(2, data, count);
                }
            }
        }

        public void SaveUsedArmyToLastUsed(LogicBattleLog battleLog)
        {
            LogicArrayList<LogicDataSlot> units = LogicClientAvatar.GetTrainedArmy(battleLog.GetCastedUnits(), battleLog.GetExpendableUnits());
            LogicArrayList<LogicDataSlot> spells = LogicClientAvatar.GetTrainedArmy(battleLog.GetCastedSpells(), battleLog.GetExpendableSpells());

            // An attack with nothing but event troops leaves the last army alone.
            if (units.Size() > 0 || spells.Size() > 0 || battleLog.GetExpendableUnits().Size() == 0 && battleLog.GetExpendableSpells().Size() == 0)
            {
                this.SaveUsedArmyToLastUsed(units, spells);
            }
        }

        private static LogicArrayList<LogicDataSlot> GetTrainedArmy(LogicArrayList<LogicDataSlot> casted, LogicArrayList<LogicDataSlot> expendable)
        {
            LogicArrayList<LogicDataSlot> army = new LogicArrayList<LogicDataSlot>();

            for (int i = 0; i < casted.Size(); i++)
            {
                int count = casted[i].GetCount() - LogicDataSlot.GetCount(expendable, casted[i].GetData());

                if (count >= 1)
                {
                    army.Add(new LogicDataSlot(casted[i].GetData(), count));
                }
            }

            return army;
        }

        public bool AddStarBonusStars(int stars, int multiplier, int matchType, StarBonusDeliveryData deliveryData)
        {
            int previousStars = this.GetStarBonusStarCount();

            deliveryData.SetValue4(previousStars);
            deliveryData.SetValue8(previousStars);

            if (stars < 1 || matchType is not (1 or 4 or 10 or 15) || matchType == 4 && !LogicDataTables.GetGlobals().RevengeGiveStarBonus() ||
                !this.GetHasUnlockedStarBonus() || this.IsStarBonusCooldownActive())
            {
                return false;
            }

            LogicGlobals globals = LogicDataTables.GetGlobals();

            int smallCount = globals.GetStarBonusSmallRewardCount();
            int largeCount = globals.GetStarBonusStarCount();
            int extra = (this.HasExtraStarBonusConsumable() ? 1 : 0) | (this.m_starBonusStackedByBeingAway ? 2 : 0);

            deliveryData.SetValue0(stars);
            deliveryData.SetValue16(extra);

            int total = previousStars + stars;
            int overflow = 0;

            this.AddStarBonusRewards(previousStars, total, smallCount, largeCount, multiplier, deliveryData);

            if (total >= largeCount)
            {
                int left = 0;

                if (globals.AllowStarsOverflowInStarBonus() && (extra != 0 || !this.IsStarBonusCooldownActive()))
                {
                    int remaining = total - largeCount;

                    overflow = remaining;

                    while (remaining >= 1)
                    {
                        this.AddStarBonusRewards(0, remaining, smallCount, largeCount, multiplier, deliveryData);

                        if (remaining < largeCount)
                        {
                            left = remaining;
                            break;
                        }

                        if (extra == 0 && this.IsStarBonusCooldownActive())
                        {
                            break;
                        }

                        remaining -= largeCount;
                        overflow += remaining;
                    }
                }

                total = left;
            }

            this.SetStarBonusStarCount(total);
            deliveryData.SetValue8(total);
            deliveryData.SetValue12(overflow);
            this.m_listener.StarBonusAdded(deliveryData);

            return true;
        }

        private void AddStarBonusRewards(int previousStars, int stars, int smallCount, int largeCount, int multiplier, StarBonusDeliveryData deliveryData)
        {
            if (smallCount >= 1 && previousStars < smallCount && stars >= smallCount)
            {
                this.AddStarBonusReward(LogicDataTables.GetSmallStarBonusData(), multiplier, deliveryData);
            }

            if (largeCount >= 1 && previousStars < largeCount && stars >= largeCount && this.AddStarBonusReward(LogicDataTables.GetLargeStarBonusData(), multiplier, deliveryData))
            {
                this.StarBonusReceived();
            }
        }

        private bool AddStarBonusReward(LogicStarBonusData data, int multiplier, StarBonusDeliveryData deliveryData)
        {
            int index = data.GetIndexOfTownHallLevel(this.m_townHallLevel);

            if (index == -1)
            {
                return false;
            }

            StarBonusDeliveryReward reward = new StarBonusDeliveryReward();

            multiplier = LogicMath.Max(multiplier, 1);
            reward.SetReward(data);
            reward.SetMultiplier(multiplier);
            reward.SetChest(data.GetChestReward(index)?.GetName() ?? string.Empty);

            LogicArrayList<LogicDataSlot> resources = reward.GetResources();

            resources.Add(new LogicDataSlot(LogicDataTables.GetWarGoldData(), multiplier * data.GetGoldReward(index)));
            resources.Add(new LogicDataSlot(LogicDataTables.GetWarElixirData(), multiplier * data.GetElixirReward(index)));
            resources.Add(new LogicDataSlot(LogicDataTables.GetWarDarkElixirData(), multiplier * data.GetDarkElixirReward(index)));
            resources.Add(new LogicDataSlot(LogicDataTables.GetCommonOreData(), multiplier * data.GetCommonOreReward(index)));
            resources.Add(new LogicDataSlot(LogicDataTables.GetRareOreData(), multiplier * data.GetRareOreReward(index)));
            resources.Add(new LogicDataSlot(LogicDataTables.GetEpicOreData(), multiplier * data.GetEpicOreReward(index)));
            deliveryData.GetRewards().Add(reward);

            return true;
        }

        private bool HasExtraStarBonusConsumable()
        {
            for (int i = 0; i < this.m_activeConsumableGlobalIds.Size(); i++)
            {
                if (LogicDataTables.GetDataById(this.m_activeConsumableGlobalIds[i]) is LogicConsumableData consumable && consumable.GetExtraStarBonuses() > 0)
                {
                    return true;
                }
            }

            return false;
        }

        public void StarBonusReceived()
        {
            this.m_level.GetActionsTracker().ReceivedStarBonus();

            int starBonusTimesCollected = this.GetVariableByName("StarBonusTimesCollected");
            this.SetVariableByName("StarBonusTimesCollected", starBonusTimesCollected + 1);

            if (starBonusTimesCollected == 0)
            {
                this.RestartStartBonusLimitTimer(0, this.m_level.GetHomeOwnerAvatar().GetChangeListener().GetCurrentTimestamp());
            }

            if (this.GetStarBonusCooldownSeconds() <= 0)
            {
                this.RestartStartBonusLimitTimer(0, this.m_level.GetHomeOwnerAvatar().GetChangeListener().GetCurrentTimestamp());
            }
            else
            {
                this.SetVariableByName("StarBonusCooldown", 1);
            }

            this.RefreshStarBonusStackedByBeingAway();
        }

        public int GetAllianceUnitTroopVisitCapacity()
        {
            return this.m_allianceUnitTroopVisitCapacity;
        }

        public int GetAllianceUnitSpellVisitCapacity()
        {
            return this.m_allianceUnitSpellVisitCapacity;
        }

        public int GetAllianceUnitDeploymentMethod()
        {
            return this.GetVariableByName("AllianceUnitDeploymentMethod");
        }

        public void SetAllianceUnitDeploymentMethod(int method, int siegeIndex)
        {
            this.SetVariableByName("AllianceUnitDeploymentMethod", method);
            this.SetVariableByName("SelectedSiegeMachineIndex", siegeIndex);
        }

        public int GetSelectedCCSiegeIndex()
        {
            return this.GetVariableByName("SelectedSiegeMachineIndex");
        }

        public int GetHardModeSelectedFC()
        {
            return this.GetVariableByName("HardModeSelectedFC");
        }

        public void SetHardModeSelectedFC(int value)
        {
            this.SetVariableByName("HardModeSelectedFC", value);
        }

        public int GetRejectedClanInviteCount()
        {
            return this.GetVariableByName("RejectClanInviteCounter");
        }

        public void SetRejectedClanInviteCount(int count)
        {
            this.SetVariableByName("RejectClanInviteCounter", count);
        }

        public int GetTroopTrainingBoostPct()
        {
            return this.GetVariableByName("PassPerkTroopTrainingBoost") + this.GetVariableByName("ProgressTrackEventTroopTrainingBoost");
        }

        public LogicLong GetCapitalRaidAllianceId()
        {
            return new LogicLong(this.GetVariableByName("CapitalRaidAllianceIdHigh"), this.GetVariableByName("CapitalRaidAllianceIdLow"));
        }

        public int GetCapitalRaidCalendarEventId()
        {
            return this.GetVariableByName("CapitalRaidCalendarEventId");
        }

        public void MarkCapitalRaidAsSeen(LogicLong raidId)
        {
            if (this.m_allianceId != null)
            {
                this.SetVariableByName("CapitalRaidSeenIdHigh", raidId.GetHigherInt());
                this.SetVariableByName("CapitalRaidSeenIdLow", raidId.GetLowerInt());
            }
        }

        public void MarkChiefsJourneyTownHallAsSeen(int villageType, int level)
        {
            string variable;

            switch (villageType)
            {
                case 0:
                    variable = "ChiefsJourneySeenNewTownHall";
                    break;
                case 1:
                    variable = "ChiefsJourneySeenNewBuilderHall";
                    break;
                default:
                    return;
            }

            if (this.GetVariableByName(variable) < level)
            {
                this.SetVariableByName(variable, level);
            }
        }

        public void MarkDiscountBubbleAsSeen(int timestamp)
        {
            this.SetVariableByName("DiscountBubbleSeenTimestamp", timestamp);
        }

        public void MarkGoldPassInfoScreenTeaserAsSeen(int timestamp)
        {
            this.SetVariableByName("GoldPassInfoScreenTeaserSeenTimestamp", timestamp);
        }

        public void SetSCIDRewardsLastCampaignId(int type, int campaignId)
        {
            switch (type)
            {
                case 1:
                    this.SetVariableByName("LastSCIDShopCampaignId", campaignId);
                    break;
                case 2:
                    this.SetVariableByName("LastSCIDUICampaignId", campaignId);
                    break;
            }
        }

        public void SetTriggerHeroAbilityOnDeathEnabled(bool enabled)
        {
            this.SetVariableByName("TriggerHeroAbilityOnDeath", enabled ? 255 : 0);
        }

        public void SetShowOnlyRelevantTroopRequests(bool enabled)
        {
            this.SetVariableByName("ShowOnlyRelevantTroopRequests", enabled ? 1 : 0);
            this.m_showOnlyRelevantTroopRequests = enabled;
        }

        public void SetShowLastRaidSeasonResultsScreen(bool enabled)
        {
            this.SetVariableByName("ShowLastRaidSeasonResultsScreen", enabled ? 1 : 0);
            this.m_showLastRaidSeasonResultsScreen = enabled;
        }

        public void SetPlayerTags(LogicArrayList<LogicData> playerTags)
        {
            LogicArrayList<LogicData> copy = new LogicArrayList<LogicData>(playerTags.Size());
            copy.AddAll(playerTags);

            this.m_playerTags = copy;
        }

        public void ResetBestHvAttack()
        {
            this.m_bestHvAttackTimestamp = 0;
            this.m_bestHvAttackStars = 0;
            this.m_bestHvAttackDestructionPercentage = 0;
        }

        public void ResetEventBonusUnits()
        {
            this.m_isEventBonusUnitsAdded = false;
        }

        public bool HasBoughtRedPackageThisYear()
        {
            return (this.m_redPackageState & 0x10) != 0;
        }

        public bool IsAllianceLeader()
        {
            return this.IsInAlliance() && this.m_allianceRole == LogicAvatarAllianceRole.LEADER;
        }

        public bool CanEditCapitalLayouts()
        {
            return this.m_allianceRole == LogicAvatarAllianceRole.LEADER || this.m_allianceRole == LogicAvatarAllianceRole.CO_LEADER;
        }

        public bool CanPlayCapital()
        {
            LogicGlobals globals = LogicDataTables.GetGlobals();

            return this.IsInAlliance() && this.m_allianceExpLevel >= globals.GetAllianceLevelCapitalUnlocks() &&
                   this.m_townHallLevel >= globals.GetMinTownHallLevelForCapital();
        }

        public bool HasNewbieProtection()
        {
            return this.m_townHallLevel <= LogicDataTables.GetGlobals().GetNewbieProtectionLevel();
        }

        public bool HasFinishedAgeCheck()
        {
            return LogicMissionData.IsAnyCompleted(this, 25);
        }

        public int GetMaxTroopDonationCount()
        {
            return this.IsInAlliance() && this.m_allianceExpLevel >= 1
                ? LogicDataTables.GetAllianceLevel(this.m_allianceExpLevel).GetTroopDonationLimit()
                : LogicDataTables.GetGlobals().GetMaxTroopDonationCount();
        }

        public int GetMaxSpellDonationCount()
        {
            return this.IsInAlliance() && this.m_allianceExpLevel >= 1
                ? LogicDataTables.GetAllianceLevel(this.m_allianceExpLevel).GetSpellDonationLimit()
                : LogicDataTables.GetGlobals().GetMaxSpellDonationCount();
        }

        public int GetBuilderBaseStarBonusLimit()
        {
            return LogicGamePlayUtil.GetLeagueVillage2(this.m_duelScore).GetStarBonusNumStars();
        }

        public override bool GetHasUnlockedStarBonus()
        {
            return LogicDataTables.GetGlobals().UseStarBonus() && this.m_allianceCastleLevel >= 0;
        }

        public int GetStoreGroup() => this.GetStoreGroup(this.GetLevel()?.GetCalendar());

        public int GetStoreGroup(LogicCalendar calendar)
        {
            if (string.IsNullOrEmpty(this.m_pricingCountry))
                return 100;

            var table = LogicDataTables.GetTable(LogicDataType.REGION);
            for (int i = 0; i < table.GetItemCount(); i++)
            {
                var region = (LogicRegionData) table.GetItemAt(i);
                if (!string.Equals(region.GetCountryCode(true), this.m_pricingCountry, System.StringComparison.OrdinalIgnoreCase))
                    continue;

                int group = 0;
                if (calendar != null)
                {
                    var events = new LogicArrayList<LogicCalendarEvent>();
                    calendar.GetActiveCalendarEventsOfType(LogicCalendarEventStoreGroupOverride.EVENT_TYPE, events);
                    for (int j = 0; j < events.Size(); j++)
                    {
                        var entry = (LogicCalendarEventStoreGroupOverride) events[j];
                        if (entry.HasStoreGroupOverrideForRegion(region))
                            group = LogicMath.Max(group, entry.GetStoreGroupForRegion(region));
                    }
                }

                return group > 0 ? group : region.GetStoreGroup();
            }

            return 100;
        }

        public bool GetDeployStepEnable(LogicNpcData data)
        {
            return this.GetDeployStepDisable(data) == 0;
        }

        public void SetDeployStepEnable(LogicNpcData data, bool enabled)
        {
            this.SetDeployStepDisable(data, enabled ? 0 : 1);
            this.m_listener.CommodityCountChanged(4, data, enabled ? 0 : 1);
        }

        public void ResetNpcTaskData(LogicNpcData data)
        {
            if (data.GetNpcType() == 1 || data.GetNpcType() == 4)
            {
                LogicDataSlot.SetCount(this.m_npcStars, data, 0);
                this.SetNpcRewardClaimed(data, false);
                LogicDataSlot.SetCount(this.m_lootedNpcGold, data, 0);
                LogicDataSlot.SetCount(this.m_lootedNpcElixir, data, 0);
                LogicDataSlot.SetCount(this.m_lootedNpcDarkElixir, data, 0);

                this.m_listener.CommodityCountChanged(0, data, 0);
                this.m_listener.CommodityCountChanged(5, data, 0);
                this.m_listener.CommodityCountChanged(1, data, 0);
                this.m_listener.CommodityCountChanged(2, data, 0);
                this.m_listener.CommodityCountChanged(3, data, 0);
            }
        }

        public bool CanAttackNpc(LogicNpcData data)
        {
            switch (data.GetNpcType())
            {
                case 1:
                    return data.GetEventId() == 0 && LogicDataTables.GetGlobals().IsNpcChallengeTestEnabled();
                case 2:
                    return data.GetTutorialUnlockTownHallLevel() <= this.m_townHallLevel + 1;
                case 3:
                    return true;
                case 4:
                    return false;
            }

            if (data.IsUnlockedInMap(this))
            {
                return true;
            }

            LogicDataTable missionTable = LogicDataTables.GetTable(LogicDataType.MISSION);

            for (int i = 0; i < missionTable.GetItemCount(); i++)
            {
                LogicMissionData missionData = (LogicMissionData) missionTable.GetItemAt(i);

                if (missionData.GetMissionType() == 2 && missionData.GetAttackNpcData() == data && missionData.IsOpenForAvatar(this))
                {
                    return true;
                }
            }

            return false;
        }

        public void StartMaxArmyTimer(int secs)
        {
            this.m_maxArmyTimer.Start(secs, 0);
        }

        public int GetMaxArmyRemainingSeconds()
        {
            return this.m_maxArmyTimer.GetSecondsRemaining();
        }

        public int GetMaxArmyRemainingPausedSeconds()
        {
            return this.m_maxArmyTimer.GetPausedSecondsRemaining();
        }

        public bool IsMaxArmyBoostPaused()
        {
            return this.m_maxArmyTimer.IsPaused();
        }

        public void PauseMaxArmyTimer()
        {
            if (this.m_maxArmyTimer.Pause())
            {
                this.SetMaxedOutArmy(false, true);
            }
        }

        public void ResumeMaxArmyTimer(bool refreshUnits = true)
        {
            if (this.m_maxArmyTimer.Resume())
            {
                this.SetMaxedOutArmy(true, refreshUnits);
            }
        }

        public void FastForwardMaxArmyTimerSeconds(int secs, int timestamp)
        {
            if (this.m_maxArmyTimer.FastForward(secs, timestamp) <= 0)
            {
                this.SetMaxedOutArmy(false, true);
            }
        }

        public override void MaxArmyTickSecond()
        {
            if (this.m_maxedOutArmy && this.m_maxArmyTimer.Tick() <= 0)
            {
                this.SetMaxedOutArmy(false, true);
            }
        }

        public void StartHeroPotionTimer(int secs)
        {
            this.m_heroPotionTimer.Start(secs, 0);
        }

        public int GetHeroPotionRemainingSeconds()
        {
            return this.m_heroPotionTimer.GetSecondsRemaining();
        }

        public int GetHeroPotionRemainingPausedSeconds()
        {
            return this.m_heroPotionTimer.GetPausedSecondsRemaining();
        }

        public bool IsHeroPotionBoostPaused()
        {
            return this.m_heroPotionTimer.IsPaused();
        }

        public void PauseHeroPotionTimer()
        {
            if (this.m_heroPotionTimer.Pause())
            {
                this.m_boosterHp = false;
            }
        }

        public void ResumeHeroPotionTimer()
        {
            if (this.m_heroPotionTimer.Resume())
            {
                this.m_boosterHp = true;
            }
        }

        public void FastForwardHeroPotionTimerSeconds(int secs, int timestamp)
        {
            if (this.m_heroPotionTimer.FastForward(secs, timestamp) <= 0)
            {
                this.m_boosterHp = false;
            }
        }

        public override void HeroPotionTickSecond()
        {
            if (this.m_boosterHp && this.m_heroPotionTimer.Tick() <= 0)
            {
                this.m_boosterHp = false;
            }
        }

        public void StartStarBonusMultiplierTimer(int secs)
        {
            this.m_starBonusMultiplierTimer.Start(secs, 0);
        }

        public int GetStarBonusMultiplierSeconds()
        {
            return this.m_starBonusMultiplierTimer.GetSecondsRemaining();
        }

        public void FastForwardStarBonusMultiplierTimerSeconds(int secs, int timestamp)
        {
            if (this.m_starBonusMultiplierTimer.FastForward(secs, timestamp) <= 0)
            {
                this.SetStarBonusMultiplier(0);
            }
        }

        public override void StarBonusMultiplierTickSecond()
        {
            if (this.m_starBonusMultiplier >= 1 && this.m_starBonusMultiplierTimer.Tick() <= 0)
            {
                this.SetStarBonusMultiplier(0);
            }
        }

        public void AddBanType(int id, int banType, long expirationTime)
        {
            this.m_banInformation.AddBanType(id, banType, expirationTime);
        }

        public void RevokeBan(int id)
        {
            this.m_banInformation.RevokeBan(id);
        }

        public bool IsChatMuted()
        {
            return this.m_banInformation.IsChatMuted(this.m_level.GetGameMode().GetCurrentTime());
        }

        public bool IsAllianceModificationDisabled()
        {
            return this.m_banInformation.IsAllianceModificationDisabled(this.m_level.GetGameMode().GetCurrentTime());
        }

        public bool IsNameChangeDisabled()
        {
            return this.m_banInformation.IsAllianceModificationDisabled(this.m_level.GetGameMode().GetCurrentTime());
        }

        public int GetAntiSpamCooldownLeft(int variableId, int timestamp)
        {
            return this.GetVariableById(variableId) - (timestamp != 0 ? timestamp : this.m_level.GetGameMode().GetCurrentTime());
        }

        public bool IsPVPOnAntiSpamCooldown()
        {
            return this.GetVariableByName("BattleCooldownPVPTimestampSeconds") > this.m_level.GetGameMode().GetCurrentTime();
        }

        public bool IsBuilderBaseOnAntiSpamCooldown()
        {
            return this.GetVariableByName("BattleCooldownBBTimestampSeconds") > this.m_level.GetGameMode().GetCurrentTime();
        }

        public void AddFreeDiamonds(int count, int reason, LogicData data)
        {
            this.m_diamonds += count;
            this.m_freeDiamonds += count;
            this.m_listener.FreeDiamondsAdded(count, reason, data);
        }

        public void AddFreeDiamonds(int count, int reason)
        {
            this.m_diamonds += count;
            this.m_freeDiamonds += count;
            this.m_listener.FreeDiamondsAdded(count, reason);
        }

        public void AddPaidDiamonds(int count)
        {
            this.m_diamonds += count;
        }

        public void AddCapitalResource(int count)
        {
            this.m_capitalResources += count;
            this.m_listener.CapitalResourceChanged(count);
        }

        public void UseCapitalResource(int count)
        {
            this.m_capitalResources -= count;
            this.m_listener.CapitalResourceChanged(-count);
        }

        public override void HandleOverflowMedals(int count)
        {
            int diamonds = LogicDataTables.GetGlobals().GetMedalsConvertedToGems(count);

            if (diamonds >= 1)
            {
                this.AddFreeDiamonds(diamonds, 12);
            }
        }

        public override void HandleOverflowCapitalReward(int count)
        {
            int diamonds = LogicDataTables.GetGlobals().GetCapitalRewardConvertedToGems(count);

            if (diamonds >= 1)
            {
                this.AddFreeDiamonds(diamonds, 16);
            }
        }

        public void AddCapitalReputation(int count)
        {
            if (count < 1)
            {
                return;
            }

            int maxLevel = LogicCapitalReputationData.GetMaxReputationLevel();
            int reward = 0;

            this.m_capitalReputation += count;

            while (true)
            {
                LogicCapitalReputationData data = LogicDataTables.GetCapitalReputationLevel(this.m_capitalReputationLevel);

                if (this.m_capitalReputation < data.GetReputation())
                {
                    break;
                }

                if (this.m_capitalReputationLevel == maxLevel)
                {
                    this.m_capitalReputation = data.GetReputation();
                    break;
                }

                reward += LogicMath.Max(data.GetRewardCurrency(), 0);
                this.m_capitalReputationLevel += 1;
            }

            if (reward != 0)
            {
                this.CommodityCountChangeHelper(0, LogicDataTables.GetCapitalRewardData(), reward);
            }
        }

        // Season payouts ignore storage limits.
        public void RedeemBankedCurrencies()
        {
            LogicResourceData[] bankedResources =
            {
                LogicDataTables.GetBankedGoldData(), LogicDataTables.GetBankedElixirData(), LogicDataTables.GetBankedDarkElixirData(),
                LogicDataTables.GetBankedGold2Data(), LogicDataTables.GetBankedElixir2Data()
            };

            for (int i = 0; i < bankedResources.Length; i++)
            {
                LogicResourceData resourceData = bankedResources[i].GetResourceReferenceData();

                int bankedCount = this.GetResourceCount(bankedResources[i]);
                int count = this.GetResourceCount(resourceData) + bankedCount;

                this.CommodityCountChangeHelper(0, bankedResources[i], -bankedCount);
                this.SetResourceCap(bankedResources[i], 0);
                this.SetResourceCount(resourceData, count);
                this.m_listener.CommodityCountChanged(0, resourceData, count);
            }
        }

        public bool IsBuilderBaseStarBonusEnabled()
        {
            return !this.IsBuilderBaseStarBonusCooldownActive() && !this.m_level.GetMissionManager().IsTutorialV2Active();
        }

        public bool BuilderBaseStarBonusDisableCooldown()
        {
            if (!this.IsBuilderBaseStarBonusCooldownActive())
            {
                return false;
            }

            this.SetVariableByName("LootLimitCooldown", 0);
            this.SetVariableByName("LootLimitWinCount", 0);
            return true;
        }

        public bool DeliverBuilderBaseStarBonus(int goldCount, int elixirCount, int stars, int requiredStars)
        {
            if (!this.IsBuilderBaseStarBonusEnabled())
            {
                return false;
            }

            int totalStars = this.GetBuilderBaseStarBonusProgress() + stars;
            this.SetVariableByName("LootLimitWinCount", totalStars);
            this.m_level.GetGameListener().BuilderBaseStarsAcquired(stars);

            if (totalStars < requiredStars)
            {
                return false;
            }

            this.BuilderBaseStarBonusFilled(totalStars - requiredStars);

            if (goldCount < 1 && elixirCount < 1)
            {
                return false;
            }

            int previousGoldCount = this.GetResourceCount(LogicDataTables.GetGold2Data());
            int previousElixirCount = this.GetResourceCount(LogicDataTables.GetElixir2Data());

            if (goldCount >= 1)
            {
                this.AddResource(0, LogicDataTables.GetGold2Data(), goldCount, this.GetResourceCap(LogicDataTables.GetGold2Data()));
            }

            if (elixirCount >= 1)
            {
                this.AddResource(0, LogicDataTables.GetElixir2Data(), elixirCount, this.GetResourceCap(LogicDataTables.GetElixir2Data()));
            }

            this.m_level.GetGameListener().BuilderBaseStarBonusDelivered(goldCount, elixirCount,
                                                                         this.GetResourceCount(LogicDataTables.GetGold2Data()) - previousGoldCount,
                                                                         this.GetResourceCount(LogicDataTables.GetElixir2Data()) - previousElixirCount);
            return true;
        }

        public int GetFriendsListLastOpenedTime()
        {
            return this.m_level.GetGameMode().GetStartTime() + this.m_level.GetLogicTime().GetTotalMS() / 1000 - this.GetVariableByName("FriendListLastOpened");
        }

        public void SetFriendListOpenedTime()
        {
            this.SetVariableByName("FriendListLastOpened", this.m_level.GetGameMode().GetStartTime() + this.m_level.GetLogicTime().GetTotalMS() / 1000);
        }

        public int GetMatchmakingType()
        {
            return this.m_matchmakingType;
        }

        public void SetMatchmakingType(int value)
        {
            this.m_matchmakingType = value;
        }

        public int GetBuilderBaseAttackCount()
        {
            return this.m_builderBaseAttackCount;
        }

        public void SetBuilderBaseAttackCount(int value)
        {
            this.m_builderBaseAttackCount = value;
        }

        public int GetBuilderBaseDefenseCount()
        {
            return this.m_builderBaseDefenseCount;
        }

        public void SetBuilderBaseDefenseCount(int value)
        {
            this.m_builderBaseDefenseCount = value;
        }

        public int GetNewWarLootGold()
        {
            return this.m_newWarLootGold;
        }

        public void SetNewWarLootGold(int value)
        {
            this.m_newWarLootGold = value;
        }

        public int GetNewWarLootElixir()
        {
            return this.m_newWarLootElixir;
        }

        public void SetNewWarLootElixir(int value)
        {
            this.m_newWarLootElixir = value;
        }

        public int GetNewWarLootDarkElixir()
        {
            return this.m_newWarLootDarkElixir;
        }

        public void SetNewWarLootDarkElixir(int value)
        {
            this.m_newWarLootDarkElixir = value;
        }

        public int GetNewWarLootCommonOre()
        {
            return this.m_newWarLootCommonOre;
        }

        public void SetNewWarLootCommonOre(int value)
        {
            this.m_newWarLootCommonOre = value;
        }

        public int GetNewWarLootRareOre()
        {
            return this.m_newWarLootRareOre;
        }

        public void SetNewWarLootRareOre(int value)
        {
            this.m_newWarLootRareOre = value;
        }

        public int GetNewWarLootEpicOre()
        {
            return this.m_newWarLootEpicOre;
        }

        public void SetNewWarLootEpicOre(int value)
        {
            this.m_newWarLootEpicOre = value;
        }

        public int GetNewArrangedWarType()
        {
            return this.m_newArrangedWarType;
        }

        public void SetNewArrangedWarType(int value)
        {
            this.m_newArrangedWarType = value;
        }

        public int GetEstimatedBirthDate()
        {
            return this.m_estimatedBirthDate;
        }

        public void SetEstimatedBirthDate(int value)
        {
            this.m_estimatedBirthDate = value;
        }

        public int GetAvailableInRecruitRecommenderEndTime()
        {
            return this.m_availableInRecruitRecommenderEndTime;
        }

        public void SetAvailableInRecruitRecommenderEndTime(int value)
        {
            this.m_availableInRecruitRecommenderEndTime = value;
        }

        public int GetOpenIdType()
        {
            return this.m_openIdType;
        }

        public void SetOpenIdType(int value)
        {
            this.m_openIdType = value;
        }

        public int GetTotalSpend()
        {
            return this.m_totalSpend;
        }

        public void SetTotalSpend(int value)
        {
            this.m_totalSpend = value;
        }

        public int GetTotalSpendScid()
        {
            return this.m_totalSpendScid;
        }

        public void SetTotalSpendScid(int value)
        {
            this.m_totalSpendScid = value;
        }

        public int GetAppStore()
        {
            return this.m_appStore;
        }

        public void SetAppStore(int value)
        {
            this.m_appStore = value;
        }

        public int GetCapitalReputation()
        {
            return this.m_capitalReputation;
        }

        public void SetCapitalReputation(int value)
        {
            this.m_capitalReputation = value;
        }

        public override int GetCapitalReputationLevel()
        {
            return this.m_capitalReputationLevel;
        }

        public void SetCapitalReputationLevel(int value)
        {
            this.m_capitalReputationLevel = value;
        }

        public void SetExpendableItems(LogicExpendableCombatItemManager manager)
        {
            this.m_expendableItems.Clear();
            var entries = manager.GetEntries();
            for (int i = 0; i < entries.Size(); i++)
            {
                var entry = entries[i];
                this.m_expendableItems.Add(new LogicExpendableItem(entry.GetExpendableGlobalId(), entry.GetCount(),
                    entry.GetExpiresAt(), entry.GetMatchTypeMask()));
            }
        }

        public int GetExpendableCount(LogicCombatItemData data, int matchType)
        {
            int total = 0;
            for (int i = 0; i < this.m_expendableItems.Size(); i++)
            {
                var entry = this.m_expendableItems[i];
                if (entry.IsAllowed(matchType) && entry.GetData()?.GetCombatItem() == data)
                    total += LogicMath.Min(entry.GetCount(), int.MaxValue - total);
            }
            return total;
        }

        public bool ConsumeExpendable(LogicCombatItemData data, int matchType)
        {
            for (int i = 0; i < this.m_expendableItems.Size(); i++)
            {
                var entry = this.m_expendableItems[i];
                if (entry.GetCount() < 1 || !entry.IsAllowed(matchType) || entry.GetData()?.GetCombatItem() != data)
                    continue;
                entry.SetCount(entry.GetCount() - 1);
                if (entry.GetCount() == 0)
                    this.m_expendableItems.Remove(i);
                this.CommodityCountChangeHelper(matchType, entry.GetData(), 1);
                return true;
            }
            return false;
        }

        public bool HasExpendableItems(int matchType)
        {
            for (int i = 0; i < this.m_expendableItems.Size(); i++)
            {
                var entry = this.m_expendableItems[i];
                if (entry.GetCount() > 0 && entry.IsAllowed(matchType) && entry.GetData()?.GetCombatItem() != null)
                    return true;
            }
            return false;
        }

        // Non-attacking spells block fast forward only.
        public bool HasAttackingExpendableItems(int matchType)
        {
            for (int i = 0; i < this.m_expendableItems.Size(); i++)
            {
                var entry = this.m_expendableItems[i];
                if (entry.GetCount() < 1 || !entry.IsAllowed(matchType))
                    continue;
                var item = entry.GetData()?.GetCombatItem();
                if (item is LogicCharacterData troop && troop.GetProductionQueueType() == LogicCombatItemData.COMBAT_ITEM_TYPE_CHARACTER &&
                    troop.IsConsideredAttackingUnit(0, true))
                    return true;
                if (item is LogicSpellData spell && spell.IsConsideredAttackingSpell(0, true))
                    return true;
            }
            return false;
        }

        internal void RemovePendingExpendableItems()
        {
            for (int i = 0; i < this.m_pendingExpendableConsumptions.Size(); i++)
            {
                LogicPendingExpendableConsumption consumption = this.m_pendingExpendableConsumptions[i];

                if (consumption.GetData() is not LogicExpendableCombatItemData data)
                {
                    continue;
                }

                int count = consumption.GetCount();

                for (int j = 0; j < this.m_expendableItems.Size() && count > 0; j++)
                {
                    LogicExpendableItem item = this.m_expendableItems[j];

                    if (item.GetExpendableGlobalId() != data.GetGlobalID() || !item.IsAllowed(consumption.GetLevel()) || item.GetCount() <= 0)
                    {
                        continue;
                    }

                    int removed = LogicMath.Min(count, item.GetCount());

                    count -= removed;
                    item.SetCount(item.GetCount() - removed);

                    if (item.GetCount() == 0)
                    {
                        this.m_expendableItems.Remove(j--);
                    }
                }
            }
        }

        public LogicArrayList<LogicPendingExpendableConsumption> GetPendingExpendableConsumptions() => this.m_pendingExpendableConsumptions;

        public override int GetPendingExpendableConsumption(LogicData data, int matchType)
        {
            for (int i = 0; i < this.m_pendingExpendableConsumptions.Size(); i++)
            {
                if (this.m_pendingExpendableConsumptions[i].GetData() == data && this.m_pendingExpendableConsumptions[i].GetLevel() == matchType)
                {
                    return this.m_pendingExpendableConsumptions[i].GetCount();
                }
            }

            return 0;
        }

        // Sort by match type, then item ID.
        public override void SetPendingExpendableConsumption(LogicData data, int matchType, int count)
        {
            LogicArrayList<LogicPendingExpendableConsumption> pending = this.m_pendingExpendableConsumptions;
            int index = 0;

            while (index < pending.Size() && (pending[index].GetLevel() < matchType ||
                                              pending[index].GetLevel() == matchType && pending[index].GetData().GetGlobalID() < data.GetGlobalID()))
            {
                index += 1;
            }

            if (index < pending.Size() && pending[index].GetData() == data && pending[index].GetLevel() == matchType)
            {
                if (count >= 1)
                {
                    pending[index].SetCount(count);
                }
                else
                {
                    pending.Remove(index);
                }
            }
            else if (count >= 1)
            {
                pending.Add(index, new LogicPendingExpendableConsumption(data, matchType, count));
            }
        }

        public override void SetPendingHeroProgressionStars(LogicHeroData data, int stars)
        {
            if (stars >= 1)
            {
                this.m_pendingHeroProgressionAttack ??= new LogicPendingHeroProgressionAttack();
            }

            this.m_pendingHeroProgressionAttack?.SetHeroStars(data, stars);
            this.ClearEmptyPendingHeroProgressionAttack();
        }

        public override void SetPendingHeroProgressionStars(LogicCharacterItemData data, int stars)
        {
            if (stars >= 1)
            {
                this.m_pendingHeroProgressionAttack ??= new LogicPendingHeroProgressionAttack();
            }

            this.m_pendingHeroProgressionAttack?.SetEquipmentStars(data, stars);
            this.ClearEmptyPendingHeroProgressionAttack();
        }

        internal LogicPendingHeroProgressionAttack GetPendingHeroProgressionAttack()
        {
            return this.m_pendingHeroProgressionAttack;
        }

        internal void AddPendingHeroProgressionStars(int stars, LogicArrayList<int> heroIds, LogicArrayList<int> equipmentIds)
        {
            this.m_pendingHeroProgressionAttack ??= new LogicPendingHeroProgressionAttack();
            this.m_pendingHeroProgressionAttack.AddStars(stars, heroIds, equipmentIds);
        }

        internal void ClearPendingHeroProgressionAttack()
        {
            LogicPendingHeroProgressionAttack attack = this.m_pendingHeroProgressionAttack;

            for (int i = 0; i < attack.GetHeroCount(); i++)
            {
                if (LogicDataTables.GetDataById(attack.GetHeroId(i)) is LogicHeroData hero)
                {
                    this.m_listener?.CommodityCountChanged(7, hero, 0, 0);
                }
            }

            for (int i = 0; i < attack.GetEquipmentCount(); i++)
            {
                if (LogicDataTables.GetDataById(attack.GetEquipmentId(i)) is LogicCharacterItemData item)
                {
                    this.m_listener?.CommodityCountChanged(5, item, 0, 0);
                }
            }

            this.m_pendingHeroProgressionAttack = null;
        }

        private void ClearEmptyPendingHeroProgressionAttack()
        {
            if (this.m_pendingHeroProgressionAttack != null && this.m_pendingHeroProgressionAttack.IsEmpty())
            {
                this.m_pendingHeroProgressionAttack = null;
            }
        }

        public int GetCapitalResources()
        {
            return this.m_capitalResources;
        }

        public void SetCapitalResources(int value)
        {
            this.m_capitalResources = value;
        }

        public int GetLockedEventId()
        {
            return this.m_lockedEventId;
        }

        public void SetLockedEventId(int value)
        {
            this.m_lockedEventId = value;
        }

        public bool GetRestricted()
        {
            return this.m_restricted;
        }

        public void SetRestricted(bool value)
        {
            this.m_restricted = value;
        }

        public bool GetAvailableForRecruitment()
        {
            return this.m_availableForRecruitment;
        }

        public void SetAvailableForRecruitment(bool value)
        {
            this.m_availableForRecruitment = value;
        }

        public bool GetLeased()
        {
            return this.m_leased;
        }

        public void SetLeased(bool value)
        {
            this.m_leased = value;
        }

        public bool GetIsEventBonusUnitsAdded()
        {
            return this.m_isEventBonusUnitsAdded;
        }

        public void SetIsEventBonusUnitsAdded(bool value)
        {
            this.m_isEventBonusUnitsAdded = value;
        }

        public string GetCreateCountry()
        {
            return this.m_createCountry;
        }

        public void SetCreateCountry(string value)
        {
            this.m_createCountry = value;
        }

        public string GetPricingCountry()
        {
            return this.m_pricingCountry;
        }

        public void SetPricingCountry(string value)
        {
            this.m_pricingCountry = value;
        }

        public string GetOpenId()
        {
            return this.m_openId;
        }

        public void SetOpenId(string value)
        {
            this.m_openId = value;
        }

        public LogicLong GetAccountId()
        {
            return this.m_accountId;
        }

        public void SetAccountId(LogicLong value)
        {
            this.m_accountId = value;
        }

        public LogicLong GetLockedAllianceId()
        {
            return this.m_lockedAllianceId;
        }

        public void SetLockedAllianceId(LogicLong value)
        {
            this.m_lockedAllianceId = value;
        }

        public int GetBestHvAttackDestructionPercentage()
        {
            return this.m_bestHvAttackDestructionPercentage;
        }

        public void SetBestHvAttackDestructionPercentage(int value)
        {
            this.m_bestHvAttackDestructionPercentage = value;
        }

        public long GetBestHvAttackTimestamp()
        {
            return this.m_bestHvAttackTimestamp;
        }

        public void SetBestHvAttackTimestamp(long value)
        {
            this.m_bestHvAttackTimestamp = value;
        }

        public LogicArrayList<LogicData> GetPlayerTags()
        {
            return this.m_playerTags;
        }

        public LogicAvatarTournamentStats GetAvatarTournamentStats()
        {
            return this.m_avatarTournamentStats;
        }

        public void SetAvatarTournamentStats(LogicAvatarTournamentStats value)
        {
            this.m_avatarTournamentStats = value;
        }

        public LogicAvatarTournamentStats GetAvatarDuelTournamentStats()
        {
            return this.m_avatarDuelTournamentStats;
        }

        public void SetAvatarDuelTournamentStats(LogicAvatarTournamentStats value)
        {
            this.m_avatarDuelTournamentStats = value;
        }

        public LogicAvatarPrivacyPreferences GetPrivacyPreferences()
        {
            return this.m_privacyPreferences;
        }

        public void SetPrivacyPreferences(LogicAvatarPrivacyPreferences value)
        {
            this.m_privacyPreferences = value;
        }

        public LogicAvatarPushNotificationSettings GetPushNotificationSettings()
        {
            return this.m_pushNotificationSettings;
        }

        public void SetPushNotificationSettings(LogicAvatarPushNotificationSettings value)
        {
            this.m_pushNotificationSettings = value;
        }

        public LogicBanInfoContainer GetBanInformation()
        {
            return this.m_banInformation;
        }

        public void SetBanInformation(LogicBanInfoContainer value)
        {
            this.m_banInformation = value;
        }

        public LogicBattlePassSeason GetReengagementChallengesSeason()
        {
            return this.m_reengagementChallengesSeason;
        }

        public void SetReengagementChallengesSeason(LogicBattlePassSeason value)
        {
            this.m_reengagementChallengesSeason = value;
        }

        public int GetTaskEventProgress(LogicCalendarEvent calendarEvent)
        {
            return calendarEvent.GetCalendarEventType() == LogicCalendarEvent.EVENT_TYPE_TASK_NPC_CHALLENGE
                ? this.GetNpcStars(((LogicCalendarEventTaskNpcChallenge) calendarEvent).GetEventSlot())
                : this.GetVariableById(((LogicCalendarEventTask) calendarEvent).GetProgressVariableId());
        }

        public void SetTaskEventProgress(LogicCalendarEvent calendarEvent, int count)
        {
            if (calendarEvent.GetCalendarEventType() != LogicCalendarEvent.EVENT_TYPE_TASK_NPC_CHALLENGE)
            {
                this.SetVariableById(((LogicCalendarEventTask) calendarEvent).GetProgressVariableId(), count);
            }
        }

        public LogicTask GetAllianceGamesTask()
        {
            return this.m_allianceGamesTask;
        }

        public LogicTaskProgress GetAllianceGamesTaskProgress()
        {
            return this.m_allianceGamesTaskProgress;
        }

        public void SetAllianceGamesTaskProgress(LogicTaskProgress value)
        {
            this.m_allianceGamesTaskProgress = value;
        }

        public int GetAllianceUnitSiegeMachineVisitCapacity()
        {
            return this.m_allianceUnitSiegeMachineVisitCapacity;
        }

        public void SetAllianceUnitSiegeMachineVisitCapacity(int value)
        {
            this.m_allianceUnitSiegeMachineVisitCapacity = value;
        }

        public void AddEventBonusUnits(LogicCalendar calendar)
        {
            if (this.m_isEventBonusUnitsAdded)
            {
                return;
            }

            this.m_isEventBonusUnitsAdded = true;

            LogicArrayList<LogicCalendarBonusMultiplayerTroop> troops = new LogicArrayList<LogicCalendarBonusMultiplayerTroop>();
            calendar.GetBonusMultiplayerTroops(troops, this.GetTownHallLevel());

            for (int i = 0; i < troops.Size(); i++)
            {
                this.SetUnitCount(troops[i].GetData(), this.GetUnitCount(troops[i].GetData()) + troops[i].GetCount());
            }
        }

        public int GetRedPackageState()
        {
            return this.m_redPackageState;
        }

        public int GetNumberOfRedPackageBadges()
        {
            int count = 0;

            for (int i = 4; i < 17; i *= 2)
            {
                if ((this.m_redPackageState & i) != 0)
                    count += 1;
            }

            return count;
        }

        public void SetRedPackageState(int state)
        {
            if (this.m_redPackageState != state)
            {
                this.m_redPackageState = state;
                this.m_listener.REDPackageStateChanged(state);
            }
        }

        public void ClearRedPackageQueryState()
        {
            this.m_redPackageState &= 252;
        }

        public override void Decode(ByteStream stream)
        {
            this.m_avatarId = stream.ReadLong();
            this.m_currentHomeId = stream.ReadLong();

            if (stream.ReadBoolean())
            {
                this.m_allianceId = stream.ReadLong();
                this.m_allianceName = stream.ReadString(900000);
                this.m_allianceBadgeInfo = stream.ReadInt();
                this.m_allianceRole = (LogicAvatarAllianceRole) stream.ReadInt();
                this.m_allianceExpLevel = stream.ReadInt();
            }
            else
            {
                this.m_allianceId = null;
            }

            this.m_prestigeScore = stream.ReadInt();
            this.m_duelPrestigeScore = stream.ReadInt();

            this.m_avatarTournamentStats.Decode(stream);
            this.m_avatarDuelTournamentStats.Decode(stream);

            this.m_duelWinCount = stream.ReadInt();
            this.m_duelLoseCount = stream.ReadInt();
            this.m_duelDrawCount = stream.ReadInt();
            this.m_builderBaseAttackCount = stream.ReadInt();
            this.m_builderBaseDefenseCount = stream.ReadInt();
            this.m_leagueType = LogicMath.Max(0, stream.ReadInt());

            this.m_allianceCastleLevel = (sbyte) stream.ReadByte();
            this.m_allianceCastleTotalCapacity = stream.ReadByte();
            this.m_allianceCastleUsedCapacity = stream.ReadByte();
            this.m_allianceCastleTotalSpellCapacity = stream.ReadByte();
            this.m_allianceCastleUsedSpellCapacity = stream.ReadByte();
            this.m_allianceCastleTotalSiegeMachineCapacity = stream.ReadByte();
            this.m_allianceCastleUsedSiegeMachineCapacity = stream.ReadByte();
            this.m_townHallLevel = stream.ReadByte();
            this.m_townHallLevelVillage2 = stream.ReadByte();
            this.m_laboratoryLevel = stream.ReadByte();
            this.m_laboratoryLevelVillage2 = stream.ReadByte();
            this.m_petShopLevel = (sbyte) stream.ReadByte();
            this.m_recoveryBuildingLevel = (sbyte) stream.ReadByte();
            this.m_barrackLevel = (sbyte) stream.ReadByte();
            this.m_darkBarrackLevel = (sbyte) stream.ReadByte();
            this.m_squadBarrackLevel = (sbyte) stream.ReadByte();
            this.m_spellFactoryLevel = (sbyte) stream.ReadByte();
            this.m_darkSpellFactoryLevel = (sbyte) stream.ReadByte();
            this.m_workshopLevel = (sbyte) stream.ReadByte();
            this.m_blacksmithLevel = (sbyte) stream.ReadByte();
            this.m_heroTavernLevel = (sbyte) stream.ReadByte();

            this.m_name = stream.ReadString(900000);
            this.m_facebookId = stream.ReadString(900000);

            this.m_expLevel = stream.ReadInt();
            this.m_expPoints = stream.ReadInt();
            this.m_diamonds = stream.ReadInt();
            this.m_freeDiamonds = stream.ReadInt();
            this.m_attackRating = stream.ReadInt();
            this.m_attackKFactor = stream.ReadInt();
            this.m_score = stream.ReadInt();
            this.m_duelScore = stream.ReadInt();
            this.m_attackWinCount = stream.ReadInt();
            this.m_attackLoseCount = stream.ReadInt();
            this.m_defenseWinCount = stream.ReadInt();
            this.m_defenseLoseCount = stream.ReadInt();
            this.m_bestHvAttackStars = stream.ReadInt();
            this.m_bestHvAttackDestructionPercentage = stream.ReadInt();
            this.m_bestHvAttackTimestamp = stream.ReadLongLong();

            this.m_newWarLootGold = stream.ReadInt();
            this.m_newWarLootElixir = stream.ReadInt();
            this.m_newWarLootDarkElixir = stream.ReadInt();
            this.m_newWarLootCommonOre = stream.ReadInt();
            this.m_newWarLootRareOre = stream.ReadInt();
            this.m_newWarLootEpicOre = stream.ReadInt();
            this.m_newArrangedWarType = stream.ReadInt();

            this.m_matchmakingType = stream.ReadInt();

            if (stream.ReadBoolean())
                this.m_newWarLootDate = stream.ReadLong();
            else
                this.m_newWarLootDate = null;

            this.m_nameSetByUser = stream.ReadBoolean();
            this.m_allianceChatFilterEnabled = stream.ReadBoolean();
            this.m_restricted = stream.ReadBoolean();
            this.m_nameChangeState = stream.ReadInt();
            this.m_cumulativePurchasedDiamonds = stream.ReadInt();
            this.m_redPackageState = stream.ReadInt();
            this.m_personalWarPreference = stream.ReadInt();
            this.m_currentAttackCountSinceShield = stream.ReadInt();
            this.m_currentDefenseCountSinceShield = stream.ReadInt();

            if (stream.ReadBoolean())
            {
                this.m_challengeState = stream.ReadInt();
                this.m_challengeId = stream.ReadLong();
            }
            else
            {
                this.m_challengeId = null;
            }

            this.m_allianceGamesTask = null;
            this.m_allianceGamesTaskProgress = null;

            if (stream.ReadBoolean())
            {
                this.m_allianceGamesTask = new LogicTask();
                this.m_allianceGamesTask.Decode(stream);
                this.m_allianceGamesTaskProgress = new LogicTaskProgress();
                this.m_allianceGamesTaskProgress.Decode(stream);
            }

            this.ClearUnitSlotArray(this.m_allianceUnitCount);
            this.m_variables.Clear();
            this.m_achievementRewardClaimed.Clear();

            foreach (LogicArrayList<LogicDataSlot> slots in new[]
                     {
                         this.m_resourceCap,
                         this.m_resourceCount,
                         this.m_combatItemCount[LogicCombatItemData.COMBAT_ITEM_TYPE_CHARACTER],
                         this.m_combatItemUpgrade[LogicCombatItemData.COMBAT_ITEM_TYPE_CHARACTER],
                         this.m_combatItemCount[LogicCombatItemData.COMBAT_ITEM_TYPE_SPELL],
                         this.m_combatItemUpgrade[LogicCombatItemData.COMBAT_ITEM_TYPE_SPELL],
                         this.m_combatItemUpgrade[LogicCombatItemData.COMBAT_ITEM_TYPE_HERO],
                         this.m_combatItemCount[LogicCombatItemData.COMBAT_ITEM_TYPE_SIEGE_MACHINE],
                         this.m_combatItemUpgrade[LogicCombatItemData.COMBAT_ITEM_TYPE_SIEGE_MACHINE],
                         this.m_combatItemUpgrade[LogicCombatItemData.COMBAT_ITEM_TYPE_PET]
                     })
            {
                slots.Clear();
                for (int count = stream.ReadInt(); count > 0; count--)
                {
                    LogicDataSlot slot = new LogicDataSlot(null, 0);
                    slot.Decode(stream);
                    if (slot.GetData() != null)
                        slots.Add(slot);
                }
            }

            // Unresolved slots still count towards the table limit.
            void DecodeDataSlots(LogicArrayList<LogicDataSlot> slots, int maximum)
            {
                slots.Clear();
                int count = stream.ReadVInt();
                if (maximum > 0 && count > maximum)
                {
                    System.Diagnostics.Trace.TraceWarning($"LogicDataSlot::decode excessive item count {count} > {maximum}");
                    count = maximum;
                }
                for (int i = 0; i < count; i++)
                {
                    LogicDataSlot slot = new LogicDataSlot(null, 0);
                    slot.Decode(stream);
                    slots.Add(slot);
                }
            }

            int heroLimit = LogicDataTables.GetTable(LogicDataType.HERO)?.GetItemCount() ?? 1024;
            DecodeDataSlots(this.m_heroRegenTime, heroLimit);
            DecodeDataSlots(this.m_heroRegenTimeSecondary, heroLimit);
            DecodeDataSlots(this.m_heroState, heroLimit);

            int allianceUnitSize = stream.ReadInt();
            for (int i = 0; i < allianceUnitSize; i++)
            {
                LogicUnitSlot slot = new LogicUnitSlot(null, 0, 0);
                slot.Decode(stream);
                if (slot.GetData() != null)
                    this.m_allianceUnitCount.Add(slot);
                else
                    slot.Destruct();
            }

            this.m_completedMissions.Decode(stream);
            this.m_completedCapitalMissions.Decode(stream);

            int achClaimedSize = stream.ReadInt();
            for (int i = 0; i < achClaimedSize; i++)
            {
                LogicAchievementData data = (LogicAchievementData) ByteStreamHelper.ReadDataReference(stream, LogicDataType.ACHIEVEMENT);
                if (data != null)
                    this.m_achievementRewardClaimed.Add(data);
            }

            foreach (LogicArrayList<LogicDataSlot> slots in new[]
                     {
                         this.m_achievementProgress,
                         this.m_npcStars
                     })
            {
                slots.Clear();
                for (int count = stream.ReadInt(); count > 0; count--)
                {
                    LogicDataSlot slot = new LogicDataSlot(null, 0);
                    slot.Decode(stream);
                    if (slot.GetData() != null)
                        slots.Add(slot);
                }
            }

            this.m_npcRewardClaimed.Clear();
            for (int count = stream.ReadInt(); count > 0; count--)
            {
                LogicData npc = ByteStreamHelper.ReadDataReference(stream, LogicDataType.NPC);
                if (npc != null)
                    this.m_npcRewardClaimed.Add(npc);
            }

            foreach (LogicArrayList<LogicDataSlot> slots in new[]
                     {
                         this.m_lootedNpcGold,
                         this.m_lootedNpcElixir,
                         this.m_lootedNpcDarkElixir,
                         this.m_deployStepDisable
                     })
            {
                slots.Clear();
                for (int count = stream.ReadInt(); count > 0; count--)
                {
                    LogicDataSlot slot = new LogicDataSlot(null, 0);
                    slot.Decode(stream);
                    if (slot.GetData() != null)
                        slots.Add(slot);
                }
            }

            this.m_allianceUnitTroopVisitCapacity = stream.ReadInt();
            this.m_allianceUnitSpellVisitCapacity = stream.ReadInt();
            this.m_allianceUnitSiegeMachineVisitCapacity = stream.ReadInt();

            foreach (LogicArrayList<LogicDataSlot> slots in new[]
                     {
                         this.m_previousHeroMode,
                         this.m_heroMode
                     })
            {
                slots.Clear();
                for (int count = stream.ReadInt(); count > 0; count--)
                {
                    LogicDataSlot slot = new LogicDataSlot(null, 0);
                    slot.Decode(stream);
                    if (slot.GetData() != null)
                        slots.Add(slot);
                }
            }

            this.m_selectedBuilderBaseHero = (LogicHeroData) ByteStreamHelper.ReadDataReference(stream, LogicDataType.HERO);

            int variableCount = stream.ReadInt();
            for (int i = 0; i < variableCount; i++)
                this.m_variables.Add(stream.ReadInt());
            this.ExtendVariables();

            foreach (LogicArrayList<LogicDataSlot> slots in new[]
                     {
                         this.m_previousArmy,
                         this.m_friendlyArmy,
                         this.m_capitalFriendlyArmy,
                         this.m_unitCounterForEvent,
                         this.m_freeUnitCount,
                         this.m_boosterCount,
                         this.m_selectedSkin
                     })
            {
                slots.Clear();
                for (int count = stream.ReadInt(); count > 0; count--)
                {
                    LogicDataSlot slot = new LogicDataSlot(null, 0);
                    slot.Decode(stream);
                    if (slot.GetData() != null)
                        slots.Add(slot);
                }
            }

            this.m_selectedPet.Clear();
            for (int count = stream.ReadInt(); count > 0; count--)
            {
                LogicDataPair entry = new LogicDataPair();
                entry.Decode(stream);
                if (entry.GetFirst() != null)
                    this.m_selectedPet.Add(entry);
            }
            this.m_upgradingPet = ByteStreamHelper.ReadDataReference(stream, LogicDataType.PET);
            this.m_availableForRecruitment = stream.ReadBoolean();
            this.m_playerTags.Clear();
            for (int count = stream.ReadInt(); count > 0; count--)
            {
                LogicData entry = ByteStreamHelper.ReadDataReference(stream, LogicDataType.PLAYER_TAG);
                if (entry != null)
                    this.m_playerTags.Add(entry);
            }

            this.RefreshBattleAllianceUnits();
            this.m_showOnlyRelevantTroopRequests = this.GetVariableById(24) != 0;
            this.m_showLastRaidSeasonResultsScreen = this.GetVariableById(115) != 0;
            this.m_estimatedBirthDate = stream.ReadInt();
            this.m_createCountry = stream.ReadString(900000);
            this.m_pricingCountry = stream.ReadStringReference(900000);
            this.m_availableInRecruitRecommenderEndTime = stream.ReadInt();
            this.m_accountId = stream.ReadLong();
            this.m_openId = stream.ReadString(900000);
            this.m_openIdType = stream.ReadVInt();
            this.m_totalSpend = stream.ReadVInt();
            this.m_totalSpendScid = stream.ReadVInt();
            this.m_appStore = stream.ReadVInt();
            this.m_capitalReputation = stream.ReadVInt();
            this.m_capitalReputationLevel = stream.ReadVInt();
            this.m_capitalResources = stream.ReadVInt();

            this.m_ownedBuildingParts.Clear();
            for (int count = stream.ReadVInt(); count > 0; count--)
            {
                LogicData entry = ByteStreamHelper.ReadDataReference(stream, LogicDataType.BUILDING_PART);
                if (entry != null)
                    this.m_ownedBuildingParts.Add(entry);
            }
            this.m_builderBaseUnitSlots.Clear();
            for (int count = stream.ReadVInt(); count > 0; count--)
            {
                LogicBuilderBaseUnitSlot entry = new LogicBuilderBaseUnitSlot();
                entry.Decode(stream);
                this.m_builderBaseUnitSlots.Add(entry);
            }
            this.ClearBuilderBaseChangedUnitSlots();
            for (int count = stream.ReadVInt(); count > 0; count--)
            {
                LogicDataPair entry = new LogicDataPair();
                entry.Decode(stream);
                this.m_builderBaseChangedUnitSlots.Add(entry);
            }
            this.m_reengagementChallengesSeason = stream.ReadBoolean() ? new LogicBattlePassSeason() : null;
            this.m_reengagementChallengesSeason?.Decode(stream);
            this.m_banInformation.Decode(stream);

            this.m_characterItemClaimed.Clear();
            for (int count = stream.ReadVInt(); count > 0; count--)
            {
                LogicData entry = ByteStreamHelper.ReadDataReference(stream, LogicDataType.CHARACTER_ITEM);
                if (entry != null)
                    this.m_characterItemClaimed.Add(entry);
            }
            int equipmentLimit = LogicDataTables.GetTable(LogicDataType.CHARACTER_ITEM)?.GetItemCount() ?? 1024;
            DecodeDataSlots(this.m_characterItemUpgrade, equipmentLimit);

            this.m_characterItemEquippedCharacter.Clear();
            int pairCount = stream.ReadVInt();
            if (equipmentLimit > 0 && pairCount > equipmentLimit)
                pairCount = equipmentLimit;
            for (int i = 0; i < pairCount; i++)
            {
                LogicDataPair entry = new LogicDataPair();
                entry.Decode(stream);
                this.m_characterItemEquippedCharacter.Add(entry);
            }
            DecodeDataSlots(this.m_characterItemEquippedSlot, equipmentLimit);
            DecodeDataSlots(this.m_characterItemInteractionState, equipmentLimit);

            this.m_ownedEmotes.Clear();
            for (int count = stream.ReadVInt(); count > 0; count--)
            {
                LogicData emote = ByteStreamHelper.ReadDataReference(stream, LogicDataType.EMOTE);
                if (emote != null)
                    this.m_ownedEmotes.Add(emote);
            }
            this.NormalizeOwnedEmotes();

            // Read all action slots, keep six.
            this.m_actionEmotes.Clear();
            for (int count = stream.ReadVInt(); count > 0; count--)
            {
                int value = stream.ReadVInt();
                if (this.m_actionEmotes.Size() < 6)
                    this.m_actionEmotes.Add(value);
            }
            while (this.m_actionEmotes.Size() < 6)
                this.m_actionEmotes.Add(0);

            this.m_leased = stream.ReadBoolean();
            this.m_isEventBonusUnitsAdded = stream.ReadBoolean();
            this.m_pushNotificationSettings.Decode(stream);
            this.m_leagueGroupId = stream.ReadBoolean() ? stream.ReadLong() : null;
            this.m_leagueSeasonId = stream.ReadLongLong();
            this.m_leaguePreviousSeasonId = stream.ReadLongLong();
            this.m_consumableMaxOutTroops = stream.ReadBoolean();
            this.m_consumableMaxOutSpells = stream.ReadBoolean();
            this.m_consumableMaxOutHeroes = stream.ReadBoolean();
            this.m_consumableMaxOutPets = stream.ReadBoolean();
            this.m_consumableMaxOutEquipment = stream.ReadBoolean();
            this.m_starBonusStackedByBeingAway = stream.ReadBoolean();
            ByteStreamHelper.ReadIntArrayList(stream, this.m_activeConsumableGlobalIds);
            this.m_allowDirectHeroControlWhenAttacked = stream.ReadBoolean();

            this.m_homeVillageHeroLineUp.Clear();
            for (int count = stream.ReadVInt(); count > 0; count--)
            {
                LogicData entry = ByteStreamHelper.ReadDataReference(stream, LogicDataType.HERO);
                if (entry != null)
                    this.m_homeVillageHeroLineUp.Add(entry);
            }
            this.m_numHeroSlots = stream.ReadVInt();
            this.m_friendlyAllianceUnitCount.Clear();
            for (int count = stream.ReadVInt(); count > 0; count--)
            {
                LogicUnitSlot entry = new LogicUnitSlot(null, 0, 0);
                entry.Decode(stream);
                if (entry.GetData() != null)
                    this.m_friendlyAllianceUnitCount.Add(entry);
            }
            this.m_lockedEventId = stream.ReadVInt();
            this.m_lockedAllianceId = stream.ReadBoolean() ? stream.ReadLong() : null;

            this.m_leagueSignUp = stream.ReadVLong();
            this.m_leagueTier = stream.ReadInt();
            this.m_leagueChangeReason = stream.ReadInt();
            this.m_previousGroupId = stream.ReadBoolean() ? stream.ReadLong() : null;
            this.m_lastLegendKickTime = stream.ReadLongLong();
            this.m_bestLeagueTier = stream.ReadInt();
            this.m_bestLeagueRank = stream.ReadInt();
            this.m_bestLeagueTime = stream.ReadLongLong();
            this.m_bestReachedLeagueTier = stream.ReadInt();
            this.m_legacyBestAvatarTournamentRank = stream.ReadInt();
            this.m_legacyBestAvatarTournamentScore = stream.ReadInt();
            this.m_legacyBestAvatarTournamentPrestige = stream.ReadInt();
            this.m_legacyBestAvatarTournamentMonth = stream.ReadInt();
            this.m_legacyBestAvatarTournamentYear = stream.ReadInt();

            this.m_eventBoostedObjects.Clear();
            for (int count = stream.ReadVInt(); count > 0; count--)
            {
                LogicData data = ByteStreamHelper.ReadDataReference(stream);
                if (data != null)
                    this.m_eventBoostedObjects.Add(data);
            }

            this.m_pendingHeroProgressionAttack = stream.ReadVInt() != 0 ? new LogicPendingHeroProgressionAttack() : null;
            this.m_pendingHeroProgressionAttack?.Decode(stream);
            this.m_resourceCraftingNeeded.Clear();
            for (int count = stream.ReadVInt(); count > 0; count--)
            {
                LogicDataSlot slot = new LogicDataSlot(null, 0);
                slot.Decode(stream);
                this.m_resourceCraftingNeeded.Add(slot);
            }

            this.m_expendableItems.Clear();
            for (int count = stream.ReadVInt(); count > 0; count--)
            {
                LogicExpendableItem item = new LogicExpendableItem();
                item.Decode(stream);
                if (this.m_expendableItems.Size() < 256)
                    this.m_expendableItems.Add(item);
            }

            this.m_pendingExpendableConsumptions.Clear();
            for (int count = stream.ReadVInt(); count > 0; count--)
            {
                LogicPendingExpendableConsumption item = new LogicPendingExpendableConsumption();
                item.Decode(stream);
                if (this.m_pendingExpendableConsumptions.Size() < 256)
                    this.m_pendingExpendableConsumptions.Add(item);
            }
        }

        public override void Encode(ChecksumEncoder encoder)
        {
            LogicLong id = this.m_avatarId ?? new LogicLong(0, 0);
            LogicLong homeId = this.m_currentHomeId ?? id;

            encoder.WriteLong(id);
            encoder.WriteLong(homeId);

            if (this.m_allianceId != null)
            {
                encoder.WriteBoolean(true);
                encoder.WriteLong(this.m_allianceId);
                encoder.WriteString(this.m_allianceName);
                encoder.WriteInt(this.m_allianceBadgeInfo);
                encoder.WriteInt((int) this.m_allianceRole);
                encoder.WriteInt(this.m_allianceExpLevel);
            }
            else
            {
                encoder.WriteBoolean(false);
            }

            encoder.WriteInt(this.m_prestigeScore);
            encoder.WriteInt(this.m_duelPrestigeScore);

            this.m_avatarTournamentStats.Encode(encoder);
            this.m_avatarDuelTournamentStats.Encode(encoder);

            encoder.WriteInt(this.m_duelWinCount);
            encoder.WriteInt(this.m_duelLoseCount);
            encoder.WriteInt(this.m_duelDrawCount);
            encoder.WriteInt(this.m_builderBaseAttackCount);
            encoder.WriteInt(this.m_builderBaseDefenseCount);
            encoder.WriteInt(this.m_leagueType);

            encoder.WriteByte((byte) this.m_allianceCastleLevel);
            encoder.WriteByte((byte) this.m_allianceCastleTotalCapacity);
            encoder.WriteByte((byte) this.m_allianceCastleUsedCapacity);
            encoder.WriteByte((byte) this.m_allianceCastleTotalSpellCapacity);
            encoder.WriteByte((byte) this.m_allianceCastleUsedSpellCapacity);
            encoder.WriteByte((byte) this.m_allianceCastleTotalSiegeMachineCapacity);
            encoder.WriteByte((byte) this.m_allianceCastleUsedSiegeMachineCapacity);
            encoder.WriteByte((byte) this.m_townHallLevel);
            encoder.WriteByte((byte) this.m_townHallLevelVillage2);
            encoder.WriteByte((byte) this.m_laboratoryLevel);
            encoder.WriteByte((byte) this.m_laboratoryLevelVillage2);
            encoder.WriteByte((byte) this.m_petShopLevel);
            encoder.WriteByte((byte) this.m_recoveryBuildingLevel);
            encoder.WriteByte((byte) this.m_barrackLevel);
            encoder.WriteByte((byte) this.m_darkBarrackLevel);
            encoder.WriteByte((byte) this.m_squadBarrackLevel);
            encoder.WriteByte((byte) this.m_spellFactoryLevel);
            encoder.WriteByte((byte) this.m_darkSpellFactoryLevel);
            encoder.WriteByte((byte) this.m_workshopLevel);
            encoder.WriteByte((byte) this.m_blacksmithLevel);
            encoder.WriteByte((byte) this.m_heroTavernLevel);

            encoder.WriteString(this.m_name ?? string.Empty);
            encoder.WriteString(null); // Reserved Facebook ID.

            encoder.WriteInt(this.m_expLevel);
            encoder.WriteInt(this.m_expPoints);
            encoder.WriteInt(this.m_diamonds);
            encoder.WriteInt(this.m_freeDiamonds);
            encoder.WriteInt(this.m_attackRating);
            encoder.WriteInt(this.m_attackKFactor);
            encoder.WriteInt(this.m_score);
            encoder.WriteInt(this.m_duelScore);
            encoder.WriteInt(this.m_attackWinCount);
            encoder.WriteInt(this.m_attackLoseCount);
            encoder.WriteInt(this.m_defenseWinCount);
            encoder.WriteInt(this.m_defenseLoseCount);
            encoder.WriteInt(this.m_bestHvAttackStars);
            encoder.WriteInt(this.m_bestHvAttackDestructionPercentage);
            encoder.WriteLongLong(this.m_bestHvAttackTimestamp);

            encoder.WriteInt(this.m_newWarLootGold);
            encoder.WriteInt(this.m_newWarLootElixir);
            encoder.WriteInt(this.m_newWarLootDarkElixir);
            encoder.WriteInt(this.m_newWarLootCommonOre);
            encoder.WriteInt(this.m_newWarLootRareOre);
            encoder.WriteInt(this.m_newWarLootEpicOre);
            encoder.WriteInt(this.m_newArrangedWarType);

            encoder.WriteInt(this.m_matchmakingType);

            if (this.m_newWarLootDate != null)
            {
                encoder.WriteBoolean(true);
                encoder.WriteLong(this.m_newWarLootDate);
            }
            else
            {
                encoder.WriteBoolean(false);
            }

            encoder.WriteBoolean(this.m_nameSetByUser);
            encoder.WriteBoolean(this.m_allianceChatFilterEnabled);
            encoder.WriteBoolean(this.m_restricted);
            encoder.WriteInt(this.m_nameChangeState);
            encoder.WriteInt(this.m_cumulativePurchasedDiamonds);
            encoder.WriteInt(this.m_redPackageState);
            encoder.WriteInt(this.m_personalWarPreference);
            encoder.WriteInt(this.m_currentAttackCountSinceShield);
            encoder.WriteInt(this.m_currentDefenseCountSinceShield);

            if (this.m_challengeId != null)
            {
                encoder.WriteBoolean(true);
                encoder.WriteInt(this.m_challengeState);
                encoder.WriteLong(this.m_challengeId);
            }
            else
            {
                encoder.WriteBoolean(false);
            }

            encoder.WriteBoolean(this.m_allianceGamesTask != null);

            if (this.m_allianceGamesTask != null)
            {
                this.m_allianceGamesTask.Encode(encoder);
                this.m_allianceGamesTaskProgress.Encode(encoder);
            }

            foreach (LogicArrayList<LogicDataSlot> slots in new[]
                     {
                         this.m_resourceCap,
                         this.m_resourceCount,
                         this.m_combatItemCount[LogicCombatItemData.COMBAT_ITEM_TYPE_CHARACTER],
                         this.m_combatItemUpgrade[LogicCombatItemData.COMBAT_ITEM_TYPE_CHARACTER],
                         this.m_combatItemCount[LogicCombatItemData.COMBAT_ITEM_TYPE_SPELL],
                         this.m_combatItemUpgrade[LogicCombatItemData.COMBAT_ITEM_TYPE_SPELL],
                         this.m_combatItemUpgrade[LogicCombatItemData.COMBAT_ITEM_TYPE_HERO],
                         this.m_combatItemCount[LogicCombatItemData.COMBAT_ITEM_TYPE_SIEGE_MACHINE],
                         this.m_combatItemUpgrade[LogicCombatItemData.COMBAT_ITEM_TYPE_SIEGE_MACHINE],
                         this.m_combatItemUpgrade[LogicCombatItemData.COMBAT_ITEM_TYPE_PET]
                     })
            {
                encoder.WriteInt(slots.Size());

                for (int i = 0; i < slots.Size(); i++)
                {
                    slots[i].Encode(encoder);
                }
            }

            LogicDataSlot.Encode(this.m_heroRegenTime, encoder);
            LogicDataSlot.Encode(this.m_heroRegenTimeSecondary, encoder);
            LogicDataSlot.Encode(this.m_heroState, encoder);

            int allianceCount = this.m_allianceUnitCount != null ? this.m_allianceUnitCount.Size() : 0;
            encoder.WriteInt(allianceCount);
            for (int i = 0; i < allianceCount; i++)
                this.m_allianceUnitCount[i].Encode(encoder);

            this.m_completedMissions.Encode(encoder);
            this.m_completedCapitalMissions.Encode(encoder);

            int achClaimedCount = this.m_achievementRewardClaimed != null ? this.m_achievementRewardClaimed.Size() : 0;
            encoder.WriteInt(achClaimedCount);
            for (int i = 0; i < achClaimedCount; i++)
                ByteStreamHelper.WriteDataReference(encoder, this.m_achievementRewardClaimed[i]);

            foreach (LogicArrayList<LogicDataSlot> slots in new[]
                     {
                         this.m_achievementProgress,
                         this.m_npcStars
                     })
            {
                encoder.WriteInt(slots.Size());
                for (int i = 0; i < slots.Size(); i++)
                    slots[i].Encode(encoder);
            }

            encoder.WriteInt(this.m_npcRewardClaimed.Size());
            for (int i = 0; i < this.m_npcRewardClaimed.Size(); i++)
                ByteStreamHelper.WriteDataReference(encoder, this.m_npcRewardClaimed[i]);

            foreach (LogicArrayList<LogicDataSlot> slots in new[]
                     {
                         this.m_lootedNpcGold,
                         this.m_lootedNpcElixir,
                         this.m_lootedNpcDarkElixir,
                         this.m_deployStepDisable
                     })
            {
                encoder.WriteInt(slots.Size());

                for (int i = 0; i < slots.Size(); i++)
                {
                    slots[i].Encode(encoder);
                }
            }

            encoder.WriteInt(this.m_allianceUnitTroopVisitCapacity);
            encoder.WriteInt(this.m_allianceUnitSpellVisitCapacity);
            encoder.WriteInt(this.m_allianceUnitSiegeMachineVisitCapacity);

            foreach (LogicArrayList<LogicDataSlot> slots in new[]
                     {
                         this.m_previousHeroMode,
                         this.m_heroMode
                     })
            {
                encoder.WriteInt(slots.Size());

                for (int i = 0; i < slots.Size(); i++)
                {
                    slots[i].Encode(encoder);
                }
            }

            ByteStreamHelper.WriteDataReference(encoder, this.m_selectedBuilderBaseHero);

            encoder.WriteInt(this.m_variables.Size());
            for (int i = 0; i < this.m_variables.Size(); i++)
                encoder.WriteInt(this.m_variables[i]);

            foreach (LogicArrayList<LogicDataSlot> slots in new[]
                     {
                         this.m_previousArmy,
                         this.m_friendlyArmy,
                         this.m_capitalFriendlyArmy,
                         this.m_unitCounterForEvent,
                         this.m_freeUnitCount,
                         this.m_boosterCount,
                         this.m_selectedSkin
                     })
            {
                encoder.WriteInt(slots.Size());

                for (int i = 0; i < slots.Size(); i++)
                {
                    slots[i].Encode(encoder);
                }
            }

            encoder.WriteInt(this.m_selectedPet.Size());
            for (int i = 0; i < this.m_selectedPet.Size(); i++)
                this.m_selectedPet[i].Encode(encoder);
            ByteStreamHelper.WriteDataReference(encoder, this.m_upgradingPet);
            encoder.WriteBoolean(this.m_availableForRecruitment);
            encoder.WriteInt(this.m_playerTags.Size());
            for (int i = 0; i < this.m_playerTags.Size(); i++)
                ByteStreamHelper.WriteDataReference(encoder, this.m_playerTags[i]);

            encoder.WriteInt(this.m_estimatedBirthDate);
            encoder.WriteString(this.m_createCountry);
            encoder.WriteStringReference(this.m_pricingCountry ?? string.Empty);
            encoder.WriteInt(this.m_availableInRecruitRecommenderEndTime);
            encoder.WriteLong(this.m_accountId ?? new LogicLong());
            encoder.WriteString(this.m_openId);
            encoder.WriteVInt(this.m_openIdType);
            encoder.WriteVInt(this.m_totalSpend);
            encoder.WriteVInt(this.m_totalSpendScid);
            encoder.WriteVInt(this.m_appStore);
            encoder.WriteVInt(this.m_capitalReputation);
            encoder.WriteVInt(this.m_capitalReputationLevel);
            encoder.WriteVInt(this.m_capitalResources);

            encoder.WriteVInt(this.m_ownedBuildingParts.Size());
            for (int i = 0; i < this.m_ownedBuildingParts.Size(); i++)
                ByteStreamHelper.WriteDataReference(encoder, this.m_ownedBuildingParts[i]);
            encoder.WriteVInt(this.m_builderBaseUnitSlots.Size());
            for (int i = 0; i < this.m_builderBaseUnitSlots.Size(); i++)
                this.m_builderBaseUnitSlots[i].Encode(encoder);
            encoder.WriteVInt(this.m_builderBaseChangedUnitSlots.Size());
            for (int i = 0; i < this.m_builderBaseChangedUnitSlots.Size(); i++)
                this.m_builderBaseChangedUnitSlots[i].Encode(encoder);
            encoder.WriteBoolean(this.m_reengagementChallengesSeason != null);
            this.m_reengagementChallengesSeason?.Encode(encoder);
            this.m_banInformation.Encode(encoder);

            encoder.WriteVInt(this.m_characterItemClaimed.Size());
            for (int i = 0; i < this.m_characterItemClaimed.Size(); i++)
                ByteStreamHelper.WriteDataReference(encoder, this.m_characterItemClaimed[i]);
            encoder.WriteVInt(this.m_characterItemUpgrade.Size());
            for (int i = 0; i < this.m_characterItemUpgrade.Size(); i++)
                this.m_characterItemUpgrade[i].Encode(encoder);
            encoder.WriteVInt(this.m_characterItemEquippedCharacter.Size());
            for (int i = 0; i < this.m_characterItemEquippedCharacter.Size(); i++)
                this.m_characterItemEquippedCharacter[i].Encode(encoder);
            encoder.WriteVInt(this.m_characterItemEquippedSlot.Size());
            for (int i = 0; i < this.m_characterItemEquippedSlot.Size(); i++)
                this.m_characterItemEquippedSlot[i].Encode(encoder);
            encoder.WriteVInt(this.m_characterItemInteractionState.Size());
            for (int i = 0; i < this.m_characterItemInteractionState.Size(); i++)
                this.m_characterItemInteractionState[i].Encode(encoder);

            encoder.WriteVInt(this.m_ownedEmotes.Size());
            for (int i = 0; i < this.m_ownedEmotes.Size(); i++)
                ByteStreamHelper.WriteDataReference(encoder, this.m_ownedEmotes[i]);
            ByteStreamHelper.WriteIntArrayList(encoder, this.m_actionEmotes);

            encoder.WriteBoolean(this.m_leased);
            encoder.WriteBoolean(this.m_isEventBonusUnitsAdded);
            this.m_pushNotificationSettings.Encode(encoder);
            encoder.WriteBoolean(this.m_leagueGroupId != null);
            if (this.m_leagueGroupId != null)
                encoder.WriteLong(this.m_leagueGroupId);
            encoder.WriteLongLong(this.m_leagueSeasonId);
            encoder.WriteLongLong(this.m_leaguePreviousSeasonId);
            encoder.WriteBoolean(this.m_consumableMaxOutTroops);
            encoder.WriteBoolean(this.m_consumableMaxOutSpells);
            encoder.WriteBoolean(this.m_consumableMaxOutHeroes);
            encoder.WriteBoolean(this.m_consumableMaxOutPets);
            encoder.WriteBoolean(this.m_consumableMaxOutEquipment);
            encoder.WriteBoolean(this.m_starBonusStackedByBeingAway);
            ByteStreamHelper.WriteIntArrayList(encoder, this.m_activeConsumableGlobalIds);
            encoder.WriteBoolean(this.m_allowDirectHeroControlWhenAttacked);

            encoder.WriteVInt(this.m_homeVillageHeroLineUp.Size());
            for (int i = 0; i < this.m_homeVillageHeroLineUp.Size(); i++)
                ByteStreamHelper.WriteDataReference(encoder, this.m_homeVillageHeroLineUp[i]);
            encoder.WriteVInt(this.m_numHeroSlots);
            encoder.WriteVInt(this.m_friendlyAllianceUnitCount.Size());
            for (int i = 0; i < this.m_friendlyAllianceUnitCount.Size(); i++)
                this.m_friendlyAllianceUnitCount[i].Encode(encoder);
            encoder.WriteVInt(this.m_lockedEventId);
            encoder.WriteBoolean(this.m_lockedAllianceId != null);
            if (this.m_lockedAllianceId != null)
                encoder.WriteLong(this.m_lockedAllianceId);

            encoder.WriteVLong(this.m_leagueSignUp);
            encoder.WriteInt(this.m_leagueTier);
            encoder.WriteInt(this.m_leagueChangeReason);
            encoder.WriteBoolean(this.m_previousGroupId != null);
            if (this.m_previousGroupId != null)
                encoder.WriteLong(this.m_previousGroupId);
            encoder.WriteLongLong(this.m_lastLegendKickTime);
            encoder.WriteInt(this.m_bestLeagueTier);
            encoder.WriteInt(this.m_bestLeagueRank);
            encoder.WriteLongLong(this.m_bestLeagueTime);
            encoder.WriteInt(this.m_bestReachedLeagueTier);
            encoder.WriteInt(this.m_legacyBestAvatarTournamentRank);
            encoder.WriteInt(this.m_legacyBestAvatarTournamentScore);
            encoder.WriteInt(this.m_legacyBestAvatarTournamentPrestige);
            encoder.WriteInt(this.m_legacyBestAvatarTournamentMonth);
            encoder.WriteInt(this.m_legacyBestAvatarTournamentYear);

            encoder.WriteVInt(this.m_eventBoostedObjects.Size());
            for (int i = 0; i < this.m_eventBoostedObjects.Size(); i++)
                ByteStreamHelper.WriteDataReference(encoder, this.m_eventBoostedObjects[i]);

            encoder.WriteVInt(this.m_pendingHeroProgressionAttack != null ? 1 : 0);
            this.m_pendingHeroProgressionAttack?.Encode(encoder);
            LogicDataSlot.Encode(this.m_resourceCraftingNeeded, encoder);

            encoder.WriteVInt(this.m_expendableItems.Size());
            for (int i = 0; i < this.m_expendableItems.Size(); i++)
                this.m_expendableItems[i].Encode(encoder);

            encoder.WriteVInt(this.m_pendingExpendableConsumptions.Size());
            for (int i = 0; i < this.m_pendingExpendableConsumptions.Size(); i++)
                this.m_pendingExpendableConsumptions[i].Encode(encoder);
        }

        public override LogicJSONObject CreateJson()
        {
            LogicJSONObject jsonObject = base.CreateJson();

            LogicJSONHelper.SetInt(jsonObject, "m_leagueType", this.m_leagueType);
            LogicJSONHelper.SetInt(jsonObject, "m_prestigeScore", this.m_prestigeScore);
            LogicJSONHelper.SetInt(jsonObject, "m_duelScore", this.m_duelScore);
            LogicJSONHelper.SetInt(jsonObject, "m_duelPrestigeScore", this.m_duelPrestigeScore);
            LogicJSONHelper.SetInt(jsonObject, "m_expLevel", this.m_expLevel);
            LogicJSONHelper.SetInt(jsonObject, "m_expPoints", this.m_expPoints);
            LogicJSONHelper.SetInt(jsonObject, "m_capitalReputation", this.m_capitalReputation);
            LogicJSONHelper.SetInt(jsonObject, "m_capitalReputationLevel", this.m_capitalReputationLevel);
            LogicJSONHelper.SetInt(jsonObject, "m_diamonds", this.m_diamonds);
            LogicJSONHelper.SetInt(jsonObject, "m_freeDiamonds", this.m_freeDiamonds);
            LogicJSONHelper.SetInt(jsonObject, "m_capitalResources", this.m_capitalResources);
            LogicJSONHelper.SetInt(jsonObject, "m_attackRating", this.m_attackRating);
            LogicJSONHelper.SetInt(jsonObject, "m_attackKFactor", this.m_attackKFactor);
            LogicJSONHelper.SetInt(jsonObject, "m_score", this.m_score);
            LogicJSONHelper.SetInt(jsonObject, "m_attackWinCount", this.m_attackWinCount);
            LogicJSONHelper.SetInt(jsonObject, "m_attackLoseCount", this.m_attackLoseCount);
            LogicJSONHelper.SetInt(jsonObject, "m_defenseWinCount", this.m_defenseWinCount);
            LogicJSONHelper.SetInt(jsonObject, "m_defenseLoseCount", this.m_defenseLoseCount);
            LogicJSONHelper.SetInt(jsonObject, "m_bestHvAttackStars", this.m_bestHvAttackStars);
            LogicJSONHelper.SetInt(jsonObject, "m_bestHvAttackDestructionPercentage", this.m_bestHvAttackDestructionPercentage);
            LogicJSONHelper.SetInt(jsonObject, "m_lockedEventId", this.m_lockedEventId);
            LogicJSONHelper.SetInt(jsonObject, "m_duelWinCount", this.m_duelWinCount);
            LogicJSONHelper.SetInt(jsonObject, "m_duelLoseCount", this.m_duelLoseCount);
            LogicJSONHelper.SetInt(jsonObject, "m_duelDrawCount", this.m_duelDrawCount);
            LogicJSONHelper.SetInt(jsonObject, "m_builderBaseAttackCount", this.m_builderBaseAttackCount);
            LogicJSONHelper.SetInt(jsonObject, "m_builderBaseDefenseCount", this.m_builderBaseDefenseCount);
            LogicJSONHelper.SetInt(jsonObject, "m_newWarLootGold", this.m_newWarLootGold);
            LogicJSONHelper.SetInt(jsonObject, "m_newWarLootElixir", this.m_newWarLootElixir);
            LogicJSONHelper.SetInt(jsonObject, "m_newWarLootDarkElixir", this.m_newWarLootDarkElixir);
            LogicJSONHelper.SetInt(jsonObject, "m_newWarLootCommonOre", this.m_newWarLootCommonOre);
            LogicJSONHelper.SetInt(jsonObject, "m_newWarLootRareOre", this.m_newWarLootRareOre);
            LogicJSONHelper.SetInt(jsonObject, "m_newWarLootEpicOre", this.m_newWarLootEpicOre);
            LogicJSONHelper.SetInt(jsonObject, "m_newArrangedWarType", this.m_newArrangedWarType);
            LogicJSONHelper.SetInt(jsonObject, "m_availableInRecruitRecommenderEndTime", this.m_availableInRecruitRecommenderEndTime);
            LogicJSONHelper.SetInt(jsonObject, "m_nameChangeState", this.m_nameChangeState);
            LogicJSONHelper.SetInt(jsonObject, "m_cumulativePurchasedDiamonds", this.m_cumulativePurchasedDiamonds);
            LogicJSONHelper.SetInt(jsonObject, "m_totalSpend", this.m_totalSpend);
            LogicJSONHelper.SetInt(jsonObject, "m_totalSpendScid", this.m_totalSpendScid);
            LogicJSONHelper.SetInt(jsonObject, "m_redPackageState", this.m_redPackageState);
            LogicJSONHelper.SetInt(jsonObject, "m_personalWarPreference", this.m_personalWarPreference);
            LogicJSONHelper.SetInt(jsonObject, "m_currentAttackCountSinceShield", this.m_currentAttackCountSinceShield);
            LogicJSONHelper.SetInt(jsonObject, "m_currentDefenseCountSinceShield", this.m_currentDefenseCountSinceShield);
            LogicJSONHelper.SetInt(jsonObject, "m_allianceUnitTroopVisitCapacity", this.m_allianceUnitTroopVisitCapacity);
            LogicJSONHelper.SetInt(jsonObject, "m_allianceUnitSpellVisitCapacity", this.m_allianceUnitSpellVisitCapacity);
            LogicJSONHelper.SetInt(jsonObject, "m_allianceUnitSiegeMachineVisitCapacity", this.m_allianceUnitSiegeMachineVisitCapacity);
            LogicJSONHelper.SetInt(jsonObject, "m_challengeState", this.m_challengeState);
            LogicJSONHelper.SetInt(jsonObject, "m_matchmakingType", this.m_matchmakingType);
            LogicJSONHelper.SetInt(jsonObject, "m_estimatedBirthDate", this.m_estimatedBirthDate);
            LogicJSONHelper.SetInt(jsonObject, "m_openIdType", this.m_openIdType);
            LogicJSONHelper.SetInt(jsonObject, "m_appStore", this.m_appStore);
            LogicJSONHelper.SetBool(jsonObject, "m_allianceChatFilterEnabled", this.m_allianceChatFilterEnabled);
            LogicJSONHelper.SetBool(jsonObject, "m_nameSetByUser", this.m_nameSetByUser);
            LogicJSONHelper.SetBool(jsonObject, "m_availableForRecruitment", this.m_availableForRecruitment);
            LogicJSONHelper.SetBool(jsonObject, "m_restricted", this.m_restricted);
            LogicJSONHelper.SetBool(jsonObject, "m_showOnlyRelevantTroopRequests", this.m_showOnlyRelevantTroopRequests);
            LogicJSONHelper.SetBool(jsonObject, "m_randomSkinsModeEnabled", this.m_randomSkinsModeEnabled);
            LogicJSONHelper.SetBool(jsonObject, "m_showLastRaidSeasonResultsScreen", this.m_showLastRaidSeasonResultsScreen);
            LogicJSONHelper.SetBool(jsonObject, "m_leased", this.m_leased);
            LogicJSONHelper.SetBool(jsonObject, "m_isEventBonusUnitsAdded", this.m_isEventBonusUnitsAdded);
            LogicJSONHelper.SetLong(jsonObject, "m_bestHvAttackTimestamp", this.m_bestHvAttackTimestamp);
            LogicJSONHelper.SetBool(jsonObject, "m_starBonusStackedByBeingAway", this.m_starBonusStackedByBeingAway);
            LogicJSONHelper.SetInt(jsonObject, "m_leagueTier", this.m_leagueTier);
            LogicJSONHelper.SetInt(jsonObject, "m_leagueChangeReason", this.m_leagueChangeReason);
            LogicJSONHelper.SetLong(jsonObject, "m_leagueSeasonId", this.m_leagueSeasonId);
            LogicJSONHelper.SetLong(jsonObject, "m_leaguePreviousSeasonId", this.m_leaguePreviousSeasonId);
            LogicJSONHelper.SetLong(jsonObject, "m_previousLegendPrestigeSeasonId", this.m_previousLegendPrestigeSeasonId);
            LogicJSONHelper.SetLong(jsonObject, "m_leagueSignUp", this.m_leagueSignUp);
            LogicJSONHelper.SetLong(jsonObject, "m_lastLegendKickTime", this.m_lastLegendKickTime);
            LogicJSONHelper.SetInt(jsonObject, "m_bestLeagueTier", this.m_bestLeagueTier);
            LogicJSONHelper.SetInt(jsonObject, "m_bestLeagueRank", this.m_bestLeagueRank);
            LogicJSONHelper.SetLong(jsonObject, "m_bestLeagueTime", this.m_bestLeagueTime);
            LogicJSONHelper.SetInt(jsonObject, "m_bestReachedLeagueTier", this.m_bestReachedLeagueTier);
            LogicJSONHelper.SetInt(jsonObject, "m_legacyBestAvatarTournamentRank", this.m_legacyBestAvatarTournamentRank);
            LogicJSONHelper.SetInt(jsonObject, "m_legacyBestAvatarTournamentScore", this.m_legacyBestAvatarTournamentScore);
            LogicJSONHelper.SetInt(jsonObject, "m_legacyBestAvatarTournamentPrestige", this.m_legacyBestAvatarTournamentPrestige);
            LogicJSONHelper.SetInt(jsonObject, "m_legacyBestAvatarTournamentMonth", this.m_legacyBestAvatarTournamentMonth);
            LogicJSONHelper.SetInt(jsonObject, "m_legacyBestAvatarTournamentYear", this.m_legacyBestAvatarTournamentYear);
            LogicJSONHelper.SetBool(jsonObject, "m_autoGroupOptOut", this.m_autoGroupOptOut);

            foreach ((string key, LogicLong value) in new[]
                     {
                         ("m_avatarId", this.m_avatarId),
                         ("m_currentHomeId", this.m_currentHomeId),
                         ("m_pNewWarLootDate", this.m_newWarLootDate),
                         ("m_pAccountId", this.m_accountId)
                     })
            {
                if (value != null)
                {
                    LogicJSONHelper.SetLong(jsonObject, key, value);
                }
            }

            foreach ((string key, string value) in new[]
                     {
                         ("m_pName", this.m_name),
                         ("m_pFacebookId", this.m_facebookId),
                         ("m_pCreateCountry", this.m_createCountry),
                         ("m_pricingCountry", this.m_pricingCountry),
                         ("m_pOpenId", this.m_openId)
                     })
            {
                if (value != null)
                {
                    LogicJSONHelper.SetString(jsonObject, key, value);
                }
            }

            if (this.m_allianceGamesTask != null)
            {
                LogicJSONObject allianceGamesTaskObject = new LogicJSONObject();
                this.m_allianceGamesTask.Save(allianceGamesTaskObject);
                jsonObject.Put("m_pAllianceGamesTask", allianceGamesTaskObject);
            }

            if (this.m_allianceGamesTaskProgress != null)
            {
                LogicJSONObject allianceGamesTaskProgressObject = new LogicJSONObject();
                this.m_allianceGamesTaskProgress.Save(allianceGamesTaskProgressObject);
                jsonObject.Put("m_pAllianceGamesTaskProgress", allianceGamesTaskProgressObject);
            }

            if (this.m_avatarTournamentStats != null)
            {
                LogicJSONObject avatarTournamentStatsObject = new LogicJSONObject();
                this.m_avatarTournamentStats.Save(avatarTournamentStatsObject);
                jsonObject.Put("m_pAvatarTournamentStats", avatarTournamentStatsObject);
            }

            if (this.m_avatarDuelTournamentStats != null)
            {
                LogicJSONObject avatarDuelTournamentStatsObject = new LogicJSONObject();
                this.m_avatarDuelTournamentStats.Save(avatarDuelTournamentStatsObject);
                jsonObject.Put("m_pAvatarDuelTournamentStats", avatarDuelTournamentStatsObject);
            }

            if (this.m_reengagementChallengesSeason != null)
            {
                LogicJSONObject reengagementChallengesSeasonObject = new LogicJSONObject();
                this.m_reengagementChallengesSeason.Save(reengagementChallengesSeasonObject);
                jsonObject.Put("m_pReengagementChallengesSeason", reengagementChallengesSeasonObject);
            }

            if (this.m_banInformation != null)
            {
                LogicJSONObject banInformationObject = new LogicJSONObject();
                this.m_banInformation.Save(banInformationObject);
                jsonObject.Put("m_banInformation", banInformationObject);
            }

            if (this.m_pushNotificationSettings != null)
            {
                LogicJSONObject pushNotificationSettingsObject = new LogicJSONObject();
                this.m_pushNotificationSettings.Save(pushNotificationSettingsObject);
                jsonObject.Put("m_pushNotificationSettings", pushNotificationSettingsObject);
            }

            this.SaveCustom(jsonObject);

            return jsonObject;
        }

        public override void ParseJson(LogicJSONObject jsonObject)
        {
            base.ParseJson(jsonObject);

            this.m_leagueType = LogicJSONHelper.GetInt(jsonObject, "m_leagueType", 0);
            this.m_prestigeScore = LogicJSONHelper.GetInt(jsonObject, "m_prestigeScore", 0);
            this.m_duelScore = LogicJSONHelper.GetInt(jsonObject, "m_duelScore", 0);
            this.m_duelPrestigeScore = LogicJSONHelper.GetInt(jsonObject, "m_duelPrestigeScore", 0);
            this.m_expLevel = LogicJSONHelper.GetInt(jsonObject, "m_expLevel", 0);
            this.m_expPoints = LogicJSONHelper.GetInt(jsonObject, "m_expPoints", 0);
            this.m_capitalReputation = LogicJSONHelper.GetInt(jsonObject, "m_capitalReputation", 0);
            this.m_capitalReputationLevel = LogicJSONHelper.GetInt(jsonObject, "m_capitalReputationLevel", 0);
            this.m_diamonds = LogicJSONHelper.GetInt(jsonObject, "m_diamonds", 0);
            this.m_freeDiamonds = LogicJSONHelper.GetInt(jsonObject, "m_freeDiamonds", 0);
            this.m_capitalResources = LogicJSONHelper.GetInt(jsonObject, "m_capitalResources", 0);
            this.m_attackRating = LogicJSONHelper.GetInt(jsonObject, "m_attackRating", 0);
            this.m_attackKFactor = LogicJSONHelper.GetInt(jsonObject, "m_attackKFactor", 0);
            this.m_score = LogicJSONHelper.GetInt(jsonObject, "m_score", 0);
            this.m_attackWinCount = LogicJSONHelper.GetInt(jsonObject, "m_attackWinCount", 0);
            this.m_attackLoseCount = LogicJSONHelper.GetInt(jsonObject, "m_attackLoseCount", 0);
            this.m_defenseWinCount = LogicJSONHelper.GetInt(jsonObject, "m_defenseWinCount", 0);
            this.m_defenseLoseCount = LogicJSONHelper.GetInt(jsonObject, "m_defenseLoseCount", 0);
            this.m_bestHvAttackStars = LogicJSONHelper.GetInt(jsonObject, "m_bestHvAttackStars", 0);
            this.m_bestHvAttackDestructionPercentage = LogicJSONHelper.GetInt(jsonObject, "m_bestHvAttackDestructionPercentage", 0);
            this.m_lockedEventId = LogicJSONHelper.GetInt(jsonObject, "m_lockedEventId", 0);
            this.m_duelWinCount = LogicJSONHelper.GetInt(jsonObject, "m_duelWinCount", 0);
            this.m_duelLoseCount = LogicJSONHelper.GetInt(jsonObject, "m_duelLoseCount", 0);
            this.m_duelDrawCount = LogicJSONHelper.GetInt(jsonObject, "m_duelDrawCount", 0);
            this.m_builderBaseAttackCount = LogicJSONHelper.GetInt(jsonObject, "m_builderBaseAttackCount", 0);
            this.m_builderBaseDefenseCount = LogicJSONHelper.GetInt(jsonObject, "m_builderBaseDefenseCount", 0);
            this.m_newWarLootGold = LogicJSONHelper.GetInt(jsonObject, "m_newWarLootGold", 0);
            this.m_newWarLootElixir = LogicJSONHelper.GetInt(jsonObject, "m_newWarLootElixir", 0);
            this.m_newWarLootDarkElixir = LogicJSONHelper.GetInt(jsonObject, "m_newWarLootDarkElixir", 0);
            this.m_newWarLootCommonOre = LogicJSONHelper.GetInt(jsonObject, "m_newWarLootCommonOre", 0);
            this.m_newWarLootRareOre = LogicJSONHelper.GetInt(jsonObject, "m_newWarLootRareOre", 0);
            this.m_newWarLootEpicOre = LogicJSONHelper.GetInt(jsonObject, "m_newWarLootEpicOre", 0);
            this.m_newArrangedWarType = LogicJSONHelper.GetInt(jsonObject, "m_newArrangedWarType", 0);
            this.m_availableInRecruitRecommenderEndTime = LogicJSONHelper.GetInt(jsonObject, "m_availableInRecruitRecommenderEndTime", 0);
            this.m_nameChangeState = LogicJSONHelper.GetInt(jsonObject, "m_nameChangeState", 0);
            this.m_cumulativePurchasedDiamonds = LogicJSONHelper.GetInt(jsonObject, "m_cumulativePurchasedDiamonds", 0);
            this.m_totalSpend = LogicJSONHelper.GetInt(jsonObject, "m_totalSpend", 0);
            this.m_totalSpendScid = LogicJSONHelper.GetInt(jsonObject, "m_totalSpendScid", 0);
            this.m_redPackageState = LogicJSONHelper.GetInt(jsonObject, "m_redPackageState", 0);
            this.m_personalWarPreference = LogicJSONHelper.GetInt(jsonObject, "m_personalWarPreference", 0);
            this.m_currentAttackCountSinceShield = LogicJSONHelper.GetInt(jsonObject, "m_currentAttackCountSinceShield", 0);
            this.m_currentDefenseCountSinceShield = LogicJSONHelper.GetInt(jsonObject, "m_currentDefenseCountSinceShield", 0);
            this.m_allianceUnitTroopVisitCapacity = LogicJSONHelper.GetInt(jsonObject, "m_allianceUnitTroopVisitCapacity", 0);
            this.m_allianceUnitSpellVisitCapacity = LogicJSONHelper.GetInt(jsonObject, "m_allianceUnitSpellVisitCapacity", 0);
            this.m_allianceUnitSiegeMachineVisitCapacity = LogicJSONHelper.GetInt(jsonObject, "m_allianceUnitSiegeMachineVisitCapacity", 0);
            this.m_challengeState = LogicJSONHelper.GetInt(jsonObject, "m_challengeState", 0);
            this.m_matchmakingType = LogicJSONHelper.GetInt(jsonObject, "m_matchmakingType", 0);
            this.m_estimatedBirthDate = LogicJSONHelper.GetInt(jsonObject, "m_estimatedBirthDate", 0);
            this.m_openIdType = LogicJSONHelper.GetInt(jsonObject, "m_openIdType", 0);
            this.m_appStore = LogicJSONHelper.GetInt(jsonObject, "m_appStore", 0);
            this.m_allianceChatFilterEnabled = LogicJSONHelper.GetBool(jsonObject, "m_allianceChatFilterEnabled");
            this.m_nameSetByUser = LogicJSONHelper.GetBool(jsonObject, "m_nameSetByUser");
            this.m_availableForRecruitment = LogicJSONHelper.GetBool(jsonObject, "m_availableForRecruitment");
            this.m_restricted = LogicJSONHelper.GetBool(jsonObject, "m_restricted");
            this.m_showOnlyRelevantTroopRequests = LogicJSONHelper.GetBool(jsonObject, "m_showOnlyRelevantTroopRequests");
            this.m_randomSkinsModeEnabled = LogicJSONHelper.GetBool(jsonObject, "m_randomSkinsModeEnabled");
            this.m_showLastRaidSeasonResultsScreen = LogicJSONHelper.GetBool(jsonObject, "m_showLastRaidSeasonResultsScreen");
            this.m_leased = LogicJSONHelper.GetBool(jsonObject, "m_leased");
            this.m_isEventBonusUnitsAdded = LogicJSONHelper.GetBool(jsonObject, "m_isEventBonusUnitsAdded");
            this.m_bestHvAttackTimestamp = jsonObject.GetJSONNumber("m_bestHvAttackTimestamp")?.GetLongValue() ?? 0;
            this.m_starBonusStackedByBeingAway = LogicJSONHelper.GetBool(jsonObject, "m_starBonusStackedByBeingAway");
            this.m_leagueTier = LogicJSONHelper.GetInt(jsonObject, "m_leagueTier", 0);
            this.m_leagueChangeReason = LogicJSONHelper.GetInt(jsonObject, "m_leagueChangeReason", 0);
            this.m_leagueSeasonId = jsonObject.GetJSONNumber("m_leagueSeasonId")?.GetLongValue() ?? 0;
            this.m_leaguePreviousSeasonId = jsonObject.GetJSONNumber("m_leaguePreviousSeasonId")?.GetLongValue() ?? 0;
            this.m_previousLegendPrestigeSeasonId = jsonObject.GetJSONNumber("m_previousLegendPrestigeSeasonId")?.GetLongValue() ?? 0;
            this.m_leagueSignUp = jsonObject.GetJSONNumber("m_leagueSignUp")?.GetLongValue() ?? 0;
            this.m_lastLegendKickTime = jsonObject.GetJSONNumber("m_lastLegendKickTime")?.GetLongValue() ?? 0;
            this.m_bestLeagueTier = LogicJSONHelper.GetInt(jsonObject, "m_bestLeagueTier", 0);
            this.m_bestLeagueRank = LogicJSONHelper.GetInt(jsonObject, "m_bestLeagueRank", 0);
            this.m_bestLeagueTime = jsonObject.GetJSONNumber("m_bestLeagueTime")?.GetLongValue() ?? 0;
            this.m_bestReachedLeagueTier = LogicJSONHelper.GetInt(jsonObject, "m_bestReachedLeagueTier", 0);
            this.m_legacyBestAvatarTournamentRank = LogicJSONHelper.GetInt(jsonObject, "m_legacyBestAvatarTournamentRank", 0);
            this.m_legacyBestAvatarTournamentScore = LogicJSONHelper.GetInt(jsonObject, "m_legacyBestAvatarTournamentScore", 0);
            this.m_legacyBestAvatarTournamentPrestige = LogicJSONHelper.GetInt(jsonObject, "m_legacyBestAvatarTournamentPrestige", 0);
            this.m_legacyBestAvatarTournamentMonth = LogicJSONHelper.GetInt(jsonObject, "m_legacyBestAvatarTournamentMonth", 0);
            this.m_legacyBestAvatarTournamentYear = LogicJSONHelper.GetInt(jsonObject, "m_legacyBestAvatarTournamentYear", 0);
            this.m_autoGroupOptOut = LogicJSONHelper.GetBool(jsonObject, "m_autoGroupOptOut");
            this.m_avatarId = jsonObject.GetJSONNumber("m_avatarId")?.GetLongValue() ?? 0;
            this.m_currentHomeId = jsonObject.GetJSONNumber("m_currentHomeId")?.GetLongValue() ?? 0;
            this.m_newWarLootDate = jsonObject.GetJSONNumber("m_pNewWarLootDate")?.GetLongValue() ?? 0;
            this.m_accountId = jsonObject.GetJSONNumber("m_pAccountId")?.GetLongValue() ?? 0;
            this.m_name = LogicJSONHelper.GetString(jsonObject, "m_pName", null, false);
            this.m_facebookId = LogicJSONHelper.GetString(jsonObject, "m_pFacebookId", null, false);
            this.m_createCountry = LogicJSONHelper.GetString(jsonObject, "m_pCreateCountry", null, false);
            this.m_pricingCountry = LogicJSONHelper.GetString(jsonObject, "m_pricingCountry", string.Empty, false);
            this.m_openId = LogicJSONHelper.GetString(jsonObject, "m_pOpenId", null, false);

            LogicJSONObject allianceGamesTaskObject = jsonObject.GetJSONObject("m_pAllianceGamesTask");
            this.m_allianceGamesTask = allianceGamesTaskObject != null ? new LogicTask() : null;
            this.m_allianceGamesTask?.Load(allianceGamesTaskObject);

            LogicJSONObject allianceGamesTaskProgressObject = jsonObject.GetJSONObject("m_pAllianceGamesTaskProgress");
            this.m_allianceGamesTaskProgress = allianceGamesTaskProgressObject != null ? new LogicTaskProgress() : null;
            this.m_allianceGamesTaskProgress?.Load(allianceGamesTaskProgressObject);

            LogicJSONObject avatarTournamentStatsObject = jsonObject.GetJSONObject("m_pAvatarTournamentStats");
            this.m_avatarTournamentStats = avatarTournamentStatsObject != null ? new LogicAvatarTournamentStats() : null;
            this.m_avatarTournamentStats?.Load(avatarTournamentStatsObject);

            LogicJSONObject avatarDuelTournamentStatsObject = jsonObject.GetJSONObject("m_pAvatarDuelTournamentStats");
            this.m_avatarDuelTournamentStats = avatarDuelTournamentStatsObject != null ? new LogicAvatarTournamentStats() : null;
            this.m_avatarDuelTournamentStats?.Load(avatarDuelTournamentStatsObject);

            LogicJSONObject reengagementChallengesSeasonObject = jsonObject.GetJSONObject("m_pReengagementChallengesSeason");
            this.m_reengagementChallengesSeason = reengagementChallengesSeasonObject != null ? new LogicBattlePassSeason() : null;
            this.m_reengagementChallengesSeason?.Load(reengagementChallengesSeasonObject);

            LogicJSONObject banInformationObject = jsonObject.GetJSONObject("m_banInformation");
            this.m_banInformation = banInformationObject != null ? new LogicBanInfoContainer() : null;
            this.m_banInformation?.Load(banInformationObject);

            LogicJSONObject pushNotificationSettingsObject = jsonObject.GetJSONObject("m_pushNotificationSettings");
            this.m_pushNotificationSettings = pushNotificationSettingsObject != null ? new LogicAvatarPushNotificationSettings() : null;
            this.m_pushNotificationSettings?.Load(pushNotificationSettingsObject);

            this.LoadCustom(jsonObject);
        }

        private void SaveCustom(LogicJSONObject jsonObject)
        {
            if (this.m_allianceId != null)
            {
                LogicJSONHelper.SetLong(jsonObject, "m_allianceId", this.m_allianceId);

                if (this.m_allianceName != null)
                {
                    LogicJSONHelper.SetString(jsonObject, "m_allianceName", this.m_allianceName);
                }

                LogicJSONHelper.SetInt(jsonObject, "m_allianceBadgeInfo", this.m_allianceBadgeInfo);
                LogicJSONHelper.SetInt(jsonObject, "m_allianceRole", (int) this.m_allianceRole);
                LogicJSONHelper.SetInt(jsonObject, "m_allianceExpLevel", this.m_allianceExpLevel);
            }

            for (int i = 0; i < this.m_combatItemUpgrade.Length; i++)
            {
                if (this.m_combatItemCount[i] != null)
                {
                    this.SaveCustomDataList(jsonObject, "m_pCombatItemCount_" + i, this.m_combatItemCount[i]);
                }

                this.SaveCustomDataList(jsonObject, "m_pCombatItemUpgrade_" + i, this.m_combatItemUpgrade[i]);
            }

            jsonObject.Put("m_pCompletedMissions", this.m_completedMissions.WriteToJSON());
            jsonObject.Put("m_pCompletedCapitalMissions", this.m_completedCapitalMissions.WriteToJSON());

            this.SaveCustomDataList(jsonObject, "m_pPreviousArmy", this.m_previousArmy);
            this.SaveCustomDataList(jsonObject, "m_pFriendlyArmy", this.m_friendlyArmy);
            this.SaveCustomDataList(jsonObject, "m_pCapitalFriendlyArmy", this.m_capitalFriendlyArmy);
            this.SaveCustomUnitList(jsonObject, "m_pAllianceUnitCount", this.m_allianceUnitCount);
            this.SaveCustomUnitList(jsonObject, "m_pFriendlyAllianceUnitCount", this.m_friendlyAllianceUnitCount);

            if (this.m_leagueGroupId != null)
            {
                LogicJSONHelper.SetLong(jsonObject, "m_leagueGroupId", this.m_leagueGroupId);
            }

            if (this.m_challengeId != null)
            {
                LogicJSONHelper.SetLong(jsonObject, "m_pChallengeId", this.m_challengeId);
            }

            this.SaveCustomPlayerTagList(jsonObject, "m_playerTags", this.m_playerTags);

            if (this.m_lockedAllianceId != null)
            {
                LogicJSONHelper.SetLong(jsonObject, "m_lockedAllianceId", this.m_lockedAllianceId);
            }
            if (this.m_previousGroupId != null)
                LogicJSONHelper.SetLong(jsonObject, "m_previousGroupId", this.m_previousGroupId);

            if (this.m_pendingHeroProgressionAttack != null)
                jsonObject.Put("m_pPendingHeroProgressionAttack", this.m_pendingHeroProgressionAttack.CreateJson());

            if (this.m_expendableItems.Size() > 0)
            {
                LogicJSONArray items = new LogicJSONArray(this.m_expendableItems.Size());
                for (int i = 0; i < this.m_expendableItems.Size(); i++)
                    items.Add(this.m_expendableItems[i].CreateJson());
                jsonObject.Put("m_expendableItems", items);
            }

            if (this.m_pendingExpendableConsumptions.Size() > 0)
            {
                LogicJSONArray items = new LogicJSONArray(this.m_pendingExpendableConsumptions.Size());
                for (int i = 0; i < this.m_pendingExpendableConsumptions.Size(); i++)
                    items.Add(this.m_pendingExpendableConsumptions[i].CreateJson());
                jsonObject.Put("m_pendingExpendableConsumptions", items);
            }
        }

        private void SaveCustomDataList(LogicJSONObject jsonObject, string key, LogicArrayList<LogicDataSlot> slots)
        {
            if (slots.Size() >= 1)
            {
                jsonObject.Put(key, LogicDataSlot.WriteToJSON(slots, false));
            }
        }

        private void SaveCustomUnitList(LogicJSONObject jsonObject, string key, LogicArrayList<LogicUnitSlot> slots)
        {
            if (slots.Size() >= 1)
            {
                LogicJSONArray slotArray = new LogicJSONArray(slots.Size());

                for (int i = 0; i < slots.Size(); i++)
                {
                    LogicJSONObject slotObject = new LogicJSONObject();
                    slots[i].WriteToJSON(slotObject);
                    slotArray.Add(slotObject);
                }

                jsonObject.Put(key, slotArray);
            }
        }

        private void SaveCustomPlayerTagList(LogicJSONObject jsonObject, string key, LogicArrayList<LogicData> playerTags)
        {
            if (playerTags.Size() >= 1)
            {
                LogicJSONArray playerTagArray = new LogicJSONArray(playerTags.Size());

                for (int i = 0; i < playerTags.Size(); i++)
                {
                    playerTagArray.Add(playerTags[i] != null ? new LogicJSONNumber(playerTags[i].GetGlobalID()) : new LogicJSONNull());
                }

                jsonObject.Put(key, playerTagArray);
            }
        }

        // Missing variables use table defaults.
        private void ExtendVariables()
        {
            LogicDataTable table = LogicDataTables.GetTable(LogicDataType.VARIABLE);
            for (int i = this.m_variables.Size(); i < table.GetItemCount(); i++)
                this.m_variables.Add(((LogicVariableData) table.GetItemAt(i)).GetDefaultValue());
        }

        // Action slots keep their own order.
        private void NormalizeOwnedEmotes()
        {
            LogicArrayList<LogicData> owned = this.m_ownedEmotes;
            this.m_ownedEmotes = new LogicArrayList<LogicData>(owned.Size());
            for (int i = 0; i < owned.Size(); i++)
            {
                LogicData emote = owned[i];
                if (emote == null || this.m_ownedEmotes.IndexOf(emote) >= 0)
                    continue;

                int index = 0;
                while (index < this.m_ownedEmotes.Size() && this.m_ownedEmotes[index].GetGlobalID() < emote.GetGlobalID())
                    index++;
                this.m_ownedEmotes.Add(index, emote);
            }
        }

        private void LoadCustom(LogicJSONObject jsonObject)
        {
            this.ExtendVariables();
            this.NormalizeOwnedEmotes();
            this.m_allianceId = null;
            this.m_allianceName = null;
            this.m_allianceBadgeInfo = 0;
            this.m_allianceRole = 0;
            this.m_allianceExpLevel = 0;

            if (jsonObject.GetJSONNumber("m_allianceId") != null)
            {
                this.m_allianceId = jsonObject.GetJSONNumber("m_allianceId")?.GetLongValue() ?? 0;
                this.m_allianceName = LogicJSONHelper.GetString(jsonObject, "m_allianceName", null, false);
                this.m_allianceBadgeInfo = LogicJSONHelper.GetInt(jsonObject, "m_allianceBadgeInfo", 0);
                this.m_allianceRole = (LogicAvatarAllianceRole) LogicJSONHelper.GetInt(jsonObject, "m_allianceRole", 0);
                this.m_allianceExpLevel = LogicJSONHelper.GetInt(jsonObject, "m_allianceExpLevel", 0);
            }

            for (int i = 0; i < this.m_combatItemUpgrade.Length; i++)
            {
                if (this.m_combatItemCount[i] != null)
                {
                    LogicDataSlot.ReadFromJSON(jsonObject.GetJSONArray("m_pCombatItemCount_" + i), this.m_combatItemCount[i]);
                }

                LogicDataSlot.ReadFromJSON(jsonObject.GetJSONArray("m_pCombatItemUpgrade_" + i), this.m_combatItemUpgrade[i]);
            }

            int missionCount = LogicDataTables.GetTable(LogicDataType.MISSION).GetItemCount();
            int capitalMissionCount = LogicDataTables.GetTable(LogicDataType.CAPITAL_MISSION).GetItemCount();

            this.m_completedMissions.ReadFromJSON(jsonObject.GetJSONObject("m_pCompletedMissions"), missionCount);
            this.m_completedCapitalMissions.ReadFromJSON(jsonObject.GetJSONObject("m_pCompletedCapitalMissions"), capitalMissionCount);

            LogicDataSlot.ReadFromJSON(jsonObject.GetJSONArray("m_pPreviousArmy"), this.m_previousArmy);
            LogicDataSlot.ReadFromJSON(jsonObject.GetJSONArray("m_pFriendlyArmy"), this.m_friendlyArmy);
            LogicDataSlot.ReadFromJSON(jsonObject.GetJSONArray("m_pCapitalFriendlyArmy"), this.m_capitalFriendlyArmy);

            this.LoadCustomUnitList(jsonObject, "m_pAllianceUnitCount", this.m_allianceUnitCount);
            this.LoadCustomUnitList(jsonObject, "m_pFriendlyAllianceUnitCount", this.m_friendlyAllianceUnitCount);

            this.m_leagueGroupId = jsonObject.GetJSONNumber("m_leagueGroupId") != null ? LogicJSONHelper.GetLong(jsonObject, "m_leagueGroupId", 0) : null;
            this.m_challengeId = jsonObject.GetJSONNumber("m_pChallengeId") != null ? LogicJSONHelper.GetLong(jsonObject, "m_pChallengeId", 0) : null;
            this.RefreshBattleAllianceUnits();
            this.m_showOnlyRelevantTroopRequests = this.GetVariableById(24) != 0;
            this.m_showLastRaidSeasonResultsScreen = this.GetVariableById(115) != 0;

            this.LoadCustomPlayerTagList(jsonObject, "m_playerTags", this.m_playerTags);
            this.m_lockedAllianceId = jsonObject.GetJSONNumber("m_lockedAllianceId") != null ? LogicJSONHelper.GetLong(jsonObject, "m_lockedAllianceId", 0) : null;
            this.m_previousGroupId = jsonObject.GetJSONNumber("m_previousGroupId") != null ? LogicJSONHelper.GetLong(jsonObject, "m_previousGroupId", 0) : null;

            LogicJSONObject attack = jsonObject.GetJSONObject("m_pPendingHeroProgressionAttack");
            this.m_pendingHeroProgressionAttack = attack == null ? null : new LogicPendingHeroProgressionAttack();
            this.m_pendingHeroProgressionAttack?.ParseJson(attack);

            this.m_expendableItems.Clear();
            LogicJSONArray expendableItems = jsonObject.GetJSONArray("m_expendableItems");
            for (int i = 0; expendableItems != null && i < 256 && i < expendableItems.Size(); i++)
            {
                if (expendableItems.Get(i) is LogicJSONObject entry)
                {
                    LogicExpendableItem item = new LogicExpendableItem();
                    item.ParseJson(entry);
                    this.m_expendableItems.Add(item);
                }
            }

            this.m_pendingExpendableConsumptions.Clear();
            LogicJSONArray pendingExpendableConsumptions = jsonObject.GetJSONArray("m_pendingExpendableConsumptions");
            for (int i = 0; pendingExpendableConsumptions != null && i < 256 && i < pendingExpendableConsumptions.Size(); i++)
            {
                if (pendingExpendableConsumptions.Get(i) is LogicJSONObject entry)
                {
                    LogicPendingExpendableConsumption item = new LogicPendingExpendableConsumption();
                    item.ParseJson(entry);
                    this.m_pendingExpendableConsumptions.Add(item);
                }
            }
        }

        private void LoadCustomUnitList(LogicJSONObject jsonObject, string key, LogicArrayList<LogicUnitSlot> slots)
        {
            LogicJSONArray slotArray = jsonObject.GetJSONArray(key);
            slots.Clear();

            for (int i = 0; slotArray != null && i < slotArray.Size(); i++)
            {
                LogicUnitSlot slot = new LogicUnitSlot(null, 0, 0);
                slot.ReadFromJSON(slotArray.GetJSONObject(i));
                slots.Add(slot);
            }
        }

        private void LoadCustomPlayerTagList(LogicJSONObject jsonObject, string key, LogicArrayList<LogicData> playerTags)
        {
            LogicJSONArray playerTagArray = jsonObject.GetJSONArray(key);
            playerTags.Clear();

            for (int i = 0; playerTagArray != null && i < playerTagArray.Size(); i++)
            {
                playerTags.Add(playerTagArray.Get(i) is LogicJSONNumber id ? LogicDataTables.GetDataById(id.GetIntValue()) : null);
            }
        }

        public override void LoadForReplay(LogicJSONObject jsonObject)
        {
            if (jsonObject.GetJSONNumber("avatar_id_high") != null && jsonObject.GetJSONNumber("avatar_id_low") != null)
            {
                this.m_avatarId = new LogicLong(LogicJSONHelper.GetInt(jsonObject, "avatar_id_high"), LogicJSONHelper.GetInt(jsonObject, "avatar_id_low"));
            }

            this.m_name = LogicJSONHelper.GetString(jsonObject, "name", this.m_name, false);
            this.m_allianceBadgeInfo = LogicJSONHelper.GetInt(jsonObject, "badge_id", this.m_allianceBadgeInfo);
            this.m_allianceExpLevel = LogicJSONHelper.GetInt(jsonObject, "alliance_exp_level", this.m_allianceExpLevel);

            if (this.m_allianceBadgeInfo != -1)
            {
                int allianceIdHigh = LogicJSONHelper.GetInt(jsonObject, "alliance_id_high", -1);
                int allianceIdLow = LogicJSONHelper.GetInt(jsonObject, "alliance_id_low", -1);

                this.m_allianceId = allianceIdHigh >= 0 && allianceIdLow >= 0 ? new LogicLong(allianceIdHigh, allianceIdLow) : new LogicLong(1, 1);
                this.m_allianceName = LogicJSONHelper.GetString(jsonObject, "alliance_name", this.m_allianceName, false);
            }
            else
            {
                this.m_allianceId = null;
            }

            this.m_allianceUnitTroopVisitCapacity = LogicJSONHelper.GetInt(jsonObject, "alliance_unit_visit_capacity", this.m_allianceUnitTroopVisitCapacity);
            this.m_allianceUnitSpellVisitCapacity = LogicJSONHelper.GetInt(jsonObject, "alliance_unit_spell_visit_capacity", this.m_allianceUnitSpellVisitCapacity);
            this.m_allianceUnitSiegeMachineVisitCapacity = LogicJSONHelper.GetInt(jsonObject, "alliance_unit_siege_visit_capacity", this.m_allianceUnitSiegeMachineVisitCapacity);
            this.m_leagueType = LogicJSONHelper.GetInt(jsonObject, "league_type", this.m_leagueType);
            this.m_leagueTier = LogicJSONHelper.GetInt(jsonObject, "league_tier", this.m_leagueTier);
            this.m_leagueChangeReason = LogicJSONHelper.GetInt(jsonObject, "league_demotion_reason", this.m_leagueChangeReason);
            this.m_expLevel = LogicJSONHelper.GetInt(jsonObject, "xp_level", this.m_expLevel);

            this.m_expendableItems.Clear();
            LogicJSONArray inventory = jsonObject.GetJSONArray("expendable_items");
            for (int i = 0; inventory != null && i < 256 && i < inventory.Size(); i++)
            {
                if (inventory.Get(i) is LogicJSONObject entry)
                {
                    LogicExpendableItem item = new LogicExpendableItem();
                    item.ParseJson(entry);
                    this.m_expendableItems.Add(item);
                }
            }

            LogicDataSlot.ReadFromJSON(jsonObject.GetJSONArray("units"), this.m_combatItemCount[LogicCombatItemData.COMBAT_ITEM_TYPE_CHARACTER]);
            LogicDataSlot.ReadFromJSON(jsonObject.GetJSONArray("spells"), this.m_combatItemCount[LogicCombatItemData.COMBAT_ITEM_TYPE_SPELL]);
            LogicDataSlot.ReadFromJSON(jsonObject.GetJSONArray("sieges"), this.m_combatItemCount[LogicCombatItemData.COMBAT_ITEM_TYPE_SIEGE_MACHINE]);

            for (int i = 0; i < this.m_combatItemUpgrade.Length; i++)
            {
                LogicDataSlot.ReadFromJSON(jsonObject.GetJSONArray(LogicClientAvatar.UPGRADE_KEYS[i]), this.m_combatItemUpgrade[i]);
            }

            LogicDataSlot.ReadFromJSON(jsonObject.GetJSONArray("resources"), this.m_resourceCount);
            LogicJSONArray crafting = jsonObject.GetJSONArray("crafting_needed");
            for (int i = 0; crafting != null && i < crafting.Size(); i++)
            {
                LogicDataSlot slot = new LogicDataSlot(null, 0);
                slot.ReadFromJSON(crafting.GetJSONObject(i));
                this.m_resourceCraftingNeeded.Add(slot);
            }
            if (jsonObject.GetJSONArray("resource_caps") is LogicJSONArray caps)
                LogicDataSlot.ReadFromJSON(caps, this.m_resourceCap);

            this.LoadCustomUnitList(jsonObject, "alliance_units", this.m_allianceUnitCount);
            this.LoadCustomUnitList(jsonObject, "friendly_alliance_units", this.m_friendlyAllianceUnitCount);
            LogicDataSlot.ReadFromJSON(jsonObject.GetJSONArray("hero_states"), this.m_heroState);
            LogicDataSlot.ReadFromJSON(jsonObject.GetJSONArray("hero_health"), this.m_heroRegenTime);
            LogicDataSlot.ReadFromJSON(jsonObject.GetJSONArray("hero_modes"), this.m_heroMode);
            this.m_selectedBuilderBaseHero = (LogicHeroData) LogicJSONHelper.GetDataFromObject(jsonObject, "bb_hero", LogicDataType.HERO, null);
            LogicDataSlot.ReadFromJSON(jsonObject.GetJSONArray("current_skins") ?? jsonObject.GetJSONArray("skins"), this.m_selectedSkin);
            LogicDataPair.ReadFromJSON(jsonObject.GetJSONArray("pets"), this.m_selectedPet);
            this.m_upgradingPet = LogicJSONHelper.GetDataFromObject(jsonObject, "upg_pet", LogicDataType.PET, null);

            LogicJSONArray variableArray = jsonObject.GetJSONArray("variables");

            for (int i = 0; variableArray != null && i < variableArray.Size(); i++)
            {
                if (variableArray.Get(i).GetJSONNodeType() == LogicJSONNodeType.NUMBER)
                {
                    if (i < this.m_variables.Size())
                    {
                        this.m_variables[i] = variableArray.GetJSONNumber(i).GetIntValue();
                    }
                }
                else
                {
                    LogicDataSlot slot = new LogicDataSlot(null, 0);
                    slot.ReadFromJSON(variableArray.GetJSONObject(i));

                    if (slot.GetData() is LogicVariableData variable)
                    {
                        this.m_variables[variable.GetId()] = slot.GetCount();
                    }
                }
            }

            LogicDataSlot.ReadFromJSON(jsonObject.GetJSONArray("units2"), this.m_unitCountVillage2);

            LogicJSONArray builderBaseUnitSlotArray = jsonObject.GetJSONArray("bb_slots");
            this.m_builderBaseUnitSlots.Clear();

            for (int i = 0; builderBaseUnitSlotArray != null && i < builderBaseUnitSlotArray.Size(); i++)
            {
                LogicBuilderBaseUnitSlot slot = new LogicBuilderBaseUnitSlot();
                slot.Load(builderBaseUnitSlotArray.GetJSONObject(i));
                this.m_builderBaseUnitSlots.Add(slot);
            }

            this.m_allianceCastleLevel = LogicJSONHelper.GetInt(jsonObject, "castle_lvl", this.m_allianceCastleLevel);
            this.m_allianceCastleTotalCapacity = LogicJSONHelper.GetInt(jsonObject, "castle_total", this.m_allianceCastleTotalCapacity);
            this.m_allianceCastleUsedCapacity = LogicJSONHelper.GetInt(jsonObject, "castle_used", this.m_allianceCastleUsedCapacity);
            this.m_allianceCastleTotalSpellCapacity = LogicJSONHelper.GetInt(jsonObject, "castle_total_sp", this.m_allianceCastleTotalSpellCapacity);
            this.m_allianceCastleUsedSpellCapacity = LogicJSONHelper.GetInt(jsonObject, "castle_used_sp", this.m_allianceCastleUsedSpellCapacity);
            this.m_allianceCastleTotalSiegeMachineCapacity = LogicJSONHelper.GetInt(jsonObject, "castle_total_sm", this.m_allianceCastleTotalSiegeMachineCapacity);
            this.m_allianceCastleUsedSiegeMachineCapacity = LogicJSONHelper.GetInt(jsonObject, "castle_used_sm", this.m_allianceCastleUsedSiegeMachineCapacity);
            this.m_townHallLevel = LogicJSONHelper.GetInt(jsonObject, "town_hall_lvl", this.m_townHallLevel);
            this.m_townHallLevelVillage2 = LogicJSONHelper.GetInt(jsonObject, "th_v2_lvl", this.m_townHallLevelVillage2);
            this.m_laboratoryLevel = LogicJSONHelper.GetInt(jsonObject, "lab_lvl", this.m_laboratoryLevel);
            this.m_laboratoryLevelVillage2 = LogicJSONHelper.GetInt(jsonObject, "lab_v2_lvl", this.m_laboratoryLevelVillage2);
            this.m_petShopLevel = LogicJSONHelper.GetInt(jsonObject, "ps_lvl", this.m_petShopLevel);
            this.m_recoveryBuildingLevel = LogicJSONHelper.GetInt(jsonObject, "rb_lvl", this.m_recoveryBuildingLevel);
            this.m_barrackLevel = LogicJSONHelper.GetInt(jsonObject, "b_lvl", this.m_barrackLevel);
            this.m_darkBarrackLevel = LogicJSONHelper.GetInt(jsonObject, "db_lvl", this.m_darkBarrackLevel);
            this.m_squadBarrackLevel = LogicJSONHelper.GetInt(jsonObject, "sqb_lvl", this.m_squadBarrackLevel);
            this.m_spellFactoryLevel = LogicJSONHelper.GetInt(jsonObject, "s_lvl", this.m_spellFactoryLevel);
            this.m_darkSpellFactoryLevel = LogicJSONHelper.GetInt(jsonObject, "ds_lvl", this.m_darkSpellFactoryLevel);
            this.m_workshopLevel = LogicJSONHelper.GetInt(jsonObject, "w_lvl", this.m_workshopLevel);
            this.m_blacksmithLevel = LogicJSONHelper.GetInt(jsonObject, "bs_lvl", this.m_blacksmithLevel);
            this.m_heroTavernLevel = LogicJSONHelper.GetInt(jsonObject, "ht_lvl", this.m_heroTavernLevel);
            this.m_score = LogicJSONHelper.GetInt(jsonObject, "score", this.m_score);
            this.m_duelScore = LogicJSONHelper.GetInt(jsonObject, "duel_score", this.m_duelScore);
            this.SetMaxedOutArmy(LogicJSONHelper.GetBool(jsonObject, "booster_max_out_army"));
            this.m_boosterHp = LogicJSONHelper.GetBool(jsonObject, "booster_hp");
            this.m_redPackageState = LogicJSONHelper.GetInt(jsonObject, "red_package_state", 0);
            this.m_restricted = LogicJSONHelper.GetBool(jsonObject, "restricted");

            LogicDataSlot.ReadFromJSON(jsonObject.GetJSONArray("character_item_upgrades"), this.m_characterItemUpgrade);
            LogicDataPair.ReadFromJSON(jsonObject.GetJSONArray("character_item_equipped_characters"), this.m_characterItemEquippedCharacter);
            LogicDataSlot.ReadFromJSON(jsonObject.GetJSONArray("character_item_equipped_slots"), this.m_characterItemEquippedSlot);
            LogicDataSlot.ReadFromJSON(jsonObject.GetJSONArray("character_item_interaction_states"), this.m_characterItemInteractionState);
            this.m_allowDirectHeroControlWhenAttacked = LogicJSONHelper.GetBool(jsonObject, "allow_direct_hero_control");

            foreach ((string key, LogicArrayList<LogicData> list) in new[]
                     {
                         ("character_items_claimed", this.m_characterItemClaimed),
                         ("home_village_hero_line_up", this.m_homeVillageHeroLineUp)
                     })
            {
                LogicJSONArray dataArray = jsonObject.GetJSONArray(key);
                list.Clear();

                for (int i = 0; dataArray != null && i < dataArray.Size(); i++)
                {
                    list.Add(LogicDataTables.GetDataById(dataArray.GetJSONNumber(i).GetIntValue()));
                }
            }

            this.m_consumableMaxOutEquipment = LogicJSONHelper.GetBool(jsonObject, "m_consumableMaxOutEquipment");
            this.m_consumableMaxOutTroops = LogicJSONHelper.GetBool(jsonObject, "m_consumableMaxOutTroops");
            this.m_consumableMaxOutHeroes = LogicJSONHelper.GetBool(jsonObject, "m_consumableMaxOutHeroes");
            this.m_consumableMaxOutSpells = LogicJSONHelper.GetBool(jsonObject, "m_consumableMaxOutSpells");
            this.m_consumableMaxOutPets = LogicJSONHelper.GetBool(jsonObject, "m_consumableMaxOutPets");

            LogicJSONHelper.CopyDataArray(jsonObject.GetJSONArray("emotes_owned"), this.m_ownedEmotes, LogicDataType.EMOTE);
            this.NormalizeOwnedEmotes();
            this.m_actionEmotes.Clear();
            LogicJSONArray actions = jsonObject.GetJSONArray("emotes_action");
            for (int i = 0; i < 6; i++)
                this.m_actionEmotes.Add(actions != null && i < actions.Size() ? actions.GetJSONNumber(i).GetIntValue() : 0);

            LogicJSONArray boosted = jsonObject.GetJSONArray("eventBoostedObjects");
            for (int i = 0; boosted != null && i < boosted.Size(); i++)
                this.m_eventBoostedObjects.Add(LogicJSONHelper.GetDataFromArray(boosted, i));

            this.RefreshBattleAllianceUnits();
        }

        private void SaveCombatItemUpgrades(LogicJSONObject jsonObject, int combatItemType)
        {
            jsonObject.Put(LogicClientAvatar.UPGRADE_KEYS[combatItemType], LogicDataSlot.WriteToJSON(this.m_combatItemUpgrade[combatItemType], false));
        }

        public override void SaveToReplay(LogicJSONObject jsonObject)
        {
            LogicJSONHelper.SetString(jsonObject, "name", this.m_name);
            LogicJSONHelper.SetString(jsonObject, "alliance_name", this.m_allianceName ?? string.Empty);

            if (this.m_allianceId != null)
            {
                LogicJSONHelper.SetInt(jsonObject, "badge_id", this.m_allianceBadgeInfo);
                LogicJSONHelper.SetInt(jsonObject, "alliance_exp_level", this.m_allianceExpLevel);
            }

            LogicJSONHelper.SetInt(jsonObject, "league_type", this.m_leagueType);
            LogicJSONHelper.SetInt(jsonObject, "league_tier", this.m_leagueTier);
            LogicJSONHelper.SetInt(jsonObject, "league_demotion_reason", this.m_leagueChangeReason);

            if (this.m_expendableItems.Size() > 0)
            {
                LogicJSONArray items = new LogicJSONArray(this.m_expendableItems.Size());
                for (int i = 0; i < this.m_expendableItems.Size(); i++)
                    items.Add(this.m_expendableItems[i].CreateJson());
                jsonObject.Put("expendable_items", items);
            }

            if (this.m_avatarId != null)
            {
                LogicJSONHelper.SetInt(jsonObject, "avatar_id_high", this.m_avatarId.GetHigherInt());
                LogicJSONHelper.SetInt(jsonObject, "avatar_id_low", this.m_avatarId.GetLowerInt());
            }

            jsonObject.Put("units", LogicDataSlot.WriteToJSON(this.m_combatItemCount[LogicCombatItemData.COMBAT_ITEM_TYPE_CHARACTER], false));
            this.SaveCombatItemUpgrades(jsonObject, LogicCombatItemData.COMBAT_ITEM_TYPE_CHARACTER);
            jsonObject.Put("spells", LogicDataSlot.WriteToJSON(this.m_combatItemCount[LogicCombatItemData.COMBAT_ITEM_TYPE_SPELL], false));
            this.SaveCombatItemUpgrades(jsonObject, LogicCombatItemData.COMBAT_ITEM_TYPE_SPELL);
            this.SaveCombatItemUpgrades(jsonObject, LogicCombatItemData.COMBAT_ITEM_TYPE_HERO);
            jsonObject.Put("sieges", LogicDataSlot.WriteToJSON(this.m_combatItemCount[LogicCombatItemData.COMBAT_ITEM_TYPE_SIEGE_MACHINE], false));
            this.SaveCombatItemUpgrades(jsonObject, LogicCombatItemData.COMBAT_ITEM_TYPE_SIEGE_MACHINE);
            this.SaveCombatItemUpgrades(jsonObject, LogicCombatItemData.COMBAT_ITEM_TYPE_PET);
            jsonObject.Put("resources", LogicDataSlot.WriteToJSON(this.m_resourceCount, false));

            jsonObject.Put("crafting_needed", LogicDataSlot.WriteToJSON(this.m_resourceCraftingNeeded, false));
            jsonObject.Put("resource_caps", LogicDataSlot.WriteToJSON(this.m_resourceCap, false));

            foreach ((string key, LogicArrayList<LogicUnitSlot> slots) in new[]
                     {
                         ("alliance_units", this.m_allianceUnitCount),
                         ("friendly_alliance_units", this.m_friendlyAllianceUnitCount)
                     })
            {
                LogicJSONArray slotArray = new LogicJSONArray(slots.Size());

                for (int i = 0; i < slots.Size(); i++)
                {
                    LogicJSONObject slotObject = new LogicJSONObject();
                    slots[i].WriteToJSON(slotObject);
                    slotArray.Add(slotObject);
                }

                jsonObject.Put(key, slotArray);
            }

            jsonObject.Put("hero_states", LogicDataSlot.WriteToJSON(this.m_heroState, false));
            jsonObject.Put("hero_health", LogicDataSlot.WriteToJSON(this.m_heroRegenTime, false));
            jsonObject.Put("hero_modes", LogicDataSlot.WriteToJSON(this.m_heroMode, false));

            if (this.m_selectedBuilderBaseHero != null)
            {
                LogicJSONHelper.PutDataToObjectAsInt(jsonObject, "bb_hero", this.m_selectedBuilderBaseHero);
            }

            jsonObject.Put("current_skins", LogicDataSlot.WriteToJSON(this.m_selectedSkin, false));
            jsonObject.Put("pets", LogicDataPair.WriteToJSON(this.m_selectedPet, true));

            if (this.m_upgradingPet != null)
            {
                LogicJSONHelper.PutDataToObjectAsInt(jsonObject, "upg_pet", this.m_upgradingPet);
            }

            LogicJSONArray variableArray = new LogicJSONArray(this.m_variables.Size());

            for (int i = 0; i < this.m_variables.Size(); i++)
            {
                variableArray.Add(new LogicJSONNumber(this.m_variables[i]));
            }

            jsonObject.Put("variables", variableArray);
            jsonObject.Put("units2", LogicDataSlot.WriteToJSON(this.m_unitCountVillage2, false));

            LogicJSONArray builderBaseUnitSlotArray = new LogicJSONArray(this.m_builderBaseUnitSlots.Size());

            for (int i = 0; i < this.m_builderBaseUnitSlots.Size(); i++)
            {
                if (this.m_builderBaseUnitSlots[i].Unit != null)
                {
                    LogicJSONObject slotObject = new LogicJSONObject();
                    this.m_builderBaseUnitSlots[i].Save(slotObject);
                    builderBaseUnitSlotArray.Add(slotObject);
                }
            }

            jsonObject.Put("bb_slots", builderBaseUnitSlotArray);

            LogicJSONHelper.SetInt(jsonObject, "castle_lvl", this.m_allianceCastleLevel);
            LogicJSONHelper.SetInt(jsonObject, "castle_total", this.m_allianceCastleTotalCapacity);
            LogicJSONHelper.SetInt(jsonObject, "castle_used", this.m_allianceCastleUsedCapacity);
            LogicJSONHelper.SetInt(jsonObject, "castle_total_sp", this.m_allianceCastleTotalSpellCapacity);
            LogicJSONHelper.SetInt(jsonObject, "castle_used_sp", this.m_allianceCastleUsedSpellCapacity);
            LogicJSONHelper.SetInt(jsonObject, "castle_total_sm", this.m_allianceCastleTotalSiegeMachineCapacity);
            LogicJSONHelper.SetInt(jsonObject, "castle_used_sm", this.m_allianceCastleUsedSiegeMachineCapacity);
            LogicJSONHelper.SetInt(jsonObject, "town_hall_lvl", this.m_townHallLevel);
            LogicJSONHelper.SetInt(jsonObject, "th_v2_lvl", this.m_townHallLevelVillage2);
            LogicJSONHelper.SetInt(jsonObject, "lab_lvl", this.m_laboratoryLevel);
            LogicJSONHelper.SetInt(jsonObject, "lab_v2_lvl", this.m_laboratoryLevelVillage2);
            LogicJSONHelper.SetInt(jsonObject, "ps_lvl", this.m_petShopLevel);
            LogicJSONHelper.SetInt(jsonObject, "rb_lvl", this.m_recoveryBuildingLevel);
            LogicJSONHelper.SetInt(jsonObject, "b_lvl", this.m_barrackLevel);
            LogicJSONHelper.SetInt(jsonObject, "db_lvl", this.m_darkBarrackLevel);
            LogicJSONHelper.SetInt(jsonObject, "sqb_lvl", this.m_squadBarrackLevel);
            LogicJSONHelper.SetInt(jsonObject, "s_lvl", this.m_spellFactoryLevel);
            LogicJSONHelper.SetInt(jsonObject, "ds_lvl", this.m_darkSpellFactoryLevel);
            LogicJSONHelper.SetInt(jsonObject, "w_lvl", this.m_workshopLevel);
            LogicJSONHelper.SetInt(jsonObject, "bs_lvl", this.m_blacksmithLevel);
            LogicJSONHelper.SetInt(jsonObject, "ht_lvl", this.m_heroTavernLevel);
            LogicJSONHelper.SetInt(jsonObject, "score", this.m_score);
            LogicJSONHelper.SetInt(jsonObject, "duel_score", this.m_duelScore);

            if (this.m_maxedOutArmy)
            {
                LogicJSONHelper.SetBool(jsonObject, "booster_max_out_army", true);
            }

            if (this.m_boosterHp)
            {
                LogicJSONHelper.SetBool(jsonObject, "booster_hp", true);
            }

            if (this.m_redPackageState != 0)
            {
                LogicJSONHelper.SetInt(jsonObject, "red_package_state", this.m_redPackageState);
            }

            if (this.m_restricted)
            {
                LogicJSONHelper.SetBool(jsonObject, "restricted", true);
            }

            jsonObject.Put("emotes_owned", LogicJSONHelper.CreateJSONArray(this.m_ownedEmotes));
            jsonObject.Put("emotes_action", LogicJSONHelper.CreateJSONArray(this.m_actionEmotes));
            LogicJSONArray claimedItemArray = new LogicJSONArray(this.m_characterItemClaimed.Size());

            for (int i = 0; i < this.m_characterItemClaimed.Size(); i++)
            {
                claimedItemArray.Add(new LogicJSONNumber(this.m_characterItemClaimed[i].GetGlobalID()));
            }

            jsonObject.Put("character_items_claimed", claimedItemArray);
            jsonObject.Put("character_item_upgrades", LogicDataSlot.WriteToJSON(this.m_characterItemUpgrade, false));
            jsonObject.Put("character_item_equipped_characters", LogicDataPair.WriteToJSON(this.m_characterItemEquippedCharacter, false));
            jsonObject.Put("character_item_equipped_slots", LogicDataSlot.WriteToJSON(this.m_characterItemEquippedSlot, false));
            jsonObject.Put("character_item_interaction_states", LogicDataSlot.WriteToJSON(this.m_characterItemInteractionState, false));
            LogicJSONHelper.SetBool(jsonObject, "allow_direct_hero_control", this.m_allowDirectHeroControlWhenAttacked);

            LogicJSONArray heroLineUpArray = new LogicJSONArray(this.m_homeVillageHeroLineUp.Size());

            for (int i = 0; i < this.m_homeVillageHeroLineUp.Size(); i++)
            {
                heroLineUpArray.Add(new LogicJSONNumber(this.m_homeVillageHeroLineUp[i].GetGlobalID()));
            }

            jsonObject.Put("home_village_hero_line_up", heroLineUpArray);

            foreach ((string key, bool enabled) in new[]
                     {
                         ("m_consumableMaxOutEquipment", this.m_consumableMaxOutEquipment),
                         ("m_consumableMaxOutTroops", this.m_consumableMaxOutTroops),
                         ("m_consumableMaxOutHeroes", this.m_consumableMaxOutHeroes),
                         ("m_consumableMaxOutSpells", this.m_consumableMaxOutSpells),
                         ("m_consumableMaxOutPets", this.m_consumableMaxOutPets)
                     })
            {
                if (enabled)
                {
                    LogicJSONHelper.SetBool(jsonObject, key, true);
                }
            }

            if (this.m_eventBoostedObjects.Size() > 0)
            {
                LogicJSONArray boosted = new LogicJSONArray(this.m_eventBoostedObjects.Size());
                for (int i = 0; i < this.m_eventBoostedObjects.Size(); i++)
                    LogicJSONHelper.AddDataToArray(boosted, this.m_eventBoostedObjects[i]);
                jsonObject.Put("eventBoostedObjects", boosted);
            }
        }

        public override void SaveSnapShot(LogicJSONObject jsonObject, LogicArrayList<LogicDataSlot> resources, LogicArrayList<LogicUnitSlot> allianceUnits, bool saveResources)
        {
            if (this.m_avatarId != null)
            {
                LogicJSONHelper.SetInt(jsonObject, "avatar_id_high", this.m_avatarId.GetHigherInt());
                LogicJSONHelper.SetInt(jsonObject, "avatar_id_low", this.m_avatarId.GetLowerInt());
            }

            LogicJSONHelper.SetString(jsonObject, "name", this.m_name);
            LogicJSONHelper.SetString(jsonObject, "alliance_name", this.m_allianceName ?? string.Empty);
            LogicJSONHelper.SetInt(jsonObject, "xp_level", this.m_expLevel);

            if (this.m_allianceId != null)
            {
                LogicJSONHelper.SetInt(jsonObject, "alliance_id_high", this.m_allianceId.GetHigherInt());
                LogicJSONHelper.SetInt(jsonObject, "alliance_id_low", this.m_allianceId.GetLowerInt());
                LogicJSONHelper.SetInt(jsonObject, "badge_id", this.m_allianceBadgeInfo);
                LogicJSONHelper.SetInt(jsonObject, "alliance_exp_level", this.m_allianceExpLevel);
                LogicJSONHelper.SetInt(jsonObject, "alliance_unit_visit_capacity", this.m_allianceUnitTroopVisitCapacity);
                LogicJSONHelper.SetInt(jsonObject, "alliance_unit_spell_visit_capacity", this.m_allianceUnitSpellVisitCapacity);
                LogicJSONHelper.SetInt(jsonObject, "alliance_unit_siege_visit_capacity", this.m_allianceUnitSiegeMachineVisitCapacity);
            }

            LogicJSONHelper.SetInt(jsonObject, "league_type", this.m_leagueType);
            LogicJSONHelper.SetInt(jsonObject, "league_tier", this.m_leagueTier);
            LogicJSONHelper.SetInt(jsonObject, "league_demotion_reason", this.m_leagueChangeReason);

            if (resources != null || saveResources)
            {
                jsonObject.Put("resources", LogicDataSlot.WriteToJSON(resources ?? this.m_resourceCount, false));
            }

            if (saveResources)
            {
                jsonObject.Put("crafting_needed", LogicDataSlot.WriteToJSON(this.m_resourceCraftingNeeded, false));
                jsonObject.Put("resource_caps", LogicDataSlot.WriteToJSON(this.m_resourceCap, false));
            }

            foreach ((string key, LogicArrayList<LogicUnitSlot> slots) in new[]
                     {
                         ("alliance_units", allianceUnits ?? this.m_allianceUnitCount),
                         ("friendly_alliance_units", allianceUnits ?? this.m_friendlyAllianceUnitCount)
                     })
            {
                LogicJSONArray slotArray = new LogicJSONArray(slots.Size());

                for (int i = 0; i < slots.Size(); i++)
                {
                    LogicJSONObject slotObject = new LogicJSONObject();
                    slots[i].WriteToJSON(slotObject);
                    slotArray.Add(slotObject);
                }

                jsonObject.Put(key, slotArray);
            }

            jsonObject.Put("hero_states", LogicDataSlot.WriteToJSON(this.m_heroState, false));
            jsonObject.Put("hero_health", LogicDataSlot.WriteToJSON(this.m_heroRegenTime, false));
            this.SaveCombatItemUpgrades(jsonObject, LogicCombatItemData.COMBAT_ITEM_TYPE_HERO);
            this.SaveCombatItemUpgrades(jsonObject, LogicCombatItemData.COMBAT_ITEM_TYPE_PET);
            this.SaveCombatItemUpgrades(jsonObject, LogicCombatItemData.COMBAT_ITEM_TYPE_CHARACTER);
            jsonObject.Put("hero_modes", LogicDataSlot.WriteToJSON(this.m_heroMode, false));
            jsonObject.Put("current_skins", LogicDataSlot.WriteToJSON(this.m_selectedSkin, false));
            jsonObject.Put("pets", LogicDataPair.WriteToJSON(this.m_selectedPet, true));

            if (this.m_upgradingPet != null)
            {
                LogicJSONHelper.PutDataToObjectAsInt(jsonObject, "upg_pet", this.m_upgradingPet);
            }

            LogicJSONArray variableArray = new LogicJSONArray(this.m_variables.Size());

            for (int i = 0; i < this.m_variables.Size(); i++)
            {
                variableArray.Add(new LogicJSONNumber(this.m_variables[i]));
            }

            jsonObject.Put("variables", variableArray);

            LogicJSONHelper.SetInt(jsonObject, "castle_lvl", this.m_allianceCastleLevel);
            LogicJSONHelper.SetInt(jsonObject, "castle_total", this.m_allianceCastleTotalCapacity);
            LogicJSONHelper.SetInt(jsonObject, "castle_used", this.m_allianceCastleUsedCapacity);
            LogicJSONHelper.SetInt(jsonObject, "castle_total_sp", this.m_allianceCastleTotalSpellCapacity);
            LogicJSONHelper.SetInt(jsonObject, "castle_used_sp", this.m_allianceCastleUsedSpellCapacity);
            LogicJSONHelper.SetInt(jsonObject, "castle_total_sm", this.m_allianceCastleTotalSiegeMachineCapacity);
            LogicJSONHelper.SetInt(jsonObject, "castle_used_sm", this.m_allianceCastleUsedSiegeMachineCapacity);
            LogicJSONHelper.SetInt(jsonObject, "town_hall_lvl", this.m_townHallLevel);
            LogicJSONHelper.SetInt(jsonObject, "th_v2_lvl", this.m_townHallLevelVillage2);
            LogicJSONHelper.SetInt(jsonObject, "lab_lvl", this.m_laboratoryLevel);
            LogicJSONHelper.SetInt(jsonObject, "lab_v2_lvl", this.m_laboratoryLevelVillage2);
            LogicJSONHelper.SetInt(jsonObject, "ps_lvl", this.m_petShopLevel);
            LogicJSONHelper.SetInt(jsonObject, "rb_lvl", this.m_recoveryBuildingLevel);
            LogicJSONHelper.SetInt(jsonObject, "b_lvl", this.m_barrackLevel);
            LogicJSONHelper.SetInt(jsonObject, "db_lvl", this.m_darkBarrackLevel);
            LogicJSONHelper.SetInt(jsonObject, "sqb_lvl", this.m_squadBarrackLevel);
            LogicJSONHelper.SetInt(jsonObject, "s_lvl", this.m_spellFactoryLevel);
            LogicJSONHelper.SetInt(jsonObject, "ds_lvl", this.m_darkSpellFactoryLevel);
            LogicJSONHelper.SetInt(jsonObject, "w_lvl", this.m_workshopLevel);
            LogicJSONHelper.SetInt(jsonObject, "bs_lvl", this.m_blacksmithLevel);
            LogicJSONHelper.SetInt(jsonObject, "ht_lvl", this.m_heroTavernLevel);
            LogicJSONHelper.SetInt(jsonObject, "score", this.m_score);
            LogicJSONHelper.SetInt(jsonObject, "duel_score", this.m_duelScore);

            if (this.m_redPackageState != 0)
            {
                LogicJSONHelper.SetInt(jsonObject, "red_package_state", this.m_redPackageState);
            }

            if (this.m_restricted)
            {
                LogicJSONHelper.SetBool(jsonObject, "restricted", true);
            }

            jsonObject.Put("emotes_owned", LogicJSONHelper.CreateJSONArray(this.m_ownedEmotes));
            jsonObject.Put("emotes_action", LogicJSONHelper.CreateJSONArray(this.m_actionEmotes));
            LogicJSONArray claimedItemArray = new LogicJSONArray(this.m_characterItemClaimed.Size());

            for (int i = 0; i < this.m_characterItemClaimed.Size(); i++)
            {
                claimedItemArray.Add(new LogicJSONNumber(this.m_characterItemClaimed[i].GetGlobalID()));
            }

            jsonObject.Put("character_items_claimed", claimedItemArray);
            jsonObject.Put("character_item_upgrades", LogicDataSlot.WriteToJSON(this.m_characterItemUpgrade, false));
            jsonObject.Put("character_item_equipped_characters", LogicDataPair.WriteToJSON(this.m_characterItemEquippedCharacter, false));
            jsonObject.Put("character_item_equipped_slots", LogicDataSlot.WriteToJSON(this.m_characterItemEquippedSlot, false));
            jsonObject.Put("character_item_interaction_states", LogicDataSlot.WriteToJSON(this.m_characterItemInteractionState, false));
            LogicJSONHelper.SetBool(jsonObject, "allow_direct_hero_control", this.m_allowDirectHeroControlWhenAttacked);
        }
    }
}
