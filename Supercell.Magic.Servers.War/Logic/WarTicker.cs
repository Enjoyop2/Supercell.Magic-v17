namespace Supercell.Magic.Servers.War.Logic
{
    using System.Collections.Generic;
    using System.Linq;
    using Supercell.Magic.Logic.Message.Alliance;
    using Supercell.Magic.Logic.Message.Alliance.War;
    using Supercell.Magic.Servers.Core;
    using Supercell.Magic.Servers.Core.Network.Message;
    using Supercell.Magic.Servers.Core.Network.Message.Account;
    using Supercell.Magic.Servers.Core.Util;
    using Supercell.Magic.Servers.Core.War;

    /// <summary>Advance wars on the War message thread. The database retains deliveries until the owning service confirms them.</summary>
    public static class WarTicker
    {
        private static readonly Dictionary<(long War, long Clan), (long Version, int RetryAt)> s_sent = new();
        private static int s_nextDelivery;

        public static void Tick()
        {
            if (ServerCore.Id != 0)
                return;

            int now = TimeUtil.GetTimestamp();
            WarStore store = ServerWar.Wars;
            store.Advance(now);
            // Only deserialize the bracket and all of its frozen villages once per broadcast.
            foreach (var group in store.PendingLeagueUpdates().Where(u => Due(0, u.Clan, u.Version, now)).GroupBy(u => u.League))
            {
                var (league, wars) = store.LeagueSnapshot(group.First().Clan);
                foreach (var change in group)
                    SendLeague(league, wars, change.Clan, now, 0, change.Version, change.War);
            }
            foreach (var (id, clan) in store.PendingRemovals())
            {
                if (!Due(id, clan, 0, now))
                    continue;

                WarDocument current = store.Find(clan);
                ServerMessageManager.SendMessage(new WarClanUpdateMessage
                {
                    AccountId = clan, WarId = id,
                    Header = current == null ? null : WarMap.Header(current, clan)
                }, 11);
            }

            foreach (var (war, clan, headerOnly) in store.PendingUpdates())
            {
                if (!Due(war.Id, clan, war.Version, now))
                    continue;

                // An older invitation may have been accepted after a newer war finished.
                bool current = war.Phase != WarPhase.Ended || store.Find(clan)?.Id == war.Id;
                ServerMessageManager.SendMessage(Update(war, clan, now, current, headerOnly), 11);
            }

            if (now < s_nextDelivery)
                return;
            s_nextDelivery = now + 10;
            WarReplayDelivery.Retry(store, now);
            foreach (var pending in store.PendingRewards(readyOnly: true).DistinctBy(r => r.AvatarId))
            {
                ServerMessageManager.SendMessage(new GameAllowServerCommandMessage
                {
                    AccountId = pending.AvatarId, WarId = pending.WarId,
                    ServerCommand = pending.Reward.Command(pending.WarId, pending.Friendly)
                }, 9);
            }
        }

        public static void SendLeague(long clan, int now, long player = 0)
        {
            var (league, wars) = ServerWar.Wars.LeagueSnapshot(clan);
            SendLeague(league, wars, clan, now, player, 0, 0);
        }

        private static void SendLeague(WarLeagueSeason league, List<WarDocument> wars, long clan, int now, long player, long version, long changedId)
        {
            if (league == null)
                return;
            var update = new WarLeagueUpdateMessage
            {
                AccountId = clan, Player = player, Version = version,
                Tier = league.Settled ? ServerWar.Wars.LeagueTier(clan) : league.Tier
            };
            if (league.Start == 0)
            {
                // AllianceWarManager::canSignUpToLeague (0x10014c8ac) checks type 3 before a match exists.
                if (league.Due > 0)
                {
                    var waiting = new AllianceWarHeaderData();
                    waiting.SetAllianceWarType(3);
                    waiting.SetAllianceWarState((int)WarPhase.Searching);
                    waiting.SetAllianceWarStateId(league.Id);
                    update.Headers.Add(waiting);
                }
                ServerMessageManager.SendMessage(update, 11);
                return;
            }
            var data = WarLeagueMap.Data(league, wars, now);
            var header = data.GetWarLeagueHeaderData();
            if (league.Settled && now >= header.GetBonusExpiryTime())
            {
                ServerMessageManager.SendMessage(update, 11);
                return;
            }
            foreach (var war in wars.Where(w => w.Teams.Any(t => t.ClanId == clan))
                         .OrderByDescending(w => w.Phase == WarPhase.Battle).ThenByDescending(w => w.Round))
                update.Headers.Add(WarMap.Header(war, clan));

            var changed = wars.Find(w => w.Id == changedId);
            if (changed == null || league.Settled)
                update.Messages.Add(data);
            else
            {
                var summary = new WarLeagueWarHeaderUpdatedMessage();
                summary.SetWarLeagueHeaderData(header);
                summary.SetUpdatedWarLeagueAllianceEntries(data.GetWarLeagueAllianceEntryList());
                var entries = data.GetWarLeagueWarEntryList();
                for (int i = 0; i < entries.Size(); i++)
                {
                    var entry = entries[i];
                    if (entry.GetWarDay() == changed.Round && (long)entry.GetAllianceIdA() == changed.Teams[0].ClanId)
                    {
                        var score = new WarLeagueWarEntryUpdatedMessage();
                        score.SetWarLeagueWarEntry(entry);
                        update.Messages.Add(score);
                        break;
                    }
                }
                update.Messages.Add(summary);
            }
            ServerMessageManager.SendMessage(update, 11);
        }

        private static bool Due(long war, long clan, long version, int now)
        {
            var key = (war, clan);
            if (s_sent.TryGetValue(key, out var sent) && sent.Version == version && now < sent.RetryAt)
                return false;

            s_sent[key] = (version, now + 5);
            return true;
        }

        public static void Acknowledge(WarClanUpdateAckMessage message)
        {
            if (message.SenderType != 11)
                return;
            ServerWar.Wars.AcknowledgeUpdate(message.WarId, message.AccountId, message.Version);
            Confirm(message.WarId, message.AccountId, message.Version);
        }

        public static void Acknowledge(WarLeagueUpdateMessage message)
        {
            ServerWar.Wars.AcknowledgeLeagueUpdate(message.AccountId, message.Version);
            Confirm(0, message.AccountId, message.Version);
        }

        private static void Confirm(long war, long clan, long version)
        {
            var key = (war, clan);
            if (s_sent.TryGetValue(key, out var sent) && sent.Version == version)
                s_sent.Remove(key);
        }

        public static void Acknowledge(WarRewardAckMessage message)
        {
            if (message.SenderType == 9)
                ServerWar.Wars.AcknowledgeReward(message.WarId, message.AccountId);
        }

        private static WarClanUpdateMessage Update(WarDocument war, long clan, int now, bool current, bool headerOnly)
        {
            WarTeam team = war.Teams.Single(t => t.ClanId == clan);
            var update = new WarClanUpdateMessage
            {
                AccountId = clan, WarId = war.Id, Version = war.Version, StartingLevel = team.Level
            };
            if (!headerOnly && war.Phase == WarPhase.Ended && !war.Friendly)
            {
                update.Result = team.Result;
                update.Experience = team.Experience;
            }

            if (!current)
                return update;

            update.Header = WarMap.Header(war, clan);
            if (headerOnly)
                return update;

            update.Map = WarMap.Data(war, clan, now);
            foreach (WarAttack attack in war.Attacks)
            {
                var attacker = war.Member(attack.AttackerId);
                var defender = war.Member(attack.DefenderId);
                var entry = WarMap.Member(war, defender, clan, now);
                if (!attack.Finished)
                {
                    var started = new AllianceWarAttackEventMessage();
                    started.SetAllianceWarMemberEntry(entry);
                    update.Events.Add((attack.LiveReplayId, started));
                    continue;
                }

                var result = new AllianceWarAttackResultsMessage();
                result.SetAttackerEntry(WarMap.Member(war, attacker, clan, now));
                result.SetDefenderEntry(entry);
                result.SetAttackerTeam(WarMap.TeamHeader(war.Teams.First(t => t.ClanId == attacker.ClanId)));
                result.SetDefenderTeam(WarMap.TeamHeader(war.Teams.First(t => t.ClanId == defender.ClanId)));
                result.SetBattleReportWarStreamEntry(WarMap.Report(war, attack));
                update.Events.Add((attack.LiveReplayId, result));
            }
            return update;
        }
    }
}
