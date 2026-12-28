namespace Supercell.Magic.Servers.Game.Logic
{
    using System;
    using System.Collections.Generic;
    using System.Data.Common;
    using System.Text;
    using Supercell.Magic.Logic.Command;
    using Supercell.Magic.Logic.Command.Server;
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.Message.Account;
    using Supercell.Magic.Servers.Core.Database;
    using Supercell.Magic.Servers.Core.Database.Document;
    using Supercell.Magic.Servers.Core.Network.Message.Account;
    using Supercell.Magic.Servers.Core.Network.Message.Session;
    using Supercell.Magic.Servers.Core.Util;
    using Supercell.Magic.Servers.Game.Session;
    using Supercell.Magic.Titan.Message;

    internal static class Billing
    {
        // Local testing only. No purchase submitted by a client is proof of payment.
        internal static bool Sandbox => Environment.GetEnvironmentVariable("MAGIC_BILLING_SANDBOX") == "1";

        internal static void Select(GameSession session, BillingOffer offer)
        {
            var player = session.GameAvatar;
            if (offer == null || offer.Package == null ||
                player.HasServerCommandOfType(LogicCommandType.DELIVER_OFFER_PURCHASE) ||
                player.HasServerCommandOfType(LogicCommandType.OFFER_STATE_UPDATED))
            {
                session.PendingOffer = null;
                return;
            }

            if (offer.ClaimProduct != null)
            {
                var claim = new SCIDBillingRequestMessage();
                claim.SetProdID(offer.ClaimProduct);
                claim.SetTID(offer.ClaimId);
                claim.SetValue248(offer.Package);
                session.PendingOffer = offer;
                Process(session, claim, offer);
                session.PendingOffer = null;
                return;
            }
            if (!Sandbox)
                return;

            session.PendingOffer = offer;
            if (offer.State == 1 && !player.HasServerCommandOfType(LogicCommandType.CONTINUE_OFFER_PURCHASE))
            {
                var next = new LogicContinueOfferPurchaseCommand();
                next.SetOfferId(offer.Uid);
                player.AddServerCommand(next);
            }
        }

        internal static void Cancel(GameSession session, BillingCancelledByClientMessage message)
        {
            var products = message.GetProductNames();
            for (int i = 0; session.PendingOffer != null && i < (products?.Size() ?? 0); i++)
            {
                if (products[i] != session.PendingOffer.Package.GetName())
                    continue;
                var cancel = new LogicOfferStateUpdatedCommand();
                cancel.SetOfferId(session.PendingOffer.Uid);
                cancel.SetOfferState(5);
                session.PendingOffer = null;
                session.GameAvatar.AddServerCommand(cancel);
            }
        }

        internal static void Process(GameSession session, BillingRequestMessage purchase) => Process(session, purchase, null);

        private static void Process(GameSession session, BillingRequestMessage purchase, BillingOffer chronos)
        {
            string product = purchase.GetProdID();
            string tid = purchase.GetTID();
            if (chronos == null && purchase is SCIDBillingRequestMessage scid)
            {
                if (string.IsNullOrWhiteSpace(scid.GetValue232()))
                    tid = null;
                else if (string.IsNullOrEmpty(tid))
                    tid = BillingOffer.TransactionId(scid.GetValue232());
            }

            if (Sandbox && session.GameState is GameHomeState && !string.IsNullOrWhiteSpace(tid) &&
                tid.Trim() == tid && Encoding.UTF8.GetByteCount(tid) <= 1024)
            {
                var package = chronos?.Package ?? LogicDataTables.GetBillingPackageByName(product, null);
                var receipt = Receipt(purchase, package, tid, chronos != null);
                try
                {
                    if (receipt != null && Save(session, purchase, package, tid))
                    {
                        session.SendPiranhaMessage(receipt, 1);
                        return;
                    }
                }
                catch (DbException)
                {
                    // Never acknowledge or deliver a purchase that could not be recorded.
                }
            }

            var failure = new BillingRequestFailedMessage();
            failure.SetValue144(1);
            failure.SetValue152(product);
            session.SendPiranhaMessage(failure, 1);
        }

        private static PiranhaMessage Receipt(BillingRequestMessage request, LogicBillingPackageData package, string tid, bool chronos)
        {
            // IsEnabled() in the iOS client tests ExistsApple, which excludes web-store packages.
            if (package == null || package.GetBooleanValue("Disabled", 0) || package.IsGiftCard() ||
                !chronos && package.IsSCIDStore() != (request is SCIDBillingRequestMessage))
                return null;

            switch (request)
            {
                case GoogleBillingRequestMessage when package.ExistsAndroid():
                    var google = new GoogleBillingProcessedByServerMessage();
                    google.SetTID(tid);
                    google.SetProdId(package.GetName());
                    google.SetValue176(0);
                    return google;
                case AppleBillingRequestMessage when package.ExistsApple():
                    var apple = new AppleBillingProcessedByServerMessage();
                    apple.SetTID(tid);
                    apple.SetProdId(package.GetName());
                    apple.SetValue176(0);
                    return apple;
                case AmazonBillingRequestMessage when package.ExistsAmazon():
                    var amazon = new AmazonBillingProcessedByServerMessage();
                    amazon.SetTID(tid);
                    amazon.SetProdId(package.GetName());
                    amazon.SetValue176(0);
                    return amazon;
                case SCIDBillingRequestMessage claim when claim.GetValue248() == null || claim.GetValue248() == package:
                    var scid = new SCIDBillingProcessedByServerMessage();
                    scid.SetValue144(tid);
                    scid.SetProdId(request.GetProdID());
                    scid.SetValue176(0);
                    return scid;
                default:
                    return null;
            }
        }

        // The durable receipt and every unacknowledged Home command must survive exactly the same crashes.
        private static bool Save(GameSession session, BillingRequestMessage purchase, LogicBillingPackageData package, string tid)
        {
            var player = session.GameAvatar;
            using var db = DatabaseStorage.OpenConnection();
            using var transaction = db.BeginWrite("billing");
            using var command = db.CreateCommand();
            command.Transaction = transaction;
            command.Bind("@tid", tid);
            command.Bind("@player", (long)player.Id);
            command.Bind("@provider", purchase.GetMessageType());
            command.Bind("@product", purchase.GetProdID());
            // Inventory requests may gain a TID or refresh their claim on retry.
            // Check both forms, including receipts written before aliases existed.
            string digest = purchase is SCIDBillingRequestMessage claim ? BillingOffer.TransactionId(claim.GetValue232()) : null;
            command.Bind("@digest", digest ?? tid);
            command.CommandText = @"SELECT tid, player=@player AND provider=@provider AND product=@product
                                    FROM billing_transactions WHERE tid IN (@tid,@digest)
                                    OR tid IN (SELECT tid FROM billing_aliases WHERE alias IN (@tid,@digest))";
            string existing = null;
            using (var rows = command.ExecuteReader())
            {
                if (rows.Read())
                {
                    existing = rows.GetString(0);
                    if (!rows.GetBoolean(1) || rows.Read())
                        return false;
                }
            }

            if (digest != null)
            {
                command.CommandText = @"INSERT INTO billing_aliases(alias,tid)
                                        VALUES(@tid,@receipt),(@digest,@receipt) ON CONFLICT DO NOTHING";
                command.Bind("@receipt", existing ?? tid);
                command.ExecuteNonQuery();
            }
            if (existing != null)
            {
                transaction.Commit();
                return true;
            }

            command.CommandText = @"INSERT INTO billing_transactions(tid,player,provider,product)
                                    VALUES(@tid,@player,@provider,@product)";
            command.ExecuteNonQuery();

            var delivery = Delivery(player, session.PendingOffer, package, tid);
            if (delivery == null)
                return false;
            int originalCount = player.ServerCommands.Size();
            try
            {
                foreach (var part in delivery)
                    player.QueueServerCommand(part);
                command.CommandText = @"INSERT INTO documents(bucket,doc_key,id_hi,id_lo,json)
                                        VALUES('magic-players','game-' || @player,@hi,@lo,@json)
                                        ON CONFLICT(bucket,doc_key) DO UPDATE SET json=@json,cas=documents.cas+1";
                command.Bind("@hi", player.Id.GetHigherInt());
                command.Bind("@lo", player.Id.GetLowerInt());
                command.Bind("@json", ServerDocument.Save(player));
                command.ExecuteNonQuery();
                transaction.Commit();
            }
            catch
            {
                while (player.ServerCommands.Size() > originalCount)
                    player.ServerCommands.Remove(player.ServerCommands.Size() - 1);
                throw;
            }

            session.PendingOffer = null;
            foreach (var part in delivery)
                session.SendMessage(new HomeServerCommandAllowedMessage { ServerCommand = part }, 10);
            return true;
        }

        internal static bool Matches(LogicServerCommand queued, LogicServerCommand executed) => queued switch
        {
            LogicDiamondsAddedCommand gems => gems.GetTransactionId() == ((LogicDiamondsAddedCommand)executed).GetTransactionId(),
            LogicDeliverOfferPurchaseCommand offer => offer.GetTransactionId() == ((LogicDeliverOfferPurchaseCommand)executed).GetTransactionId(),
            LogicUpdatePurchaseCountCommand count => count.GetOfferUid() == ((LogicUpdatePurchaseCountCommand)executed).GetOfferUid(),
            _ => false
        };

        private static List<LogicServerCommand> Delivery(GameAvatar player, BillingOffer offer, LogicBillingPackageData package, string tid)
        {
            var delivery = new List<LogicServerCommand>();
            int diamonds = package.GetDiamonds();
            if (offer == null)
            {
                if (package.IsOfferPackage() || diamonds <= 0)
                    return null;
            }
            else
            {
                if (offer.Package != package || offer.Expires <= TimeUtil.GetTimestamp() ||
                    offer.ClaimId == null && offer.Scid != package.IsSCIDStore() ||
                    offer.Bundle.GetDeliverableCount() == 0 && diamonds <= 0)
                    return null;
                var bundle = new LogicDeliverOfferPurchaseCommand();
                bundle.SetDatas(offer.Uid, tid, offer.Bundle, package);
                delivery.Add(bundle);
                var count = new LogicUpdatePurchaseCountCommand();
                count.SetDatas(offer.Uid, 1);
                delivery.Add(count);
                for (int i = 0; i < offer.Bundle.GetDeliverableCount(); i++)
                    if (offer.Bundle.GetDeliverable(i).GetData() == LogicDataTables.GetDiamondsData())
                        diamonds = 0;
            }

            int spend = player.LogicClientAvatar.GetTotalSpend();
            int scid = player.LogicClientAvatar.GetTotalSpendScid();
            for (int i = 0; i < player.ServerCommands.Size(); i++)
            {
                if (player.ServerCommands[i] is LogicDiamondsAddedCommand pending && !pending.GetFreeDiamonds())
                {
                    spend = pending.GetTotalSpend();
                    scid = pending.GetTotalSpendScid();
                }
            }
            var gems = new LogicDiamondsAddedCommand();
            gems.SetData(false, diamonds, package.GetGlobalID(), offer != null, 0, tid);
            gems.SetTotalSpend(spend + package.GetUSD());
            gems.SetTotalSpendScid(scid + (package.IsSCIDStore() || offer?.Scid == true ? package.GetUSD() : 0));
            delivery.Add(gems);
            return delivery;
        }
    }
}
