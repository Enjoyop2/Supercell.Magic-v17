using Supercell.Magic.Logic.Avatar;
using Supercell.Magic.Logic.Calendar;
using Supercell.Magic.Logic.Data;
using Supercell.Magic.Logic.GameObject;
using Supercell.Magic.Logic.Helper;
using Supercell.Magic.Logic.Level;
using Supercell.Magic.Logic.Unit;
using Supercell.Magic.Logic.Util;
using Supercell.Magic.Titan.Debug;
using Supercell.Magic.Titan.Json;
using Supercell.Magic.Titan.Math;
using Supercell.Magic.Titan.Util;

namespace Supercell.Magic.Logic.Manager
{
	/// <summary>v17.360.13 LogicProgressTrackEventManager: the score of the player on an event track, and its rewards.</summary>
	public class LogicProgressTrackEventManager
	{
		private const int DAY = 86400;

		private const int EVENT_VARIABLE = 126;
		private const int EVENT_FINISHED_VARIABLE = 130;
		private const int BOOSTED_TROOP_VARIABLE = 140;

		private const int STORAGE_SOURCE = 11;
		private const int REWARD_BOX_SOURCE = 6;
		private const int FREE_DIAMOND_REASON = 26;

		private readonly LogicLevel m_level;

		private LogicClientAvatar m_avatar;
		private LogicCalendar m_calendar;
		private LogicCalendarEventProgressTrack m_activeEvent;

		private int m_extraTokenRewardAmount;
		private int m_extraTokensClaimed;
		private int m_cachedActiveEventId;
		private int m_eventEndTimestamp;
		private int m_trackEndTimestamp;
		private bool m_eventTrackFinished;
		private bool m_debugUnlockAllCombatItems;
		private long m_resourceLastCollected;
		private int m_version;
		private int m_eventStartTHLevel;
		private int m_eventStartBHLevel;
		private bool m_premium;
		private int m_score;
		private int m_lastSeenScore;
		private bool m_seenEventStart;
		private int m_lastPremiumEnded;
		private bool m_trackEndNotification;
		private bool m_trackEndDecoNotification;
		private int m_trackEndNotificationTimestamp;
		private bool m_eventEndNotification;
		private int m_eventEndNotificationGold;
		private int m_eventEndNotificationTimestamp;

		private readonly LogicArrayList<int> m_extraTokenResourceCosts = new LogicArrayList<int>();
		private readonly LogicArrayList<int> m_freeRewards = new LogicArrayList<int>();
		private readonly LogicArrayList<int> m_premiumRewards = new LogicArrayList<int>();
		private readonly LogicArrayList<int> m_tierScores = new LogicArrayList<int>();
		private readonly LogicArrayList<LogicDataSlot> m_eventEndRewards = new LogicArrayList<LogicDataSlot>();
		private readonly LogicArrayList<LogicDataSlot> m_eventEndRewardsPremium = new LogicArrayList<LogicDataSlot>();
		private readonly LogicArrayList<LogicDataSlot> m_freeTierRewards = new LogicArrayList<LogicDataSlot>();
		private readonly LogicArrayList<LogicDataSlot> m_premiumTierRewards = new LogicArrayList<LogicDataSlot>();

		public LogicProgressTrackEventManager(LogicLevel level)
		{
			m_level = level;
		}

		public LogicCalendarEventProgressTrack GetActiveEvent()
		{
			return m_activeEvent;
		}

		/// <summary>The player can still move on on the track.</summary>
		public bool IsEventTrackActive()
		{
			return m_activeEvent != null && !m_eventTrackFinished;
		}

		/// <summary>The shop and the rewards stay open after the track is over.</summary>
		public bool IsEventShopActive()
		{
			return m_activeEvent != null;
		}

		/// <summary>The super troop that the player can use for free after claiming it on the track.</summary>
		public LogicCombatItemData GetEventSuperTroop()
		{
			// v17.360.13 LogicProgressTrackEventManager::getEventSuperTroop (0x100E0F4F8)
			return IsEventTrackActive() && m_activeEvent.GetSuperLicenceRewards().Size() != 0
				? m_activeEvent.GetSuperLicenceRewards()[0].GetReplacement()
				: null;
		}

		public bool ShouldShowPremiumEventPurchase()
		{
			if (m_activeEvent == null || m_premium || m_premiumTierRewards.Size() == 0)
				return false;

			int hours = LogicDataTables.GetGlobalByName("PROGRESS_TRACK_EVENT_EVENT_PASS_PURCHASE_CUTOFF_HOURS", null).GetNumberValue();
			return m_activeEvent.GetProgressTrackEndTime() - GetCurrentTime() > 3600 * hours;
		}

		public bool HasPremiumEventAccess()
		{
			return m_premium;
		}

		public int GetScore()
		{
			return m_score;
		}

		public int GetLastSeenScore()
		{
			return m_lastSeenScore;
		}

		public void SetLastSeenScore(int value)
		{
			m_lastSeenScore = value;
		}

		public bool HasSeenEventStart()
		{
			return m_seenEventStart;
		}

		public void SetSeenEventStart(bool value)
		{
			m_seenEventStart = value;
		}

		// LogicProgressTrackEventManager::debugUnlockAllTroops (0x100e0f5cc)
		public void DebugUnlockAllTroops()
		{
			m_debugUnlockAllCombatItems = true;
		}

		public bool IsDebugUnlockAllCombatItems()
		{
			return m_debugUnlockAllCombatItems;
		}

		private int GetCurrentTime()
		{
			return m_level.GetGameMode().GetCurrentTime();
		}

