namespace Supercell.Magic.Servers.Stream.Logic
{
    using Supercell.Magic.Logic.Command.Server;
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.Message.Alliance.Stream;
    using Supercell.Magic.Servers.Core.Database;
    using Supercell.Magic.Servers.Core.Network.Message;
    using Supercell.Magic.Servers.Core.Network.Message.Account;
    using Supercell.Magic.Servers.Stream.Util;
    using Supercell.Magic.Titan.DataStream;
    using Supercell.Magic.Titan.Math;

    internal static class AllianceTrades
    {
        // 29 collection items, 30 resource pairs.
        internal static void Receive(AllianceTradeMessage action)
        {
            bool cards = LogicDataTables.GetDataById(action.Source) is LogicCollectionItemData;
            if (!AllianceManager.TryGet(action.AccountId, out var clan) || !clan.Members.TryGetValue(action.MemberId, out var member))
            {
                Refund(action);
                return;
            }

            if (action.OfferId is long id)
            {
                var entry = clan.StreamEntryList.IndexOf(id) < 0 ? null : StreamManager.GetAllianceStream(id);
                if (!Matches(entry, action, cards) || LogicLong.Equals(entry.GetSenderAvatarId(), action.MemberId) ||
                    !clan.Members.TryGetValue(entry.GetSenderAvatarId(), out var owner) || StreamManager.GetTradeEvent(id) != action.EventId)
                {
                    Refund(action);
                    return;
                }
                Commit(clan, id,
                    Payment(owner.GetAvatarId(), action.Source, action.Count, action.EventId, member.GetName(), 0),
                    Payment(action.MemberId, action.Target, action.Requested, action.EventId, owner.GetName(), 0));
                clan.RemoveStreamEntry(id, acceptedTrade: true);
                return;
            }

            StreamEntry offer;
            if (cards)
            {
                var item = new CraftingTradeOfferStreamEntry();
                item.SetSourceItemId(action.Source);
                item.SetTargetItemId(action.Target);
                offer = item;
            }
            else
            {
                var resources = new CardCollectionTradeOfferStreamEntry();
                resources.SetSourceResourceId(action.Source);
                resources.SetSourceCount(action.Count);
                resources.SetTargetResourceId(action.Target);
                resources.SetRequestedCount(action.Requested);
                offer = resources;
            }
            AllianceStreamEntryUtil.SetSenderInfo(offer, member);
            StreamManager.Create(clan.Id, offer, tradeEventId: action.EventId);
            clan.AddStreamEntry(offer);
            AllianceManager.Save(clan);
        }

        private static bool Matches(StreamEntry entry, AllianceTradeMessage action, bool cards) => entry switch
        {
            CraftingTradeOfferStreamEntry item => cards && action.Count == 1 && action.Requested == 1 &&
                item.GetSourceItemId() == action.Target && item.GetTargetItemId() == action.Source,
            CardCollectionTradeOfferStreamEntry resources => !cards && resources.GetSourceResourceId() == action.Target &&
                resources.GetSourceCount() == action.Requested && resources.GetTargetResourceId() == action.Source &&
                resources.GetRequestedCount() == action.Count,
            _ => false
        };

        internal static void Cancel(Alliance clan, LogicLong member, long id, bool cards)
        {
            if (clan == null || !clan.Members.ContainsKey(member) || clan.StreamEntryList.IndexOf(id) < 0)
                return;
            var entry = StreamManager.GetAllianceStream(id);
            if ((cards ? entry is CraftingTradeOfferStreamEntry : entry is CardCollectionTradeOfferStreamEntry)
                && LogicLong.Equals(entry.GetSenderAvatarId(), member))
            {
                clan.RemoveStreamEntry(id);
                AllianceManager.Save(clan);
            }
        }

        internal static void Refund(Alliance clan, StreamEntry entry)
        {
            if (entry is CraftingTradeOfferStreamEntry card)
                Commit(clan, entry.GetId(), Payment(entry.GetSenderAvatarId(), card.GetSourceItemId(), 1, StreamManager.GetTradeEvent(entry.GetId()), null, 0));
            else if (entry is CardCollectionTradeOfferStreamEntry resource)
                Commit(clan, entry.GetId(), Payment(entry.GetSenderAvatarId(), resource.GetSourceResourceId(), resource.GetSourceCount(), StreamManager.GetTradeEvent(entry.GetId()), null, 0));
        }

        private static void Refund(AllianceTradeMessage action) =>
            Commit(null, null, Payment(action.MemberId, action.Source, action.Count, action.EventId, null, action.Diamonds));

        private static void Commit(Alliance clan, long? offer, params GameAllowServerCommandMessage[] payments)
        {
            TradePayments.Record(clan, offer, payments);
            foreach (var payment in payments)
                ServerMessageManager.SendMessage(payment, 9);
        }

        private static GameAllowServerCommandMessage Payment(LogicLong player, int data, int count, int eventId, string partner, int diamonds)
        {
            var stream = new ByteStream(96);
            stream.WriteVInt(-1);
            stream.WriteVInt(-1);
            LogicServerCommand result;
            int reason = partner == null ? 1 : 0;
            if (LogicDataTables.GetDataById(data) is LogicCollectionItemData)
            {
                result = new LogicApplyCollectionItemTradeResultCommand();
                stream.WriteInt(data);
                stream.WriteVInt(diamonds);
                stream.WriteStringReference(partner ?? string.Empty);
                stream.WriteVInt(reason);
            }
            else
            {
                result = new LogicApplyCraftingTradeResultCommand();
                stream.WriteStringReference(partner ?? string.Empty);
                stream.WriteVInt(diamonds);
                stream.WriteVInt(eventId);
                stream.WriteVInt(reason);
                stream.WriteInt(data);
                stream.WriteVInt(count);
            }
            stream.ResetOffset();
            result.Decode(stream);
            return new GameAllowServerCommandMessage { AccountId = player, ServerCommand = result };
        }
    }
}
