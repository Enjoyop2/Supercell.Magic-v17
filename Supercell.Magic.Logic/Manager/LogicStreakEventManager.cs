namespace Supercell.Magic.Logic.Manager
{
    using Supercell.Magic.Logic.Calendar;
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.Helper;
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Logic.Util;
    using Supercell.Magic.Titan.Json;
    using Supercell.Magic.Titan.Math;
    using Supercell.Magic.Titan.Util;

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
            return this.GetStreakEvent()?.GetFreeRewards();
        }

        protected override LogicArrayList<LogicDataSlot> GetPremiumRewards()
        {
            return null;
        }

        private LogicCalendarEventStreak GetStreakEvent()
        {
            return (LogicCalendarEventStreak) this.m_event;
        }

        public int GetCurrentStreakTier()
        {
            return this.m_currentStreakTier;
        }

        protected override bool IsActiveForPlayer(LogicCalendarEvent calendarEvent)
        {
            return base.IsActiveForPlayer(calendarEvent) && this.m_level.GetTownHallLevel(0) + 1 >= ((LogicCalendarEventStreak) calendarEvent).GetMinTownHallLevel();
        }

        protected override void StartEvent(LogicCalendarEvent calendarEvent)
        {
            base.StartEvent(calendarEvent);
            this.ResetEventProgress();
            this.m_claimedLeagueBonus.Clear();
            this.m_nextUnlockTime = calendarEvent.GetEndTime();
        }

        protected override void EndEvent()
        {
            base.EndEvent();
            this.ResetEventProgress();
            this.m_nextUnlockTime = 0;
        }

        private void ResetEventProgress()
        {
            this.m_currentStreakTier = 0;
            this.m_lastTierChangeAttackTimestamp = 0;
            this.m_nextResetTime = 0;
            this.m_streakBroken = false;
            this.m_streakStartTime = 0;
            this.m_streakTiersRushed.Clear();
            this.m_avatar.SetVariableById(LogicStreakEventManager.LEAGUE_BONUS_VARIABLE, 0);
            this.m_avatar.SetVariableById(LogicStreakEventManager.TASK_REQUIREMENT_VARIABLE, -1);
        }

        public override void Tick()
        {
            if (this.m_level.GetState() != 1)
            {
                return;
            }

            base.Tick();

            if (this.m_event == null)
            {
                return;
            }

            // The attack screen shows the destruction that the next tier needs.
            this.m_avatar.SetVariableById(LogicStreakEventManager.TASK_REQUIREMENT_VARIABLE, !this.m_streakBroken && this.IsNextTierOpen(this.GetCurrentTime())
                                              ? this.GetStreakEvent().GetStreakTierParameters()[this.m_currentStreakTier]
                                              : -1);

            if (!this.m_streakBroken)
            {
                this.UpdateEvent();
            }
        }

        protected override void UpdateEvent()
        {
            if (this.m_nextResetTime < this.GetCurrentTime() && this.m_currentStreakTier >= 1)
            {
                this.m_streakBroken = true;
                this.m_streakStateTransition = LogicStreakEventManager.TRANSITION_BROKEN;
                this.ResetPerks();
            }
            else
            {
                this.CheckStreakTier();
            }
        }

        private void ResetPerks()
        {
            LogicArrayList<LogicVariableData> perks = LogicVariableData.GetAllStreakEventPerkData();

            for (int i = 0; i < perks.Size(); i++)
            {
                this.m_avatar.SetVariable(perks[i], 0);
            }
        }

        /// <summary>The last tier has no attack of its own: the ones before it lead there.</summary>
        private bool IsNextTierOpen(int timestamp)
        {
            if (this.m_currentStreakTier >= this.GetFreeRewards().Size() || this.m_currentStreakTier >= this.GetStreakEvent().GetStreakTierParameters().Size() - 1 ||
                this.m_streakStartTime > timestamp || this.m_event.GetEndTime() < timestamp || this.m_lastTierChangeAttackTimestamp >= timestamp)
            {
                return false;
            }

            return this.m_currentStreakTier < 1 ||
                   (this.m_nextUnlockTime <= timestamp || this.m_streakTiersRushed.IndexOf(this.m_currentStreakTier) != -1) && this.m_nextResetTime >= timestamp;
        }

        /// <summary>The best attack since the last tier moves the streak on, when it was good enough and not too early.</summary>
        public bool CheckStreakTier()
        {
            if (this.m_event == null)
            {
                return false;
            }

            int attackTime = (int) (this.m_avatar.GetBestHvAttackTimestamp() / 1000);

            if (!this.IsNextTierOpen(attackTime) || this.GetStreakEvent().GetStreakTierParameters()[this.m_currentStreakTier] > this.m_avatar.GetBestHvAttackDestructionPercentage())
            {
                return false;
            }

            this.m_lastTierChangeAttackTimestamp = attackTime;
            this.AdvanceStreak();

            return true;
        }

        // v17.360.13 LogicStreakEventManager::debugAdvanceStreak (0x100E2FA70).
        public void DebugAdvanceStreak()
        {
            this.AdvanceStreak();
            int bestAttack = this.m_level.GetPlayerAvatar().GetBestHvAttackDestructionPercentage();
            this.m_level.GetGameListener()?.HudPrint($"Current tier: {this.m_currentStreakTier}, Best atk %{bestAttack}", false);
        }

        private void AdvanceStreak()
        {
            if (this.GetTimeToUnlockSeconds() > 0)
            {
                return;
            }

            if (this.m_currentStreakTier == 0)
            {
                this.m_streakStartTime = this.GetCurrentTime();
            }

            this.m_currentStreakTier += 1;
            this.SetResetTime();
            this.m_avatar.GetChangeListener()?.Slot976(this.m_event.GetId(), this.m_event.GetVariantId(), 1, this.m_currentStreakTier, 0, 0);
            this.m_level.GetGameListener()?.ShowStreakProgressNotification();
            this.m_streakStateTransition = LogicStreakEventManager.TRANSITION_ADVANCED;
        }

        /// <summary>Each tier belongs to one cycle after the start. The next tier opens a cycle before the streak breaks.</summary>
        private void SetResetTime()
        {
            if (this.m_currentStreakTier == 0)
            {
                return;
            }

            int cycleDuration = this.GetCycleDuration();

            this.m_nextResetTime = this.m_currentStreakTier >= this.GetFreeRewards().Size()
                ? this.m_event.GetEndTime()
                : this.m_streakStartTime + cycleDuration * (this.m_currentStreakTier + 1);
            this.m_avatar.GetChangeListener()?.Slot208();
            this.m_avatar.ResetBestHvAttack();
            this.m_lastTierChangeAttackTimestamp = 0;
            int currentTime = this.GetCurrentTime();
            this.m_nextUnlockTime = LogicMath.Min(currentTime + cycleDuration, this.m_nextResetTime - cycleDuration);
            this.m_avatar.GetChangeListener()?.Slot216(1000L * (this.m_nextUnlockTime - currentTime));
        }

        private int GetCycleDuration()
        {
            return 60 * this.GetStreakEvent().GetStreakCycleDurationMinutes();
        }

        public int GetTimeToUnlockSeconds()
        {
            return this.m_currentStreakTier == 0 || this.m_streakTiersRushed.IndexOf(this.m_currentStreakTier) != -1 ? 0 : this.m_nextUnlockTime - this.GetCurrentTime();
        }

        public int GetRushGemCost()
        {
            return LogicMath.Max(this.GetStreakEvent().GetRushGemCostPercent() * LogicGamePlayUtil.GetSpeedUpCost(this.GetTimeToUnlockSeconds(), 0, 0) / 100, 1);
        }

        /// <summary>Opens the next tier before its cycle starts.</summary>
        public void RushStreak()
        {
            if (this.m_currentStreakTier != 0 && this.m_currentStreakTier > (this.GetCurrentTime() - this.m_streakStartTime) / this.GetCycleDuration())
            {
                this.m_streakTiersRushed.Add(this.m_currentStreakTier);
                this.SetResetTime();
            }
        }

        public int GetContinueStreakGemCost()
        {
            return this.m_currentStreakTier * this.GetStreakEvent().GetContinueStreakGemCostPerCycle();
        }

        /// <param name="continueStreak">Keeps the tier, as if the streak had started in time for it.</param>
        public void StreakBreakSeen(bool continueStreak)
        {
            this.m_streakBroken = false;

            if (!continueStreak)
            {
                this.ResetStreak();
                return;
            }

            this.m_streakTiersRushed.Clear();
            this.m_streakStartTime = this.GetCurrentTime() - this.GetCycleDuration() * this.m_currentStreakTier;
            this.SetResetTime();
            this.EnableBoosts();
        }

        // v17.360.13 LogicStreakEventManager::debugResetStreak (0x100E2FBDC).
        public void DebugResetStreak()
        {
            this.ResetStreak();
            int bestAttack = this.m_avatar.GetBestHvAttackDestructionPercentage();
            this.m_level.GetGameListener()?.HudPrint($"Current tier: {this.m_currentStreakTier}, Best atk %{bestAttack}", false);
        }

        private void ResetStreak()
        {
            if (this.m_event != null)
                this.m_avatar.GetChangeListener()?.Slot976(this.m_event.GetId(), this.m_event.GetVariantId(), -this.m_currentStreakTier, 0, 1, 0);

            this.m_currentStreakTier = 0;
            this.ResetPerks();
            this.m_lastTierChangeAttackTimestamp = 0;
            this.m_streakStartTime = this.GetCurrentTime();
            this.m_streakTiersRushed.Clear();
            this.m_claimedLeagueBonus.Clear();
            this.SetResetTime();
        }

        private void EnableBoosts()
        {
            int multiplier = 0;

            for (int i = 0; i < this.m_claimedLeagueBonus.Size(); i++)
            {
                multiplier += this.GetStreakEvent().GetStreakTierLeagueBonusMultiplier(this.m_claimedLeagueBonus[i]);
            }

            this.m_avatar.SetVariableById(LogicStreakEventManager.LEAGUE_BONUS_VARIABLE, multiplier);
        }

        public void TransitionSeen()
        {
            this.m_streakStateTransition = 0;

            if (this.GetTimeToUnlockSeconds() <= 0)
            {
                this.m_streakTaskUnlockSeen = this.m_currentStreakTier;
            }
        }

        public override bool HasUnlockedReward(int index, bool premium)
        {
            return (!premium || this.m_premiumPurchased) && this.m_currentStreakTier > index;
        }

        public override bool HasClaimedReward(int index, bool premium)
        {
            return this.IsOnlyLeagueBoostTier(index) ? this.m_claimedLeagueBonus.IndexOf(index) != -1 : base.HasClaimedReward(index, premium);
        }

        public bool IsOnlyLeagueBoostTier(int tier)
        {
            return this.GetReward(tier, false) == null;
        }

        public bool ClaimLeagueBoostForTier(int tier)
        {
            if (!this.IsEventActive() || this.m_currentStreakTier <= tier || this.m_claimedLeagueBonus.IndexOf(tier) != -1)
            {
                return false;
            }

            if (!this.m_streakBroken)
            {
                this.m_avatar.SetVariableById(LogicStreakEventManager.LEAGUE_BONUS_VARIABLE, this.m_avatar.GetVariableById(LogicStreakEventManager.LEAGUE_BONUS_VARIABLE) +
                                                                                             this.GetStreakEvent().GetStreakTierLeagueBonusMultiplier(tier));
                this.m_claimedLeagueBonus.Add(tier);
            }

            return true;
        }

        /// <summary>Only the premium pass opens the bank. It gives everything, even more than the storages hold.</summary>
        public bool CollectStreakBank()
        {
            if (this.m_premiumPurchased)
            {
                this.CollectStreakBank(LogicDataTables.GetGoldData(), LogicStreakEventManager.GOLD_BANK_VARIABLE);
                this.CollectStreakBank(LogicDataTables.GetElixirData(), LogicStreakEventManager.ELIXIR_BANK_VARIABLE);
                this.CollectStreakBank(LogicDataTables.GetDarkElixirData(), LogicStreakEventManager.DARK_ELIXIR_BANK_VARIABLE);
            }

            return this.m_premiumPurchased;
        }

        private void CollectStreakBank(LogicResourceData data, int variableId)
        {
            if (this.m_avatar.CommodityCountChangeHelper(0, data, this.m_avatar.GetVariableById(variableId), true) >= 1)
            {
                this.m_avatar.SetVariableById(variableId, 0);
            }
        }

        public override void Load(LogicJSONObject jsonObject)
        {
            base.Load(jsonObject);

            this.m_currentStreakTier = LogicJSONHelper.GetInt(jsonObject, "m_currentStreakTier", 0);
            this.m_lastTierChangeAttackTimestamp = LogicJSONHelper.GetInt(jsonObject, "m_lastTierChangeAttackTimestamp", 0);
            this.m_nextResetTime = LogicJSONHelper.GetInt(jsonObject, "m_nextResetTime", 0);
            this.m_streakBroken = LogicJSONHelper.GetBool(jsonObject, "m_streakBroken");
            this.m_streakStartTime = LogicJSONHelper.GetInt(jsonObject, "m_streakStartTime", 0);
            this.m_tierUnlockOffset = LogicJSONHelper.GetInt(jsonObject, "m_tierUnlockOffset", 0);
            LogicJSONHelper.CopyIntArray(jsonObject.GetJSONArray("m_streakTiersRushed"), this.m_streakTiersRushed, 0);
            LogicJSONHelper.CopyIntArray(jsonObject.GetJSONArray("m_claimedLeagueBonus"), this.m_claimedLeagueBonus, 0);
            this.m_streakStateTransition = LogicJSONHelper.GetInt(jsonObject, "m_streakStateTransition", 0);
            this.m_nextUnlockTime = LogicJSONHelper.GetInt(jsonObject, "m_nextUnlockTime", 0);
            this.m_streakTaskUnlockSeen = LogicJSONHelper.GetInt(jsonObject, "m_streakTaskUnlockSeen", 0);
        }

        protected override void SaveCustom(LogicJSONObject jsonObject)
        {
            jsonObject.Put("m_currentStreakTier", new LogicJSONNumber(this.m_currentStreakTier));
            jsonObject.Put("m_lastTierChangeAttackTimestamp", new LogicJSONNumber(this.m_lastTierChangeAttackTimestamp));
            jsonObject.Put("m_nextResetTime", new LogicJSONNumber(this.m_nextResetTime));
            jsonObject.Put("m_streakBroken", new LogicJSONBoolean(this.m_streakBroken));
            jsonObject.Put("m_streakStartTime", new LogicJSONNumber(this.m_streakStartTime));
            jsonObject.Put("m_tierUnlockOffset", new LogicJSONNumber(this.m_tierUnlockOffset));

            if (this.m_streakTiersRushed.Size() > 0)
            {
                jsonObject.Put("m_streakTiersRushed", LogicJSONHelper.CreateJSONArray(this.m_streakTiersRushed));
            }

            if (this.m_claimedLeagueBonus.Size() > 0)
            {
                jsonObject.Put("m_claimedLeagueBonus", LogicJSONHelper.CreateJSONArray(this.m_claimedLeagueBonus));
            }

            jsonObject.Put("m_streakStateTransition", new LogicJSONNumber(this.m_streakStateTransition));
            jsonObject.Put("m_nextUnlockTime", new LogicJSONNumber(this.m_nextUnlockTime));
            jsonObject.Put("m_streakTaskUnlockSeen", new LogicJSONNumber(this.m_streakTaskUnlockSeen));

            base.SaveCustom(jsonObject);
        }
    }
}
