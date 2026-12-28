namespace Supercell.Magic.Servers.Stream.Logic
{
    using System;
    using System.Collections.Generic;
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.Message.Alliance;
    using Supercell.Magic.Logic.Message.Alliance.War;
    using Supercell.Magic.Servers.Core;
    using Supercell.Magic.Servers.Core.Database.Document;
    using Supercell.Magic.Servers.Core.Network;
    using Supercell.Magic.Servers.Core.Network.Message;
    using Supercell.Magic.Servers.Core.Network.Message.Account;
    using Supercell.Magic.Servers.Core.Network.Message.Request;
    using Supercell.Magic.Servers.Core.Network.Request;
    using Supercell.Magic.Servers.Core.War;

    /// <summary>Stream owns the clan, its member sessions and the persisted copy of its current war header.</summary>
    public static class WarClanUpdates
    {
        private static readonly Dictionary<(long War, long Clan), HashSet<(long Replay, bool Finished)>> s_announced = new();

        public static void League(WarLeagueUpdateMessage update)
        {
            if (AllianceManager.TryGet(update.AccountId, out Alliance clan) && !ApplyLeague(clan, update))
                return;
            if (update.Version > 0 && update.Player == 0)
                ServerMessageManager.SendMessage(new WarLeagueUpdateMessage
                {
                    AccountId = update.AccountId, Version = update.Version
                }, ServerManager.GetWarSocket());
        }

        private static bool ApplyLeague(Alliance clan, WarLeagueUpdateMessage update)
        {
            int previous = clan.Header.GetWarLeague();
            if (previous != update.Tier)
            {
                clan.Header.SetWarLeague(update.Tier);
                if (!ServerStream.AllianceDatabase.InsertOrUpdate(clan.Id, ServerDocument.Save(clan)).GetAwaiter().GetResult().Success)
                {
                    clan.Header.SetWarLeague(previous);
                    return false;
                }
            }
            clan.LeagueHeaders = update.Headers;
            if (update.Player != 0)
            {
                var session = clan.GetCurrentOnlineMemberSession(update.Player);
                session?.SendPiranhaMessage(clan.GetAllianceFulEntryUpdateMessage(), 1);
                foreach (var message in update.Messages)
                    session?.SendPiranhaMessage(message, 1);
            }
            else
            {
                clan.SendPiranhaMessage(clan.GetAllianceFulEntryUpdateMessage(), 1);
                foreach (var message in update.Messages)
                    clan.SendPiranhaMessage(message, 1);
            }
            return true;
        }

        public static void Receive(WarClanUpdateMessage update)
        {
            if (update.SenderType != ServerCore.WAR)
                return;
            if (AllianceManager.TryGet(update.AccountId, out Alliance clan))
            {
                if (!Apply(clan, update))
                    return;

                int level = clan.Header.GetExpLevel();
                if (update.Result >= 0 && level > Math.Max(1, update.StartingLevel) && clan.Members.Count > 0)
                {
                    PromoteMembers(clan, level, update);
                    return;
                }
            }
            Acknowledge(update);
        }

        private static void PromoteMembers(Alliance clan, int level, WarClanUpdateMessage update)
        {
            // War retains the settlement and retries it if any Game write or reply is lost.
            int remaining = clan.Members.Count;
            foreach (long memberId in clan.Members.Keys)
            {
                var game = ServerManager.GetDocumentSocket(9, memberId);
                if (game == null)
                    return;
                ServerRequestManager.Create(new WarPromotionRequestMessage
                {
                    AvatarId = memberId, AllianceId = clan.Id, Level = level
                }, game, 4, args =>
                {
                    if (args.ResponseMessage is WarPromotionResponseMessage { SenderType: 9, Success: true } response
                        && response.SenderId == game.ServerId && --remaining == 0)
                        Acknowledge(update);
                });
            }
        }

        private static void Acknowledge(WarClanUpdateMessage update)
        {
            ServerMessageManager.SendMessage(new WarClanUpdateAckMessage
            {
                AccountId = update.AccountId, WarId = update.WarId, Version = update.Version
            }, ServerManager.GetWarSocket());
        }

        private static bool Apply(Alliance clan, WarClanUpdateMessage update)
        {
            bool sameWar = clan.WarHeader?.GetAllianceWarStateId() == update.WarId;
            // Version zero retires a cancelled search. A different war may already have replaced it.
            if (update.Version == 0 && !sameWar)
                return true;

            bool duplicate = update.Version > 0 && sameWar && clan.WarVersion >= update.Version;
            if (!duplicate)
            {
                AllianceWarHeaderData previous = clan.WarHeader;
                long previousVersion = clan.WarVersion;
                if (update.Version == 0 || update.Header != null)
                {
                    clan.WarHeader = update.Header;
                    clan.WarVersion = update.Version;
                }
                if (update.Result >= 0 && clan.SettledWars.Add(update.WarId))
                    ApplyResult(clan, update);

                if (!ServerStream.AllianceDatabase.InsertOrUpdate(clan.Id, ServerDocument.Save(clan)).GetAwaiter().GetResult().Success)
                {
                    clan.WarHeader = previous;
                    clan.WarVersion = previousVersion;
                    return false;
                }
            }

            if (!duplicate)
                Broadcast(clan, update);
            return true;
        }

        private static void ApplyResult(Alliance clan, WarClanUpdateMessage update)
        {
            AllianceHeaderEntry header = clan.Header;
            if (update.Result == 1)
                header.SetWarWinCount(header.GetWarWinCount() + 1);
            else if (update.Result == 2)
                header.SetWarTieCount(header.GetWarTieCount() + 1);
            else
                header.SetWarLostCount(header.GetWarLostCount() + 1);

            header.SetWarWinStreak(update.Result == 1 ? header.GetWarWinStreak() + 1 : 0);
            int experience = header.GetExpPoints() + update.Experience;
            int level = Math.Max(1, header.GetExpLevel());
            while (level < LogicDataTables.GetAllianceLevelCount())
            {
                int needed = LogicDataTables.GetAllianceLevel(level).GetExpPoints();
                if (needed <= 0 || experience < needed)
                    break;
                experience -= needed;
                level++;
            }
            header.SetExpPoints(experience);
            header.SetExpLevel(level);
            clan.LastSettledWar = update.WarId;
        }

        private static void Broadcast(Alliance clan, WarClanUpdateMessage update)
        {
            clan.SendPiranhaMessage(clan.GetAllianceFulEntryUpdateMessage(), 1);
            if (update.Map == null)
                return;

            clan.SendPiranhaMessage(update.Map, 1);
            var key = (update.WarId, (long)clan.Id);
            if (!s_announced.TryGetValue(key, out var sent))
                s_announced[key] = sent = new();

            foreach (var (id, message) in update.Events)
            {
                if (sent.Add((id, message is AllianceWarAttackResultsMessage)))
                    clan.SendPiranhaMessage(message, 1);
            }
            if (update.Header.GetAllianceWarState() == (int)WarPhase.Ended)
                s_announced.Remove(key);
        }
    }
}
