namespace Supercell.Magic.Logic.Manager
{
    using System.Collections.Generic;
    using Supercell.Magic.Logic.Avatar;
    using Supercell.Magic.Logic.Calendar;
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.Helper;
    using Supercell.Magic.Logic.Offer;
    using Supercell.Magic.Titan.Json;
    using Supercell.Magic.Logic.Level;

    public sealed class LogicChainOfferManager
    {
        private readonly LogicLevel m_level;
        private readonly List<(int Id, int End, List<int> Steps)> m_claims = new();

        public LogicChainOfferManager(LogicLevel level)
        {
            this.m_level = level;
        }

        private int GetClaimsIndex(int eventId) => this.m_claims.FindIndex(entry => entry.Id == eventId);

        public bool IsClaimed(int eventId, int step)
        {
            int index = this.GetClaimsIndex(eventId);
            return index != -1 && this.m_claims[index].Steps.Contains(step);
        }

        private LogicCalendarEventChainOffer GetEvent(int id) => this.m_level.GetCalendar().GetCalendarEventById(id) as LogicCalendarEventChainOffer;
        public int GetStepCount(int offerId) => this.GetEvent(offerId)?.GetStepCount() ?? 0;
        public bool IsAvailable(int offerId, int step)
        {
            return this.m_level.GetState() == 1 && this.GetClaimsIndex(offerId) != -1 && (uint) step < this.GetStepCount(offerId)
                && this.GetEvent(offerId).IsActive(this.m_level.GetGameMode().GetCurrentTime())
                && !this.IsClaimed(offerId, step) && (step == 0 || this.IsClaimed(offerId, step - 1));
        }

        public int GetStepType(int offerId, int step)
        {
            return this.GetEvent(offerId).GetStepType(step);
        }

        public int GetDiamondCost(int offerId, int step) => this.GetEvent(offerId).GetDiamondCost(step);

        public void DeliverStep(int offerId, int step, LogicClientAvatar player)
        {
            var bundle = (LogicDeliverableBundle) this.GetEvent(offerId).GetDeliverables(step).CloneFinal(player);
            for (int i = 0; i < bundle.GetDeliverableCount(); i++)
            {
                LogicDeliverable item = bundle.GetDeliverable(i);
                if (item.GetDeliverableType() == 1 && item.GetData() == LogicDataTables.GetDiamondsData())
                    player.AddFreeDiamonds(((LogicDeliverableResource) item).GetResourceAmount(), 31);
                else
                    LogicDeliveryHelper.Deliver(this.m_level, item);
            }
        }

        public void StepPurchased(int offerId, int step, bool paid)
        {
            LogicCalendarEventChainOffer chain = this.GetEvent(offerId);
            if (this.m_level.GetState() != 1 || chain == null)
                return;
            LogicDeliverableBundle bundle = chain.GetDeliverables(step);
            if (chain.IsPurchaseStep(step))
            {
                var purchases = this.GetPurchases(chain.GetChainOfferId());
                int index = 0;
                for (int i = 0; i < step; i++)
                    if (chain.IsPurchaseStep(i))
                        index++;
                bundle = index < purchases.Count ? purchases[index].GetDeliverableBundle() : null;
            }
            this.Claim(chain, step, paid ? 1 : 0, bundle);
            this.RefreshChain(chain);
        }

        internal void Load(LogicJSONObject json)
        {
            this.m_claims.Clear();
            var entries = json.GetJSONArray("chain_offers");
            for (int i = 0; i < (entries?.Size() ?? 0); i++)
            {
                var row = entries.GetJSONObject(i);
                if (row == null)
                    continue;
                var steps = new List<int>();
                var claimed = row.GetJSONArray("claimed_steps");
                for (int j = 0; j < (claimed?.Size() ?? 0); j++)
                    steps.Add(claimed.GetJSONNumber(j)?.GetIntValue() ?? -1);
                this.m_claims.Add((LogicJSONHelper.GetInt(row, "event_id", 0), LogicJSONHelper.GetInt(row, "event_end_time", 0), steps));
            }
        }

