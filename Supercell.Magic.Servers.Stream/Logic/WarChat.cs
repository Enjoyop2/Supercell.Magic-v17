namespace Supercell.Magic.Servers.Stream.Logic
{
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.Message.Alliance;
    using Supercell.Magic.Logic.Message.Alliance.Stream;
    using Supercell.Magic.Servers.Stream.Util;
    using Supercell.Magic.Titan.Math;

    public static class WarChat
    {
        public static bool CreateSignup(Alliance alliance, AllianceMemberEntry sender, string text)
        {
            if (FindSignup(alliance) != null)
                return false;

            WarSignupStreamEntry entry = new WarSignupStreamEntry();
            if (sender != null)
                AllianceStreamEntryUtil.SetSenderInfo(entry, sender);
            entry.SetValue104(text ?? string.Empty);
            Publish(alliance, entry);
            return true;
        }

        public static bool RemoveSignup(Alliance alliance)
        {
            WarSignupStreamEntry entry = FindSignup(alliance);
            if (entry == null)
                return false;

            alliance.RemoveStreamEntry(entry.GetId());
            AllianceManager.Save(alliance);
            return true;
        }

        private static WarSignupStreamEntry FindSignup(Alliance alliance)
        {
            for (int i = alliance.StreamEntryList.Size() - 1; i >= 0; i--)
            {
                if (StreamManager.GetAllianceStream(alliance.StreamEntryList[i]) is WarSignupStreamEntry entry && !entry.IsRemoved())
                    return entry;
            }

            return null;
        }

        public static bool Respond(Alliance alliance, AllianceMemberEntry sender, long streamId, bool? choice)
        {
            WarSignupStreamEntry entry = FindSignup(alliance);
            if (entry == null || (long) entry.GetId() != streamId || !alliance.Members.ContainsKey(sender.GetAvatarId()))
                return false;

            AllianceStreamEntryWarSignupSet signups = entry.GetValue96() ?? new AllianceStreamEntryWarSignupSet();
            bool changed = choice.HasValue ? signups.AddWarSignup(sender.GetAvatarId(), choice.Value) : signups.RemoveWarSignup(sender.GetAvatarId());
            if (!changed)
                return false;

            entry.SetValue96(signups);
            StreamManager.Save(entry);
            alliance.UpdateStreamEntry(entry);
            return true;
        }

        private static void Publish(Alliance alliance, StreamEntry entry)
        {
            StreamManager.Create(alliance.Id, entry);
            alliance.AddStreamEntry(entry);
            AllianceManager.Save(alliance);
        }

        internal static ArrangedWarRequestEntry Invitation(Alliance clan, LogicLong id)
        {
            if (id == null || clan.StreamEntryList.IndexOf(id) < 0 ||
                StreamManager.GetAllianceStream(id) is not ArrangedWarRequestEntry request ||
                request.IsRemoved() || request.GetState() != 1)
                return null;

            return request;
        }

        internal static void EvictInvitation(Alliance target, LogicLong id)
        {
            var request = Invitation(target, id);
            if (request != null && AllianceManager.TryGet(request.GetAllianceId(), out Alliance sender))
            {
                ResolveSent(sender, target.Id, 3, string.Empty);
                WarChatBridge.Evict(target.Id, sender.Id, id);
            }
        }

        internal static long PendingInvitation(Alliance sender, Alliance target)
        {
            for (int i = target.StreamEntryList.Size() - 1; i >= 0; i--)
            {
                if (StreamManager.GetAllianceStream(target.StreamEntryList[i]) is ArrangedWarRequestEntry pending &&
                    !pending.IsRemoved() && pending.GetState() == 1 && LogicLong.Equals(pending.GetAllianceId(), sender.Id))
                    return pending.GetId();
            }

            return 0;
        }

        public static long Invite(Alliance sender, Alliance target, AllianceMemberEntry author, string text, int size,
                                  int prepMinutes, int battleMinutes, int attacks, int modifierGlobalId)
        {
            if (LogicLong.Equals(sender.Id, target.Id) || !target.Header.GetAllowWarChallenges())
                return 0;

            LogicData modifier = LogicDataTables.GetDataById(modifierGlobalId, LogicDataType.BATTLE_MODIFIER);
            if (modifierGlobalId != 0 && modifier == null)
                return 0;

            // Each clan evicts old chat entries independently. Only a pending incoming
            // request remains actionable, even when its sender's copy has expired.
            if (PendingInvitation(sender, target) != 0)
                return 0;

            ResolveSent(sender, target.Id, 3, string.Empty);

            // StreamItem passes both durations straight to getTimeString (0x10011DF48).
            int battleSeconds = battleMinutes * 60;
            int prepSeconds = prepMinutes * 60;

            ArrangedWarRequestEntry request = new ArrangedWarRequestEntry();
            ArrangedWarRequestSentEntry sent = new ArrangedWarRequestSentEntry();
            if (author != null)
            {
                AllianceStreamEntryUtil.SetSenderInfo(request, author);
                AllianceStreamEntryUtil.SetSenderInfo(sent, author);
            }

            request.SetAllianceId(sender.Id);
            request.SetAllianceBadgeData(sender.Header.GetAllianceBadgeInfo());
            request.SetAllianceExpLevel(sender.Header.GetExpLevel());
            request.SetCwSize(size);
            request.SetWarDuration(battleSeconds);
            request.SetPrepDuration(prepSeconds);
            request.SetNumberOfAttacks(attacks);
            request.SetAllianceName(sender.Header.GetAllianceName());
            request.SetValue144(text);
            request.SetValue160(modifier);

            sent.SetAllianceId(target.Id);
            sent.SetValue104(target.Header.GetAllianceBadgeInfo());
            sent.SetValue108(target.Header.GetExpLevel());
            sent.SetCwSize(size);
            sent.SetWarDuration(battleSeconds);
            sent.SetPrepDuration(prepSeconds);
            sent.SetNumberOfAttacks(attacks);
            sent.SetAllianceName(target.Header.GetAllianceName());
            sent.SetValue168(modifier);

            Publish(target, request);
            Publish(sender, sent);
            return request.GetId();
        }

        private static void ResolveSent(Alliance sender, LogicLong targetId, int state, string responderName)
        {
            for (int i = sender.StreamEntryList.Size() - 1; i >= 0; i--)
            {
                if (StreamManager.GetAllianceStream(sender.StreamEntryList[i]) is ArrangedWarRequestSentEntry sent &&
                    !sent.IsRemoved() && sent.GetState() == 1 && LogicLong.Equals(sent.GetAllianceId(), targetId))
                {
                    sent.SetState(state);
                    sent.SetResponderName(responderName ?? string.Empty);
                    StreamManager.Save(sent);
                    sender.UpdateStreamEntry(sent);
                    return;
                }
            }
        }

        public static bool Resolve(Alliance sender, Alliance target, long streamId, string responderName, bool accepted)
        {
            ArrangedWarRequestEntry request = Invitation(target, streamId);
            if (request == null || !LogicLong.Equals(request.GetAllianceId(), sender.Id))
                return false;

            // StreamItem::refreshInternal uses state 2 for acceptance and 3 for rejection.
            int state = accepted ? 2 : 3;
            request.SetState(state);
            request.SetResponderName(responderName);
            StreamManager.Save(request);
            target.UpdateStreamEntry(request);

            ResolveSent(sender, target.Id, state, responderName);
            return true;
        }
    }
}
