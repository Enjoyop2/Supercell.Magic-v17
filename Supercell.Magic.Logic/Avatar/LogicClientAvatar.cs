using Supercell.Magic.Logic.Calendar;
using Supercell.Magic.Logic.Command;
using Supercell.Magic.Logic.Data;
using Supercell.Magic.Logic.Helper;
using Supercell.Magic.Logic.Level;
using Supercell.Magic.Logic.Time;
using Supercell.Magic.Logic.Util;
using Supercell.Magic.Titan.DataStream;
using Supercell.Magic.Titan.Debug;
using Supercell.Magic.Titan.Json;
using Supercell.Magic.Titan.Math;
using Supercell.Magic.Titan.Util;

namespace Supercell.Magic.Logic.Avatar
{
	public sealed class LogicClientAvatar : LogicAvatar
	{
		/// <summary>The keys of the upgrade levels in a replay, by combat item type.</summary>
		private static readonly string[] UPGRADE_KEYS = { "unit_upgrades", "spell_upgrades", "hero_upgrade", "sieges_upgrades", "pet_upgrades" };

		private LogicLong m_avatarId;
		private LogicLong m_currentHomeId;
		private LogicLong m_allianceId;
		private LogicLong m_leagueInstanceId;
		private LogicLong m_challengeId;
		private LogicLong m_newWarLootDate;

		private int i_allianceUnitTroopVisitCapacity;
		private int i_allianceUnitSpellVisitCapacity;
		private int i_allianceUnitSiegeMachineVisitCapacity;
		private int i_allianceBadgeInfo;
		private int i_leagueType;
		private int i_redPackageState;

		private bool b_nameSetByUser;
		private bool b_allianceChatFilterEnabled;

		private LogicAvatarAllianceRole m_allianceRole;
		private int i_allianceExpLevel;
		private int i_prestigeScore;
		private int i_duelPrestigeScore;
		private int i_expLevel;
		private int i_expPoints;
		private int i_diamonds;
		private int i_freeDiamonds;
		private int i_cumulativePurchasedDiamonds;
		private int i_score;
		private int i_duelScore;
		private int i_personalWarPreference;
		private int i_attackRating;
		private int i_attackKFactor;
		private int i_attackWinCount;
		private int i_attackLoseCount;
		private int i_defenseWinCount;
		private int i_defenseLoseCount;
		private int i_bestHvAttackStars;
		private int i_bestHvAttackDestructionPercentage;
		private int i_nameChangeState;
		private int i_currentAttackCountSinceShield;
		private int i_currentDefenseCountSinceShield;
		private int i_duelWinCount;
		private int i_duelLoseCount;
		private int i_duelDrawCount;
		private int i_challengeState;
		private int i_matchmakingType;

		private string s_facebookId;
		private string s_allianceName;
		private string s_name;

		private int i_builderBaseAttackCount;
		private int i_builderBaseDefenseCount;
		private int i_newWarLootGold;
		private int i_newWarLootElixir;
		private int i_newWarLootDarkElixir;
		private int i_newWarLootCommonOre;
		private int i_newWarLootRareOre;
		private int i_newWarLootEpicOre;
		private int i_newArrangedWarType;
		private int i_estimatedBirthDate;
		private int i_availableInRecruitRecommenderEndTime;
		private int i_openIdType;
		private int i_totalSpend;
		private int i_totalSpendScid;
		private int i_appStore;
		private int i_capitalReputation;
		private int i_capitalReputationLevel;
		private int i_capitalResources;
		private int i_lockedEventId;
		private bool b_restricted;
		private bool b_availableForRecruitment;
		private bool b_leased;
		private bool b_isEventBonusUnitsAdded;
		private bool b_showOnlyRelevantTroopRequests;
		private bool b_randomSkinsModeEnabled;
		private bool b_showLastRaidSeasonResultsScreen;
		private string s_createCountry;
		private string s_pricingCountry;
		private string s_openId;
		private LogicLong m_accountId;
		private LogicLong m_lockedAllianceId;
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

		public LogicClientAvatar()
		{
			i_expLevel = 1;
			i_lockedEventId = -1;
			i_capitalReputationLevel = 1;
			b_availableForRecruitment = true;
			b_showOnlyRelevantTroopRequests = true;
			s_pricingCountry = string.Empty;
			i_allianceBadgeInfo = -1;
			i_nameChangeState = -1;
			i_attackRating = 1200;
			i_attackKFactor = 60;
			i_personalWarPreference = 1;

			InitBase();
		}

		public override void Destruct()
		{
			base.Destruct();

			m_avatarId = null;
			m_currentHomeId = null;
			m_leagueInstanceId = null;
			m_allianceId = null;
			s_allianceName = null;
			s_facebookId = null;
			s_name = null;
		}

		public override void InitBase()
		{
			base.InitBase();

			s_name = string.Empty;

			m_avatarId = new LogicLong();
			m_currentHomeId = new LogicLong();
			m_newWarLootDate = new LogicLong();
			m_accountId = new LogicLong();
			m_playerTags = new LogicArrayList<LogicData>();
			m_avatarTournamentStats = new LogicAvatarTournamentStats();
			m_avatarDuelTournamentStats = new LogicAvatarTournamentStats();
			m_privacyPreferences = new LogicAvatarPrivacyPreferences();
			m_pushNotificationSettings = new LogicAvatarPushNotificationSettings();
			m_banInformation = new LogicBanInfoContainer();
			m_maxArmyTimer = new LogicVariableTimer(this, 20, 21, 22);
			m_heroPotionTimer = new LogicVariableTimer(this, 25, 26, 27);
			m_starBonusMultiplierTimer = new LogicVariableTimer(this, 97, 98, -1);
		}

		public override void GetChecksum(ChecksumHelper checksumHelper)
		{
			checksumHelper.StartObject("LogicClientAvatar");
			base.GetChecksum(checksumHelper);
			checksumHelper.WriteValue("m_expPoints", i_expPoints);
			checksumHelper.WriteValue("m_expLevel", i_expLevel);
			if (!b_leased)
			{
				checksumHelper.WriteValue("m_diamonds", i_diamonds);
				checksumHelper.WriteValue("m_freeDiamonds", i_freeDiamonds);
			}
			checksumHelper.WriteValue("m_score", i_score);
			checksumHelper.WriteValue("m_duelScore", i_duelScore);

			if (IsInAlliance())
			{
				checksumHelper.WriteValue("isInAlliance", 13);
			}

			checksumHelper.EndObject();
		}

		public static LogicClientAvatar GetDefaultAvatar()
		{
			LogicClientAvatar defaultAvatar = new LogicClientAvatar();
			LogicGlobals globalsInstance = LogicDataTables.GetGlobals();

			defaultAvatar.i_diamonds = globalsInstance.GetStartingDiamonds();
			defaultAvatar.i_freeDiamonds = globalsInstance.GetStartingDiamonds();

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
			return m_allianceId;
		}

		public void SetAllianceId(LogicLong value)
		{
			m_allianceId = value;
		}

		public override string GetAllianceName()
		{
			return s_allianceName;
		}

		public void SetAllianceName(string value)
		{
			s_allianceName = value;
		}

		public override LogicAvatarAllianceRole GetAllianceRole()
		{
			return m_allianceRole;
		}

		public void SetAllianceRole(LogicAvatarAllianceRole value)
		{
			m_allianceRole = value;
		}

		public override int GetAllianceBadgeInfo()
		{
			return i_allianceBadgeInfo;
		}

		public void SetAllianceBadgeInfo(int value)
		{
			i_allianceBadgeInfo = value;
		}

		public int GetAllianceExpLevel()
		{
			return i_allianceExpLevel;
		}

		public void SetAllianceExpLevel(int value)
		{
			i_allianceExpLevel = value;
		}

		public int GetPersonalWarPreference()
		{
			return i_personalWarPreference;
		}

		public void SetPersonalWarPreference(int preference)
		{
			i_personalWarPreference = preference;
		}

		public override bool IsInAlliance()
		{
			return m_allianceId != null;
		}

		public override int GetExpLevel()
		{
			return i_expLevel;
		}

		public void SetExpLevel(int expLevel)
		{
			i_expLevel = expLevel;
		}

		public int GetExpPoints()
		{
			return i_expPoints;
		}

		public void SetExpPoints(int expPoints)
		{
			i_expPoints = expPoints;
		}

		public LogicLong GetId()
		{
			return m_avatarId;
		}

		public void SetId(LogicLong id)
		{
			m_avatarId = id;
		}

		public LogicLong GetCurrentHomeId()
		{
			return m_currentHomeId;
		}

		public void SetCurrentHomeId(LogicLong id)
		{
			m_currentHomeId = id;
		}

		public bool GetNameSetByUser()
		{
			return b_nameSetByUser;
		}

		public void SetNameSetByUser(bool set)
		{
			b_nameSetByUser = set;
		}

		public int GetNameChangeState()
		{
			return i_nameChangeState;
		}

		public void SetNameChangeState(int state)
		{
			i_nameChangeState = state;
		}

		public override string GetName()
		{
			return s_name;
		}

		public void SetName(string name)
		{
			s_name = name;
		}

		public bool IsRandomSkinsModeEnabled()
		{
			return b_randomSkinsModeEnabled;
		}

		public void SetRandomSkinsModeEnabled(bool enabled)
		{
			b_randomSkinsModeEnabled = enabled;
		}

		public string GetFacebookId()
		{
			return s_facebookId;
		}

		public void SetFacebookId(string facebookId)
		{
			s_facebookId = facebookId;
		}

		public bool GetAllianceChatFilterEnabled()
		{
			return b_allianceChatFilterEnabled;
		}

		public void SetAllianceChatFilterEnabled(bool enabled)
		{
			b_allianceChatFilterEnabled = enabled;
		}

		public bool HasEnoughDiamonds(int count, bool callListener, LogicLevel level)
		{
			bool enough = i_diamonds >= count;

			if (!enough && callListener)
			{
				level.GetGameListener().NotEnoughDiamonds();
			}

			return enough;
		}

		public bool HasEnoughBoosters(LogicBoosterData data, int count, bool callListener, LogicLevel level)
		{
			bool enough = GetBoosterCount(data) >= count;

			if (!enough && callListener && level != null)
			{
				level.GetGameListener().NotEnoughBoosters(data);
			}

			return enough;
		}

		public bool HasEnoughResources(LogicResourceData data, int count, bool callListener, LogicCommand command, bool unk)
		{
			bool enough = GetResourceCount(data) >= count;

			if (callListener && !enough)
			{
				if (m_level != null)
				{
					m_level.GetGameListener().NotEnoughResources(data, count, command, unk);
				}
			}

			return enough;
		}

		/// <summary>Tells the player the whole price of a single missing resource, but only the missing part when there are several.</summary>
		public bool HasEnoughResources(LogicArrayList<LogicDataSlot> resources, bool callListener, LogicCommand command, bool unk)
		{
			LogicArrayList<LogicDataSlot> missingResources = new LogicArrayList<LogicDataSlot>();

			for (int i = 0; i < resources.Size(); i++)
			{
				if (GetResourceCount((LogicResourceData)resources[i].GetData()) < resources[i].GetCount())
				{
					missingResources.Add(resources[i].Clone());
				}
			}

			if (callListener && m_level != null)
			{
				if (missingResources.Size() == 1)
				{
					m_level.GetGameListener().NotEnoughResources((LogicResourceData)missingResources[0].GetData(), missingResources[0].GetCount(), command, unk);
				}
				else if (missingResources.Size() > 1)
				{
					for (int i = 0; i < missingResources.Size(); i++)
					{
						LogicDataSlot slot = missingResources[i];
						slot.SetCount(slot.GetCount() - GetResourceCount((LogicResourceData)slot.GetData()));
					}

					m_level.GetGameListener().NotEnoughResources(missingResources, command);
				}
			}

			return missingResources.Size() == 0;
		}

		public int GetDiamonds()
		{
			return i_diamonds;
		}

		public void SetDiamonds(int count)
		{
			i_diamonds = count;
		}

		public void UseDiamonds(int count)
		{
			i_diamonds -= count;

			if (i_freeDiamonds > i_diamonds)
			{
				i_freeDiamonds = i_diamonds;
			}
		}

		public int GetFreeDiamonds()
		{
			return i_freeDiamonds;
		}

		public void SetFreeDiamonds(int count)
		{
			i_freeDiamonds = count;
		}

		public void AddCumulativePurchasedDiamonds(int count)
		{
			i_cumulativePurchasedDiamonds += count;
		}

		public int GetCumulativePurchasedDiamonds()
		{
			return i_cumulativePurchasedDiamonds;
		}

		public int GetLeagueType()
		{
			return LogicMath.Clamp(i_leagueType, 0, LogicDataTables.GetTable(LogicDataType.LEAGUE).GetItemCount() - 1);
		}

		public void SetLeagueType(int value)
		{
			i_leagueType = value;
		}

		public int GetAttackWinCount()
		{
			return i_attackWinCount;
		}

		public void SetAttackWinCount(int value)
		{
			i_attackWinCount = value;
		}

		public int GetAttackLoseCount()
		{
			return i_attackLoseCount;
		}

		public void SetAttackLoseCount(int value)
		{
			i_attackLoseCount = value;
		}

		public int GetDefenseWinCount()
		{
			return i_defenseWinCount;
		}

		public void SetDefenseWinCount(int value)
		{
			i_defenseWinCount = value;
		}

		public int GetDefenseLoseCount()
		{
			return i_defenseLoseCount;
		}

		public void SetDefenseLoseCount(int value)
		{
			i_defenseLoseCount = value;
		}

		public int GetDuelWinCount()
		{
			return i_duelWinCount;
		}

		public void SetDuelWinCount(int value)
		{
			i_duelWinCount = value;
		}

		public int GetDuelLoseCount()
		{
			return i_duelLoseCount;
		}

		public void SetDuelLoseCount(int value)
		{
			i_duelLoseCount = value;
		}

		public int GetDuelDrawCount()
		{
			return i_duelDrawCount;
		}

		public void SetDuelDrawCount(int value)
		{
			i_duelDrawCount = value;
		}

		public LogicLong GetLeagueInstanceId()
		{
			return m_leagueInstanceId;
		}

		public void SetLeagueInstanceId(LogicLong id)
		{
			m_leagueInstanceId = id;
		}

		public int GetCurrentAttackCountSinceShield()
		{
			return i_currentAttackCountSinceShield;
		}

		public void SetCurrentAttackCountSinceShield(int value)
		{
			i_currentAttackCountSinceShield = value;
		}

		public int GetCurrentDefenseCountSinceShield()
		{
			return i_currentDefenseCountSinceShield;
		}

		public void SetCurrentDefenseCountSinceShield(int value)
		{
			i_currentDefenseCountSinceShield = value;
		}

		public int GetScore()
		{
			return i_score;
		}

		public int GetBuilderBaseTrophies()
		{
			return i_duelScore;
		}

		public void SetBuilderBaseTrophies(int score)
		{
			i_duelScore = score;
		}

		public void SetScore(int value)
		{
			i_score = value;
		}

		public int GetPrestigeScore()
		{
			return i_prestigeScore;
		}

		public void SetPrestigeScore(int value)
		{
			i_prestigeScore = value;
		}

		public int GetDuelPrestigeScore()
		{
			return i_duelPrestigeScore;
		}

		public void SetDuelPrestigeScore(int value)
		{
			i_duelPrestigeScore = value;
		}

		public int GetChallengeState()
		{
			return i_challengeState;
		}

		public void SetChallengeState(int value)
		{
			i_challengeState = value;
		}

		public LogicLong GetChallengeId()
		{
			return m_challengeId;
		}

		public void SetChallengeId(LogicLong value)
		{
			m_challengeId = value;
		}

		public override int GetResourceCount(LogicResourceData data)
		{
			if (data.IsPremiumCurrency())
			{
				return i_diamonds;
			}

			if (data == LogicDataTables.GetCapitalResourceData())
			{
				return i_capitalResources;
			}

			return base.GetResourceCount(data);
		}

		public override LogicLeagueData GetLeagueTypeData()
		{
			LogicDataTable table = LogicDataTables.GetTable(LogicDataType.LEAGUE);
			Debugger.DoAssert(i_leagueType > -1 && table.GetItemCount() > i_leagueType, "Player league ranking out of bounds");
			return (LogicLeagueData)table.GetItemAt(i_leagueType);
		}

		public override void XpGainHelper(int count)
		{
			if (count > 0)
			{
				int maxExpPoints = LogicDataTables.GetExperienceLevel(i_expLevel).GetMaxExpPoints();

				if (i_expLevel < LogicExperienceLevelData.GetLevelCap())
				{
					int gainExpPoints = i_expPoints + count;

					if (gainExpPoints >= maxExpPoints)
					{
						if (i_expLevel + 1 == LogicExperienceLevelData.GetLevelCap())
						{
							gainExpPoints = maxExpPoints;
						}

						gainExpPoints -= maxExpPoints;

						i_expLevel += 1;
						m_listener.ExpLevelGained(gainExpPoints);

						if (m_level != null)
						{
							if (m_level.GetPlayerAvatar() == this)
							{
								m_level.GetGameListener().LevelUp(i_expLevel);
							}

							if (m_level.GetHomeOwnerAvatar() == this)
							{
								m_level.RefreshNewShopUnlocksExp();
							}
						}
					}
					else
					{
						m_listener.ExpPointsGained(gainExpPoints);
					}

					i_expPoints = gainExpPoints;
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
						AddCapitalResource(count);
					}
					else
					{
						SetResourceCount(resourceData, GetResourceCount(resourceData) + count);
						m_listener.CommodityCountChanged(0, resourceData, GetResourceCount(resourceData));
					}
				}
			}
		}

		public override bool DeliverBuilderBaseAttackReward(int goldCount, int elixirCount, int bonusGoldCount, int bonusElixirCount, int stars, int requiredStars)
		{
			m_level.RefreshResourceCaps();
			bool starBonusDelivered = DeliverBuilderBaseStarBonus(bonusGoldCount, bonusElixirCount, stars, requiredStars);

			LogicResourceData[] resourceDatas = { LogicDataTables.GetGold2Data(), LogicDataTables.GetElixir2Data() };
			LogicResourceData[] bankedResourceDatas = { LogicDataTables.GetBankedGold2Data(), LogicDataTables.GetBankedElixir2Data() };
			int[] counts = { goldCount, elixirCount };

			for (int i = 0; i < counts.Length; i++)
			{
				if (counts[i] >= 1)
				{
					int previousCount = GetResourceCount(resourceDatas[i]);

					AddResource(0, resourceDatas[i], counts[i], GetResourceCap(resourceDatas[i]));

					int bankedCount = (GetResourceCount(resourceDatas[i]) - previousCount) * GetVariableByName("PassPerkSavingsBBMultiplier");

					AddResource(0, bankedResourceDatas[i], bankedCount, GetResourceCap(bankedResourceDatas[i]));
				}
			}

			if (starBonusDelivered)
			{
				m_level.GetActionsTracker().ReceivedBuilderStarBonus();
			}

			return true;
		}

