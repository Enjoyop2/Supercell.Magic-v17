using Supercell.Magic.Logic.Avatar;
using Supercell.Magic.Logic.Calendar;
using Supercell.Magic.Logic.Data;
using Supercell.Magic.Logic.Helper;
using Supercell.Magic.Logic.Level;
using Supercell.Magic.Logic.Util;
using Supercell.Magic.Titan.Debug;
using Supercell.Magic.Titan.Json;
using Supercell.Magic.Titan.Math;
using Supercell.Magic.Titan.Util;

namespace Supercell.Magic.Logic.Manager
{
	/// <summary>v17.360.13 LogicEventManagerBase: what the player bought, saw and claimed in an event with a free and a premium track.</summary>
	public abstract class LogicEventManagerBase
	{
		protected readonly LogicLevel m_level;

		protected LogicClientAvatar m_avatar;
		protected LogicCalendarEvent m_event;

		protected bool m_premiumPurchased;
		protected bool m_hasSeenEventStart;

		private readonly LogicArrayList<int> m_claimedFreeRewards = new LogicArrayList<int>();
		private readonly LogicArrayList<int> m_claimedPremiumRewards = new LogicArrayList<int>();
		private readonly LogicArrayList<LogicDataSlot> m_eventEndRewardsFree = new LogicArrayList<LogicDataSlot>();
		private readonly LogicArrayList<LogicDataSlot> m_eventEndRewardsPremium = new LogicArrayList<LogicDataSlot>();

		protected LogicEventManagerBase(LogicLevel level)
		{
			m_level = level;
		}

		protected abstract int GetEventType();
		protected abstract int GetEventVariableId();
		protected abstract LogicArrayList<LogicDataSlot> GetFreeRewards();
		protected abstract LogicArrayList<LogicDataSlot> GetPremiumRewards();
		protected abstract void UpdateEvent();

		public virtual bool HasUnlockedReward(int index, bool premium)
		{
			return false;
		}

		/// <summary>The reason for free gems, for the server.</summary>
		protected virtual int GetDiamondSource()
		{
			return -1;
		}

		protected int GetCurrentTime()
		{
			return m_level.GetGameMode().GetCurrentTime();
		}

		public void DebugGivePass()
		{
			m_premiumPurchased = true;
		}

		public LogicCalendarEvent GetEvent()
		{
			return m_event;
		}

		public bool HasSeenEventStart()
		{
			return m_hasSeenEventStart;
		}

		public void SetSeenEventStart(bool value)
		{
			m_hasSeenEventStart = value;
		}

		public bool IsEventActive()
		{
			return m_event != null && m_event.IsActive(GetCurrentTime());
		}

		public bool IsParticipatingInEvent()
		{
			return m_event != null && m_avatar.GetVariableById(GetEventVariableId()) >= 0;
		}

		protected virtual bool IsActiveForPlayer(LogicCalendarEvent calendarEvent)
		{
			return calendarEvent.IsActive(GetCurrentTime());
		}

		public virtual void LoadingFinished()
		{
			LogicAvatar homeOwnerAvatar = m_level.GetHomeOwnerAvatar();

			m_avatar = homeOwnerAvatar.IsClientAvatar() ? (LogicClientAvatar)homeOwnerAvatar : null;

			if (m_level.GetState() != 1)
			{
				return;
			}

			LogicCalendarEvent calendarEvent = m_level.GetCalendar().GetFirstActiveCalendarEventOfType(GetEventType());

			if (calendarEvent == null || !calendarEvent.IsActive(GetCurrentTime()) || !IsActiveForPlayer(calendarEvent))
			{
				EndEvent();
				return;
			}

			int eventId = m_avatar.GetVariableById(GetEventVariableId());

			if (eventId == calendarEvent.GetId())
			{
				m_event = calendarEvent;
			}
			else
			{
				if (eventId >= 0)
				{
					EndEvent();
				}

				StartEvent(calendarEvent);
			}

			UpdateEvent();
		}

		public virtual void Tick()
		{
			if (IsParticipatingInEvent() && !IsEventActive())
			{
				EndEvent();
			}

			LogicCalendarEvent calendarEvent = m_level.GetCalendar().GetFirstActiveCalendarEventOfType(GetEventType());

			if (!IsParticipatingInEvent() && calendarEvent != null && IsActiveForPlayer(calendarEvent) && m_level.GetState() == 1 &&
				m_avatar != null && m_avatar.GetVariableById(GetEventVariableId()) != calendarEvent.GetId() && calendarEvent.IsActive(GetCurrentTime()))
			{
				StartEvent(calendarEvent);
			}
		}