		public static LogicCalendarEventProgressTrack FindEventById(LogicCalendar calendar, int id)
		{
			return calendar.GetCalendarEventById(id) as LogicCalendarEventProgressTrack;
		}

		public bool CanStartEvent(LogicCalendarEventProgressTrack calendarEvent)
		{
			return m_calendar != null && m_level.GetState() == 1 && m_avatar != null &&
				   m_avatar.GetVariableById(LogicProgressTrackEventManager.EVENT_VARIABLE) != calendarEvent.GetId() &&
				   calendarEvent.IsActiveForPlayer(GetCurrentTime(), m_level.GetTownHallLevel(0));
		}

		public void StartEvent(LogicCalendarEventProgressTrack calendarEvent, int timestamp)
		{
			if (m_avatar.GetVariableById(LogicProgressTrackEventManager.EVENT_VARIABLE) != 0)
			{
				EndEvent();
			}

			m_activeEvent = calendarEvent;
			m_seenEventStart = false;
			m_eventTrackFinished = false;
			m_avatar.SetVariableById(LogicProgressTrackEventManager.EVENT_VARIABLE, calendarEvent.GetId());
			m_avatar.SetVariableById(LogicProgressTrackEventManager.EVENT_FINISHED_VARIABLE, 0);
			m_eventStartTHLevel = m_avatar.GetTownHallLevel();
			m_eventStartBHLevel = m_avatar.GetVillage2TownHallLevel();
			SetMissionCompleted(LogicDataTables.GetMedalEventIntroMissionData(), false);
			SetMissionCompleted(LogicDataTables.GetMedalEventOutroMissionData(), false);
			m_version = 1;
			m_trackEndNotification = false;
			m_eventEndNotification = false;
			m_resourceLastCollected = 0;
			CacheEventData(calendarEvent);

			if (calendarEvent.GetProgressTrackEndTime() <= timestamp)
			{
				FinishEventTrack();
				SetMissionCompleted(LogicDataTables.GetMedalEventIntroMissionData(), true);

				// The game reports the intro for the outro as well.
				m_avatar.SetMissionCompleted(LogicDataTables.GetMedalEventOutroMissionData(), true);
				m_avatar.GetChangeListener().CommodityCountChanged(0, LogicDataTables.GetMedalEventIntroMissionData(), 1);
				m_trackEndNotification = false;
			}

			SetResourceCount(LogicDataTables.GetSourElixirData(), 0);
			SetResourceCount(LogicDataTables.GetEventTokenData(), 0);
			m_level.GetTraderManager().ClearSpecialItemPurchases();
			m_level.GetMissionManager().OnProgressTrackEventStarted();
		}

		private void SetMissionCompleted(LogicMissionData data, bool completed)
		{
			m_avatar.SetMissionCompleted(data, completed);
			m_avatar.GetChangeListener().CommodityCountChanged(0, data, completed ? 1 : 0);
		}

		private void SetResourceCount(LogicResourceData data, int count)
		{
			m_avatar.SetResourceCount(data, count);
			m_avatar.GetChangeListener().CommodityCountChanged(0, data, count);
		}

		/// <summary>The track is over: the building and the troops of the event leave the home.</summary>
		private void FinishEventTrack()
		{
			m_eventTrackFinished = true;
			m_avatar.SetVariableById(LogicProgressTrackEventManager.EVENT_FINISHED_VARIABLE, 1);
			m_avatar.SetVariableById(LogicProgressTrackEventManager.BOOSTED_TROOP_VARIABLE, 0);
			m_trackEndDecoNotification = RemoveEventBuilding();
			m_avatar.CleanUpCalendarUnits();
			m_trackEndNotification = true;
			m_trackEndNotificationTimestamp = m_eventEndTimestamp;
		}

		/// <summary>The player gets the rewards that he left open, and gold for his tokens.</summary>
		public void EndEvent()
		{
			if (!m_eventTrackFinished)
			{
				FinishEventTrack();
			}

			for (int i = 0; i < m_eventEndRewards.Size(); i++)
			{
				AddAutoClaimReward(m_eventEndRewards[i], false);
			}

			for (int i = 0; i < m_eventEndRewardsPremium.Size(); i++)
			{
				AddAutoClaimReward(m_eventEndRewardsPremium[i], false);
			}

			m_eventEndRewards.Clear();
			m_eventEndRewardsPremium.Clear();

			m_eventEndNotificationGold = ConvertEventTokens();
			RemoveEventTombstones();
			m_eventEndNotification = true;
			m_eventEndNotificationTimestamp = m_eventEndTimestamp;

			if (m_premium)
			{
				m_lastPremiumEnded = m_eventEndTimestamp;
			}

			LogicArrayList<LogicVariableData> perks = LogicVariableData.GetAllProgressTrackEventPerkData();

			for (int i = 0; i < perks.Size(); i++)
			{
				m_avatar.SetVariable(perks[i], 0);
			}

			ClearEventData();
		}

		/// <summary>The save keeps what the event gives, because the calendar can lose the event before it ends.</summary>
		private void CacheEventData(LogicCalendarEventProgressTrack calendarEvent)
		{
			m_tierScores.Clear();
			m_tierScores.AddAll(calendarEvent.GetTierScores());
			LogicProgressTrackEventManager.CopyRewards(calendarEvent.GetFreeTierRewards(), m_freeTierRewards);
			LogicProgressTrackEventManager.CopyRewards(calendarEvent.GetPremiumTierRewards(), m_premiumTierRewards);
			m_extraTokenResourceCosts.Clear();
			m_extraTokenResourceCosts.AddAll(calendarEvent.GetExtraTokenResourceCosts());
			m_extraTokenRewardAmount = calendarEvent.GetExtraTokenRewardAmount();
			m_cachedActiveEventId = calendarEvent.GetId();
			m_eventEndTimestamp = calendarEvent.GetEndTime();
			m_trackEndTimestamp = calendarEvent.GetProgressTrackEndTime();
		}

