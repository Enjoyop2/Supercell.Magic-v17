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

		private int m_currentStreakTier;
		private int m_lastTierChangeAttackTimestamp;
		private int m_nextResetTime;
		private bool m_streakBroken;
		private int m_streakStartTime;
		private int m_tierUnlockOffset;
		private int m_streakStateTransition;
		private int m_nextUnlockTime;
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
			return m_currentStreakTier;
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
			m_nextUnlockTime = calendarEvent.GetEndTime();
		}

		protected override void EndEvent()
		{
			base.EndEvent();
			ResetEventProgress();
			m_nextUnlockTime = 0;
		}

		private void ResetEventProgress()
		{
			m_currentStreakTier = 0;
			m_lastTierChangeAttackTimestamp = 0;
			m_nextResetTime = 0;
			m_streakBroken = false;
			m_streakStartTime = 0;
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
			m_avatar.SetVariableById(LogicStreakEventManager.TASK_REQUIREMENT_VARIABLE, !m_streakBroken && IsNextTierOpen(GetCurrentTime())
											  ? GetStreakEvent().GetStreakTierParameters()[m_currentStreakTier]
											  : -1);

			if (!m_streakBroken)
			{
				UpdateEvent();
			}
		}

		protected override void UpdateEvent()
		{
			if (m_nextResetTime < GetCurrentTime() && m_currentStreakTier >= 1)
			{
				m_streakBroken = true;
				m_streakStateTransition = LogicStreakEventManager.TRANSITION_BROKEN;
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
			if (m_currentStreakTier >= GetFreeRewards().Size() || m_currentStreakTier >= GetStreakEvent().GetStreakTierParameters().Size() - 1 ||
				m_streakStartTime > timestamp || m_event.GetEndTime() < timestamp || m_lastTierChangeAttackTimestamp >= timestamp)
			{
				return false;
			}

			return m_currentStreakTier < 1 ||
				   (m_nextUnlockTime <= timestamp || m_streakTiersRushed.IndexOf(m_currentStreakTier) != -1) && m_nextResetTime >= timestamp;
		}

		/// <summary>The best attack since the last tier moves the streak on, when it was good enough and not too early.</summary>
		public bool CheckStreakTier()
		{
			if (m_event == null)
			{
				return false;
			}

			int attackTime = (int)(m_avatar.GetBestHvAttackTimestamp() / 1000);

			if (!IsNextTierOpen(attackTime) || GetStreakEvent().GetStreakTierParameters()[m_currentStreakTier] > m_avatar.GetBestHvAttackDestructionPercentage())
			{
				return false;
			}

			m_lastTierChangeAttackTimestamp = attackTime;
			AdvanceStreak();

			return true;
		}

		// v17.360.13 LogicStreakEventManager::debugAdvanceStreak (0x100E2FA70).
		public void DebugAdvanceStreak()
		{
			AdvanceStreak();
			int bestAttack = m_level.GetPlayerAvatar().GetBestHvAttackDestructionPercentage();
			m_level.GetGameListener()?.HudPrint($"Current tier: {m_currentStreakTier}, Best atk %{bestAttack}", false);
		}

		private void AdvanceStreak()
		{
			if (GetTimeToUnlockSeconds() > 0)
			{
				return;
			}

			if (m_currentStreakTier == 0)
			{
				m_streakStartTime = GetCurrentTime();
			}

			m_currentStreakTier += 1;
			SetResetTime();
			m_avatar.GetChangeListener()?.Slot976(m_event.GetId(), m_event.GetVariantId(), 1, m_currentStreakTier, 0, 0);
			m_level.GetGameListener()?.ShowStreakProgressNotification();
			m_streakStateTransition = LogicStreakEventManager.TRANSITION_ADVANCED;
		}

		/// <summary>Each tier belongs to one cycle after the start. The next tier opens a cycle before the streak breaks.</summary>
		private void SetResetTime()
		{
			if (m_currentStreakTier == 0)
			{
				return;
			}

			int cycleDuration = GetCycleDuration();

			m_nextResetTime = m_currentStreakTier >= GetFreeRewards().Size()
				? m_event.GetEndTime()
				: m_streakStartTime + cycleDuration * (m_currentStreakTier + 1);
			m_avatar.GetChangeListener()?.Slot208();
			m_avatar.ResetBestHvAttack();
			m_lastTierChangeAttackTimestamp = 0;
			int currentTime = GetCurrentTime();
			m_nextUnlockTime = LogicMath.Min(currentTime + cycleDuration, m_nextResetTime - cycleDuration);
			m_avatar.GetChangeListener()?.Slot216(1000L * (m_nextUnlockTime - currentTime));
		}

		private int GetCycleDuration()
		{
			return 60 * GetStreakEvent().GetStreakCycleDurationMinutes();
		}

		public int GetTimeToUnlockSeconds()
		{
			return m_currentStreakTier == 0 || m_streakTiersRushed.IndexOf(m_currentStreakTier) != -1 ? 0 : m_nextUnlockTime - GetCurrentTime();
		}

		public int GetRushGemCost()
		{
			return LogicMath.Max(GetStreakEvent().GetRushGemCostPercent() * LogicGamePlayUtil.GetSpeedUpCost(GetTimeToUnlockSeconds(), 0, 0) / 100, 1);
		}

		/// <summary>Opens the next tier before its cycle starts.</summary>
		public void RushStreak()
		{
			if (m_currentStreakTier != 0 && m_currentStreakTier > (GetCurrentTime() - m_streakStartTime) / GetCycleDuration())
			{
				m_streakTiersRushed.Add(m_currentStreakTier);
				SetResetTime();
			}
		}

		public int GetContinueStreakGemCost()
		{
			return m_currentStreakTier * GetStreakEvent().GetContinueStreakGemCostPerCycle();
		}

		/// <param name="continueStreak">Keeps the tier, as if the streak had started in time for it.</param>
		public void StreakBreakSeen(bool continueStreak)
		{
			m_streakBroken = false;

			if (!continueStreak)
			{
				ResetStreak();
				return;
			}

			m_streakTiersRushed.Clear();
			m_streakStartTime = GetCurrentTime() - GetCycleDuration() * m_currentStreakTier;
			SetResetTime();
			EnableBoosts();
		}

		// v17.360.13 LogicStreakEventManager::debugResetStreak (0x100E2FBDC).
		public void DebugResetStreak()
		{
			ResetStreak();
			int bestAttack = m_avatar.GetBestHvAttackDestructionPercentage();
			m_level.GetGameListener()?.HudPrint($"Current tier: {m_currentStreakTier}, Best atk %{bestAttack}", false);
		}

		private void ResetStreak()
		{
			if (m_event != null)
				m_avatar.GetChangeListener()?.Slot976(m_event.GetId(), m_event.GetVariantId(), -m_currentStreakTier, 0, 1, 0);

			m_currentStreakTier = 0;
			ResetPerks();
			m_lastTierChangeAttackTimestamp = 0;
			m_streakStartTime = GetCurrentTime();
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
			m_streakStateTransition = 0;

			if (GetTimeToUnlockSeconds() <= 0)
			{
				m_streakTaskUnlockSeen = m_currentStreakTier;
			}
		}

		public override bool HasUnlockedReward(int index, bool premium)
		{
			return (!premium || m_premiumPurchased) && m_currentStreakTier > index;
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
			if (!IsEventActive() || m_currentStreakTier <= tier || m_claimedLeagueBonus.IndexOf(tier) != -1)
			{
				return false;
			}

			if (!m_streakBroken)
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

			m_currentStreakTier = LogicJSONHelper.GetInt(jsonObject, "m_currentStreakTier", 0);
			m_lastTierChangeAttackTimestamp = LogicJSONHelper.GetInt(jsonObject, "m_lastTierChangeAttackTimestamp", 0);
			m_nextResetTime = LogicJSONHelper.GetInt(jsonObject, "m_nextResetTime", 0);
			m_streakBroken = LogicJSONHelper.GetBool(jsonObject, "m_streakBroken");
			m_streakStartTime = LogicJSONHelper.GetInt(jsonObject, "m_streakStartTime", 0);
			m_tierUnlockOffset = LogicJSONHelper.GetInt(jsonObject, "m_tierUnlockOffset", 0);
			LogicJSONHelper.CopyIntArray(jsonObject.GetJSONArray("m_streakTiersRushed"), m_streakTiersRushed, 0);
			LogicJSONHelper.CopyIntArray(jsonObject.GetJSONArray("m_claimedLeagueBonus"), m_claimedLeagueBonus, 0);
			m_streakStateTransition = LogicJSONHelper.GetInt(jsonObject, "m_streakStateTransition", 0);
			m_nextUnlockTime = LogicJSONHelper.GetInt(jsonObject, "m_nextUnlockTime", 0);
			m_streakTaskUnlockSeen = LogicJSONHelper.GetInt(jsonObject, "m_streakTaskUnlockSeen", 0);
		}

		protected override void SaveCustom(LogicJSONObject jsonObject)
		{
			jsonObject.Put("m_currentStreakTier", new LogicJSONNumber(m_currentStreakTier));
			jsonObject.Put("m_lastTierChangeAttackTimestamp", new LogicJSONNumber(m_lastTierChangeAttackTimestamp));
			jsonObject.Put("m_nextResetTime", new LogicJSONNumber(m_nextResetTime));
			jsonObject.Put("m_streakBroken", new LogicJSONBoolean(m_streakBroken));
			jsonObject.Put("m_streakStartTime", new LogicJSONNumber(m_streakStartTime));
			jsonObject.Put("m_tierUnlockOffset", new LogicJSONNumber(m_tierUnlockOffset));

			if (m_streakTiersRushed.Size() > 0)
			{
				jsonObject.Put("m_streakTiersRushed", LogicJSONHelper.CreateJSONArray(m_streakTiersRushed));
			}

			if (m_claimedLeagueBonus.Size() > 0)
			{
				jsonObject.Put("m_claimedLeagueBonus", LogicJSONHelper.CreateJSONArray(m_claimedLeagueBonus));
			}

			jsonObject.Put("m_streakStateTransition", new LogicJSONNumber(m_streakStateTransition));
			jsonObject.Put("m_nextUnlockTime", new LogicJSONNumber(m_nextUnlockTime));
			jsonObject.Put("m_streakTaskUnlockSeen", new LogicJSONNumber(m_streakTaskUnlockSeen));

			base.SaveCustom(jsonObject);
		}
	}
}