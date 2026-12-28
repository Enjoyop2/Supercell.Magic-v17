namespace Supercell.Magic.Servers.Stream.Session.Message
{
    using System.Runtime.CompilerServices;
    using Supercell.Magic.Logic.Message.Alliance.Stream;
    using Supercell.Magic.Servers.Stream.Logic;
    using Supercell.Magic.Titan.Math;

    /// <summary>
    ///     The reactions of the members to the messages of the clan chat. The client shows the reaction of its own player at once
    ///     and ignores an answer that it failed, so only the clan is told.
    /// </summary>
    internal static class ChatReactions
    {
        // These client requests have native setters only.
        [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "m_streamEntryId")]
        private static extern ref LogicLong EntryId(ReactToAllianceStreamEntryMessage message);

        [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "m_reactionType")]
        private static extern ref int ReactionType(ReactToAllianceStreamEntryMessage message);

        [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "m_streamEntryId")]
        private static extern ref LogicLong EntryId(RemoveReactionToAllianceStreamEntryMessage message);

        internal static void Set(AllianceSession session, ReactToAllianceStreamEntryMessage message)
        {
            StreamEntry entry = ChatReactions.Find(session, EntryId(message));

            if (entry == null || !entry.GetReactionSet().SetReaction(session.AccountId, ReactionType(message)))
                return;

            StreamManager.Save(entry);

            ReactionToAllianceStreamEntryMessage reaction = new ReactionToAllianceStreamEntryMessage();
            reaction.SetStreamEntryId(entry.GetId());
            reaction.SetAvatarId(session.AccountId);
            reaction.SetReactionType(ReactionType(message));
            session.Alliance.SendPiranhaMessage(reaction, 1);
        }

        internal static void Remove(AllianceSession session, RemoveReactionToAllianceStreamEntryMessage message)
        {
            StreamEntry entry = ChatReactions.Find(session, EntryId(message));

            if (entry == null || !entry.GetReactionSet().RemoveReaction(session.AccountId))
                return;

            StreamManager.Save(entry);

            ReactionToAllianceStreamEntryRemovedMessage removed = new ReactionToAllianceStreamEntryRemovedMessage();
            removed.SetStreamEntryId(entry.GetId());
            removed.SetAvatarId(session.AccountId);
            session.Alliance.SendPiranhaMessage(removed, 1);
        }

        private static StreamEntry Find(AllianceSession session, LogicLong id)
        {
            return session.Alliance?.StreamEntryList.IndexOf(id) >= 0 ? StreamManager.GetAllianceStream(id) : null;
        }
    }
}