        internal LogicJSONObject Save()
        {
            var json = new LogicJSONObject();
            var entries = new LogicJSONArray();
            foreach (var entry in this.m_claims)
            {
                var row = new LogicJSONObject();
                row.Put("event_id", new LogicJSONNumber(entry.Id));
                row.Put("event_end_time", new LogicJSONNumber(entry.End));
                var steps = new LogicJSONArray();
                foreach (int step in entry.Steps)
                    steps.Add(new LogicJSONNumber(step));
                row.Put("claimed_steps", steps);
                entries.Add(row);
            }
            json.Put("chain_offers", entries);
            return json;
        }

        internal void Tick()
        {
            if (this.m_level.GetState() != 1)
                return;
            int now = this.m_level.GetGameMode().GetCurrentTime();
            this.m_claims.RemoveAll(entry => entry.End < now);
        }

        internal void Register(LogicCalendarEventChainOffer entry)
        {
            if (this.m_level.GetState() == 1)
            {
                int index = this.GetClaimsIndex(entry.GetId());
                if (index != -1)
                    this.m_claims[index] = (entry.GetId(), entry.GetEndTime(), this.m_claims[index].Steps);
                else
                    this.m_claims.Add((entry.GetId(), entry.GetEndTime(), new List<int>()));
            }
        }

        internal void Refresh()
        {
            int now = this.m_level.GetGameMode().GetCurrentTime();
            var active = new HashSet<int>();
            var events = this.m_level.GetCalendar().GetActiveCalendarEvents();
            for (int i = 0; i < events.Size(); i++)
            {
                if (events[i] is LogicCalendarEventChainOffer chain)
                {
                    this.Register(chain);
                    active.Add(chain.GetId());
                }
            }

            this.m_claims.RemoveAll(entry => entry.End < now && !active.Contains(entry.Id));

            foreach (var entry in this.m_claims.ToArray())
            {
                if (this.GetEvent(entry.Id) is LogicCalendarEventChainOffer chain)
                    this.RefreshChain(chain);
            }
        }

        // Equal priorities keep calendar order.
        private List<LogicCalendarEventOffer> GetPurchases(string chainOfferId)
        {
            var offers = new List<LogicCalendarEventOffer>();
            if (string.IsNullOrEmpty(chainOfferId))
                return offers;
            var events = this.m_level.GetCalendar().GetCalendarEvents();
            for (int i = 0; i < events.Size(); i++)
            {
                if (events[i] is not LogicCalendarEventOffer offer || offer.GetChainOfferId() != chainOfferId)
                    continue;
                int index = offers.Count;
                while (index > 0 && offers[index - 1].GetPriority() > offer.GetPriority())
                    index--;
                offers.Insert(index, offer);
            }
            return offers;
        }

        internal void ApplyPurchase(LogicOffer offer)
        {
            if (!offer.IsChronosOffer() || this.m_level.GetState() != 1 || !this.FindPurchaseStep(offer, out LogicCalendarEventChainOffer chain, out int step, out LogicCalendarEventOffer purchase) ||
                !this.IsAvailable(chain.GetId(), step))
                return;
            this.Claim(chain, step, 2, purchase.GetDeliverableBundle());
            this.RefreshChain(chain);
        }

        public bool IsPurchaseAvailable(LogicOffer offer)
        {
            return this.FindPurchaseStep(offer, out LogicCalendarEventChainOffer chain, out int step, out _) && this.IsAvailable(chain.GetId(), step);
        }

        private bool FindPurchaseStep(LogicOffer offer, out LogicCalendarEventChainOffer chain, out int step, out LogicCalendarEventOffer purchase)
        {
            LogicCalendar calendar = this.m_level.GetCalendar();
            chain = null;
            step = -1;
            purchase = offer.IsChronosOffer() ? calendar.GetCalendarEventById(offer.GetOriginalId()) as LogicCalendarEventOffer : null;
            if (string.IsNullOrEmpty(purchase?.GetChainOfferId()))
                return false;

            int index = this.GetPurchases(purchase.GetChainOfferId()).IndexOf(purchase);
            var events = calendar.GetCalendarEvents();
            for (int i = 0; i < events.Size(); i++)
            {
                if (events[i] is not LogicCalendarEventChainOffer candidate || candidate.GetChainOfferId() != purchase.GetChainOfferId() ||
                    !candidate.IsActive(this.m_level.GetGameMode().GetCurrentTime()))
                    continue;
                int remaining = index;
                for (int j = 0; j < candidate.GetStepCount(); j++)
                {
                    if (!candidate.IsPurchaseStep(j) || remaining-- != 0)
                        continue;
                    chain = candidate;
                    step = j;
                    return true;
                }
            }

            return false;
        }