		public override bool DeliverStarBonus(LogicArrayList<LogicDataSlot> resources)
		{
			int[] previousCaps = new int[resources.Size()];

			for (int i = 0; i < resources.Size(); i++)
			{
				previousCaps[i] = GetResourceCap((LogicResourceData)resources[i].GetData());
			}

			m_level.RefreshResourceCaps();

			for (int i = 0; i < resources.Size(); i++)
			{
				LogicResourceData data = (LogicResourceData)resources[i].GetData();
				LogicResourceData referenceData = data.GetResourceReferenceData();

				int count = resources[i].GetCount();
				int cap = LogicMath.Max(previousCaps[i], GetResourceCap(data));

				if (count >= 1 && cap >= 1 && (referenceData == null || GetResourceCap(referenceData) > 0))
				{
					AddResource(0, data, count, cap);
					m_level.GetGameListener().StarBonusResourceDelivered(data, count);
				}
			}

			m_listener.StarBonusAdded(resources);
			StarBonusReceived();

			return true;
		}

		public override bool AwardWarLoot(int gold, int elixir, int darkElixir, int commonOre, int rareOre, int epicOre, int arrangedWar, LogicLong warInstanceId)
		{
			if (warInstanceId != null && !LogicLong.Equals(m_newWarLootDate, warInstanceId))
			{
				i_newWarLootGold += gold;
				i_newWarLootElixir += elixir;
				i_newWarLootDarkElixir += darkElixir;
				i_newWarLootCommonOre += commonOre;
				i_newWarLootRareOre += rareOre;
				i_newWarLootEpicOre += epicOre;
				i_newArrangedWarType += arrangedWar;

				m_newWarLootDate = warInstanceId;

				return true;
			}

			return false;
		}

		public override bool DeliverWarLoot(LogicLevel level)
		{
			if (i_newWarLootGold + i_newWarLootElixir + i_newWarLootDarkElixir + i_newWarLootCommonOre + i_newWarLootRareOre + i_newWarLootEpicOre +
				i_newArrangedWarType == 0)
			{
				return false;
			}

			LogicResourceData[] resources =
			{
				LogicDataTables.GetWarGoldData(), LogicDataTables.GetWarElixirData(), LogicDataTables.GetWarDarkElixirData(),
				LogicDataTables.GetCommonOreData(), LogicDataTables.GetRareOreData(), LogicDataTables.GetEpicOreData()
			};
			int[] counts = { i_newWarLootGold, i_newWarLootElixir, i_newWarLootDarkElixir, i_newWarLootCommonOre, i_newWarLootRareOre, i_newWarLootEpicOre };
			int[] caps = new int[resources.Length];

			for (int i = 0; i < resources.Length; i++)
			{
				caps[i] = GetResourceCap(resources[i]);
			}

			m_level.RefreshResourceCaps();

			for (int i = 0; i < resources.Length; i++)
			{
				if (counts[i] >= 1 && (resources[i] != LogicDataTables.GetWarDarkElixirData() || IsDarkElixirUnlocked()))
				{
					AddResource(0, resources[i], counts[i], LogicMath.Max(caps[i], GetResourceCap(resources[i])));
				}
			}

			bool arrangedWar = i_newArrangedWarType >= 1;

			i_newWarLootGold = 0;
			i_newWarLootElixir = 0;
			i_newWarLootDarkElixir = 0;
			i_newWarLootCommonOre = 0;
			i_newWarLootRareOre = 0;
			i_newWarLootEpicOre = 0;
			i_newArrangedWarType = 0;

			if (!GetHasBeenInArrangedWar() && arrangedWar)
			{
				SetVariableByName("BeenInArrangedWar", 1);
				level.SaveLayoutForArrangedWar(this);
			}

			return true;
		}

		public void SetAllianceGamesTask(LogicTask task)
		{
			m_allianceGamesTask = task;
			m_allianceGamesTaskProgress = task != null ? new LogicTaskProgress() : null;
			m_allianceGamesTaskProgress?.InitWithTask(task);
		}

		public override void FastForwardBuilderBaseStarBonusTimerSeconds(int secs)
		{
			int remainingSecs = GetBuilderBaseStarBonusResetSecondsLeft();

			if (remainingSecs <= secs)
			{
				if (GetVariableByName("LootLimitCooldown") == 1)
				{
					StartLootLimitTimer(secs - remainingSecs, m_level.GetHomeOwnerAvatarChangeListener().GetCurrentTimestamp());
					SetVariableByName("LootLimitCooldown", 0);
					SetVariableByName("LootLimitWinCount", 0);
				}
				else
				{
					SetVariableByName("LootLimitTimerEndSubTick", m_level.GetLogicTime().GetTick());
				}
			}
			else
			{
				int endSubtick = GetVariableByName("LootLimitTimerEndSubTick");
				int endTimestamp = GetVariableByName("LootLimitTimerEndTimestamp");
				int logicTime = m_level.GetLogicTime().GetTick();
				int currentTimestamp = m_level.GetGameMode().GetStartTime();
				int remainingTime = 60 * LogicMath.Clamp(endTimestamp - currentTimestamp, -35791394, 35791394);

				if (endTimestamp < 1 || currentTimestamp == -1)
				{
					logicTime = endSubtick;
					remainingTime = -60 * secs;
				}

				endSubtick = logicTime + remainingTime;

				if (LogicDataTables.GetGlobals().ClampAvatarTimersToMax())
				{
					remainingSecs = LogicMath.Clamp((endSubtick - m_level.GetLogicTime().GetTick()) / 60, 1,
													60 * LogicCalendar.GetDuelLootLimitCooldownInMinutes(m_level.GetGameMode().GetCalendar(),
																										 m_level.GetGameMode().GetConfiguration()));
					endSubtick = m_level.GetLogicTime().GetTick() + 60 * remainingSecs;
					SetVariableByName("LootLimitTimerEndTimestamp", currentTimestamp + remainingSecs);
				}

				SetVariableByName("LootLimitTimerEndSubTick", endSubtick);
			}
		}

		public override void FastForwardStarBonusTimerSeconds(int secs)
		{
			int remainingSecs = GetStarBonusCooldownSeconds();

			if (remainingSecs <= secs)
			{
				if (GetVariableByName("StarBonusCooldown") == 1)
				{
					RestartStartBonusLimitTimer(secs - remainingSecs, m_level.GetHomeOwnerAvatarChangeListener().GetCurrentTimestamp());
					SetVariableByName("StarBonusCooldown", 0);
				}
				else
				{
					SetVariableByName("StarBonusTimerEndSubTick", m_level.GetLogicTime().GetTick());
				}
			}
			else
			{
				int endSubtick = GetVariableByName("StarBonusTimerEndSubTick");
				int endTimestamp = GetVariableByName("StarBonusTimerEndTimestep");
				int logicTime = m_level.GetLogicTime().GetTick();
				int currentTimestamp = m_level.GetGameMode().GetStartTime();
				int remainingTime = 60 * LogicMath.Clamp(endTimestamp - currentTimestamp, -35791394, 35791394);

				if (endTimestamp < 1 || currentTimestamp == -1)
				{
					logicTime = endSubtick;
					remainingTime = -60 * secs;
				}

				endSubtick = logicTime + remainingTime;

				if (LogicDataTables.GetGlobals().ClampAvatarTimersToMax())
				{
					endSubtick = m_level.GetLogicTime().GetTick() + 60 * LogicMath.Clamp((endSubtick - m_level.GetLogicTime().GetTick()) / 60, 1,
									 60 * LogicDataTables.GetGlobals().GetStarBonusCooldownMinutes());
				}

				SetVariableByName("StarBonusTimerEndSubTick", endSubtick);
			}
		}

		private void AddResource(int commodityType, LogicResourceData resourceData, int gainCount, int resourceCap)
		{
			int resourceCount = GetResourceCount(resourceData);
			int newCount = LogicMath.Max(resourceCount + gainCount, 0);

			if (gainCount <= 0)
			{
				SetResourceCount(resourceData, newCount);
				GetChangeListener().CommodityCountChanged(commodityType, resourceData, newCount);
			}
			else
			{
				newCount = LogicMath.Min(newCount, resourceCap);
				resourceCount = LogicMath.Min(resourceCount, resourceCap);

				if (newCount > resourceCount)
				{
					SetResourceCount(resourceData, newCount);
					GetChangeListener().CommodityCountChanged(commodityType, resourceData, newCount);
				}
			}
		}

		/// <summary>The stars over the limit count for the next bonus, unless the cooldown starts.</summary>
		public void BuilderBaseStarBonusFilled(int overflowStars)
		{
			int lootLimitFreeSpeedUp = GetVariableByName("LootLimitFreeSpeedUp");

			if (lootLimitFreeSpeedUp >= LogicDataTables.GetGlobals().GetDuelLootLimitFreeSpeedUps())
			{
				if (GetBuilderBaseStarBonusResetSecondsLeft() <= 0)
				{
					StartLootLimitTimer(0, m_level.GetHomeOwnerAvatarChangeListener().GetCurrentTimestamp());
					SetVariableByName("LootLimitWinCount", overflowStars);
				}
				else
				{
					SetVariableByName("LootLimitCooldown", 1);
				}
			}
			else
			{
				StartLootLimitTimer(0, m_level.GetHomeOwnerAvatarChangeListener().GetCurrentTimestamp());
				SetVariableByName("LootLimitWinCount", overflowStars);
				SetVariableByName("LootLimitFreeSpeedUp", lootLimitFreeSpeedUp + 1);
			}
		}

		/// <summary>The client counts 60 sub ticks a second for this timer and the star bonus one, although a sub tick lasts 16 ms.</summary>
		public int GetBuilderBaseStarBonusResetSecondsLeft()
		{
			int remainingSubtick = GetVariableByName("LootLimitTimerEndSubTick") - m_level.GetLogicTime().GetTick();

			return remainingSubtick < 1 ? 0 : (remainingSubtick + 59) / 60;
		}

		public int GetStarBonusCooldownSeconds()
		{
			int remainingSubtick = GetVariableByName("StarBonusTimerEndSubTick") - m_level.GetLogicTime().GetTick();

			return remainingSubtick < 1 ? 0 : (remainingSubtick + 59) / 60;
		}

		public void StartLootLimitTimer(int passedSecs, int timestamp)
		{
			int secs = LogicCalendar.GetDuelLootLimitCooldownInMinutes(m_level.GetGameMode().GetCalendar(), m_level.GetGameMode().GetConfiguration()) * 60 - passedSecs;

			if (secs < 1)
			{
				SetVariableByName("LootLimitTimerEndSubTick", m_level.GetLogicTime().GetTick());
			}
			else
			{
				SetVariableByName("LootLimitTimerEndSubTick", m_level.GetLogicTime().GetTick() + 60 * secs);

				if (timestamp != -1)
				{
					SetVariableByName("LootLimitTimerEndTimestamp", timestamp + secs);
				}
			}
		}

		public void RestartStartBonusLimitTimer(int passedSecs, int timestamp)
		{
			int secs = LogicDataTables.GetGlobals().GetStarBonusCooldownMinutes() * 60 - passedSecs;

			if (secs < 1)
			{
				SetVariableByName("StarBonusTimerEndSubTick", m_level.GetLogicTime().GetTick());
			}
			else
			{
				SetVariableByName("StarBonusTimerEndSubTick", m_level.GetLogicTime().GetTick() + 60 * secs);

				if (timestamp != -1)
				{
					SetVariableByName("StarBonusTimerEndTimestep", timestamp + secs);
				}
			}
		}

		public override void BuilderBaseStarBonusTickSecond()
		{
			if (GetBuilderBaseStarBonusResetSecondsLeft() <= 0)
			{
				if (GetVariableByName("LootLimitCooldown") == 1)
				{
					StartLootLimitTimer(0, m_level.GetHomeOwnerAvatarChangeListener().GetCurrentTimestamp());
					SetVariableByName("LootLimitCooldown", 0);
					SetVariableByName("LootLimitWinCount", 0);
				}
			}
		}

		public override void StarBonusTickSecond()
		{
			if (GetStarBonusCooldownSeconds() <= 0)
			{
				if (GetVariableByName("StarBonusCooldown") == 1)
				{
					RestartStartBonusLimitTimer(0, m_level.GetHomeOwnerAvatarChangeListener().GetCurrentTimestamp());
					SetVariableByName("StarBonusCooldown", 0);
				}
			}
		}

		public int GetStarBonusStarCount()
		{
			return GetVariableByName("StarBonusCounter");
		}

		public int GetBuilderBaseStarBonusProgress()
		{
			return GetVariableByName("LootLimitWinCount");
		}

		public void SetStarBonusStarCount(int count)
		{
			SetVariableByName("StarBonusCounter", count);
		}

		public bool IsStarBonusCooldownActive()
		{
			return GetVariableByName("StarBonusCooldown") == 1;
		}

		public bool IsBuilderBaseStarBonusCooldownActive()
		{
			return GetVariableByName("LootLimitCooldown") == 1;
		}

		/// <summary>The seconds between two requests, shortened by the season pass.</summary>
		public int GetAllianceTroopRequestCooldown()
		{
			int percent = 100 - GetVariableByName("PassPerkClanCastleRequestCooldown");

			if (IsInAlliance() && i_allianceExpLevel > 0)
			{
				LogicAllianceLevelData allianceLevelData = LogicDataTables.GetAllianceLevel(i_allianceExpLevel);

				if (allianceLevelData != null)
				{
					return 60 * percent * allianceLevelData.GetTroopRequestCooldown() / 100;
				}
			}

			return percent * LogicDataTables.GetGlobals().GetAllianceTroopRequestCooldown() / 100;
		}

		/// <summary>Makes the used army the previous one. Troops that were in it before and were not used now are left out, like heroes and pets.</summary>
		public void SaveUsedArmyToLastUsed(LogicArrayList<LogicDataSlot> unitCount, LogicArrayList<LogicDataSlot> spellCount)
		{
			LogicArrayList<LogicDataSlot> usedArmy = new LogicArrayList<LogicDataSlot>();

			for (int i = 0; i < m_previousArmy.Size(); i++)
			{
				if (m_previousArmy[i].GetCount() >= 1)
				{
					usedArmy.Add(new LogicDataSlot(m_previousArmy[i].GetData(), 0));
				}
			}

			for (int i = 0; i < unitCount.Size(); i++)
			{
				LogicCombatItemData data = (LogicCombatItemData)unitCount[i].GetData();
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
				LogicCombatItemData data = (LogicCombatItemData)usedArmy[i].GetData();
				int count = usedArmy[i].GetCount();

				if (GetPresetUnitCount(data, 0) != count)
				{
					SetCommodityCount(2, data, count);
					m_listener.CommodityCountChanged(2, data, count);
				}
			}
		}

		public void StarBonusReceived()
		{
			m_level.GetActionsTracker().ReceivedStarBonus();

			int starBonusTimesCollected = GetVariableByName("StarBonusTimesCollected");
			SetVariableByName("StarBonusTimesCollected", starBonusTimesCollected + 1);

			if (starBonusTimesCollected == 0)
			{
				RestartStartBonusLimitTimer(0, m_level.GetHomeOwnerAvatar().GetChangeListener().GetCurrentTimestamp());
			}

			if (GetStarBonusCooldownSeconds() <= 0)
			{
				RestartStartBonusLimitTimer(0, m_level.GetHomeOwnerAvatar().GetChangeListener().GetCurrentTimestamp());
			}
			else
			{
				SetVariableByName("StarBonusCooldown", 1);
			}
		}

		public int GetAllianceUnitTroopVisitCapacity()
		{
			return i_allianceUnitTroopVisitCapacity;
		}

		public int GetAllianceUnitSpellVisitCapacity()
		{
			return i_allianceUnitSpellVisitCapacity;
		}

		public int GetAllianceUnitDeploymentMethod()
		{
			return GetVariableByName("AllianceUnitDeploymentMethod");
		}

		public void SetAllianceUnitDeploymentMethod(int method, int siegeIndex)
		{
			SetVariableByName("AllianceUnitDeploymentMethod", method);
			SetVariableByName("SelectedSiegeMachineIndex", siegeIndex);
		}

		public int GetSelectedCCSiegeIndex()
		{
			return GetVariableByName("SelectedSiegeMachineIndex");
		}

		public int GetHardModeSelectedFC()
		{
			return GetVariableByName("HardModeSelectedFC");
		}

		public void SetHardModeSelectedFC(int value)
		{
			SetVariableByName("HardModeSelectedFC", value);
		}

		public int GetRejectedClanInviteCount()
		{
			return GetVariableByName("RejectClanInviteCounter");
		}

		public void SetRejectedClanInviteCount(int count)
		{
			SetVariableByName("RejectClanInviteCounter", count);
		}

		public int GetTroopTrainingBoostPct()
		{
			return GetVariableByName("PassPerkTroopTrainingBoost") + GetVariableByName("ProgressTrackEventTroopTrainingBoost");
		}

		public LogicLong GetCapitalRaidAllianceId()
		{
			return new LogicLong(GetVariableByName("CapitalRaidAllianceIdHigh"), GetVariableByName("CapitalRaidAllianceIdLow"));
		}

		public int GetCapitalRaidCalendarEventId()
		{
			return GetVariableByName("CapitalRaidCalendarEventId");
		}