		protected virtual void StartEvent(LogicCalendarEvent calendarEvent)
		{
			m_event = calendarEvent;
			m_avatar.SetVariableById(GetEventVariableId(), calendarEvent.GetId());
			m_premiumPurchased = false;
			m_hasSeenEventStart = false;
			m_claimedFreeRewards.Clear();
			m_claimedPremiumRewards.Clear();
		}

		/// <summary>The player gets the rewards that he left open.</summary>
		protected virtual void EndEvent()
		{
			for (int i = 0; i < m_eventEndRewardsFree.Size(); i++)
			{
				AutoClaimReward(m_eventEndRewardsFree[i]);
			}

			m_eventEndRewardsFree.Clear();

			for (int i = 0; i < m_eventEndRewardsPremium.Size(); i++)
			{
				AutoClaimReward(m_eventEndRewardsPremium[i]);
			}

			m_eventEndRewardsPremium.Clear();
			m_event = null;
			m_avatar.SetVariableById(GetEventVariableId(), -1);
		}

		private LogicArrayList<LogicDataSlot> GetRewards(bool premium)
		{
			return premium ? GetPremiumRewards() : GetFreeRewards();
		}

		private LogicArrayList<int> GetClaimedRewards(bool premium)
		{
			return premium ? m_claimedPremiumRewards : m_claimedFreeRewards;
		}

		public LogicDataSlot GetReward(int index, bool premium)
		{
			return GetRewards(premium)[index];
		}

		public virtual bool HasClaimedReward(int index, bool premium)
		{
			return GetClaimedRewards(premium).IndexOf(index) != -1;
		}