		private static void CopyRewards(LogicArrayList<LogicDataSlot> source, LogicArrayList<LogicDataSlot> destination)
		{
			destination.Clear();

			for (int i = 0; i < source.Size(); i++)
			{
				destination.Add(source[i]?.Clone());
			}
		}

		/// <returns>True when the player gets a deco for a building of the first event, before the homes had a version here.</returns>
		private bool RemoveEventBuilding()
		{
			LogicBuildingData buildingData = LogicDataTables.GetClashoweenBuildingData();
			LogicGameObjectManager gameObjectManager = m_level.GetGameObjectManagerAt(0);

			if (m_level.GetUnplacedBuildingCountPerData(buildingData) >= 1)
			{
				m_level.UnplacedBuildingConsumed(buildingData, 0);
			}

			LogicArrayList<LogicGameObject> buildings = gameObjectManager.GetGameObjects(LogicGameObjectType.BUILDING);
			LogicArrayList<LogicGameObject> eventBuildings = new LogicArrayList<LogicGameObject>();
			int x = 0;
			int y = 0;

			for (int i = 0; i < buildings.Size(); i++)
			{
				if (buildings[i].GetData() == buildingData)
				{
					eventBuildings.Add(buildings[i]);
					x = buildings[i].GetX();
					y = buildings[i].GetY();
				}
			}

			for (int i = 0; i < eventBuildings.Size(); i++)
			{
				gameObjectManager.RemoveGameObject(eventBuildings[i]);
			}

			if (eventBuildings.Size() == 0 || m_version != 0 || !HasCompletedEvent())
			{
				return false;
			}

			LogicDecoData decoData = LogicDataTables.GetClashoweenCompletionDeco();

			if (gameObjectManager.GetGameObjectCountByData(decoData) <= 0)
			{
				LogicGameObject deco = LogicGameObjectFactory.CreateGameObject(decoData, m_level, 0);

				deco.SetInitialPosition(x, y);
				gameObjectManager.AddGameObject(deco, -1);
			}

			return true;
		}

		public bool HasCompletedEvent()
		{
			return m_score >= GetEventCompletionScore();
		}

		private int GetEventCompletionScore()
		{
			return m_tierScores.Size() != 0 ? m_tierScores[m_tierScores.Size() - 1] : 0;
		}

		private void RemoveEventTombstones()
		{
			LogicData tombstoneData = LogicDataTables.GetObstacleByName("SourTombStone", null);
			LogicData eventTombstoneData = m_activeEvent?.GetTombstoneClass();
			LogicGameObjectManager gameObjectManager = m_level.GetGameObjectManagerAt(0);
			LogicArrayList<LogicGameObject> obstacles = gameObjectManager.GetGameObjects(LogicGameObjectType.OBSTACLE);

			for (int i = obstacles.Size() - 1; i >= 0; i--)
			{
				LogicData data = obstacles[i].GetData();

				if (data == tombstoneData || data == eventTombstoneData)
				{
					gameObjectManager.RemoveGameObject(obstacles[i]);
				}
			}
		}

		/// <returns>The gold for the tokens. It does not need room in the storages.</returns>
		private int ConvertEventTokens()
		{
			int tokenCount = m_avatar.GetResourceCount(LogicDataTables.GetEventTokenData());
			int gold = LogicDataTables.GetGlobals().GetProgressTrackEventTokenGoldConversionMultiplier() * tokenCount;

			m_avatar.CommodityCountChangeHelper(0, LogicDataTables.GetEventTokenData(), -tokenCount);
			SetResourceCount(LogicDataTables.GetGoldData(), m_avatar.GetResourceCount(LogicDataTables.GetGoldData()) + gold);

			return gold;
		}

		private void ClearEventData()
		{
			m_avatar.SetVariableById(LogicProgressTrackEventManager.EVENT_VARIABLE, 0);
			m_avatar.SetVariableById(LogicProgressTrackEventManager.EVENT_FINISHED_VARIABLE, 0);
			m_activeEvent = null;
			m_trackEndTimestamp = 0;
			m_eventEndTimestamp = 0;
			m_premium = false;
			m_score = 0;
			m_lastSeenScore = 0;
			m_freeRewards.Clear();
			m_premiumRewards.Clear();
			m_extraTokensClaimed = 0;
			m_freeTierRewards.Clear();
			m_premiumTierRewards.Clear();
			m_tierScores.Clear();
			m_seenEventStart = false;
			m_eventTrackFinished = false;
		}

		/// <param name="mini">An event with the mini pass only opens with that one.</param>
		public void GivePremiumEventAccess(bool mini)
		{
			if (m_activeEvent == null)
			{
				Debugger.Error("Premium access without an active event");
				return;
			}

			if (m_activeEvent.UseMiniPass() && !mini)
			{
				return;
			}

			m_premium = true;
			m_avatar.CommodityCountChangeHelper(0, LogicDataTables.GetSourElixirData(), m_activeEvent.GetExtraSoftCurrencyOnEventPassPurchase());
			TrackRewardsNeedingAutoClaimAtEventEnd();
		}

