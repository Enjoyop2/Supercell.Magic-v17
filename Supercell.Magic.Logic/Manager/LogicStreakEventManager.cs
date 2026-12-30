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
	/// <summary>v17.360.13 LogicStreakEventManager: the event that rewards attacks on days in a row.</summary>
	public class LogicStreakEventManager : LogicEventManagerBase
	{
		public const int TRANSITION_ADVANCED = 1;
		public const int TRANSITION_BROKEN = 2;

		public const int LEAGUE_BONUS_VARIABLE = 134;
		private const int EVENT_VARIABLE = 135;
		public const int GOLD_BANK_VARIABLE = 136;
		public const int ELIXIR_BANK_VARIABLE = 137;
		public const int DARK_ELIXIR_BANK_VARIABLE = 138;
		public const int BANK_MULTIPLIER_VARIABLE = 139;
		private const int TASK_REQUIREMENT_VARIABLE = 144;

		private int i_currentStreakTier;
		private int i_lastTierChangeAttackTimestamp;
		private int i_nextResetTime;
		private bool b_streakBroken;
		private int i_streakStartTime;
		private int i_tierUnlockOffset;
		private int i_streakStateTransition;
		private int i_nextUnlockTime;
		private int m_streakTaskUnlockSeen = -1;

		private readonly LogicArrayList<int> m_streakTiersRushed = new LogicArrayList<int>();
		private readonly LogicArrayList<int> m_claimedLeagueBonus = new LogicArrayList<int>();

		public LogicStreakEventManager(LogicLevel level) : base(level)
		{
		}

		protected override int GetEventType()
		{
			return LogicCalendarEventStreak.EVENT_TYPE;
		}

		protected override int GetEventVariableId()
		{
			return LogicStreakEventManager.EVENT_VARIABLE;
		}

		protected override LogicArrayList<LogicDataSlot> GetFreeRewards()
		{
			return GetStreakEvent()?.GetFreeRewards();
		}

		protected override LogicArrayList<LogicDataSlot> GetPremiumRewards()
		{
			return null;
		}

		private LogicCalendarEventStreak GetStreakEvent()
		{
			return (LogicCalendarEventStreak)m_event;
		}

		public int GetCurrentStreakTier()
		{
			return i_currentStreakTier;
		}

		protected override bool IsActiveForPlayer(LogicCalendarEvent calendarEvent)
		{
			return base.IsActiveForPlayer(calendarEvent) && m_level.GetTownHallLevel(0) + 1 >= ((LogicCalendarEventStreak)calendarEvent).GetMinTownHallLevel();
		}

		protected override void StartEvent(LogicCalendarEvent calendarEvent)
		{
			base.StartEvent(calendarEvent);
			ResetEventProgress();
			m_claimedLeagueBonus.Clear();
			i_nextUnlockTime = calendarEvent.GetEndTime();
		}

		protected override void EndEvent()
		{
			base.EndEvent();
			ResetEventProgress();
			i_nextUnlockTime = 0;
		}

		private void ResetEventProgress()
		{
			i_currentStreakTier = 0;
			i_lastTierChangeAttackTimestamp = 0;
			i_nextResetTime = 0;
			b_streakBroken = false;
			i_streakStartTime = 0;
			m_streakTiersRushed.Clear();
			m_avatar.SetVariableById(LogicStreakEventManager.LEAGUE_BONUS_VARIABLE, 0);
			m_avatar.SetVariableById(LogicStreakEventManager.TASK_REQUIREMENT_VARIABLE, -1);
		}

		public override void Tick()
		{
			if (m_level.GetState() != 1)
			{
				return;
			}

			base.Tick();

			if (m_event == null)
			{
				return;
			}

			// The attack screen shows the destruction that the next tier needs.
			m_avatar.SetVariableById(LogicStreakEventManager.TASK_REQUIREMENT_VARIABLE, !b_streakBroken && IsNextTierOpen(GetCurrentTime())
											  ? GetStreakEvent().GetStreakTierParameters()[i_currentStreakTier]
											  : -1);

			if (!b_streakBroken)
			{
				UpdateEvent();
			}
		}

		protected override void UpdateEvent()
		{
			if (i_nextResetTime < GetCurrentTime() && i_currentStreakTier >= 1)
			{
				b_streakBroken = true;
				i_streakStateTransition = LogicStreakEventManager.TRANSITION_BROKEN;
				ResetPerks();
			}
			else
			{
				CheckStreakTier();
			}
		}

		private void ResetPerks()
		{
			LogicArrayList<LogicVariableData> perks = LogicVariableData.GetAllStreakEventPerkData();

			for (int i = 0; i < perks.Size(); i++)
			{
				m_avatar.SetVariable(perks[i], 0);
			}
		}

		/// <summary>The last tier has no attack of its own: the ones before it lead there.</summary>
		private bool IsNextTierOpen(int timestamp)
		{
			if (i_currentStreakTier >= GetFreeRewards().Size() || i_currentStreakTier >= GetStreakEvent().GetStreakTierParameters().Size() - 1 ||
				i_streakStartTime > timestamp || m_event.GetEndTime() < timestamp || i_lastTierChangeAttackTimestamp >= timestamp)
			{
				return false;
			}

			return i_currentStreakTier < 1 ||
				   (i_nextUnlockTime <= timestamp || m_streakTiersRushed.IndexOf(i_currentStreakTier) != -1) && i_nextResetTime >= timestamp;
		}

		/// <summary>The best attack since the last tier moves the streak on, when it was good enough and not too early.</summary>
		public bool CheckStreakTier()
		{
			if (m_event == null)
			{
				return false;
			}

			int attackTime = (int)(m_avatar.GetBestHvAttackTimestamp() / 1000);

			if (!IsNextTierOpen(attackTime) || GetStreakEvent().GetStreakTierParameters()[i_currentStreakTier] > m_avatar.GetBestHvAttackDestructionPercentage())
			{
				return false;
			}

			i_lastTierChangeAttackTimestamp = attackTime;
			AdvanceStreak();

			return true;
		}

		// v17.360.13 LogicStreakEventManager::debugAdvanceStreak (0x100E2FA70).
		public void DebugAdvanceStreak()
		{
			AdvanceStreak();
			int bestAttack = m_level.GetPlayerAvatar().GetBestHvAttackDestructionPercentage();
			m_level.GetGameListener()?.HudPrint($"Current tier: {i_currentStreakTier}, Best atk %{bestAttack}", false);
		}

		private void AdvanceStreak()
		{
			if (GetTimeToUnlockSeconds() > 0)
			{
				return;
			}

			if (i_currentStreakTier == 0)
			{
				i_streakStartTime = GetCurrentTime();
			}

			i_currentStreakTier += 1;
			SetResetTime();
			m_avatar.GetChangeListener()?.Slot976(m_event.GetId(), m_event.GetVariantId(), 1, i_currentStreakTier, 0, 0);
			m_level.GetGameListener()?.ShowStreakProgressNotification();
			i_streakStateTransition = LogicStreakEventManager.TRANSITION_ADVANCED;
		}

		/// <summary>Each tier belongs to one cycle after the start. The next tier opens a cycle before the streak breaks.</summary>
		private void SetResetTime()
		{
			if (i_currentStreakTier == 0)
			{
				return;
			}

			int cycleDuration = GetCycleDuration();

			i_nextResetTime = i_currentStreakTier >= GetFreeRewards().Size()
				? m_event.GetEndTime()
				: i_streakStartTime + cycleDuration * (i_currentStreakTier + 1);
			m_avatar.GetChangeListener()?.Slot208();
			m_avatar.ResetBestHvAttack();
			i_lastTierChangeAttackTimestamp = 0;
			int currentTime = GetCurrentTime();
			i_nextUnlockTime = LogicMath.Min(currentTime + cycleDuration, i_nextResetTime - cycleDuration);
			m_avatar.GetChangeListener()?.Slot216(1000L * (i_nextUnlockTime - currentTime));
		}

		private int GetCycleDuration()
		{
			return 60 * GetStreakEvent().GetStreakCycleDurationMinutes();
		}

		public int GetTimeToUnlockSeconds()
		{
			return i_currentStreakTier == 0 || m_streakTiersRushed.IndexOf(i_currentStreakTier) != -1 ? 0 : i_nextUnlockTime - GetCurrentTime();
		}

		public int GetRushGemCost()
		{
			return LogicMath.Max(GetStreakEvent().GetRushGemCostPercent() * LogicGamePlayUtil.GetSpeedUpCost(GetTimeToUnlockSeconds(), 0, 0) / 100, 1);
		}

		/// <summary>Opens the next tier before its cycle starts.</summary>
		public void RushStreak()
		{
			if (i_currentStreakTier != 0 && i_currentStreakTier > (GetCurrentTime() - i_streakStartTime) / GetCycleDuration())
			{
				m_streakTiersRushed.Add(i_currentStreakTier);
				SetResetTime();
			}
		}

		public int GetContinueStreakGemCost()
		{
			return i_currentStreakTier * GetStreakEvent().GetContinueStreakGemCostPerCycle();
		}

		/// <param name="continueStreak">Keeps the tier, as if the streak had started in time for it.</param>
		public void StreakBreakSeen(bool continueStreak)
		{
			b_streakBroken = false;

			if (!continueStreak)
			{
				ResetStreak();
				return;
			}

			m_streakTiersRushed.Clear();
			i_streakStartTime = GetCurrentTime() - GetCycleDuration() * i_currentStreakTier;
			SetResetTime();
			EnableBoosts();
		}

		// v17.360.13 LogicStreakEventManager::debugResetStreak (0x100E2FBDC).
		public void DebugResetStreak()
		{
			ResetStreak();
			int bestAttack = m_avatar.GetBestHvAttackDestructionPercentage();
			m_level.GetGameListener()?.HudPrint($"Current tier: {i_currentStreakTier}, Best atk %{bestAttack}", false);
		}

		private void ResetStreak()
		{
			if (m_event != null)
				m_avatar.GetChangeListener()?.Slot976(m_event.GetId(), m_event.GetVariantId(), -i_currentStreakTier, 0, 1, 0);

			i_currentStreakTier = 0;
			ResetPerks();
			i_lastTierChangeAttackTimestamp = 0;
			i_streakStartTime = GetCurrentTime();
			m_streakTiersRushed.Clear();
			m_claimedLeagueBonus.Clear();
			SetResetTime();
		}

		private void EnableBoosts()
		{
			int multiplier = 0;

			for (int i = 0; i < m_claimedLeagueBonus.Size(); i++)
			{
				multiplier += GetStreakEvent().GetStreakTierLeagueBonusMultiplier(m_claimedLeagueBonus[i]);
			}

			m_avatar.SetVariableById(LogicStreakEventManager.LEAGUE_BONUS_VARIABLE, multiplier);
		}

		public void TransitionSeen()
		{
			i_streakStateTransition = 0;

			if (GetTimeToUnlockSeconds() <= 0)
			{
				m_streakTaskUnlockSeen = i_currentStreakTier;
			}
		}

		public override bool HasUnlockedReward(int index, bool premium)
		{
			return (!premium || m_premiumPurchased) && i_currentStreakTier > index;
		}

		public override bool HasClaimedReward(int index, bool premium)
		{
			return IsOnlyLeagueBoostTier(index) ? m_claimedLeagueBonus.IndexOf(index) != -1 : base.HasClaimedReward(index, premium);
		}

		public bool IsOnlyLeagueBoostTier(int tier)
		{
			return GetReward(tier, false) == null;
		}

		public bool ClaimLeagueBoostForTier(int tier)
		{
			if (!IsEventActive() || i_currentStreakTier <= tier || m_claimedLeagueBonus.IndexOf(tier) != -1)
			{
				return false;
			}

			if (!b_streakBroken)
			{
				m_avatar.SetVariableById(LogicStreakEventManager.LEAGUE_BONUS_VARIABLE, m_avatar.GetVariableById(LogicStreakEventManager.LEAGUE_BONUS_VARIABLE) +
																							 GetStreakEvent().GetStreakTierLeagueBonusMultiplier(tier));
				m_claimedLeagueBonus.Add(tier);
			}

			return true;
		}

		/// <summary>Only the premium pass opens the bank. It gives everything, even more than the storages hold.</summary>
		public bool CollectStreakBank()
		{
			if (m_premiumPurchased)
			{
				CollectStreakBank(LogicDataTables.GetGoldData(), LogicStreakEventManager.GOLD_BANK_VARIABLE);
				CollectStreakBank(LogicDataTables.GetElixirData(), LogicStreakEventManager.ELIXIR_BANK_VARIABLE);
				CollectStreakBank(LogicDataTables.GetDarkElixirData(), LogicStreakEventManager.DARK_ELIXIR_BANK_VARIABLE);
			}

			return m_premiumPurchased;
		}

		private void CollectStreakBank(LogicResourceData data, int variableId)
		{
			if (m_avatar.CommodityCountChangeHelper(0, data, m_avatar.GetVariableById(variableId), true) >= 1)
			{
				m_avatar.SetVariableById(variableId, 0);
			}
		}

		public override void Load(LogicJSONObject jsonObject)
		{
			base.Load(jsonObject);

			i_currentStreakTier = LogicJSONHelper.GetInt(jsonObject, "m_currentStreakTier", 0);
			i_lastTierChangeAttackTimestamp = LogicJSONHelper.GetInt(jsonObject, "m_lastTierChangeAttackTimestamp", 0);
			i_nextResetTime = LogicJSONHelper.GetInt(jsonObject, "m_nextResetTime", 0);
			b_streakBroken = LogicJSONHelper.GetBool(jsonObject, "m_streakBroken");
			i_streakStartTime = LogicJSONHelper.GetInt(jsonObject, "m_streakStartTime", 0);
			i_tierUnlockOffset = LogicJSONHelper.GetInt(jsonObject, "m_tierUnlockOffset", 0);
			LogicJSONHelper.CopyIntArray(jsonObject.GetJSONArray("m_streakTiersRushed"), m_streakTiersRushed, 0);
			LogicJSONHelper.CopyIntArray(jsonObject.GetJSONArray("m_claimedLeagueBonus"), m_claimedLeagueBonus, 0);
			i_streakStateTransition = LogicJSONHelper.GetInt(jsonObject, "m_streakStateTransition", 0);
			i_nextUnlockTime = LogicJSONHelper.GetInt(jsonObject, "m_nextUnlockTime", 0);
			m_streakTaskUnlockSeen = LogicJSONHelper.GetInt(jsonObject, "m_streakTaskUnlockSeen", 0);
		}

		protected override void SaveCustom(LogicJSONObject jsonObject)
		{
			jsonObject.Put("m_currentStreakTier", new LogicJSONNumber(i_currentStreakTier));
			jsonObject.Put("m_lastTierChangeAttackTimestamp", new LogicJSONNumber(i_lastTierChangeAttackTimestamp));
			jsonObject.Put("m_nextResetTime", new LogicJSONNumber(i_nextResetTime));
			jsonObject.Put("m_streakBroken", new LogicJSONBoolean(b_streakBroken));
			jsonObject.Put("m_streakStartTime", new LogicJSONNumber(i_streakStartTime));
			jsonObject.Put("m_tierUnlockOffset", new LogicJSONNumber(i_tierUnlockOffset));

			if (m_streakTiersRushed.Size() > 0)
			{
				jsonObject.Put("m_streakTiersRushed", LogicJSONHelper.CreateJSONArray(m_streakTiersRushed));
			}

			if (m_claimedLeagueBonus.Size() > 0)
			{
				jsonObject.Put("m_claimedLeagueBonus", LogicJSONHelper.CreateJSONArray(m_claimedLeagueBonus));
			}

			jsonObject.Put("m_streakStateTransition", new LogicJSONNumber(i_streakStateTransition));
			jsonObject.Put("m_nextUnlockTime", new LogicJSONNumber(i_nextUnlockTime));
			jsonObject.Put("m_streakTaskUnlockSeen", new LogicJSONNumber(m_streakTaskUnlockSeen));

			base.SaveCustom(jsonObject);
		}
	}
}