		/// <param name="alternative">Takes gems for the part that does not fit.</param>
		public virtual bool CanClaimReward(int index, bool premium, bool alternative)
		{
			if (!HasUnlockedReward(index, premium) || HasClaimedReward(index, premium))
			{
				return false;
			}

			LogicDataSlot reward = GetReward(index, premium);

			if (reward?.GetData() == null)
			{
				return false;
			}

			LogicData data = reward.GetData();

			if (alternative)
			{
				return LogicEventManagerBase.HasGemAlternative(data);
			}

			switch (data.GetDataType())
			{
				case LogicDataType.CHARACTER:
				case LogicDataType.SPELL:
				case LogicDataType.VARIABLE:
				case LogicDataType.SKIN:
				case LogicDataType.SUPER_LICENCE:
				case LogicDataType.VILLAGE_BACKGROUND:
				case LogicDataType.BUILDING_PART:
				case LogicDataType.CHARACTER_ITEM:
					return true;
				case LogicDataType.BOOSTER:
					return m_avatar.GetBoosterCount((LogicBoosterData)data) + reward.GetCount() <= ((LogicBoosterData)data).GetMaxItems();
				case LogicDataType.RESOURCE:
					LogicResourceData resourceData = (LogicResourceData)data;
					return resourceData.IsPremiumCurrency() || resourceData.IsUncapped() ||
						   CanStoreResource(resourceData) && reward.GetCount() <= m_avatar.GetUnusedResourceCap(resourceData);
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

		/// <summary>The part of a reward that the player has room for.</summary>
		private int GetFittingCount(LogicDataSlot reward)
		{
			int unusedCap = 0;

			if (reward.GetData() is LogicBoosterData boosterData)
			{
				unusedCap = boosterData.GetMaxItems() - m_avatar.GetBoosterCount(boosterData);
			}
			else if (reward.GetData() is LogicResourceData resourceData)
			{
				if (resourceData.IsPremiumCurrency() || resourceData.IsUncapped())
				{
					return reward.GetCount();
				}

				if (CanStoreResource(resourceData))
				{
					unusedCap = m_avatar.GetUnusedResourceCap(resourceData);
				}
			}

			return LogicMath.Clamp(unusedCap, 0, reward.GetCount());
		}

		/// <summary>The gems for a part of a reward: a fixed price per booster, or the part of the price of all the resources.</summary>
		private static int GetAlternativeDiamonds(LogicDataSlot reward, int count)
		{
			if (reward.GetData() is LogicBoosterData boosterData)
			{
				return boosterData.GetDiamondValue() * count;
			}

			// Native divides by 0 without an error, which gives 0.
			int percentage = reward.GetCount() != 0 ? 100 * count / reward.GetCount() : 0;
			return LogicMath.Max(LogicDataTables.GetGlobals().GetBattlePassResourceRewardAltGems() * percentage / 100, 1);
		}

		public virtual bool ClaimReward(int index, bool premium, bool alternative)
		{
			if (!CanClaimReward(index, premium, alternative))
			{
				return false;
			}

			LogicDataSlot reward = GetReward(index, premium);

			if (alternative && !CanClaimReward(index, premium, false))
			{
				int fittingCount = GetFittingCount(reward);

				if (fittingCount >= 1)
				{
					DeliverReward(new LogicDataSlot(reward.GetData(), fittingCount), premium);
				}

				m_avatar.AddFreeDiamonds(LogicEventManagerBase.GetAlternativeDiamonds(reward, reward.GetCount() - fittingCount), GetDiamondSource());
			}
			else
			{
				DeliverReward(reward, premium);
			}

			GetClaimedRewards(premium).Add(index);
			TrackRewardsNeedingAutoClaimAtEventEnd(premium);

			return true;
		}

		/// <summary>Gives a reward at the end of the event, with gems for the part that does not fit.</summary>
		private void AutoClaimReward(LogicDataSlot reward)
		{
			int count = reward.GetCount();

			if (reward.GetData() != null && LogicEventManagerBase.HasGemAlternative(reward.GetData()))
			{
				int fittingCount = GetFittingCount(reward);

				if (count > fittingCount)
				{
					DeliverReward(new LogicDataSlot(LogicDataTables.GetDiamondsData(), LogicEventManagerBase.GetAlternativeDiamonds(reward, count - fittingCount)), false);
					count = fittingCount;
				}
			}

			if (count >= 1)
			{
				DeliverReward(new LogicDataSlot(reward.GetData(), count), false);
			}
		}

		private void DeliverReward(LogicDataSlot reward, bool premium)
		{
			LogicData data = reward.GetData();

			switch (data.GetDataType())
			{
				case LogicDataType.CHARACTER:
				case LogicDataType.SPELL:
				case LogicDataType.SUPER_LICENCE:
					break;
				case LogicDataType.RESOURCE:
				case LogicDataType.BOOSTER:
					if (data == LogicDataTables.GetDiamondsData())
					{
						m_avatar.AddFreeDiamonds(reward.GetCount(), GetDiamondSource());
					}
					else if (data == LogicDataTables.GetCapitalResourceData())
					{
						m_avatar.AddCapitalResource(reward.GetCount());
					}
					else
					{
						m_avatar.CommodityCountChangeHelper(0, data, reward.GetCount());
					}

					break;
				case LogicDataType.DECO:
					LogicDecoData decoData = (LogicDecoData)data;
					int decoCount = LogicMath.Min(decoData.GetMaxCount() - m_level.GetPurchasedDecoCountPerData(decoData, decoData.GetVillageType()), reward.GetCount());

					for (int i = 0; i < decoCount; i++)
					{
						m_level.AddUnplacedBuilding(new LogicDataSlot(decoData, 0));
					}

					break;
				case LogicDataType.VARIABLE:
					m_avatar.SetVariable((LogicVariableData)data, reward.GetCount());
					AutoClaimRedundantRewards(reward, premium);
					break;
				case LogicDataType.SKIN:
					m_level.AddSkin((LogicSkinData)data);
					break;
				case LogicDataType.VILLAGE_BACKGROUND:
					m_level.AddVillageBackground((LogicVillageBackgroundData)data);
					break;
				case LogicDataType.BUILDING_PART:
					m_avatar.SetBuildingPartOwned((LogicBuildingPartData)data, true);
					m_avatar.GetChangeListener().CommodityCountChanged(0, data, 1);
					break;
				case LogicDataType.CHARACTER_ITEM:
					m_avatar.CommodityCountChangeHelper(0, data, reward.GetCount());
					break;
				default:
					Debugger.Warning("LogicEventManager::deliverReward unhandled reward type " + (int)data.GetDataType());
					break;
			}
		}

		/// <summary>Keeps the open rewards in the save, because the event is gone from the calendar when it ends.</summary>
		/// <param name="premium">Native forgets the open premium rewards when the player claims a free one.</param>
		protected void TrackRewardsNeedingAutoClaimAtEventEnd(bool premium)
		{
			m_eventEndRewardsFree.Clear();
			m_eventEndRewardsPremium.Clear();

			for (int i = 0; i < GetFreeRewards().Size() && HasUnlockedReward(i, false); i++)
			{
				TrackReward(i, false, m_eventEndRewardsFree);

				if (premium && GetPremiumRewards() != null && GetPremiumRewards().Size() > 0)
				{
					TrackReward(i, true, m_eventEndRewardsPremium);
				}
			}
		}

		private void TrackReward(int index, bool premium, LogicArrayList<LogicDataSlot> rewards)
		{
			LogicDataSlot reward = GetReward(index, premium);

			if (!HasClaimedReward(index, premium) && reward?.GetData() != null && reward.GetData().GetDataType() != LogicDataType.VARIABLE)
			{
				rewards.Add(reward.Clone());
			}
		}

		/// <summary>A bigger perk makes the smaller ones of the event worthless.</summary>
		private void AutoClaimRedundantRewards(LogicDataSlot reward, bool premium)
		{
			for (int i = 0; i < GetFreeRewards().Size() && HasUnlockedReward(i, false); i++)
			{
				AutoClaimRedundantReward(i, false, reward);

				if (premium)
				{
					AutoClaimRedundantReward(i, true, reward);
				}
			}
		}

		private void AutoClaimRedundantReward(int index, bool premium, LogicDataSlot reward)
		{
			LogicDataSlot otherReward = GetReward(index, premium);

			if (otherReward != null && otherReward.GetData() == reward.GetData() && otherReward.GetCount() < reward.GetCount() && !HasClaimedReward(index, premium))
			{
				GetClaimedRewards(premium).Add(index);
			}
		}

		public virtual void Load(LogicJSONObject jsonObject)
		{
			m_premiumPurchased = LogicJSONHelper.GetBool(jsonObject, "m_premiumPurchased");
			m_hasSeenEventStart = LogicJSONHelper.GetBool(jsonObject, "m_hasSeenEventStart");
			LogicJSONHelper.CopyIntArray(jsonObject.GetJSONArray("m_claimedFreeRewards"), m_claimedFreeRewards, 0);
			LogicJSONHelper.CopyIntArray(jsonObject.GetJSONArray("m_claimedPremiumRewards"), m_claimedPremiumRewards, 0);
			LogicDataSlot.ReadFromJSON(jsonObject.GetJSONArray("event_end_rewards_free"), m_eventEndRewardsFree);
			LogicDataSlot.ReadFromJSON(jsonObject.GetJSONArray("event_end_rewards_premium"), m_eventEndRewardsPremium);
		}

		public LogicJSONObject Save()
		{
			LogicJSONObject jsonObject = new LogicJSONObject();

			jsonObject.Put("m_premiumPurchased", new LogicJSONBoolean(m_premiumPurchased));
			jsonObject.Put("m_hasSeenEventStart", new LogicJSONBoolean(m_hasSeenEventStart));

			if (m_claimedFreeRewards.Size() > 0)
			{
				jsonObject.Put("m_claimedFreeRewards", LogicJSONHelper.CreateJSONArray(m_claimedFreeRewards));
			}

			if (m_claimedPremiumRewards.Size() > 0)
			{
				jsonObject.Put("m_claimedPremiumRewards", LogicJSONHelper.CreateJSONArray(m_claimedPremiumRewards));
			}

			SaveCustom(jsonObject);

			return jsonObject;
		}

		protected virtual void SaveCustom(LogicJSONObject jsonObject)
		{
			if (m_eventEndRewardsFree.Size() > 0)
			{
				jsonObject.Put("event_end_rewards_free", LogicDataSlot.WriteToJSON(m_eventEndRewardsFree, false));
			}

			if (m_eventEndRewardsPremium.Size() > 0)
			{
				jsonObject.Put("event_end_rewards_premium", LogicDataSlot.WriteToJSON(m_eventEndRewardsPremium, false));
			}
		}
	}
}