		/// <summary>Keeps the open rewards in the save, because the event can be gone from the calendar when it ends.</summary>
		private void TrackRewardsNeedingAutoClaimAtEventEnd()
		{
			m_eventEndRewards.Clear();
			m_eventEndRewardsPremium.Clear();

			for (int i = 0; i < m_tierScores.Size() && m_tierScores[i] <= m_score; i++)
			{
				TrackReward(i, false, m_eventEndRewards);

				if (m_premium)
				{
					TrackReward(i, true, m_eventEndRewardsPremium);
				}
			}
		}

		private void TrackReward(int tier, bool premium, LogicArrayList<LogicDataSlot> rewards)
		{
			LogicDataSlot reward = GetReward(tier, premium);

			if (!HasClaimedReward(tier, premium) && reward?.GetData() != null && reward.GetData().GetDataType() != LogicDataType.VARIABLE)
			{
				rewards.Add(reward.Clone());
			}
		}

		/// <returns>The score of the first tier that the player did not reach, or -1.</returns>
		public int GetNextTierScore()
		{
			for (int i = 0; i < m_tierScores.Size(); i++)
			{
				if (m_score < m_tierScores[i])
				{
					return m_tierScores[i];
				}
			}

			return -1;
		}

		private LogicDataSlot GetReward(int tier, bool premium)
		{
			return premium ? m_premiumTierRewards[tier] : m_freeTierRewards[tier];
		}

		private LogicArrayList<int> GetClaimedRewards(bool premium)
		{
			return premium ? m_premiumRewards : m_freeRewards;
		}

		public bool HasClaimedReward(int tier, bool premium)
		{
			return GetClaimedRewards(premium).IndexOf(tier) != -1;
		}

		public bool HasUnlockedReward(int tier, bool premium)
		{
			if (tier >= m_tierScores.Size())
			{
				Debugger.Error("Event track has no tier " + tier);
				return false;
			}

			return (!premium || m_premium) && m_tierScores[tier] <= m_score;
		}

		public bool CanClaimReward(int tier, bool premium, bool alternative)
		{
			return !HasClaimedReward(tier, premium) && HasUnlockedReward(tier, premium) && GetReward(tier, premium) != null &&
				   IsRewardClaimable(GetReward(tier, premium), alternative);
		}

		/// <param name="alternative">Takes gems for the part that does not fit.</param>
		private bool IsRewardClaimable(LogicDataSlot reward, bool alternative)
		{
			LogicData data = reward.GetData();

			if (alternative)
			{
				return LogicProgressTrackEventManager.HasGemAlternative(data);
			}

			int count = GetScaledCount(reward);

			switch (data.GetDataType())
			{
				case LogicDataType.CHARACTER:
				case LogicDataType.SPELL:
				case LogicDataType.SUPER_LICENCE:
					return !m_eventTrackFinished;
				case LogicDataType.VARIABLE:
				case LogicDataType.SKIN:
				case LogicDataType.VILLAGE_BACKGROUND:
				case LogicDataType.BUILDING_PART:
				case LogicDataType.CONSUMABLE:
				case LogicDataType.RANDOM_REWARD_POOL:
					return true;
				case LogicDataType.BOOSTER:
					return m_avatar.GetBoosterCount((LogicBoosterData)data) + count <= ((LogicBoosterData)data).GetMaxItems();
				case LogicDataType.RESOURCE:
					LogicResourceData resourceData = (LogicResourceData)data;

					return resourceData.IsPremiumCurrency() || resourceData.IsUncapped() ||
						   CanStoreResource(resourceData) && count <= m_avatar.GetUnusedResourceCap(resourceData);
				case LogicDataType.DECO:
					LogicDecoData decoData = (LogicDecoData)data;
					return m_level.GetPurchasedDecoCountPerData(decoData, decoData.GetVillageType()) < decoData.GetMaxCount();
				default:
					return false;
			}
		}

		private static bool HasGemAlternative(LogicData data)
		{
			return data.GetDataType() == LogicDataType.BOOSTER || data.GetDataType() == LogicDataType.RESOURCE;
		}

		/// <summary>The Builder Base needs its second hall before it can store something.</summary>
		private bool CanStoreResource(LogicResourceData data)
		{
			return data.GetVillageType() != 1 || m_avatar.GetVillage2TownHallLevel() >= 1;
		}

		/// <summary>The part of a reward that the town hall of the start of the event gets, in percent.</summary>
		private int GetRewardScaleFactor(LogicData data)
		{
			if (m_activeEvent == null || !m_activeEvent.IsResourceScalingEnabled() || !(data is LogicResourceData resourceData) ||
				resourceData.IsPremiumCurrency() || resourceData.IsUncapped() || resourceData.IsCapitalResource())
			{
				return 100;
			}

			return resourceData.GetVillageType() == 1
				? LogicDataTables.GetTownHallLevel(m_eventStartBHLevel).GetResourceScalingPercentage2()
				: LogicDataTables.GetTownHallLevel(m_eventStartTHLevel).GetResourceScalingPercentage();
		}

		private int GetScaledCount(LogicDataSlot reward)
		{
			return GetRewardScaleFactor(reward.GetData()) * reward.GetCount() / 100;
		}

		/// <summary>The part of a reward that the player has room for.</summary>
		private int GetFittingCount(LogicDataSlot reward)
		{
			if (reward.GetData() is LogicBoosterData boosterData)
			{
				return LogicMath.Max(LogicMath.Min(boosterData.GetMaxItems() - m_avatar.GetBoosterCount(boosterData), reward.GetCount()), 0);
			}

			if (reward.GetData() is LogicResourceData resourceData)
			{
				if (resourceData.IsPremiumCurrency() || resourceData.IsUncapped())
				{
					return reward.GetCount();
				}

				return CanStoreResource(resourceData) ? LogicMath.Max(m_avatar.GetUnusedResourceCap(resourceData), 0) : 0;
			}

			return 0;
		}