        private List<int> GetClaims(LogicCalendarEventChainOffer chain)
        {
            int index = this.GetClaimsIndex(chain.GetId());
            if (index == -1)
            {
                index = this.m_claims.Count;
                this.m_claims.Add((chain.GetId(), chain.GetEndTime(), new List<int>()));
            }

            return this.m_claims[index].Steps;
        }

        private void RefreshChain(LogicCalendarEventChainOffer chain)
        {
            List<int> claimed = this.GetClaims(chain);
            var purchases = chain.IsActive(this.m_level.GetGameMode().GetCurrentTime()) ? this.GetPurchases(chain.GetChainOfferId()) : null;
            int purchase = 0;
            LogicBuildingData worker = null;
            int count = 0;
            var workers = new List<(int Step, int Count, LogicDeliverableBundle Bundle)>();
            for (int step = 0; step < chain.GetStepCount(); step++)
            {
                LogicDeliverableBundle bundle = chain.GetDeliverables(step);
                if (chain.IsPurchaseStep(step))
                    bundle = purchases != null && purchase < purchases.Count ? purchases[purchase++].GetDeliverableBundle() : null;
                if (claimed.Contains(step) || bundle == null || bundle.GetDeliverableCount() == 0)
                    continue;

                bool owned = true;
                int stepWorkers = 0;
                for (int j = 0; j < bundle.GetDeliverableCount(); j++)
                {
                    LogicDeliverable item = bundle.GetDeliverable(j);
                    if (item.GetDeliverableType() is not (3 or 9 or 12) || item.IsAvailable(this.m_level, 0))
                        owned = false;
                    if (item is LogicDeliverableBuilding building && building.GetBuildingData()?.IsWorkerBuilding() == true)
                    {
                        worker ??= building.GetBuildingData();
                        stepWorkers++;
                    }
                }
                if (owned)
                    this.Claim(chain, step, 0, bundle);
                if (stepWorkers > 0)
                {
                    workers.Add((step, stepWorkers, bundle));
                    count += stepWorkers;
                }
            }

            if (worker == null)
                return;
            int village = worker.GetVillageType();
            int townHall = this.m_level.GetHomeOwnerAvatar().GetTownHallLevel(village);
            int limit = LogicDataTables.GetTownHallLevel(townHall).GetUnlockedBuildingCount(worker);
            count += this.m_level.GetPurchasedBuildingCountPerData(worker, village);
            foreach (var reward in workers)
            {
                if (count <= limit)
                    break;
                this.Claim(chain, reward.Step, 0, reward.Bundle);
                count -= reward.Count;
            }
        }

        // Record the claim before refresh can trigger it again.
        private void Claim(LogicCalendarEventChainOffer chain, int step, int source, LogicDeliverableBundle bundle)
        {
            int id = chain.GetId();
            if (this.IsClaimed(id, step))
                return;
            this.GetClaims(chain).Add(step);
            this.m_level.GetOfferManager().RefreshStatus();
            this.m_level.GetGameListener()?.ChainOfferStepClaimed(id, step);
            this.NotifyChainRewards(id, step, source, bundle);
        }

        private void NotifyChainRewards(int id, int step, int source, LogicDeliverableBundle bundle)
        {
            var listener = this.m_level.GetPlayerAvatar()?.GetChangeListener();
            if (listener == null || bundle == null)
                return;
            for (int i = 0; i < bundle.GetDeliverableCount(); i++)
            {
                LogicDeliverable item = bundle.GetDeliverable(i);
                if (item.GetData() != null)
                    listener.ChainOfferRewardClaimed(id, step, source, item.GetData(), LogicChainOfferManager.GetRewardCount(item), i);
            }
        }

        private static int GetRewardCount(LogicDeliverable item)
        {
            return item.GetDeliverableType() switch
            {
                1 => ((LogicDeliverableResource) item).GetResourceAmount(),
                8 => ((LogicDeliverableBooster) item).GetBoosterAmount(),
                19 => ((LogicDeliverableConsumable) item).GetConsumableAmount(),
                20 => ((LogicDeliverableRandomRewardBox) item).GetAmount(),
                21 => ((LogicDeliverableRewardBox) item).GetAmount(),
                _ => 1
            };
        }
    }
}
