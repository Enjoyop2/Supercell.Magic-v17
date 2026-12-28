namespace Supercell.Magic.Servers.Game.Logic
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Runtime.CompilerServices;
    using Supercell.Magic.Logic.Command.Server;
    using Supercell.Magic.Logic.Offer;
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Servers.Core.Helper;
    using Supercell.Magic.Servers.Core;
    using Supercell.Magic.Servers.Core.Database;
    using Supercell.Magic.Servers.Core.Database.Document;
    using Supercell.Magic.Servers.Core.Network.Message.Account;
    using Supercell.Magic.Servers.Core.Network.Message.Request;
    using Supercell.Magic.Servers.Core.Network.Message.Session;
    using Supercell.Magic.Servers.Game.Session;

    // These operations run on Game's receive thread, serialized with village checkpoints.
    internal static class AdminActions
    {
        // v17 exposes these fields only through the native codec.
        [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "m_diamondsCount")]
        private static extern ref int Amount(LogicDiamondsAddedCommand command);
        [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "m_deliverableBundle")]
        private static extern ref LogicDeliverableBundle Bundle(LogicDeliverOfferPurchaseCommand command);

        internal static AdminResponseMessage Deliver(GameAllowServerCommandMessage request)
        {
            var result = new AdminResponseMessage();
            var command = request.ServerCommand;
            if (!GameAvatarManager.TryGet(request.AccountId, out var player) ||
                !GameDocument.IsAdminCommand(command) && command is not LogicDeliverOfferPurchaseCommand)
                return result;

            if (command is LogicDiamondsAddedCommand gems)
            {
                long balance = player.LogicClientAvatar.GetDiamonds() + player.UnappliedCommands()
                    .OfType<LogicDiamondsAddedCommand>().Sum(pending => (long)Amount(pending));
                if (balance is < 0 or > int.MaxValue) return result;
                int delta = (int)Math.Clamp((long)Amount(gems), -balance, int.MaxValue - balance);
                if (delta == 0) return result;
                result.Count = Amount(gems) = delta;
            }
            else if (command is LogicDeliverOfferPurchaseCommand offer && !FitsInventory(player, Bundle(offer)))
                return result;

            // Record before publishing. Home's normal end-of-turn acknowledgement
            // consumes the queue and persists the resulting village in the same write.
            player.QueueServerCommand(command);
            try
            {
                result.Success = command is LogicAddAvatarBanInfoCommand or LogicRevokeAvatarBanInfoCommand
                    ? SaveBan(player, command is LogicAddAvatarBanInfoCommand)
                    : ServerGame.GameDatabase.InsertOrUpdate(player.Id, ServerDocument.Save(player)).GetAwaiter().GetResult().Success;
            }
            finally
            {
                if (!result.Success) player.ServerCommands.Remove(player.ServerCommands.Size() - 1);
            }
            if (result.Success && player.CurrentSession?.GameState is GameHomeState)
            {
                player.CurrentSession.SendMessage(new HomeServerCommandAllowedMessage { ServerCommand = command }, 10);
                result.Live = true;
            }
            return result;
        }

        private static IEnumerable<LogicDeliverable> PendingItems(GameAvatar player)
        {
            foreach (var offer in player.UnappliedCommands().OfType<LogicDeliverOfferPurchaseCommand>())
            {
                var bundle = Bundle(offer);
                if (bundle == null) continue;
                for (int i = 0; i < bundle.GetDeliverableCount(); i++)
                    yield return bundle.GetDeliverable(i);
            }
        }

        // Admin sends one item per grant. Native delivery adds signed 32-bit counts
        // without checking overflow, including when several grants await the same turn.
        private static bool FitsInventory(GameAvatar player, LogicDeliverableBundle bundle)
        {
            if (bundle?.GetDeliverableCount() != 1) return false;
            var avatar = player.LogicClientAvatar;
            switch (bundle.GetDeliverable(0))
            {
                case LogicDeliverableResource resource:
                    var data = resource.GetResourceData();
                    if (data == null || resource.GetResourceAmount() <= 0) return false;
                    long resources = avatar.GetResourceCount(data) + PendingItems(player).OfType<LogicDeliverableResource>()
                        .Where(item => item.GetResourceData() == data).Sum(item => (long)item.GetResourceAmount());
                    return resources + resource.GetResourceAmount() <= int.MaxValue;
                case LogicDeliverableBooster booster:
                    var itemData = booster.GetBoosterData();
                    if (itemData == null || booster.GetBoosterAmount() <= 0) return false;
                    long boosters = avatar.GetBoosterCount(itemData) + PendingItems(player).OfType<LogicDeliverableBooster>()
                        .Where(item => item.GetBoosterData() == itemData).Sum(item => (long)item.GetBoosterAmount());
                    return boosters + booster.GetBoosterAmount() <= int.MaxValue;
                default:
                    return true;
            }
        }

        // Proxy checks the account at login. Commit that flag with the corresponding
        // native avatar command and never clear a separately locked account.
        private static bool SaveBan(GameAvatar player, bool banned)
        {
            using var db = DatabaseStorage.OpenConnection();
            using var tx = db.BeginWrite();
            using var sql = db.CreateCommand();
            sql.Transaction = tx;
            var d = DatabaseStorage.Dialect;
            sql.CommandText = $"""
                UPDATE documents SET json={d.JsonSet(d.JsonSet("json", "state", "@state"), "stateArg", "@reason")},cas=cas+1
                WHERE bucket='magic-players' AND doc_key=@account AND {d.JsonNumber("state")} IN (0,2)
                """;
            sql.Bind("@account", "account-" + (long)player.Id);
            sql.Bind("@state", (int)(banned ? AccountState.BANNED : AccountState.NORMAL));
            sql.Bind("@reason", banned ? "Banned by administrator" : "");
            if (sql.ExecuteNonQuery() != 1) return false;
            sql.CommandText = "UPDATE documents SET json=@body,cas=cas+1 WHERE bucket='magic-players' AND doc_key=@game";
            sql.Bind("@game", ServerGame.GameDatabase.BuildKeyName(player.Id));
            sql.Bind("@body", ServerDocument.Save(player));
            if (sql.ExecuteNonQuery() != 1) return false;
            tx.Commit();
            return true;
        }

        internal static AdminResponseMessage Handle(AdminRequestMessage request)
        {
            var result = new AdminResponseMessage { Success = true };
            switch (request.Operation)
            {
                case AdminOperation.Presence:
                    result.Players = GameSessionManager.Active.Select(s => (long)s.AccountId).ToArray();
                    break;
                case AdminOperation.Kick:
                case AdminOperation.KickAll:
                    foreach (var session in GameSessionManager.Active)
                        if (request.Operation == AdminOperation.KickAll || (long)session.AccountId == request.Player)
                        {
                            session.SendMessage(new StopSessionMessage { Reason = 0 }, 1);
                            result.Count++;
                        }
                    break;
                case AdminOperation.MemberLevel:
                    result.Success = request.Level > 0 && request.Level <= LogicDataTables.GetAllianceLevelCount()
                        && GameAvatarManager.TryGet(request.Player, out var member)
                        && member.ApplyWarPromotion(request.Clan, new LogicAllianceExpEarnedCommand(request.Level),
                            ServerGame.GameDatabase, allowDecrease: true);
                    break;
                case AdminOperation.ReloadCalendar:
                    ResourceManager.ReloadCalendar();
                    foreach (var session in GameSessionManager.Active)
                    {
                        // Battle and replay simulations get the refreshed calendar on return home.
                        if (session.GameState is not GameHomeState) continue;
                        byte[] bytes = GameSession.Calendar(session.GameAvatar.LogicClientAvatar);
                        var update = new LogicUpdateCalendarEventsCommand();
                        CalendarCommand.Set(update, bytes);
                        session.GameAvatar.AddServerCommand(update);
                        result.Count++;
                    }
                    break;
                default:
                    result.Success = false;
                    break;
            }
            return result;
        }
    }
}