		/// <summary>The gems for a part of a reward: a fixed price per booster, or the part of the price of all the resources.</summary>
		private static int GetAlternativeDiamonds(LogicData data, int count, int totalCount)
		{
			if (data is LogicBoosterData boosterData)
			{
				return boosterData.GetDiamondValue() * count;
			}

			// Native divides by 0 without an error, which gives 0.
			int percentage = totalCount != 0 ? 100 * count / totalCount : 0;
			return LogicMath.Max(LogicDataTables.GetGlobals().GetBattlePassResourceRewardAltGems() * percentage / 100, 1);
		}

		public bool ClaimReward(int tier, bool premium, bool alternative)
		{
			if (!CanClaimReward(tier, premium, alternative))
			{
				return false;
			}

			LogicDataSlot reward = GetReward(tier, premium);

			if (!alternative || IsRewardClaimable(reward, false))
			{
				DeliverReward(reward, 0, premium);
			}
			else
			{
				int count = GetScaledCount(reward);
				int fittingCount = GetFittingCount(reward);

				if (fittingCount >= 1)
				{
					DeliverReward(reward, fittingCount, premium);
				}

				AddDiamonds(LogicProgressTrackEventManager.GetAlternativeDiamonds(reward.GetData(), count - fittingCount, count), premium);
			}

			GetClaimedRewards(premium).Add(tier);
			TrackRewardsNeedingAutoClaimAtEventEnd();

			return true;
		}

		private void AddDiamonds(int count, bool premium)
		{
			if (premium)
			{
				m_avatar.AddPaidDiamonds(count);
			}
			else
			{
				m_avatar.AddFreeDiamonds(count, LogicProgressTrackEventManager.FREE_DIAMOND_REASON);
			}
		}

		/// <param name="count">0 for the whole reward.</param>
		private void DeliverReward(LogicDataSlot reward, int count, bool premium)
		{
			LogicData data = reward.GetData();

			if (count <= 0)
			{
				count = GetScaledCount(reward);
			}

			switch (data.GetDataType())
			{
				case LogicDataType.CHARACTER:
				case LogicDataType.SPELL:
					break;
				case LogicDataType.RESOURCE:
				case LogicDataType.BOOSTER:
					if (data == LogicDataTables.GetDiamondsData())
					{
						AddDiamonds(count, premium);
					}
					else if (data == LogicDataTables.GetCapitalResourceData())
					{
						m_avatar.AddCapitalResource(count);
					}
					else
					{
						m_avatar.CommodityCountChangeHelper(0, data, count);
					}

					break;
				case LogicDataType.VARIABLE:
					m_avatar.SetVariable((LogicVariableData)data, count);
					AutoClaimRedundantRewards(reward);
					break;
				case LogicDataType.DECO:
					LogicDecoData decoData = (LogicDecoData)data;
					int decoCount = LogicMath.Min(decoData.GetMaxCount() - m_level.GetPurchasedDecoCountPerData(decoData, decoData.GetVillageType()), count);

					for (int i = 0; i < decoCount; i++)
					{
						m_level.AddUnplacedBuilding(new LogicDataSlot(decoData, 0));
					}

					break;
				case LogicDataType.SKIN:
					m_level.AddSkin((LogicSkinData)data);
					break;
				case LogicDataType.SUPER_LICENCE:
					LogicSuperLicenceData licence = (LogicSuperLicenceData)data;
					LogicSuperLicencesManager superLicencesManager = m_level.GetSuperLicencesManager();

					m_avatar.SetVariableById(LogicProgressTrackEventManager.BOOSTED_TROOP_VARIABLE, licence.GetReplacement().GetGlobalID());

					if (superLicencesManager.HasActiveLicence(licence))
					{
						superLicencesManager.RemoveLicence(licence);
					}

					break;
				case LogicDataType.VILLAGE_BACKGROUND:
					m_level.AddVillageBackground((LogicVillageBackgroundData)data);
					break;
				case LogicDataType.BUILDING_PART:
					m_avatar.SetBuildingPartOwned((LogicBuildingPartData)data, true);
					m_avatar.GetChangeListener().CommodityCountChanged(0, data, 1);
					break;
				case LogicDataType.CONSUMABLE:
					m_level.GetIntermediateStorageManager().AddToIntermediateStorage(data, reward.GetCount(), GetCurrentTime() + LogicProgressTrackEventManager.DAY,
																						 LogicProgressTrackEventManager.STORAGE_SOURCE);
					break;
				case LogicDataType.RANDOM_REWARD_POOL:
					m_level.GetRewardBoxManager().GiveBox(data.GetName(), count, m_activeEvent != null ? m_activeEvent.GetId() : -1,
															   m_activeEvent != null ? m_activeEvent.GetVariantId() : 0, 0,
															   LogicProgressTrackEventManager.REWARD_BOX_SOURCE);
					break;
				default:
					Debugger.Warning("LogicProgressTrackEventManager::deliverReward unhandled reward type " + (int)data.GetDataType());
					break;
			}
		}

		/// <summary>A better perk claims the weaker ones that the player left open.</summary>
		private void AutoClaimRedundantRewards(LogicDataSlot reward)
		{
			for (int i = 0; i < m_tierScores.Size() && m_tierScores[i] <= m_score; i++)
			{
				AutoClaimRedundantReward(i, false, reward);

				if (m_premium)
				{
					AutoClaimRedundantReward(i, true, reward);
				}
			}
		}