		public void MarkCapitalRaidAsSeen(LogicLong raidId)
		{
			if (m_allianceId != null)
			{
				SetVariableByName("CapitalRaidSeenIdHigh", raidId.GetHigherInt());
				SetVariableByName("CapitalRaidSeenIdLow", raidId.GetLowerInt());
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

			if (GetVariableByName(variable) < level)
			{
				SetVariableByName(variable, level);
			}
		}

		public void MarkDiscountBubbleAsSeen(int timestamp)
		{
			SetVariableByName("DiscountBubbleSeenTimestamp", timestamp);
		}

		public void MarkGoldPassInfoScreenTeaserAsSeen(int timestamp)
		{
			SetVariableByName("GoldPassInfoScreenTeaserSeenTimestamp", timestamp);
		}

		/// <summary>Type 1 is the campaign in the shop, type 2 the one on the home screen.</summary>
		public void SetSCIDRewardsLastCampaignId(int type, int campaignId)
		{
			switch (type)
			{
				case 1:
					SetVariableByName("LastSCIDShopCampaignId", campaignId);
					break;
				case 2:
					SetVariableByName("LastSCIDUICampaignId", campaignId);
					break;
			}
		}

		public void SetTriggerHeroAbilityOnDeathEnabled(bool enabled)
		{
			SetVariableByName("TriggerHeroAbilityOnDeath", enabled ? 255 : 0);
		}

		public void SetShowOnlyRelevantTroopRequests(bool enabled)
		{
			SetVariableByName("ShowOnlyRelevantTroopRequests", enabled ? 1 : 0);
			b_showOnlyRelevantTroopRequests = enabled;
		}

		public void SetShowLastRaidSeasonResultsScreen(bool enabled)
		{
			SetVariableByName("ShowLastRaidSeasonResultsScreen", enabled ? 1 : 0);
			b_showLastRaidSeasonResultsScreen = enabled;
		}

		public void SetPlayerTags(LogicArrayList<LogicData> playerTags)
		{
			LogicArrayList<LogicData> copy = new LogicArrayList<LogicData>(playerTags.Size());
			copy.AddAll(playerTags);

			m_playerTags = copy;
		}

		public void ResetBestHvAttack()
		{
			m_bestHvAttackTimestamp = 0;
			i_bestHvAttackStars = 0;
			i_bestHvAttackDestructionPercentage = 0;
		}

		public void ResetEventBonusUnits()
		{
			b_isEventBonusUnitsAdded = false;
		}

		public bool HasBoughtRedPackageThisYear()
		{
			return (i_redPackageState & 0x10) != 0;
		}

		public bool IsAllianceLeader()
		{
			return IsInAlliance() && m_allianceRole == LogicAvatarAllianceRole.LEADER;
		}

		public bool CanEditCapitalLayouts()
		{
			return m_allianceRole == LogicAvatarAllianceRole.LEADER || m_allianceRole == LogicAvatarAllianceRole.CO_LEADER;
		}

		public bool CanPlayCapital()
		{
			LogicGlobals globals = LogicDataTables.GetGlobals();

			return IsInAlliance() && i_allianceExpLevel >= globals.GetAllianceLevelCapitalUnlocks() &&
				   m_townHallLevel >= globals.GetMinTownHallLevelForCapital();
		}

		public bool HasNewbieProtection()
		{
			return m_townHallLevel <= LogicDataTables.GetGlobals().GetNewbieProtectionLevel();
		}

		public bool HasFinishedAgeCheck()
		{
			return LogicMissionData.IsAnyCompleted(this, 25);
		}

		public int GetMaxTroopDonationCount()
		{
			return IsInAlliance() && i_allianceExpLevel >= 1
				? LogicDataTables.GetAllianceLevel(i_allianceExpLevel).GetTroopDonationLimit()
				: LogicDataTables.GetGlobals().GetMaxTroopDonationCount();
		}

		public int GetMaxSpellDonationCount()
		{
			return IsInAlliance() && i_allianceExpLevel >= 1
				? LogicDataTables.GetAllianceLevel(i_allianceExpLevel).GetSpellDonationLimit()
				: LogicDataTables.GetGlobals().GetMaxSpellDonationCount();
		}

		/// <summary>The stars that fill the builder base star bonus in the player's league.</summary>
		public int GetBuilderBaseStarBonusLimit()
		{
			return LogicGamePlayUtil.GetLeagueVillage2(i_duelScore).GetStarBonusNumStars();
		}

		public override bool GetHasUnlockedStarBonus()
		{
			return LogicDataTables.GetGlobals().UseStarBonus() && GetLeagueTypeData().IsUseStarBonus() && m_allianceCastleLevel >= 0;
		}

		/// <summary>The price group of the player's country; 100 for an unknown one.</summary>
		public int GetStoreGroup()
		{
			LogicDataTable table = LogicDataTables.GetTable(LogicDataType.REGION);

			for (int i = 0; i < table.GetItemCount(); i++)
			{
				LogicRegionData data = (LogicRegionData)table.GetItemAt(i);

				if (data.GetCountryCode(true) == s_pricingCountry)
				{
					return data.GetStoreGroup();
				}
			}

			return 100;
		}

		public bool GetDeployStepEnable(LogicNpcData data)
		{
			return GetDeployStepDisable(data) == 0;
		}

		public void SetDeployStepEnable(LogicNpcData data, bool enabled)
		{
			SetDeployStepDisable(data, enabled ? 0 : 1);
			m_listener.CommodityCountChanged(4, data, enabled ? 0 : 1);
		}

		/// <summary>Forgets the result of a challenge or event map, so that it can be played again.</summary>
		public void ResetNpcTaskData(LogicNpcData data)
		{
			if (data.GetNpcType() == 1 || data.GetNpcType() == 4)
			{
				LogicDataSlot.SetCount(m_npcStars, data, 0);
				LogicDataSlot.SetCount(m_lootedNpcGold, data, 0);
				LogicDataSlot.SetCount(m_lootedNpcElixir, data, 0);
				LogicDataSlot.SetCount(m_lootedNpcDarkElixir, data, 0);

				for (int i = 0; i < 4; i++)
					m_listener.CommodityCountChanged(i, data, 0);
			}
		}

		public bool CanAttackNpc(LogicNpcData data)
		{
			switch (data.GetNpcType())
			{
				case 1:
					return data.GetVillageType() == 0 && LogicDataTables.GetGlobals().IsNpcChallengeTestEnabled();
				case 2:
					return data.GetTutorialUnlockTownHallLevel() <= m_townHallLevel + 1;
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
				LogicMissionData missionData = (LogicMissionData)missionTable.GetItemAt(i);

				if (missionData.GetMissionType() == 2 && missionData.GetAttackNpcData() == data && missionData.IsOpenForAvatar(this))
				{
					return true;
				}
			}

			return false;
		}

		public void StartMaxArmyTimer(int secs)
		{
			m_maxArmyTimer.Start(secs, 0);
		}

		public int GetMaxArmyRemainingSeconds()
		{
			return m_maxArmyTimer.GetSecondsRemaining();
		}

		public int GetMaxArmyRemainingPausedSeconds()
		{
			return m_maxArmyTimer.GetPausedSecondsRemaining();
		}

		public bool IsMaxArmyBoostPaused()
		{
			return m_maxArmyTimer.IsPaused();
		}

		public void PauseMaxArmyTimer()
		{
			if (m_maxArmyTimer.Pause())
			{
				SetMaxedOutArmy(false);
			}
		}

		public void ResumeMaxArmyTimer()
		{
			if (m_maxArmyTimer.Resume())
			{
				SetMaxedOutArmy(true);
			}
		}

		public void FastForwardMaxArmyTimerSeconds(int secs, int timestamp)
		{
			if (m_maxArmyTimer.FastForward(secs, timestamp) <= 0)
			{
				SetMaxedOutArmy(false);
			}
		}

		public override void MaxArmyTickSecond()
		{
			if (m_maxedOutArmy && m_maxArmyTimer.Tick() <= 0)
			{
				SetMaxedOutArmy(false);
			}
		}

		public void StartHeroPotionTimer(int secs)
		{
			m_heroPotionTimer.Start(secs, 0);
		}

		public int GetHeroPotionRemainingSeconds()
		{
			return m_heroPotionTimer.GetSecondsRemaining();
		}

		public int GetHeroPotionRemainingPausedSeconds()
		{
			return m_heroPotionTimer.GetPausedSecondsRemaining();
		}

		public bool IsHeroPotionBoostPaused()
		{
			return m_heroPotionTimer.IsPaused();
		}

		public void PauseHeroPotionTimer()
		{
			if (m_heroPotionTimer.Pause())
			{
				m_boosterHp = false;
			}
		}

		public void ResumeHeroPotionTimer()
		{
			if (m_heroPotionTimer.Resume())
			{
				m_boosterHp = true;
			}
		}

		public void FastForwardHeroPotionTimerSeconds(int secs, int timestamp)
		{
			if (m_heroPotionTimer.FastForward(secs, timestamp) <= 0)
			{
				m_boosterHp = false;
			}
		}

		public override void HeroPotionTickSecond()
		{
			if (m_boosterHp && m_heroPotionTimer.Tick() <= 0)
			{
				m_boosterHp = false;
			}
		}

		public void StartStarBonusMultiplierTimer(int secs)
		{
			m_starBonusMultiplierTimer.Start(secs, 0);
		}

		public int GetStarBonusMultiplierSeconds()
		{
			return m_starBonusMultiplierTimer.GetSecondsRemaining();
		}

		public void FastForwardStarBonusMultiplierTimerSeconds(int secs, int timestamp)
		{
			if (m_starBonusMultiplierTimer.FastForward(secs, timestamp) <= 0)
			{
				SetStarBonusMultiplier(0);
			}
		}

		public override void StarBonusMultiplierTickSecond()
		{
			if (m_starBonusMultiplier >= 1 && m_starBonusMultiplierTimer.Tick() <= 0)
			{
				SetStarBonusMultiplier(0);
			}
		}

		public void AddBanType(int id, int banType, long expirationTime)
		{
			m_banInformation.AddBanType(id, banType, expirationTime);
		}

		public void RevokeBan(int id)
		{
			m_banInformation.RevokeBan(id);
		}

		public bool IsChatMuted()
		{
			return m_banInformation.IsChatMuted(m_level.GetGameMode().GetCurrentTime());
		}

		public bool IsAllianceModificationDisabled()
		{
			return m_banInformation.IsAllianceModificationDisabled(m_level.GetGameMode().GetCurrentTime());
		}

		public bool IsNameChangeDisabled()
		{
			return m_banInformation.IsAllianceModificationDisabled(m_level.GetGameMode().GetCurrentTime());
		}

		/// <param name="timestamp">0 for the current time.</param>
		public int GetAntiSpamCooldownLeft(int variableId, int timestamp)
		{
			return GetVariableById(variableId) - (timestamp != 0 ? timestamp : m_level.GetGameMode().GetCurrentTime());
		}

		public bool IsPVPOnAntiSpamCooldown()
		{
			return GetVariableByName("BattleCooldownPVPTimestampSeconds") > m_level.GetGameMode().GetCurrentTime();
		}

		public bool IsBuilderBaseOnAntiSpamCooldown()
		{
			return GetVariableByName("BattleCooldownBBTimestampSeconds") > m_level.GetGameMode().GetCurrentTime();
		}

		/// <summary>2 season result, 1 promoted, -1 demoted, 100 first league, -100 league shuffle, 0 nothing to show.</summary>
		public int GetPendingLeagueNotification(LogicLevel level)
		{
			if (level.GetHomeOwnerAvatar() != this)
			{
				return 0;
			}

			int seasonId = m_avatarTournamentStats.LastId;

			if (seasonId >= 1 && level.GetLastSeasonSeen() < seasonId)
			{
				return 2;
			}

			int leagueType = LogicMath.Min(i_leagueType, LogicDataTables.GetTable(LogicDataType.LEAGUE).GetItemCount() - 1);
			int seenLeagueType = level.GetLastLeagueRank();

			if (leagueType == 0 && level.IsLastLeagueShuffle())
			{
				return -100;
			}

			if (seenLeagueType == 0 && leagueType > 1)
			{
				return 100;
			}

			return leagueType.CompareTo(seenLeagueType);
		}

		/// <summary>Adds free gems, which also count as gems. Reason 12 pays for medals and 16 for raid medals over the limit.</summary>
		public void AddFreeDiamonds(int count, int reason)
		{
			i_diamonds += count;
			i_freeDiamonds += count;
			m_listener.FreeDiamondsAdded(count, reason);
		}

		public void AddPaidDiamonds(int count)
		{
			i_diamonds += count;
		}

		public void AddCapitalResource(int count)
		{
			i_capitalResources += count;
			m_listener.Slot1112(count);
		}

		public void UseCapitalResource(int count)
		{
			i_capitalResources -= count;
			m_listener.Slot1112(-count);
		}

		public override void HandleOverflowMedals(int count)
		{
			int diamonds = LogicDataTables.GetGlobals().GetMedalsConvertedToGems(count);

			if (diamonds >= 1)
			{
				AddFreeDiamonds(diamonds, 12);
			}
		}

		public override void HandleOverflowCapitalReward(int count)
		{
			int diamonds = LogicDataTables.GetGlobals().GetCapitalRewardConvertedToGems(count);

			if (diamonds >= 1)
			{
				AddFreeDiamonds(diamonds, 16);
			}
		}

		/// <summary>Raises the capital reputation and pays the raid medals of every level that it fills.</summary>
		public void AddCapitalReputation(int count)
		{
			if (count < 1)
			{
				return;
			}

			int maxLevel = LogicCapitalReputationData.GetMaxReputationLevel();
			int reward = 0;

			i_capitalReputation += count;

			while (true)
			{
				LogicCapitalReputationData data = LogicDataTables.GetCapitalReputationLevel(i_capitalReputationLevel);

				if (i_capitalReputation < data.GetReputation())
				{
					break;
				}

				if (i_capitalReputationLevel == maxLevel)
				{
					i_capitalReputation = data.GetReputation();
					break;
				}

				reward += LogicMath.Max(data.GetRewardCurrency(), 0);
				i_capitalReputationLevel += 1;
			}

			if (reward != 0)
			{
				CommodityCountChangeHelper(0, LogicDataTables.GetCapitalRewardData(), reward);
			}
		}

		/// <summary>Pays the season bank out. The storages do not limit it.</summary>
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

				int bankedCount = GetResourceCount(bankedResources[i]);
				int count = GetResourceCount(resourceData) + bankedCount;

				CommodityCountChangeHelper(0, bankedResources[i], -bankedCount);
				SetResourceCap(bankedResources[i], 0);
				SetResourceCount(resourceData, count);
				m_listener.CommodityCountChanged(0, resourceData, count);
			}
		}

		public bool IsBuilderBaseStarBonusEnabled()
		{
			return !IsBuilderBaseStarBonusCooldownActive() && !m_level.GetMissionManager().IsTutorialV2Active();
		}

		public bool BuilderBaseStarBonusDisableCooldown()
		{
			if (!IsBuilderBaseStarBonusCooldownActive())
			{
				return false;
			}

			SetVariableByName("LootLimitCooldown", 0);
			SetVariableByName("LootLimitWinCount", 0);
			return true;
		}

		public bool DeliverBuilderBaseStarBonus(int goldCount, int elixirCount, int stars, int requiredStars)
		{
			if (!IsBuilderBaseStarBonusEnabled())
			{
				return false;
			}

			int totalStars = GetBuilderBaseStarBonusProgress() + stars;
			SetVariableByName("LootLimitWinCount", totalStars);
			m_level.GetGameListener().BuilderBaseStarsAcquired(stars);

			if (totalStars < requiredStars)
			{
				return false;
			}

			BuilderBaseStarBonusFilled(totalStars - requiredStars);

			if (goldCount < 1 && elixirCount < 1)
			{
				return false;
			}

			int previousGoldCount = GetResourceCount(LogicDataTables.GetGold2Data());
			int previousElixirCount = GetResourceCount(LogicDataTables.GetElixir2Data());

			if (goldCount >= 1)
			{
				AddResource(0, LogicDataTables.GetGold2Data(), goldCount, GetResourceCap(LogicDataTables.GetGold2Data()));
			}

			if (elixirCount >= 1)
			{
				AddResource(0, LogicDataTables.GetElixir2Data(), elixirCount, GetResourceCap(LogicDataTables.GetElixir2Data()));
			}

			m_level.GetGameListener().BuilderBaseStarBonusDelivered(goldCount, elixirCount,
																		 GetResourceCount(LogicDataTables.GetGold2Data()) - previousGoldCount,
																		 GetResourceCount(LogicDataTables.GetElixir2Data()) - previousElixirCount);
			return true;
		}

		/// <summary>The seconds since the friend list was last open.</summary>
		public int GetFriendsListLastOpenedTime()
		{
			return m_level.GetGameMode().GetStartTime() + m_level.GetLogicTime().GetTotalMS() / 1000 - GetVariableByName("FriendListLastOpened");
		}

		public void SetFriendListOpenedTime()
		{
			SetVariableByName("FriendListLastOpened", m_level.GetGameMode().GetStartTime() + m_level.GetLogicTime().GetTotalMS() / 1000);
		}

		public int GetMatchmakingType()
		{
			return i_matchmakingType;
		}

		public void SetMatchmakingType(int value)
		{
			i_matchmakingType = value;
		}

		public int GetBuilderBaseAttackCount()
		{
			return i_builderBaseAttackCount;
		}

		public void SetBuilderBaseAttackCount(int value)
		{
			i_builderBaseAttackCount = value;
		}

		public int GetBuilderBaseDefenseCount()
		{
			return i_builderBaseDefenseCount;
		}

		public void SetBuilderBaseDefenseCount(int value)
		{
			i_builderBaseDefenseCount = value;
		}

		public int GetNewWarLootGold()
		{
			return i_newWarLootGold;
		}

		public void SetNewWarLootGold(int value)
		{
			i_newWarLootGold = value;
		}

		public int GetNewWarLootElixir()
		{
			return i_newWarLootElixir;
		}

		public void SetNewWarLootElixir(int value)
		{
			i_newWarLootElixir = value;
		}

		public int GetNewWarLootDarkElixir()
		{
			return i_newWarLootDarkElixir;
		}

		public void SetNewWarLootDarkElixir(int value)
		{
			i_newWarLootDarkElixir = value;
		}

		public int GetNewWarLootCommonOre()
		{
			return i_newWarLootCommonOre;
		}

		public void SetNewWarLootCommonOre(int value)
		{
			i_newWarLootCommonOre = value;
		}

		public int GetNewWarLootRareOre()
		{
			return i_newWarLootRareOre;
		}

		public void SetNewWarLootRareOre(int value)
		{
			i_newWarLootRareOre = value;
		}

		public int GetNewWarLootEpicOre()
		{
			return i_newWarLootEpicOre;
		}

		public void SetNewWarLootEpicOre(int value)
		{
			i_newWarLootEpicOre = value;
		}

		public int GetNewArrangedWarType()
		{
			return i_newArrangedWarType;
		}

		public void SetNewArrangedWarType(int value)
		{
			i_newArrangedWarType = value;
		}

		public int GetEstimatedBirthDate()
		{
			return i_estimatedBirthDate;
		}

		public void SetEstimatedBirthDate(int value)
		{
			i_estimatedBirthDate = value;
		}

		public int GetAvailableInRecruitRecommenderEndTime()
		{
			return i_availableInRecruitRecommenderEndTime;
		}

		public void SetAvailableInRecruitRecommenderEndTime(int value)
		{
			i_availableInRecruitRecommenderEndTime = value;
		}

		public int GetOpenIdType()
		{
			return i_openIdType;
		}

		public void SetOpenIdType(int value)
		{
			i_openIdType = value;
		}

		public int GetTotalSpend()
		{
			return i_totalSpend;
		}

		public void SetTotalSpend(int value)
		{
			i_totalSpend = value;
		}

		public int GetTotalSpendScid()
		{
			return i_totalSpendScid;
		}

		public void SetTotalSpendScid(int value)
		{
			i_totalSpendScid = value;
		}

		public int GetAppStore()
		{
			return i_appStore;
		}

		public void SetAppStore(int value)
		{
			i_appStore = value;
		}

		public int GetCapitalReputation()
		{
			return i_capitalReputation;
		}

		public void SetCapitalReputation(int value)
		{
			i_capitalReputation = value;
		}

		public override int GetCapitalReputationLevel()
		{
			return i_capitalReputationLevel;
		}

		public void SetCapitalReputationLevel(int value)
		{
			i_capitalReputationLevel = value;
		}

		public int GetCapitalResources()
		{
			return i_capitalResources;
		}

		public void SetCapitalResources(int value)
		{
			i_capitalResources = value;
		}

		public int GetLockedEventId()
		{
			return i_lockedEventId;
		}

		public void SetLockedEventId(int value)
		{
			i_lockedEventId = value;
		}

		public bool GetRestricted()
		{
			return b_restricted;
		}

		public void SetRestricted(bool value)
		{
			b_restricted = value;
		}

		public bool GetAvailableForRecruitment()
		{
			return b_availableForRecruitment;
		}

		public void SetAvailableForRecruitment(bool value)
		{
			b_availableForRecruitment = value;
		}

		public bool GetLeased()
		{
			return b_leased;
		}

		public void SetLeased(bool value)
		{
			b_leased = value;
		}

		public bool GetIsEventBonusUnitsAdded()
		{
			return b_isEventBonusUnitsAdded;
		}

		public void SetIsEventBonusUnitsAdded(bool value)
		{
			b_isEventBonusUnitsAdded = value;
		}

		public string GetCreateCountry()
		{
			return s_createCountry;
		}

		public void SetCreateCountry(string value)
		{
			s_createCountry = value;
		}

		public string GetPricingCountry()
		{
			return s_pricingCountry;
		}

		public void SetPricingCountry(string value)
		{
			s_pricingCountry = value;
		}

		public string GetOpenId()
		{
			return s_openId;
		}

		public void SetOpenId(string value)
		{
			s_openId = value;
		}

		public LogicLong GetAccountId()
		{
			return m_accountId;
		}

		public void SetAccountId(LogicLong value)
		{
			m_accountId = value;
		}

		public LogicLong GetLockedAllianceId()
		{
			return m_lockedAllianceId;
		}

		public void SetLockedAllianceId(LogicLong value)
		{
			m_lockedAllianceId = value;
		}

		public int GetBestHvAttackDestructionPercentage()
		{
			return i_bestHvAttackDestructionPercentage;
		}

		public void SetBestHvAttackDestructionPercentage(int value)
		{
			i_bestHvAttackDestructionPercentage = value;
		}

		public long GetBestHvAttackTimestamp()
		{
			return m_bestHvAttackTimestamp;
		}

		public void SetBestHvAttackTimestamp(long value)
		{
			m_bestHvAttackTimestamp = value;
		}

		public LogicArrayList<LogicData> GetPlayerTags()
		{
			return m_playerTags;
		}

		public LogicAvatarTournamentStats GetAvatarTournamentStats()
		{
			return m_avatarTournamentStats;
		}

		public void SetAvatarTournamentStats(LogicAvatarTournamentStats value)
		{
			m_avatarTournamentStats = value;
		}

		public LogicAvatarTournamentStats GetAvatarDuelTournamentStats()
		{
			return m_avatarDuelTournamentStats;
		}

		public void SetAvatarDuelTournamentStats(LogicAvatarTournamentStats value)
		{
			m_avatarDuelTournamentStats = value;
		}

		public LogicAvatarPrivacyPreferences GetPrivacyPreferences()
		{
			return m_privacyPreferences;
		}

		public void SetPrivacyPreferences(LogicAvatarPrivacyPreferences value)
		{
			m_privacyPreferences = value;
		}

		public LogicAvatarPushNotificationSettings GetPushNotificationSettings()
		{
			return m_pushNotificationSettings;
		}

		public void SetPushNotificationSettings(LogicAvatarPushNotificationSettings value)
		{
			m_pushNotificationSettings = value;
		}

		public LogicBanInfoContainer GetBanInformation()
		{
			return m_banInformation;
		}

		public void SetBanInformation(LogicBanInfoContainer value)
		{
			m_banInformation = value;
		}

		public LogicBattlePassSeason GetReengagementChallengesSeason()
		{
			return m_reengagementChallengesSeason;
		}

		public void SetReengagementChallengesSeason(LogicBattlePassSeason value)
		{
			m_reengagementChallengesSeason = value;
		}

		/// <summary>The stars of the map of a challenge are its progress. The other tasks of the calendar share one variable.</summary>
		public int GetTaskEventProgress(LogicCalendarEvent calendarEvent)
		{
			return calendarEvent.GetCalendarEventType() == LogicCalendarEvent.EVENT_TYPE_TASK_NPC_CHALLENGE
				? GetNpcStars(((LogicCalendarEventTaskNpcChallenge)calendarEvent).GetEventSlot())
				: GetVariableById(28);
		}

		public void SetTaskEventProgress(LogicCalendarEvent calendarEvent, int count)
		{
			if (calendarEvent.GetCalendarEventType() != LogicCalendarEvent.EVENT_TYPE_TASK_NPC_CHALLENGE)
			{
				SetVariableById(28, count);
			}
		}

		public LogicTask GetAllianceGamesTask()
		{
			return m_allianceGamesTask;
		}

		public LogicTaskProgress GetAllianceGamesTaskProgress()
		{
			return m_allianceGamesTaskProgress;
		}

		public void SetAllianceGamesTaskProgress(LogicTaskProgress value)
		{
			m_allianceGamesTaskProgress = value;
		}

		public int GetAllianceUnitSiegeMachineVisitCapacity()
		{
			return i_allianceUnitSiegeMachineVisitCapacity;
		}

		public void SetAllianceUnitSiegeMachineVisitCapacity(int value)
		{
			i_allianceUnitSiegeMachineVisitCapacity = value;
		}

		/// <summary>Gives the player the troops that a running event adds to an attack, once.</summary>
		public void AddEventBonusUnits(LogicCalendar calendar)
		{
			// v17.360.13 LogicClientAvatar::addEventBonusUnits (0x100769A88)
			if (b_isEventBonusUnitsAdded)
			{
				return;
			}

			b_isEventBonusUnitsAdded = true;

			LogicArrayList<LogicCalendarBonusMultiplayerTroop> troops = new LogicArrayList<LogicCalendarBonusMultiplayerTroop>();
			calendar.GetBonusMultiplayerTroops(troops, GetTownHallLevel());

			for (int i = 0; i < troops.Size(); i++)
			{
				SetUnitCount(troops[i].GetData(), GetUnitCount(troops[i].GetData()) + troops[i].GetCount());
			}
		}

		public int GetRedPackageState()
		{
			return i_redPackageState;
		}

		public int GetNumberOfRedPackageBadges()
		{
			int count = 0;

			for (int i = 4; i < 17; i *= 2)
			{
				if ((i_redPackageState & i) != 0)
					count += 1;
			}

			return count;
		}

		public void SetRedPackageState(int state)
		{
			if (i_redPackageState != state)
			{
				i_redPackageState = state;
				m_listener.REDPackageStateChanged(state);
			}
		}

		public void ClearRedPackageQueryState()
		{
			i_redPackageState &= 252;
		}

		public void Decode(ByteStream stream)
		{
			// Matches v17.360.13 LogicClientAvatar::decode (0x10075b504) / encode (0x100759f94)
			m_avatarId = stream.ReadLong();
			m_currentHomeId = stream.ReadLong();

			if (stream.ReadBoolean())
			{
				m_allianceId = stream.ReadLong();
				s_allianceName = stream.ReadString(900000);
				i_allianceBadgeInfo = stream.ReadInt();
				m_allianceRole = (LogicAvatarAllianceRole)stream.ReadInt();
				i_allianceExpLevel = stream.ReadInt();
			}
			else
			{
				m_allianceId = null;
			}

			if (stream.ReadBoolean())
			{
				m_leagueInstanceId = stream.ReadLong();
			}
			else
			{
				m_leagueInstanceId = null;
			}

			i_prestigeScore = stream.ReadInt();
			i_duelPrestigeScore = stream.ReadInt();

			m_avatarTournamentStats.Decode(stream);
			m_avatarDuelTournamentStats.Decode(stream);

			i_duelWinCount = stream.ReadInt();
			i_duelLoseCount = stream.ReadInt();
			i_duelDrawCount = stream.ReadInt();
			i_builderBaseAttackCount = stream.ReadInt();
			i_builderBaseDefenseCount = stream.ReadInt();
			i_leagueType = stream.ReadInt();

			// 20 compact level/capacity bytes (+320..+408)
			m_allianceCastleLevel = (sbyte)stream.ReadByte();
			m_allianceCastleTotalCapacity = stream.ReadByte();
			m_allianceCastleUsedCapacity = stream.ReadByte();
			m_allianceCastleTotalSpellCapacity = stream.ReadByte();
			m_allianceCastleUsedSpellCapacity = stream.ReadByte();
			m_allianceCastleTotalSiegeMachineCapacity = stream.ReadByte();
			m_allianceCastleUsedSiegeMachineCapacity = stream.ReadByte();
			m_townHallLevel = stream.ReadByte();
			m_townHallLevelVillage2 = stream.ReadByte();
			m_laboratoryLevel = stream.ReadByte();
			m_laboratoryLevelVillage2 = stream.ReadByte();
			m_petShopLevel = (sbyte)stream.ReadByte();
			m_recoveryBuildingLevel = (sbyte)stream.ReadByte();
			m_barrackLevel = (sbyte)stream.ReadByte();
			m_darkBarrackLevel = (sbyte)stream.ReadByte();
			m_spellFactoryLevel = (sbyte)stream.ReadByte();
			m_darkSpellFactoryLevel = (sbyte)stream.ReadByte();
			m_workshopLevel = (sbyte)stream.ReadByte();
			m_blacksmithLevel = (sbyte)stream.ReadByte();
			m_heroTavernLevel = (sbyte)stream.ReadByte();

			s_name = stream.ReadString(900000);
			s_facebookId = stream.ReadString(900000);

			i_expLevel = stream.ReadInt();
			i_expPoints = stream.ReadInt();
			i_diamonds = stream.ReadInt();
			i_freeDiamonds = stream.ReadInt();
			i_attackRating = stream.ReadInt();
			i_attackKFactor = stream.ReadInt();
			i_score = stream.ReadInt();
			i_duelScore = stream.ReadInt();
			i_attackWinCount = stream.ReadInt();
			i_attackLoseCount = stream.ReadInt();
			i_defenseWinCount = stream.ReadInt();
			i_defenseLoseCount = stream.ReadInt();
			i_bestHvAttackStars = stream.ReadInt();
			i_bestHvAttackDestructionPercentage = stream.ReadInt();
			m_bestHvAttackTimestamp = stream.ReadLongLong();

			i_newWarLootGold = stream.ReadInt();
			i_newWarLootElixir = stream.ReadInt();
			i_newWarLootDarkElixir = stream.ReadInt();
			i_newWarLootCommonOre = stream.ReadInt();
			i_newWarLootRareOre = stream.ReadInt();
			i_newWarLootEpicOre = stream.ReadInt();
			i_newArrangedWarType = stream.ReadInt();

			i_matchmakingType = stream.ReadInt();

			if (stream.ReadBoolean())
				m_newWarLootDate = stream.ReadLong();
			else
				m_newWarLootDate = null;

			b_nameSetByUser = stream.ReadBoolean();
			b_allianceChatFilterEnabled = stream.ReadBoolean();
			b_restricted = stream.ReadBoolean();
			i_nameChangeState = stream.ReadInt();
			i_cumulativePurchasedDiamonds = stream.ReadInt();
			i_redPackageState = stream.ReadInt();
			i_personalWarPreference = stream.ReadInt();
			i_currentAttackCountSinceShield = stream.ReadInt();
			i_currentDefenseCountSinceShield = stream.ReadInt();

			if (stream.ReadBoolean())
			{
				i_challengeState = stream.ReadInt();
				m_challengeId = stream.ReadLong();
			}
			else
			{
				m_challengeId = null;
			}

			m_allianceGamesTask = null;
			m_allianceGamesTaskProgress = null;

			if (stream.ReadBoolean())
			{
				m_allianceGamesTask = new LogicTask();
				m_allianceGamesTask.Decode(stream);
				m_allianceGamesTaskProgress = new LogicTaskProgress();
				m_allianceGamesTaskProgress.Decode(stream);
			}

			ClearDataSlotArray(m_resourceCap);
			ClearDataSlotArray(m_resourceCount);
			ClearDataSlotArray(m_combatItemCount[LogicCombatItemData.COMBAT_ITEM_TYPE_CHARACTER]);
			ClearDataSlotArray(m_combatItemCount[LogicCombatItemData.COMBAT_ITEM_TYPE_SPELL]);
			ClearDataSlotArray(m_combatItemUpgrade[LogicCombatItemData.COMBAT_ITEM_TYPE_CHARACTER]);
			ClearDataSlotArray(m_combatItemUpgrade[LogicCombatItemData.COMBAT_ITEM_TYPE_SPELL]);
			ClearDataSlotArray(m_combatItemUpgrade[LogicCombatItemData.COMBAT_ITEM_TYPE_HERO]);
			ClearDataSlotArray(m_heroRegenTime);
			ClearDataSlotArray(m_heroState);
			ClearUnitSlotArray(m_allianceUnitCount);
			ClearDataSlotArray(m_achievementProgress);
			ClearDataSlotArray(m_npcStars);
			ClearDataSlotArray(m_lootedNpcGold);
			ClearDataSlotArray(m_lootedNpcElixir);
			ClearDataSlotArray(m_heroMode);
			m_variables.Clear();
			ClearDataSlotArray(m_previousArmy);
			ClearDataSlotArray(m_friendlyArmy);
			ClearDataSlotArray(m_capitalFriendlyArmy);
			ClearDataSlotArray(m_unitCounterForEvent);
			ClearDataSlotArray(m_unitCountVillage2);
			ClearDataSlotArray(m_unitCountNewVillage2);
			ClearDataSlotArray(m_freeUnitCount);

			m_achievementRewardClaimed.Clear();

			foreach (LogicArrayList<LogicDataSlot> slots in new[]
					 {
						 m_resourceCap,
						 m_resourceCount,
						 m_combatItemCount[LogicCombatItemData.COMBAT_ITEM_TYPE_CHARACTER],
						 m_combatItemUpgrade[LogicCombatItemData.COMBAT_ITEM_TYPE_CHARACTER],
						 m_combatItemCount[LogicCombatItemData.COMBAT_ITEM_TYPE_SPELL],
						 m_combatItemUpgrade[LogicCombatItemData.COMBAT_ITEM_TYPE_SPELL],
						 m_combatItemUpgrade[LogicCombatItemData.COMBAT_ITEM_TYPE_HERO]
					 })
			{
				for (int count = stream.ReadInt(); count > 0; count--)
				{
					LogicDataSlot slot = new LogicDataSlot(null, 0);
					slot.Decode(stream);

					if (slot.GetData() != null)
					{
						slots.Add(slot);
					}
				}
			}

			m_combatItemCount[LogicCombatItemData.COMBAT_ITEM_TYPE_SIEGE_MACHINE].Clear();
			for (int count = stream.ReadInt(); count > 0; count--)
			{
				LogicDataSlot entry = new LogicDataSlot(null, 0);
				entry.Decode(stream);
				m_combatItemCount[LogicCombatItemData.COMBAT_ITEM_TYPE_SIEGE_MACHINE].Add(entry);
			}
			m_combatItemUpgrade[LogicCombatItemData.COMBAT_ITEM_TYPE_SIEGE_MACHINE].Clear();
			for (int count = stream.ReadInt(); count > 0; count--)
			{
				LogicDataSlot entry = new LogicDataSlot(null, 0);
				entry.Decode(stream);
				m_combatItemUpgrade[LogicCombatItemData.COMBAT_ITEM_TYPE_SIEGE_MACHINE].Add(entry);
			}
			m_combatItemUpgrade[LogicCombatItemData.COMBAT_ITEM_TYPE_PET].Clear();
			for (int count = stream.ReadInt(); count > 0; count--)
			{
				LogicDataSlot entry = new LogicDataSlot(null, 0);
				entry.Decode(stream);
				m_combatItemUpgrade[LogicCombatItemData.COMBAT_ITEM_TYPE_PET].Add(entry);
			}

			// 3 static LogicDataSlot list arrays (+8, +16, +24): VInt count + LogicDataSlot
			LogicDataSlot.Decode(stream, m_heroRegenTime);
			m_heroRegenTimeSecondary.Clear();
			for (int count = stream.ReadVInt(); count > 0; count--)
			{
				LogicDataSlot entry = new LogicDataSlot(null, 0);
				entry.Decode(stream);
				m_heroRegenTimeSecondary.Add(entry);
			}
			LogicDataSlot.Decode(stream, m_heroState);

			// Alliance units (+424)
			int allianceUnitSize = stream.ReadInt();
			for (int i = 0; i < allianceUnitSize; i++)
			{
				LogicUnitSlot slot = new LogicUnitSlot(null, 0, 0);
				slot.Decode(stream);
				if (slot.GetData() != null)
					m_allianceUnitCount.Add(slot);
				else
					slot.Destruct();
			}

			m_completedMissions.Decode(stream);
			m_completedCapitalMissions.Decode(stream);

			// Claimed achievements (+176)
			int achClaimedSize = stream.ReadInt();
			for (int i = 0; i < achClaimedSize; i++)
			{
				LogicAchievementData data = (LogicAchievementData)ByteStreamHelper.ReadDataReference(stream, LogicDataType.ACHIEVEMENT);
				if (data != null)
					m_achievementRewardClaimed.Add(data);
			}

			foreach (LogicArrayList<LogicDataSlot> slots in new[]
					 {
						 m_achievementProgress,
						 m_npcStars,
						 m_lootedNpcGold,
						 m_lootedNpcElixir
					 })
			{
				for (int count = stream.ReadInt(); count > 0; count--)
				{
					LogicDataSlot slot = new LogicDataSlot(null, 0);
					slot.Decode(stream);

					if (slot.GetData() != null)
					{
						slots.Add(slot);
					}
				}
			}

			m_lootedNpcDarkElixir.Clear();
			for (int count = stream.ReadInt(); count > 0; count--)
			{
				LogicDataSlot entry = new LogicDataSlot(null, 0);
				entry.Decode(stream);
				m_lootedNpcDarkElixir.Add(entry);
			}
			m_deployStepDisable.Clear();
			for (int count = stream.ReadInt(); count > 0; count--)
			{
				LogicDataSlot entry = new LogicDataSlot(null, 0);
				entry.Decode(stream);
				m_deployStepDisable.Add(entry);
			}

			i_allianceUnitTroopVisitCapacity = stream.ReadInt();      // +816
			i_allianceUnitSpellVisitCapacity = stream.ReadInt(); // +820
			i_allianceUnitSiegeMachineVisitCapacity = stream.ReadInt();

			m_previousHeroMode.Clear();
			for (int count = stream.ReadInt(); count > 0; count--)
			{
				LogicDataSlot entry = new LogicDataSlot(null, 0);
				entry.Decode(stream);
				m_previousHeroMode.Add(entry);
			}
			foreach (LogicArrayList<LogicDataSlot> slots in new[]
					 {
						 m_heroMode
					 })
			{
				for (int count = stream.ReadInt(); count > 0; count--)
				{
					LogicDataSlot slot = new LogicDataSlot(null, 0);
					slot.Decode(stream);

					if (slot.GetData() != null)
					{
						slots.Add(slot);
					}
				}
			}

			m_selectedBuilderBaseHero = (LogicHeroData)ByteStreamHelper.ReadDataReference(stream, LogicDataType.HERO);

			int variableCount = stream.ReadInt();
			for (int i = 0; i < variableCount; i++)
				m_variables.Add(stream.ReadInt());

			foreach (LogicArrayList<LogicDataSlot> slots in new[]
					 {
						 m_previousArmy,
						 m_friendlyArmy,
						 m_capitalFriendlyArmy,
						 m_unitCounterForEvent
					 })
			{
				for (int count = stream.ReadInt(); count > 0; count--)
				{
					LogicDataSlot slot = new LogicDataSlot(null, 0);
					slot.Decode(stream);

					if (slot.GetData() != null)
					{
						slots.Add(slot);
					}
				}
			}

			m_freeUnitCount.Clear();
			for (int count = stream.ReadInt(); count > 0; count--)
			{
				LogicDataSlot entry = new LogicDataSlot(null, 0);
				entry.Decode(stream);
				m_freeUnitCount.Add(entry);
			}
			m_boosterCount.Clear();
			for (int count = stream.ReadInt(); count > 0; count--)
			{
				LogicDataSlot entry = new LogicDataSlot(null, 0);
				entry.Decode(stream);
				m_boosterCount.Add(entry);
			}
			m_selectedSkin.Clear();
			for (int count = stream.ReadInt(); count > 0; count--)
			{
				LogicDataSlot entry = new LogicDataSlot(null, 0);
				entry.Decode(stream);
				m_selectedSkin.Add(entry);
			}

			m_selectedPet.Clear();
			for (int count = stream.ReadInt(); count > 0; count--)
			{
				LogicDataPair entry = new LogicDataPair();
				entry.Decode(stream);
				m_selectedPet.Add(entry);
			}
			m_upgradingPet = ByteStreamHelper.ReadDataReference(stream, LogicDataType.PET);
			b_availableForRecruitment = stream.ReadBoolean();
			m_playerTags.Clear();
			for (int count = stream.ReadInt(); count > 0; count--)
			{
				LogicData entry = ByteStreamHelper.ReadDataReference(stream, LogicDataType.PLAYER_TAG);
				if (entry != null)
					m_playerTags.Add(entry);
			}

			RefreshBattleAllianceUnits();
			i_estimatedBirthDate = stream.ReadInt();
			s_createCountry = stream.ReadString(900000);
			s_pricingCountry = stream.ReadStringReference(900000);
			i_availableInRecruitRecommenderEndTime = stream.ReadInt();
			m_privacyPreferences.Decode(stream);
			m_accountId = stream.ReadLong();
			s_openId = stream.ReadString(900000);
			i_openIdType = stream.ReadVInt();
			i_totalSpend = stream.ReadVInt();
			i_totalSpendScid = stream.ReadVInt();
			i_appStore = stream.ReadVInt();
			i_capitalReputation = stream.ReadVInt();
			i_capitalReputationLevel = stream.ReadVInt();
			i_capitalResources = stream.ReadVInt();

			m_ownedBuildingParts.Clear();
			for (int count = stream.ReadVInt(); count > 0; count--)
			{
				LogicData entry = ByteStreamHelper.ReadDataReference(stream, LogicDataType.BUILDING_PART);
				if (entry != null)
					m_ownedBuildingParts.Add(entry);
			}
			m_builderBaseUnitSlots.Clear();
			for (int count = stream.ReadVInt(); count > 0; count--)
			{
				LogicBuilderBaseUnitSlot entry = new LogicBuilderBaseUnitSlot();
				entry.Decode(stream);
				m_builderBaseUnitSlots.Add(entry);
			}
			m_builderBaseChangedUnitSlots.Clear();
			for (int count = stream.ReadVInt(); count > 0; count--)
			{
				LogicDataPair entry = new LogicDataPair();
				entry.Decode(stream);
				m_builderBaseChangedUnitSlots.Add(entry);
			}
			m_reengagementChallengesSeason = stream.ReadBoolean() ? new LogicBattlePassSeason() : null;
			m_reengagementChallengesSeason?.Decode(stream);
			m_banInformation.Decode(stream);

			m_characterItemClaimed.Clear();
			for (int count = stream.ReadVInt(); count > 0; count--)
			{
				LogicData entry = ByteStreamHelper.ReadDataReference(stream, LogicDataType.CHARACTER_ITEM);
				if (entry != null)
					m_characterItemClaimed.Add(entry);
			}
			m_characterItemUpgrade.Clear();
			for (int count = stream.ReadVInt(); count > 0; count--)
			{
				LogicDataSlot entry = new LogicDataSlot(null, 0);
				entry.Decode(stream);
				m_characterItemUpgrade.Add(entry);
			}
			m_characterItemEquippedCharacter.Clear();
			for (int count = stream.ReadVInt(); count > 0; count--)
			{
				LogicDataPair entry = new LogicDataPair();
				entry.Decode(stream);
				m_characterItemEquippedCharacter.Add(entry);
			}
			m_characterItemEquippedSlot.Clear();
			for (int count = stream.ReadVInt(); count > 0; count--)
			{
				LogicDataSlot entry = new LogicDataSlot(null, 0);
				entry.Decode(stream);
				m_characterItemEquippedSlot.Add(entry);
			}
			m_characterItemInteractionState.Clear();
			for (int count = stream.ReadVInt(); count > 0; count--)
			{
				LogicDataSlot entry = new LogicDataSlot(null, 0);
				entry.Decode(stream);
				m_characterItemInteractionState.Add(entry);
			}

			b_leased = stream.ReadBoolean();
			b_isEventBonusUnitsAdded = stream.ReadBoolean();
			m_pushNotificationSettings.Decode(stream);
			m_consumableMaxOutTroops = stream.ReadBoolean();
			m_consumableMaxOutSpells = stream.ReadBoolean();
			m_consumableMaxOutHeroes = stream.ReadBoolean();
			m_consumableMaxOutPets = stream.ReadBoolean();
			m_consumableMaxOutEquipment = stream.ReadBoolean();
			m_allowDirectHeroControlWhenAttacked = stream.ReadBoolean();

			m_homeVillageHeroLineUp.Clear();
			for (int count = stream.ReadVInt(); count > 0; count--)
			{
				LogicData entry = ByteStreamHelper.ReadDataReference(stream, LogicDataType.HERO);
				if (entry != null)
					m_homeVillageHeroLineUp.Add(entry);
			}
			m_numHeroSlots = stream.ReadVInt();
			m_friendlyAllianceUnitCount.Clear();
			for (int count = stream.ReadVInt(); count > 0; count--)
			{
				LogicUnitSlot entry = new LogicUnitSlot(null, 0, 0);
				entry.Decode(stream);
				m_friendlyAllianceUnitCount.Add(entry);
			}
			i_lockedEventId = stream.ReadVInt();
			m_lockedAllianceId = stream.ReadBoolean() ? stream.ReadLong() : null;
		}

		public void Encode(ChecksumEncoder encoder)
		{
			// Matches v17.360.13 LogicClientAvatar::encode (0x100759f94)
			LogicLong id = m_avatarId ?? new LogicLong(0, 0);
			LogicLong homeId = m_currentHomeId ?? id;

			encoder.WriteLong(id);
			encoder.WriteLong(homeId);

			if (m_allianceId != null)
			{
				encoder.WriteBoolean(true);
				encoder.WriteLong(m_allianceId);
				encoder.WriteString(s_allianceName);
				encoder.WriteInt(i_allianceBadgeInfo);
				encoder.WriteInt((int)m_allianceRole);
				encoder.WriteInt(i_allianceExpLevel);
			}
			else
			{
				encoder.WriteBoolean(false);
			}

			if (m_leagueInstanceId != null)
			{
				encoder.WriteBoolean(true);
				encoder.WriteLong(m_leagueInstanceId);
			}
			else
			{
				encoder.WriteBoolean(false);
			}

			encoder.WriteInt(i_prestigeScore);
			encoder.WriteInt(i_duelPrestigeScore);

			m_avatarTournamentStats.Encode(encoder);
			m_avatarDuelTournamentStats.Encode(encoder);

			encoder.WriteInt(i_duelWinCount);
			encoder.WriteInt(i_duelLoseCount);
			encoder.WriteInt(i_duelDrawCount);
			encoder.WriteInt(i_builderBaseAttackCount);
			encoder.WriteInt(i_builderBaseDefenseCount);
			encoder.WriteInt(i_leagueType);

			// 20 compact level/capacity bytes (+320..+408)
			encoder.WriteByte((byte)m_allianceCastleLevel);
			encoder.WriteByte((byte)m_allianceCastleTotalCapacity);
			encoder.WriteByte((byte)m_allianceCastleUsedCapacity);
			encoder.WriteByte((byte)m_allianceCastleTotalSpellCapacity);
			encoder.WriteByte((byte)m_allianceCastleUsedSpellCapacity);
			encoder.WriteByte((byte)m_allianceCastleTotalSiegeMachineCapacity);
			encoder.WriteByte((byte)m_allianceCastleUsedSiegeMachineCapacity);
			encoder.WriteByte((byte)m_townHallLevel);
			encoder.WriteByte((byte)m_townHallLevelVillage2);
			encoder.WriteByte((byte)m_laboratoryLevel);
			encoder.WriteByte((byte)m_laboratoryLevelVillage2);
			encoder.WriteByte((byte)m_petShopLevel);
			encoder.WriteByte((byte)m_recoveryBuildingLevel);
			encoder.WriteByte((byte)m_barrackLevel);
			encoder.WriteByte((byte)m_darkBarrackLevel);
			encoder.WriteByte((byte)m_spellFactoryLevel);
			encoder.WriteByte((byte)m_darkSpellFactoryLevel);
			encoder.WriteByte((byte)m_workshopLevel);
			encoder.WriteByte((byte)m_blacksmithLevel);
			encoder.WriteByte((byte)m_heroTavernLevel);

			encoder.WriteString(s_name ?? string.Empty);
			encoder.WriteString(null); // Reserved legacy Facebook ID slot in the v17 writer.

			encoder.WriteInt(i_expLevel);
			encoder.WriteInt(i_expPoints);
			encoder.WriteInt(i_diamonds);
			encoder.WriteInt(i_freeDiamonds);
			encoder.WriteInt(i_attackRating);
			encoder.WriteInt(i_attackKFactor);
			encoder.WriteInt(i_score);
			encoder.WriteInt(i_duelScore);
			encoder.WriteInt(i_attackWinCount);
			encoder.WriteInt(i_attackLoseCount);
			encoder.WriteInt(i_defenseWinCount);
			encoder.WriteInt(i_defenseLoseCount);
			encoder.WriteInt(i_bestHvAttackStars);
			encoder.WriteInt(i_bestHvAttackDestructionPercentage);
			encoder.WriteLongLong(m_bestHvAttackTimestamp);

			encoder.WriteInt(i_newWarLootGold);
			encoder.WriteInt(i_newWarLootElixir);
			encoder.WriteInt(i_newWarLootDarkElixir);
			encoder.WriteInt(i_newWarLootCommonOre);
			encoder.WriteInt(i_newWarLootRareOre);
			encoder.WriteInt(i_newWarLootEpicOre);
			encoder.WriteInt(i_newArrangedWarType);

			encoder.WriteInt(i_matchmakingType); // +912

			if (m_newWarLootDate != null)
			{
				encoder.WriteBoolean(true);
				encoder.WriteLong(m_newWarLootDate);
			}
			else
			{
				encoder.WriteBoolean(false);
			}

			encoder.WriteBoolean(b_nameSetByUser);
			encoder.WriteBoolean(b_allianceChatFilterEnabled);
			encoder.WriteBoolean(b_restricted);
			encoder.WriteInt(i_nameChangeState);
			encoder.WriteInt(i_cumulativePurchasedDiamonds);
			encoder.WriteInt(i_redPackageState);
			encoder.WriteInt(i_personalWarPreference);
			encoder.WriteInt(i_currentAttackCountSinceShield);
			encoder.WriteInt(i_currentDefenseCountSinceShield);

			if (m_challengeId != null)
			{
				encoder.WriteBoolean(true);
				encoder.WriteInt(i_challengeState);
				encoder.WriteLong(m_challengeId);
			}
			else
			{
				encoder.WriteBoolean(false);
			}

			encoder.WriteBoolean(m_allianceGamesTask != null);

			if (m_allianceGamesTask != null)
			{
				m_allianceGamesTask.Encode(encoder);
				m_allianceGamesTaskProgress.Encode(encoder);
			}

			foreach (LogicArrayList<LogicDataSlot> slots in new[]
					 {
						 m_resourceCap,
						 m_resourceCount,
						 m_combatItemCount[LogicCombatItemData.COMBAT_ITEM_TYPE_CHARACTER],
						 m_combatItemUpgrade[LogicCombatItemData.COMBAT_ITEM_TYPE_CHARACTER],
						 m_combatItemCount[LogicCombatItemData.COMBAT_ITEM_TYPE_SPELL],
						 m_combatItemUpgrade[LogicCombatItemData.COMBAT_ITEM_TYPE_SPELL],
						 m_combatItemUpgrade[LogicCombatItemData.COMBAT_ITEM_TYPE_HERO],
						 m_combatItemCount[LogicCombatItemData.COMBAT_ITEM_TYPE_SIEGE_MACHINE],
						 m_combatItemUpgrade[LogicCombatItemData.COMBAT_ITEM_TYPE_SIEGE_MACHINE],
						 m_combatItemUpgrade[LogicCombatItemData.COMBAT_ITEM_TYPE_PET]
					 })
			{
				encoder.WriteInt(slots.Size());

				for (int i = 0; i < slots.Size(); i++)
				{
					slots[i].Encode(encoder);
				}
			}

			// 3 static LogicDataSlot lists (+8, +16, +24): VInt count + LogicDataSlot
			LogicDataSlot.Encode(m_heroRegenTime, encoder);
			LogicDataSlot.Encode(m_heroRegenTimeSecondary, encoder);
			LogicDataSlot.Encode(m_heroState, encoder);

			// Alliance units (+424)
			int allianceCount = m_allianceUnitCount != null ? m_allianceUnitCount.Size() : 0;
			encoder.WriteInt(allianceCount);
			for (int i = 0; i < allianceCount; i++)
				m_allianceUnitCount[i].Encode(encoder);

			m_completedMissions.Encode(encoder);
			m_completedCapitalMissions.Encode(encoder);

			// Claimed achievements (+176)
			int achClaimedCount = m_achievementRewardClaimed != null ? m_achievementRewardClaimed.Size() : 0;
			encoder.WriteInt(achClaimedCount);
			for (int i = 0; i < achClaimedCount; i++)
				ByteStreamHelper.WriteDataReference(encoder, m_achievementRewardClaimed[i]);

			foreach (LogicArrayList<LogicDataSlot> slots in new[]
					 {
						 m_achievementProgress,
						 m_npcStars,
						 m_lootedNpcGold,
						 m_lootedNpcElixir,
						 m_lootedNpcDarkElixir,
						 m_deployStepDisable
					 })
			{
				encoder.WriteInt(slots.Size());

				for (int i = 0; i < slots.Size(); i++)
				{
					slots[i].Encode(encoder);
				}
			}

			encoder.WriteInt(i_allianceUnitTroopVisitCapacity);      // +816
			encoder.WriteInt(i_allianceUnitSpellVisitCapacity); // +820
			encoder.WriteInt(i_allianceUnitSiegeMachineVisitCapacity);

			foreach (LogicArrayList<LogicDataSlot> slots in new[]
					 {
						 m_previousHeroMode,
						 m_heroMode
					 })
			{
				encoder.WriteInt(slots.Size());

				for (int i = 0; i < slots.Size(); i++)
				{
					slots[i].Encode(encoder);
				}
			}

			ByteStreamHelper.WriteDataReference(encoder, m_selectedBuilderBaseHero);

			encoder.WriteInt(m_variables.Size());
			for (int i = 0; i < m_variables.Size(); i++)
				encoder.WriteInt(m_variables[i]);

			foreach (LogicArrayList<LogicDataSlot> slots in new[]
					 {
						 m_previousArmy,
						 m_friendlyArmy,
						 m_capitalFriendlyArmy,
						 m_unitCounterForEvent,
						 m_freeUnitCount,
						 m_boosterCount,
						 m_selectedSkin
					 })
			{
				encoder.WriteInt(slots.Size());

				for (int i = 0; i < slots.Size(); i++)
				{
					slots[i].Encode(encoder);
				}
			}

			encoder.WriteInt(m_selectedPet.Size());
			for (int i = 0; i < m_selectedPet.Size(); i++)
				m_selectedPet[i].Encode(encoder);
			ByteStreamHelper.WriteDataReference(encoder, m_upgradingPet);
			encoder.WriteBoolean(b_availableForRecruitment);
			encoder.WriteInt(m_playerTags.Size());
			for (int i = 0; i < m_playerTags.Size(); i++)
				ByteStreamHelper.WriteDataReference(encoder, m_playerTags[i]);

			encoder.WriteInt(i_estimatedBirthDate);
			encoder.WriteString(s_createCountry);
			encoder.WriteStringReference(s_pricingCountry ?? string.Empty);
			encoder.WriteInt(i_availableInRecruitRecommenderEndTime);
			m_privacyPreferences.Encode(encoder);
			encoder.WriteLong(m_accountId ?? new LogicLong());
			encoder.WriteString(s_openId);
			encoder.WriteVInt(i_openIdType);
			encoder.WriteVInt(i_totalSpend);
			encoder.WriteVInt(i_totalSpendScid);
			encoder.WriteVInt(i_appStore);
			encoder.WriteVInt(i_capitalReputation);
			encoder.WriteVInt(i_capitalReputationLevel);
			encoder.WriteVInt(i_capitalResources);

			encoder.WriteVInt(m_ownedBuildingParts.Size());
			for (int i = 0; i < m_ownedBuildingParts.Size(); i++)
				ByteStreamHelper.WriteDataReference(encoder, m_ownedBuildingParts[i]);
			encoder.WriteVInt(m_builderBaseUnitSlots.Size());
			for (int i = 0; i < m_builderBaseUnitSlots.Size(); i++)
				m_builderBaseUnitSlots[i].Encode(encoder);
			encoder.WriteVInt(m_builderBaseChangedUnitSlots.Size());
			for (int i = 0; i < m_builderBaseChangedUnitSlots.Size(); i++)
				m_builderBaseChangedUnitSlots[i].Encode(encoder);
			encoder.WriteBoolean(m_reengagementChallengesSeason != null);
			m_reengagementChallengesSeason?.Encode(encoder);
			m_banInformation.Encode(encoder);

			encoder.WriteVInt(m_characterItemClaimed.Size());
			for (int i = 0; i < m_characterItemClaimed.Size(); i++)
				ByteStreamHelper.WriteDataReference(encoder, m_characterItemClaimed[i]);
			encoder.WriteVInt(m_characterItemUpgrade.Size());
			for (int i = 0; i < m_characterItemUpgrade.Size(); i++)
				m_characterItemUpgrade[i].Encode(encoder);
			encoder.WriteVInt(m_characterItemEquippedCharacter.Size());
			for (int i = 0; i < m_characterItemEquippedCharacter.Size(); i++)
				m_characterItemEquippedCharacter[i].Encode(encoder);
			encoder.WriteVInt(m_characterItemEquippedSlot.Size());
			for (int i = 0; i < m_characterItemEquippedSlot.Size(); i++)
				m_characterItemEquippedSlot[i].Encode(encoder);
			encoder.WriteVInt(m_characterItemInteractionState.Size());
			for (int i = 0; i < m_characterItemInteractionState.Size(); i++)
				m_characterItemInteractionState[i].Encode(encoder);

			encoder.WriteBoolean(b_leased);
			encoder.WriteBoolean(b_isEventBonusUnitsAdded);
			m_pushNotificationSettings.Encode(encoder);
			encoder.WriteBoolean(m_consumableMaxOutTroops);
			encoder.WriteBoolean(m_consumableMaxOutSpells);
			encoder.WriteBoolean(m_consumableMaxOutHeroes);
			encoder.WriteBoolean(m_consumableMaxOutPets);
			encoder.WriteBoolean(m_consumableMaxOutEquipment);
			encoder.WriteBoolean(m_allowDirectHeroControlWhenAttacked);

			encoder.WriteVInt(m_homeVillageHeroLineUp.Size());
			for (int i = 0; i < m_homeVillageHeroLineUp.Size(); i++)
				ByteStreamHelper.WriteDataReference(encoder, m_homeVillageHeroLineUp[i]);
			encoder.WriteVInt(m_numHeroSlots);
			encoder.WriteVInt(m_friendlyAllianceUnitCount.Size());
			for (int i = 0; i < m_friendlyAllianceUnitCount.Size(); i++)
				m_friendlyAllianceUnitCount[i].Encode(encoder);
			encoder.WriteVInt(i_lockedEventId);
			encoder.WriteBoolean(m_lockedAllianceId != null);
			if (m_lockedAllianceId != null)
				encoder.WriteLong(m_lockedAllianceId);
		}

		public override LogicJSONObject CreateJson()
		{
			LogicJSONObject jsonObject = base.CreateJson();

			LogicJSONHelper.SetInt(jsonObject, "m_leagueType", i_leagueType);
			LogicJSONHelper.SetInt(jsonObject, "m_prestigeScore", i_prestigeScore);
			LogicJSONHelper.SetInt(jsonObject, "m_duelScore", i_duelScore);
			LogicJSONHelper.SetInt(jsonObject, "m_duelPrestigeScore", i_duelPrestigeScore);
			LogicJSONHelper.SetInt(jsonObject, "m_expLevel", i_expLevel);
			LogicJSONHelper.SetInt(jsonObject, "m_expPoints", i_expPoints);
			LogicJSONHelper.SetInt(jsonObject, "m_capitalReputation", i_capitalReputation);
			LogicJSONHelper.SetInt(jsonObject, "m_capitalReputationLevel", i_capitalReputationLevel);
			LogicJSONHelper.SetInt(jsonObject, "m_diamonds", i_diamonds);
			LogicJSONHelper.SetInt(jsonObject, "m_freeDiamonds", i_freeDiamonds);
			LogicJSONHelper.SetInt(jsonObject, "m_capitalResources", i_capitalResources);
			LogicJSONHelper.SetInt(jsonObject, "m_attackRating", i_attackRating);
			LogicJSONHelper.SetInt(jsonObject, "m_attackKFactor", i_attackKFactor);
			LogicJSONHelper.SetInt(jsonObject, "m_score", i_score);
			LogicJSONHelper.SetInt(jsonObject, "m_attackWinCount", i_attackWinCount);
			LogicJSONHelper.SetInt(jsonObject, "m_attackLoseCount", i_attackLoseCount);
			LogicJSONHelper.SetInt(jsonObject, "m_defenseWinCount", i_defenseWinCount);
			LogicJSONHelper.SetInt(jsonObject, "m_defenseLoseCount", i_defenseLoseCount);
			LogicJSONHelper.SetInt(jsonObject, "m_bestHvAttackStars", i_bestHvAttackStars);
			LogicJSONHelper.SetInt(jsonObject, "m_bestHvAttackDestructionPercentage", i_bestHvAttackDestructionPercentage);
			LogicJSONHelper.SetInt(jsonObject, "m_lockedEventId", i_lockedEventId);
			LogicJSONHelper.SetInt(jsonObject, "m_duelWinCount", i_duelWinCount);
			LogicJSONHelper.SetInt(jsonObject, "m_duelLoseCount", i_duelLoseCount);
			LogicJSONHelper.SetInt(jsonObject, "m_duelDrawCount", i_duelDrawCount);
			LogicJSONHelper.SetInt(jsonObject, "m_builderBaseAttackCount", i_builderBaseAttackCount);
			LogicJSONHelper.SetInt(jsonObject, "m_builderBaseDefenseCount", i_builderBaseDefenseCount);
			LogicJSONHelper.SetInt(jsonObject, "m_newWarLootGold", i_newWarLootGold);
			LogicJSONHelper.SetInt(jsonObject, "m_newWarLootElixir", i_newWarLootElixir);
			LogicJSONHelper.SetInt(jsonObject, "m_newWarLootDarkElixir", i_newWarLootDarkElixir);
			LogicJSONHelper.SetInt(jsonObject, "m_newWarLootCommonOre", i_newWarLootCommonOre);
			LogicJSONHelper.SetInt(jsonObject, "m_newWarLootRareOre", i_newWarLootRareOre);
			LogicJSONHelper.SetInt(jsonObject, "m_newWarLootEpicOre", i_newWarLootEpicOre);
			LogicJSONHelper.SetInt(jsonObject, "m_newArrangedWarType", i_newArrangedWarType);
			LogicJSONHelper.SetInt(jsonObject, "m_availableInRecruitRecommenderEndTime", i_availableInRecruitRecommenderEndTime);
			LogicJSONHelper.SetInt(jsonObject, "m_nameChangeState", i_nameChangeState);
			LogicJSONHelper.SetInt(jsonObject, "m_cumulativePurchasedDiamonds", i_cumulativePurchasedDiamonds);
			LogicJSONHelper.SetInt(jsonObject, "m_totalSpend", i_totalSpend);
			LogicJSONHelper.SetInt(jsonObject, "m_totalSpendScid", i_totalSpendScid);
			LogicJSONHelper.SetInt(jsonObject, "m_redPackageState", i_redPackageState);
			LogicJSONHelper.SetInt(jsonObject, "m_personalWarPreference", i_personalWarPreference);
			LogicJSONHelper.SetInt(jsonObject, "m_currentAttackCountSinceShield", i_currentAttackCountSinceShield);
			LogicJSONHelper.SetInt(jsonObject, "m_currentDefenseCountSinceShield", i_currentDefenseCountSinceShield);
			LogicJSONHelper.SetInt(jsonObject, "m_allianceUnitTroopVisitCapacity", i_allianceUnitTroopVisitCapacity);
			LogicJSONHelper.SetInt(jsonObject, "m_allianceUnitSpellVisitCapacity", i_allianceUnitSpellVisitCapacity);
			LogicJSONHelper.SetInt(jsonObject, "m_allianceUnitSiegeMachineVisitCapacity", i_allianceUnitSiegeMachineVisitCapacity);
			LogicJSONHelper.SetInt(jsonObject, "m_challengeState", i_challengeState);
			LogicJSONHelper.SetInt(jsonObject, "m_matchmakingType", i_matchmakingType);
			LogicJSONHelper.SetInt(jsonObject, "m_estimatedBirthDate", i_estimatedBirthDate);
			LogicJSONHelper.SetInt(jsonObject, "m_openIdType", i_openIdType);
			LogicJSONHelper.SetInt(jsonObject, "m_appStore", i_appStore);
			LogicJSONHelper.SetBool(jsonObject, "m_allianceChatFilterEnabled", b_allianceChatFilterEnabled);
			LogicJSONHelper.SetBool(jsonObject, "m_nameSetByUser", b_nameSetByUser);
			LogicJSONHelper.SetBool(jsonObject, "m_availableForRecruitment", b_availableForRecruitment);
			LogicJSONHelper.SetBool(jsonObject, "m_restricted", b_restricted);
			LogicJSONHelper.SetBool(jsonObject, "m_showOnlyRelevantTroopRequests", b_showOnlyRelevantTroopRequests);
			LogicJSONHelper.SetBool(jsonObject, "m_randomSkinsModeEnabled", b_randomSkinsModeEnabled);
			LogicJSONHelper.SetBool(jsonObject, "m_showLastRaidSeasonResultsScreen", b_showLastRaidSeasonResultsScreen);
			LogicJSONHelper.SetBool(jsonObject, "m_leased", b_leased);
			LogicJSONHelper.SetBool(jsonObject, "m_isEventBonusUnitsAdded", b_isEventBonusUnitsAdded);
			LogicJSONHelper.SetLong(jsonObject, "m_bestHvAttackTimestamp", m_bestHvAttackTimestamp);

			foreach ((string key, LogicLong value) in new[]
					 {
						 ("m_avatarId", m_avatarId),
						 ("m_currentHomeId", m_currentHomeId),
						 ("m_pNewWarLootDate", m_newWarLootDate),
						 ("m_pAccountId", m_accountId)
					 })
			{
				if (value != null)
				{
					LogicJSONHelper.SetLong(jsonObject, key, value);
				}
			}

			foreach ((string key, string value) in new[]
					 {
						 ("m_pName", s_name),
						 ("m_pFacebookId", s_facebookId),
						 ("m_pCreateCountry", s_createCountry),
						 ("m_pricingCountry", s_pricingCountry),
						 ("m_pOpenId", s_openId)
					 })
			{
				if (value != null)
				{
					LogicJSONHelper.SetString(jsonObject, key, value);
				}
			}

			if (m_allianceGamesTask != null)
			{
				LogicJSONObject allianceGamesTaskObject = new LogicJSONObject();
				m_allianceGamesTask.Save(allianceGamesTaskObject);
				jsonObject.Put("m_pAllianceGamesTask", allianceGamesTaskObject);
			}

			if (m_allianceGamesTaskProgress != null)
			{
				LogicJSONObject allianceGamesTaskProgressObject = new LogicJSONObject();
				m_allianceGamesTaskProgress.Save(allianceGamesTaskProgressObject);
				jsonObject.Put("m_pAllianceGamesTaskProgress", allianceGamesTaskProgressObject);
			}

			if (m_avatarTournamentStats != null)
			{
				LogicJSONObject avatarTournamentStatsObject = new LogicJSONObject();
				m_avatarTournamentStats.Save(avatarTournamentStatsObject);
				jsonObject.Put("m_pAvatarTournamentStats", avatarTournamentStatsObject);
			}

			if (m_avatarDuelTournamentStats != null)
			{
				LogicJSONObject avatarDuelTournamentStatsObject = new LogicJSONObject();
				m_avatarDuelTournamentStats.Save(avatarDuelTournamentStatsObject);
				jsonObject.Put("m_pAvatarDuelTournamentStats", avatarDuelTournamentStatsObject);
			}

			if (m_privacyPreferences != null)
			{
				LogicJSONObject privacyPreferencesObject = new LogicJSONObject();
				m_privacyPreferences.Save(privacyPreferencesObject);
				jsonObject.Put("m_pPrivacyPreferences", privacyPreferencesObject);
			}

			if (m_reengagementChallengesSeason != null)
			{
				LogicJSONObject reengagementChallengesSeasonObject = new LogicJSONObject();
				m_reengagementChallengesSeason.Save(reengagementChallengesSeasonObject);
				jsonObject.Put("m_pReengagementChallengesSeason", reengagementChallengesSeasonObject);
			}

			if (m_banInformation != null)
			{
				LogicJSONObject banInformationObject = new LogicJSONObject();
				m_banInformation.Save(banInformationObject);
				jsonObject.Put("m_banInformation", banInformationObject);
			}

			if (m_pushNotificationSettings != null)
			{
				LogicJSONObject pushNotificationSettingsObject = new LogicJSONObject();
				m_pushNotificationSettings.Save(pushNotificationSettingsObject);
				jsonObject.Put("m_pushNotificationSettings", pushNotificationSettingsObject);
			}

			SaveCustom(jsonObject);

			return jsonObject;
		}

		public override void ParseJson(LogicJSONObject jsonObject)
		{
			base.ParseJson(jsonObject);

			i_leagueType = LogicJSONHelper.GetInt(jsonObject, "m_leagueType", 0);
			i_prestigeScore = LogicJSONHelper.GetInt(jsonObject, "m_prestigeScore", 0);
			i_duelScore = LogicJSONHelper.GetInt(jsonObject, "m_duelScore", 0);
			i_duelPrestigeScore = LogicJSONHelper.GetInt(jsonObject, "m_duelPrestigeScore", 0);
			i_expLevel = LogicJSONHelper.GetInt(jsonObject, "m_expLevel", 0);
			i_expPoints = LogicJSONHelper.GetInt(jsonObject, "m_expPoints", 0);
			i_capitalReputation = LogicJSONHelper.GetInt(jsonObject, "m_capitalReputation", 0);
			i_capitalReputationLevel = LogicJSONHelper.GetInt(jsonObject, "m_capitalReputationLevel", 0);
			i_diamonds = LogicJSONHelper.GetInt(jsonObject, "m_diamonds", 0);
			i_freeDiamonds = LogicJSONHelper.GetInt(jsonObject, "m_freeDiamonds", 0);
			i_capitalResources = LogicJSONHelper.GetInt(jsonObject, "m_capitalResources", 0);
			i_attackRating = LogicJSONHelper.GetInt(jsonObject, "m_attackRating", 0);
			i_attackKFactor = LogicJSONHelper.GetInt(jsonObject, "m_attackKFactor", 0);
			i_score = LogicJSONHelper.GetInt(jsonObject, "m_score", 0);
			i_attackWinCount = LogicJSONHelper.GetInt(jsonObject, "m_attackWinCount", 0);
			i_attackLoseCount = LogicJSONHelper.GetInt(jsonObject, "m_attackLoseCount", 0);
			i_defenseWinCount = LogicJSONHelper.GetInt(jsonObject, "m_defenseWinCount", 0);
			i_defenseLoseCount = LogicJSONHelper.GetInt(jsonObject, "m_defenseLoseCount", 0);
			i_bestHvAttackStars = LogicJSONHelper.GetInt(jsonObject, "m_bestHvAttackStars", 0);
			i_bestHvAttackDestructionPercentage = LogicJSONHelper.GetInt(jsonObject, "m_bestHvAttackDestructionPercentage", 0);
			i_lockedEventId = LogicJSONHelper.GetInt(jsonObject, "m_lockedEventId", 0);
			i_duelWinCount = LogicJSONHelper.GetInt(jsonObject, "m_duelWinCount", 0);
			i_duelLoseCount = LogicJSONHelper.GetInt(jsonObject, "m_duelLoseCount", 0);
			i_duelDrawCount = LogicJSONHelper.GetInt(jsonObject, "m_duelDrawCount", 0);
			i_builderBaseAttackCount = LogicJSONHelper.GetInt(jsonObject, "m_builderBaseAttackCount", 0);
			i_builderBaseDefenseCount = LogicJSONHelper.GetInt(jsonObject, "m_builderBaseDefenseCount", 0);
			i_newWarLootGold = LogicJSONHelper.GetInt(jsonObject, "m_newWarLootGold", 0);
			i_newWarLootElixir = LogicJSONHelper.GetInt(jsonObject, "m_newWarLootElixir", 0);
			i_newWarLootDarkElixir = LogicJSONHelper.GetInt(jsonObject, "m_newWarLootDarkElixir", 0);
			i_newWarLootCommonOre = LogicJSONHelper.GetInt(jsonObject, "m_newWarLootCommonOre", 0);
			i_newWarLootRareOre = LogicJSONHelper.GetInt(jsonObject, "m_newWarLootRareOre", 0);
			i_newWarLootEpicOre = LogicJSONHelper.GetInt(jsonObject, "m_newWarLootEpicOre", 0);
			i_newArrangedWarType = LogicJSONHelper.GetInt(jsonObject, "m_newArrangedWarType", 0);
			i_availableInRecruitRecommenderEndTime = LogicJSONHelper.GetInt(jsonObject, "m_availableInRecruitRecommenderEndTime", 0);
			i_nameChangeState = LogicJSONHelper.GetInt(jsonObject, "m_nameChangeState", 0);
			i_cumulativePurchasedDiamonds = LogicJSONHelper.GetInt(jsonObject, "m_cumulativePurchasedDiamonds", 0);
			i_totalSpend = LogicJSONHelper.GetInt(jsonObject, "m_totalSpend", 0);
			i_totalSpendScid = LogicJSONHelper.GetInt(jsonObject, "m_totalSpendScid", 0);
			i_redPackageState = LogicJSONHelper.GetInt(jsonObject, "m_redPackageState", 0);
			i_personalWarPreference = LogicJSONHelper.GetInt(jsonObject, "m_personalWarPreference", 0);
			i_currentAttackCountSinceShield = LogicJSONHelper.GetInt(jsonObject, "m_currentAttackCountSinceShield", 0);
			i_currentDefenseCountSinceShield = LogicJSONHelper.GetInt(jsonObject, "m_currentDefenseCountSinceShield", 0);
			i_allianceUnitTroopVisitCapacity = LogicJSONHelper.GetInt(jsonObject, "m_allianceUnitTroopVisitCapacity", 0);
			i_allianceUnitSpellVisitCapacity = LogicJSONHelper.GetInt(jsonObject, "m_allianceUnitSpellVisitCapacity", 0);
			i_allianceUnitSiegeMachineVisitCapacity = LogicJSONHelper.GetInt(jsonObject, "m_allianceUnitSiegeMachineVisitCapacity", 0);
			i_challengeState = LogicJSONHelper.GetInt(jsonObject, "m_challengeState", 0);
			i_matchmakingType = LogicJSONHelper.GetInt(jsonObject, "m_matchmakingType", 0);
			i_estimatedBirthDate = LogicJSONHelper.GetInt(jsonObject, "m_estimatedBirthDate", 0);
			i_openIdType = LogicJSONHelper.GetInt(jsonObject, "m_openIdType", 0);
			i_appStore = LogicJSONHelper.GetInt(jsonObject, "m_appStore", 0);
			b_allianceChatFilterEnabled = LogicJSONHelper.GetBool(jsonObject, "m_allianceChatFilterEnabled");
			b_nameSetByUser = LogicJSONHelper.GetBool(jsonObject, "m_nameSetByUser");
			b_availableForRecruitment = LogicJSONHelper.GetBool(jsonObject, "m_availableForRecruitment");
			b_restricted = LogicJSONHelper.GetBool(jsonObject, "m_restricted");
			b_showOnlyRelevantTroopRequests = LogicJSONHelper.GetBool(jsonObject, "m_showOnlyRelevantTroopRequests");
			b_randomSkinsModeEnabled = LogicJSONHelper.GetBool(jsonObject, "m_randomSkinsModeEnabled");
			b_showLastRaidSeasonResultsScreen = LogicJSONHelper.GetBool(jsonObject, "m_showLastRaidSeasonResultsScreen");
			b_leased = LogicJSONHelper.GetBool(jsonObject, "m_leased");
			b_isEventBonusUnitsAdded = LogicJSONHelper.GetBool(jsonObject, "m_isEventBonusUnitsAdded");
			m_bestHvAttackTimestamp = LogicJSONHelper.GetLong(jsonObject, "m_bestHvAttackTimestamp", 0);
			m_avatarId = LogicJSONHelper.GetLong(jsonObject, "m_avatarId", 0);
			m_currentHomeId = LogicJSONHelper.GetLong(jsonObject, "m_currentHomeId", 0);
			m_newWarLootDate = LogicJSONHelper.GetLong(jsonObject, "m_pNewWarLootDate", 0);
			m_accountId = LogicJSONHelper.GetLong(jsonObject, "m_pAccountId", 0);
			s_name = LogicJSONHelper.GetString(jsonObject, "m_pName", null, false);
			s_facebookId = LogicJSONHelper.GetString(jsonObject, "m_pFacebookId", null, false);
			s_createCountry = LogicJSONHelper.GetString(jsonObject, "m_pCreateCountry", null, false);
			s_pricingCountry = LogicJSONHelper.GetString(jsonObject, "m_pricingCountry", string.Empty, false);
			s_openId = LogicJSONHelper.GetString(jsonObject, "m_pOpenId", null, false);

			LogicJSONObject allianceGamesTaskObject = jsonObject.GetJSONObject("m_pAllianceGamesTask");
			m_allianceGamesTask = allianceGamesTaskObject != null ? new LogicTask() : null;
			m_allianceGamesTask?.Load(allianceGamesTaskObject);

			LogicJSONObject allianceGamesTaskProgressObject = jsonObject.GetJSONObject("m_pAllianceGamesTaskProgress");
			m_allianceGamesTaskProgress = allianceGamesTaskProgressObject != null ? new LogicTaskProgress() : null;
			m_allianceGamesTaskProgress?.Load(allianceGamesTaskProgressObject);

			LogicJSONObject avatarTournamentStatsObject = jsonObject.GetJSONObject("m_pAvatarTournamentStats");
			m_avatarTournamentStats = avatarTournamentStatsObject != null ? new LogicAvatarTournamentStats() : null;
			m_avatarTournamentStats?.Load(avatarTournamentStatsObject);

			LogicJSONObject avatarDuelTournamentStatsObject = jsonObject.GetJSONObject("m_pAvatarDuelTournamentStats");
			m_avatarDuelTournamentStats = avatarDuelTournamentStatsObject != null ? new LogicAvatarTournamentStats() : null;
			m_avatarDuelTournamentStats?.Load(avatarDuelTournamentStatsObject);

			LogicJSONObject privacyPreferencesObject = jsonObject.GetJSONObject("m_pPrivacyPreferences");
			m_privacyPreferences = privacyPreferencesObject != null ? new LogicAvatarPrivacyPreferences() : null;
			m_privacyPreferences?.Load(privacyPreferencesObject);

			LogicJSONObject reengagementChallengesSeasonObject = jsonObject.GetJSONObject("m_pReengagementChallengesSeason");
			m_reengagementChallengesSeason = reengagementChallengesSeasonObject != null ? new LogicBattlePassSeason() : null;
			m_reengagementChallengesSeason?.Load(reengagementChallengesSeasonObject);

			LogicJSONObject banInformationObject = jsonObject.GetJSONObject("m_banInformation");
			m_banInformation = banInformationObject != null ? new LogicBanInfoContainer() : null;
			m_banInformation?.Load(banInformationObject);

			LogicJSONObject pushNotificationSettingsObject = jsonObject.GetJSONObject("m_pushNotificationSettings");
			m_pushNotificationSettings = pushNotificationSettingsObject != null ? new LogicAvatarPushNotificationSettings() : null;
			m_pushNotificationSettings?.Load(pushNotificationSettingsObject);

			LoadCustom(jsonObject);
		}

		private void SaveCustom(LogicJSONObject jsonObject)
		{
			if (m_allianceId != null)
			{
				LogicJSONHelper.SetLong(jsonObject, "m_allianceId", m_allianceId);

				if (s_allianceName != null)
				{
					LogicJSONHelper.SetString(jsonObject, "m_allianceName", s_allianceName);
				}

				LogicJSONHelper.SetInt(jsonObject, "m_allianceBadgeInfo", i_allianceBadgeInfo);
				LogicJSONHelper.SetInt(jsonObject, "m_allianceRole", (int)m_allianceRole);
				LogicJSONHelper.SetInt(jsonObject, "m_allianceExpLevel", i_allianceExpLevel);
			}

			for (int i = 0; i < m_combatItemUpgrade.Length; i++)
			{
				if (m_combatItemCount[i] != null)
				{
					SaveCustomDataList(jsonObject, "m_pCombatItemCount_" + i, m_combatItemCount[i]);
				}

				SaveCustomDataList(jsonObject, "m_pCombatItemUpgrade_" + i, m_combatItemUpgrade[i]);
			}

			jsonObject.Put("m_pCompletedMissions", m_completedMissions.WriteToJSON());
			jsonObject.Put("m_pCompletedCapitalMissions", m_completedCapitalMissions.WriteToJSON());

			SaveCustomDataList(jsonObject, "m_pPreviousArmy", m_previousArmy);
			SaveCustomDataList(jsonObject, "m_pFriendlyArmy", m_friendlyArmy);
			SaveCustomDataList(jsonObject, "m_pCapitalFriendlyArmy", m_capitalFriendlyArmy);
			SaveCustomUnitList(jsonObject, "m_pAllianceUnitCount", m_allianceUnitCount);
			SaveCustomUnitList(jsonObject, "m_pBattleAllianceUnitCount", m_battleAllianceUnitCount);
			SaveCustomUnitList(jsonObject, "m_pFriendlyAllianceUnitCount", m_friendlyAllianceUnitCount);

			if (m_leagueInstanceId != null)
			{
				LogicJSONHelper.SetLong(jsonObject, "m_leagueInstanceId", m_leagueInstanceId);
			}

			if (m_challengeId != null)
			{
				LogicJSONHelper.SetLong(jsonObject, "m_pChallengeId", m_challengeId);
			}

			SaveCustomPlayerTagList(jsonObject, "m_playerTags", m_playerTags);

			if (m_lockedAllianceId != null)
			{
				LogicJSONHelper.SetLong(jsonObject, "m_lockedAllianceId", m_lockedAllianceId);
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

		private void LoadCustom(LogicJSONObject jsonObject)
		{
			m_allianceId = null;
			s_allianceName = null;
			i_allianceBadgeInfo = 0;
			m_allianceRole = 0;
			i_allianceExpLevel = 0;

			if (jsonObject.GetJSONNumber("m_allianceId") != null)
			{
				m_allianceId = LogicJSONHelper.GetLong(jsonObject, "m_allianceId", 0);
				s_allianceName = LogicJSONHelper.GetString(jsonObject, "m_allianceName", null, false);
				i_allianceBadgeInfo = LogicJSONHelper.GetInt(jsonObject, "m_allianceBadgeInfo", 0);
				m_allianceRole = (LogicAvatarAllianceRole)LogicJSONHelper.GetInt(jsonObject, "m_allianceRole", 0);
				i_allianceExpLevel = LogicJSONHelper.GetInt(jsonObject, "m_allianceExpLevel", 0);
			}

			for (int i = 0; i < m_combatItemUpgrade.Length; i++)
			{
				if (m_combatItemCount[i] != null)
				{
					LogicDataSlot.ReadFromJSON(jsonObject.GetJSONArray("m_pCombatItemCount_" + i), m_combatItemCount[i]);
				}

				LogicDataSlot.ReadFromJSON(jsonObject.GetJSONArray("m_pCombatItemUpgrade_" + i), m_combatItemUpgrade[i]);
			}

			int missionCount = LogicDataTables.GetTable(LogicDataType.MISSION).GetItemCount();
			int capitalMissionCount = LogicDataTables.GetTable(LogicDataType.CAPITAL_MISSION).GetItemCount();

			m_completedMissions.ReadFromJSON(jsonObject.GetJSONObject("m_pCompletedMissions"), missionCount);
			m_completedCapitalMissions.ReadFromJSON(jsonObject.GetJSONObject("m_pCompletedCapitalMissions"), capitalMissionCount);

			LogicDataSlot.ReadFromJSON(jsonObject.GetJSONArray("m_pPreviousArmy"), m_previousArmy);
			LogicDataSlot.ReadFromJSON(jsonObject.GetJSONArray("m_pFriendlyArmy"), m_friendlyArmy);
			LogicDataSlot.ReadFromJSON(jsonObject.GetJSONArray("m_pCapitalFriendlyArmy"), m_capitalFriendlyArmy);

			LoadCustomUnitList(jsonObject, "m_pAllianceUnitCount", m_allianceUnitCount);
			LoadCustomUnitList(jsonObject, "m_pBattleAllianceUnitCount", m_battleAllianceUnitCount);
			LoadCustomUnitList(jsonObject, "m_pFriendlyAllianceUnitCount", m_friendlyAllianceUnitCount);

			m_leagueInstanceId = jsonObject.GetJSONNumber("m_leagueInstanceId") != null ? LogicJSONHelper.GetLong(jsonObject, "m_leagueInstanceId", 0) : null;
			m_challengeId = jsonObject.GetJSONNumber("m_pChallengeId") != null ? LogicJSONHelper.GetLong(jsonObject, "m_pChallengeId", 0) : null;
			RefreshBattleAllianceUnits();
			b_showOnlyRelevantTroopRequests = GetVariableById(0x18) != 0;
			b_showLastRaidSeasonResultsScreen = GetVariableById(0x73) != 0;

			LoadCustomPlayerTagList(jsonObject, "m_playerTags", m_playerTags);
			m_lockedAllianceId = jsonObject.GetJSONNumber("m_lockedAllianceId") != null ? LogicJSONHelper.GetLong(jsonObject, "m_lockedAllianceId", 0) : null;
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

		/// <summary>
		///     Reads what <see cref="SaveToReplay" /> or <see cref="SaveSnapShot" /> wrote. A value that is not there keeps what the avatar had.
		/// </summary>
		public override void LoadForReplay(LogicJSONObject jsonObject)
		{
			if (jsonObject.GetJSONNumber("avatar_id_high") != null && jsonObject.GetJSONNumber("avatar_id_low") != null)
			{
				m_avatarId = new LogicLong(LogicJSONHelper.GetInt(jsonObject, "avatar_id_high"), LogicJSONHelper.GetInt(jsonObject, "avatar_id_low"));
			}

			s_name = LogicJSONHelper.GetString(jsonObject, "name", s_name, false);
			i_allianceBadgeInfo = LogicJSONHelper.GetInt(jsonObject, "badge_id", i_allianceBadgeInfo);
			i_allianceExpLevel = LogicJSONHelper.GetInt(jsonObject, "alliance_exp_level", i_allianceExpLevel);

			if (i_allianceBadgeInfo != -1)
			{
				// A replay does not name the id of the alliance, which still has a name and a badge.
				int allianceIdHigh = LogicJSONHelper.GetInt(jsonObject, "alliance_id_high", -1);
				int allianceIdLow = LogicJSONHelper.GetInt(jsonObject, "alliance_id_low", -1);

				m_allianceId = allianceIdHigh >= 0 && allianceIdLow >= 0 ? new LogicLong(allianceIdHigh, allianceIdLow) : new LogicLong(1, 1);
				s_allianceName = LogicJSONHelper.GetString(jsonObject, "alliance_name", s_allianceName, false);
			}
			else
			{
				m_allianceId = null;
			}

			i_allianceUnitTroopVisitCapacity = LogicJSONHelper.GetInt(jsonObject, "alliance_unit_visit_capacity", i_allianceUnitTroopVisitCapacity);
			i_allianceUnitSpellVisitCapacity = LogicJSONHelper.GetInt(jsonObject, "alliance_unit_spell_visit_capacity", i_allianceUnitSpellVisitCapacity);
			i_allianceUnitSiegeMachineVisitCapacity = LogicJSONHelper.GetInt(jsonObject, "alliance_unit_siege_visit_capacity", i_allianceUnitSiegeMachineVisitCapacity);
			i_leagueType = LogicJSONHelper.GetInt(jsonObject, "league_type", i_leagueType);
			i_expLevel = LogicJSONHelper.GetInt(jsonObject, "xp_level", i_expLevel);

			LogicDataSlot.ReadFromJSON(jsonObject.GetJSONArray("units"), m_combatItemCount[LogicCombatItemData.COMBAT_ITEM_TYPE_CHARACTER]);
			LogicDataSlot.ReadFromJSON(jsonObject.GetJSONArray("spells"), m_combatItemCount[LogicCombatItemData.COMBAT_ITEM_TYPE_SPELL]);
			LogicDataSlot.ReadFromJSON(jsonObject.GetJSONArray("sieges"), m_combatItemCount[LogicCombatItemData.COMBAT_ITEM_TYPE_SIEGE_MACHINE]);

			for (int i = 0; i < m_combatItemUpgrade.Length; i++)
			{
				LogicDataSlot.ReadFromJSON(jsonObject.GetJSONArray(LogicClientAvatar.UPGRADE_KEYS[i]), m_combatItemUpgrade[i]);
			}

			LogicDataSlot.ReadFromJSON(jsonObject.GetJSONArray("resources"), m_resourceCount);
			LoadCustomUnitList(jsonObject, "alliance_units", m_allianceUnitCount);
			LoadCustomUnitList(jsonObject, "friendly_alliance_units", m_friendlyAllianceUnitCount);
			LogicDataSlot.ReadFromJSON(jsonObject.GetJSONArray("hero_states"), m_heroState);
			LogicDataSlot.ReadFromJSON(jsonObject.GetJSONArray("hero_health"), m_heroRegenTime);
			LogicDataSlot.ReadFromJSON(jsonObject.GetJSONArray("hero_modes"), m_heroMode);
			m_selectedBuilderBaseHero = (LogicHeroData)LogicJSONHelper.GetDataFromObject(jsonObject, "bb_hero", LogicDataType.HERO, null);
			LogicDataSlot.ReadFromJSON(jsonObject.GetJSONArray("current_skins") ?? jsonObject.GetJSONArray("skins"), m_selectedSkin);
			LogicDataPair.ReadFromJSON(jsonObject.GetJSONArray("pets"), m_selectedPet);
			m_upgradingPet = LogicJSONHelper.GetDataFromObject(jsonObject, "upg_pet", LogicDataType.PET, null);

			LogicJSONArray variableArray = jsonObject.GetJSONArray("variables");

			for (int i = 0; variableArray != null && i < variableArray.Size(); i++)
			{
				if (variableArray.Get(i).GetJSONNodeType() == LogicJSONNodeType.NUMBER)
				{
					if (i < m_variables.Size())
					{
						m_variables[i] = variableArray.GetJSONNumber(i).GetIntValue();
					}
				}
				else
				{
					LogicDataSlot slot = new LogicDataSlot(null, 0);
					slot.ReadFromJSON(variableArray.GetJSONObject(i));

					if (slot.GetData() is LogicVariableData variable)
					{
						m_variables[variable.GetId()] = slot.GetCount();
					}
				}
			}

			// The builder base army of the server's own battles. The client only knows the unit slots below.
			LogicDataSlot.ReadFromJSON(jsonObject.GetJSONArray("units2"), m_unitCountVillage2);

			LogicJSONArray builderBaseUnitSlotArray = jsonObject.GetJSONArray("bb_slots");
			m_builderBaseUnitSlots.Clear();

			for (int i = 0; builderBaseUnitSlotArray != null && i < builderBaseUnitSlotArray.Size(); i++)
			{
				LogicBuilderBaseUnitSlot slot = new LogicBuilderBaseUnitSlot();
				slot.Load(builderBaseUnitSlotArray.GetJSONObject(i));
				m_builderBaseUnitSlots.Add(slot);
			}

			m_allianceCastleLevel = LogicJSONHelper.GetInt(jsonObject, "castle_lvl", m_allianceCastleLevel);
			m_allianceCastleTotalCapacity = LogicJSONHelper.GetInt(jsonObject, "castle_total", m_allianceCastleTotalCapacity);
			m_allianceCastleUsedCapacity = LogicJSONHelper.GetInt(jsonObject, "castle_used", m_allianceCastleUsedCapacity);
			m_allianceCastleTotalSpellCapacity = LogicJSONHelper.GetInt(jsonObject, "castle_total_sp", m_allianceCastleTotalSpellCapacity);
			m_allianceCastleUsedSpellCapacity = LogicJSONHelper.GetInt(jsonObject, "castle_used_sp", m_allianceCastleUsedSpellCapacity);
			m_allianceCastleTotalSiegeMachineCapacity = LogicJSONHelper.GetInt(jsonObject, "castle_total_sm", m_allianceCastleTotalSiegeMachineCapacity);
			m_allianceCastleUsedSiegeMachineCapacity = LogicJSONHelper.GetInt(jsonObject, "castle_used_sm", m_allianceCastleUsedSiegeMachineCapacity);
			m_townHallLevel = LogicJSONHelper.GetInt(jsonObject, "town_hall_lvl", m_townHallLevel);
			m_townHallLevelVillage2 = LogicJSONHelper.GetInt(jsonObject, "th_v2_lvl", m_townHallLevelVillage2);
			m_laboratoryLevel = LogicJSONHelper.GetInt(jsonObject, "lab_lvl", m_laboratoryLevel);
			m_laboratoryLevelVillage2 = LogicJSONHelper.GetInt(jsonObject, "lab_v2_lvl", m_laboratoryLevelVillage2);
			m_petShopLevel = LogicJSONHelper.GetInt(jsonObject, "ps_lvl", m_petShopLevel);
			m_recoveryBuildingLevel = LogicJSONHelper.GetInt(jsonObject, "rb_lvl", m_recoveryBuildingLevel);
			m_barrackLevel = LogicJSONHelper.GetInt(jsonObject, "m_lvl", m_barrackLevel);
			m_darkBarrackLevel = LogicJSONHelper.GetInt(jsonObject, "db_lvl", m_darkBarrackLevel);
			m_spellFactoryLevel = LogicJSONHelper.GetInt(jsonObject, "m_lvl", m_spellFactoryLevel);
			m_darkSpellFactoryLevel = LogicJSONHelper.GetInt(jsonObject, "ds_lvl", m_darkSpellFactoryLevel);
			m_workshopLevel = LogicJSONHelper.GetInt(jsonObject, "w_lvl", m_workshopLevel);
			m_blacksmithLevel = LogicJSONHelper.GetInt(jsonObject, "bs_lvl", m_blacksmithLevel);
			m_heroTavernLevel = LogicJSONHelper.GetInt(jsonObject, "ht_lvl", m_heroTavernLevel);
			i_score = LogicJSONHelper.GetInt(jsonObject, "score", i_score);
			i_duelScore = LogicJSONHelper.GetInt(jsonObject, "duel_score", i_duelScore);
			SetMaxedOutArmy(LogicJSONHelper.GetBool(jsonObject, "booster_max_out_army"));
			m_boosterHp = LogicJSONHelper.GetBool(jsonObject, "booster_hp");
			i_redPackageState = LogicJSONHelper.GetInt(jsonObject, "red_package_state", 0);
			b_restricted = LogicJSONHelper.GetBool(jsonObject, "restricted");

			LogicDataSlot.ReadFromJSON(jsonObject.GetJSONArray("character_item_upgrades"), m_characterItemUpgrade);
			LogicDataPair.ReadFromJSON(jsonObject.GetJSONArray("character_item_equipped_characters"), m_characterItemEquippedCharacter);
			LogicDataSlot.ReadFromJSON(jsonObject.GetJSONArray("character_item_equipped_slots"), m_characterItemEquippedSlot);
			LogicDataSlot.ReadFromJSON(jsonObject.GetJSONArray("character_item_interaction_states"), m_characterItemInteractionState);
			m_allowDirectHeroControlWhenAttacked = LogicJSONHelper.GetBool(jsonObject, "allow_direct_hero_control");

			foreach ((string key, LogicArrayList<LogicData> list) in new[]
					 {
						 ("character_items_claimed", m_characterItemClaimed),
						 ("home_village_hero_line_up", m_homeVillageHeroLineUp)
					 })
			{
				LogicJSONArray dataArray = jsonObject.GetJSONArray(key);
				list.Clear();

				for (int i = 0; dataArray != null && i < dataArray.Size(); i++)
				{
					list.Add(LogicDataTables.GetDataById(dataArray.GetJSONNumber(i).GetIntValue()));
				}
			}

			m_consumableMaxOutEquipment = LogicJSONHelper.GetBool(jsonObject, "m_consumableMaxOutEquipment");
			m_consumableMaxOutTroops = LogicJSONHelper.GetBool(jsonObject, "m_consumableMaxOutTroops");
			m_consumableMaxOutHeroes = LogicJSONHelper.GetBool(jsonObject, "m_consumableMaxOutHeroes");
			m_consumableMaxOutSpells = LogicJSONHelper.GetBool(jsonObject, "m_consumableMaxOutSpells");
			m_consumableMaxOutPets = LogicJSONHelper.GetBool(jsonObject, "m_consumableMaxOutPets");

			RefreshBattleAllianceUnits();
		}

		private void SaveCombatItemUpgrades(LogicJSONObject jsonObject, int combatItemType)
		{
			jsonObject.Put(LogicClientAvatar.UPGRADE_KEYS[combatItemType], LogicDataSlot.WriteToJSON(m_combatItemUpgrade[combatItemType], false));
		}

		public override void SaveToReplay(LogicJSONObject jsonObject)
		{
			LogicJSONHelper.SetString(jsonObject, "name", s_name);
			LogicJSONHelper.SetString(jsonObject, "alliance_name", s_allianceName ?? string.Empty);

			if (m_allianceId != null)
			{
				LogicJSONHelper.SetInt(jsonObject, "badge_id", i_allianceBadgeInfo);
				LogicJSONHelper.SetInt(jsonObject, "alliance_exp_level", i_allianceExpLevel);
			}

			LogicJSONHelper.SetInt(jsonObject, "league_type", i_leagueType);

			if (m_avatarId != null)
			{
				LogicJSONHelper.SetInt(jsonObject, "avatar_id_high", m_avatarId.GetHigherInt());
				LogicJSONHelper.SetInt(jsonObject, "avatar_id_low", m_avatarId.GetLowerInt());
			}

			jsonObject.Put("units", LogicDataSlot.WriteToJSON(m_combatItemCount[LogicCombatItemData.COMBAT_ITEM_TYPE_CHARACTER], false));
			SaveCombatItemUpgrades(jsonObject, LogicCombatItemData.COMBAT_ITEM_TYPE_CHARACTER);
			jsonObject.Put("spells", LogicDataSlot.WriteToJSON(m_combatItemCount[LogicCombatItemData.COMBAT_ITEM_TYPE_SPELL], false));
			SaveCombatItemUpgrades(jsonObject, LogicCombatItemData.COMBAT_ITEM_TYPE_SPELL);
			SaveCombatItemUpgrades(jsonObject, LogicCombatItemData.COMBAT_ITEM_TYPE_HERO);
			jsonObject.Put("sieges", LogicDataSlot.WriteToJSON(m_combatItemCount[LogicCombatItemData.COMBAT_ITEM_TYPE_SIEGE_MACHINE], false));
			SaveCombatItemUpgrades(jsonObject, LogicCombatItemData.COMBAT_ITEM_TYPE_SIEGE_MACHINE);
			SaveCombatItemUpgrades(jsonObject, LogicCombatItemData.COMBAT_ITEM_TYPE_PET);
			jsonObject.Put("resources", LogicDataSlot.WriteToJSON(m_resourceCount, false));

			foreach ((string key, LogicArrayList<LogicUnitSlot> slots) in new[]
					 {
						 ("alliance_units", m_allianceUnitCount),
						 ("friendly_alliance_units", m_friendlyAllianceUnitCount)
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

			jsonObject.Put("hero_states", LogicDataSlot.WriteToJSON(m_heroState, false));
			jsonObject.Put("hero_health", LogicDataSlot.WriteToJSON(m_heroRegenTime, false));
			jsonObject.Put("hero_modes", LogicDataSlot.WriteToJSON(m_heroMode, false));

			if (m_selectedBuilderBaseHero != null)
			{
				LogicJSONHelper.PutDataToObjectAsInt(jsonObject, "bb_hero", m_selectedBuilderBaseHero);
			}

			jsonObject.Put("current_skins", LogicDataSlot.WriteToJSON(m_selectedSkin, false));
			jsonObject.Put("pets", LogicDataPair.WriteToJSON(m_selectedPet, true));

			if (m_upgradingPet != null)
			{
				LogicJSONHelper.PutDataToObjectAsInt(jsonObject, "upg_pet", m_upgradingPet);
			}

			LogicJSONArray variableArray = new LogicJSONArray(m_variables.Size());

			for (int i = 0; i < m_variables.Size(); i++)
			{
				variableArray.Add(new LogicJSONNumber(m_variables[i]));
			}

			jsonObject.Put("variables", variableArray);
			jsonObject.Put("units2", LogicDataSlot.WriteToJSON(m_unitCountVillage2, false));

			LogicJSONArray builderBaseUnitSlotArray = new LogicJSONArray(m_builderBaseUnitSlots.Size());

			for (int i = 0; i < m_builderBaseUnitSlots.Size(); i++)
			{
				if (m_builderBaseUnitSlots[i].Unit != null)
				{
					LogicJSONObject slotObject = new LogicJSONObject();
					m_builderBaseUnitSlots[i].Save(slotObject);
					builderBaseUnitSlotArray.Add(slotObject);
				}
			}

			jsonObject.Put("bb_slots", builderBaseUnitSlotArray);

			LogicJSONHelper.SetInt(jsonObject, "castle_lvl", m_allianceCastleLevel);
			LogicJSONHelper.SetInt(jsonObject, "castle_total", m_allianceCastleTotalCapacity);
			LogicJSONHelper.SetInt(jsonObject, "castle_used", m_allianceCastleUsedCapacity);
			LogicJSONHelper.SetInt(jsonObject, "castle_total_sp", m_allianceCastleTotalSpellCapacity);
			LogicJSONHelper.SetInt(jsonObject, "castle_used_sp", m_allianceCastleUsedSpellCapacity);
			LogicJSONHelper.SetInt(jsonObject, "castle_total_sm", m_allianceCastleTotalSiegeMachineCapacity);
			LogicJSONHelper.SetInt(jsonObject, "castle_used_sm", m_allianceCastleUsedSiegeMachineCapacity);
			LogicJSONHelper.SetInt(jsonObject, "town_hall_lvl", m_townHallLevel);
			LogicJSONHelper.SetInt(jsonObject, "th_v2_lvl", m_townHallLevelVillage2);
			LogicJSONHelper.SetInt(jsonObject, "lab_lvl", m_laboratoryLevel);
			LogicJSONHelper.SetInt(jsonObject, "lab_v2_lvl", m_laboratoryLevelVillage2);
			LogicJSONHelper.SetInt(jsonObject, "ps_lvl", m_petShopLevel);
			LogicJSONHelper.SetInt(jsonObject, "rb_lvl", m_recoveryBuildingLevel);
			LogicJSONHelper.SetInt(jsonObject, "m_lvl", m_barrackLevel);
			LogicJSONHelper.SetInt(jsonObject, "db_lvl", m_darkBarrackLevel);
			LogicJSONHelper.SetInt(jsonObject, "m_lvl", m_spellFactoryLevel);
			LogicJSONHelper.SetInt(jsonObject, "ds_lvl", m_darkSpellFactoryLevel);
			LogicJSONHelper.SetInt(jsonObject, "w_lvl", m_workshopLevel);
			LogicJSONHelper.SetInt(jsonObject, "bs_lvl", m_blacksmithLevel);
			LogicJSONHelper.SetInt(jsonObject, "ht_lvl", m_heroTavernLevel);
			LogicJSONHelper.SetInt(jsonObject, "score", i_score);
			LogicJSONHelper.SetInt(jsonObject, "duel_score", i_duelScore);

			if (m_maxedOutArmy)
			{
				LogicJSONHelper.SetBool(jsonObject, "booster_max_out_army", true);
			}

			if (m_boosterHp)
			{
				LogicJSONHelper.SetBool(jsonObject, "booster_hp", true);
			}

			if (i_redPackageState != 0)
			{
				LogicJSONHelper.SetInt(jsonObject, "red_package_state", i_redPackageState);
			}

			if (b_restricted)
			{
				LogicJSONHelper.SetBool(jsonObject, "restricted", true);
			}

			LogicJSONArray claimedItemArray = new LogicJSONArray(m_characterItemClaimed.Size());

			for (int i = 0; i < m_characterItemClaimed.Size(); i++)
			{
				claimedItemArray.Add(new LogicJSONNumber(m_characterItemClaimed[i].GetGlobalID()));
			}

			jsonObject.Put("character_items_claimed", claimedItemArray);
			jsonObject.Put("character_item_upgrades", LogicDataSlot.WriteToJSON(m_characterItemUpgrade, false));
			jsonObject.Put("character_item_equipped_characters", LogicDataPair.WriteToJSON(m_characterItemEquippedCharacter, false));
			jsonObject.Put("character_item_equipped_slots", LogicDataSlot.WriteToJSON(m_characterItemEquippedSlot, false));
			jsonObject.Put("character_item_interaction_states", LogicDataSlot.WriteToJSON(m_characterItemInteractionState, false));
			LogicJSONHelper.SetBool(jsonObject, "allow_direct_hero_control", m_allowDirectHeroControlWhenAttacked);

			LogicJSONArray heroLineUpArray = new LogicJSONArray(m_homeVillageHeroLineUp.Size());

			for (int i = 0; i < m_homeVillageHeroLineUp.Size(); i++)
			{
				heroLineUpArray.Add(new LogicJSONNumber(m_homeVillageHeroLineUp[i].GetGlobalID()));
			}

			jsonObject.Put("home_village_hero_line_up", heroLineUpArray);

			foreach ((string key, bool enabled) in new[]
					 {
						 ("m_consumableMaxOutEquipment", m_consumableMaxOutEquipment),
						 ("m_consumableMaxOutTroops", m_consumableMaxOutTroops),
						 ("m_consumableMaxOutHeroes", m_consumableMaxOutHeroes),
						 ("m_consumableMaxOutSpells", m_consumableMaxOutSpells),
						 ("m_consumableMaxOutPets", m_consumableMaxOutPets)
					 })
			{
				if (enabled)
				{
					LogicJSONHelper.SetBool(jsonObject, key, true);
				}
			}
		}

		/// <summary>Writes the avatar into a village that others visit.</summary>
		/// <param name="resources">Shown in place of the avatar's own resources, or null.</param>
		/// <param name="allianceUnits">Shown in place of the avatar's own defending clan troops, or null.</param>
		/// <param name="saveResources">Whether the avatar's own resources are shown when there are no others.</param>
		public override void SaveSnapShot(LogicJSONObject jsonObject, LogicArrayList<LogicDataSlot> resources, LogicArrayList<LogicUnitSlot> allianceUnits, bool saveResources)
		{
			if (m_avatarId != null)
			{
				LogicJSONHelper.SetInt(jsonObject, "avatar_id_high", m_avatarId.GetHigherInt());
				LogicJSONHelper.SetInt(jsonObject, "avatar_id_low", m_avatarId.GetLowerInt());
			}

			LogicJSONHelper.SetString(jsonObject, "name", s_name);
			LogicJSONHelper.SetString(jsonObject, "alliance_name", s_allianceName ?? string.Empty);
			LogicJSONHelper.SetInt(jsonObject, "xp_level", i_expLevel);

			if (m_allianceId != null)
			{
				LogicJSONHelper.SetInt(jsonObject, "alliance_id_high", m_allianceId.GetHigherInt());
				LogicJSONHelper.SetInt(jsonObject, "alliance_id_low", m_allianceId.GetLowerInt());
				LogicJSONHelper.SetInt(jsonObject, "badge_id", i_allianceBadgeInfo);
				LogicJSONHelper.SetInt(jsonObject, "alliance_exp_level", i_allianceExpLevel);
				LogicJSONHelper.SetInt(jsonObject, "alliance_unit_visit_capacity", i_allianceUnitTroopVisitCapacity);
				LogicJSONHelper.SetInt(jsonObject, "alliance_unit_spell_visit_capacity", i_allianceUnitSpellVisitCapacity);
				LogicJSONHelper.SetInt(jsonObject, "alliance_unit_siege_visit_capacity", i_allianceUnitSiegeMachineVisitCapacity);
			}

			LogicJSONHelper.SetInt(jsonObject, "league_type", i_leagueType);

			if (resources != null || saveResources)
			{
				jsonObject.Put("resources", LogicDataSlot.WriteToJSON(resources ?? m_resourceCount, false));
			}

			foreach ((string key, LogicArrayList<LogicUnitSlot> slots) in new[]
					 {
						 ("alliance_units", allianceUnits ?? m_allianceUnitCount),
						 ("friendly_alliance_units", allianceUnits ?? m_friendlyAllianceUnitCount)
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

			jsonObject.Put("hero_states", LogicDataSlot.WriteToJSON(m_heroState, false));
			jsonObject.Put("hero_health", LogicDataSlot.WriteToJSON(m_heroRegenTime, false));
			SaveCombatItemUpgrades(jsonObject, LogicCombatItemData.COMBAT_ITEM_TYPE_HERO);
			SaveCombatItemUpgrades(jsonObject, LogicCombatItemData.COMBAT_ITEM_TYPE_PET);
			jsonObject.Put("hero_modes", LogicDataSlot.WriteToJSON(m_heroMode, false));
			jsonObject.Put("current_skins", LogicDataSlot.WriteToJSON(m_selectedSkin, false));
			jsonObject.Put("pets", LogicDataPair.WriteToJSON(m_selectedPet, true));

			if (m_upgradingPet != null)
			{
				LogicJSONHelper.PutDataToObjectAsInt(jsonObject, "upg_pet", m_upgradingPet);
			}

			LogicJSONArray variableArray = new LogicJSONArray(m_variables.Size());

			for (int i = 0; i < m_variables.Size(); i++)
			{
				variableArray.Add(new LogicJSONNumber(m_variables[i]));
			}

			jsonObject.Put("variables", variableArray);

			LogicJSONHelper.SetInt(jsonObject, "castle_lvl", m_allianceCastleLevel);
			LogicJSONHelper.SetInt(jsonObject, "castle_total", m_allianceCastleTotalCapacity);
			LogicJSONHelper.SetInt(jsonObject, "castle_used", m_allianceCastleUsedCapacity);
			LogicJSONHelper.SetInt(jsonObject, "castle_total_sp", m_allianceCastleTotalSpellCapacity);
			LogicJSONHelper.SetInt(jsonObject, "castle_used_sp", m_allianceCastleUsedSpellCapacity);
			LogicJSONHelper.SetInt(jsonObject, "castle_total_sm", m_allianceCastleTotalSiegeMachineCapacity);
			LogicJSONHelper.SetInt(jsonObject, "castle_used_sm", m_allianceCastleUsedSiegeMachineCapacity);
			LogicJSONHelper.SetInt(jsonObject, "town_hall_lvl", m_townHallLevel);
			LogicJSONHelper.SetInt(jsonObject, "th_v2_lvl", m_townHallLevelVillage2);
			LogicJSONHelper.SetInt(jsonObject, "lab_lvl", m_laboratoryLevel);
			LogicJSONHelper.SetInt(jsonObject, "lab_v2_lvl", m_laboratoryLevelVillage2);
			LogicJSONHelper.SetInt(jsonObject, "ps_lvl", m_petShopLevel);
			LogicJSONHelper.SetInt(jsonObject, "rb_lvl", m_recoveryBuildingLevel);
			LogicJSONHelper.SetInt(jsonObject, "m_lvl", m_barrackLevel);
			LogicJSONHelper.SetInt(jsonObject, "db_lvl", m_darkBarrackLevel);
			LogicJSONHelper.SetInt(jsonObject, "m_lvl", m_spellFactoryLevel);
			LogicJSONHelper.SetInt(jsonObject, "ds_lvl", m_darkSpellFactoryLevel);
			LogicJSONHelper.SetInt(jsonObject, "w_lvl", m_workshopLevel);
			LogicJSONHelper.SetInt(jsonObject, "bs_lvl", m_blacksmithLevel);
			LogicJSONHelper.SetInt(jsonObject, "ht_lvl", m_heroTavernLevel);
			LogicJSONHelper.SetInt(jsonObject, "score", i_score);
			LogicJSONHelper.SetInt(jsonObject, "duel_score", i_duelScore);

			if (i_redPackageState != 0)
			{
				LogicJSONHelper.SetInt(jsonObject, "red_package_state", i_redPackageState);
			}

			if (b_restricted)
			{
				LogicJSONHelper.SetBool(jsonObject, "restricted", true);
			}

			LogicJSONArray claimedItemArray = new LogicJSONArray(m_characterItemClaimed.Size());

			for (int i = 0; i < m_characterItemClaimed.Size(); i++)
			{
				claimedItemArray.Add(new LogicJSONNumber(m_characterItemClaimed[i].GetGlobalID()));
			}

			jsonObject.Put("character_items_claimed", claimedItemArray);
			jsonObject.Put("character_item_upgrades", LogicDataSlot.WriteToJSON(m_characterItemUpgrade, false));
			jsonObject.Put("character_item_equipped_characters", LogicDataPair.WriteToJSON(m_characterItemEquippedCharacter, false));
			jsonObject.Put("character_item_equipped_slots", LogicDataSlot.WriteToJSON(m_characterItemEquippedSlot, false));
			jsonObject.Put("character_item_interaction_states", LogicDataSlot.WriteToJSON(m_characterItemInteractionState, false));
			LogicJSONHelper.SetBool(jsonObject, "allow_direct_hero_control", m_allowDirectHeroControlWhenAttacked);

			foreach ((string key, bool enabled) in new[]
					 {
						 ("m_consumableMaxOutEquipment", m_consumableMaxOutEquipment),
						 ("m_consumableMaxOutTroops", m_consumableMaxOutTroops),
						 ("m_consumableMaxOutHeroes", m_consumableMaxOutHeroes),
						 ("m_consumableMaxOutSpells", m_consumableMaxOutSpells),
						 ("m_consumableMaxOutPets", m_consumableMaxOutPets)
					 })
			{
				if (enabled)
				{
					LogicJSONHelper.SetBool(jsonObject, key, true);
				}
			}
		}
	}
}