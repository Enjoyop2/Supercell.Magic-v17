namespace Supercell.Magic.Logic.Manager
{
    using Supercell.Magic.Logic.Avatar;
    using Supercell.Magic.Logic.Calendar;
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.Util;
    using Supercell.Magic.Logic.Helper;
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Titan.Json;
    using Supercell.Magic.Titan.Math;
    using Supercell.Magic.Titan.Util;

    public sealed class LogicSeasonPassManager
    {
        private readonly LogicLevel m_level;
        // The client looks it up by its ID only, so it can be of another type.
        private LogicCalendarEvent m_event;
        private int m_activeEventId;
        private int m_activeEventEndTime;
        private int m_hvBankStartSize;
        private int m_bbBankStartSize;
        private readonly LogicArrayList<long> m_donationStampIds = new();
        private int m_passLevel = -1;
        private readonly LogicArrayList<int> m_completedTasks = new LogicArrayList<int>();
        private int m_completedCards;
        private int m_repeatBuyerBonusCards;
        private int m_lastPremiumEnded;

        public LogicSeasonPassManager(LogicLevel level)
        {
            this.m_level = level;
        }

        public int GetEventId() => this.m_event?.GetId() ?? 0;
        internal int GetActiveEventId() => this.m_activeEventId;
        internal int GetPassLevel() => this.m_passLevel;
        public bool HasPass() => this.m_passLevel == 1;

        internal bool IsActive() => this.m_event != null && this.m_passLevel != -1;
        internal bool CanGivePremium() => this.IsActive() && !this.HasPass();
        internal int GetEndTime() => this.m_activeEventEndTime;
        internal bool IsEligibleForStartBonus() => this.m_activeEventId != 0 && this.m_event is LogicCalendarEventSeasonPass season && season.GetSt() == 0;
        internal bool IsSharedStateFixEnabled() => this.m_level.GetLiveGlobalManager().IsDynamicFeatureFlagOn("SeasonPassSharedStateFix");

        internal int GetBankedResourceCapacity(LogicResourceData data)
        {
            return LogicBattlePassManager.GetBankedResourceCapacityAtPerkAmount(data, data.GetVillageType() == 1 ? this.m_bbBankStartSize : this.m_hvBankStartSize);
        }

        internal bool IsStarted(int timestamp)
        {
            if (this.m_activeEventId == 0 || this.m_passLevel == -1)
                return false;
            LogicReengagementManager reengagementManager = this.m_level.GetReengagementManager();
            return this.m_activeEventEndTime > timestamp || !reengagementManager.IsFlowActive() ||
                   reengagementManager.HasFinishedPart(LogicReengagementManager.PART_CHALLENGES_FINISHED);
        }

        public void Load(LogicJSONObject json)
        {
            this.m_event = null;
            this.m_activeEventId = json.GetJSONNumber("activeEventId")?.GetIntValue() ?? 0;
            this.m_activeEventEndTime = json.GetJSONNumber("activeEventEndTime")?.GetIntValue() ?? 0;
            this.m_passLevel = json.GetJSONNumber("passLevel")?.GetIntValue() ?? 0;
            LogicJSONHelper.CopyIntArray(json.GetJSONArray("completedTasks"), this.m_completedTasks, 0);
            this.m_completedCards = json.GetJSONNumber("completedCards")?.GetIntValue() ?? 0;
            this.m_repeatBuyerBonusCards = json.GetJSONNumber("repeatBuyerBonusCards")?.GetIntValue() ?? 0;
            this.m_lastPremiumEnded = json.GetJSONNumber("lastPremiumEnded")?.GetIntValue() ?? 0;
            this.m_hvBankStartSize = json.GetJSONNumber("hvBankStartSize")?.GetIntValue() ?? 0;
            this.m_bbBankStartSize = json.GetJSONNumber("bbBankStartSize")?.GetIntValue() ?? 0;
            this.m_donationStampIds.Clear();
            var ids = json.GetJSONArray("donationStampIds");
            for (int i = 0; i < (ids?.Size() ?? 0); i++)
                this.m_donationStampIds.Add(ids.GetJSONNumber(i)?.GetLongValue() ?? 0);
        }

        public LogicJSONObject Save()
        {
            var json = new LogicJSONObject();
            json.Put("activeEventId", new LogicJSONNumber(this.m_activeEventId));
            json.Put("activeEventEndTime", new LogicJSONNumber(this.m_activeEventEndTime));
            json.Put("passLevel", new LogicJSONNumber(this.m_passLevel));
            if (this.m_completedTasks.Size() > 0)
                json.Put("completedTasks", LogicJSONHelper.CreateJSONArray(this.m_completedTasks));
            json.Put("completedCards", new LogicJSONNumber(this.m_completedCards));
            json.Put("repeatBuyerBonusCards", new LogicJSONNumber(this.m_repeatBuyerBonusCards));
            json.Put("lastPremiumEnded", new LogicJSONNumber(this.m_lastPremiumEnded));
            json.Put("hvBankStartSize", new LogicJSONNumber(this.m_hvBankStartSize));
            json.Put("bbBankStartSize", new LogicJSONNumber(this.m_bbBankStartSize));
            if (this.m_donationStampIds.Size() > 0)
            {
                var ids = new LogicJSONArray();
                for (int i = 0; i < this.m_donationStampIds.Size(); i++)
                    ids.Add(new LogicJSONNumber(this.m_donationStampIds[i]));
                json.Put("donationStampIds", ids);
            }
            return json;
        }

        public void StartSeason(LogicCalendarEvent entry)
        {
            LogicEventRewardTrackManager tracks = this.m_level.GetEventRewardTrackManager();
            LogicClientAvatar player = this.m_level.GetPlayerAvatar();

            if (this.m_activeEventId != 0)
                tracks.RemoveEventTracks(this.m_activeEventId);
            this.m_event = entry;
            this.m_completedTasks.Clear();
            this.m_completedCards = 0;
            this.m_donationStampIds.Clear();
            this.m_repeatBuyerBonusCards = 0;
            player.SetVariableById(169, 0);
            player.SetVariableById(168, 0);
            player.SetVariableById(170, 0);
            this.ResetBanks(player);
            this.ResetPerks(player);
            this.m_activeEventId = entry.GetId();
            this.m_activeEventEndTime = entry.GetEndTime();

            LogicCalendarEventSeasonPass season = entry as LogicCalendarEventSeasonPass;
            LogicJSONArray tiers = season?.GetRewardTrack();
            if (tiers == null || tiers.Size() == 0)
                return;

            for (int index = 0; index < 2; index++)
            {
                var track = new LogicEventRewardTrack(season, index == 1);
                this.AddTiers(track, tiers, index);
                tracks.AddTrack(entry.GetId(), index, track);
            }

            this.m_passLevel = 0;
            for (int i = 6; i <= 8; i++)
                this.m_level.GetLastSeenManager().SetLastSeen(i, 0);
            player.SetVariableById(171, 1);
            player.SetVariableById(124, 1);
            player.SetVariableById(125, 1);
            this.m_level.GetOfferManager().RefreshStatus();
            this.m_level.GetReengagementManager().CheckBattlePassStartBonus();
        }

        private void AddTiers(LogicEventRewardTrack track, LogicJSONArray tiers, int index)
        {
            for (int i = 0; i < tiers.Size(); i++)
            {
                LogicJSONObject row = tiers.GetJSONObject(i);
                if (row != null)
                    track.GetTiers().Add(new LogicEventRewardTrackTier(row.GetJSONNumber("progress")?.GetLongValue() ?? 0,
                        row.GetJSONObject(index == 0 ? "rewardChoiceNormal" : "rewardChoicePremium"),
                        this.m_level.GetTownHallLevel(0), this.m_level.GetTownHallLevel(1)));
            }
        }

        // A loaded test village has another town hall.
        internal void RefreshRewards()
        {
            LogicJSONArray tiers = this.IsActive() ? (this.m_event as LogicCalendarEventSeasonPass)?.GetRewardTrack() : null;
            if (tiers == null || tiers.Size() == 0)
                return;

            for (int index = 0; index < 2; index++)
            {
                LogicEventRewardTrack track = this.m_level.GetEventRewardTrackManager().GetTrack(this.m_activeEventId, index);
                if (track != null)
                {
                    track.GetTiers().Clear();
                    this.AddTiers(track, tiers, index);
                }
            }
        }

        public void SetPremium(bool premium)
        {
            if (!premium)
            {
                this.m_passLevel = 0;
                return;
            }
            if (!this.CanGivePremium())
                return;

            this.m_passLevel = 1;
            if (this.m_event is not LogicCalendarEventSeasonPass season)
                return;

            int diff = season.GetCardProgress(true) - season.GetCardProgress(false);
            if (this.m_completedCards > 0 && season.GetGrantRetroactivePremiumBonus() && diff > 0)
                this.AddPoints(this.m_completedCards * diff);
            int elapsed = season.GetStartTime() - this.m_lastPremiumEnded;
            this.m_repeatBuyerBonusCards = this.m_lastPremiumEnded > 0 && elapsed >= 0 && elapsed < 86400 * Data.LogicDataTables.GetGlobals().GetBattlePassRepurchaseRewardMaxDaysAfterLast()
                ? season.GetRepeatBuyerBonus() : 0;
        }

        public void MarkPurchased()
        {
            if (this.m_event != null)
                this.m_lastPremiumEnded = this.m_event.GetStartTime();
        }

        public void AddPoints(int amount, bool skipCatchUp = false)
        {
            int id = this.GetEventId();
            if (amount == 0 || id == 0)
                return;
            if (!skipCatchUp && this.m_level.GetCalendar().GetFirstActiveCalendarEventOfType(63) is LogicCalendarEventSeasonPassCatchUp catchUp)
            {
                int multiplier = catchUp.GetMultiplier();
                if (multiplier > 0 && multiplier != 100)
                    amount = (multiplier * amount - 1) / 100 + 1;
            }
            for (int i = 0; i < 2; i++)
                this.m_level.GetEventRewardTrackManager().GetTrack(id, i)?.AddProgress(amount);
            this.m_level.GetActionsTracker().EarnedSeasonChallengePoints(amount);
            this.m_level.GetActionsTracker().RefreshStatus();
        }

        internal int GetPoints()
        {
            var tracks = this.m_level.GetEventRewardTrackManager();
            return (int) LogicMath.Max(LogicMath.Max(0, (int) (tracks.GetTrack(this.GetEventId(), 0)?.GetProgress() ?? 0)),
                                       (int) (tracks.GetTrack(this.GetEventId(), 1)?.GetProgress() ?? 0));
        }

        public int GetMaximumPoints()
        {
            var tracks = this.m_level.GetEventRewardTrackManager();
            return LogicMath.Max(tracks.GetTrack(this.GetEventId(), 0)?.GetMaximumProgress() ?? 0,
                                 tracks.GetTrack(this.GetEventId(), 1)?.GetMaximumProgress() ?? 0);
        }

        public bool AddStamp(int type)
        {
            if (this.m_event is not LogicCalendarEventSeasonPass season || this.m_passLevel == -1 ||
                this.m_completedCards >= season.GetAvailableCards(this.m_level.GetGameMode().GetCurrentTime()) + this.m_repeatBuyerBonusCards)
                return false;

            this.AddPoints(season.GetStampProgress());
            this.m_completedTasks.Add(type);
            if (this.m_completedTasks.Size() % 7 == 0)
            {
                this.m_completedCards++;
                this.AddPoints(season.GetCardProgress(this.HasPass()));
            }
            return true;
        }

        internal void AddDonationStamp(long streamId)
        {
            if (this.m_donationStampIds.IndexOf(streamId) == -1)
            {
                this.m_donationStampIds.Add(streamId);
                this.AddStamp(10);
            }
        }

        public void FillCards()
        {
            int[] types = { 69, 1, 4, 10, 54, 70, 36, 57 };
            LogicRandom random = new LogicRandom(0);
            while (this.AddStamp(types[random.Rand(types.Length)]))
            {
            }
        }

        public void ApplyPendingStamps()
        {
            LogicClientAvatar player = this.m_level.GetPlayerAvatar();
            void Apply(int variable, int type)
            {
                int count = player.GetVariableById(variable);
                if (count <= 0)
                    return;
                if (variable == 170)
                    count = 1;
                for (int i = 0; i < count && this.AddStamp(type); i++)
                {
                }
                player.SetVariableById(variable, 0);
            }

            Apply(169, 69);
            Apply(168, 1);
            Apply(170, 4);
        }

        internal void Tick()
        {
            if (this.m_level.GetState() != 1)
                return;

            int now = this.m_level.GetGameMode().GetCurrentTime();

            if (this.m_activeEventId != 0)
            {
                if (this.m_event != null && !this.m_event.IsActive(now))
                    this.EndSeason();
                return;
            }

            if (this.m_level.GetBattlePassManager().GetSeason() == null && this.m_level.GetMissionManager().IsTutorialCompleted() &&
                this.m_level.GetPlayerAvatar().GetReengagementChallengesSeason() == null &&
                this.m_level.GetCalendar().GetFirstActiveCalendarEventOfType(LogicCalendarEventSeasonPass.EVENT_TYPE) is LogicCalendarEventSeasonPass entry &&
                entry.IsActive(now))
            {
                this.StartSeason(entry);
            }
        }

        // Settle against the previous pass.
        private bool SettleTrack(LogicEventRewardTrack track, LogicArrayList<LogicDataSlot> granted)
        {
            if (track == null)
                return false;
            bool converted = false;
            LogicClientAvatar player = this.m_level.GetPlayerAvatar();
            for (int i = 0; i < track.GetTiers().Size(); i++)
            {
                var reward = track.GetRewardIfClaimable(i, track.GetProgress());
                if (reward == null)
                    continue;
                var data = reward.GetData();
                if (data is LogicVariableData variable && variable.GetId() != 171)
                    continue;
                // Only what fits the storages of the player is claimed as is.
                int fittingCount = LogicEventRewardTrackUtil.GetFittingCount(reward, player);
                bool sell = data is not (LogicVariableData or LogicSkinData or LogicRandomRewardPoolData) && reward.GetCount() > fittingCount;
                int diamonds = sell ? LogicEventRewardTrackUtil.GetAlternativeDiamonds(data, reward.GetCount() - fittingCount, reward.GetCount()) : 0;
                if (LogicEventRewardTrackUtil.ClaimReward(i, track.GetProgress(), track, this.m_level, sell, 0))
                {
                    converted |= diamonds > 0;
                    granted.Add(reward.Clone());
                }
            }
            return converted;
        }

        private void EndSeason()
        {
            int eventId = this.m_activeEventId;
            bool premium = this.HasPass();
            var tracks = this.m_level.GetEventRewardTrackManager();
            var granted = new LogicArrayList<LogicDataSlot>();
            bool converted = this.SettleTrack(tracks.GetTrack(eventId, 0), granted);
            if (premium)
            {
                converted |= this.SettleTrack(tracks.GetTrack(eventId, 1), granted);
                this.m_lastPremiumEnded = this.m_activeEventEndTime;
            }
            tracks.RemoveEventTracks(eventId);
            this.m_event = null;
            this.m_activeEventId = this.m_activeEventEndTime = 0;
            this.m_passLevel = -1;

            var player = this.m_level.GetPlayerAvatar();
            var banks = new[] { LogicDataTables.GetBankedGoldData(), LogicDataTables.GetBankedElixirData(),
                LogicDataTables.GetBankedDarkElixirData(), LogicDataTables.GetBankedGold2Data(), LogicDataTables.GetBankedElixir2Data() };
            int multiplier = player.GetVariableById(171);
            int[] amounts = new int[banks.Length];
            bool payout = granted.Size() > 0;
            for (int i = 0; i < banks.Length; i++)
            {
                amounts[i] = player.GetResourceCount(banks[i]);
                payout |= amounts[i] != 0;
            }
            if (payout)
            {
                this.m_level.GetOfferManager().RefreshStatus();
                this.m_level.GetGameListener()?.SeasonBankPaidOut(amounts[0], amounts[1], amounts[2], amounts[3], amounts[4],
                    multiplier, premium, granted, converted);
                for (int i = 0; i < banks.Length; i++)
                {
                    var currency = banks[i].GetResourceReferenceData();
                    int balance = player.GetResourceCount(currency) + amounts[i] * LogicMath.Max(1, multiplier);
                    player.CommodityCountChangeHelper(0, banks[i], -amounts[i]);
                    player.SetResourceCap(banks[i], 0);
                    player.SetResourceCount(currency, balance);
                    player.GetChangeListener()?.CommodityCountChanged(0, currency, balance);
                }
            }
            this.ResetBanks(player);
            this.ResetPerks(player);
        }

        private void ResetBanks(LogicClientAvatar player)
        {
            int homeScale = LogicDataTables.GetTownHallLevel(player.GetTownHallLevel())?.GetSeasonPassResourceScalingPercentage() ?? 100;
            int builderScale = LogicDataTables.GetTownHallLevel(player.GetVillage2TownHallLevel())?.GetSeasonPassResourceScalingPercentage2() ?? 100;
            this.m_hvBankStartSize = LogicDataTables.GetGlobalByName("SEASON_PASS_HV_BANK_START_SIZE", null).GetNumberValue() * homeScale / 100;
            this.m_bbBankStartSize = LogicDataTables.GetGlobalByName("SEASON_PASS_BB_BANK_START_SIZE", null).GetNumberValue() * builderScale / 100;
            player.SetVariableById(LogicBattlePassManager.SEASON_BANK_VARIABLE, this.m_hvBankStartSize);
            player.SetVariableById(LogicBattlePassManager.BUILDER_SEASON_BANK_VARIABLE, this.m_bbBankStartSize);
            LogicEventRewardTrackUtil.RefreshBankCapacity(player);
        }

        private void ResetPerks(LogicClientAvatar player)
        {
            var perks = LogicVariableData.GetAllPassPerkData();
            for (int i = 0; i < perks.Size(); i++)
                player.SetVariable(perks[i], 0);
            player.SetVariableById(LogicEventRewardTrackUtil.PROSPECTOR_VARIABLE, LogicEventRewardTrackUtil.GetProspectorVariableData().GetDefaultValue());
            LogicEventRewardTrackUtil.RefreshProspector(this.m_level);
        }

        public void LoadingFinished()
        {
            if (this.m_activeEventId == 0 || this.m_activeEventEndTime < 1 || this.m_level.GetState() != 1)
                return;

            LogicReengagementManager reengagementManager = this.m_level.GetReengagementManager();
            if (reengagementManager.IsFlowActive() && !reengagementManager.HasFinishedPart(LogicReengagementManager.PART_CHALLENGES_FINISHED))
                return;

            int now = this.m_level.GetGameMode().GetCurrentTime();
            this.m_event = this.m_level.GetCalendar().GetCalendarEventById(this.m_activeEventId);

            if (this.m_event == null)
            {
                if (this.m_activeEventEndTime < now)
                    this.EndSeason();
                return;
            }

            if (!this.m_event.IsActive(now))
                this.EndSeason();
            else if (!this.m_level.GetEventRewardTrackManager().HasTracks(this.m_activeEventId))
                this.StartSeason(this.m_event);
            else
            {
                LogicClientAvatar player = this.m_level.GetPlayerAvatar();
                this.m_activeEventEndTime = this.m_event.GetEndTime();
                player.SetVariableById(124, 1);
                player.SetVariableById(125, 1);
                player.SetVariableById(LogicBattlePassManager.SEASON_BANK_VARIABLE, this.m_hvBankStartSize);
                player.SetVariableById(LogicBattlePassManager.BUILDER_SEASON_BANK_VARIABLE, this.m_bbBankStartSize);
                LogicEventRewardTrackUtil.RefreshBankCapacity(player);
                this.FixPerks(player);
            }

            this.ApplyPendingStamps();
        }

        private void FixPerks(LogicClientAvatar player)
        {
            if (!this.IsSharedStateFixEnabled())
                return;

            bool prospectorChanged = false;
            var perks = LogicVariableData.GetAllPassPerkData();
            for (int i = 0; i < perks.Size(); i++)
            {
                if (player.GetVariable(perks[i]) != 0)
                    continue;
                int value = LogicMath.Max(perks[i].GetDefaultValue(), this.GetClaimedPerkValue(perks[i]));
                if (value != 0)
                {
                    player.SetVariable(perks[i], value);
                    prospectorChanged |= perks[i].GetId() == LogicEventRewardTrackUtil.PROSPECTOR_VARIABLE;
                }
            }

            if (prospectorChanged)
                LogicEventRewardTrackUtil.RefreshProspector(this.m_level);
        }

        private int GetClaimedPerkValue(LogicVariableData perk)
        {
            int value = 0;
            for (int index = 0; index < (this.HasPass() ? 2 : 1); index++)
            {
                var track = this.m_level.GetEventRewardTrackManager().GetTrack(this.m_activeEventId, index);
                for (int i = 0; i < (track?.GetTiers().Size() ?? 0); i++)
                {
                    var reward = track.GetClaimed().IndexOf(i) != -1 ? track.GetClaimedReward(i) : null;
                    if (reward?.GetData() == perk)
                        value = LogicMath.Max(value, reward.GetCount());
                }
            }
            return value;
        }
    }
}