		private void AutoClaimRedundantReward(int tier, bool premium, LogicDataSlot reward)
		{
			LogicDataSlot tierReward = GetReward(tier, premium);

			if (tierReward != null && tierReward.GetData() == reward.GetData() && tierReward.GetCount() < reward.GetCount() && !HasClaimedReward(tier, premium))
			{
				GetClaimedRewards(premium).Add(tier);
			}
		}

		/// <summary>Gives a reward at the end of the event, with gems for the part that does not fit.</summary>
		private void AddAutoClaimReward(LogicDataSlot reward, bool premium)
		{
			int count = GetScaledCount(reward);

			if (LogicProgressTrackEventManager.HasGemAlternative(reward.GetData()))
			{
				int fittingCount = GetFittingCount(reward);

				if (count > fittingCount)
				{
					DeliverReward(new LogicDataSlot(LogicDataTables.GetDiamondsData(),
														 LogicProgressTrackEventManager.GetAlternativeDiamonds(reward.GetData(), count - fittingCount, count)), 0, premium);
					count = fittingCount;
				}
			}

			if (count >= 1)
			{
				DeliverReward(reward, count, premium);
			}
		}

		public bool HasClaimedAllExtraTokens()
		{
			return m_extraTokensClaimed >= m_extraTokenResourceCosts.Size();
		}

		/// <summary>The event resource above the last tier pays for more tokens.</summary>
		public bool CanClaimExtraTokens()
		{
			int resourceCount = m_avatar.GetResourceCount(LogicDataTables.GetSourElixirData());
			return resourceCount - GetEventCompletionScore() >= (HasClaimedAllExtraTokens() ? 0 : m_extraTokenResourceCosts[m_extraTokensClaimed]);
		}

		public bool ClaimExtraTokens()
		{
			if (!CanClaimExtraTokens())
			{
				return false;
			}

			m_extraTokensClaimed += 1;
			m_avatar.CommodityCountChangeHelper(0, LogicDataTables.GetEventTokenData(), m_extraTokenRewardAmount);

			return true;
		}

		public void Tick()
		{
			if (m_avatar == null || m_level.GetState() != 1)
			{
				return;
			}

			if (m_trackEndNotification)
			{
				m_trackEndNotification = false;
				m_trackEndNotificationTimestamp = 0;
			}

			if (m_eventEndNotification)
			{
				m_eventEndNotification = false;
				m_eventEndNotificationGold = 0;
				m_eventEndNotificationTimestamp = 0;
			}

			if (m_activeEvent == null)
			{
				return;
			}

			int score = m_avatar.GetResourceCount(LogicDataTables.GetSourElixirData());

			if (m_score != score)
			{
				m_score = score;
				TrackRewardsNeedingAutoClaimAtEventEnd();
			}

			int currentTime = GetCurrentTime();

			if (!m_activeEvent.IsActiveForPlayer(currentTime, m_level.GetTownHallLevel(0)))
			{
				EndEvent();
			}
			else if (!m_eventTrackFinished && currentTime >= m_activeEvent.GetProgressTrackEndTime())
			{
				FinishEventTrack();
			}
		}

		public void LoadingFinished(LogicCalendar calendar, int timestamp)
		{
			LogicAvatar homeOwnerAvatar = m_level.GetHomeOwnerAvatar();

			m_avatar = homeOwnerAvatar.IsClientAvatar() ? (LogicClientAvatar)homeOwnerAvatar : null;
			m_calendar = calendar;

			bool homeState = m_level.GetState() == 1;
			int eventId = m_avatar != null ? m_avatar.GetVariableById(LogicProgressTrackEventManager.EVENT_VARIABLE) : 0;

			if (eventId == 0)
			{
				RemoveEventTombstones();

				if (m_avatar != null && homeState)
				{
					m_avatar.SetVariableById(LogicProgressTrackEventManager.BOOSTED_TROOP_VARIABLE, 0);
				}

				return;
			}

			if (homeState || m_version == 0)
			{
				if (m_eventTrackFinished)
				{
					m_avatar.SetVariableById(LogicProgressTrackEventManager.EVENT_FINISHED_VARIABLE, 1);
				}

				m_activeEvent = LogicProgressTrackEventManager.FindEventById(calendar, eventId);

				if (m_activeEvent != null && m_activeEvent.IsActive(timestamp))
				{
					CacheEventData(m_activeEvent);
					CheckActivePerksMatchEvent();
					TrackRewardsNeedingAutoClaimAtEventEnd();
				}

				if (m_eventEndTimestamp < timestamp)
				{
					EndEvent();
				}
				else if (m_trackEndTimestamp < timestamp && !m_eventTrackFinished)
				{
					FinishEventTrack();
				}
			}

			if (homeState)
			{
				if (m_eventStartTHLevel == 0)
				{
					m_eventStartTHLevel = m_avatar.GetTownHallLevel();
				}

				if (m_eventStartBHLevel == 0)
				{
					m_eventStartBHLevel = m_avatar.GetVillage2TownHallLevel();
				}
			}
		}

		/// <summary>The perks follow the claimed rewards, also when the event changed.</summary>
		private void CheckActivePerksMatchEvent()
		{
			LogicArrayList<LogicVariableData> perks = LogicVariableData.GetAllProgressTrackEventPerkData();

			for (int i = 0; i < perks.Size(); i++)
			{
				int count = 0;

				for (int j = 0; j < m_tierScores.Size(); j++)
				{
					count = LogicMath.Max(count, LogicMath.Max(GetClaimedPerkCount(j, false, perks[i]), GetClaimedPerkCount(j, true, perks[i])));
				}

				if (m_avatar.GetVariable(perks[i]) != count)
				{
					m_avatar.SetVariable(perks[i], count);
				}
			}
		}

		private int GetClaimedPerkCount(int tier, bool premium, LogicVariableData perk)
		{
			LogicDataSlot reward = GetReward(tier, premium);
			return reward != null && reward.GetData() == perk && HasClaimedReward(tier, premium) ? reward.GetCount() : 0;
		}

		/// <summary>The super troop that the player claimed on the track trains faster.</summary>
		public int ScaleTrainingTime(LogicCombatItemData data, int trainingTime)
		{
			return IsEventTrackActive() && m_activeEvent.IsFreeSuperLicenceGrantedForCombatItem(data, m_level)
				? (100 - m_activeEvent.GetFreeSuperTroopTrainingBoostPct()) * trainingTime / 100
				: trainingTime;
		}

		/// <summary>The event resource that comes by itself, up to a maximum. A player who never collected it finds the maximum.</summary>
		private int GetPassiveEventResourceAvailableForCollecting(long timestamp)
		{
			if (!IsEventTrackActive())
			{
				return 0;
			}

			long seconds = timestamp - m_resourceLastCollected;
			int resourcePerDay = m_activeEvent.GetPassiveEventResourcePerDay();
			int maxResource = m_activeEvent.GetPassiveEventResourceMax();

			if (resourcePerDay < 1 || maxResource < 1 || seconds < 1)
			{
				return 0;
			}

			long resourceCount = seconds * resourcePerDay / LogicProgressTrackEventManager.DAY;
			return resourceCount < maxResource ? (int)resourceCount : maxResource;
		}

		public bool CanCollectPassiveEventResource()
		{
			return m_avatar != null && GetPassiveEventResourceAvailableForCollecting(GetCurrentTime()) > 0;
		}

		public int CollectPassiveEventResource()
		{
			if (!CanCollectPassiveEventResource())
			{
				return 0;
			}

			int currentTime = GetCurrentTime();
			int count = GetPassiveEventResourceAvailableForCollecting(currentTime);

			m_resourceLastCollected = currentTime;
			m_avatar.CommodityCountChangeHelper(0, LogicDataTables.GetSourElixirData(), count);

			return count;
		}

		public void Load(LogicJSONObject jsonObject)
		{
			m_extraTokenRewardAmount = LogicJSONHelper.GetInt(jsonObject, "m_extraTokenRewardAmount", 0);
			LogicJSONHelper.CopyIntArray(jsonObject.GetJSONArray("m_extraTokenResourceCosts"), m_extraTokenResourceCosts, 0);
			m_cachedActiveEventId = LogicJSONHelper.GetInt(jsonObject, "m_cachedActiveEventId", 0);
			m_debugUnlockAllCombatItems = LogicJSONHelper.GetBool(jsonObject, "m_debugUnlockAllCombatItems");
			m_resourceLastCollected = LogicJSONHelper.GetLong(jsonObject, "resLastCollected", 0);
			m_version = LogicJSONHelper.GetInt(jsonObject, "version", 0);
			m_eventStartTHLevel = LogicJSONHelper.GetInt(jsonObject, "m_eventStartTHLevel", 0);
			m_eventStartBHLevel = LogicJSONHelper.GetInt(jsonObject, "m_eventStartBHLevel", 0);
			m_premium = jsonObject.Get("premium") != null;
			m_score = LogicJSONHelper.GetInt(jsonObject, "score", 0);
			m_lastSeenScore = LogicJSONHelper.GetInt(jsonObject, "lastSeenScore", 0);
			m_eventEndTimestamp = LogicJSONHelper.GetInt(jsonObject, "eventEnd", 0);
			m_trackEndTimestamp = LogicJSONHelper.GetInt(jsonObject, "trackEnd", 0);
			m_seenEventStart = LogicJSONHelper.GetBool(jsonObject, "seen_event_start");
			// The game saves this flag twice and the second key wins.
			m_eventTrackFinished = LogicJSONHelper.GetBool(jsonObject, "track_over");
			m_extraTokensClaimed = LogicJSONHelper.GetInt(jsonObject, "extra_tokens_claimed", 0);
			m_lastPremiumEnded = LogicJSONHelper.GetInt(jsonObject, "lastPremiumEnded", 0);
			LogicJSONHelper.CopyIntArray(jsonObject.GetJSONArray("free_rewards"), m_freeRewards);
			LogicJSONHelper.CopyIntArray(jsonObject.GetJSONArray("premium_rewards"), m_premiumRewards);
			LogicJSONHelper.CopyIntArray(jsonObject.GetJSONArray("tier_scores"), m_tierScores);
			LogicDataSlot.ReadFromJSON(jsonObject.GetJSONArray("event_end_rewards"), m_eventEndRewards);
			LogicDataSlot.ReadFromJSON(jsonObject.GetJSONArray("event_end_rewards_premium"), m_eventEndRewardsPremium);
			LogicDataSlot.ReadFromJSON(jsonObject.GetJSONArray("free_tier_rewards"), m_freeTierRewards);
			LogicDataSlot.ReadFromJSON(jsonObject.GetJSONArray("premium_tier_rewards"), m_premiumTierRewards);
			m_trackEndNotification = LogicJSONHelper.GetBool(jsonObject, "track_notif");
			m_trackEndDecoNotification = LogicJSONHelper.GetBool(jsonObject, "track_notif_deco");
			m_trackEndNotificationTimestamp = LogicJSONHelper.GetInt(jsonObject, "track_notif_time", 0);
			m_eventEndNotification = LogicJSONHelper.GetBool(jsonObject, "end_notif");
			m_eventEndNotificationGold = LogicJSONHelper.GetInt(jsonObject, "end_notif_gold", 0);
			m_eventEndNotificationTimestamp = LogicJSONHelper.GetInt(jsonObject, "end_notif_time", 0);
		}

		public LogicJSONObject Save()
		{
			LogicJSONObject jsonObject = new LogicJSONObject();

			jsonObject.Put("m_extraTokenRewardAmount", new LogicJSONNumber(m_extraTokenRewardAmount));

			if (m_extraTokenResourceCosts.Size() > 0)
			{
				jsonObject.Put("m_extraTokenResourceCosts", LogicJSONHelper.CreateJSONArray(m_extraTokenResourceCosts));
			}

			jsonObject.Put("m_cachedActiveEventId", new LogicJSONNumber(m_cachedActiveEventId));
			jsonObject.Put("m_eventTrackFinished", new LogicJSONBoolean(m_eventTrackFinished));
			jsonObject.Put("m_debugUnlockAllCombatItems", new LogicJSONBoolean(m_debugUnlockAllCombatItems));
			LogicJSONHelper.SetLong(jsonObject, "resLastCollected", m_resourceLastCollected);
			jsonObject.Put("version", new LogicJSONNumber(m_version));
			jsonObject.Put("m_eventStartTHLevel", new LogicJSONNumber(m_eventStartTHLevel));
			jsonObject.Put("m_eventStartBHLevel", new LogicJSONNumber(m_eventStartBHLevel));
			SaveCustom(jsonObject);

			return jsonObject;
		}

		private void SaveCustom(LogicJSONObject jsonObject)
		{
			if (m_premium)
			{
				jsonObject.Put("premium", new LogicJSONBoolean(true));
			}

			if (m_score != 0)
			{
				jsonObject.Put("score", new LogicJSONNumber(m_score));
			}

			if (m_lastSeenScore != 0)
			{
				jsonObject.Put("lastSeenScore", new LogicJSONNumber(m_lastSeenScore));
			}

			if (m_eventEndTimestamp != 0)
			{
				jsonObject.Put("eventEnd", new LogicJSONNumber(m_eventEndTimestamp));
			}

			if (m_trackEndTimestamp != 0)
			{
				jsonObject.Put("trackEnd", new LogicJSONNumber(m_trackEndTimestamp));
			}

			if (m_seenEventStart)
			{
				jsonObject.Put("seen_event_start", new LogicJSONBoolean(true));
			}

			if (m_eventTrackFinished)
			{
				jsonObject.Put("track_over", new LogicJSONBoolean(true));
			}

			if (m_extraTokensClaimed != 0)
			{
				jsonObject.Put("extra_tokens_claimed", new LogicJSONNumber(m_extraTokensClaimed));
			}

			jsonObject.Put("free_rewards", LogicJSONHelper.CreateJSONArray(m_freeRewards));
			jsonObject.Put("premium_rewards", LogicJSONHelper.CreateJSONArray(m_premiumRewards));

			if (m_lastPremiumEnded != 0)
			{
				jsonObject.Put("lastPremiumEnded", new LogicJSONNumber(m_lastPremiumEnded));
			}

			if (m_tierScores.Size() > 0)
			{
				jsonObject.Put("tier_scores", LogicJSONHelper.CreateJSONArray(m_tierScores));
			}

			if (m_eventEndRewards.Size() > 0)
			{
				jsonObject.Put("event_end_rewards", LogicProgressTrackEventManager.SaveRewards(m_eventEndRewards));
			}

			if (m_eventEndRewardsPremium.Size() > 0)
			{
				jsonObject.Put("event_end_rewards_premium", LogicProgressTrackEventManager.SaveRewards(m_eventEndRewardsPremium));
			}

			if (m_freeTierRewards.Size() > 0)
			{
				jsonObject.Put("free_tier_rewards", LogicProgressTrackEventManager.SaveRewards(m_freeTierRewards));
			}

			if (m_premiumTierRewards.Size() > 0)
			{
				jsonObject.Put("premium_tier_rewards", LogicProgressTrackEventManager.SaveRewards(m_premiumTierRewards));
			}

			if (m_trackEndNotification)
			{
				jsonObject.Put("track_notif", new LogicJSONBoolean(true));
			}

			if (m_trackEndDecoNotification)
			{
				jsonObject.Put("track_notif_deco", new LogicJSONBoolean(true));
			}

			if (m_trackEndNotificationTimestamp != 0)
			{
				jsonObject.Put("track_notif_time", new LogicJSONNumber(m_trackEndNotificationTimestamp));
			}

			if (m_eventEndNotification)
			{
				jsonObject.Put("end_notif", new LogicJSONBoolean(true));
			}

			if (m_eventEndNotificationGold != 0)
			{
				jsonObject.Put("end_notif_gold", new LogicJSONNumber(m_eventEndNotificationGold));
			}

			if (m_eventEndNotificationTimestamp != 0)
			{
				jsonObject.Put("end_notif_time", new LogicJSONNumber(m_eventEndNotificationTimestamp));
			}
		}

		/// <summary>A tier without a reward becomes an empty object.</summary>
		private static LogicJSONArray SaveRewards(LogicArrayList<LogicDataSlot> rewards)
		{
			LogicJSONArray rewardArray = new LogicJSONArray(rewards.Size());

			for (int i = 0; i < rewards.Size(); i++)
			{
				LogicJSONObject rewardObject = new LogicJSONObject();

				rewards[i]?.WriteToJSON(rewardObject);
				rewardArray.Add(rewardObject);
			}

			return rewardArray;
		}
	}
}